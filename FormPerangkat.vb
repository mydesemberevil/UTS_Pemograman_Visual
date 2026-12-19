Imports System
Imports System.Collections.Generic
Imports System.IO
Imports System.Linq
Imports System.Net
Imports System.Net.NetworkInformation
Imports System.Net.Sockets
Imports System.Runtime.InteropServices
Imports System.Text
Imports System.Threading
Imports System.Threading.Tasks
Imports System.Windows.Forms

Public Class FormPerangkat
    Private Const HOST_PERTAMA As Integer = 1
    Private Const HOST_TERAKHIR As Integer = 254
    Private Const MAKS_PARALEL As Integer = 40
    Private pembatal As CancellationTokenSource

    ' Fungsi Windows untuk menanyakan alamat MAC (ARP)
    <DllImport("iphlpapi.dll", ExactSpelling:=True)>
    Private Shared Function SendARP(tujuan As UInteger, sumber As UInteger,
                                    mac As Byte(), ByRef panjang As Integer) As Integer
    End Function

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub FormPerangkat_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dgvPerangkat.Columns.Add("ip", "Alamat IP")
        dgvPerangkat.Columns.Add("mac", "Alamat MAC")
        dgvPerangkat.Columns.Add("nama", "Nama Perangkat")
        dgvPerangkat.Columns.Add("jenis", "Jenis")
    End Sub

    Private Async Sub btnPindai_Click(sender As Object, e As EventArgs) Handles btnPindai.Click
        Dim adapter As NetworkInterface = AdapterAktif()
        If adapter Is Nothing Then
            MessageBox.Show("Komputer belum tersambung ke jaringan.", NAMA_APLIKASI,
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim properti As IPInterfaceProperties = adapter.GetIPProperties()
        Dim ipSaya As IPAddress = properti.UnicastAddresses.First(
            Function(a) a.Address.AddressFamily = AddressFamily.InterNetwork).Address
        Dim gateway As IPAddress = properti.GatewayAddresses.First(
            Function(g) g.Address.AddressFamily = AddressFamily.InterNetwork).Address
        ' MAC dibaca sekali di awal agar pemindaian tidak error bila jaringan terputus di tengah jalan
        Dim macSaya As String = FormatMac(adapter.GetPhysicalAddress().GetAddressBytes())
        Dim bagian As Byte() = ipSaya.GetAddressBytes()
        Dim awalan As String = $"{bagian(0)}.{bagian(1)}.{bagian(2)}."

        lblSubnet.Text = $"Subnet {awalan}0/24"
        dgvPerangkat.Rows.Clear()
        prgPindai.Maximum = HOST_TERAKHIR
        prgPindai.Value = 0
        btnPindai.Enabled = False
        btnStop.Enabled = True
        btnEkspor.Enabled = False
        tslJumlah.Text = "Memindai..."
        pembatal = New CancellationTokenSource()

        Dim antrean As New SemaphoreSlim(MAKS_PARALEL)
        Dim daftarTugas As New List(Of Task)
        For i As Integer = HOST_PERTAMA To HOST_TERAKHIR
            daftarTugas.Add(PeriksaAlamat(IPAddress.Parse(awalan & i.ToString()),
                                          ipSaya, macSaya, gateway, antrean, pembatal.Token))
        Next
        Await Task.WhenAll(daftarTugas)
        If IsDisposed Then Return

        btnPindai.Enabled = True
        btnStop.Enabled = False
        btnEkspor.Enabled = True
        tslJumlah.Text = $"{dgvPerangkat.Rows.Count} perangkat aktif ditemukan"
        If Not pembatal.IsCancellationRequested Then
            MessageBox.Show(tslJumlah.Text, "Pemindaian selesai",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Async Function PeriksaAlamat(ip As IPAddress, ipSaya As IPAddress, macSaya As String, gateway As IPAddress,
                                         antrean As SemaphoreSlim, token As CancellationToken) As Task
        Await antrean.WaitAsync()
        Try
            If token.IsCancellationRequested Then Return

            Dim mac As String = Nothing
            If ip.Equals(ipSaya) Then
                mac = macSaya
            Else
                mac = Await Task.Factory.StartNew(Function() CariMac(ip), TaskCreationOptions.LongRunning)
            End If
            If mac Is Nothing OrElse token.IsCancellationRequested Then Return

            Dim nama As String = Await CariNama(ip)
            If IsDisposed OrElse token.IsCancellationRequested Then Return

            Dim jenis As JenisPerangkat = JenisPerangkat.PerangkatLain
            If ip.Equals(gateway) Then jenis = JenisPerangkat.Router
            If ip.Equals(ipSaya) Then jenis = JenisPerangkat.KomputerIni
            dgvPerangkat.Rows.Add(ip.ToString(), mac, nama, jenis.ToString())
        Finally
            antrean.Release()
            If Not IsDisposed AndAlso prgPindai.Value < prgPindai.Maximum Then prgPindai.Value += 1
        End Try
    End Function

    Private Shared Function CariMac(ip As IPAddress) As String
        Dim mac(5) As Byte
        Dim panjang As Integer = mac.Length
        Dim tujuan As UInteger = BitConverter.ToUInt32(ip.GetAddressBytes(), 0)
        If SendARP(tujuan, 0UI, mac, panjang) <> 0 Then Return Nothing
        Return FormatMac(mac)
    End Function

    Private Shared Function FormatMac(mac As Byte()) As String
        Return String.Join(":", mac.Select(Function(b) b.ToString("X2")))
    End Function

    Private Shared Async Function CariNama(ip As IPAddress) As Task(Of String)
        Try
            Dim info As IPHostEntry = Await Dns.GetHostEntryAsync(ip.ToString()).WaitAsync(TimeSpan.FromSeconds(2))
            Return info.HostName
        Catch ex As Exception
            Return "(tidak diketahui)"
        End Try
    End Function

    Private Sub btnStop_Click(sender As Object, e As EventArgs) Handles btnStop.Click
        pembatal?.Cancel()
    End Sub

    Private Sub btnEkspor_Click(sender As Object, e As EventArgs) Handles btnEkspor.Click
        If dgvPerangkat.Rows.Count = 0 Then
            MessageBox.Show("Belum ada data. Pindai jaringan dulu.", NAMA_APLIKASI,
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Using dlg As New SaveFileDialog() With {.Filter = "File CSV|*.csv", .FileName = "perangkat.csv"}
            If dlg.ShowDialog(Me) <> DialogResult.OK Then Return
            Dim teks As New StringBuilder("IP,MAC,Nama,Jenis" & Environment.NewLine)
            For Each baris As DataGridViewRow In dgvPerangkat.Rows
                teks.AppendLine(String.Join(",", baris.Cells.Cast(Of DataGridViewCell)().
                                            Select(Function(c) Convert.ToString(c.Value))))
            Next
            Try
                File.WriteAllText(dlg.FileName, teks.ToString())
                MessageBox.Show("Data berhasil disimpan.", NAMA_APLIKASI,
                                MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show("Gagal menyimpan: " & ex.Message, NAMA_APLIKASI,
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    ' Klik kanan tidak memilih baris secara otomatis, jadi baris dipilih dulu sebelum menu muncul
    Private Sub dgvPerangkat_CellMouseDown(sender As Object, e As DataGridViewCellMouseEventArgs) Handles dgvPerangkat.CellMouseDown
        If e.Button = MouseButtons.Right AndAlso e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 Then
            dgvPerangkat.CurrentCell = dgvPerangkat.Rows(e.RowIndex).Cells(e.ColumnIndex)
        End If
    End Sub

    Private Sub mnuSalinIp_Click(sender As Object, e As EventArgs) Handles mnuSalinIp.Click
        If dgvPerangkat.CurrentRow Is Nothing Then Return
        Clipboard.SetText(Convert.ToString(dgvPerangkat.CurrentRow.Cells("ip").Value))
    End Sub

    Private Sub mnuDetail_Click(sender As Object, e As EventArgs) Handles mnuDetail.Click
        Dim baris As DataGridViewRow = dgvPerangkat.CurrentRow
        If baris Is Nothing Then Return
        MessageBox.Show($"IP    : {baris.Cells("ip").Value}" & Environment.NewLine &
                        $"MAC   : {baris.Cells("mac").Value}" & Environment.NewLine &
                        $"Nama  : {baris.Cells("nama").Value}" & Environment.NewLine &
                        $"Jenis : {baris.Cells("jenis").Value}", "Detail Perangkat")
    End Sub

    Private Sub FormPerangkat_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        pembatal?.Cancel()
    End Sub
End Class

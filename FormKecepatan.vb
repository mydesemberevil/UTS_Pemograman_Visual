Imports System
Imports System.Diagnostics
Imports System.IO
Imports System.Net.Http
Imports System.Net.NetworkInformation
Imports System.Threading
Imports System.Threading.Tasks
Imports System.Windows.Forms

Public Class FormKecepatan
    Private Const JUMLAH_PING As Integer = 4
    Private Const UKURAN_UPLOAD_MB As Integer = 2
    Private Shared ReadOnly klien As New HttpClient()
    Private Shared ReadOnly riwayat As New Collections.Generic.List(Of String)
    Private pembatal As CancellationTokenSource

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub FormKecepatan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cboUkuran.Items.AddRange(New Object() {"5 MB", "10 MB", "25 MB"})
        cboUkuran.SelectedIndex = 1
        For Each baris As String In riwayat
            lstRiwayat.Items.Add(baris)
        Next

        Dim adapter As NetworkInterface = AdapterAktif()
        If adapter Is Nothing Then
            lblAdapter.Text = "Tidak ada jaringan aktif"
        Else
            lblAdapter.Text = adapter.Name
            lblLink.Text = $"{adapter.Speed / SATU_JUTA:N0} Mbps (antara komputer dan router)"
        End If
    End Sub

    Private Async Sub btnMulai_Click(sender As Object, e As EventArgs) Handles btnMulai.Click
        AturTombol(True)
        lblPing.Text = "mengukur..."
        lblDownload.Text = "-"
        lblUpload.Text = "-"
        lblKualitas.Text = "-"
        prgTes.Value = 0
        pembatal = New CancellationTokenSource(TimeSpan.FromSeconds(90))

        Try
            Dim hasilPing As String = Await UkurPing(pembatal.Token)
            lblPing.Text = hasilPing

            Dim ukuranMb As Integer = Integer.Parse(cboUkuran.Text.Split(" "c)(0))
            Dim unduh As Double = Await UkurDownload(ukuranMb * BYTE_PER_MB, pembatal.Token)
            lblDownload.Text = $"{unduh:N2} Mbps"

            Dim unggah As String = "-"
            If chkUpload.Checked Then
                lblUpload.Text = "mengukur..."
                Dim nilai As Double = Await UkurUpload(UKURAN_UPLOAD_MB * BYTE_PER_MB, pembatal.Token)
                unggah = $"{nilai:N2} Mbps"
                lblUpload.Text = unggah
            End If

            Dim kualitas As KualitasKoneksi = NilaiKualitas(unduh)
            lblKualitas.Text = kualitas.ToString()
            prgTes.Value = 100

            Dim catatan As String = $"{DateTime.Now:dd/MM HH:mm} | Ping {hasilPing} | Down {unduh:N2} Mbps | Up {unggah} | {kualitas}"
            riwayat.Add(catatan)
            lstRiwayat.Items.Add(catatan)
        Catch ex As OperationCanceledException
            If Not IsDisposed Then lblKualitas.Text = "Dibatalkan / waktu habis"
        Catch ex As Exception
            If Not IsDisposed Then
                MessageBox.Show("Tes gagal: " & ex.Message, NAMA_APLIKASI,
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Finally
            If Not IsDisposed Then
                ' Tes yang berhenti di tengah jalan tidak boleh meninggalkan tulisan "mengukur..."
                If lblPing.Text = "mengukur..." Then lblPing.Text = "-"
                If lblUpload.Text = "mengukur..." Then lblUpload.Text = "-"
                AturTombol(False)
            End If
        End Try
    End Sub

    Private Sub AturTombol(sedangTes As Boolean)
        btnMulai.Enabled = Not sedangTes
        btnBatal.Enabled = sedangTes
        cboUkuran.Enabled = Not sedangTes
        chkUpload.Enabled = Not sedangTes
    End Sub

    Private Async Function UkurPing(token As CancellationToken) As Task(Of String)
        Dim total As Long = 0
        Dim berhasil As Integer = 0
        Using pengirim As New Ping()
            For i As Integer = 1 To JUMLAH_PING
                token.ThrowIfCancellationRequested()
                Try
                    Dim balasan As PingReply = Await pengirim.SendPingAsync(HostPing, TimeoutPing)
                    If balasan.Status = IPStatus.Success Then
                        total += balasan.RoundtripTime
                        berhasil += 1
                    End If
                Catch ex As PingException
                    ' dihitung sebagai paket hilang
                End Try
            Next
        End Using
        If berhasil = 0 Then Return "tidak ada balasan"
        Dim hilang As Integer = (JUMLAH_PING - berhasil) * 100 \ JUMLAH_PING
        Return $"{total / berhasil:N0} ms (paket hilang {hilang}%)"
    End Function

    Private Async Function UkurDownload(jumlahByte As Integer, token As CancellationToken) As Task(Of Double)
        Using respons As HttpResponseMessage = Await klien.GetAsync(URL_DOWNLOAD & jumlahByte.ToString(),
                                                                    HttpCompletionOption.ResponseHeadersRead, token)
            respons.EnsureSuccessStatusCode()
            Using aliran As Stream = Await respons.Content.ReadAsStreamAsync(token)
                Dim penampung(81919) As Byte
                Dim diterima As Long = 0
                Dim jam As Stopwatch = Stopwatch.StartNew()
                Do
                    Dim n As Integer = Await aliran.ReadAsync(penampung, 0, penampung.Length, token)
                    If n = 0 Then Exit Do
                    diterima += n
                    prgTes.Value = CInt(Math.Min(100L, diterima * 100 \ jumlahByte))
                Loop
                jam.Stop()
                ' Mbps = (byte x 8) / detik / 1.000.000
                Return diterima * BIT_PER_BYTE / jam.Elapsed.TotalSeconds / SATU_JUTA
            End Using
        End Using
    End Function

    Private Async Function UkurUpload(jumlahByte As Integer, token As CancellationToken) As Task(Of Double)
        Dim data(jumlahByte - 1) As Byte
        Dim acak As New Random()
        acak.NextBytes(data)
        Dim jam As Stopwatch = Stopwatch.StartNew()
        Using respons As HttpResponseMessage = Await klien.PostAsync(URL_UPLOAD, New ByteArrayContent(data), token)
            respons.EnsureSuccessStatusCode()
        End Using
        jam.Stop()
        Return jumlahByte * CDbl(BIT_PER_BYTE) / jam.Elapsed.TotalSeconds / SATU_JUTA
    End Function

    Private Function NilaiKualitas(mbps As Double) As KualitasKoneksi
        Select Case mbps
            Case Is >= 50
                Return KualitasKoneksi.SangatBaik
            Case Is >= 20
                Return KualitasKoneksi.Baik
            Case Is >= 5
                Return KualitasKoneksi.Cukup
            Case Else
                Return KualitasKoneksi.Buruk
        End Select
    End Function

    Private Sub btnBatal_Click(sender As Object, e As EventArgs) Handles btnBatal.Click
        pembatal?.Cancel()
    End Sub

    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        If MessageBox.Show("Hapus semua riwayat?", NAMA_APLIKASI,
                           MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            riwayat.Clear()
            lstRiwayat.Items.Clear()
        End If
    End Sub

    Private Sub FormKecepatan_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        pembatal?.Cancel()
    End Sub
End Class

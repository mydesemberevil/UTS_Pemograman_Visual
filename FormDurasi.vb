Imports System
Imports System.Diagnostics.Eventing.Reader
Imports System.Windows.Forms

Public Class FormDurasi
    Private tersambungSejak As DateTime? = Nothing

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub FormDurasi_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        tersambungSejak = BacaWaktuTersambung()
        Tampilkan()
        tmrSegar.Start()
    End Sub

    ''' <summary>Log Windows: ID 10000 = tersambung, 10001 = terputus.</summary>
    Private Function BacaWaktuTersambung() As DateTime?
        Try
            Dim kueri As New EventLogQuery("Microsoft-Windows-NetworkProfile/Operational",
                                           PathType.LogName,
                                           "*[System[(EventID=10000 or EventID=10001)]]")
            kueri.ReverseDirection = True   ' mulai dari yang terbaru
            Using pembaca As New EventLogReader(kueri)
                Using catatan As EventRecord = pembaca.ReadEvent()
                    If catatan IsNot Nothing AndAlso catatan.Id = 10000 Then Return catatan.TimeCreated
                End Using
            End Using
        Catch ex As Exception
            ' log tidak dapat dibaca: tampilkan "tidak tersedia"
        End Try
        Return Nothing
    End Function

    Private Sub tmrSegar_Tick(sender As Object, e As EventArgs) Handles tmrSegar.Tick
        Tampilkan()
    End Sub

    Private Sub Tampilkan()
        lblNyala.Text = FormatDurasi(TimeSpan.FromMilliseconds(Environment.TickCount64))

        If AdapterAktif() Is Nothing Then
            lblWindows.Text = "Tidak tersambung"
        ElseIf tersambungSejak.HasValue Then
            lblWindows.Text = FormatDurasi(DateTime.Now - tersambungSejak.Value)
        Else
            lblWindows.Text = "Data tidak tersedia"
        End If

        lblPantau.Text = FormatDurasi(PemantauInternet.TotalOnline)

        Dim persen As Double = 0
        If PemantauInternet.TotalPantau.TotalSeconds > 0 Then
            persen = PemantauInternet.TotalOnline.TotalSeconds / PemantauInternet.TotalPantau.TotalSeconds * 100
        End If
        lblInfo.Text = $"Status sekarang : {PemantauInternet.Status}" & Environment.NewLine &
                       $"Dipantau sejak : {PemantauInternet.WaktuMulai:dd/MM/yyyy HH:mm:ss}" & Environment.NewLine &
                       $"Persentase online : {Math.Min(persen, 100):N1}%" & Environment.NewLine &
                       $"Jumlah putus : {PemantauInternet.JumlahPutus} kali"
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        If MessageBox.Show("Mulai hitungan dari nol?", NAMA_APLIKASI,
                           MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            PemantauInternet.Reset()
            Tampilkan()
        End If
    End Sub

    Private Sub btnTutup_Click(sender As Object, e As EventArgs) Handles btnTutup.Click
        Close()
    End Sub
End Class

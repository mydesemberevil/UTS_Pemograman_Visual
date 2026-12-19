Imports System
Imports System.Net.Http
Imports System.Threading.Tasks

''' <summary>Memantau koneksi internet selama aplikasi berjalan.</summary>
Public Module PemantauInternet
    Private ReadOnly klien As New HttpClient() With {.Timeout = TimeSpan.FromSeconds(4)}
    Private ReadOnly jamTotal As New Diagnostics.Stopwatch()
    Private sedangCek As Boolean = False
    Private detikSejakCek As Integer = 0
    Private waktuTerakhir As TimeSpan

    Public Status As StatusInternet = StatusInternet.BelumDiketahui
    Public TotalOnline As TimeSpan = TimeSpan.Zero
    Public JumlahPutus As Integer = 0
    Public WaktuMulai As DateTime = DateTime.Now

    Public ReadOnly Property TotalPantau As TimeSpan
        Get
            Return jamTotal.Elapsed
        End Get
    End Property

    Public Async Sub Detak()
        ' Dipanggil setiap 1 detik oleh timer di FormUtama
        If Not jamTotal.IsRunning Then
            jamTotal.Start()
            detikSejakCek = IntervalCek
        End If

        Dim sekarang As TimeSpan = jamTotal.Elapsed
        If Status = StatusInternet.Online Then TotalOnline += sekarang - waktuTerakhir
        waktuTerakhir = sekarang

        detikSejakCek += 1
        If sedangCek OrElse detikSejakCek < IntervalCek Then Return

        sedangCek = True
        detikSejakCek = 0
        Dim hasil As StatusInternet = Await CekInternet()
        If Status = StatusInternet.Online AndAlso hasil = StatusInternet.Offline Then JumlahPutus += 1
        Status = hasil
        sedangCek = False
    End Sub

    Private Async Function CekInternet() As Task(Of StatusInternet)
        Try
            Dim isi As String = Await klien.GetStringAsync(URL_CEK_INTERNET)
            If isi.Contains("Microsoft Connect Test") Then Return StatusInternet.Online
            Return StatusInternet.Offline   ' misalnya halaman login Wi-Fi
        Catch ex As Exception
            Return StatusInternet.Offline
        End Try
    End Function

    Public Sub Reset()
        TotalOnline = TimeSpan.Zero
        JumlahPutus = 0
        WaktuMulai = DateTime.Now
        jamTotal.Restart()
        waktuTerakhir = TimeSpan.Zero
    End Sub
End Module

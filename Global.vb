Imports System
Imports System.Linq
Imports System.Net.NetworkInformation
Imports System.Net.Sockets

' ===== ENUMERATION =====
Public Enum KualitasKoneksi
    Buruk
    Cukup
    Baik
    SangatBaik
End Enum

Public Enum StatusInternet
    BelumDiketahui
    Online
    Offline
End Enum

Public Enum JenisPerangkat
    Router
    KomputerIni
    PerangkatLain
End Enum

Public Module Konfigurasi
    ' ===== KONSTANTA =====
    Public Const NAMA_APLIKASI As String = "Monitor Jaringan"
    Public Const VERSI As String = "1.0"
    Public Const URL_DOWNLOAD As String = "https://speed.cloudflare.com/__down?bytes="
    Public Const URL_UPLOAD As String = "https://speed.cloudflare.com/__up"
    Public Const URL_CEK_INTERNET As String = "http://www.msftconnecttest.com/connecttest.txt"
    Public Const BYTE_PER_MB As Integer = 1024 * 1024
    Public Const BIT_PER_BYTE As Integer = 8
    Public Const SATU_JUTA As Double = 1000000.0

    ' ===== VARIABEL (dapat diubah lewat dialog Pengaturan) =====
    Public HostPing As String = "8.8.8.8"
    Public TimeoutPing As Integer = 1000
    Public IntervalCek As Integer = 5

    ''' <summary>Adapter yang aktif dan memiliki gateway IPv4.</summary>
    Public Function AdapterAktif() As NetworkInterface
        Return NetworkInterface.GetAllNetworkInterfaces().FirstOrDefault(
            Function(n) n.OperationalStatus = OperationalStatus.Up AndAlso
                        n.NetworkInterfaceType <> NetworkInterfaceType.Loopback AndAlso
                        n.GetIPProperties().GatewayAddresses.Any(
                            Function(g) g.Address.AddressFamily = AddressFamily.InterNetwork AndAlso
                                        g.Address.ToString() <> "0.0.0.0"))
    End Function

    Public Function FormatDurasi(durasi As TimeSpan) As String
        Return $"{durasi.Days} hari {durasi.Hours} jam {durasi.Minutes} menit {durasi.Seconds} detik"
    End Function
End Module

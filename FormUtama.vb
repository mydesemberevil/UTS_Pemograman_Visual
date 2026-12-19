Imports System
Imports System.Windows.Forms

Public Class FormUtama
    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub FormUtama_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        tmrJam.Start()
        PemantauInternet.Detak()
    End Sub

    Private Sub tmrJam_Tick(sender As Object, e As EventArgs) Handles tmrJam.Tick
        PemantauInternet.Detak()
        tslJam.Text = DateTime.Now.ToString("HH:mm:ss")
        tslStatus.Text = "Status internet: " & PemantauInternet.Status.ToString()
    End Sub

    ' Satu event untuk tombol dan menu
    Private Sub BukaKecepatan(sender As Object, e As EventArgs) Handles btnKecepatan.Click, mnuKecepatan.Click
        Using f As New FormKecepatan()
            f.ShowDialog(Me)
        End Using
    End Sub

    Private Sub BukaDurasi(sender As Object, e As EventArgs) Handles btnDurasi.Click, mnuDurasi.Click
        Using f As New FormDurasi()
            f.ShowDialog(Me)
        End Using
    End Sub

    Private Sub BukaPerangkat(sender As Object, e As EventArgs) Handles btnPerangkat.Click, mnuPerangkat.Click
        Using f As New FormPerangkat()
            f.ShowDialog(Me)
        End Using
    End Sub

    Private Sub mnuPengaturan_Click(sender As Object, e As EventArgs) Handles mnuPengaturan.Click
        Using dlg As New DialogPengaturan()
            If dlg.ShowDialog(Me) = DialogResult.OK Then
                MessageBox.Show("Pengaturan berhasil disimpan.", NAMA_APLIKASI,
                                MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End Using
    End Sub

    Private Sub mnuTentang_Click(sender As Object, e As EventArgs) Handles mnuTentang.Click
        MessageBox.Show($"{NAMA_APLIKASI} versi {VERSI}" & Environment.NewLine &
                        "Dibuat dengan Visual Basic .NET", "Tentang",
                        MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub mnuKeluar_Click(sender As Object, e As EventArgs) Handles mnuKeluar.Click
        Close()
    End Sub

    Private Sub FormUtama_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If e.CloseReason = CloseReason.UserClosing AndAlso
           MessageBox.Show("Keluar dari aplikasi?", NAMA_APLIKASI,
                           MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then
            e.Cancel = True
        End If
    End Sub
End Class

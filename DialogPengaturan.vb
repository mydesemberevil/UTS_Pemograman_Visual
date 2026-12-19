Imports System
Imports System.Windows.Forms

Public Class DialogPengaturan
    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub DialogPengaturan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtHost.Text = HostPing
        numTimeout.Value = TimeoutPing
        numInterval.Value = IntervalCek
    End Sub

    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        If String.IsNullOrWhiteSpace(txtHost.Text) Then
            MessageBox.Show("Host ping tidak boleh kosong.", "Peringatan",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtHost.Focus()
            Return
        End If
        HostPing = txtHost.Text.Trim()
        TimeoutPing = CInt(numTimeout.Value)
        IntervalCek = CInt(numInterval.Value)
        DialogResult = DialogResult.OK
    End Sub
End Class

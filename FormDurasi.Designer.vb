<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormDurasi
    Inherits System.Windows.Forms.Form

    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.pnlInfo = New System.Windows.Forms.Panel()
        Me.lblInfo = New System.Windows.Forms.Label()
        Me.flpAksi = New System.Windows.Forms.FlowLayoutPanel()
        Me.btnReset = New System.Windows.Forms.Button()
        Me.btnTutup = New System.Windows.Forms.Button()
        Me.grpPantau = New System.Windows.Forms.GroupBox()
        Me.lblPantau = New System.Windows.Forms.Label()
        Me.grpWindows = New System.Windows.Forms.GroupBox()
        Me.lblWindows = New System.Windows.Forms.Label()
        Me.grpNyala = New System.Windows.Forms.GroupBox()
        Me.lblNyala = New System.Windows.Forms.Label()
        Me.lblJudul = New System.Windows.Forms.Label()
        Me.tmrSegar = New System.Windows.Forms.Timer(Me.components)
        Me.SuspendLayout()
        Me.pnlInfo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlInfo.Padding = New System.Windows.Forms.Padding(10)
        Me.pnlInfo.Name = "pnlInfo"
        Me.lblInfo.Text = "-"
        Me.lblInfo.AutoSize = True
        Me.lblInfo.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblInfo.Name = "lblInfo"
        Me.flpAksi.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.flpAksi.Padding = New System.Windows.Forms.Padding(8)
        Me.flpAksi.Height = 58
        Me.flpAksi.Name = "flpAksi"
        Me.btnReset.Text = "Reset Hitungan"
        Me.btnReset.Size = New System.Drawing.Size(150, 36)
        Me.btnReset.UseVisualStyleBackColor = True
        Me.btnReset.Name = "btnReset"
        Me.btnTutup.Text = "Tutup"
        Me.btnTutup.Size = New System.Drawing.Size(100, 36)
        Me.btnTutup.UseVisualStyleBackColor = True
        Me.btnTutup.Name = "btnTutup"
        Me.grpPantau.Text = "Online selama aplikasi memantau"
        Me.grpPantau.Dock = System.Windows.Forms.DockStyle.Top
        Me.grpPantau.Height = 92
        Me.grpPantau.Padding = New System.Windows.Forms.Padding(10)
        Me.grpPantau.Name = "grpPantau"
        Me.lblPantau.Text = "-"
        Me.lblPantau.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblPantau.Font = New System.Drawing.Font("Segoe UI", 15!, System.Drawing.FontStyle.Bold)
        Me.lblPantau.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblPantau.Name = "lblPantau"
        Me.grpWindows.Text = "Tersambung ke jaringan sejak (catatan Windows)"
        Me.grpWindows.Dock = System.Windows.Forms.DockStyle.Top
        Me.grpWindows.Height = 92
        Me.grpWindows.Padding = New System.Windows.Forms.Padding(10)
        Me.grpWindows.Name = "grpWindows"
        Me.lblWindows.Text = "-"
        Me.lblWindows.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblWindows.Font = New System.Drawing.Font("Segoe UI", 15!, System.Drawing.FontStyle.Bold)
        Me.lblWindows.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblWindows.Name = "lblWindows"
        Me.grpNyala.Text = "Komputer menyala selama"
        Me.grpNyala.Dock = System.Windows.Forms.DockStyle.Top
        Me.grpNyala.Height = 92
        Me.grpNyala.Padding = New System.Windows.Forms.Padding(10)
        Me.grpNyala.Name = "grpNyala"
        Me.lblNyala.Text = "-"
        Me.lblNyala.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblNyala.Font = New System.Drawing.Font("Segoe UI", 15!, System.Drawing.FontStyle.Bold)
        Me.lblNyala.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblNyala.Name = "lblNyala"
        Me.lblJudul.Text = "Lama Aktif ke Internet"
        Me.lblJudul.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblJudul.Height = 56
        Me.lblJudul.Font = New System.Drawing.Font("Segoe UI", 16!, System.Drawing.FontStyle.Bold)
        Me.lblJudul.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblJudul.BackColor = System.Drawing.Color.SteelBlue
        Me.lblJudul.ForeColor = System.Drawing.Color.White
        Me.lblJudul.Name = "lblJudul"
        Me.tmrSegar.Interval = 1000
        Me.Controls.Add(Me.pnlInfo)
        Me.pnlInfo.Controls.Add(Me.lblInfo)
        Me.Controls.Add(Me.flpAksi)
        Me.flpAksi.Controls.Add(Me.btnReset)
        Me.flpAksi.Controls.Add(Me.btnTutup)
        Me.Controls.Add(Me.grpPantau)
        Me.grpPantau.Controls.Add(Me.lblPantau)
        Me.Controls.Add(Me.grpWindows)
        Me.grpWindows.Controls.Add(Me.lblWindows)
        Me.Controls.Add(Me.grpNyala)
        Me.grpNyala.Controls.Add(Me.lblNyala)
        Me.Controls.Add(Me.lblJudul)
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.ClientSize = New System.Drawing.Size(560, 520)
        Me.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Regular)
        Me.Name = "FormDurasi"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Lama Aktif ke Internet"
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents pnlInfo As System.Windows.Forms.Panel
    Friend WithEvents lblInfo As System.Windows.Forms.Label
    Friend WithEvents flpAksi As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents btnReset As System.Windows.Forms.Button
    Friend WithEvents btnTutup As System.Windows.Forms.Button
    Friend WithEvents grpPantau As System.Windows.Forms.GroupBox
    Friend WithEvents lblPantau As System.Windows.Forms.Label
    Friend WithEvents grpWindows As System.Windows.Forms.GroupBox
    Friend WithEvents lblWindows As System.Windows.Forms.Label
    Friend WithEvents grpNyala As System.Windows.Forms.GroupBox
    Friend WithEvents lblNyala As System.Windows.Forms.Label
    Friend WithEvents lblJudul As System.Windows.Forms.Label
    Friend WithEvents tmrSegar As System.Windows.Forms.Timer
End Class

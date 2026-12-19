<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormUtama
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
        Me.grpNavigasi = New System.Windows.Forms.GroupBox()
        Me.flpTombol = New System.Windows.Forms.FlowLayoutPanel()
        Me.btnKecepatan = New System.Windows.Forms.Button()
        Me.btnDurasi = New System.Windows.Forms.Button()
        Me.btnPerangkat = New System.Windows.Forms.Button()
        Me.lblJudul = New System.Windows.Forms.Label()
        Me.stsUtama = New System.Windows.Forms.StatusStrip()
        Me.tslStatus = New System.Windows.Forms.ToolStripStatusLabel()
        Me.tslJam = New System.Windows.Forms.ToolStripStatusLabel()
        Me.mnuUtama = New System.Windows.Forms.MenuStrip()
        Me.mnuFile = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuPengaturan = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuKeluar = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuHalaman = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuKecepatan = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuDurasi = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuPerangkat = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuBantuan = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuTentang = New System.Windows.Forms.ToolStripMenuItem()
        Me.tmrJam = New System.Windows.Forms.Timer(Me.components)
        Me.SuspendLayout()
        Me.grpNavigasi.Text = "Pilih Halaman"
        Me.grpNavigasi.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grpNavigasi.Padding = New System.Windows.Forms.Padding(16)
        Me.grpNavigasi.Name = "grpNavigasi"
        Me.flpTombol.Dock = System.Windows.Forms.DockStyle.Fill
        Me.flpTombol.FlowDirection = System.Windows.Forms.FlowDirection.TopDown
        Me.flpTombol.Padding = New System.Windows.Forms.Padding(100, 20, 0, 0)
        Me.flpTombol.Name = "flpTombol"
        Me.btnKecepatan.Text = "Kecepatan Koneksi"
        Me.btnKecepatan.Size = New System.Drawing.Size(300, 52)
        Me.btnKecepatan.UseVisualStyleBackColor = True
        Me.btnKecepatan.Name = "btnKecepatan"
        Me.btnDurasi.Text = "Lama Aktif ke Internet"
        Me.btnDurasi.Size = New System.Drawing.Size(300, 52)
        Me.btnDurasi.UseVisualStyleBackColor = True
        Me.btnDurasi.Name = "btnDurasi"
        Me.btnPerangkat.Text = "Perangkat di Jaringan"
        Me.btnPerangkat.Size = New System.Drawing.Size(300, 52)
        Me.btnPerangkat.UseVisualStyleBackColor = True
        Me.btnPerangkat.Name = "btnPerangkat"
        Me.lblJudul.Text = "MONITOR JARINGAN"
        Me.lblJudul.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblJudul.Height = 56
        Me.lblJudul.Font = New System.Drawing.Font("Segoe UI", 16!, System.Drawing.FontStyle.Bold)
        Me.lblJudul.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblJudul.BackColor = System.Drawing.Color.SteelBlue
        Me.lblJudul.ForeColor = System.Drawing.Color.White
        Me.lblJudul.Name = "lblJudul"
        Me.stsUtama.Name = "stsUtama"
        Me.tslStatus.Text = "Memeriksa..."
        Me.tslStatus.Spring = True
        Me.tslStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.tslStatus.Name = "tslStatus"
        Me.tslJam.Text = "00:00:00"
        Me.tslJam.Name = "tslJam"
        Me.mnuUtama.Name = "mnuUtama"
        Me.mnuFile.Text = "&File"
        Me.mnuFile.Name = "mnuFile"
        Me.mnuPengaturan.Text = "&Pengaturan..."
        Me.mnuPengaturan.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.P), System.Windows.Forms.Keys)
        Me.mnuPengaturan.Name = "mnuPengaturan"
        Me.mnuKeluar.Text = "&Keluar"
        Me.mnuKeluar.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.Q), System.Windows.Forms.Keys)
        Me.mnuKeluar.Name = "mnuKeluar"
        Me.mnuHalaman.Text = "&Halaman"
        Me.mnuHalaman.Name = "mnuHalaman"
        Me.mnuKecepatan.Text = "Kecepatan Koneksi"
        Me.mnuKecepatan.ShortcutKeys = System.Windows.Forms.Keys.F1
        Me.mnuKecepatan.Name = "mnuKecepatan"
        Me.mnuDurasi.Text = "Lama Aktif ke Internet"
        Me.mnuDurasi.ShortcutKeys = System.Windows.Forms.Keys.F2
        Me.mnuDurasi.Name = "mnuDurasi"
        Me.mnuPerangkat.Text = "Perangkat di Jaringan"
        Me.mnuPerangkat.ShortcutKeys = System.Windows.Forms.Keys.F3
        Me.mnuPerangkat.Name = "mnuPerangkat"
        Me.mnuBantuan.Text = "&Bantuan"
        Me.mnuBantuan.Name = "mnuBantuan"
        Me.mnuTentang.Text = "&Tentang"
        Me.mnuTentang.Name = "mnuTentang"
        Me.tmrJam.Interval = 1000
        Me.Controls.Add(Me.grpNavigasi)
        Me.grpNavigasi.Controls.Add(Me.flpTombol)
        Me.flpTombol.Controls.Add(Me.btnKecepatan)
        Me.flpTombol.Controls.Add(Me.btnDurasi)
        Me.flpTombol.Controls.Add(Me.btnPerangkat)
        Me.Controls.Add(Me.lblJudul)
        Me.Controls.Add(Me.stsUtama)
        Me.stsUtama.Items.Add(Me.tslStatus)
        Me.stsUtama.Items.Add(Me.tslJam)
        Me.Controls.Add(Me.mnuUtama)
        Me.mnuUtama.Items.Add(Me.mnuFile)
        Me.mnuFile.DropDownItems.Add(Me.mnuPengaturan)
        Me.mnuFile.DropDownItems.Add(Me.mnuKeluar)
        Me.mnuUtama.Items.Add(Me.mnuHalaman)
        Me.mnuHalaman.DropDownItems.Add(Me.mnuKecepatan)
        Me.mnuHalaman.DropDownItems.Add(Me.mnuDurasi)
        Me.mnuHalaman.DropDownItems.Add(Me.mnuPerangkat)
        Me.mnuUtama.Items.Add(Me.mnuBantuan)
        Me.mnuBantuan.DropDownItems.Add(Me.mnuTentang)
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.ClientSize = New System.Drawing.Size(560, 430)
        Me.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Regular)
        Me.Name = "FormUtama"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Monitor Jaringan"
        Me.MainMenuStrip = Me.mnuUtama
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents grpNavigasi As System.Windows.Forms.GroupBox
    Friend WithEvents flpTombol As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents btnKecepatan As System.Windows.Forms.Button
    Friend WithEvents btnDurasi As System.Windows.Forms.Button
    Friend WithEvents btnPerangkat As System.Windows.Forms.Button
    Friend WithEvents lblJudul As System.Windows.Forms.Label
    Friend WithEvents stsUtama As System.Windows.Forms.StatusStrip
    Friend WithEvents tslStatus As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents tslJam As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents mnuUtama As System.Windows.Forms.MenuStrip
    Friend WithEvents mnuFile As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuPengaturan As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuKeluar As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuHalaman As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuKecepatan As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuDurasi As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuPerangkat As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuBantuan As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuTentang As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents tmrJam As System.Windows.Forms.Timer
End Class

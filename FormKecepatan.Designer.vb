<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormKecepatan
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
        Me.tabUtama = New System.Windows.Forms.TabControl()
        Me.tabTes = New System.Windows.Forms.TabPage()
        Me.tabRiwayat = New System.Windows.Forms.TabPage()
        Me.grpHasil = New System.Windows.Forms.GroupBox()
        Me.tlpHasil = New System.Windows.Forms.TableLayoutPanel()
        Me.lblK1 = New System.Windows.Forms.Label()
        Me.lblAdapter = New System.Windows.Forms.Label()
        Me.lblK2 = New System.Windows.Forms.Label()
        Me.lblLink = New System.Windows.Forms.Label()
        Me.lblK3 = New System.Windows.Forms.Label()
        Me.lblPing = New System.Windows.Forms.Label()
        Me.lblK4 = New System.Windows.Forms.Label()
        Me.lblDownload = New System.Windows.Forms.Label()
        Me.lblK5 = New System.Windows.Forms.Label()
        Me.lblUpload = New System.Windows.Forms.Label()
        Me.lblK6 = New System.Windows.Forms.Label()
        Me.lblKualitas = New System.Windows.Forms.Label()
        Me.prgTes = New System.Windows.Forms.ProgressBar()
        Me.flpOpsi = New System.Windows.Forms.FlowLayoutPanel()
        Me.lblUkuran = New System.Windows.Forms.Label()
        Me.cboUkuran = New System.Windows.Forms.ComboBox()
        Me.chkUpload = New System.Windows.Forms.CheckBox()
        Me.btnMulai = New System.Windows.Forms.Button()
        Me.btnBatal = New System.Windows.Forms.Button()
        Me.lstRiwayat = New System.Windows.Forms.ListBox()
        Me.btnHapus = New System.Windows.Forms.Button()
        Me.lblJudul = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        Me.tabUtama.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tabUtama.Name = "tabUtama"
        Me.tabTes.Text = "Tes Kecepatan"
        Me.tabTes.UseVisualStyleBackColor = True
        Me.tabTes.Name = "tabTes"
        Me.tabRiwayat.Text = "Riwayat"
        Me.tabRiwayat.UseVisualStyleBackColor = True
        Me.tabRiwayat.Name = "tabRiwayat"
        Me.grpHasil.Text = "Hasil Pengukuran"
        Me.grpHasil.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grpHasil.Padding = New System.Windows.Forms.Padding(12)
        Me.grpHasil.Name = "grpHasil"
        Me.tlpHasil.Dock = System.Windows.Forms.DockStyle.Top
        Me.tlpHasil.Height = 210
        Me.tlpHasil.ColumnCount = 2
        Me.tlpHasil.RowCount = 6
        Me.tlpHasil.Name = "tlpHasil"
        Me.lblK1.Text = "Adapter aktif"
        Me.lblK1.AutoSize = True
        Me.lblK1.Name = "lblK1"
        Me.lblAdapter.Text = "-"
        Me.lblAdapter.AutoSize = True
        Me.lblAdapter.Name = "lblAdapter"
        Me.lblK2.Text = "Kecepatan link"
        Me.lblK2.AutoSize = True
        Me.lblK2.Name = "lblK2"
        Me.lblLink.Text = "-"
        Me.lblLink.AutoSize = True
        Me.lblLink.Name = "lblLink"
        Me.lblK3.Text = "Ping (latensi)"
        Me.lblK3.AutoSize = True
        Me.lblK3.Name = "lblK3"
        Me.lblPing.Text = "-"
        Me.lblPing.AutoSize = True
        Me.lblPing.Name = "lblPing"
        Me.lblK4.Text = "Download"
        Me.lblK4.AutoSize = True
        Me.lblK4.Name = "lblK4"
        Me.lblDownload.Text = "-"
        Me.lblDownload.AutoSize = True
        Me.lblDownload.Font = New System.Drawing.Font("Segoe UI", 12!, System.Drawing.FontStyle.Bold)
        Me.lblDownload.Name = "lblDownload"
        Me.lblK5.Text = "Upload"
        Me.lblK5.AutoSize = True
        Me.lblK5.Name = "lblK5"
        Me.lblUpload.Text = "-"
        Me.lblUpload.AutoSize = True
        Me.lblUpload.Font = New System.Drawing.Font("Segoe UI", 12!, System.Drawing.FontStyle.Bold)
        Me.lblUpload.Name = "lblUpload"
        Me.lblK6.Text = "Kualitas"
        Me.lblK6.AutoSize = True
        Me.lblK6.Name = "lblK6"
        Me.lblKualitas.Text = "-"
        Me.lblKualitas.AutoSize = True
        Me.lblKualitas.Name = "lblKualitas"
        Me.prgTes.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.prgTes.Height = 22
        Me.prgTes.Name = "prgTes"
        Me.flpOpsi.Dock = System.Windows.Forms.DockStyle.Top
        Me.flpOpsi.Padding = New System.Windows.Forms.Padding(8)
        Me.flpOpsi.Height = 56
        Me.flpOpsi.Name = "flpOpsi"
        Me.lblUkuran.Text = "Ukuran data:"
        Me.lblUkuran.AutoSize = True
        Me.lblUkuran.Margin = New System.Windows.Forms.Padding(6)
        Me.lblUkuran.Name = "lblUkuran"
        Me.cboUkuran.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboUkuran.Width = 90
        Me.cboUkuran.Name = "cboUkuran"
        Me.chkUpload.Text = "Tes upload"
        Me.chkUpload.Checked = True
        Me.chkUpload.AutoSize = True
        Me.chkUpload.Margin = New System.Windows.Forms.Padding(6)
        Me.chkUpload.Name = "chkUpload"
        Me.btnMulai.Text = "Mulai Tes"
        Me.btnMulai.Size = New System.Drawing.Size(110, 32)
        Me.btnMulai.UseVisualStyleBackColor = True
        Me.btnMulai.Name = "btnMulai"
        Me.btnBatal.Text = "Batal"
        Me.btnBatal.Size = New System.Drawing.Size(90, 32)
        Me.btnBatal.UseVisualStyleBackColor = True
        Me.btnBatal.Enabled = False
        Me.btnBatal.Name = "btnBatal"
        Me.lstRiwayat.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lstRiwayat.HorizontalScrollbar = True
        Me.lstRiwayat.Name = "lstRiwayat"
        Me.btnHapus.Text = "Hapus Riwayat"
        Me.btnHapus.Size = New System.Drawing.Size(150, 36)
        Me.btnHapus.UseVisualStyleBackColor = True
        Me.btnHapus.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.btnHapus.Name = "btnHapus"
        Me.lblJudul.Text = "Kecepatan Koneksi"
        Me.lblJudul.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblJudul.Height = 56
        Me.lblJudul.Font = New System.Drawing.Font("Segoe UI", 16!, System.Drawing.FontStyle.Bold)
        Me.lblJudul.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblJudul.BackColor = System.Drawing.Color.SteelBlue
        Me.lblJudul.ForeColor = System.Drawing.Color.White
        Me.lblJudul.Name = "lblJudul"
        Me.Controls.Add(Me.tabUtama)
        Me.tabUtama.Controls.Add(Me.tabTes)
        Me.tabUtama.Controls.Add(Me.tabRiwayat)
        Me.tabTes.Controls.Add(Me.grpHasil)
        Me.grpHasil.Controls.Add(Me.tlpHasil)
        Me.tlpHasil.Controls.Add(Me.lblK1, 0, 0)
        Me.tlpHasil.Controls.Add(Me.lblAdapter, 1, 0)
        Me.tlpHasil.Controls.Add(Me.lblK2, 0, 1)
        Me.tlpHasil.Controls.Add(Me.lblLink, 1, 1)
        Me.tlpHasil.Controls.Add(Me.lblK3, 0, 2)
        Me.tlpHasil.Controls.Add(Me.lblPing, 1, 2)
        Me.tlpHasil.Controls.Add(Me.lblK4, 0, 3)
        Me.tlpHasil.Controls.Add(Me.lblDownload, 1, 3)
        Me.tlpHasil.Controls.Add(Me.lblK5, 0, 4)
        Me.tlpHasil.Controls.Add(Me.lblUpload, 1, 4)
        Me.tlpHasil.Controls.Add(Me.lblK6, 0, 5)
        Me.tlpHasil.Controls.Add(Me.lblKualitas, 1, 5)
        Me.tabTes.Controls.Add(Me.prgTes)
        Me.tabTes.Controls.Add(Me.flpOpsi)
        Me.flpOpsi.Controls.Add(Me.lblUkuran)
        Me.flpOpsi.Controls.Add(Me.cboUkuran)
        Me.flpOpsi.Controls.Add(Me.chkUpload)
        Me.flpOpsi.Controls.Add(Me.btnMulai)
        Me.flpOpsi.Controls.Add(Me.btnBatal)
        Me.tabRiwayat.Controls.Add(Me.lstRiwayat)
        Me.tabRiwayat.Controls.Add(Me.btnHapus)
        Me.Controls.Add(Me.lblJudul)
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.ClientSize = New System.Drawing.Size(620, 520)
        Me.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Regular)
        Me.Name = "FormKecepatan"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Kecepatan Koneksi"
        Me.tlpHasil.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150.0!))
        Me.tlpHasil.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpHasil.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tlpHasil.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tlpHasil.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tlpHasil.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tlpHasil.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tlpHasil.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents tabUtama As System.Windows.Forms.TabControl
    Friend WithEvents tabTes As System.Windows.Forms.TabPage
    Friend WithEvents tabRiwayat As System.Windows.Forms.TabPage
    Friend WithEvents grpHasil As System.Windows.Forms.GroupBox
    Friend WithEvents tlpHasil As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents lblK1 As System.Windows.Forms.Label
    Friend WithEvents lblAdapter As System.Windows.Forms.Label
    Friend WithEvents lblK2 As System.Windows.Forms.Label
    Friend WithEvents lblLink As System.Windows.Forms.Label
    Friend WithEvents lblK3 As System.Windows.Forms.Label
    Friend WithEvents lblPing As System.Windows.Forms.Label
    Friend WithEvents lblK4 As System.Windows.Forms.Label
    Friend WithEvents lblDownload As System.Windows.Forms.Label
    Friend WithEvents lblK5 As System.Windows.Forms.Label
    Friend WithEvents lblUpload As System.Windows.Forms.Label
    Friend WithEvents lblK6 As System.Windows.Forms.Label
    Friend WithEvents lblKualitas As System.Windows.Forms.Label
    Friend WithEvents prgTes As System.Windows.Forms.ProgressBar
    Friend WithEvents flpOpsi As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents lblUkuran As System.Windows.Forms.Label
    Friend WithEvents cboUkuran As System.Windows.Forms.ComboBox
    Friend WithEvents chkUpload As System.Windows.Forms.CheckBox
    Friend WithEvents btnMulai As System.Windows.Forms.Button
    Friend WithEvents btnBatal As System.Windows.Forms.Button
    Friend WithEvents lstRiwayat As System.Windows.Forms.ListBox
    Friend WithEvents btnHapus As System.Windows.Forms.Button
    Friend WithEvents lblJudul As System.Windows.Forms.Label
End Class

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormPerangkat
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
        Me.dgvPerangkat = New System.Windows.Forms.DataGridView()
        Me.flpAksi = New System.Windows.Forms.FlowLayoutPanel()
        Me.btnPindai = New System.Windows.Forms.Button()
        Me.btnStop = New System.Windows.Forms.Button()
        Me.btnEkspor = New System.Windows.Forms.Button()
        Me.lblSubnet = New System.Windows.Forms.Label()
        Me.prgPindai = New System.Windows.Forms.ProgressBar()
        Me.stsPerangkat = New System.Windows.Forms.StatusStrip()
        Me.tslJumlah = New System.Windows.Forms.ToolStripStatusLabel()
        Me.lblJudul = New System.Windows.Forms.Label()
        Me.cmsPerangkat = New System.Windows.Forms.ContextMenuStrip()
        Me.mnuSalinIp = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuDetail = New System.Windows.Forms.ToolStripMenuItem()
        Me.SuspendLayout()
        Me.dgvPerangkat.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvPerangkat.ReadOnly = True
        Me.dgvPerangkat.AllowUserToAddRows = False
        Me.dgvPerangkat.AllowUserToDeleteRows = False
        Me.dgvPerangkat.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvPerangkat.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvPerangkat.RowHeadersVisible = False
        Me.dgvPerangkat.Name = "dgvPerangkat"
        Me.flpAksi.Dock = System.Windows.Forms.DockStyle.Top
        Me.flpAksi.Padding = New System.Windows.Forms.Padding(8)
        Me.flpAksi.Height = 56
        Me.flpAksi.Name = "flpAksi"
        Me.btnPindai.Text = "Pindai Jaringan"
        Me.btnPindai.Size = New System.Drawing.Size(140, 32)
        Me.btnPindai.UseVisualStyleBackColor = True
        Me.btnPindai.Name = "btnPindai"
        Me.btnStop.Text = "Hentikan"
        Me.btnStop.Size = New System.Drawing.Size(100, 32)
        Me.btnStop.UseVisualStyleBackColor = True
        Me.btnStop.Enabled = False
        Me.btnStop.Name = "btnStop"
        Me.btnEkspor.Text = "Simpan CSV"
        Me.btnEkspor.Size = New System.Drawing.Size(110, 32)
        Me.btnEkspor.UseVisualStyleBackColor = True
        Me.btnEkspor.Name = "btnEkspor"
        Me.lblSubnet.Text = "-"
        Me.lblSubnet.AutoSize = True
        Me.lblSubnet.Margin = New System.Windows.Forms.Padding(8)
        Me.lblSubnet.Name = "lblSubnet"
        Me.prgPindai.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.prgPindai.Height = 20
        Me.prgPindai.Name = "prgPindai"
        Me.stsPerangkat.Name = "stsPerangkat"
        Me.tslJumlah.Text = "Belum dipindai"
        Me.tslJumlah.Name = "tslJumlah"
        Me.lblJudul.Text = "Perangkat Aktif di Jaringan"
        Me.lblJudul.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblJudul.Height = 56
        Me.lblJudul.Font = New System.Drawing.Font("Segoe UI", 16!, System.Drawing.FontStyle.Bold)
        Me.lblJudul.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblJudul.BackColor = System.Drawing.Color.SteelBlue
        Me.lblJudul.ForeColor = System.Drawing.Color.White
        Me.lblJudul.Name = "lblJudul"
        Me.cmsPerangkat.Name = "cmsPerangkat"
        Me.mnuSalinIp.Text = "Salin alamat IP"
        Me.mnuSalinIp.Name = "mnuSalinIp"
        Me.mnuDetail.Text = "Lihat detail"
        Me.mnuDetail.Name = "mnuDetail"
        Me.Controls.Add(Me.dgvPerangkat)
        Me.Controls.Add(Me.flpAksi)
        Me.flpAksi.Controls.Add(Me.btnPindai)
        Me.flpAksi.Controls.Add(Me.btnStop)
        Me.flpAksi.Controls.Add(Me.btnEkspor)
        Me.flpAksi.Controls.Add(Me.lblSubnet)
        Me.Controls.Add(Me.prgPindai)
        Me.Controls.Add(Me.stsPerangkat)
        Me.stsPerangkat.Items.Add(Me.tslJumlah)
        Me.Controls.Add(Me.lblJudul)
        Me.cmsPerangkat.Items.Add(Me.mnuSalinIp)
        Me.cmsPerangkat.Items.Add(Me.mnuDetail)
        Me.dgvPerangkat.ContextMenuStrip = Me.cmsPerangkat
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.ClientSize = New System.Drawing.Size(760, 500)
        Me.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Regular)
        Me.Name = "FormPerangkat"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Perangkat di Jaringan"
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents dgvPerangkat As System.Windows.Forms.DataGridView
    Friend WithEvents flpAksi As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents btnPindai As System.Windows.Forms.Button
    Friend WithEvents btnStop As System.Windows.Forms.Button
    Friend WithEvents btnEkspor As System.Windows.Forms.Button
    Friend WithEvents lblSubnet As System.Windows.Forms.Label
    Friend WithEvents prgPindai As System.Windows.Forms.ProgressBar
    Friend WithEvents stsPerangkat As System.Windows.Forms.StatusStrip
    Friend WithEvents tslJumlah As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents lblJudul As System.Windows.Forms.Label
    Friend WithEvents cmsPerangkat As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents mnuSalinIp As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuDetail As System.Windows.Forms.ToolStripMenuItem
End Class

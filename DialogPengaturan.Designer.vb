<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class DialogPengaturan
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
        Me.tlpIsi = New System.Windows.Forms.TableLayoutPanel()
        Me.lblHost = New System.Windows.Forms.Label()
        Me.txtHost = New System.Windows.Forms.TextBox()
        Me.lblTimeout = New System.Windows.Forms.Label()
        Me.numTimeout = New System.Windows.Forms.NumericUpDown()
        Me.lblInterval = New System.Windows.Forms.Label()
        Me.numInterval = New System.Windows.Forms.NumericUpDown()
        Me.flpTombol = New System.Windows.Forms.FlowLayoutPanel()
        Me.btnBatal = New System.Windows.Forms.Button()
        Me.btnSimpan = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        Me.tlpIsi.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpIsi.ColumnCount = 2
        Me.tlpIsi.RowCount = 3
        Me.tlpIsi.Padding = New System.Windows.Forms.Padding(12)
        Me.tlpIsi.Name = "tlpIsi"
        Me.lblHost.Text = "Host untuk ping"
        Me.lblHost.AutoSize = True
        Me.lblHost.Name = "lblHost"
        Me.txtHost.Width = 180
        Me.txtHost.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtHost.Name = "txtHost"
        Me.lblTimeout.Text = "Timeout ping (ms)"
        Me.lblTimeout.AutoSize = True
        Me.lblTimeout.Name = "lblTimeout"
        Me.numTimeout.Minimum = New Decimal(200)
        Me.numTimeout.Maximum = New Decimal(5000)
        Me.numTimeout.Value = New Decimal(200)
        Me.numTimeout.Width = 180
        Me.numTimeout.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.numTimeout.Name = "numTimeout"
        Me.lblInterval.Text = "Cek internet tiap (detik)"
        Me.lblInterval.AutoSize = True
        Me.lblInterval.Name = "lblInterval"
        Me.numInterval.Minimum = New Decimal(2)
        Me.numInterval.Maximum = New Decimal(60)
        Me.numInterval.Value = New Decimal(2)
        Me.numInterval.Width = 180
        Me.numInterval.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.numInterval.Name = "numInterval"
        Me.flpTombol.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.flpTombol.Padding = New System.Windows.Forms.Padding(8)
        Me.flpTombol.Height = 56
        Me.flpTombol.Name = "flpTombol"
        Me.btnBatal.Text = "Batal"
        Me.btnBatal.Size = New System.Drawing.Size(90, 32)
        Me.btnBatal.UseVisualStyleBackColor = True
        Me.btnBatal.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btnBatal.Name = "btnBatal"
        Me.btnSimpan.Text = "Simpan"
        Me.btnSimpan.Size = New System.Drawing.Size(90, 32)
        Me.btnSimpan.UseVisualStyleBackColor = True
        Me.btnSimpan.Name = "btnSimpan"
        Me.Controls.Add(Me.tlpIsi)
        Me.tlpIsi.Controls.Add(Me.lblHost, 0, 0)
        Me.tlpIsi.Controls.Add(Me.txtHost, 1, 0)
        Me.tlpIsi.Controls.Add(Me.lblTimeout, 0, 1)
        Me.tlpIsi.Controls.Add(Me.numTimeout, 1, 1)
        Me.tlpIsi.Controls.Add(Me.lblInterval, 0, 2)
        Me.tlpIsi.Controls.Add(Me.numInterval, 1, 2)
        Me.Controls.Add(Me.flpTombol)
        Me.flpTombol.Controls.Add(Me.btnBatal)
        Me.flpTombol.Controls.Add(Me.btnSimpan)
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.ClientSize = New System.Drawing.Size(420, 220)
        Me.Font = New System.Drawing.Font("Segoe UI", 10!, System.Drawing.FontStyle.Regular)
        Me.Name = "DialogPengaturan"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Pengaturan"
        Me.flpTombol.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft
        Me.tlpIsi.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 190.0!))
        Me.tlpIsi.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpIsi.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36.0!))
        Me.tlpIsi.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36.0!))
        Me.tlpIsi.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36.0!))
        Me.AcceptButton = Me.btnSimpan
        Me.CancelButton = Me.btnBatal
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents tlpIsi As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents lblHost As System.Windows.Forms.Label
    Friend WithEvents txtHost As System.Windows.Forms.TextBox
    Friend WithEvents lblTimeout As System.Windows.Forms.Label
    Friend WithEvents numTimeout As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblInterval As System.Windows.Forms.Label
    Friend WithEvents numInterval As System.Windows.Forms.NumericUpDown
    Friend WithEvents flpTombol As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents btnBatal As System.Windows.Forms.Button
    Friend WithEvents btnSimpan As System.Windows.Forms.Button
End Class

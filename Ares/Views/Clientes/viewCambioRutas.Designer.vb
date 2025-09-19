<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class viewCambioRutas
    Inherits DevExpress.XtraEditors.XtraUserControl

    'UserControl overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.GroupControl1 = New DevExpress.XtraEditors.GroupControl()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        Me.cmbDiaOrigen = New System.Windows.Forms.ComboBox()
        Me.cmbVendedorOrigen = New System.Windows.Forms.ComboBox()
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl()
        Me.GroupControl3 = New DevExpress.XtraEditors.GroupControl()
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl()
        Me.cmbDiaDestino = New System.Windows.Forms.ComboBox()
        Me.cmbVendedorDestino = New System.Windows.Forms.ComboBox()
        Me.LabelControl4 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl5 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl6 = New DevExpress.XtraEditors.LabelControl()
        Me.btnGuardar = New DevExpress.XtraEditors.SimpleButton()
        Me.SimpleButton2 = New DevExpress.XtraEditors.SimpleButton()
        Me.btnAceptarTrue = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl7 = New DevExpress.XtraEditors.LabelControl()
        Me.lbTotalClientesOrigen = New DevExpress.XtraEditors.LabelControl()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl1.SuspendLayout()
        CType(Me.GroupControl3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl3.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupControl1
        '
        Me.GroupControl1.Controls.Add(Me.lbTotalClientesOrigen)
        Me.GroupControl1.Controls.Add(Me.LabelControl7)
        Me.GroupControl1.Controls.Add(Me.LabelControl1)
        Me.GroupControl1.Controls.Add(Me.cmbDiaOrigen)
        Me.GroupControl1.Controls.Add(Me.cmbVendedorOrigen)
        Me.GroupControl1.Controls.Add(Me.LabelControl2)
        Me.GroupControl1.Location = New System.Drawing.Point(18, 56)
        Me.GroupControl1.Name = "GroupControl1"
        Me.GroupControl1.Size = New System.Drawing.Size(432, 114)
        Me.GroupControl1.TabIndex = 0
        Me.GroupControl1.Text = "Ruta de Origen"
        '
        'LabelControl1
        '
        Me.LabelControl1.Location = New System.Drawing.Point(19, 42)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(79, 13)
        Me.LabelControl1.TabIndex = 4
        Me.LabelControl1.Text = "Vendedor Actual"
        '
        'cmbDiaOrigen
        '
        Me.cmbDiaOrigen.FormattingEnabled = True
        Me.cmbDiaOrigen.Items.AddRange(New Object() {"LUNES", "MARTES", "MIERCOLES", "JUEVES", "VIERNES", "SABADO", "DOMINGO", "OTROS"})
        Me.cmbDiaOrigen.Location = New System.Drawing.Point(290, 61)
        Me.cmbDiaOrigen.Name = "cmbDiaOrigen"
        Me.cmbDiaOrigen.Size = New System.Drawing.Size(110, 21)
        Me.cmbDiaOrigen.TabIndex = 3
        '
        'cmbVendedorOrigen
        '
        Me.cmbVendedorOrigen.FormattingEnabled = True
        Me.cmbVendedorOrigen.Location = New System.Drawing.Point(19, 61)
        Me.cmbVendedorOrigen.Name = "cmbVendedorOrigen"
        Me.cmbVendedorOrigen.Size = New System.Drawing.Size(254, 21)
        Me.cmbVendedorOrigen.TabIndex = 2
        '
        'LabelControl2
        '
        Me.LabelControl2.Location = New System.Drawing.Point(290, 42)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(62, 13)
        Me.LabelControl2.TabIndex = 1
        Me.LabelControl2.Text = "Dia de Visita:"
        '
        'GroupControl3
        '
        Me.GroupControl3.Controls.Add(Me.LabelControl3)
        Me.GroupControl3.Controls.Add(Me.cmbDiaDestino)
        Me.GroupControl3.Controls.Add(Me.cmbVendedorDestino)
        Me.GroupControl3.Controls.Add(Me.LabelControl4)
        Me.GroupControl3.Location = New System.Drawing.Point(18, 235)
        Me.GroupControl3.Name = "GroupControl3"
        Me.GroupControl3.Size = New System.Drawing.Size(432, 114)
        Me.GroupControl3.TabIndex = 2
        Me.GroupControl3.Text = "Ruta de Destino"
        '
        'LabelControl3
        '
        Me.LabelControl3.Location = New System.Drawing.Point(19, 42)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(80, 13)
        Me.LabelControl3.TabIndex = 4
        Me.LabelControl3.Text = "Vendedor Nuevo"
        '
        'cmbDiaDestino
        '
        Me.cmbDiaDestino.FormattingEnabled = True
        Me.cmbDiaDestino.Items.AddRange(New Object() {"LUNES", "MARTES", "MIERCOLES", "JUEVES", "VIERNES", "SABADO", "DOMINGO", "OTROS"})
        Me.cmbDiaDestino.Location = New System.Drawing.Point(290, 61)
        Me.cmbDiaDestino.Name = "cmbDiaDestino"
        Me.cmbDiaDestino.Size = New System.Drawing.Size(110, 21)
        Me.cmbDiaDestino.TabIndex = 3
        '
        'cmbVendedorDestino
        '
        Me.cmbVendedorDestino.FormattingEnabled = True
        Me.cmbVendedorDestino.Location = New System.Drawing.Point(19, 61)
        Me.cmbVendedorDestino.Name = "cmbVendedorDestino"
        Me.cmbVendedorDestino.Size = New System.Drawing.Size(254, 21)
        Me.cmbVendedorDestino.TabIndex = 2
        '
        'LabelControl4
        '
        Me.LabelControl4.Location = New System.Drawing.Point(290, 42)
        Me.LabelControl4.Name = "LabelControl4"
        Me.LabelControl4.Size = New System.Drawing.Size(62, 13)
        Me.LabelControl4.TabIndex = 1
        Me.LabelControl4.Text = "Dia de Visita:"
        '
        'LabelControl5
        '
        Me.LabelControl5.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl5.Location = New System.Drawing.Point(162, 195)
        Me.LabelControl5.Name = "LabelControl5"
        Me.LabelControl5.Size = New System.Drawing.Size(288, 23)
        Me.LabelControl5.TabIndex = 3
        Me.LabelControl5.Text = "... y asignarla a este Vendedor"
        '
        'LabelControl6
        '
        Me.LabelControl6.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl6.Location = New System.Drawing.Point(18, 16)
        Me.LabelControl6.Name = "LabelControl6"
        Me.LabelControl6.Size = New System.Drawing.Size(194, 23)
        Me.LabelControl6.TabIndex = 4
        Me.LabelControl6.Text = "Cambiar esta Ruta..."
        '
        'btnGuardar
        '
        Me.btnGuardar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnGuardar.Image = Global.Ares.My.Resources.Resources.btExito1
        Me.btnGuardar.Location = New System.Drawing.Point(317, 388)
        Me.btnGuardar.Name = "btnGuardar"
        Me.btnGuardar.Size = New System.Drawing.Size(133, 55)
        Me.btnGuardar.TabIndex = 5
        Me.btnGuardar.Text = "CAMBIAR"
        '
        'SimpleButton2
        '
        Me.SimpleButton2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.SimpleButton2.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.SimpleButton2.Image = Global.Ares.My.Resources.Resources.bt20
        Me.SimpleButton2.Location = New System.Drawing.Point(136, 388)
        Me.SimpleButton2.Name = "SimpleButton2"
        Me.SimpleButton2.Size = New System.Drawing.Size(133, 55)
        Me.SimpleButton2.TabIndex = 6
        Me.SimpleButton2.Text = "CANCELAR"
        '
        'btnAceptarTrue
        '
        Me.btnAceptarTrue.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.btnAceptarTrue.Location = New System.Drawing.Point(372, 473)
        Me.btnAceptarTrue.Name = "btnAceptarTrue"
        Me.btnAceptarTrue.Size = New System.Drawing.Size(75, 23)
        Me.btnAceptarTrue.TabIndex = 7
        Me.btnAceptarTrue.TabStop = False
        Me.btnAceptarTrue.Text = "Aceptar true"
        '
        'LabelControl7
        '
        Me.LabelControl7.Location = New System.Drawing.Point(19, 93)
        Me.LabelControl7.Name = "LabelControl7"
        Me.LabelControl7.Size = New System.Drawing.Size(69, 13)
        Me.LabelControl7.TabIndex = 5
        Me.LabelControl7.Text = "Total Clientes:"
        '
        'lbTotalClientesOrigen
        '
        Me.lbTotalClientesOrigen.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbTotalClientesOrigen.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lbTotalClientesOrigen.Location = New System.Drawing.Point(94, 93)
        Me.lbTotalClientesOrigen.Name = "lbTotalClientesOrigen"
        Me.lbTotalClientesOrigen.Size = New System.Drawing.Size(12, 16)
        Me.lbTotalClientesOrigen.TabIndex = 6
        Me.lbTotalClientesOrigen.Text = "--"
        '
        'viewCambioRutas
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.btnAceptarTrue)
        Me.Controls.Add(Me.SimpleButton2)
        Me.Controls.Add(Me.btnGuardar)
        Me.Controls.Add(Me.LabelControl6)
        Me.Controls.Add(Me.LabelControl5)
        Me.Controls.Add(Me.GroupControl3)
        Me.Controls.Add(Me.GroupControl1)
        Me.Name = "viewCambioRutas"
        Me.Size = New System.Drawing.Size(500, 458)
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        Me.GroupControl1.PerformLayout()
        CType(Me.GroupControl3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl3.ResumeLayout(False)
        Me.GroupControl3.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents cmbDiaOrigen As ComboBox
    Friend WithEvents cmbVendedorOrigen As ComboBox
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents GroupControl3 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmbDiaDestino As ComboBox
    Friend WithEvents cmbVendedorDestino As ComboBox
    Friend WithEvents LabelControl4 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl5 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl6 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents btnGuardar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents SimpleButton2 As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnAceptarTrue As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents lbTotalClientesOrigen As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl7 As DevExpress.XtraEditors.LabelControl
End Class

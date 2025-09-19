<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class viewAsignarPickingPedido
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(viewAsignarPickingPedido))
        Me.cmbEmbarques = New System.Windows.Forms.ComboBox()
        Me.GroupControl1 = New DevExpress.XtraEditors.GroupControl()
        Me.btnQuitarEmbarque = New DevExpress.XtraEditors.SimpleButton()
        Me.btnEliminar = New DevExpress.XtraEditors.SimpleButton()
        Me.btnBloquear = New DevExpress.XtraEditors.SimpleButton()
        Me.SimpleButton1 = New DevExpress.XtraEditors.SimpleButton()
        Me.btnAceptar = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        Me.btnAceptarTrue = New DevExpress.XtraEditors.SimpleButton()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl1.SuspendLayout()
        Me.SuspendLayout()
        '
        'cmbEmbarques
        '
        Me.cmbEmbarques.Font = New System.Drawing.Font("Tahoma", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbEmbarques.FormattingEnabled = True
        Me.cmbEmbarques.Location = New System.Drawing.Point(20, 85)
        Me.cmbEmbarques.Name = "cmbEmbarques"
        Me.cmbEmbarques.Size = New System.Drawing.Size(754, 33)
        Me.cmbEmbarques.TabIndex = 0
        '
        'GroupControl1
        '
        Me.GroupControl1.Controls.Add(Me.btnQuitarEmbarque)
        Me.GroupControl1.Controls.Add(Me.btnEliminar)
        Me.GroupControl1.Controls.Add(Me.btnBloquear)
        Me.GroupControl1.Controls.Add(Me.SimpleButton1)
        Me.GroupControl1.Controls.Add(Me.btnAceptar)
        Me.GroupControl1.Controls.Add(Me.LabelControl1)
        Me.GroupControl1.Controls.Add(Me.cmbEmbarques)
        Me.GroupControl1.Location = New System.Drawing.Point(15, 14)
        Me.GroupControl1.Name = "GroupControl1"
        Me.GroupControl1.Size = New System.Drawing.Size(789, 338)
        Me.GroupControl1.TabIndex = 1
        Me.GroupControl1.Text = "Asignación de Embarques a Pedidos"
        '
        'btnQuitarEmbarque
        '
        Me.btnQuitarEmbarque.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnQuitarEmbarque.ImageOptions.Image = Global.Ares.My.Resources.Resources.btNuevo
        Me.btnQuitarEmbarque.Location = New System.Drawing.Point(582, 148)
        Me.btnQuitarEmbarque.Name = "btnQuitarEmbarque"
        Me.btnQuitarEmbarque.Size = New System.Drawing.Size(192, 63)
        Me.btnQuitarEmbarque.TabIndex = 7
        Me.btnQuitarEmbarque.Text = "QUITAR EMBARQUE"
        '
        'btnEliminar
        '
        Me.btnEliminar.Appearance.BackColor = System.Drawing.Color.Red
        Me.btnEliminar.Appearance.ForeColor = System.Drawing.Color.White
        Me.btnEliminar.Appearance.Options.UseBackColor = True
        Me.btnEliminar.Appearance.Options.UseForeColor = True
        Me.btnEliminar.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.btnEliminar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnEliminar.ImageOptions.Image = Global.Ares.My.Resources.Resources.delete
        Me.btnEliminar.Location = New System.Drawing.Point(633, 266)
        Me.btnEliminar.Name = "btnEliminar"
        Me.btnEliminar.Size = New System.Drawing.Size(141, 58)
        Me.btnEliminar.TabIndex = 6
        Me.btnEliminar.TabStop = False
        Me.btnEliminar.Text = "ELIMINAR"
        '
        'btnBloquear
        '
        Me.btnBloquear.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBloquear.ImageOptions.Image = CType(resources.GetObject("btnBloquear.ImageOptions.Image"), System.Drawing.Image)
        Me.btnBloquear.Location = New System.Drawing.Point(399, 263)
        Me.btnBloquear.Name = "btnBloquear"
        Me.btnBloquear.Size = New System.Drawing.Size(141, 63)
        Me.btnBloquear.TabIndex = 5
        Me.btnBloquear.Text = "Bloquear(ANULAR)"
        '
        'SimpleButton1
        '
        Me.SimpleButton1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.SimpleButton1.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.SimpleButton1.ImageOptions.Image = Global.Ares.My.Resources.Resources.bt20
        Me.SimpleButton1.Location = New System.Drawing.Point(161, 148)
        Me.SimpleButton1.Name = "SimpleButton1"
        Me.SimpleButton1.Size = New System.Drawing.Size(137, 63)
        Me.SimpleButton1.TabIndex = 4
        Me.SimpleButton1.Text = "CANCELAR"
        '
        'btnAceptar
        '
        Me.btnAceptar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnAceptar.ImageOptions.Image = Global.Ares.My.Resources.Resources.btExito
        Me.btnAceptar.Location = New System.Drawing.Point(332, 148)
        Me.btnAceptar.Name = "btnAceptar"
        Me.btnAceptar.Size = New System.Drawing.Size(192, 63)
        Me.btnAceptar.TabIndex = 3
        Me.btnAceptar.Text = "ASIGNAR"
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Location = New System.Drawing.Point(20, 58)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(173, 19)
        Me.LabelControl1.TabIndex = 1
        Me.LabelControl1.Text = "Seleccione un Embarque"
        '
        'btnAceptarTrue
        '
        Me.btnAceptarTrue.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.btnAceptarTrue.Location = New System.Drawing.Point(377, 265)
        Me.btnAceptarTrue.Name = "btnAceptarTrue"
        Me.btnAceptarTrue.Size = New System.Drawing.Size(75, 23)
        Me.btnAceptarTrue.TabIndex = 2
        Me.btnAceptarTrue.TabStop = False
        Me.btnAceptarTrue.Text = "Aceptar"
        '
        'viewAsignarPickingPedido
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.GroupControl1)
        Me.Controls.Add(Me.btnAceptarTrue)
        Me.Name = "viewAsignarPickingPedido"
        Me.Size = New System.Drawing.Size(825, 374)
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        Me.GroupControl1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents cmbEmbarques As ComboBox
    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents btnBloquear As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents SimpleButton1 As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnAceptar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents btnAceptarTrue As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnEliminar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnQuitarEmbarque As DevExpress.XtraEditors.SimpleButton
End Class

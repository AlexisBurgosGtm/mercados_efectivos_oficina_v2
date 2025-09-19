<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class view_formatos_formula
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(view_formatos_formula))
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        Me.lbFormato = New DevExpress.XtraEditors.LabelControl()
        Me.GroupControl1 = New DevExpress.XtraEditors.GroupControl()
        Me.btnAgregarPartida = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl7 = New DevExpress.XtraEditors.LabelControl()
        Me.cmbHaber = New System.Windows.Forms.ComboBox()
        Me.cmbDebe = New System.Windows.Forms.ComboBox()
        Me.LabelControl5 = New DevExpress.XtraEditors.LabelControl()
        Me.cmbDescuenta = New System.Windows.Forms.ComboBox()
        Me.LabelControl4 = New DevExpress.XtraEditors.LabelControl()
        Me.cmbCodcuenta = New System.Windows.Forms.ComboBox()
        Me.GroupControl2 = New DevExpress.XtraEditors.GroupControl()
        Me.gridCuentas = New DevExpress.XtraGrid.GridControl()
        Me.TblFormatoCuentasBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DS_Conta = New Ares.DS_CONTA()
        Me.GridViewCuentas = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.colID = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colEMPNIT = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCODFORMATO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCODCUENTA = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDESCUENTA = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDEBE = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colHABER = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCENTRO_COSTO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.SimpleButton1 = New DevExpress.XtraEditors.SimpleButton()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl1.SuspendLayout()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl2.SuspendLayout()
        CType(Me.gridCuentas, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblFormatoCuentasBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DS_Conta, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridViewCuentas, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl1.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Appearance.Options.UseForeColor = True
        Me.LabelControl1.Location = New System.Drawing.Point(30, 13)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(134, 23)
        Me.LabelControl1.TabIndex = 0
        Me.LabelControl1.Text = "Nomenclatura"
        '
        'lbFormato
        '
        Me.lbFormato.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbFormato.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lbFormato.Appearance.Options.UseFont = True
        Me.lbFormato.Appearance.Options.UseForeColor = True
        Me.lbFormato.Location = New System.Drawing.Point(30, 42)
        Me.lbFormato.Name = "lbFormato"
        Me.lbFormato.Size = New System.Drawing.Size(197, 23)
        Me.lbFormato.TabIndex = 1
        Me.lbFormato.Text = "Nombre del Formato"
        '
        'GroupControl1
        '
        Me.GroupControl1.Controls.Add(Me.btnAgregarPartida)
        Me.GroupControl1.Controls.Add(Me.LabelControl7)
        Me.GroupControl1.Controls.Add(Me.cmbHaber)
        Me.GroupControl1.Controls.Add(Me.cmbDebe)
        Me.GroupControl1.Controls.Add(Me.LabelControl5)
        Me.GroupControl1.Controls.Add(Me.cmbDescuenta)
        Me.GroupControl1.Controls.Add(Me.LabelControl4)
        Me.GroupControl1.Controls.Add(Me.cmbCodcuenta)
        Me.GroupControl1.Location = New System.Drawing.Point(12, 82)
        Me.GroupControl1.Name = "GroupControl1"
        Me.GroupControl1.Size = New System.Drawing.Size(1029, 119)
        Me.GroupControl1.TabIndex = 3
        Me.GroupControl1.Text = "Detalle de la Partida Contable"
        '
        'btnAgregarPartida
        '
        Me.btnAgregarPartida.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnAgregarPartida.ImageOptions.Image = CType(resources.GetObject("btnAgregarPartida.ImageOptions.Image"), System.Drawing.Image)
        Me.btnAgregarPartida.Location = New System.Drawing.Point(922, 55)
        Me.btnAgregarPartida.Name = "btnAgregarPartida"
        Me.btnAgregarPartida.Size = New System.Drawing.Size(96, 39)
        Me.btnAgregarPartida.TabIndex = 5
        Me.btnAgregarPartida.Text = "Agregar"
        '
        'LabelControl7
        '
        Me.LabelControl7.Location = New System.Drawing.Point(746, 47)
        Me.LabelControl7.Name = "LabelControl7"
        Me.LabelControl7.Size = New System.Drawing.Size(28, 13)
        Me.LabelControl7.TabIndex = 9
        Me.LabelControl7.Text = "Valor:"
        '
        'cmbHaber
        '
        Me.cmbHaber.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbHaber.FormattingEnabled = True
        Me.cmbHaber.Location = New System.Drawing.Point(746, 65)
        Me.cmbHaber.Name = "cmbHaber"
        Me.cmbHaber.Size = New System.Drawing.Size(165, 21)
        Me.cmbHaber.TabIndex = 4
        '
        'cmbDebe
        '
        Me.cmbDebe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbDebe.FormattingEnabled = True
        Me.cmbDebe.Items.AddRange(New Object() {"DEBE", "HABER"})
        Me.cmbDebe.Location = New System.Drawing.Point(572, 65)
        Me.cmbDebe.Name = "cmbDebe"
        Me.cmbDebe.Size = New System.Drawing.Size(165, 21)
        Me.cmbDebe.TabIndex = 3
        '
        'LabelControl5
        '
        Me.LabelControl5.Location = New System.Drawing.Point(195, 47)
        Me.LabelControl5.Name = "LabelControl5"
        Me.LabelControl5.Size = New System.Drawing.Size(90, 13)
        Me.LabelControl5.TabIndex = 5
        Me.LabelControl5.Text = "Nombre de Cuenta"
        '
        'cmbDescuenta
        '
        Me.cmbDescuenta.FormattingEnabled = True
        Me.cmbDescuenta.Location = New System.Drawing.Point(195, 65)
        Me.cmbDescuenta.Name = "cmbDescuenta"
        Me.cmbDescuenta.Size = New System.Drawing.Size(371, 21)
        Me.cmbDescuenta.TabIndex = 2
        '
        'LabelControl4
        '
        Me.LabelControl4.Location = New System.Drawing.Point(18, 47)
        Me.LabelControl4.Name = "LabelControl4"
        Me.LabelControl4.Size = New System.Drawing.Size(71, 13)
        Me.LabelControl4.TabIndex = 3
        Me.LabelControl4.Text = "Código Cuenta"
        '
        'cmbCodcuenta
        '
        Me.cmbCodcuenta.FormattingEnabled = True
        Me.cmbCodcuenta.Location = New System.Drawing.Point(18, 65)
        Me.cmbCodcuenta.Name = "cmbCodcuenta"
        Me.cmbCodcuenta.Size = New System.Drawing.Size(170, 21)
        Me.cmbCodcuenta.TabIndex = 1
        '
        'GroupControl2
        '
        Me.GroupControl2.Controls.Add(Me.gridCuentas)
        Me.GroupControl2.Location = New System.Drawing.Point(12, 210)
        Me.GroupControl2.Name = "GroupControl2"
        Me.GroupControl2.Size = New System.Drawing.Size(1029, 301)
        Me.GroupControl2.TabIndex = 4
        Me.GroupControl2.Text = "Detalle (Doble clic para quitar esta cuenta)"
        '
        'gridCuentas
        '
        Me.gridCuentas.DataSource = Me.TblFormatoCuentasBindingSource
        Me.gridCuentas.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gridCuentas.Location = New System.Drawing.Point(2, 22)
        Me.gridCuentas.MainView = Me.GridViewCuentas
        Me.gridCuentas.Name = "gridCuentas"
        Me.gridCuentas.Size = New System.Drawing.Size(1025, 277)
        Me.gridCuentas.TabIndex = 0
        Me.gridCuentas.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridViewCuentas})
        '
        'TblFormatoCuentasBindingSource
        '
        Me.TblFormatoCuentasBindingSource.DataMember = "tblFormatoCuentas"
        Me.TblFormatoCuentasBindingSource.DataSource = Me.DS_Conta
        '
        'DS_Conta
        '
        Me.DS_Conta.DataSetName = "DS_Conta"
        Me.DS_Conta.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'GridViewCuentas
        '
        Me.GridViewCuentas.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.colID, Me.colEMPNIT, Me.colCODFORMATO, Me.colCODCUENTA, Me.colDESCUENTA, Me.colDEBE, Me.colHABER, Me.colCENTRO_COSTO})
        Me.GridViewCuentas.GridControl = Me.gridCuentas
        Me.GridViewCuentas.Name = "GridViewCuentas"
        Me.GridViewCuentas.OptionsBehavior.Editable = False
        Me.GridViewCuentas.OptionsView.ShowGroupPanel = False
        '
        'colID
        '
        Me.colID.FieldName = "ID"
        Me.colID.Name = "colID"
        '
        'colEMPNIT
        '
        Me.colEMPNIT.FieldName = "EMPNIT"
        Me.colEMPNIT.Name = "colEMPNIT"
        '
        'colCODFORMATO
        '
        Me.colCODFORMATO.FieldName = "CODFORMATO"
        Me.colCODFORMATO.Name = "colCODFORMATO"
        '
        'colCODCUENTA
        '
        Me.colCODCUENTA.Caption = "CODIGO CUENTA"
        Me.colCODCUENTA.FieldName = "CODCUENTA"
        Me.colCODCUENTA.Name = "colCODCUENTA"
        Me.colCODCUENTA.Visible = True
        Me.colCODCUENTA.VisibleIndex = 0
        Me.colCODCUENTA.Width = 188
        '
        'colDESCUENTA
        '
        Me.colDESCUENTA.Caption = "DESCRIPCION"
        Me.colDESCUENTA.FieldName = "DESCUENTA"
        Me.colDESCUENTA.Name = "colDESCUENTA"
        Me.colDESCUENTA.Visible = True
        Me.colDESCUENTA.VisibleIndex = 1
        Me.colDESCUENTA.Width = 452
        '
        'colDEBE
        '
        Me.colDEBE.FieldName = "DEBE"
        Me.colDEBE.Name = "colDEBE"
        Me.colDEBE.Visible = True
        Me.colDEBE.VisibleIndex = 2
        Me.colDEBE.Width = 182
        '
        'colHABER
        '
        Me.colHABER.FieldName = "HABER"
        Me.colHABER.Name = "colHABER"
        Me.colHABER.Visible = True
        Me.colHABER.VisibleIndex = 3
        Me.colHABER.Width = 185
        '
        'colCENTRO_COSTO
        '
        Me.colCENTRO_COSTO.FieldName = "CENTRO_COSTO"
        Me.colCENTRO_COSTO.Name = "colCENTRO_COSTO"
        Me.colCENTRO_COSTO.Width = 149
        '
        'SimpleButton1
        '
        Me.SimpleButton1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.SimpleButton1.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.SimpleButton1.Location = New System.Drawing.Point(945, 12)
        Me.SimpleButton1.Name = "SimpleButton1"
        Me.SimpleButton1.Size = New System.Drawing.Size(96, 39)
        Me.SimpleButton1.TabIndex = 11
        Me.SimpleButton1.Text = "Cerrar(x)"
        '
        'view_formatos_formula
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.SimpleButton1)
        Me.Controls.Add(Me.GroupControl2)
        Me.Controls.Add(Me.GroupControl1)
        Me.Controls.Add(Me.lbFormato)
        Me.Controls.Add(Me.LabelControl1)
        Me.Name = "view_formatos_formula"
        Me.Size = New System.Drawing.Size(1060, 527)
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        Me.GroupControl1.PerformLayout()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl2.ResumeLayout(False)
        CType(Me.gridCuentas, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblFormatoCuentasBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DS_Conta, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridViewCuentas, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbFormato As DevExpress.XtraEditors.LabelControl
    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents GroupControl2 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents btnAgregarPartida As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl7 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmbHaber As ComboBox
    Friend WithEvents cmbDebe As ComboBox
    Friend WithEvents LabelControl5 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmbDescuenta As ComboBox
    Friend WithEvents LabelControl4 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmbCodcuenta As ComboBox
    Friend WithEvents SimpleButton1 As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents gridCuentas As DevExpress.XtraGrid.GridControl
    Friend WithEvents GridViewCuentas As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents TblFormatoCuentasBindingSource As BindingSource
    Friend WithEvents DS_Conta As DS_Conta
    Friend WithEvents colID As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colEMPNIT As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCODFORMATO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCODCUENTA As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDESCUENTA As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDEBE As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colHABER As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCENTRO_COSTO As DevExpress.XtraGrid.Columns.GridColumn
End Class

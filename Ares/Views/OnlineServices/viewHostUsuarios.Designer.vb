<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class viewHostUsuarios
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
        Me.gridListado = New DevExpress.XtraGrid.GridControl()
        Me.TblUsuariosBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DS_Online = New Ares.DS_Online()
        Me.GridViewListado = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.colID = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCODUSUARIO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colNOMBRE = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colPASS = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colTELEFONO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colTIPO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCODDOC = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colLAT = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colLONG = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colHORAMIN = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCORRELATIVO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colOBJETIVOMES = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.GroupControl1 = New DevExpress.XtraEditors.GroupControl()
        Me.GroupControl2 = New DevExpress.XtraEditors.GroupControl()
        Me.LabelControl8 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl7 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl6 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl5 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl4 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        Me.SimpleButton3 = New DevExpress.XtraEditors.SimpleButton()
        Me.SimpleButton2 = New DevExpress.XtraEditors.SimpleButton()
        Me.cmbTipo = New System.Windows.Forms.ComboBox()
        Me.txtObjetivoMes = New DevExpress.XtraEditors.TextEdit()
        Me.txtCorrelativo = New DevExpress.XtraEditors.TextEdit()
        Me.cmbCoddoc = New System.Windows.Forms.ComboBox()
        Me.txtTelefono = New DevExpress.XtraEditors.TextEdit()
        Me.txtPass = New DevExpress.XtraEditors.TextEdit()
        Me.txtUsuario = New DevExpress.XtraEditors.TextEdit()
        Me.txtCodigo = New DevExpress.XtraEditors.TextEdit()
        Me.SimpleButton1 = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl9 = New DevExpress.XtraEditors.LabelControl()
        CType(Me.gridListado, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblUsuariosBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DS_Online, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridViewListado, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl1.SuspendLayout()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl2.SuspendLayout()
        CType(Me.txtObjetivoMes.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCorrelativo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtTelefono.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtPass.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtUsuario.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCodigo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'gridListado
        '
        Me.gridListado.DataSource = Me.TblUsuariosBindingSource
        Me.gridListado.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gridListado.Location = New System.Drawing.Point(2, 20)
        Me.gridListado.MainView = Me.GridViewListado
        Me.gridListado.Name = "gridListado"
        Me.gridListado.Size = New System.Drawing.Size(815, 385)
        Me.gridListado.TabIndex = 0
        Me.gridListado.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridViewListado})
        '
        'TblUsuariosBindingSource
        '
        Me.TblUsuariosBindingSource.DataMember = "tblUsuarios"
        Me.TblUsuariosBindingSource.DataSource = Me.DS_Online
        '
        'DS_Online
        '
        Me.DS_Online.DataSetName = "DS_Online"
        Me.DS_Online.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'GridViewListado
        '
        Me.GridViewListado.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.colID, Me.colCODUSUARIO, Me.colNOMBRE, Me.colPASS, Me.colTELEFONO, Me.colTIPO, Me.colCODDOC, Me.colLAT, Me.colLONG, Me.colHORAMIN, Me.colCORRELATIVO, Me.colOBJETIVOMES})
        Me.GridViewListado.GridControl = Me.gridListado
        Me.GridViewListado.GroupCount = 1
        Me.GridViewListado.Name = "GridViewListado"
        Me.GridViewListado.OptionsBehavior.AutoExpandAllGroups = True
        Me.GridViewListado.OptionsBehavior.Editable = False
        Me.GridViewListado.SortInfo.AddRange(New DevExpress.XtraGrid.Columns.GridColumnSortInfo() {New DevExpress.XtraGrid.Columns.GridColumnSortInfo(Me.colTIPO, DevExpress.Data.ColumnSortOrder.Ascending)})
        '
        'colID
        '
        Me.colID.FieldName = "ID"
        Me.colID.Name = "colID"
        Me.colID.Width = 43
        '
        'colCODUSUARIO
        '
        Me.colCODUSUARIO.FieldName = "CODUSUARIO"
        Me.colCODUSUARIO.Name = "colCODUSUARIO"
        Me.colCODUSUARIO.Visible = True
        Me.colCODUSUARIO.VisibleIndex = 0
        Me.colCODUSUARIO.Width = 77
        '
        'colNOMBRE
        '
        Me.colNOMBRE.FieldName = "NOMBRE"
        Me.colNOMBRE.Name = "colNOMBRE"
        Me.colNOMBRE.Visible = True
        Me.colNOMBRE.VisibleIndex = 1
        Me.colNOMBRE.Width = 116
        '
        'colPASS
        '
        Me.colPASS.FieldName = "PASS"
        Me.colPASS.Name = "colPASS"
        Me.colPASS.Visible = True
        Me.colPASS.VisibleIndex = 2
        Me.colPASS.Width = 111
        '
        'colTELEFONO
        '
        Me.colTELEFONO.FieldName = "TELEFONO"
        Me.colTELEFONO.Name = "colTELEFONO"
        Me.colTELEFONO.Visible = True
        Me.colTELEFONO.VisibleIndex = 3
        Me.colTELEFONO.Width = 80
        '
        'colTIPO
        '
        Me.colTIPO.FieldName = "TIPO"
        Me.colTIPO.Name = "colTIPO"
        Me.colTIPO.Visible = True
        Me.colTIPO.VisibleIndex = 5
        '
        'colCODDOC
        '
        Me.colCODDOC.FieldName = "CODDOC"
        Me.colCODDOC.Name = "colCODDOC"
        Me.colCODDOC.Visible = True
        Me.colCODDOC.VisibleIndex = 4
        Me.colCODDOC.Width = 83
        '
        'colLAT
        '
        Me.colLAT.FieldName = "LAT"
        Me.colLAT.Name = "colLAT"
        '
        'colLONG
        '
        Me.colLONG.FieldName = "LONG"
        Me.colLONG.Name = "colLONG"
        '
        'colHORAMIN
        '
        Me.colHORAMIN.FieldName = "HORAMIN"
        Me.colHORAMIN.Name = "colHORAMIN"
        '
        'colCORRELATIVO
        '
        Me.colCORRELATIVO.FieldName = "CORRELATIVO"
        Me.colCORRELATIVO.Name = "colCORRELATIVO"
        Me.colCORRELATIVO.Visible = True
        Me.colCORRELATIVO.VisibleIndex = 5
        Me.colCORRELATIVO.Width = 83
        '
        'colOBJETIVOMES
        '
        Me.colOBJETIVOMES.DisplayFormat.FormatString = "c2"
        Me.colOBJETIVOMES.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.colOBJETIVOMES.FieldName = "OBJETIVOMES"
        Me.colOBJETIVOMES.Name = "colOBJETIVOMES"
        Me.colOBJETIVOMES.Visible = True
        Me.colOBJETIVOMES.VisibleIndex = 6
        Me.colOBJETIVOMES.Width = 101
        '
        'GroupControl1
        '
        Me.GroupControl1.Controls.Add(Me.gridListado)
        Me.GroupControl1.Location = New System.Drawing.Point(19, 225)
        Me.GroupControl1.Name = "GroupControl1"
        Me.GroupControl1.Size = New System.Drawing.Size(819, 407)
        Me.GroupControl1.TabIndex = 1
        Me.GroupControl1.Text = "Listado de Usuarios"
        '
        'GroupControl2
        '
        Me.GroupControl2.Controls.Add(Me.LabelControl8)
        Me.GroupControl2.Controls.Add(Me.LabelControl7)
        Me.GroupControl2.Controls.Add(Me.LabelControl6)
        Me.GroupControl2.Controls.Add(Me.LabelControl5)
        Me.GroupControl2.Controls.Add(Me.LabelControl4)
        Me.GroupControl2.Controls.Add(Me.LabelControl3)
        Me.GroupControl2.Controls.Add(Me.LabelControl2)
        Me.GroupControl2.Controls.Add(Me.LabelControl1)
        Me.GroupControl2.Controls.Add(Me.SimpleButton3)
        Me.GroupControl2.Controls.Add(Me.SimpleButton2)
        Me.GroupControl2.Controls.Add(Me.cmbTipo)
        Me.GroupControl2.Controls.Add(Me.txtObjetivoMes)
        Me.GroupControl2.Controls.Add(Me.txtCorrelativo)
        Me.GroupControl2.Controls.Add(Me.cmbCoddoc)
        Me.GroupControl2.Controls.Add(Me.txtTelefono)
        Me.GroupControl2.Controls.Add(Me.txtPass)
        Me.GroupControl2.Controls.Add(Me.txtUsuario)
        Me.GroupControl2.Controls.Add(Me.txtCodigo)
        Me.GroupControl2.Location = New System.Drawing.Point(21, 62)
        Me.GroupControl2.Name = "GroupControl2"
        Me.GroupControl2.Size = New System.Drawing.Size(815, 149)
        Me.GroupControl2.TabIndex = 2
        Me.GroupControl2.Text = "Datos del Usuario"
        '
        'LabelControl8
        '
        Me.LabelControl8.Location = New System.Drawing.Point(287, 122)
        Me.LabelControl8.Name = "LabelControl8"
        Me.LabelControl8.Size = New System.Drawing.Size(67, 13)
        Me.LabelControl8.TabIndex = 17
        Me.LabelControl8.Text = "Objetivo Mes:"
        '
        'LabelControl7
        '
        Me.LabelControl7.Location = New System.Drawing.Point(287, 93)
        Me.LabelControl7.Name = "LabelControl7"
        Me.LabelControl7.Size = New System.Drawing.Size(63, 13)
        Me.LabelControl7.TabIndex = 16
        Me.LabelControl7.Text = "Tipo Usuario:"
        '
        'LabelControl6
        '
        Me.LabelControl6.Location = New System.Drawing.Point(287, 64)
        Me.LabelControl6.Name = "LabelControl6"
        Me.LabelControl6.Size = New System.Drawing.Size(57, 13)
        Me.LabelControl6.TabIndex = 15
        Me.LabelControl6.Text = "Correlativo:"
        '
        'LabelControl5
        '
        Me.LabelControl5.Location = New System.Drawing.Point(287, 36)
        Me.LabelControl5.Name = "LabelControl5"
        Me.LabelControl5.Size = New System.Drawing.Size(80, 13)
        Me.LabelControl5.TabIndex = 14
        Me.LabelControl5.Text = "Serie(CODDOC):"
        '
        'LabelControl4
        '
        Me.LabelControl4.Location = New System.Drawing.Point(17, 122)
        Me.LabelControl4.Name = "LabelControl4"
        Me.LabelControl4.Size = New System.Drawing.Size(46, 13)
        Me.LabelControl4.TabIndex = 13
        Me.LabelControl4.Text = "Teléfono:"
        '
        'LabelControl3
        '
        Me.LabelControl3.Location = New System.Drawing.Point(17, 93)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(60, 13)
        Me.LabelControl3.TabIndex = 12
        Me.LabelControl3.Text = "Contraseña:"
        '
        'LabelControl2
        '
        Me.LabelControl2.Location = New System.Drawing.Point(17, 64)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(40, 13)
        Me.LabelControl2.TabIndex = 11
        Me.LabelControl2.Text = "Usuario:"
        '
        'LabelControl1
        '
        Me.LabelControl1.Location = New System.Drawing.Point(17, 36)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(37, 13)
        Me.LabelControl1.TabIndex = 10
        Me.LabelControl1.Text = "Código:"
        '
        'SimpleButton3
        '
        Me.SimpleButton3.Image = Global.Ares.My.Resources.Resources.bt20
        Me.SimpleButton3.Location = New System.Drawing.Point(693, 93)
        Me.SimpleButton3.Name = "SimpleButton3"
        Me.SimpleButton3.Size = New System.Drawing.Size(117, 52)
        Me.SimpleButton3.TabIndex = 9
        Me.SimpleButton3.Text = "Cancelar"
        '
        'SimpleButton2
        '
        Me.SimpleButton2.Image = Global.Ares.My.Resources.Resources.bt19
        Me.SimpleButton2.Location = New System.Drawing.Point(552, 92)
        Me.SimpleButton2.Name = "SimpleButton2"
        Me.SimpleButton2.Size = New System.Drawing.Size(117, 52)
        Me.SimpleButton2.TabIndex = 8
        Me.SimpleButton2.Text = "Guardar"
        '
        'cmbTipo
        '
        Me.cmbTipo.FormattingEnabled = True
        Me.cmbTipo.Location = New System.Drawing.Point(380, 90)
        Me.cmbTipo.Name = "cmbTipo"
        Me.cmbTipo.Size = New System.Drawing.Size(148, 21)
        Me.cmbTipo.TabIndex = 6
        '
        'txtObjetivoMes
        '
        Me.txtObjetivoMes.EnterMoveNextControl = True
        Me.txtObjetivoMes.Location = New System.Drawing.Point(380, 119)
        Me.txtObjetivoMes.Name = "txtObjetivoMes"
        Me.txtObjetivoMes.Properties.Mask.EditMask = "n2"
        Me.txtObjetivoMes.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.txtObjetivoMes.Size = New System.Drawing.Size(148, 20)
        Me.txtObjetivoMes.TabIndex = 7
        '
        'txtCorrelativo
        '
        Me.txtCorrelativo.EnterMoveNextControl = True
        Me.txtCorrelativo.Location = New System.Drawing.Point(380, 61)
        Me.txtCorrelativo.Name = "txtCorrelativo"
        Me.txtCorrelativo.Properties.Mask.EditMask = "n0"
        Me.txtCorrelativo.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.txtCorrelativo.Size = New System.Drawing.Size(100, 20)
        Me.txtCorrelativo.TabIndex = 5
        '
        'cmbCoddoc
        '
        Me.cmbCoddoc.FormattingEnabled = True
        Me.cmbCoddoc.Location = New System.Drawing.Point(380, 32)
        Me.cmbCoddoc.Name = "cmbCoddoc"
        Me.cmbCoddoc.Size = New System.Drawing.Size(121, 21)
        Me.cmbCoddoc.TabIndex = 4
        '
        'txtTelefono
        '
        Me.txtTelefono.EnterMoveNextControl = True
        Me.txtTelefono.Location = New System.Drawing.Point(105, 119)
        Me.txtTelefono.Name = "txtTelefono"
        Me.txtTelefono.Size = New System.Drawing.Size(161, 20)
        Me.txtTelefono.TabIndex = 3
        '
        'txtPass
        '
        Me.txtPass.EnterMoveNextControl = True
        Me.txtPass.Location = New System.Drawing.Point(105, 90)
        Me.txtPass.Name = "txtPass"
        Me.txtPass.Size = New System.Drawing.Size(161, 20)
        Me.txtPass.TabIndex = 2
        '
        'txtUsuario
        '
        Me.txtUsuario.EnterMoveNextControl = True
        Me.txtUsuario.Location = New System.Drawing.Point(105, 61)
        Me.txtUsuario.Name = "txtUsuario"
        Me.txtUsuario.Size = New System.Drawing.Size(161, 20)
        Me.txtUsuario.TabIndex = 1
        '
        'txtCodigo
        '
        Me.txtCodigo.EnterMoveNextControl = True
        Me.txtCodigo.Location = New System.Drawing.Point(105, 33)
        Me.txtCodigo.Name = "txtCodigo"
        Me.txtCodigo.Size = New System.Drawing.Size(80, 20)
        Me.txtCodigo.TabIndex = 0
        '
        'SimpleButton1
        '
        Me.SimpleButton1.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.SimpleButton1.Location = New System.Drawing.Point(751, 9)
        Me.SimpleButton1.Name = "SimpleButton1"
        Me.SimpleButton1.Size = New System.Drawing.Size(87, 40)
        Me.SimpleButton1.TabIndex = 3
        Me.SimpleButton1.Text = "Cerrar (X)"
        '
        'LabelControl9
        '
        Me.LabelControl9.Appearance.Font = New System.Drawing.Font("Tahoma", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl9.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.LabelControl9.Location = New System.Drawing.Point(88, 20)
        Me.LabelControl9.Name = "LabelControl9"
        Me.LabelControl9.Size = New System.Drawing.Size(320, 29)
        Me.LabelControl9.TabIndex = 4
        Me.LabelControl9.Text = "Gestión de Usuarios Online"
        '
        'viewHostUsuarios
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.LabelControl9)
        Me.Controls.Add(Me.SimpleButton1)
        Me.Controls.Add(Me.GroupControl2)
        Me.Controls.Add(Me.GroupControl1)
        Me.Name = "viewHostUsuarios"
        Me.Size = New System.Drawing.Size(852, 650)
        CType(Me.gridListado, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblUsuariosBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DS_Online, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridViewListado, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl2.ResumeLayout(False)
        Me.GroupControl2.PerformLayout()
        CType(Me.txtObjetivoMes.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCorrelativo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtTelefono.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtPass.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtUsuario.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCodigo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents gridListado As DevExpress.XtraGrid.GridControl
    Friend WithEvents GridViewListado As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents TblUsuariosBindingSource As BindingSource
    Friend WithEvents DS_Online As DS_Online
    Friend WithEvents colID As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCODUSUARIO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colNOMBRE As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colPASS As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colTELEFONO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colTIPO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCODDOC As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colLAT As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colLONG As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colHORAMIN As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCORRELATIVO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colOBJETIVOMES As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents GroupControl2 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents SimpleButton1 As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents cmbTipo As ComboBox
    Friend WithEvents txtObjetivoMes As DevExpress.XtraEditors.TextEdit
    Friend WithEvents txtCorrelativo As DevExpress.XtraEditors.TextEdit
    Friend WithEvents cmbCoddoc As ComboBox
    Friend WithEvents txtTelefono As DevExpress.XtraEditors.TextEdit
    Friend WithEvents txtPass As DevExpress.XtraEditors.TextEdit
    Friend WithEvents txtUsuario As DevExpress.XtraEditors.TextEdit
    Friend WithEvents txtCodigo As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl8 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl7 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl6 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl5 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl4 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents SimpleButton3 As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents SimpleButton2 As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl9 As DevExpress.XtraEditors.LabelControl
End Class

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class viewBancos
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
        Dim TileViewItemElement1 As DevExpress.XtraGrid.Views.Tile.TileViewItemElement = New DevExpress.XtraGrid.Views.Tile.TileViewItemElement()
        Dim TileViewItemElement2 As DevExpress.XtraGrid.Views.Tile.TileViewItemElement = New DevExpress.XtraGrid.Views.Tile.TileViewItemElement()
        Dim TileViewItemElement3 As DevExpress.XtraGrid.Views.Tile.TileViewItemElement = New DevExpress.XtraGrid.Views.Tile.TileViewItemElement()
        Dim TileViewItemElement4 As DevExpress.XtraGrid.Views.Tile.TileViewItemElement = New DevExpress.XtraGrid.Views.Tile.TileViewItemElement()
        Dim TileViewItemElement5 As DevExpress.XtraGrid.Views.Tile.TileViewItemElement = New DevExpress.XtraGrid.Views.Tile.TileViewItemElement()
        Dim TileViewItemElement6 As DevExpress.XtraGrid.Views.Tile.TileViewItemElement = New DevExpress.XtraGrid.Views.Tile.TileViewItemElement()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(viewBancos))
        Me.colCODCUENTA = New DevExpress.XtraGrid.Columns.TileViewColumn()
        Me.colDESBANCO = New DevExpress.XtraGrid.Columns.TileViewColumn()
        Me.colNOCUENTA = New DevExpress.XtraGrid.Columns.TileViewColumn()
        Me.LabelControl104 = New DevExpress.XtraEditors.LabelControl()
        Me.GroupControl1 = New DevExpress.XtraEditors.GroupControl()
        Me.gridCuentas = New DevExpress.XtraGrid.GridControl()
        Me.TblCuentasBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DSBancos = New Ares.DSBancos()
        Me.TileViewCuentas = New DevExpress.XtraGrid.Views.Tile.TileView()
        Me.colNOMCUENTA = New DevExpress.XtraGrid.Columns.TileViewColumn()
        Me.GroupControl2 = New DevExpress.XtraEditors.GroupControl()
        Me.gridMovimientos = New DevExpress.XtraGrid.GridControl()
        Me.TblBoletaMovimientoBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.GridViewMovimientos = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.colID = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colFECHA = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCODDOC = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCORRELATIVO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colTIPO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCODCUENTA1 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDESBANCO1 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colNOCUENTA1 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colNODOCUMENTO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colENCARGADO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDESCRIPCION = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colOBS = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCODEMBARQUE = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colIMPORTE = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCATEGORIA = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.GroupControl3 = New DevExpress.XtraEditors.GroupControl()
        Me.btnHistorialCategoria = New DevExpress.XtraEditors.SimpleButton()
        Me.btnNuevaEntrada = New DevExpress.XtraEditors.SimpleButton()
        Me.btnNuevaSalida = New DevExpress.XtraEditors.SimpleButton()
        Me.cmbAnio = New System.Windows.Forms.ComboBox()
        Me.cmbMes = New System.Windows.Forms.ComboBox()
        Me.btnNuevo = New DevExpress.XtraEditors.SimpleButton()
        Me.RadialMenuCuentas = New DevExpress.XtraBars.Ribbon.RadialMenu(Me.components)
        Me.BarButtonItemHistorial = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButtonItemEliminar = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButtonItemResumenCategoria = New DevExpress.XtraBars.BarButtonItem()
        Me.BarManager1 = New DevExpress.XtraBars.BarManager(Me.components)
        Me.barDockControlTop = New DevExpress.XtraBars.BarDockControl()
        Me.barDockControlBottom = New DevExpress.XtraBars.BarDockControl()
        Me.barDockControlLeft = New DevExpress.XtraBars.BarDockControl()
        Me.barDockControlRight = New DevExpress.XtraBars.BarDockControl()
        Me.BarButtonItemMovImprimir = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButtonItemMovEliminar = New DevExpress.XtraBars.BarButtonItem()
        Me.RadialMenuMovimientos = New DevExpress.XtraBars.Ribbon.RadialMenu(Me.components)
        Me.colREF_CODDOC = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colREF_CORRELATIVO = New DevExpress.XtraGrid.Columns.GridColumn()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl1.SuspendLayout()
        CType(Me.gridCuentas, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblCuentasBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DSBancos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TileViewCuentas, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl2.SuspendLayout()
        CType(Me.gridMovimientos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblBoletaMovimientoBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridViewMovimientos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl3.SuspendLayout()
        CType(Me.RadialMenuCuentas, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BarManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadialMenuMovimientos, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'colCODCUENTA
        '
        Me.colCODCUENTA.FieldName = "CODCUENTA"
        Me.colCODCUENTA.Name = "colCODCUENTA"
        Me.colCODCUENTA.Visible = True
        Me.colCODCUENTA.VisibleIndex = 0
        '
        'colDESBANCO
        '
        Me.colDESBANCO.FieldName = "DESBANCO"
        Me.colDESBANCO.Name = "colDESBANCO"
        Me.colDESBANCO.Visible = True
        Me.colDESBANCO.VisibleIndex = 1
        '
        'colNOCUENTA
        '
        Me.colNOCUENTA.FieldName = "NOCUENTA"
        Me.colNOCUENTA.Name = "colNOCUENTA"
        Me.colNOCUENTA.Visible = True
        Me.colNOCUENTA.VisibleIndex = 2
        '
        'LabelControl104
        '
        Me.LabelControl104.Appearance.Font = New System.Drawing.Font("Tahoma", 20.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl104.Appearance.ForeColor = System.Drawing.Color.SteelBlue
        Me.LabelControl104.Location = New System.Drawing.Point(89, 12)
        Me.LabelControl104.Name = "LabelControl104"
        Me.LabelControl104.Size = New System.Drawing.Size(329, 33)
        Me.LabelControl104.TabIndex = 1111
        Me.LabelControl104.Text = "Gestión de Cuentas (Banco)"
        '
        'GroupControl1
        '
        Me.GroupControl1.Controls.Add(Me.gridCuentas)
        Me.GroupControl1.Location = New System.Drawing.Point(2, 119)
        Me.GroupControl1.Name = "GroupControl1"
        Me.GroupControl1.Size = New System.Drawing.Size(281, 460)
        Me.GroupControl1.TabIndex = 1112
        Me.GroupControl1.Text = "Listado de Cuentas"
        '
        'gridCuentas
        '
        Me.gridCuentas.DataSource = Me.TblCuentasBindingSource
        Me.gridCuentas.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gridCuentas.Location = New System.Drawing.Point(2, 20)
        Me.gridCuentas.MainView = Me.TileViewCuentas
        Me.gridCuentas.Name = "gridCuentas"
        Me.gridCuentas.Size = New System.Drawing.Size(277, 438)
        Me.gridCuentas.TabIndex = 0
        Me.gridCuentas.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.TileViewCuentas})
        '
        'TblCuentasBindingSource
        '
        Me.TblCuentasBindingSource.DataMember = "tblCuentas"
        Me.TblCuentasBindingSource.DataSource = Me.DSBancos
        '
        'DSBancos
        '
        Me.DSBancos.DataSetName = "DSBancos"
        Me.DSBancos.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'TileViewCuentas
        '
        Me.TileViewCuentas.Appearance.ItemNormal.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.TileViewCuentas.Appearance.ItemNormal.Options.UseBackColor = True
        Me.TileViewCuentas.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.colCODCUENTA, Me.colDESBANCO, Me.colNOCUENTA, Me.colNOMCUENTA})
        Me.TileViewCuentas.GridControl = Me.gridCuentas
        Me.TileViewCuentas.Name = "TileViewCuentas"
        Me.TileViewCuentas.OptionsTiles.IndentBetweenItems = 5
        Me.TileViewCuentas.OptionsTiles.ItemSize = New System.Drawing.Size(260, 120)
        Me.TileViewCuentas.OptionsTiles.Orientation = System.Windows.Forms.Orientation.Vertical
        Me.TileViewCuentas.OptionsTiles.RowCount = 100
        Me.TileViewCuentas.OptionsTiles.VerticalContentAlignment = DevExpress.Utils.VertAlignment.Top
        TileViewItemElement1.Appearance.Normal.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        TileViewItemElement1.Appearance.Normal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        TileViewItemElement1.Appearance.Normal.Options.UseFont = True
        TileViewItemElement1.Appearance.Normal.Options.UseForeColor = True
        TileViewItemElement1.Column = Me.colCODCUENTA
        TileViewItemElement1.Text = "colCODCUENTA"
        TileViewItemElement1.TextLocation = New System.Drawing.Point(100, 0)
        TileViewItemElement2.Column = Me.colDESBANCO
        TileViewItemElement2.Text = "colDESBANCO"
        TileViewItemElement2.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.Manual
        TileViewItemElement2.TextLocation = New System.Drawing.Point(0, 40)
        TileViewItemElement3.Appearance.Normal.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        TileViewItemElement3.Appearance.Normal.ForeColor = System.Drawing.Color.Red
        TileViewItemElement3.Appearance.Normal.Options.UseFont = True
        TileViewItemElement3.Appearance.Normal.Options.UseForeColor = True
        TileViewItemElement3.Column = Me.colNOCUENTA
        TileViewItemElement3.Text = "colNOCUENTA"
        TileViewItemElement3.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.Manual
        TileViewItemElement3.TextLocation = New System.Drawing.Point(0, 80)
        TileViewItemElement4.Appearance.Normal.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        TileViewItemElement4.Appearance.Normal.Options.UseFont = True
        TileViewItemElement4.Text = "Código Sistema:"
        TileViewItemElement4.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.Manual
        TileViewItemElement5.Appearance.Normal.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        TileViewItemElement5.Appearance.Normal.Options.UseFont = True
        TileViewItemElement5.Text = "Banco:"
        TileViewItemElement5.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.Manual
        TileViewItemElement5.TextLocation = New System.Drawing.Point(0, 20)
        TileViewItemElement6.Appearance.Normal.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        TileViewItemElement6.Appearance.Normal.Options.UseFont = True
        TileViewItemElement6.Text = "Número Cuenta:"
        TileViewItemElement6.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.Manual
        TileViewItemElement6.TextLocation = New System.Drawing.Point(0, 60)
        Me.TileViewCuentas.TileTemplate.Add(TileViewItemElement1)
        Me.TileViewCuentas.TileTemplate.Add(TileViewItemElement2)
        Me.TileViewCuentas.TileTemplate.Add(TileViewItemElement3)
        Me.TileViewCuentas.TileTemplate.Add(TileViewItemElement4)
        Me.TileViewCuentas.TileTemplate.Add(TileViewItemElement5)
        Me.TileViewCuentas.TileTemplate.Add(TileViewItemElement6)
        '
        'colNOMCUENTA
        '
        Me.colNOMCUENTA.FieldName = "NOMCUENTA"
        Me.colNOMCUENTA.Name = "colNOMCUENTA"
        Me.colNOMCUENTA.Visible = True
        Me.colNOMCUENTA.VisibleIndex = 3
        '
        'GroupControl2
        '
        Me.GroupControl2.Controls.Add(Me.gridMovimientos)
        Me.GroupControl2.Location = New System.Drawing.Point(283, 119)
        Me.GroupControl2.Name = "GroupControl2"
        Me.GroupControl2.Size = New System.Drawing.Size(807, 460)
        Me.GroupControl2.TabIndex = 1113
        Me.GroupControl2.Text = "Movimientos por Mes y Año"
        '
        'gridMovimientos
        '
        Me.gridMovimientos.DataSource = Me.TblBoletaMovimientoBindingSource
        Me.gridMovimientos.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gridMovimientos.Location = New System.Drawing.Point(2, 20)
        Me.gridMovimientos.MainView = Me.GridViewMovimientos
        Me.gridMovimientos.Name = "gridMovimientos"
        Me.gridMovimientos.Size = New System.Drawing.Size(803, 438)
        Me.gridMovimientos.TabIndex = 1
        Me.gridMovimientos.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridViewMovimientos})
        '
        'TblBoletaMovimientoBindingSource
        '
        Me.TblBoletaMovimientoBindingSource.DataMember = "tblBoletaMovimiento"
        Me.TblBoletaMovimientoBindingSource.DataSource = Me.DSBancos
        '
        'GridViewMovimientos
        '
        Me.GridViewMovimientos.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.colID, Me.colFECHA, Me.colCODDOC, Me.colCORRELATIVO, Me.colTIPO, Me.colCODCUENTA1, Me.colDESBANCO1, Me.colNOCUENTA1, Me.colNODOCUMENTO, Me.colENCARGADO, Me.colDESCRIPCION, Me.colOBS, Me.colCODEMBARQUE, Me.colIMPORTE, Me.colCATEGORIA, Me.colREF_CODDOC, Me.colREF_CORRELATIVO})
        Me.GridViewMovimientos.GridControl = Me.gridMovimientos
        Me.GridViewMovimientos.GroupSummary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "IMPORTE", Nothing, "(IMPORTE: SUM={0:c2})")})
        Me.GridViewMovimientos.Name = "GridViewMovimientos"
        Me.GridViewMovimientos.OptionsBehavior.Editable = False
        Me.GridViewMovimientos.OptionsView.ShowAutoFilterRow = True
        Me.GridViewMovimientos.OptionsView.ShowFooter = True
        '
        'colID
        '
        Me.colID.FieldName = "ID"
        Me.colID.Name = "colID"
        '
        'colFECHA
        '
        Me.colFECHA.FieldName = "FECHA"
        Me.colFECHA.Name = "colFECHA"
        Me.colFECHA.Visible = True
        Me.colFECHA.VisibleIndex = 0
        Me.colFECHA.Width = 64
        '
        'colCODDOC
        '
        Me.colCODDOC.FieldName = "CODDOC"
        Me.colCODDOC.Name = "colCODDOC"
        '
        'colCORRELATIVO
        '
        Me.colCORRELATIVO.FieldName = "CORRELATIVO"
        Me.colCORRELATIVO.Name = "colCORRELATIVO"
        '
        'colTIPO
        '
        Me.colTIPO.FieldName = "TIPO"
        Me.colTIPO.Name = "colTIPO"
        Me.colTIPO.Visible = True
        Me.colTIPO.VisibleIndex = 1
        Me.colTIPO.Width = 34
        '
        'colCODCUENTA1
        '
        Me.colCODCUENTA1.FieldName = "CODCUENTA"
        Me.colCODCUENTA1.Name = "colCODCUENTA1"
        '
        'colDESBANCO1
        '
        Me.colDESBANCO1.Caption = "BANCO"
        Me.colDESBANCO1.FieldName = "DESBANCO"
        Me.colDESBANCO1.Name = "colDESBANCO1"
        Me.colDESBANCO1.Visible = True
        Me.colDESBANCO1.VisibleIndex = 2
        Me.colDESBANCO1.Width = 97
        '
        'colNOCUENTA1
        '
        Me.colNOCUENTA1.Caption = "NO. CUENTA"
        Me.colNOCUENTA1.FieldName = "NOCUENTA"
        Me.colNOCUENTA1.Name = "colNOCUENTA1"
        Me.colNOCUENTA1.Visible = True
        Me.colNOCUENTA1.VisibleIndex = 3
        Me.colNOCUENTA1.Width = 100
        '
        'colNODOCUMENTO
        '
        Me.colNODOCUMENTO.Caption = "NO. DOCUMENTO"
        Me.colNODOCUMENTO.FieldName = "NODOCUMENTO"
        Me.colNODOCUMENTO.Name = "colNODOCUMENTO"
        Me.colNODOCUMENTO.Visible = True
        Me.colNODOCUMENTO.VisibleIndex = 4
        Me.colNODOCUMENTO.Width = 85
        '
        'colENCARGADO
        '
        Me.colENCARGADO.FieldName = "ENCARGADO"
        Me.colENCARGADO.Name = "colENCARGADO"
        '
        'colDESCRIPCION
        '
        Me.colDESCRIPCION.FieldName = "DESCRIPCION"
        Me.colDESCRIPCION.Name = "colDESCRIPCION"
        '
        'colOBS
        '
        Me.colOBS.FieldName = "OBS"
        Me.colOBS.Name = "colOBS"
        '
        'colCODEMBARQUE
        '
        Me.colCODEMBARQUE.FieldName = "CODEMBARQUE"
        Me.colCODEMBARQUE.Name = "colCODEMBARQUE"
        Me.colCODEMBARQUE.Visible = True
        Me.colCODEMBARQUE.VisibleIndex = 6
        Me.colCODEMBARQUE.Width = 81
        '
        'colIMPORTE
        '
        Me.colIMPORTE.DisplayFormat.FormatString = "c2"
        Me.colIMPORTE.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.colIMPORTE.FieldName = "IMPORTE"
        Me.colIMPORTE.Name = "colIMPORTE"
        Me.colIMPORTE.Summary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "IMPORTE", "SUM={0:c2}")})
        Me.colIMPORTE.Visible = True
        Me.colIMPORTE.VisibleIndex = 5
        Me.colIMPORTE.Width = 88
        '
        'colCATEGORIA
        '
        Me.colCATEGORIA.Caption = "CATEGORIA"
        Me.colCATEGORIA.FieldName = "CATEGORIA"
        Me.colCATEGORIA.Name = "colCATEGORIA"
        Me.colCATEGORIA.Visible = True
        Me.colCATEGORIA.VisibleIndex = 7
        Me.colCATEGORIA.Width = 141
        '
        'GroupControl3
        '
        Me.GroupControl3.Controls.Add(Me.btnHistorialCategoria)
        Me.GroupControl3.Controls.Add(Me.btnNuevaEntrada)
        Me.GroupControl3.Controls.Add(Me.btnNuevaSalida)
        Me.GroupControl3.Controls.Add(Me.cmbAnio)
        Me.GroupControl3.Controls.Add(Me.cmbMes)
        Me.GroupControl3.Location = New System.Drawing.Point(309, 54)
        Me.GroupControl3.Name = "GroupControl3"
        Me.GroupControl3.Size = New System.Drawing.Size(777, 59)
        Me.GroupControl3.TabIndex = 1114
        Me.GroupControl3.Text = "Parámetros"
        '
        'btnHistorialCategoria
        '
        Me.btnHistorialCategoria.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnHistorialCategoria.Image = CType(resources.GetObject("btnHistorialCategoria.Image"), System.Drawing.Image)
        Me.btnHistorialCategoria.Location = New System.Drawing.Point(262, 22)
        Me.btnHistorialCategoria.Name = "btnHistorialCategoria"
        Me.btnHistorialCategoria.Size = New System.Drawing.Size(148, 33)
        Me.btnHistorialCategoria.TabIndex = 4
        Me.btnHistorialCategoria.Text = "Resumen por Categoría"
        '
        'btnNuevaEntrada
        '
        Me.btnNuevaEntrada.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnNuevaEntrada.Image = CType(resources.GetObject("btnNuevaEntrada.Image"), System.Drawing.Image)
        Me.btnNuevaEntrada.Location = New System.Drawing.Point(629, 22)
        Me.btnNuevaEntrada.Name = "btnNuevaEntrada"
        Me.btnNuevaEntrada.Size = New System.Drawing.Size(127, 33)
        Me.btnNuevaEntrada.TabIndex = 3
        Me.btnNuevaEntrada.Text = "Nueva ENTRADA"
        '
        'btnNuevaSalida
        '
        Me.btnNuevaSalida.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnNuevaSalida.Image = CType(resources.GetObject("btnNuevaSalida.Image"), System.Drawing.Image)
        Me.btnNuevaSalida.Location = New System.Drawing.Point(470, 22)
        Me.btnNuevaSalida.Name = "btnNuevaSalida"
        Me.btnNuevaSalida.Size = New System.Drawing.Size(127, 33)
        Me.btnNuevaSalida.TabIndex = 2
        Me.btnNuevaSalida.Text = "Nueva SALIDA"
        '
        'cmbAnio
        '
        Me.cmbAnio.FormattingEnabled = True
        Me.cmbAnio.Items.AddRange(New Object() {"2020", "2021", "2022", "2023", "2024", "2025", "2026", "2027", "2028", "2029", "2030", "2031", "2032", "2033", "2034", "2035", "2036", "2037", "2038", "2039", "2040", "2041", "2042", "2043", "2044", "2045", "2046", "2047", "2048", "2049", "2050"})
        Me.cmbAnio.Location = New System.Drawing.Point(162, 28)
        Me.cmbAnio.Name = "cmbAnio"
        Me.cmbAnio.Size = New System.Drawing.Size(80, 21)
        Me.cmbAnio.TabIndex = 1
        '
        'cmbMes
        '
        Me.cmbMes.FormattingEnabled = True
        Me.cmbMes.Location = New System.Drawing.Point(21, 28)
        Me.cmbMes.Name = "cmbMes"
        Me.cmbMes.Size = New System.Drawing.Size(135, 21)
        Me.cmbMes.TabIndex = 0
        '
        'btnNuevo
        '
        Me.btnNuevo.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnNuevo.Image = CType(resources.GetObject("btnNuevo.Image"), System.Drawing.Image)
        Me.btnNuevo.Location = New System.Drawing.Point(157, 82)
        Me.btnNuevo.Name = "btnNuevo"
        Me.btnNuevo.Size = New System.Drawing.Size(127, 30)
        Me.btnNuevo.TabIndex = 1115
        Me.btnNuevo.Text = "Nueva Cuenta"
        '
        'RadialMenuCuentas
        '
        Me.RadialMenuCuentas.AutoExpand = True
        Me.RadialMenuCuentas.Glyph = CType(resources.GetObject("RadialMenuCuentas.Glyph"), System.Drawing.Image)
        Me.RadialMenuCuentas.ItemAutoSize = DevExpress.XtraBars.Ribbon.RadialMenuItemAutoSize.Spring
        Me.RadialMenuCuentas.LinksPersistInfo.AddRange(New DevExpress.XtraBars.LinkPersistInfo() {New DevExpress.XtraBars.LinkPersistInfo(Me.BarButtonItemHistorial), New DevExpress.XtraBars.LinkPersistInfo(Me.BarButtonItemEliminar), New DevExpress.XtraBars.LinkPersistInfo(Me.BarButtonItemResumenCategoria)})
        Me.RadialMenuCuentas.Manager = Me.BarManager1
        Me.RadialMenuCuentas.Name = "RadialMenuCuentas"
        '
        'BarButtonItemHistorial
        '
        Me.BarButtonItemHistorial.Caption = "Ver Historial"
        Me.BarButtonItemHistorial.CloseRadialMenuOnItemClick = True
        Me.BarButtonItemHistorial.Glyph = CType(resources.GetObject("BarButtonItemHistorial.Glyph"), System.Drawing.Image)
        Me.BarButtonItemHistorial.Id = 0
        Me.BarButtonItemHistorial.Name = "BarButtonItemHistorial"
        '
        'BarButtonItemEliminar
        '
        Me.BarButtonItemEliminar.Caption = "Eliminar"
        Me.BarButtonItemEliminar.CloseRadialMenuOnItemClick = True
        Me.BarButtonItemEliminar.Glyph = CType(resources.GetObject("BarButtonItemEliminar.Glyph"), System.Drawing.Image)
        Me.BarButtonItemEliminar.Id = 1
        Me.BarButtonItemEliminar.Name = "BarButtonItemEliminar"
        '
        'BarButtonItemResumenCategoria
        '
        Me.BarButtonItemResumenCategoria.Caption = "Resumen Categoría Mes"
        Me.BarButtonItemResumenCategoria.CloseRadialMenuOnItemClick = True
        Me.BarButtonItemResumenCategoria.Glyph = CType(resources.GetObject("BarButtonItemResumenCategoria.Glyph"), System.Drawing.Image)
        Me.BarButtonItemResumenCategoria.Id = 4
        Me.BarButtonItemResumenCategoria.Name = "BarButtonItemResumenCategoria"
        '
        'BarManager1
        '
        Me.BarManager1.DockControls.Add(Me.barDockControlTop)
        Me.BarManager1.DockControls.Add(Me.barDockControlBottom)
        Me.BarManager1.DockControls.Add(Me.barDockControlLeft)
        Me.BarManager1.DockControls.Add(Me.barDockControlRight)
        Me.BarManager1.Form = Me
        Me.BarManager1.Items.AddRange(New DevExpress.XtraBars.BarItem() {Me.BarButtonItemHistorial, Me.BarButtonItemEliminar, Me.BarButtonItemMovImprimir, Me.BarButtonItemMovEliminar, Me.BarButtonItemResumenCategoria})
        Me.BarManager1.MaxItemId = 5
        '
        'barDockControlTop
        '
        Me.barDockControlTop.CausesValidation = False
        Me.barDockControlTop.Dock = System.Windows.Forms.DockStyle.Top
        Me.barDockControlTop.Location = New System.Drawing.Point(0, 0)
        Me.barDockControlTop.Size = New System.Drawing.Size(1090, 0)
        '
        'barDockControlBottom
        '
        Me.barDockControlBottom.CausesValidation = False
        Me.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.barDockControlBottom.Location = New System.Drawing.Point(0, 595)
        Me.barDockControlBottom.Size = New System.Drawing.Size(1090, 0)
        '
        'barDockControlLeft
        '
        Me.barDockControlLeft.CausesValidation = False
        Me.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left
        Me.barDockControlLeft.Location = New System.Drawing.Point(0, 0)
        Me.barDockControlLeft.Size = New System.Drawing.Size(0, 595)
        '
        'barDockControlRight
        '
        Me.barDockControlRight.CausesValidation = False
        Me.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right
        Me.barDockControlRight.Location = New System.Drawing.Point(1090, 0)
        Me.barDockControlRight.Size = New System.Drawing.Size(0, 595)
        '
        'BarButtonItemMovImprimir
        '
        Me.BarButtonItemMovImprimir.Caption = "IMPRIMIR"
        Me.BarButtonItemMovImprimir.CloseRadialMenuOnItemClick = True
        Me.BarButtonItemMovImprimir.Glyph = CType(resources.GetObject("BarButtonItemMovImprimir.Glyph"), System.Drawing.Image)
        Me.BarButtonItemMovImprimir.Id = 2
        Me.BarButtonItemMovImprimir.Name = "BarButtonItemMovImprimir"
        '
        'BarButtonItemMovEliminar
        '
        Me.BarButtonItemMovEliminar.Caption = "ELIMINAR"
        Me.BarButtonItemMovEliminar.CloseRadialMenuOnItemClick = True
        Me.BarButtonItemMovEliminar.Glyph = CType(resources.GetObject("BarButtonItemMovEliminar.Glyph"), System.Drawing.Image)
        Me.BarButtonItemMovEliminar.Id = 3
        Me.BarButtonItemMovEliminar.Name = "BarButtonItemMovEliminar"
        '
        'RadialMenuMovimientos
        '
        Me.RadialMenuMovimientos.AutoExpand = True
        Me.RadialMenuMovimientos.ItemAutoSize = DevExpress.XtraBars.Ribbon.RadialMenuItemAutoSize.Spring
        Me.RadialMenuMovimientos.LinksPersistInfo.AddRange(New DevExpress.XtraBars.LinkPersistInfo() {New DevExpress.XtraBars.LinkPersistInfo(Me.BarButtonItemMovImprimir), New DevExpress.XtraBars.LinkPersistInfo(Me.BarButtonItemMovEliminar)})
        Me.RadialMenuMovimientos.Manager = Me.BarManager1
        Me.RadialMenuMovimientos.Name = "RadialMenuMovimientos"
        '
        'colREF_CODDOC
        '
        Me.colREF_CODDOC.Caption = "FAC"
        Me.colREF_CODDOC.FieldName = "REF_CODDOC"
        Me.colREF_CODDOC.Name = "colREF_CODDOC"
        Me.colREF_CODDOC.Visible = True
        Me.colREF_CODDOC.VisibleIndex = 8
        Me.colREF_CODDOC.Width = 38
        '
        'colREF_CORRELATIVO
        '
        Me.colREF_CORRELATIVO.Caption = "NO"
        Me.colREF_CORRELATIVO.FieldName = "REF_CORRELATIVO"
        Me.colREF_CORRELATIVO.Name = "colREF_CORRELATIVO"
        Me.colREF_CORRELATIVO.Visible = True
        Me.colREF_CORRELATIVO.VisibleIndex = 9
        Me.colREF_CORRELATIVO.Width = 57
        '
        'viewBancos
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.btnNuevo)
        Me.Controls.Add(Me.GroupControl3)
        Me.Controls.Add(Me.GroupControl2)
        Me.Controls.Add(Me.GroupControl1)
        Me.Controls.Add(Me.LabelControl104)
        Me.Controls.Add(Me.barDockControlLeft)
        Me.Controls.Add(Me.barDockControlRight)
        Me.Controls.Add(Me.barDockControlBottom)
        Me.Controls.Add(Me.barDockControlTop)
        Me.Name = "viewBancos"
        Me.Size = New System.Drawing.Size(1090, 595)
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        CType(Me.gridCuentas, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblCuentasBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DSBancos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TileViewCuentas, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl2.ResumeLayout(False)
        CType(Me.gridMovimientos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblBoletaMovimientoBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridViewMovimientos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl3.ResumeLayout(False)
        CType(Me.RadialMenuCuentas, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BarManager1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadialMenuMovimientos, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents LabelControl104 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents gridCuentas As DevExpress.XtraGrid.GridControl
    Friend WithEvents TileViewCuentas As DevExpress.XtraGrid.Views.Tile.TileView
    Friend WithEvents GroupControl2 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents gridMovimientos As DevExpress.XtraGrid.GridControl
    Friend WithEvents GridViewMovimientos As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GroupControl3 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents btnNuevo As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents cmbAnio As ComboBox
    Friend WithEvents cmbMes As ComboBox
    Friend WithEvents TblCuentasBindingSource As BindingSource
    Friend WithEvents DSBancos As DSBancos
    Friend WithEvents colCODCUENTA As DevExpress.XtraGrid.Columns.TileViewColumn
    Friend WithEvents colDESBANCO As DevExpress.XtraGrid.Columns.TileViewColumn
    Friend WithEvents colNOCUENTA As DevExpress.XtraGrid.Columns.TileViewColumn
    Friend WithEvents colNOMCUENTA As DevExpress.XtraGrid.Columns.TileViewColumn
    Friend WithEvents RadialMenuCuentas As DevExpress.XtraBars.Ribbon.RadialMenu
    Friend WithEvents BarManager1 As DevExpress.XtraBars.BarManager
    Friend WithEvents barDockControlTop As DevExpress.XtraBars.BarDockControl
    Friend WithEvents barDockControlBottom As DevExpress.XtraBars.BarDockControl
    Friend WithEvents barDockControlLeft As DevExpress.XtraBars.BarDockControl
    Friend WithEvents barDockControlRight As DevExpress.XtraBars.BarDockControl
    Friend WithEvents BarButtonItemHistorial As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarButtonItemEliminar As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents TblBoletaMovimientoBindingSource As BindingSource
    Friend WithEvents colID As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colFECHA As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCODDOC As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCORRELATIVO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colTIPO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCODCUENTA1 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDESBANCO1 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colNOCUENTA1 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colNODOCUMENTO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colENCARGADO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDESCRIPCION As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colOBS As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCODEMBARQUE As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colIMPORTE As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents BarButtonItemMovImprimir As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarButtonItemMovEliminar As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents RadialMenuMovimientos As DevExpress.XtraBars.Ribbon.RadialMenu
    Friend WithEvents btnNuevaEntrada As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnNuevaSalida As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents colCATEGORIA As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents btnHistorialCategoria As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents BarButtonItemResumenCategoria As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents colREF_CODDOC As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colREF_CORRELATIVO As DevExpress.XtraGrid.Columns.GridColumn
End Class

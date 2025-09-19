<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class viewClientes
    Inherits DevExpress.XtraEditors.XtraUserControl

    'UserControl overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(viewClientes))
        Me.GridClientes = New DevExpress.XtraGrid.GridControl()
        Me.TblClientesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DSGeneral = New Ares.DSGeneral()
        Me.GridViewClientes = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.colCODCLIENTE = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colNIT = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colNOMBRECLIENTE = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDIRCLIENTE = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDESMUNICIPIO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDESDEPARTAMENTO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colSALDO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCATEGORIA = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colTELEFONOCLIENTE = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colEMAILCLIENTE = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colHABILITADO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colFECHAINICIO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCODRUTA = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDESRUTA = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colNEGOCIO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDIAVISITA = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colGPS = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.GroupControl8 = New DevExpress.XtraEditors.GroupControl()
        Me.LabelControl9 = New DevExpress.XtraEditors.LabelControl()
        Me.cmbSector = New System.Windows.Forms.ComboBox()
        Me.LabelControl8 = New DevExpress.XtraEditors.LabelControl()
        Me.lbClienteLong = New DevExpress.XtraEditors.TextEdit()
        Me.lbClienteLat = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl7 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl6 = New DevExpress.XtraEditors.LabelControl()
        Me.txtClienteNombreNegocio = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl5 = New DevExpress.XtraEditors.LabelControl()
        Me.cmbClienteTipoNegocio = New System.Windows.Forms.ComboBox()
        Me.LabelControl4 = New DevExpress.XtraEditors.LabelControl()
        Me.cmbClienteDiaVisita = New System.Windows.Forms.ComboBox()
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl()
        Me.txtClientesCodclie = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl()
        Me.cmbTipoPrecio = New System.Windows.Forms.ComboBox()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        Me.txtClientesProvincia = New DevExpress.XtraEditors.TextEdit()
        Me.lbClientesRuta = New DevExpress.XtraEditors.LabelControl()
        Me.cmbClientesRuta = New System.Windows.Forms.ComboBox()
        Me.cmdClientesCancelarEdit = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl159 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl158 = New DevExpress.XtraEditors.LabelControl()
        Me.cmbClientesDepartamento = New System.Windows.Forms.ComboBox()
        Me.cmdClientesGuardar = New DevExpress.XtraEditors.SimpleButton()
        Me.cmbClientesMunicipio = New System.Windows.Forms.ComboBox()
        Me.LabelControl152 = New DevExpress.XtraEditors.LabelControl()
        Me.txtClientesEmail = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl153 = New DevExpress.XtraEditors.LabelControl()
        Me.txtClientesTelefonos = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl155 = New DevExpress.XtraEditors.LabelControl()
        Me.txtClientesDireccion = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl156 = New DevExpress.XtraEditors.LabelControl()
        Me.txtClientesNombre = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl157 = New DevExpress.XtraEditors.LabelControl()
        Me.txtClientesNit = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl150 = New DevExpress.XtraEditors.LabelControl()
        Me.RadialMenuClientes = New DevExpress.XtraBars.Ribbon.RadialMenu(Me.components)
        Me.BarButtonItemClientesVerInfo = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButtonItemClientesEditar = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButtonItemClientesVentasMes = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButtonItemClientesCalificar = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButtonItemClientesEliminar = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButtonItemRptProductosRes = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButtonItemRptProductosDetalle = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButtonItemSubirCliente = New DevExpress.XtraBars.BarButtonItem()
        Me.BarManager1 = New DevExpress.XtraBars.BarManager(Me.components)
        Me.barDockControlTop = New DevExpress.XtraBars.BarDockControl()
        Me.barDockControlBottom = New DevExpress.XtraBars.BarDockControl()
        Me.barDockControlLeft = New DevExpress.XtraBars.BarDockControl()
        Me.barDockControlRight = New DevExpress.XtraBars.BarDockControl()
        Me.BarButtonItem1 = New DevExpress.XtraBars.BarButtonItem()
        Me.FlyoutNuevoCliente = New DevExpress.Utils.FlyoutPanel()
        Me.FlyoutPanelControl1 = New DevExpress.Utils.FlyoutPanelControl()
        Me.SimpleButton1 = New DevExpress.XtraEditors.SimpleButton()
        Me.btnNuevo = New DevExpress.XtraEditors.SimpleButton()
        Me.btnRecargar = New DevExpress.XtraEditors.SimpleButton()
        Me.btnCensoOnline = New DevExpress.XtraEditors.SimpleButton()
        Me.btnExportarClientes = New DevExpress.XtraEditors.SimpleButton()
        Me.btnCambioRutas = New DevExpress.XtraEditors.SimpleButton()
        Me.cmbActivos = New System.Windows.Forms.ComboBox()
        Me.LabelControl10 = New DevExpress.XtraEditors.LabelControl()
        Me.NavigationFrameClie = New DevExpress.XtraBars.Navigation.NavigationFrame()
        Me.NP_LISTADO = New DevExpress.XtraBars.Navigation.NavigationPage()
        Me.GroupControl1 = New DevExpress.XtraEditors.GroupControl()
        Me.NP_DETALLES = New DevExpress.XtraBars.Navigation.NavigationPage()
        Me.btnAtras = New DevExpress.XtraEditors.SimpleButton()
        CType(Me.GridClientes, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblClientesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DSGeneral, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridViewClientes, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl8, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl8.SuspendLayout()
        CType(Me.lbClienteLong.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lbClienteLat.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtClienteNombreNegocio.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtClientesCodclie.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtClientesProvincia.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtClientesEmail.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtClientesTelefonos.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtClientesDireccion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtClientesNombre.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtClientesNit.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadialMenuClientes, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BarManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FlyoutNuevoCliente, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.FlyoutNuevoCliente.SuspendLayout()
        CType(Me.FlyoutPanelControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.FlyoutPanelControl1.SuspendLayout()
        CType(Me.NavigationFrameClie, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.NavigationFrameClie.SuspendLayout()
        Me.NP_LISTADO.SuspendLayout()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl1.SuspendLayout()
        Me.NP_DETALLES.SuspendLayout()
        Me.SuspendLayout()
        '
        'GridClientes
        '
        Me.GridClientes.DataSource = Me.TblClientesBindingSource
        Me.GridClientes.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GridClientes.Location = New System.Drawing.Point(2, 23)
        Me.GridClientes.MainView = Me.GridViewClientes
        Me.GridClientes.Name = "GridClientes"
        Me.GridClientes.Size = New System.Drawing.Size(1309, 528)
        Me.GridClientes.TabIndex = 173
        Me.GridClientes.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridViewClientes})
        '
        'TblClientesBindingSource
        '
        Me.TblClientesBindingSource.DataMember = "tblClientes"
        Me.TblClientesBindingSource.DataSource = Me.DSGeneral
        '
        'DSGeneral
        '
        Me.DSGeneral.DataSetName = "DSGeneral"
        Me.DSGeneral.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'GridViewClientes
        '
        Me.GridViewClientes.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.colCODCLIENTE, Me.colNIT, Me.colNOMBRECLIENTE, Me.colDIRCLIENTE, Me.colDESMUNICIPIO, Me.colDESDEPARTAMENTO, Me.colSALDO, Me.colCATEGORIA, Me.colTELEFONOCLIENTE, Me.colEMAILCLIENTE, Me.colHABILITADO, Me.colFECHAINICIO, Me.colCODRUTA, Me.colDESRUTA, Me.colNEGOCIO, Me.colDIAVISITA, Me.colGPS})
        Me.GridViewClientes.GridControl = Me.GridClientes
        Me.GridViewClientes.Name = "GridViewClientes"
        Me.GridViewClientes.OptionsBehavior.Editable = False
        Me.GridViewClientes.OptionsFind.FindNullPrompt = "Escriba para buscar en Clientes..."
        Me.GridViewClientes.OptionsView.ShowAutoFilterRow = True
        '
        'colCODCLIENTE
        '
        Me.colCODCLIENTE.Caption = "Código"
        Me.colCODCLIENTE.FieldName = "CODCLIENTE"
        Me.colCODCLIENTE.Name = "colCODCLIENTE"
        Me.colCODCLIENTE.Width = 89
        '
        'colNIT
        '
        Me.colNIT.Caption = "NIT / DPI"
        Me.colNIT.FieldName = "NIT"
        Me.colNIT.Name = "colNIT"
        Me.colNIT.Visible = True
        Me.colNIT.VisibleIndex = 0
        Me.colNIT.Width = 94
        '
        'colNOMBRECLIENTE
        '
        Me.colNOMBRECLIENTE.Caption = "Nombre"
        Me.colNOMBRECLIENTE.FieldName = "NOMBRECLIENTE"
        Me.colNOMBRECLIENTE.Name = "colNOMBRECLIENTE"
        Me.colNOMBRECLIENTE.Visible = True
        Me.colNOMBRECLIENTE.VisibleIndex = 1
        Me.colNOMBRECLIENTE.Width = 158
        '
        'colDIRCLIENTE
        '
        Me.colDIRCLIENTE.Caption = "Dirección"
        Me.colDIRCLIENTE.FieldName = "DIRCLIENTE"
        Me.colDIRCLIENTE.Name = "colDIRCLIENTE"
        Me.colDIRCLIENTE.Visible = True
        Me.colDIRCLIENTE.VisibleIndex = 2
        Me.colDIRCLIENTE.Width = 179
        '
        'colDESMUNICIPIO
        '
        Me.colDESMUNICIPIO.Caption = "Municipio"
        Me.colDESMUNICIPIO.FieldName = "DESMUNICIPIO"
        Me.colDESMUNICIPIO.Name = "colDESMUNICIPIO"
        Me.colDESMUNICIPIO.Visible = True
        Me.colDESMUNICIPIO.VisibleIndex = 3
        Me.colDESMUNICIPIO.Width = 115
        '
        'colDESDEPARTAMENTO
        '
        Me.colDESDEPARTAMENTO.Caption = "Departamento"
        Me.colDESDEPARTAMENTO.FieldName = "DESDEPARTAMENTO"
        Me.colDESDEPARTAMENTO.Name = "colDESDEPARTAMENTO"
        Me.colDESDEPARTAMENTO.Width = 86
        '
        'colSALDO
        '
        Me.colSALDO.Caption = "Codigo"
        Me.colSALDO.FieldName = "CODCLIE"
        Me.colSALDO.Name = "colSALDO"
        Me.colSALDO.Visible = True
        Me.colSALDO.VisibleIndex = 10
        Me.colSALDO.Width = 103
        '
        'colCATEGORIA
        '
        Me.colCATEGORIA.Caption = "CAT"
        Me.colCATEGORIA.FieldName = "CATEGORIA"
        Me.colCATEGORIA.Name = "colCATEGORIA"
        Me.colCATEGORIA.Visible = True
        Me.colCATEGORIA.VisibleIndex = 4
        Me.colCATEGORIA.Width = 22
        '
        'colTELEFONOCLIENTE
        '
        Me.colTELEFONOCLIENTE.Caption = "Telefono"
        Me.colTELEFONOCLIENTE.FieldName = "TELEFONOCLIENTE"
        Me.colTELEFONOCLIENTE.Name = "colTELEFONOCLIENTE"
        Me.colTELEFONOCLIENTE.Visible = True
        Me.colTELEFONOCLIENTE.VisibleIndex = 5
        Me.colTELEFONOCLIENTE.Width = 133
        '
        'colEMAILCLIENTE
        '
        Me.colEMAILCLIENTE.Caption = "Email"
        Me.colEMAILCLIENTE.FieldName = "EMAILCLIENTE"
        Me.colEMAILCLIENTE.Name = "colEMAILCLIENTE"
        Me.colEMAILCLIENTE.Width = 118
        '
        'colHABILITADO
        '
        Me.colHABILITADO.Caption = "Activo"
        Me.colHABILITADO.FieldName = "HABILITADO"
        Me.colHABILITADO.Name = "colHABILITADO"
        Me.colHABILITADO.Width = 52
        '
        'colFECHAINICIO
        '
        Me.colFECHAINICIO.Caption = "Inicio"
        Me.colFECHAINICIO.FieldName = "FECHAINICIO"
        Me.colFECHAINICIO.Name = "colFECHAINICIO"
        Me.colFECHAINICIO.Visible = True
        Me.colFECHAINICIO.VisibleIndex = 6
        Me.colFECHAINICIO.Width = 99
        '
        'colCODRUTA
        '
        Me.colCODRUTA.FieldName = "CODRUTA"
        Me.colCODRUTA.Name = "colCODRUTA"
        '
        'colDESRUTA
        '
        Me.colDESRUTA.Caption = "Ruta"
        Me.colDESRUTA.FieldName = "DESRUTA"
        Me.colDESRUTA.Name = "colDESRUTA"
        Me.colDESRUTA.Visible = True
        Me.colDESRUTA.VisibleIndex = 7
        Me.colDESRUTA.Width = 106
        '
        'colNEGOCIO
        '
        Me.colNEGOCIO.Caption = "Negocio"
        Me.colNEGOCIO.FieldName = "NEGOCIO"
        Me.colNEGOCIO.Name = "colNEGOCIO"
        Me.colNEGOCIO.Visible = True
        Me.colNEGOCIO.VisibleIndex = 8
        Me.colNEGOCIO.Width = 137
        '
        'colDIAVISITA
        '
        Me.colDIAVISITA.Caption = "Visita"
        Me.colDIAVISITA.FieldName = "DIAVISITA"
        Me.colDIAVISITA.Name = "colDIAVISITA"
        Me.colDIAVISITA.Visible = True
        Me.colDIAVISITA.VisibleIndex = 9
        Me.colDIAVISITA.Width = 89
        '
        'colGPS
        '
        Me.colGPS.Caption = "GPS"
        Me.colGPS.FieldName = "GPS"
        Me.colGPS.Name = "colGPS"
        Me.colGPS.Visible = True
        Me.colGPS.VisibleIndex = 11
        '
        'GroupControl8
        '
        Me.GroupControl8.Controls.Add(Me.btnAtras)
        Me.GroupControl8.Controls.Add(Me.LabelControl9)
        Me.GroupControl8.Controls.Add(Me.cmbSector)
        Me.GroupControl8.Controls.Add(Me.LabelControl8)
        Me.GroupControl8.Controls.Add(Me.lbClienteLong)
        Me.GroupControl8.Controls.Add(Me.lbClienteLat)
        Me.GroupControl8.Controls.Add(Me.LabelControl7)
        Me.GroupControl8.Controls.Add(Me.LabelControl6)
        Me.GroupControl8.Controls.Add(Me.txtClienteNombreNegocio)
        Me.GroupControl8.Controls.Add(Me.LabelControl5)
        Me.GroupControl8.Controls.Add(Me.cmbClienteTipoNegocio)
        Me.GroupControl8.Controls.Add(Me.LabelControl4)
        Me.GroupControl8.Controls.Add(Me.cmbClienteDiaVisita)
        Me.GroupControl8.Controls.Add(Me.LabelControl3)
        Me.GroupControl8.Controls.Add(Me.txtClientesCodclie)
        Me.GroupControl8.Controls.Add(Me.LabelControl2)
        Me.GroupControl8.Controls.Add(Me.cmbTipoPrecio)
        Me.GroupControl8.Controls.Add(Me.LabelControl1)
        Me.GroupControl8.Controls.Add(Me.txtClientesProvincia)
        Me.GroupControl8.Controls.Add(Me.lbClientesRuta)
        Me.GroupControl8.Controls.Add(Me.cmbClientesRuta)
        Me.GroupControl8.Controls.Add(Me.cmdClientesCancelarEdit)
        Me.GroupControl8.Controls.Add(Me.LabelControl159)
        Me.GroupControl8.Controls.Add(Me.LabelControl158)
        Me.GroupControl8.Controls.Add(Me.cmbClientesDepartamento)
        Me.GroupControl8.Controls.Add(Me.cmdClientesGuardar)
        Me.GroupControl8.Controls.Add(Me.cmbClientesMunicipio)
        Me.GroupControl8.Controls.Add(Me.LabelControl152)
        Me.GroupControl8.Controls.Add(Me.txtClientesEmail)
        Me.GroupControl8.Controls.Add(Me.LabelControl153)
        Me.GroupControl8.Controls.Add(Me.txtClientesTelefonos)
        Me.GroupControl8.Controls.Add(Me.LabelControl155)
        Me.GroupControl8.Controls.Add(Me.txtClientesDireccion)
        Me.GroupControl8.Controls.Add(Me.LabelControl156)
        Me.GroupControl8.Controls.Add(Me.txtClientesNombre)
        Me.GroupControl8.Controls.Add(Me.LabelControl157)
        Me.GroupControl8.Controls.Add(Me.txtClientesNit)
        Me.GroupControl8.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupControl8.Location = New System.Drawing.Point(0, 0)
        Me.GroupControl8.Name = "GroupControl8"
        Me.GroupControl8.Size = New System.Drawing.Size(1313, 553)
        Me.GroupControl8.TabIndex = 172
        Me.GroupControl8.Text = "Nuevo Cliente"
        '
        'LabelControl9
        '
        Me.LabelControl9.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl9.Appearance.Options.UseFont = True
        Me.LabelControl9.Location = New System.Drawing.Point(498, 344)
        Me.LabelControl9.Name = "LabelControl9"
        Me.LabelControl9.Size = New System.Drawing.Size(42, 16)
        Me.LabelControl9.TabIndex = 190
        Me.LabelControl9.Text = "Sector:"
        '
        'cmbSector
        '
        Me.cmbSector.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbSector.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbSector.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbSector.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbSector.FormattingEnabled = True
        Me.cmbSector.Items.AddRange(New Object() {"1", "2", "3", "4", "5", "6", "7", "8", "9", "10"})
        Me.cmbSector.Location = New System.Drawing.Point(499, 366)
        Me.cmbSector.Name = "cmbSector"
        Me.cmbSector.Size = New System.Drawing.Size(86, 27)
        Me.cmbSector.TabIndex = 189
        '
        'LabelControl8
        '
        Me.LabelControl8.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl8.Appearance.Options.UseFont = True
        Me.LabelControl8.Location = New System.Drawing.Point(18, 489)
        Me.LabelControl8.Name = "LabelControl8"
        Me.LabelControl8.Size = New System.Drawing.Size(53, 16)
        Me.LabelControl8.TabIndex = 188
        Me.LabelControl8.Text = "Longitud:"
        '
        'lbClienteLong
        '
        Me.lbClienteLong.Location = New System.Drawing.Point(97, 487)
        Me.lbClienteLong.Name = "lbClienteLong"
        Me.lbClienteLong.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbClienteLong.Properties.Appearance.Options.UseFont = True
        Me.lbClienteLong.Properties.Mask.EditMask = "n12"
        Me.lbClienteLong.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.lbClienteLong.Size = New System.Drawing.Size(210, 20)
        Me.lbClienteLong.TabIndex = 187
        '
        'lbClienteLat
        '
        Me.lbClienteLat.Location = New System.Drawing.Point(97, 461)
        Me.lbClienteLat.Name = "lbClienteLat"
        Me.lbClienteLat.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbClienteLat.Properties.Appearance.Options.UseFont = True
        Me.lbClienteLat.Properties.Mask.EditMask = "n12"
        Me.lbClienteLat.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.lbClienteLat.Size = New System.Drawing.Size(210, 20)
        Me.lbClienteLat.TabIndex = 186
        '
        'LabelControl7
        '
        Me.LabelControl7.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl7.Appearance.Options.UseFont = True
        Me.LabelControl7.Location = New System.Drawing.Point(18, 462)
        Me.LabelControl7.Name = "LabelControl7"
        Me.LabelControl7.Size = New System.Drawing.Size(43, 16)
        Me.LabelControl7.TabIndex = 183
        Me.LabelControl7.Text = "Latitud:"
        '
        'LabelControl6
        '
        Me.LabelControl6.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl6.Appearance.Options.UseFont = True
        Me.LabelControl6.Location = New System.Drawing.Point(227, 71)
        Me.LabelControl6.Name = "LabelControl6"
        Me.LabelControl6.Size = New System.Drawing.Size(120, 16)
        Me.LabelControl6.TabIndex = 182
        Me.LabelControl6.Text = "Nombre del Negocio:"
        '
        'txtClienteNombreNegocio
        '
        Me.txtClienteNombreNegocio.Location = New System.Drawing.Point(227, 93)
        Me.txtClienteNombreNegocio.Name = "txtClienteNombreNegocio"
        Me.txtClienteNombreNegocio.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtClienteNombreNegocio.Properties.Appearance.Options.UseFont = True
        Me.txtClienteNombreNegocio.Size = New System.Drawing.Size(451, 26)
        Me.txtClienteNombreNegocio.TabIndex = 3
        '
        'LabelControl5
        '
        Me.LabelControl5.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl5.Appearance.Options.UseFont = True
        Me.LabelControl5.Location = New System.Drawing.Point(16, 71)
        Me.LabelControl5.Name = "LabelControl5"
        Me.LabelControl5.Size = New System.Drawing.Size(79, 16)
        Me.LabelControl5.TabIndex = 180
        Me.LabelControl5.Text = "Tipo Negocio:"
        '
        'cmbClienteTipoNegocio
        '
        Me.cmbClienteTipoNegocio.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbClienteTipoNegocio.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbClienteTipoNegocio.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbClienteTipoNegocio.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbClienteTipoNegocio.FormattingEnabled = True
        Me.cmbClienteTipoNegocio.Location = New System.Drawing.Point(16, 93)
        Me.cmbClienteTipoNegocio.Name = "cmbClienteTipoNegocio"
        Me.cmbClienteTipoNegocio.Size = New System.Drawing.Size(205, 27)
        Me.cmbClienteTipoNegocio.TabIndex = 2
        '
        'LabelControl4
        '
        Me.LabelControl4.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl4.Appearance.Options.UseFont = True
        Me.LabelControl4.Location = New System.Drawing.Point(511, 129)
        Me.LabelControl4.Name = "LabelControl4"
        Me.LabelControl4.Size = New System.Drawing.Size(58, 16)
        Me.LabelControl4.TabIndex = 178
        Me.LabelControl4.Text = "Día Visita:"
        '
        'cmbClienteDiaVisita
        '
        Me.cmbClienteDiaVisita.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbClienteDiaVisita.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbClienteDiaVisita.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbClienteDiaVisita.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbClienteDiaVisita.FormattingEnabled = True
        Me.cmbClienteDiaVisita.Location = New System.Drawing.Point(511, 151)
        Me.cmbClienteDiaVisita.Name = "cmbClienteDiaVisita"
        Me.cmbClienteDiaVisita.Size = New System.Drawing.Size(167, 27)
        Me.cmbClienteDiaVisita.TabIndex = 5
        '
        'LabelControl3
        '
        Me.LabelControl3.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl3.Appearance.Options.UseFont = True
        Me.LabelControl3.Location = New System.Drawing.Point(272, 35)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(44, 16)
        Me.LabelControl3.TabIndex = 176
        Me.LabelControl3.Text = "Código:"
        '
        'txtClientesCodclie
        '
        Me.txtClientesCodclie.Location = New System.Drawing.Point(322, 32)
        Me.txtClientesCodclie.Name = "txtClientesCodclie"
        Me.txtClientesCodclie.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtClientesCodclie.Properties.Appearance.Options.UseFont = True
        Me.txtClientesCodclie.Properties.Mask.EditMask = "n0"
        Me.txtClientesCodclie.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.txtClientesCodclie.Size = New System.Drawing.Size(153, 26)
        Me.txtClientesCodclie.TabIndex = 1
        '
        'LabelControl2
        '
        Me.LabelControl2.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl2.Appearance.Options.UseFont = True
        Me.LabelControl2.Location = New System.Drawing.Point(490, 404)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(87, 16)
        Me.LabelControl2.TabIndex = 174
        Me.LabelControl2.Text = "Tipo de Precio:"
        '
        'cmbTipoPrecio
        '
        Me.cmbTipoPrecio.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbTipoPrecio.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbTipoPrecio.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbTipoPrecio.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbTipoPrecio.FormattingEnabled = True
        Me.cmbTipoPrecio.Location = New System.Drawing.Point(491, 426)
        Me.cmbTipoPrecio.Name = "cmbTipoPrecio"
        Me.cmbTipoPrecio.Size = New System.Drawing.Size(187, 27)
        Me.cmbTipoPrecio.TabIndex = 13
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Location = New System.Drawing.Point(18, 237)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(66, 16)
        Me.LabelControl1.TabIndex = 172
        Me.LabelControl1.Text = "Referencia:"
        '
        'txtClientesProvincia
        '
        Me.txtClientesProvincia.EnterMoveNextControl = True
        Me.txtClientesProvincia.Location = New System.Drawing.Point(18, 256)
        Me.txtClientesProvincia.Name = "txtClientesProvincia"
        Me.txtClientesProvincia.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtClientesProvincia.Properties.Appearance.Options.UseFont = True
        Me.txtClientesProvincia.Size = New System.Drawing.Size(545, 26)
        Me.txtClientesProvincia.TabIndex = 7
        '
        'lbClientesRuta
        '
        Me.lbClientesRuta.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbClientesRuta.Appearance.Options.UseFont = True
        Me.lbClientesRuta.Location = New System.Drawing.Point(18, 404)
        Me.lbClientesRuta.Name = "lbClientesRuta"
        Me.lbClientesRuta.Size = New System.Drawing.Size(70, 16)
        Me.lbClientesRuta.TabIndex = 170
        Me.lbClientesRuta.Text = "Grupo/Ruta:"
        '
        'cmbClientesRuta
        '
        Me.cmbClientesRuta.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbClientesRuta.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbClientesRuta.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbClientesRuta.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbClientesRuta.FormattingEnabled = True
        Me.cmbClientesRuta.Location = New System.Drawing.Point(18, 426)
        Me.cmbClientesRuta.Name = "cmbClientesRuta"
        Me.cmbClientesRuta.Size = New System.Drawing.Size(457, 27)
        Me.cmbClientesRuta.TabIndex = 12
        '
        'cmdClientesCancelarEdit
        '
        Me.cmdClientesCancelarEdit.Appearance.Font = New System.Drawing.Font("Tahoma", 6.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdClientesCancelarEdit.Appearance.ForeColor = System.Drawing.Color.SteelBlue
        Me.cmdClientesCancelarEdit.Appearance.Options.UseFont = True
        Me.cmdClientesCancelarEdit.Appearance.Options.UseForeColor = True
        Me.cmdClientesCancelarEdit.AppearanceHovered.BackColor = System.Drawing.Color.AliceBlue
        Me.cmdClientesCancelarEdit.AppearanceHovered.Options.UseBackColor = True
        Me.cmdClientesCancelarEdit.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cmdClientesCancelarEdit.ImageOptions.Image = Global.Ares.My.Resources.Resources.bt20
        Me.cmdClientesCancelarEdit.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.cmdClientesCancelarEdit.Location = New System.Drawing.Point(463, 469)
        Me.cmdClientesCancelarEdit.Name = "cmdClientesCancelarEdit"
        Me.cmdClientesCancelarEdit.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.[False]
        Me.cmdClientesCancelarEdit.Size = New System.Drawing.Size(135, 60)
        Me.cmdClientesCancelarEdit.TabIndex = 15
        Me.cmdClientesCancelarEdit.Text = "CANCELAR"
        Me.cmdClientesCancelarEdit.Visible = False
        '
        'LabelControl159
        '
        Me.LabelControl159.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl159.Appearance.Options.UseFont = True
        Me.LabelControl159.Location = New System.Drawing.Point(298, 288)
        Me.LabelControl159.Name = "LabelControl159"
        Me.LabelControl159.Size = New System.Drawing.Size(86, 16)
        Me.LabelControl159.TabIndex = 165
        Me.LabelControl159.Text = "Departamento:"
        '
        'LabelControl158
        '
        Me.LabelControl158.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl158.Appearance.Options.UseFont = True
        Me.LabelControl158.Location = New System.Drawing.Point(18, 288)
        Me.LabelControl158.Name = "LabelControl158"
        Me.LabelControl158.Size = New System.Drawing.Size(58, 16)
        Me.LabelControl158.TabIndex = 164
        Me.LabelControl158.Text = "Municipio:"
        '
        'cmbClientesDepartamento
        '
        Me.cmbClientesDepartamento.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbClientesDepartamento.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbClientesDepartamento.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbClientesDepartamento.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbClientesDepartamento.FormattingEnabled = True
        Me.cmbClientesDepartamento.Location = New System.Drawing.Point(298, 310)
        Me.cmbClientesDepartamento.Name = "cmbClientesDepartamento"
        Me.cmbClientesDepartamento.Size = New System.Drawing.Size(265, 27)
        Me.cmbClientesDepartamento.TabIndex = 9
        '
        'cmdClientesGuardar
        '
        Me.cmdClientesGuardar.Appearance.BackColor = System.Drawing.Color.White
        Me.cmdClientesGuardar.Appearance.Font = New System.Drawing.Font("Tahoma", 6.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdClientesGuardar.Appearance.ForeColor = System.Drawing.Color.SteelBlue
        Me.cmdClientesGuardar.Appearance.Options.UseBackColor = True
        Me.cmdClientesGuardar.Appearance.Options.UseFont = True
        Me.cmdClientesGuardar.Appearance.Options.UseForeColor = True
        Me.cmdClientesGuardar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cmdClientesGuardar.ImageOptions.Image = Global.Ares.My.Resources.Resources.bt19
        Me.cmdClientesGuardar.Location = New System.Drawing.Point(671, 469)
        Me.cmdClientesGuardar.Name = "cmdClientesGuardar"
        Me.cmdClientesGuardar.Size = New System.Drawing.Size(135, 60)
        Me.cmdClientesGuardar.TabIndex = 14
        Me.cmdClientesGuardar.Text = "GUARDAR" & Global.Microsoft.VisualBasic.ChrW(13)
        '
        'cmbClientesMunicipio
        '
        Me.cmbClientesMunicipio.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbClientesMunicipio.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbClientesMunicipio.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbClientesMunicipio.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbClientesMunicipio.FormattingEnabled = True
        Me.cmbClientesMunicipio.Location = New System.Drawing.Point(18, 310)
        Me.cmbClientesMunicipio.Name = "cmbClientesMunicipio"
        Me.cmbClientesMunicipio.Size = New System.Drawing.Size(265, 27)
        Me.cmbClientesMunicipio.TabIndex = 8
        '
        'LabelControl152
        '
        Me.LabelControl152.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl152.Appearance.Options.UseFont = True
        Me.LabelControl152.Location = New System.Drawing.Point(247, 345)
        Me.LabelControl152.Name = "LabelControl152"
        Me.LabelControl152.Size = New System.Drawing.Size(36, 16)
        Me.LabelControl152.TabIndex = 113
        Me.LabelControl152.Text = "Email:"
        '
        'txtClientesEmail
        '
        Me.txtClientesEmail.Location = New System.Drawing.Point(247, 367)
        Me.txtClientesEmail.Name = "txtClientesEmail"
        Me.txtClientesEmail.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtClientesEmail.Properties.Appearance.Options.UseFont = True
        Me.txtClientesEmail.Size = New System.Drawing.Size(210, 26)
        Me.txtClientesEmail.TabIndex = 11
        '
        'LabelControl153
        '
        Me.LabelControl153.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl153.Appearance.Options.UseFont = True
        Me.LabelControl153.Location = New System.Drawing.Point(18, 345)
        Me.LabelControl153.Name = "LabelControl153"
        Me.LabelControl153.Size = New System.Drawing.Size(61, 16)
        Me.LabelControl153.TabIndex = 111
        Me.LabelControl153.Text = "Teléfonos:"
        '
        'txtClientesTelefonos
        '
        Me.txtClientesTelefonos.Location = New System.Drawing.Point(18, 367)
        Me.txtClientesTelefonos.Name = "txtClientesTelefonos"
        Me.txtClientesTelefonos.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtClientesTelefonos.Properties.Appearance.Options.UseFont = True
        Me.txtClientesTelefonos.Size = New System.Drawing.Size(210, 26)
        Me.txtClientesTelefonos.TabIndex = 10
        '
        'LabelControl155
        '
        Me.LabelControl155.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl155.Appearance.Options.UseFont = True
        Me.LabelControl155.Location = New System.Drawing.Point(18, 185)
        Me.LabelControl155.Name = "LabelControl155"
        Me.LabelControl155.Size = New System.Drawing.Size(57, 16)
        Me.LabelControl155.TabIndex = 107
        Me.LabelControl155.Text = "Dirección:"
        '
        'txtClientesDireccion
        '
        Me.txtClientesDireccion.Location = New System.Drawing.Point(18, 204)
        Me.txtClientesDireccion.Name = "txtClientesDireccion"
        Me.txtClientesDireccion.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtClientesDireccion.Properties.Appearance.Options.UseFont = True
        Me.txtClientesDireccion.Properties.MaxLength = 250
        Me.txtClientesDireccion.Size = New System.Drawing.Size(545, 26)
        Me.txtClientesDireccion.TabIndex = 6
        '
        'LabelControl156
        '
        Me.LabelControl156.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl156.Appearance.Options.UseFont = True
        Me.LabelControl156.Location = New System.Drawing.Point(18, 130)
        Me.LabelControl156.Name = "LabelControl156"
        Me.LabelControl156.Size = New System.Drawing.Size(50, 16)
        Me.LabelControl156.TabIndex = 105
        Me.LabelControl156.Text = "Nombre:"
        '
        'txtClientesNombre
        '
        Me.txtClientesNombre.Location = New System.Drawing.Point(18, 152)
        Me.txtClientesNombre.Name = "txtClientesNombre"
        Me.txtClientesNombre.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtClientesNombre.Properties.Appearance.Options.UseFont = True
        Me.txtClientesNombre.Size = New System.Drawing.Size(487, 26)
        Me.txtClientesNombre.TabIndex = 4
        '
        'LabelControl157
        '
        Me.LabelControl157.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl157.Appearance.Options.UseFont = True
        Me.LabelControl157.Location = New System.Drawing.Point(18, 35)
        Me.LabelControl157.Name = "LabelControl157"
        Me.LabelControl157.Size = New System.Drawing.Size(49, 16)
        Me.LabelControl157.TabIndex = 1
        Me.LabelControl157.Text = "NIT/DPI:"
        '
        'txtClientesNit
        '
        Me.txtClientesNit.Location = New System.Drawing.Point(73, 32)
        Me.txtClientesNit.Name = "txtClientesNit"
        Me.txtClientesNit.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtClientesNit.Properties.Appearance.Options.UseFont = True
        Me.txtClientesNit.Properties.MaxLength = 13
        Me.txtClientesNit.Size = New System.Drawing.Size(193, 26)
        Me.txtClientesNit.TabIndex = 0
        '
        'LabelControl150
        '
        Me.LabelControl150.Appearance.Font = New System.Drawing.Font("Tahoma", 20.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl150.Appearance.ForeColor = System.Drawing.Color.SteelBlue
        Me.LabelControl150.Appearance.Options.UseFont = True
        Me.LabelControl150.Appearance.Options.UseForeColor = True
        Me.LabelControl150.Location = New System.Drawing.Point(41, 14)
        Me.LabelControl150.Name = "LabelControl150"
        Me.LabelControl150.Size = New System.Drawing.Size(92, 33)
        Me.LabelControl150.TabIndex = 171
        Me.LabelControl150.Text = "Clientes"
        '
        'RadialMenuClientes
        '
        Me.RadialMenuClientes.AutoExpand = True
        Me.RadialMenuClientes.Glyph = CType(resources.GetObject("RadialMenuClientes.Glyph"), System.Drawing.Image)
        Me.RadialMenuClientes.ItemAutoSize = DevExpress.XtraBars.Ribbon.RadialMenuItemAutoSize.Spring
        Me.RadialMenuClientes.LinksPersistInfo.AddRange(New DevExpress.XtraBars.LinkPersistInfo() {New DevExpress.XtraBars.LinkPersistInfo(Me.BarButtonItemClientesVerInfo), New DevExpress.XtraBars.LinkPersistInfo(Me.BarButtonItemClientesEditar), New DevExpress.XtraBars.LinkPersistInfo(Me.BarButtonItemClientesVentasMes), New DevExpress.XtraBars.LinkPersistInfo(Me.BarButtonItemClientesCalificar), New DevExpress.XtraBars.LinkPersistInfo(Me.BarButtonItemClientesEliminar), New DevExpress.XtraBars.LinkPersistInfo(Me.BarButtonItemRptProductosRes), New DevExpress.XtraBars.LinkPersistInfo(Me.BarButtonItemRptProductosDetalle), New DevExpress.XtraBars.LinkPersistInfo(Me.BarButtonItemSubirCliente)})
        Me.RadialMenuClientes.Manager = Me.BarManager1
        Me.RadialMenuClientes.Name = "RadialMenuClientes"
        '
        'BarButtonItemClientesVerInfo
        '
        Me.BarButtonItemClientesVerInfo.Caption = "Ver Información"
        Me.BarButtonItemClientesVerInfo.CloseRadialMenuOnItemClick = True
        Me.BarButtonItemClientesVerInfo.Id = 0
        Me.BarButtonItemClientesVerInfo.ImageOptions.Image = CType(resources.GetObject("BarButtonItemClientesVerInfo.ImageOptions.Image"), System.Drawing.Image)
        Me.BarButtonItemClientesVerInfo.Name = "BarButtonItemClientesVerInfo"
        '
        'BarButtonItemClientesEditar
        '
        Me.BarButtonItemClientesEditar.Caption = "Editar"
        Me.BarButtonItemClientesEditar.CloseRadialMenuOnItemClick = True
        Me.BarButtonItemClientesEditar.Id = 1
        Me.BarButtonItemClientesEditar.ImageOptions.Image = CType(resources.GetObject("BarButtonItemClientesEditar.ImageOptions.Image"), System.Drawing.Image)
        Me.BarButtonItemClientesEditar.Name = "BarButtonItemClientesEditar"
        '
        'BarButtonItemClientesVentasMes
        '
        Me.BarButtonItemClientesVentasMes.Caption = "Ventas del Mes"
        Me.BarButtonItemClientesVentasMes.CloseRadialMenuOnItemClick = True
        Me.BarButtonItemClientesVentasMes.Id = 2
        Me.BarButtonItemClientesVentasMes.ImageOptions.Image = CType(resources.GetObject("BarButtonItemClientesVentasMes.ImageOptions.Image"), System.Drawing.Image)
        Me.BarButtonItemClientesVentasMes.Name = "BarButtonItemClientesVentasMes"
        '
        'BarButtonItemClientesCalificar
        '
        Me.BarButtonItemClientesCalificar.Caption = "Deshabilitar"
        Me.BarButtonItemClientesCalificar.CloseRadialMenuOnItemClick = True
        Me.BarButtonItemClientesCalificar.Id = 3
        Me.BarButtonItemClientesCalificar.ImageOptions.Image = CType(resources.GetObject("BarButtonItemClientesCalificar.ImageOptions.Image"), System.Drawing.Image)
        Me.BarButtonItemClientesCalificar.Name = "BarButtonItemClientesCalificar"
        '
        'BarButtonItemClientesEliminar
        '
        Me.BarButtonItemClientesEliminar.Caption = "Eliminar"
        Me.BarButtonItemClientesEliminar.CloseRadialMenuOnItemClick = True
        Me.BarButtonItemClientesEliminar.Id = 4
        Me.BarButtonItemClientesEliminar.ImageOptions.Image = CType(resources.GetObject("BarButtonItemClientesEliminar.ImageOptions.Image"), System.Drawing.Image)
        Me.BarButtonItemClientesEliminar.Name = "BarButtonItemClientesEliminar"
        '
        'BarButtonItemRptProductosRes
        '
        Me.BarButtonItemRptProductosRes.Caption = "Productos Comprados (Res)"
        Me.BarButtonItemRptProductosRes.CloseRadialMenuOnItemClick = True
        Me.BarButtonItemRptProductosRes.Id = 6
        Me.BarButtonItemRptProductosRes.ImageOptions.Image = CType(resources.GetObject("BarButtonItemRptProductosRes.ImageOptions.Image"), System.Drawing.Image)
        Me.BarButtonItemRptProductosRes.Name = "BarButtonItemRptProductosRes"
        '
        'BarButtonItemRptProductosDetalle
        '
        Me.BarButtonItemRptProductosDetalle.Caption = "Productos Comprados (Docs)"
        Me.BarButtonItemRptProductosDetalle.CloseRadialMenuOnItemClick = True
        Me.BarButtonItemRptProductosDetalle.Id = 7
        Me.BarButtonItemRptProductosDetalle.ImageOptions.Image = CType(resources.GetObject("BarButtonItemRptProductosDetalle.ImageOptions.Image"), System.Drawing.Image)
        Me.BarButtonItemRptProductosDetalle.Name = "BarButtonItemRptProductosDetalle"
        '
        'BarButtonItemSubirCliente
        '
        Me.BarButtonItemSubirCliente.Caption = "Subir Este Cliente"
        Me.BarButtonItemSubirCliente.CloseRadialMenuOnItemClick = True
        Me.BarButtonItemSubirCliente.Id = 8
        Me.BarButtonItemSubirCliente.ImageOptions.Image = CType(resources.GetObject("BarButtonItemSubirCliente.ImageOptions.Image"), System.Drawing.Image)
        Me.BarButtonItemSubirCliente.Name = "BarButtonItemSubirCliente"
        '
        'BarManager1
        '
        Me.BarManager1.DockControls.Add(Me.barDockControlTop)
        Me.BarManager1.DockControls.Add(Me.barDockControlBottom)
        Me.BarManager1.DockControls.Add(Me.barDockControlLeft)
        Me.BarManager1.DockControls.Add(Me.barDockControlRight)
        Me.BarManager1.Form = Me
        Me.BarManager1.Items.AddRange(New DevExpress.XtraBars.BarItem() {Me.BarButtonItemClientesVerInfo, Me.BarButtonItemClientesEditar, Me.BarButtonItemClientesVentasMes, Me.BarButtonItemClientesCalificar, Me.BarButtonItemClientesEliminar, Me.BarButtonItem1, Me.BarButtonItemRptProductosRes, Me.BarButtonItemRptProductosDetalle, Me.BarButtonItemSubirCliente})
        Me.BarManager1.MaxItemId = 9
        '
        'barDockControlTop
        '
        Me.barDockControlTop.CausesValidation = False
        Me.barDockControlTop.Dock = System.Windows.Forms.DockStyle.Top
        Me.barDockControlTop.Location = New System.Drawing.Point(0, 0)
        Me.barDockControlTop.Manager = Me.BarManager1
        Me.barDockControlTop.Size = New System.Drawing.Size(1400, 0)
        '
        'barDockControlBottom
        '
        Me.barDockControlBottom.CausesValidation = False
        Me.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.barDockControlBottom.Location = New System.Drawing.Point(0, 681)
        Me.barDockControlBottom.Manager = Me.BarManager1
        Me.barDockControlBottom.Size = New System.Drawing.Size(1400, 0)
        '
        'barDockControlLeft
        '
        Me.barDockControlLeft.CausesValidation = False
        Me.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left
        Me.barDockControlLeft.Location = New System.Drawing.Point(0, 0)
        Me.barDockControlLeft.Manager = Me.BarManager1
        Me.barDockControlLeft.Size = New System.Drawing.Size(0, 681)
        '
        'barDockControlRight
        '
        Me.barDockControlRight.CausesValidation = False
        Me.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right
        Me.barDockControlRight.Location = New System.Drawing.Point(1400, 0)
        Me.barDockControlRight.Manager = Me.BarManager1
        Me.barDockControlRight.Size = New System.Drawing.Size(0, 681)
        '
        'BarButtonItem1
        '
        Me.BarButtonItem1.Caption = "BarButtonItem1"
        Me.BarButtonItem1.Id = 5
        Me.BarButtonItem1.Name = "BarButtonItem1"
        '
        'FlyoutNuevoCliente
        '
        Me.FlyoutNuevoCliente.Controls.Add(Me.FlyoutPanelControl1)
        Me.FlyoutNuevoCliente.Location = New System.Drawing.Point(1228, 372)
        Me.FlyoutNuevoCliente.Name = "FlyoutNuevoCliente"
        Me.FlyoutNuevoCliente.Options.AnchorType = DevExpress.Utils.Win.PopupToolWindowAnchor.Right
        Me.FlyoutNuevoCliente.Options.AnimationType = DevExpress.Utils.Win.PopupToolWindowAnimation.Fade
        Me.FlyoutNuevoCliente.OptionsBeakPanel.BeakLocation = DevExpress.Utils.BeakPanelBeakLocation.Right
        Me.FlyoutNuevoCliente.OptionsBeakPanel.CloseOnOuterClick = False
        Me.FlyoutNuevoCliente.OwnerControl = Me
        Me.FlyoutNuevoCliente.Size = New System.Drawing.Size(453, 342)
        Me.FlyoutNuevoCliente.TabIndex = 182
        '
        'FlyoutPanelControl1
        '
        Me.FlyoutPanelControl1.Controls.Add(Me.SimpleButton1)
        Me.FlyoutPanelControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.FlyoutPanelControl1.FlyoutPanel = Me.FlyoutNuevoCliente
        Me.FlyoutPanelControl1.Location = New System.Drawing.Point(0, 0)
        Me.FlyoutPanelControl1.Name = "FlyoutPanelControl1"
        Me.FlyoutPanelControl1.Size = New System.Drawing.Size(453, 342)
        Me.FlyoutPanelControl1.TabIndex = 0
        '
        'SimpleButton1
        '
        Me.SimpleButton1.Appearance.BackColor = System.Drawing.Color.Red
        Me.SimpleButton1.Appearance.ForeColor = System.Drawing.Color.White
        Me.SimpleButton1.Appearance.Options.UseBackColor = True
        Me.SimpleButton1.Appearance.Options.UseForeColor = True
        Me.SimpleButton1.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.SimpleButton1.Location = New System.Drawing.Point(8, 5)
        Me.SimpleButton1.Name = "SimpleButton1"
        Me.SimpleButton1.Size = New System.Drawing.Size(75, 23)
        Me.SimpleButton1.TabIndex = 173
        Me.SimpleButton1.Text = "Cerrar(x)"
        '
        'btnNuevo
        '
        Me.btnNuevo.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnNuevo.ImageOptions.Image = Global.Ares.My.Resources.Resources.bt21
        Me.btnNuevo.Location = New System.Drawing.Point(1138, 26)
        Me.btnNuevo.Name = "btnNuevo"
        Me.btnNuevo.Size = New System.Drawing.Size(138, 56)
        Me.btnNuevo.TabIndex = 187
        Me.btnNuevo.Text = "Nuevo"
        '
        'btnRecargar
        '
        Me.btnRecargar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnRecargar.ImageOptions.Image = CType(resources.GetObject("btnRecargar.ImageOptions.Image"), System.Drawing.Image)
        Me.btnRecargar.Location = New System.Drawing.Point(933, 38)
        Me.btnRecargar.Name = "btnRecargar"
        Me.btnRecargar.Size = New System.Drawing.Size(103, 44)
        Me.btnRecargar.TabIndex = 192
        Me.btnRecargar.Text = "Recargar"
        '
        'btnCensoOnline
        '
        Me.btnCensoOnline.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCensoOnline.ImageOptions.Image = CType(resources.GetObject("btnCensoOnline.ImageOptions.Image"), System.Drawing.Image)
        Me.btnCensoOnline.Location = New System.Drawing.Point(599, 38)
        Me.btnCensoOnline.Name = "btnCensoOnline"
        Me.btnCensoOnline.Size = New System.Drawing.Size(156, 44)
        Me.btnCensoOnline.TabIndex = 197
        Me.btnCensoOnline.Text = "Censo Online"
        '
        'btnExportarClientes
        '
        Me.btnExportarClientes.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnExportarClientes.ImageOptions.Image = CType(resources.GetObject("btnExportarClientes.ImageOptions.Image"), System.Drawing.Image)
        Me.btnExportarClientes.Location = New System.Drawing.Point(761, 38)
        Me.btnExportarClientes.Name = "btnExportarClientes"
        Me.btnExportarClientes.Size = New System.Drawing.Size(165, 44)
        Me.btnExportarClientes.TabIndex = 202
        Me.btnExportarClientes.Text = "Exportar Clientes"
        '
        'btnCambioRutas
        '
        Me.btnCambioRutas.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCambioRutas.ImageOptions.Image = CType(resources.GetObject("btnCambioRutas.ImageOptions.Image"), System.Drawing.Image)
        Me.btnCambioRutas.Location = New System.Drawing.Point(437, 38)
        Me.btnCambioRutas.Name = "btnCambioRutas"
        Me.btnCambioRutas.Size = New System.Drawing.Size(156, 44)
        Me.btnCambioRutas.TabIndex = 207
        Me.btnCambioRutas.Text = "Cambio de Rutas"
        '
        'cmbActivos
        '
        Me.cmbActivos.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbActivos.FormattingEnabled = True
        Me.cmbActivos.Items.AddRange(New Object() {"ACTIVOS", "DESACTIVADOS"})
        Me.cmbActivos.Location = New System.Drawing.Point(99, 59)
        Me.cmbActivos.Name = "cmbActivos"
        Me.cmbActivos.Size = New System.Drawing.Size(121, 21)
        Me.cmbActivos.TabIndex = 212
        '
        'LabelControl10
        '
        Me.LabelControl10.Location = New System.Drawing.Point(41, 62)
        Me.LabelControl10.Name = "LabelControl10"
        Me.LabelControl10.Size = New System.Drawing.Size(51, 13)
        Me.LabelControl10.TabIndex = 213
        Me.LabelControl10.Text = "Filtrar por:"
        '
        'NavigationFrameClie
        '
        Me.NavigationFrameClie.Controls.Add(Me.NP_LISTADO)
        Me.NavigationFrameClie.Controls.Add(Me.NP_DETALLES)
        Me.NavigationFrameClie.Location = New System.Drawing.Point(13, 106)
        Me.NavigationFrameClie.Name = "NavigationFrameClie"
        Me.NavigationFrameClie.Pages.AddRange(New DevExpress.XtraBars.Navigation.NavigationPageBase() {Me.NP_LISTADO, Me.NP_DETALLES})
        Me.NavigationFrameClie.SelectedPage = Me.NP_LISTADO
        Me.NavigationFrameClie.Size = New System.Drawing.Size(1313, 553)
        Me.NavigationFrameClie.TabIndex = 218
        Me.NavigationFrameClie.Text = "NavigationFrame1"
        Me.NavigationFrameClie.TransitionAnimationProperties.FrameCount = 500
        Me.NavigationFrameClie.TransitionAnimationProperties.FrameInterval = 5000
        '
        'NP_LISTADO
        '
        Me.NP_LISTADO.Controls.Add(Me.GroupControl1)
        Me.NP_LISTADO.Name = "NP_LISTADO"
        Me.NP_LISTADO.Size = New System.Drawing.Size(1313, 553)
        '
        'GroupControl1
        '
        Me.GroupControl1.Controls.Add(Me.GridClientes)
        Me.GroupControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupControl1.Location = New System.Drawing.Point(0, 0)
        Me.GroupControl1.Name = "GroupControl1"
        Me.GroupControl1.Size = New System.Drawing.Size(1313, 553)
        Me.GroupControl1.TabIndex = 174
        Me.GroupControl1.Text = "Listaod de Clientes"
        '
        'NP_DETALLES
        '
        Me.NP_DETALLES.Controls.Add(Me.GroupControl8)
        Me.NP_DETALLES.Name = "NP_DETALLES"
        Me.NP_DETALLES.Size = New System.Drawing.Size(1313, 553)
        '
        'btnAtras
        '
        Me.btnAtras.Appearance.Font = New System.Drawing.Font("Tahoma", 6.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAtras.Appearance.ForeColor = System.Drawing.Color.SteelBlue
        Me.btnAtras.Appearance.Options.UseFont = True
        Me.btnAtras.Appearance.Options.UseForeColor = True
        Me.btnAtras.AppearanceHovered.BackColor = System.Drawing.Color.AliceBlue
        Me.btnAtras.AppearanceHovered.Options.UseBackColor = True
        Me.btnAtras.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnAtras.ImageOptions.Image = Global.Ares.My.Resources.Resources.bt20
        Me.btnAtras.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnAtras.Location = New System.Drawing.Point(543, 26)
        Me.btnAtras.Name = "btnAtras"
        Me.btnAtras.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.[False]
        Me.btnAtras.Size = New System.Drawing.Size(135, 52)
        Me.btnAtras.TabIndex = 191
        Me.btnAtras.Text = "Atras"
        Me.btnAtras.Visible = False
        '
        'viewClientes
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.NavigationFrameClie)
        Me.Controls.Add(Me.LabelControl10)
        Me.Controls.Add(Me.cmbActivos)
        Me.Controls.Add(Me.btnCambioRutas)
        Me.Controls.Add(Me.btnExportarClientes)
        Me.Controls.Add(Me.btnCensoOnline)
        Me.Controls.Add(Me.btnRecargar)
        Me.Controls.Add(Me.btnNuevo)
        Me.Controls.Add(Me.FlyoutNuevoCliente)
        Me.Controls.Add(Me.LabelControl150)
        Me.Controls.Add(Me.barDockControlLeft)
        Me.Controls.Add(Me.barDockControlRight)
        Me.Controls.Add(Me.barDockControlBottom)
        Me.Controls.Add(Me.barDockControlTop)
        Me.Name = "viewClientes"
        Me.Size = New System.Drawing.Size(1400, 681)
        CType(Me.GridClientes, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblClientesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DSGeneral, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridViewClientes, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl8, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl8.ResumeLayout(False)
        Me.GroupControl8.PerformLayout()
        CType(Me.lbClienteLong.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lbClienteLat.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtClienteNombreNegocio.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtClientesCodclie.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtClientesProvincia.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtClientesEmail.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtClientesTelefonos.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtClientesDireccion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtClientesNombre.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtClientesNit.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadialMenuClientes, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BarManager1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FlyoutNuevoCliente, System.ComponentModel.ISupportInitialize).EndInit()
        Me.FlyoutNuevoCliente.ResumeLayout(False)
        CType(Me.FlyoutPanelControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.FlyoutPanelControl1.ResumeLayout(False)
        CType(Me.NavigationFrameClie, System.ComponentModel.ISupportInitialize).EndInit()
        Me.NavigationFrameClie.ResumeLayout(False)
        Me.NP_LISTADO.ResumeLayout(False)
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        Me.NP_DETALLES.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents GridClientes As DevExpress.XtraGrid.GridControl
    Friend WithEvents GroupControl8 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents lbClientesRuta As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmbClientesRuta As ComboBox
    Friend WithEvents cmdClientesCancelarEdit As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl159 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl158 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmbClientesDepartamento As ComboBox
    Friend WithEvents cmdClientesGuardar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents cmbClientesMunicipio As ComboBox
    Friend WithEvents LabelControl152 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtClientesEmail As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl153 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtClientesTelefonos As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl155 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtClientesDireccion As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl157 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtClientesNit As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl150 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents RadialMenuClientes As DevExpress.XtraBars.Ribbon.RadialMenu
    Friend WithEvents BarButtonItemClientesVerInfo As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarManager1 As DevExpress.XtraBars.BarManager
    Friend WithEvents barDockControlTop As DevExpress.XtraBars.BarDockControl
    Friend WithEvents barDockControlBottom As DevExpress.XtraBars.BarDockControl
    Friend WithEvents barDockControlLeft As DevExpress.XtraBars.BarDockControl
    Friend WithEvents barDockControlRight As DevExpress.XtraBars.BarDockControl
    Friend WithEvents BarButtonItemClientesEditar As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarButtonItemClientesVentasMes As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarButtonItemClientesCalificar As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarButtonItemClientesEliminar As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtClientesProvincia As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmbTipoPrecio As ComboBox
    Friend WithEvents FlyoutNuevoCliente As DevExpress.Utils.FlyoutPanel
    Friend WithEvents FlyoutPanelControl1 As DevExpress.Utils.FlyoutPanelControl
    Friend WithEvents GridViewClientes As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents TblClientesBindingSource As BindingSource
    Friend WithEvents DSGeneral As DSGeneral
    Friend WithEvents colCODCLIENTE As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colNIT As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colNOMBRECLIENTE As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDIRCLIENTE As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDESMUNICIPIO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDESDEPARTAMENTO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colSALDO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCATEGORIA As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colTELEFONOCLIENTE As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colEMAILCLIENTE As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colHABILITADO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colFECHAINICIO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents btnNuevo As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents SimpleButton1 As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents colCODRUTA As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDESRUTA As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents BarButtonItemRptProductosRes As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarButtonItemRptProductosDetalle As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarButtonItem1 As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents LabelControl4 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmbClienteDiaVisita As ComboBox
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtClientesCodclie As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl6 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtClienteNombreNegocio As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl5 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmbClienteTipoNegocio As ComboBox
    Friend WithEvents LabelControl156 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtClientesNombre As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl7 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents colNEGOCIO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDIAVISITA As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents LabelControl8 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbClienteLong As DevExpress.XtraEditors.TextEdit
    Friend WithEvents lbClienteLat As DevExpress.XtraEditors.TextEdit
    Friend WithEvents btnRecargar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnCensoOnline As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnExportarClientes As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents BarButtonItemSubirCliente As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btnCambioRutas As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl9 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmbSector As ComboBox
    Friend WithEvents LabelControl10 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmbActivos As ComboBox
    Friend WithEvents colGPS As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents NavigationFrameClie As DevExpress.XtraBars.Navigation.NavigationFrame
    Friend WithEvents NP_LISTADO As DevExpress.XtraBars.Navigation.NavigationPage
    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents NP_DETALLES As DevExpress.XtraBars.Navigation.NavigationPage
    Friend WithEvents btnAtras As DevExpress.XtraEditors.SimpleButton
End Class

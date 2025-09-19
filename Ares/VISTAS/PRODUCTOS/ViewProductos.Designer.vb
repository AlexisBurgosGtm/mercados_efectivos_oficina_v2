<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ViewProductos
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ViewProductos))
        Dim WindowsUIButtonImageOptions1 As DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions = New DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions()
        Dim WindowsUIButtonImageOptions2 As DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions = New DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions()
        Me.RadialMenuProductos = New DevExpress.XtraBars.Ribbon.RadialMenu(Me.components)
        Me.BarButtonItemProductosCambiar = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButtonItemVentas = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButtonItemCompras = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButtonItemKardex = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButtonItemInfo = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButtonItemEditar = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButtonItemDesactivar = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButtonItemEliminar = New DevExpress.XtraBars.BarButtonItem()
        Me.btnRadMenPreciosCompetencia = New DevExpress.XtraBars.BarButtonItem()
        Me.BarManager1 = New DevExpress.XtraBars.BarManager(Me.components)
        Me.barDockControlTop = New DevExpress.XtraBars.BarDockControl()
        Me.barDockControlBottom = New DevExpress.XtraBars.BarDockControl()
        Me.barDockControlLeft = New DevExpress.XtraBars.BarDockControl()
        Me.barDockControlRight = New DevExpress.XtraBars.BarDockControl()
        Me.NavigationFrame = New DevExpress.XtraBars.Navigation.NavigationFrame()
        Me.NP_Listado = New DevExpress.XtraBars.Navigation.NavigationPage()
        Me.lbTotalProductos = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl12 = New DevExpress.XtraEditors.LabelControl()
        Me.SimpleButton1 = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl31 = New DevExpress.XtraEditors.LabelControl()
        Me.cmbProductosFiltroHabilitado = New System.Windows.Forms.ComboBox()
        Me.SplitContainerControl1 = New DevExpress.XtraEditors.SplitContainerControl()
        Me.GridProductos = New DevExpress.XtraGrid.GridControl()
        Me.TblProductosBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DSGeneral = New Ares.DSGeneral()
        Me.GridViewProductos = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.colCodprod = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDesprod = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDesprod2 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDesprod3 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.coluxc = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCostoUnitario = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDesMarca = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDesClaUno = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDesClaDos = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDesClaTres = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colFotoProd = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colTipoProd = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.GridColumn1 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.FlyoutOpcionesAvanzadas = New DevExpress.Utils.FlyoutPanel()
        Me.FlyoutPanelControl2 = New DevExpress.Utils.FlyoutPanelControl()
        Me.GroupControl2 = New DevExpress.XtraEditors.GroupControl()
        Me.btnConfigActualizarCostos = New DevExpress.XtraEditors.SimpleButton()
        Me.btnSincronizarTodo = New DevExpress.XtraEditors.SimpleButton()
        Me.GroupControl1 = New DevExpress.XtraEditors.GroupControl()
        Me.LabelControl11 = New DevExpress.XtraEditors.LabelControl()
        Me.dgvMedidasPrecios = New System.Windows.Forms.DataGridView()
        Me.TblPreciosBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DSPRODUCTOSBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DSPRODUCTOS = New Ares.DSPRODUCTOS()
        Me.productos_WindowsUIButton = New DevExpress.XtraBars.Docking2010.WindowsUIButtonPanel()
        Me.GridProductosKardex = New DevExpress.XtraGrid.GridControl()
        Me.GridView1 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.lbNewProductosDesc3 = New System.Windows.Forms.TextBox()
        Me.lbNewProductosDescripcion = New System.Windows.Forms.TextBox()
        Me.lbNewProductosCodigo = New DevExpress.XtraEditors.TextEdit()
        Me.lbNewProductosDescripcion3 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl176 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl175 = New DevExpress.XtraEditors.LabelControl()
        Me.lbNewProductosCosto = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl174 = New DevExpress.XtraEditors.LabelControl()
        Me.cmdNewProductosNuevo = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl()
        Me.NP_Detalle = New DevExpress.XtraBars.Navigation.NavigationPage()
        Me.btnAtras = New DevExpress.XtraEditors.SimpleButton()
        Me.GroupControl6 = New DevExpress.XtraEditors.GroupControl()
        Me.LabelControl10 = New DevExpress.XtraEditors.LabelControl()
        Me.btnProductoEliminarReceta = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl9 = New DevExpress.XtraEditors.LabelControl()
        Me.btnAgregarReceta = New DevExpress.XtraEditors.SimpleButton()
        Me.DgwReceta = New System.Windows.Forms.DataGridView()
        Me.CODPRODDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DESPRODDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CODMEDIDADataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CANTIDADDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TOTALUNIDADESDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.COSTODataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TOTALCOSTODataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TblRecetaBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.GridProductoPrecios = New System.Windows.Forms.DataGridView()
        Me.IDDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CODMEDIDADataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.EQUIVALEDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.COSTODataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PRECIODataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.UTILIDADDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.MARGENDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.MAYOREOADataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.MAYOREOBDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.MAYOREOCDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.HABILITADODataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.MARGENCONFIG = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.cmdProductoAgregarPrecio = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl180 = New DevExpress.XtraEditors.LabelControl()
        Me.txtProductoCostoUnitario = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl19 = New DevExpress.XtraEditors.LabelControl()
        Me.imgProductosFotoProducto = New DevExpress.XtraEditors.PictureEdit()
        Me.LabelControl49 = New DevExpress.XtraEditors.LabelControl()
        Me.cmdProductoCancelarEdicion = New DevExpress.XtraEditors.SimpleButton()
        Me.cmdProductoGuardar = New DevExpress.XtraEditors.SimpleButton()
        Me.groupproducots = New DevExpress.XtraEditors.GroupControl()
        Me.btnDesEscalasPrecio = New DevExpress.XtraEditors.SimpleButton()
        Me.cmbColor = New System.Windows.Forms.ComboBox()
        Me.FlyoutPanelSeries = New DevExpress.Utils.FlyoutPanel()
        Me.FlyoutPanelControl1 = New DevExpress.Utils.FlyoutPanelControl()
        Me.btnSerieCerrarPanel = New DevExpress.XtraEditors.SimpleButton()
        Me.dgvSeries = New DevExpress.XtraGrid.GridControl()
        Me.TblSeriesBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.GridViewSeries = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.colID = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colNOSERIE = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCOLOR = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.btnSerieCancelar = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl5 = New DevExpress.XtraEditors.LabelControl()
        Me.btnEliminarTodos = New DevExpress.XtraEditors.SimpleButton()
        Me.btnSerieGuardar = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl4 = New DevExpress.XtraEditors.LabelControl()
        Me.txtSerieColor = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl()
        Me.txtSerieNoSerie = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl8 = New DevExpress.XtraEditors.LabelControl()
        Me.cmbTipoProd = New System.Windows.Forms.ComboBox()
        Me.LabelControl7 = New DevExpress.XtraEditors.LabelControl()
        Me.SwitchExento = New DevExpress.XtraEditors.ToggleSwitch()
        Me.LabelControl6 = New DevExpress.XtraEditors.LabelControl()
        Me.txtProductoInvMinimo = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        Me.btnSeries = New DevExpress.XtraEditors.SimpleButton()
        Me.SwitchSeries = New DevExpress.XtraEditors.ToggleSwitch()
        Me.lbProductoSerie = New DevExpress.XtraEditors.LabelControl()
        Me.txtProductoFechaVence = New DevExpress.XtraEditors.DateEdit()
        Me.LabelControl50 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl32 = New DevExpress.XtraEditors.LabelControl()
        Me.txtProductosUxc = New DevExpress.XtraEditors.TextEdit()
        Me.cmdProductosQuitarFoto = New DevExpress.XtraEditors.SimpleButton()
        Me.txtProductosRutaFoto = New DevExpress.XtraEditors.TextEdit()
        Me.cmdProductoTomarFoto = New DevExpress.XtraEditors.SimpleButton()
        Me.cmdProductoBuscarFoto = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl30 = New DevExpress.XtraEditors.LabelControl()
        Me.cmbProductoClaseTres = New System.Windows.Forms.ComboBox()
        Me.LabelControl29 = New DevExpress.XtraEditors.LabelControl()
        Me.cmbProductoClaseDos = New System.Windows.Forms.ComboBox()
        Me.LabelControl28 = New DevExpress.XtraEditors.LabelControl()
        Me.cmbProductoClaseUno = New System.Windows.Forms.ComboBox()
        Me.LabelControl27 = New DevExpress.XtraEditors.LabelControl()
        Me.cmbProductoMarca = New System.Windows.Forms.ComboBox()
        Me.LbProductosDesc3 = New DevExpress.XtraEditors.LabelControl()
        Me.txtProductoDescripcion3 = New DevExpress.XtraEditors.TextEdit()
        Me.LbProductosDesc2 = New DevExpress.XtraEditors.LabelControl()
        Me.txtProductoDescripcion2 = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl18 = New DevExpress.XtraEditors.LabelControl()
        Me.txtProductoDescripcion = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl16 = New DevExpress.XtraEditors.LabelControl()
        Me.txtProductoCodigo2 = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl15 = New DevExpress.XtraEditors.LabelControl()
        Me.txtProductoCodigo = New DevExpress.XtraEditors.TextEdit()
        Me.TblSeriesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.RadialMenu1 = New DevExpress.XtraBars.Ribbon.RadialMenu(Me.components)
        Me.TblRecetaBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TimerLoader = New System.Windows.Forms.Timer(Me.components)
        Me.CODMEDIDADataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.EQUIVALEDataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.COSTODataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PRECIODataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.MAYOREOADataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.MAYOREOBDataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.MAYOREOCDataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.RadialMenuProductos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BarManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.NavigationFrame, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.NavigationFrame.SuspendLayout()
        Me.NP_Listado.SuspendLayout()
        CType(Me.SplitContainerControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SplitContainerControl1.Panel1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainerControl1.Panel1.SuspendLayout()
        CType(Me.SplitContainerControl1.Panel2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainerControl1.Panel2.SuspendLayout()
        Me.SplitContainerControl1.SuspendLayout()
        CType(Me.GridProductos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblProductosBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DSGeneral, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridViewProductos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FlyoutOpcionesAvanzadas, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.FlyoutOpcionesAvanzadas.SuspendLayout()
        CType(Me.FlyoutPanelControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.FlyoutPanelControl2.SuspendLayout()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl2.SuspendLayout()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl1.SuspendLayout()
        CType(Me.dgvMedidasPrecios, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblPreciosBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DSPRODUCTOSBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DSPRODUCTOS, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.productos_WindowsUIButton.SuspendLayout()
        CType(Me.GridProductosKardex, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lbNewProductosCodigo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.NP_Detalle.SuspendLayout()
        CType(Me.GroupControl6, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl6.SuspendLayout()
        CType(Me.DgwReceta, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblRecetaBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridProductoPrecios, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtProductoCostoUnitario.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgProductosFotoProducto.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.groupproducots, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.groupproducots.SuspendLayout()
        CType(Me.FlyoutPanelSeries, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.FlyoutPanelSeries.SuspendLayout()
        CType(Me.FlyoutPanelControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.FlyoutPanelControl1.SuspendLayout()
        CType(Me.dgvSeries, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblSeriesBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridViewSeries, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtSerieColor.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtSerieNoSerie.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchExento.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtProductoInvMinimo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchSeries.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtProductoFechaVence.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtProductoFechaVence.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtProductosUxc.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtProductosRutaFoto.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtProductoDescripcion3.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtProductoDescripcion2.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtProductoDescripcion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtProductoCodigo2.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtProductoCodigo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblSeriesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadialMenu1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblRecetaBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'RadialMenuProductos
        '
        Me.RadialMenuProductos.AutoExpand = True
        Me.RadialMenuProductos.Glyph = CType(resources.GetObject("RadialMenuProductos.Glyph"), System.Drawing.Image)
        Me.RadialMenuProductos.InnerRadius = 20
        Me.RadialMenuProductos.ItemAutoSize = DevExpress.XtraBars.Ribbon.RadialMenuItemAutoSize.Spring
        Me.RadialMenuProductos.LinksPersistInfo.AddRange(New DevExpress.XtraBars.LinkPersistInfo() {New DevExpress.XtraBars.LinkPersistInfo(Me.BarButtonItemProductosCambiar), New DevExpress.XtraBars.LinkPersistInfo(Me.BarButtonItemVentas), New DevExpress.XtraBars.LinkPersistInfo(Me.BarButtonItemCompras), New DevExpress.XtraBars.LinkPersistInfo(Me.BarButtonItemKardex), New DevExpress.XtraBars.LinkPersistInfo(Me.BarButtonItemInfo), New DevExpress.XtraBars.LinkPersistInfo(Me.BarButtonItemEditar), New DevExpress.XtraBars.LinkPersistInfo(Me.BarButtonItemDesactivar), New DevExpress.XtraBars.LinkPersistInfo(Me.BarButtonItemEliminar), New DevExpress.XtraBars.LinkPersistInfo(Me.btnRadMenPreciosCompetencia)})
        Me.RadialMenuProductos.Manager = Me.BarManager1
        Me.RadialMenuProductos.MenuRadius = 220
        Me.RadialMenuProductos.Name = "RadialMenuProductos"
        '
        'BarButtonItemProductosCambiar
        '
        Me.BarButtonItemProductosCambiar.Caption = "Cambiar Código"
        Me.BarButtonItemProductosCambiar.CloseRadialMenuOnItemClick = True
        Me.BarButtonItemProductosCambiar.GroupIndex = 7
        Me.BarButtonItemProductosCambiar.Id = 0
        Me.BarButtonItemProductosCambiar.ImageOptions.Image = CType(resources.GetObject("BarButtonItemProductosCambiar.ImageOptions.Image"), System.Drawing.Image)
        Me.BarButtonItemProductosCambiar.Name = "BarButtonItemProductosCambiar"
        '
        'BarButtonItemVentas
        '
        Me.BarButtonItemVentas.Caption = "Ventas del Mes"
        Me.BarButtonItemVentas.CloseRadialMenuOnItemClick = True
        Me.BarButtonItemVentas.GroupIndex = 3
        Me.BarButtonItemVentas.Id = 1
        Me.BarButtonItemVentas.ImageOptions.Image = CType(resources.GetObject("BarButtonItemVentas.ImageOptions.Image"), System.Drawing.Image)
        Me.BarButtonItemVentas.Name = "BarButtonItemVentas"
        '
        'BarButtonItemCompras
        '
        Me.BarButtonItemCompras.Caption = "Compras del Año"
        Me.BarButtonItemCompras.CloseRadialMenuOnItemClick = True
        Me.BarButtonItemCompras.GroupIndex = 4
        Me.BarButtonItemCompras.Id = 2
        Me.BarButtonItemCompras.ImageOptions.Image = CType(resources.GetObject("BarButtonItemCompras.ImageOptions.Image"), System.Drawing.Image)
        Me.BarButtonItemCompras.Name = "BarButtonItemCompras"
        '
        'BarButtonItemKardex
        '
        Me.BarButtonItemKardex.Caption = "Kardex del Año"
        Me.BarButtonItemKardex.CloseRadialMenuOnItemClick = True
        Me.BarButtonItemKardex.GroupIndex = 5
        Me.BarButtonItemKardex.Id = 3
        Me.BarButtonItemKardex.ImageOptions.Image = CType(resources.GetObject("BarButtonItemKardex.ImageOptions.Image"), System.Drawing.Image)
        Me.BarButtonItemKardex.Name = "BarButtonItemKardex"
        '
        'BarButtonItemInfo
        '
        Me.BarButtonItemInfo.Caption = "Ver Información"
        Me.BarButtonItemInfo.CloseRadialMenuOnItemClick = True
        Me.BarButtonItemInfo.Id = 4
        Me.BarButtonItemInfo.ImageOptions.Image = CType(resources.GetObject("BarButtonItemInfo.ImageOptions.Image"), System.Drawing.Image)
        Me.BarButtonItemInfo.Name = "BarButtonItemInfo"
        '
        'BarButtonItemEditar
        '
        Me.BarButtonItemEditar.Caption = "Editar"
        Me.BarButtonItemEditar.CloseRadialMenuOnItemClick = True
        Me.BarButtonItemEditar.GroupIndex = 1
        Me.BarButtonItemEditar.Id = 5
        Me.BarButtonItemEditar.ImageOptions.Image = CType(resources.GetObject("BarButtonItemEditar.ImageOptions.Image"), System.Drawing.Image)
        Me.BarButtonItemEditar.Name = "BarButtonItemEditar"
        '
        'BarButtonItemDesactivar
        '
        Me.BarButtonItemDesactivar.Caption = "Desactivar/Activar"
        Me.BarButtonItemDesactivar.CloseRadialMenuOnItemClick = True
        Me.BarButtonItemDesactivar.GroupIndex = 2
        Me.BarButtonItemDesactivar.Id = 6
        Me.BarButtonItemDesactivar.ImageOptions.Image = CType(resources.GetObject("BarButtonItemDesactivar.ImageOptions.Image"), System.Drawing.Image)
        Me.BarButtonItemDesactivar.Name = "BarButtonItemDesactivar"
        '
        'BarButtonItemEliminar
        '
        Me.BarButtonItemEliminar.Caption = "Eliminar"
        Me.BarButtonItemEliminar.CloseRadialMenuOnItemClick = True
        Me.BarButtonItemEliminar.GroupIndex = 6
        Me.BarButtonItemEliminar.Id = 7
        Me.BarButtonItemEliminar.ImageOptions.Image = CType(resources.GetObject("BarButtonItemEliminar.ImageOptions.Image"), System.Drawing.Image)
        Me.BarButtonItemEliminar.Name = "BarButtonItemEliminar"
        '
        'btnRadMenPreciosCompetencia
        '
        Me.btnRadMenPreciosCompetencia.Caption = "Otros Proveedores"
        Me.btnRadMenPreciosCompetencia.CloseRadialMenuOnItemClick = True
        Me.btnRadMenPreciosCompetencia.Id = 8
        Me.btnRadMenPreciosCompetencia.ImageOptions.Image = CType(resources.GetObject("btnRadMenPreciosCompetencia.ImageOptions.Image"), System.Drawing.Image)
        Me.btnRadMenPreciosCompetencia.Name = "btnRadMenPreciosCompetencia"
        '
        'BarManager1
        '
        Me.BarManager1.DockControls.Add(Me.barDockControlTop)
        Me.BarManager1.DockControls.Add(Me.barDockControlBottom)
        Me.BarManager1.DockControls.Add(Me.barDockControlLeft)
        Me.BarManager1.DockControls.Add(Me.barDockControlRight)
        Me.BarManager1.Form = Me
        Me.BarManager1.Items.AddRange(New DevExpress.XtraBars.BarItem() {Me.BarButtonItemInfo, Me.BarButtonItemEditar, Me.BarButtonItemDesactivar, Me.BarButtonItemVentas, Me.BarButtonItemCompras, Me.BarButtonItemKardex, Me.BarButtonItemEliminar, Me.BarButtonItemProductosCambiar, Me.btnRadMenPreciosCompetencia})
        Me.BarManager1.MaxItemId = 9
        Me.BarManager1.UseAltKeyForMenu = False
        Me.BarManager1.UseF10KeyForMenu = False
        '
        'barDockControlTop
        '
        Me.barDockControlTop.CausesValidation = False
        Me.barDockControlTop.Dock = System.Windows.Forms.DockStyle.Top
        Me.barDockControlTop.Location = New System.Drawing.Point(0, 0)
        Me.barDockControlTop.Manager = Me.BarManager1
        Me.barDockControlTop.Size = New System.Drawing.Size(1233, 0)
        '
        'barDockControlBottom
        '
        Me.barDockControlBottom.CausesValidation = False
        Me.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.barDockControlBottom.Location = New System.Drawing.Point(0, 696)
        Me.barDockControlBottom.Manager = Me.BarManager1
        Me.barDockControlBottom.Size = New System.Drawing.Size(1233, 0)
        '
        'barDockControlLeft
        '
        Me.barDockControlLeft.CausesValidation = False
        Me.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left
        Me.barDockControlLeft.Location = New System.Drawing.Point(0, 0)
        Me.barDockControlLeft.Manager = Me.BarManager1
        Me.barDockControlLeft.Size = New System.Drawing.Size(0, 696)
        '
        'barDockControlRight
        '
        Me.barDockControlRight.CausesValidation = False
        Me.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right
        Me.barDockControlRight.Location = New System.Drawing.Point(1233, 0)
        Me.barDockControlRight.Manager = Me.BarManager1
        Me.barDockControlRight.Size = New System.Drawing.Size(0, 696)
        '
        'NavigationFrame
        '
        Me.NavigationFrame.Controls.Add(Me.NP_Listado)
        Me.NavigationFrame.Controls.Add(Me.NP_Detalle)
        Me.NavigationFrame.Dock = System.Windows.Forms.DockStyle.Fill
        Me.NavigationFrame.Location = New System.Drawing.Point(0, 0)
        Me.NavigationFrame.Name = "NavigationFrame"
        Me.NavigationFrame.Pages.AddRange(New DevExpress.XtraBars.Navigation.NavigationPageBase() {Me.NP_Listado, Me.NP_Detalle})
        Me.NavigationFrame.SelectedPage = Me.NP_Listado
        Me.NavigationFrame.Size = New System.Drawing.Size(1233, 696)
        Me.NavigationFrame.TabIndex = 211
        Me.NavigationFrame.Text = "NavigationFrame1"
        Me.NavigationFrame.TransitionAnimationProperties.FrameCount = 500
        Me.NavigationFrame.TransitionAnimationProperties.FrameInterval = 5000
        '
        'NP_Listado
        '
        Me.NP_Listado.Controls.Add(Me.lbTotalProductos)
        Me.NP_Listado.Controls.Add(Me.LabelControl12)
        Me.NP_Listado.Controls.Add(Me.SimpleButton1)
        Me.NP_Listado.Controls.Add(Me.LabelControl31)
        Me.NP_Listado.Controls.Add(Me.cmbProductosFiltroHabilitado)
        Me.NP_Listado.Controls.Add(Me.SplitContainerControl1)
        Me.NP_Listado.Controls.Add(Me.cmdNewProductosNuevo)
        Me.NP_Listado.Controls.Add(Me.LabelControl3)
        Me.NP_Listado.Name = "NP_Listado"
        Me.NP_Listado.Size = New System.Drawing.Size(1233, 696)
        '
        'lbTotalProductos
        '
        Me.lbTotalProductos.Appearance.Font = New System.Drawing.Font("Tahoma", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbTotalProductos.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lbTotalProductos.Appearance.Options.UseFont = True
        Me.lbTotalProductos.Appearance.Options.UseForeColor = True
        Me.lbTotalProductos.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Horizontal
        Me.lbTotalProductos.Location = New System.Drawing.Point(528, 20)
        Me.lbTotalProductos.Name = "lbTotalProductos"
        Me.lbTotalProductos.Size = New System.Drawing.Size(119, 33)
        Me.lbTotalProductos.TabIndex = 212
        Me.lbTotalProductos.Text = "9999999"
        '
        'LabelControl12
        '
        Me.LabelControl12.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl12.Appearance.Options.UseFont = True
        Me.LabelControl12.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Horizontal
        Me.LabelControl12.Location = New System.Drawing.Point(407, 29)
        Me.LabelControl12.Name = "LabelControl12"
        Me.LabelControl12.Size = New System.Drawing.Size(113, 16)
        Me.LabelControl12.TabIndex = 211
        Me.LabelControl12.Text = "Productos Actuales:"
        '
        'SimpleButton1
        '
        Me.SimpleButton1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.SimpleButton1.ImageOptions.Image = CType(resources.GetObject("SimpleButton1.ImageOptions.Image"), System.Drawing.Image)
        Me.SimpleButton1.Location = New System.Drawing.Point(1076, 17)
        Me.SimpleButton1.Name = "SimpleButton1"
        Me.SimpleButton1.Size = New System.Drawing.Size(152, 50)
        Me.SimpleButton1.TabIndex = 210
        Me.SimpleButton1.Text = "Opciones Avanzadas"
        '
        'LabelControl31
        '
        Me.LabelControl31.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl31.Appearance.Options.UseFont = True
        Me.LabelControl31.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Horizontal
        Me.LabelControl31.Location = New System.Drawing.Point(24, 51)
        Me.LabelControl31.Name = "LabelControl31"
        Me.LabelControl31.Size = New System.Drawing.Size(82, 16)
        Me.LabelControl31.TabIndex = 207
        Me.LabelControl31.Text = "Filtro General:"
        '
        'cmbProductosFiltroHabilitado
        '
        Me.cmbProductosFiltroHabilitado.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbProductosFiltroHabilitado.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbProductosFiltroHabilitado.FormattingEnabled = True
        Me.cmbProductosFiltroHabilitado.Items.AddRange(New Object() {"HABILITADOS", "DESHABILITADOS", "TODOS"})
        Me.cmbProductosFiltroHabilitado.Location = New System.Drawing.Point(115, 49)
        Me.cmbProductosFiltroHabilitado.Name = "cmbProductosFiltroHabilitado"
        Me.cmbProductosFiltroHabilitado.Size = New System.Drawing.Size(135, 21)
        Me.cmbProductosFiltroHabilitado.TabIndex = 206
        '
        'SplitContainerControl1
        '
        Me.SplitContainerControl1.CollapsePanel = DevExpress.XtraEditors.SplitCollapsePanel.Panel2
        Me.SplitContainerControl1.Location = New System.Drawing.Point(8, 79)
        Me.SplitContainerControl1.Name = "SplitContainerControl1"
        '
        'SplitContainerControl1.Panel1
        '
        Me.SplitContainerControl1.Panel1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.SplitContainerControl1.Panel1.Controls.Add(Me.GridProductos)
        Me.SplitContainerControl1.Panel1.Controls.Add(Me.FlyoutOpcionesAvanzadas)
        Me.SplitContainerControl1.Panel1.Text = "Panel1"
        '
        'SplitContainerControl1.Panel2
        '
        Me.SplitContainerControl1.Panel2.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.SplitContainerControl1.Panel2.Controls.Add(Me.GroupControl1)
        Me.SplitContainerControl1.Panel2.Text = "Panel2"
        Me.SplitContainerControl1.Size = New System.Drawing.Size(1222, 605)
        Me.SplitContainerControl1.SplitterPosition = 880
        Me.SplitContainerControl1.TabIndex = 205
        Me.SplitContainerControl1.Text = "SplitContainerControl1"
        '
        'GridProductos
        '
        Me.GridProductos.DataSource = Me.TblProductosBindingSource
        Me.GridProductos.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GridProductos.Location = New System.Drawing.Point(0, 0)
        Me.GridProductos.MainView = Me.GridViewProductos
        Me.GridProductos.Name = "GridProductos"
        Me.GridProductos.Size = New System.Drawing.Size(876, 601)
        Me.GridProductos.TabIndex = 1
        Me.GridProductos.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridViewProductos})
        '
        'TblProductosBindingSource
        '
        Me.TblProductosBindingSource.DataMember = "tblProductos"
        Me.TblProductosBindingSource.DataSource = Me.DSGeneral
        '
        'DSGeneral
        '
        Me.DSGeneral.DataSetName = "DSGeneral"
        Me.DSGeneral.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'GridViewProductos
        '
        Me.GridViewProductos.Appearance.Empty.BackColor = System.Drawing.Color.White
        Me.GridViewProductos.Appearance.Empty.Options.UseBackColor = True
        Me.GridViewProductos.Appearance.EvenRow.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.GridViewProductos.Appearance.EvenRow.Options.UseBackColor = True
        Me.GridViewProductos.Appearance.FixedLine.BackColor = System.Drawing.Color.Gray
        Me.GridViewProductos.Appearance.FixedLine.ForeColor = System.Drawing.Color.White
        Me.GridViewProductos.Appearance.FixedLine.Options.UseBackColor = True
        Me.GridViewProductos.Appearance.FixedLine.Options.UseForeColor = True
        Me.GridViewProductos.Appearance.FocusedCell.BackColor = System.Drawing.Color.AliceBlue
        Me.GridViewProductos.Appearance.FocusedCell.BorderColor = System.Drawing.Color.White
        Me.GridViewProductos.Appearance.FocusedCell.ForeColor = System.Drawing.Color.DimGray
        Me.GridViewProductos.Appearance.FocusedCell.Options.UseBackColor = True
        Me.GridViewProductos.Appearance.FocusedCell.Options.UseBorderColor = True
        Me.GridViewProductos.Appearance.FocusedCell.Options.UseForeColor = True
        Me.GridViewProductos.Appearance.selectedRow.BackColor = System.Drawing.Color.AliceBlue
        Me.GridViewProductos.Appearance.selectedRow.BorderColor = System.Drawing.Color.White
        Me.GridViewProductos.Appearance.selectedRow.ForeColor = System.Drawing.Color.DimGray
        Me.GridViewProductos.Appearance.selectedRow.Options.UseBackColor = True
        Me.GridViewProductos.Appearance.selectedRow.Options.UseBorderColor = True
        Me.GridViewProductos.Appearance.selectedRow.Options.UseForeColor = True
        Me.GridViewProductos.Appearance.GroupPanel.BackColor = System.Drawing.Color.DarkOrange
        Me.GridViewProductos.Appearance.GroupPanel.ForeColor = System.Drawing.Color.White
        Me.GridViewProductos.Appearance.GroupPanel.Options.UseBackColor = True
        Me.GridViewProductos.Appearance.GroupPanel.Options.UseForeColor = True
        Me.GridViewProductos.Appearance.GroupRow.BackColor = System.Drawing.Color.Gray
        Me.GridViewProductos.Appearance.GroupRow.BorderColor = System.Drawing.Color.White
        Me.GridViewProductos.Appearance.GroupRow.ForeColor = System.Drawing.Color.White
        Me.GridViewProductos.Appearance.GroupRow.Options.UseBackColor = True
        Me.GridViewProductos.Appearance.GroupRow.Options.UseBorderColor = True
        Me.GridViewProductos.Appearance.GroupRow.Options.UseForeColor = True
        Me.GridViewProductos.Appearance.SelectedRow.BackColor = System.Drawing.Color.AliceBlue
        Me.GridViewProductos.Appearance.SelectedRow.BorderColor = System.Drawing.Color.White
        Me.GridViewProductos.Appearance.SelectedRow.ForeColor = System.Drawing.Color.DimGray
        Me.GridViewProductos.Appearance.SelectedRow.Options.UseBackColor = True
        Me.GridViewProductos.Appearance.SelectedRow.Options.UseBorderColor = True
        Me.GridViewProductos.Appearance.SelectedRow.Options.UseForeColor = True
        Me.GridViewProductos.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.colCodprod, Me.colDesprod, Me.colDesprod2, Me.colDesprod3, Me.coluxc, Me.colCostoUnitario, Me.colDesMarca, Me.colDesClaUno, Me.colDesClaDos, Me.colDesClaTres, Me.colFotoProd, Me.colTipoProd, Me.GridColumn1})
        Me.GridViewProductos.GridControl = Me.GridProductos
        Me.GridViewProductos.Name = "GridViewProductos"
        Me.GridViewProductos.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.[False]
        Me.GridViewProductos.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.[False]
        Me.GridViewProductos.OptionsBehavior.Editable = False
        Me.GridViewProductos.OptionsBehavior.ReadOnly = True
        Me.GridViewProductos.OptionsView.ShowAutoFilterRow = True
        '
        'colCodprod
        '
        Me.colCodprod.Caption = "Código"
        Me.colCodprod.FieldName = "Codprod"
        Me.colCodprod.Name = "colCodprod"
        Me.colCodprod.Visible = True
        Me.colCodprod.VisibleIndex = 0
        Me.colCodprod.Width = 88
        '
        'colDesprod
        '
        Me.colDesprod.Caption = "Producto"
        Me.colDesprod.FieldName = "Desprod"
        Me.colDesprod.Name = "colDesprod"
        Me.colDesprod.Visible = True
        Me.colDesprod.VisibleIndex = 1
        Me.colDesprod.Width = 304
        '
        'colDesprod2
        '
        Me.colDesprod2.Caption = "Componente"
        Me.colDesprod2.FieldName = "Desprod2"
        Me.colDesprod2.Name = "colDesprod2"
        Me.colDesprod2.Width = 168
        '
        'colDesprod3
        '
        Me.colDesprod3.FieldName = "Desprod3"
        Me.colDesprod3.Name = "colDesprod3"
        Me.colDesprod3.Width = 44
        '
        'coluxc
        '
        Me.coluxc.FieldName = "uxc"
        Me.coluxc.Name = "coluxc"
        Me.coluxc.Visible = True
        Me.coluxc.VisibleIndex = 5
        Me.coluxc.Width = 45
        '
        'colCostoUnitario
        '
        Me.colCostoUnitario.Caption = "Costo"
        Me.colCostoUnitario.FieldName = "CostoUnitario"
        Me.colCostoUnitario.Name = "colCostoUnitario"
        Me.colCostoUnitario.Visible = True
        Me.colCostoUnitario.VisibleIndex = 2
        Me.colCostoUnitario.Width = 70
        '
        'colDesMarca
        '
        Me.colDesMarca.Caption = "Marca"
        Me.colDesMarca.FieldName = "DesMarca"
        Me.colDesMarca.Name = "colDesMarca"
        Me.colDesMarca.Visible = True
        Me.colDesMarca.VisibleIndex = 3
        Me.colDesMarca.Width = 180
        '
        'colDesClaUno
        '
        Me.colDesClaUno.Caption = "ClasifUno"
        Me.colDesClaUno.FieldName = "DesClaUno"
        Me.colDesClaUno.Name = "colDesClaUno"
        Me.colDesClaUno.Width = 46
        '
        'colDesClaDos
        '
        Me.colDesClaDos.Caption = "ClasifDos"
        Me.colDesClaDos.FieldName = "DesClaDos"
        Me.colDesClaDos.Name = "colDesClaDos"
        Me.colDesClaDos.Width = 58
        '
        'colDesClaTres
        '
        Me.colDesClaTres.Caption = "ClasifTres"
        Me.colDesClaTres.FieldName = "DesClaTres"
        Me.colDesClaTres.Name = "colDesClaTres"
        Me.colDesClaTres.Width = 48
        '
        'colFotoProd
        '
        Me.colFotoProd.FieldName = "FotoProd"
        Me.colFotoProd.Name = "colFotoProd"
        '
        'colTipoProd
        '
        Me.colTipoProd.Caption = "Tipo"
        Me.colTipoProd.FieldName = "TIPOPROD"
        Me.colTipoProd.Name = "colTipoProd"
        Me.colTipoProd.Visible = True
        Me.colTipoProd.VisibleIndex = 4
        Me.colTipoProd.Width = 71
        '
        'GridColumn1
        '
        Me.GridColumn1.Caption = "Actualizado"
        Me.GridColumn1.FieldName = "LASTUPDATE"
        Me.GridColumn1.Name = "GridColumn1"
        Me.GridColumn1.Visible = True
        Me.GridColumn1.VisibleIndex = 6
        Me.GridColumn1.Width = 97
        '
        'FlyoutOpcionesAvanzadas
        '
        Me.FlyoutOpcionesAvanzadas.Controls.Add(Me.FlyoutPanelControl2)
        Me.FlyoutOpcionesAvanzadas.Location = New System.Drawing.Point(272, 177)
        Me.FlyoutOpcionesAvanzadas.Name = "FlyoutOpcionesAvanzadas"
        Me.FlyoutOpcionesAvanzadas.Options.AnchorType = DevExpress.Utils.Win.PopupToolWindowAnchor.Right
        Me.FlyoutOpcionesAvanzadas.Options.CloseOnOuterClick = True
        Me.FlyoutOpcionesAvanzadas.OptionsBeakPanel.BeakLocation = DevExpress.Utils.BeakPanelBeakLocation.Right
        Me.FlyoutOpcionesAvanzadas.OptionsBeakPanel.Opacity = 0.9R
        Me.FlyoutOpcionesAvanzadas.OwnerControl = Me
        Me.FlyoutOpcionesAvanzadas.Size = New System.Drawing.Size(358, 372)
        Me.FlyoutOpcionesAvanzadas.TabIndex = 209
        '
        'FlyoutPanelControl2
        '
        Me.FlyoutPanelControl2.Controls.Add(Me.GroupControl2)
        Me.FlyoutPanelControl2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.FlyoutPanelControl2.FlyoutPanel = Me.FlyoutOpcionesAvanzadas
        Me.FlyoutPanelControl2.Location = New System.Drawing.Point(0, 0)
        Me.FlyoutPanelControl2.Name = "FlyoutPanelControl2"
        Me.FlyoutPanelControl2.Size = New System.Drawing.Size(358, 372)
        Me.FlyoutPanelControl2.TabIndex = 0
        '
        'GroupControl2
        '
        Me.GroupControl2.Controls.Add(Me.btnConfigActualizarCostos)
        Me.GroupControl2.Controls.Add(Me.btnSincronizarTodo)
        Me.GroupControl2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupControl2.Location = New System.Drawing.Point(2, 2)
        Me.GroupControl2.Name = "GroupControl2"
        Me.GroupControl2.Size = New System.Drawing.Size(354, 368)
        Me.GroupControl2.TabIndex = 0
        Me.GroupControl2.Text = "Opciones Avanzadas"
        '
        'btnConfigActualizarCostos
        '
        Me.btnConfigActualizarCostos.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.btnConfigActualizarCostos.Appearance.Options.UseFont = True
        Me.btnConfigActualizarCostos.ImageOptions.Image = CType(resources.GetObject("btnConfigActualizarCostos.ImageOptions.Image"), System.Drawing.Image)
        Me.btnConfigActualizarCostos.Location = New System.Drawing.Point(21, 226)
        Me.btnConfigActualizarCostos.Name = "btnConfigActualizarCostos"
        Me.btnConfigActualizarCostos.Size = New System.Drawing.Size(313, 54)
        Me.btnConfigActualizarCostos.TabIndex = 209
        Me.btnConfigActualizarCostos.Text = "Actualizar Costos en Medidas Precio"
        '
        'btnSincronizarTodo
        '
        Me.btnSincronizarTodo.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnSincronizarTodo.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.btnSincronizarTodo.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnSincronizarTodo.Appearance.Options.UseBackColor = True
        Me.btnSincronizarTodo.Appearance.Options.UseFont = True
        Me.btnSincronizarTodo.Appearance.Options.UseForeColor = True
        Me.btnSincronizarTodo.ImageOptions.Image = CType(resources.GetObject("btnSincronizarTodo.ImageOptions.Image"), System.Drawing.Image)
        Me.btnSincronizarTodo.Location = New System.Drawing.Point(21, 112)
        Me.btnSincronizarTodo.Name = "btnSincronizarTodo"
        Me.btnSincronizarTodo.Size = New System.Drawing.Size(313, 54)
        Me.btnSincronizarTodo.TabIndex = 208
        Me.btnSincronizarTodo.Text = "Sincronizar Catálogo en Todas las Empresas"
        '
        'GroupControl1
        '
        Me.GroupControl1.Controls.Add(Me.LabelControl11)
        Me.GroupControl1.Controls.Add(Me.dgvMedidasPrecios)
        Me.GroupControl1.Controls.Add(Me.productos_WindowsUIButton)
        Me.GroupControl1.Controls.Add(Me.lbNewProductosDesc3)
        Me.GroupControl1.Controls.Add(Me.lbNewProductosDescripcion)
        Me.GroupControl1.Controls.Add(Me.lbNewProductosCodigo)
        Me.GroupControl1.Controls.Add(Me.lbNewProductosDescripcion3)
        Me.GroupControl1.Controls.Add(Me.LabelControl176)
        Me.GroupControl1.Controls.Add(Me.LabelControl175)
        Me.GroupControl1.Controls.Add(Me.lbNewProductosCosto)
        Me.GroupControl1.Controls.Add(Me.LabelControl174)
        Me.GroupControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupControl1.Location = New System.Drawing.Point(0, 0)
        Me.GroupControl1.Name = "GroupControl1"
        Me.GroupControl1.Size = New System.Drawing.Size(328, 601)
        Me.GroupControl1.TabIndex = 12
        Me.GroupControl1.Text = "Producto Seleccionado"
        '
        'LabelControl11
        '
        Me.LabelControl11.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl11.Appearance.Options.UseFont = True
        Me.LabelControl11.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Horizontal
        Me.LabelControl11.Location = New System.Drawing.Point(9, 317)
        Me.LabelControl11.Name = "LabelControl11"
        Me.LabelControl11.Size = New System.Drawing.Size(117, 16)
        Me.LabelControl11.TabIndex = 18
        Me.LabelControl11.Text = "Medidas de Precio"
        '
        'dgvMedidasPrecios
        '
        Me.dgvMedidasPrecios.AllowUserToAddRows = False
        Me.dgvMedidasPrecios.AllowUserToDeleteRows = False
        Me.dgvMedidasPrecios.AutoGenerateColumns = False
        Me.dgvMedidasPrecios.BackgroundColor = System.Drawing.Color.White
        Me.dgvMedidasPrecios.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvMedidasPrecios.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.CODMEDIDADataGridViewTextBoxColumn2, Me.EQUIVALEDataGridViewTextBoxColumn1, Me.COSTODataGridViewTextBoxColumn2, Me.PRECIODataGridViewTextBoxColumn1, Me.MAYOREOADataGridViewTextBoxColumn1, Me.MAYOREOBDataGridViewTextBoxColumn1, Me.MAYOREOCDataGridViewTextBoxColumn1})
        Me.dgvMedidasPrecios.DataSource = Me.TblPreciosBindingSource
        Me.dgvMedidasPrecios.Location = New System.Drawing.Point(5, 336)
        Me.dgvMedidasPrecios.MultiSelect = False
        Me.dgvMedidasPrecios.Name = "dgvMedidasPrecios"
        Me.dgvMedidasPrecios.RowHeadersVisible = False
        Me.dgvMedidasPrecios.Size = New System.Drawing.Size(318, 180)
        Me.dgvMedidasPrecios.TabIndex = 17
        '
        'TblPreciosBindingSource
        '
        Me.TblPreciosBindingSource.DataMember = "tblPrecios"
        Me.TblPreciosBindingSource.DataSource = Me.DSPRODUCTOSBindingSource
        '
        'DSPRODUCTOSBindingSource
        '
        Me.DSPRODUCTOSBindingSource.DataSource = Me.DSPRODUCTOS
        Me.DSPRODUCTOSBindingSource.Position = 0
        '
        'DSPRODUCTOS
        '
        Me.DSPRODUCTOS.DataSetName = "DSPRODUCTOS"
        Me.DSPRODUCTOS.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'productos_WindowsUIButton
        '
        Me.productos_WindowsUIButton.AllowGlyphSkinning = False
        WindowsUIButtonImageOptions1.Image = CType(resources.GetObject("WindowsUIButtonImageOptions1.Image"), System.Drawing.Image)
        WindowsUIButtonImageOptions2.Image = CType(resources.GetObject("WindowsUIButtonImageOptions2.Image"), System.Drawing.Image)
        Me.productos_WindowsUIButton.Buttons.AddRange(New DevExpress.XtraEditors.ButtonPanel.IBaseButton() {New DevExpress.XtraBars.Docking2010.WindowsUIButton("Imprimir", True, WindowsUIButtonImageOptions1, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, True, Nothing, True, False, True, "IMPRIMIRK", -1, False), New DevExpress.XtraBars.Docking2010.WindowsUIButton("Exportar(xls)", True, WindowsUIButtonImageOptions2, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, True, Nothing, True, False, True, "EXPORTARK", -1, False)})
        Me.productos_WindowsUIButton.ContentAlignment = System.Drawing.ContentAlignment.TopLeft
        Me.productos_WindowsUIButton.Controls.Add(Me.GridProductosKardex)
        Me.productos_WindowsUIButton.Cursor = System.Windows.Forms.Cursors.Hand
        Me.productos_WindowsUIButton.Location = New System.Drawing.Point(11, 195)
        Me.productos_WindowsUIButton.Name = "productos_WindowsUIButton"
        Me.productos_WindowsUIButton.Size = New System.Drawing.Size(191, 74)
        Me.productos_WindowsUIButton.TabIndex = 16
        Me.productos_WindowsUIButton.Text = "WindowsUIButtonPanel1"
        '
        'GridProductosKardex
        '
        Me.GridProductosKardex.Location = New System.Drawing.Point(50, 82)
        Me.GridProductosKardex.MainView = Me.GridView1
        Me.GridProductosKardex.Name = "GridProductosKardex"
        Me.GridProductosKardex.Size = New System.Drawing.Size(199, 140)
        Me.GridProductosKardex.TabIndex = 17
        Me.GridProductosKardex.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridView1})
        Me.GridProductosKardex.Visible = False
        '
        'GridView1
        '
        Me.GridView1.GridControl = Me.GridProductosKardex
        Me.GridView1.Name = "GridView1"
        '
        'lbNewProductosDesc3
        '
        Me.lbNewProductosDesc3.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbNewProductosDesc3.Location = New System.Drawing.Point(104, 104)
        Me.lbNewProductosDesc3.Multiline = True
        Me.lbNewProductosDesc3.Name = "lbNewProductosDesc3"
        Me.lbNewProductosDesc3.Size = New System.Drawing.Size(91, 13)
        Me.lbNewProductosDesc3.TabIndex = 15
        Me.lbNewProductosDesc3.Visible = False
        '
        'lbNewProductosDescripcion
        '
        Me.lbNewProductosDescripcion.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbNewProductosDescripcion.Location = New System.Drawing.Point(11, 100)
        Me.lbNewProductosDescripcion.Multiline = True
        Me.lbNewProductosDescripcion.Name = "lbNewProductosDescripcion"
        Me.lbNewProductosDescripcion.Size = New System.Drawing.Size(277, 52)
        Me.lbNewProductosDescripcion.TabIndex = 13
        '
        'lbNewProductosCodigo
        '
        Me.lbNewProductosCodigo.Location = New System.Drawing.Point(65, 38)
        Me.lbNewProductosCodigo.Name = "lbNewProductosCodigo"
        Me.lbNewProductosCodigo.Size = New System.Drawing.Size(187, 20)
        Me.lbNewProductosCodigo.TabIndex = 12
        '
        'lbNewProductosDescripcion3
        '
        Me.lbNewProductosDescripcion3.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbNewProductosDescripcion3.Appearance.Options.UseFont = True
        Me.lbNewProductosDescripcion3.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Horizontal
        Me.lbNewProductosDescripcion3.Location = New System.Drawing.Point(104, 92)
        Me.lbNewProductosDescripcion3.Name = "lbNewProductosDescripcion3"
        Me.lbNewProductosDescripcion3.Size = New System.Drawing.Size(91, 16)
        Me.lbNewProductosDescripcion3.TabIndex = 11
        Me.lbNewProductosDescripcion3.Text = "Descripción 3:"
        Me.lbNewProductosDescripcion3.Visible = False
        '
        'LabelControl176
        '
        Me.LabelControl176.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl176.Appearance.Options.UseFont = True
        Me.LabelControl176.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Horizontal
        Me.LabelControl176.Location = New System.Drawing.Point(11, 81)
        Me.LabelControl176.Name = "LabelControl176"
        Me.LabelControl176.Size = New System.Drawing.Size(79, 16)
        Me.LabelControl176.TabIndex = 2
        Me.LabelControl176.Text = "Descripción:"
        '
        'LabelControl175
        '
        Me.LabelControl175.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl175.Appearance.Options.UseFont = True
        Me.LabelControl175.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Horizontal
        Me.LabelControl175.Location = New System.Drawing.Point(11, 167)
        Me.LabelControl175.Name = "LabelControl175"
        Me.LabelControl175.Size = New System.Drawing.Size(96, 16)
        Me.LabelControl175.TabIndex = 3
        Me.LabelControl175.Text = "Costo Unitario:"
        '
        'lbNewProductosCosto
        '
        Me.lbNewProductosCosto.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbNewProductosCosto.Appearance.Options.UseFont = True
        Me.lbNewProductosCosto.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Horizontal
        Me.lbNewProductosCosto.Location = New System.Drawing.Point(113, 167)
        Me.lbNewProductosCosto.Name = "lbNewProductosCosto"
        Me.lbNewProductosCosto.Size = New System.Drawing.Size(34, 16)
        Me.lbNewProductosCosto.TabIndex = 4
        Me.lbNewProductosCosto.Text = "Q0.00"
        '
        'LabelControl174
        '
        Me.LabelControl174.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl174.Appearance.Options.UseFont = True
        Me.LabelControl174.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Horizontal
        Me.LabelControl174.Location = New System.Drawing.Point(11, 39)
        Me.LabelControl174.Name = "LabelControl174"
        Me.LabelControl174.Size = New System.Drawing.Size(48, 16)
        Me.LabelControl174.TabIndex = 5
        Me.LabelControl174.Text = "Código:"
        '
        'cmdNewProductosNuevo
        '
        Me.cmdNewProductosNuevo.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.cmdNewProductosNuevo.Appearance.Font = New System.Drawing.Font("Tahoma", 6.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdNewProductosNuevo.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.cmdNewProductosNuevo.Appearance.Options.UseBackColor = True
        Me.cmdNewProductosNuevo.Appearance.Options.UseFont = True
        Me.cmdNewProductosNuevo.Appearance.Options.UseForeColor = True
        Me.cmdNewProductosNuevo.AppearanceHovered.BackColor = System.Drawing.Color.Linen
        Me.cmdNewProductosNuevo.AppearanceHovered.Options.UseBackColor = True
        Me.cmdNewProductosNuevo.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cmdNewProductosNuevo.ImageOptions.Image = Global.Ares.My.Resources.Resources.bt21
        Me.cmdNewProductosNuevo.Location = New System.Drawing.Point(869, 18)
        Me.cmdNewProductosNuevo.Name = "cmdNewProductosNuevo"
        Me.cmdNewProductosNuevo.Size = New System.Drawing.Size(155, 50)
        Me.cmdNewProductosNuevo.TabIndex = 204
        Me.cmdNewProductosNuevo.Text = "NUEVO"
        '
        'LabelControl3
        '
        Me.LabelControl3.Appearance.Font = New System.Drawing.Font("Tahoma", 20.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl3.Appearance.ForeColor = System.Drawing.Color.SteelBlue
        Me.LabelControl3.Appearance.Options.UseFont = True
        Me.LabelControl3.Appearance.Options.UseForeColor = True
        Me.LabelControl3.Location = New System.Drawing.Point(24, 12)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(118, 33)
        Me.LabelControl3.TabIndex = 203
        Me.LabelControl3.Text = "Productos"
        '
        'NP_Detalle
        '
        Me.NP_Detalle.Controls.Add(Me.btnAtras)
        Me.NP_Detalle.Controls.Add(Me.GroupControl6)
        Me.NP_Detalle.Controls.Add(Me.imgProductosFotoProducto)
        Me.NP_Detalle.Controls.Add(Me.LabelControl49)
        Me.NP_Detalle.Controls.Add(Me.cmdProductoCancelarEdicion)
        Me.NP_Detalle.Controls.Add(Me.cmdProductoGuardar)
        Me.NP_Detalle.Controls.Add(Me.groupproducots)
        Me.NP_Detalle.Name = "NP_Detalle"
        Me.NP_Detalle.Size = New System.Drawing.Size(1233, 696)
        '
        'btnAtras
        '
        Me.btnAtras.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnAtras.ImageOptions.Image = CType(resources.GetObject("btnAtras.ImageOptions.Image"), System.Drawing.Image)
        Me.btnAtras.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter
        Me.btnAtras.Location = New System.Drawing.Point(21, 14)
        Me.btnAtras.Name = "btnAtras"
        Me.btnAtras.PaintStyle = DevExpress.XtraEditors.Controls.PaintStyles.Light
        Me.btnAtras.Size = New System.Drawing.Size(51, 42)
        Me.btnAtras.TabIndex = 737
        '
        'GroupControl6
        '
        Me.GroupControl6.Controls.Add(Me.LabelControl10)
        Me.GroupControl6.Controls.Add(Me.btnProductoEliminarReceta)
        Me.GroupControl6.Controls.Add(Me.LabelControl9)
        Me.GroupControl6.Controls.Add(Me.btnAgregarReceta)
        Me.GroupControl6.Controls.Add(Me.DgwReceta)
        Me.GroupControl6.Controls.Add(Me.GridProductoPrecios)
        Me.GroupControl6.Controls.Add(Me.cmdProductoAgregarPrecio)
        Me.GroupControl6.Controls.Add(Me.LabelControl180)
        Me.GroupControl6.Controls.Add(Me.txtProductoCostoUnitario)
        Me.GroupControl6.Controls.Add(Me.LabelControl19)
        Me.GroupControl6.Location = New System.Drawing.Point(609, 74)
        Me.GroupControl6.Name = "GroupControl6"
        Me.GroupControl6.Size = New System.Drawing.Size(510, 605)
        Me.GroupControl6.TabIndex = 736
        Me.GroupControl6.Text = "Precios del Producto"
        '
        'LabelControl10
        '
        Me.LabelControl10.Appearance.Font = New System.Drawing.Font("Tahoma", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl10.Appearance.Options.UseFont = True
        Me.LabelControl10.Location = New System.Drawing.Point(8, 315)
        Me.LabelControl10.Name = "LabelControl10"
        Me.LabelControl10.Size = New System.Drawing.Size(387, 11)
        Me.LabelControl10.TabIndex = 744
        Me.LabelControl10.Text = "¨Por cada unidad mínima que se genere, se moverán los productos tal cual los haya" &
    " agregado"
        '
        'btnProductoEliminarReceta
        '
        Me.btnProductoEliminarReceta.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btnProductoEliminarReceta.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnProductoEliminarReceta.Appearance.Options.UseBackColor = True
        Me.btnProductoEliminarReceta.Appearance.Options.UseForeColor = True
        Me.btnProductoEliminarReceta.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.btnProductoEliminarReceta.ImageOptions.Image = CType(resources.GetObject("btnProductoEliminarReceta.ImageOptions.Image"), System.Drawing.Image)
        Me.btnProductoEliminarReceta.Location = New System.Drawing.Point(8, 537)
        Me.btnProductoEliminarReceta.Name = "btnProductoEliminarReceta"
        Me.btnProductoEliminarReceta.Size = New System.Drawing.Size(123, 30)
        Me.btnProductoEliminarReceta.TabIndex = 733
        Me.btnProductoEliminarReceta.Text = "Eliminar Receta"
        '
        'LabelControl9
        '
        Me.LabelControl9.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl9.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.LabelControl9.Appearance.Options.UseFont = True
        Me.LabelControl9.Appearance.Options.UseForeColor = True
        Me.LabelControl9.Location = New System.Drawing.Point(11, 293)
        Me.LabelControl9.Name = "LabelControl9"
        Me.LabelControl9.Size = New System.Drawing.Size(137, 16)
        Me.LabelControl9.TabIndex = 732
        Me.LabelControl9.Text = "Receta del Producto:"
        '
        'btnAgregarReceta
        '
        Me.btnAgregarReceta.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btnAgregarReceta.Appearance.ForeColor = System.Drawing.Color.DimGray
        Me.btnAgregarReceta.Appearance.Options.UseBackColor = True
        Me.btnAgregarReceta.Appearance.Options.UseForeColor = True
        Me.btnAgregarReceta.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.btnAgregarReceta.ImageOptions.Image = Global.Ares.My.Resources.Resources.bt21
        Me.btnAgregarReceta.Location = New System.Drawing.Point(314, 538)
        Me.btnAgregarReceta.Name = "btnAgregarReceta"
        Me.btnAgregarReceta.Size = New System.Drawing.Size(125, 50)
        Me.btnAgregarReceta.TabIndex = 731
        Me.btnAgregarReceta.Text = "AGREGAR"
        '
        'DgwReceta
        '
        Me.DgwReceta.AllowUserToAddRows = False
        Me.DgwReceta.AllowUserToDeleteRows = False
        Me.DgwReceta.AutoGenerateColumns = False
        Me.DgwReceta.BackgroundColor = System.Drawing.Color.White
        Me.DgwReceta.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.DgwReceta.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DgwReceta.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.CODPRODDataGridViewTextBoxColumn, Me.DESPRODDataGridViewTextBoxColumn, Me.CODMEDIDADataGridViewTextBoxColumn1, Me.CANTIDADDataGridViewTextBoxColumn, Me.TOTALUNIDADESDataGridViewTextBoxColumn, Me.COSTODataGridViewTextBoxColumn1, Me.TOTALCOSTODataGridViewTextBoxColumn})
        Me.DgwReceta.DataSource = Me.TblRecetaBindingSource1
        Me.DgwReceta.GridColor = System.Drawing.Color.AliceBlue
        Me.DgwReceta.Location = New System.Drawing.Point(8, 337)
        Me.DgwReceta.MultiSelect = False
        Me.DgwReceta.Name = "DgwReceta"
        Me.DgwReceta.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DgwReceta.Size = New System.Drawing.Size(431, 194)
        Me.DgwReceta.TabIndex = 730
        '
        'CODPRODDataGridViewTextBoxColumn
        '
        Me.CODPRODDataGridViewTextBoxColumn.DataPropertyName = "CODPROD"
        Me.CODPRODDataGridViewTextBoxColumn.HeaderText = "CODPROD"
        Me.CODPRODDataGridViewTextBoxColumn.Name = "CODPRODDataGridViewTextBoxColumn"
        '
        'DESPRODDataGridViewTextBoxColumn
        '
        Me.DESPRODDataGridViewTextBoxColumn.DataPropertyName = "DESPROD"
        Me.DESPRODDataGridViewTextBoxColumn.HeaderText = "DESPROD"
        Me.DESPRODDataGridViewTextBoxColumn.Name = "DESPRODDataGridViewTextBoxColumn"
        '
        'CODMEDIDADataGridViewTextBoxColumn1
        '
        Me.CODMEDIDADataGridViewTextBoxColumn1.DataPropertyName = "CODMEDIDA"
        Me.CODMEDIDADataGridViewTextBoxColumn1.HeaderText = "CODMEDIDA"
        Me.CODMEDIDADataGridViewTextBoxColumn1.Name = "CODMEDIDADataGridViewTextBoxColumn1"
        '
        'CANTIDADDataGridViewTextBoxColumn
        '
        Me.CANTIDADDataGridViewTextBoxColumn.DataPropertyName = "CANTIDAD"
        Me.CANTIDADDataGridViewTextBoxColumn.HeaderText = "CANTIDAD"
        Me.CANTIDADDataGridViewTextBoxColumn.Name = "CANTIDADDataGridViewTextBoxColumn"
        '
        'TOTALUNIDADESDataGridViewTextBoxColumn
        '
        Me.TOTALUNIDADESDataGridViewTextBoxColumn.DataPropertyName = "TOTALUNIDADES"
        Me.TOTALUNIDADESDataGridViewTextBoxColumn.HeaderText = "TOTALUNIDADES"
        Me.TOTALUNIDADESDataGridViewTextBoxColumn.Name = "TOTALUNIDADESDataGridViewTextBoxColumn"
        '
        'COSTODataGridViewTextBoxColumn1
        '
        Me.COSTODataGridViewTextBoxColumn1.DataPropertyName = "COSTO"
        Me.COSTODataGridViewTextBoxColumn1.HeaderText = "COSTO"
        Me.COSTODataGridViewTextBoxColumn1.Name = "COSTODataGridViewTextBoxColumn1"
        '
        'TOTALCOSTODataGridViewTextBoxColumn
        '
        Me.TOTALCOSTODataGridViewTextBoxColumn.DataPropertyName = "TOTALCOSTO"
        Me.TOTALCOSTODataGridViewTextBoxColumn.HeaderText = "TOTALCOSTO"
        Me.TOTALCOSTODataGridViewTextBoxColumn.Name = "TOTALCOSTODataGridViewTextBoxColumn"
        '
        'TblRecetaBindingSource1
        '
        Me.TblRecetaBindingSource1.DataMember = "tblReceta"
        Me.TblRecetaBindingSource1.DataSource = Me.DSPRODUCTOSBindingSource
        '
        'GridProductoPrecios
        '
        Me.GridProductoPrecios.AllowUserToAddRows = False
        Me.GridProductoPrecios.AllowUserToDeleteRows = False
        Me.GridProductoPrecios.AutoGenerateColumns = False
        Me.GridProductoPrecios.BackgroundColor = System.Drawing.Color.White
        Me.GridProductoPrecios.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.GridProductoPrecios.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.GridProductoPrecios.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.IDDataGridViewTextBoxColumn, Me.CODMEDIDADataGridViewTextBoxColumn, Me.EQUIVALEDataGridViewTextBoxColumn, Me.COSTODataGridViewTextBoxColumn, Me.PRECIODataGridViewTextBoxColumn, Me.UTILIDADDataGridViewTextBoxColumn, Me.MARGENDataGridViewTextBoxColumn, Me.MAYOREOADataGridViewTextBoxColumn, Me.MAYOREOBDataGridViewTextBoxColumn, Me.MAYOREOCDataGridViewTextBoxColumn, Me.HABILITADODataGridViewTextBoxColumn, Me.MARGENCONFIG})
        Me.GridProductoPrecios.DataSource = Me.TblPreciosBindingSource
        Me.GridProductoPrecios.GridColor = System.Drawing.Color.AliceBlue
        Me.GridProductoPrecios.Location = New System.Drawing.Point(8, 74)
        Me.GridProductoPrecios.MultiSelect = False
        Me.GridProductoPrecios.Name = "GridProductoPrecios"
        Me.GridProductoPrecios.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.GridProductoPrecios.Size = New System.Drawing.Size(497, 194)
        Me.GridProductoPrecios.TabIndex = 719
        '
        'IDDataGridViewTextBoxColumn
        '
        Me.IDDataGridViewTextBoxColumn.DataPropertyName = "ID"
        Me.IDDataGridViewTextBoxColumn.HeaderText = "ID"
        Me.IDDataGridViewTextBoxColumn.Name = "IDDataGridViewTextBoxColumn"
        Me.IDDataGridViewTextBoxColumn.Visible = False
        '
        'CODMEDIDADataGridViewTextBoxColumn
        '
        Me.CODMEDIDADataGridViewTextBoxColumn.DataPropertyName = "CODMEDIDA"
        Me.CODMEDIDADataGridViewTextBoxColumn.HeaderText = "MEDIDA"
        Me.CODMEDIDADataGridViewTextBoxColumn.Name = "CODMEDIDADataGridViewTextBoxColumn"
        '
        'EQUIVALEDataGridViewTextBoxColumn
        '
        Me.EQUIVALEDataGridViewTextBoxColumn.DataPropertyName = "EQUIVALE"
        Me.EQUIVALEDataGridViewTextBoxColumn.HeaderText = "EQV"
        Me.EQUIVALEDataGridViewTextBoxColumn.Name = "EQUIVALEDataGridViewTextBoxColumn"
        Me.EQUIVALEDataGridViewTextBoxColumn.Width = 50
        '
        'COSTODataGridViewTextBoxColumn
        '
        Me.COSTODataGridViewTextBoxColumn.DataPropertyName = "COSTO"
        Me.COSTODataGridViewTextBoxColumn.HeaderText = "COSTO"
        Me.COSTODataGridViewTextBoxColumn.Name = "COSTODataGridViewTextBoxColumn"
        '
        'PRECIODataGridViewTextBoxColumn
        '
        Me.PRECIODataGridViewTextBoxColumn.DataPropertyName = "PRECIO"
        Me.PRECIODataGridViewTextBoxColumn.HeaderText = "PRECIO C"
        Me.PRECIODataGridViewTextBoxColumn.Name = "PRECIODataGridViewTextBoxColumn"
        '
        'UTILIDADDataGridViewTextBoxColumn
        '
        Me.UTILIDADDataGridViewTextBoxColumn.DataPropertyName = "UTILIDAD"
        Me.UTILIDADDataGridViewTextBoxColumn.HeaderText = "UTILIDAD"
        Me.UTILIDADDataGridViewTextBoxColumn.Name = "UTILIDADDataGridViewTextBoxColumn"
        '
        'MARGENDataGridViewTextBoxColumn
        '
        Me.MARGENDataGridViewTextBoxColumn.DataPropertyName = "MARGEN"
        Me.MARGENDataGridViewTextBoxColumn.HeaderText = "MARGEN"
        Me.MARGENDataGridViewTextBoxColumn.Name = "MARGENDataGridViewTextBoxColumn"
        Me.MARGENDataGridViewTextBoxColumn.Visible = False
        '
        'MAYOREOADataGridViewTextBoxColumn
        '
        Me.MAYOREOADataGridViewTextBoxColumn.DataPropertyName = "MAYOREOA"
        Me.MAYOREOADataGridViewTextBoxColumn.HeaderText = "MAYORISTA"
        Me.MAYOREOADataGridViewTextBoxColumn.Name = "MAYOREOADataGridViewTextBoxColumn"
        '
        'MAYOREOBDataGridViewTextBoxColumn
        '
        Me.MAYOREOBDataGridViewTextBoxColumn.DataPropertyName = "MAYOREOB"
        Me.MAYOREOBDataGridViewTextBoxColumn.HeaderText = "PRECIO A"
        Me.MAYOREOBDataGridViewTextBoxColumn.Name = "MAYOREOBDataGridViewTextBoxColumn"
        '
        'MAYOREOCDataGridViewTextBoxColumn
        '
        Me.MAYOREOCDataGridViewTextBoxColumn.DataPropertyName = "MAYOREOC"
        Me.MAYOREOCDataGridViewTextBoxColumn.HeaderText = "PRECIO B"
        Me.MAYOREOCDataGridViewTextBoxColumn.Name = "MAYOREOCDataGridViewTextBoxColumn"
        '
        'HABILITADODataGridViewTextBoxColumn
        '
        Me.HABILITADODataGridViewTextBoxColumn.DataPropertyName = "HABILITADO"
        Me.HABILITADODataGridViewTextBoxColumn.HeaderText = "Hb"
        Me.HABILITADODataGridViewTextBoxColumn.Name = "HABILITADODataGridViewTextBoxColumn"
        Me.HABILITADODataGridViewTextBoxColumn.Width = 25
        '
        'MARGENCONFIG
        '
        Me.MARGENCONFIG.HeaderText = "CONFIG%"
        Me.MARGENCONFIG.Name = "MARGENCONFIG"
        '
        'cmdProductoAgregarPrecio
        '
        Me.cmdProductoAgregarPrecio.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.cmdProductoAgregarPrecio.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.cmdProductoAgregarPrecio.Appearance.ForeColor = System.Drawing.Color.DimGray
        Me.cmdProductoAgregarPrecio.Appearance.Options.UseBackColor = True
        Me.cmdProductoAgregarPrecio.Appearance.Options.UseFont = True
        Me.cmdProductoAgregarPrecio.Appearance.Options.UseForeColor = True
        Me.cmdProductoAgregarPrecio.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cmdProductoAgregarPrecio.ImageOptions.Image = CType(resources.GetObject("cmdProductoAgregarPrecio.ImageOptions.Image"), System.Drawing.Image)
        Me.cmdProductoAgregarPrecio.Location = New System.Drawing.Point(293, 23)
        Me.cmdProductoAgregarPrecio.Name = "cmdProductoAgregarPrecio"
        Me.cmdProductoAgregarPrecio.Size = New System.Drawing.Size(102, 36)
        Me.cmdProductoAgregarPrecio.TabIndex = 718
        Me.cmdProductoAgregarPrecio.Text = "AGREGAR"
        '
        'LabelControl180
        '
        Me.LabelControl180.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl180.Appearance.Options.UseFont = True
        Me.LabelControl180.Location = New System.Drawing.Point(11, 31)
        Me.LabelControl180.Name = "LabelControl180"
        Me.LabelControl180.Size = New System.Drawing.Size(95, 18)
        Me.LabelControl180.TabIndex = 727
        Me.LabelControl180.Text = "Costo Unitario:"
        '
        'txtProductoCostoUnitario
        '
        Me.txtProductoCostoUnitario.Location = New System.Drawing.Point(137, 28)
        Me.txtProductoCostoUnitario.Name = "txtProductoCostoUnitario"
        Me.txtProductoCostoUnitario.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtProductoCostoUnitario.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtProductoCostoUnitario.Properties.Appearance.Options.UseBackColor = True
        Me.txtProductoCostoUnitario.Properties.Appearance.Options.UseFont = True
        Me.txtProductoCostoUnitario.Properties.Mask.EditMask = "n3"
        Me.txtProductoCostoUnitario.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.txtProductoCostoUnitario.Size = New System.Drawing.Size(135, 30)
        Me.txtProductoCostoUnitario.TabIndex = 729
        '
        'LabelControl19
        '
        Me.LabelControl19.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl19.Appearance.Options.UseFont = True
        Me.LabelControl19.Location = New System.Drawing.Point(116, 30)
        Me.LabelControl19.Name = "LabelControl19"
        Me.LabelControl19.Size = New System.Drawing.Size(15, 23)
        Me.LabelControl19.TabIndex = 728
        Me.LabelControl19.Text = "Q"
        '
        'imgProductosFotoProducto
        '
        Me.imgProductosFotoProducto.EditValue = Global.Ares.My.Resources.Resources._11_percent
        Me.imgProductosFotoProducto.Location = New System.Drawing.Point(28, 92)
        Me.imgProductosFotoProducto.Name = "imgProductosFotoProducto"
        Me.imgProductosFotoProducto.Properties.ShowCameraMenuItem = DevExpress.XtraEditors.Controls.CameraMenuItemVisibility.[Auto]
        Me.imgProductosFotoProducto.Properties.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Zoom
        Me.imgProductosFotoProducto.Size = New System.Drawing.Size(101, 82)
        Me.imgProductosFotoProducto.TabIndex = 735
        '
        'LabelControl49
        '
        Me.LabelControl49.Appearance.Font = New System.Drawing.Font("Tahoma", 20.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl49.Appearance.ForeColor = System.Drawing.Color.SteelBlue
        Me.LabelControl49.Appearance.Options.UseFont = True
        Me.LabelControl49.Appearance.Options.UseForeColor = True
        Me.LabelControl49.Location = New System.Drawing.Point(85, 17)
        Me.LabelControl49.Name = "LabelControl49"
        Me.LabelControl49.Size = New System.Drawing.Size(118, 33)
        Me.LabelControl49.TabIndex = 734
        Me.LabelControl49.Text = "Productos"
        '
        'cmdProductoCancelarEdicion
        '
        Me.cmdProductoCancelarEdicion.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.cmdProductoCancelarEdicion.Appearance.Font = New System.Drawing.Font("Tahoma", 6.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdProductoCancelarEdicion.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.cmdProductoCancelarEdicion.Appearance.Options.UseBackColor = True
        Me.cmdProductoCancelarEdicion.Appearance.Options.UseFont = True
        Me.cmdProductoCancelarEdicion.Appearance.Options.UseForeColor = True
        Me.cmdProductoCancelarEdicion.AppearanceHovered.BackColor = System.Drawing.Color.AliceBlue
        Me.cmdProductoCancelarEdicion.AppearanceHovered.Options.UseBackColor = True
        Me.cmdProductoCancelarEdicion.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cmdProductoCancelarEdicion.ImageOptions.Image = Global.Ares.My.Resources.Resources.bt20
        Me.cmdProductoCancelarEdicion.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.cmdProductoCancelarEdicion.Location = New System.Drawing.Point(667, 11)
        Me.cmdProductoCancelarEdicion.Name = "cmdProductoCancelarEdicion"
        Me.cmdProductoCancelarEdicion.ShowfocusRectangle = DevExpress.Utils.DefaultBoolean.[False]
        Me.cmdProductoCancelarEdicion.Size = New System.Drawing.Size(164, 59)
        Me.cmdProductoCancelarEdicion.TabIndex = 733
        Me.cmdProductoCancelarEdicion.Text = "CANCELAR" & Global.Microsoft.VisualBasic.ChrW(13) & " (F2)"
        Me.cmdProductoCancelarEdicion.Visible = False
        '
        'cmdProductoGuardar
        '
        Me.cmdProductoGuardar.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.cmdProductoGuardar.Appearance.Font = New System.Drawing.Font("Tahoma", 6.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdProductoGuardar.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.cmdProductoGuardar.Appearance.Options.UseBackColor = True
        Me.cmdProductoGuardar.Appearance.Options.UseFont = True
        Me.cmdProductoGuardar.Appearance.Options.UseForeColor = True
        Me.cmdProductoGuardar.AppearanceHovered.BackColor = System.Drawing.Color.AliceBlue
        Me.cmdProductoGuardar.AppearanceHovered.Options.UseBackColor = True
        Me.cmdProductoGuardar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cmdProductoGuardar.ImageOptions.Image = Global.Ares.My.Resources.Resources.bt19
        Me.cmdProductoGuardar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.cmdProductoGuardar.Location = New System.Drawing.Point(870, 11)
        Me.cmdProductoGuardar.Name = "cmdProductoGuardar"
        Me.cmdProductoGuardar.ShowfocusRectangle = DevExpress.Utils.DefaultBoolean.[False]
        Me.cmdProductoGuardar.Size = New System.Drawing.Size(164, 59)
        Me.cmdProductoGuardar.TabIndex = 732
        Me.cmdProductoGuardar.Text = "GUARDAR"
        '
        'groupproducots
        '
        Me.groupproducots.Controls.Add(Me.btnDesEscalasPrecio)
        Me.groupproducots.Controls.Add(Me.cmbColor)
        Me.groupproducots.Controls.Add(Me.FlyoutPanelSeries)
        Me.groupproducots.Controls.Add(Me.LabelControl8)
        Me.groupproducots.Controls.Add(Me.cmbTipoProd)
        Me.groupproducots.Controls.Add(Me.LabelControl7)
        Me.groupproducots.Controls.Add(Me.SwitchExento)
        Me.groupproducots.Controls.Add(Me.LabelControl6)
        Me.groupproducots.Controls.Add(Me.txtProductoInvMinimo)
        Me.groupproducots.Controls.Add(Me.LabelControl1)
        Me.groupproducots.Controls.Add(Me.btnSeries)
        Me.groupproducots.Controls.Add(Me.SwitchSeries)
        Me.groupproducots.Controls.Add(Me.lbProductoSerie)
        Me.groupproducots.Controls.Add(Me.txtProductoFechaVence)
        Me.groupproducots.Controls.Add(Me.LabelControl50)
        Me.groupproducots.Controls.Add(Me.LabelControl32)
        Me.groupproducots.Controls.Add(Me.txtProductosUxc)
        Me.groupproducots.Controls.Add(Me.cmdProductosQuitarFoto)
        Me.groupproducots.Controls.Add(Me.txtProductosRutaFoto)
        Me.groupproducots.Controls.Add(Me.cmdProductoTomarFoto)
        Me.groupproducots.Controls.Add(Me.cmdProductoBuscarFoto)
        Me.groupproducots.Controls.Add(Me.LabelControl30)
        Me.groupproducots.Controls.Add(Me.cmbProductoClaseTres)
        Me.groupproducots.Controls.Add(Me.LabelControl29)
        Me.groupproducots.Controls.Add(Me.cmbProductoClaseDos)
        Me.groupproducots.Controls.Add(Me.LabelControl28)
        Me.groupproducots.Controls.Add(Me.cmbProductoClaseUno)
        Me.groupproducots.Controls.Add(Me.LabelControl27)
        Me.groupproducots.Controls.Add(Me.cmbProductoMarca)
        Me.groupproducots.Controls.Add(Me.LbProductosDesc3)
        Me.groupproducots.Controls.Add(Me.txtProductoDescripcion3)
        Me.groupproducots.Controls.Add(Me.LbProductosDesc2)
        Me.groupproducots.Controls.Add(Me.txtProductoDescripcion2)
        Me.groupproducots.Controls.Add(Me.LabelControl18)
        Me.groupproducots.Controls.Add(Me.txtProductoDescripcion)
        Me.groupproducots.Controls.Add(Me.LabelControl16)
        Me.groupproducots.Controls.Add(Me.txtProductoCodigo2)
        Me.groupproducots.Controls.Add(Me.LabelControl15)
        Me.groupproducots.Controls.Add(Me.txtProductoCodigo)
        Me.groupproducots.Location = New System.Drawing.Point(21, 62)
        Me.groupproducots.Name = "groupproducots"
        Me.groupproducots.Size = New System.Drawing.Size(582, 626)
        Me.groupproducots.TabIndex = 731
        Me.groupproducots.Text = "Datos del Nuevo Producto"
        '
        'btnDesEscalasPrecio
        '
        Me.btnDesEscalasPrecio.ImageOptions.Image = CType(resources.GetObject("btnDesEscalasPrecio.ImageOptions.Image"), System.Drawing.Image)
        Me.btnDesEscalasPrecio.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter
        Me.btnDesEscalasPrecio.Location = New System.Drawing.Point(522, 332)
        Me.btnDesEscalasPrecio.Name = "btnDesEscalasPrecio"
        Me.btnDesEscalasPrecio.Size = New System.Drawing.Size(32, 23)
        Me.btnDesEscalasPrecio.TabIndex = 745
        '
        'cmbColor
        '
        Me.cmbColor.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbColor.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbColor.Enabled = False
        Me.cmbColor.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbColor.FormattingEnabled = True
        Me.cmbColor.Location = New System.Drawing.Point(464, 45)
        Me.cmbColor.Name = "cmbColor"
        Me.cmbColor.Size = New System.Drawing.Size(99, 21)
        Me.cmbColor.TabIndex = 744
        '
        'FlyoutPanelSeries
        '
        Me.FlyoutPanelSeries.Controls.Add(Me.FlyoutPanelControl1)
        Me.FlyoutPanelSeries.Location = New System.Drawing.Point(553, 595)
        Me.FlyoutPanelSeries.Name = "FlyoutPanelSeries"
        Me.FlyoutPanelSeries.Options.AnchorType = DevExpress.Utils.Win.PopupToolWindowAnchor.Right
        Me.FlyoutPanelSeries.OptionsBeakPanel.BeakLocation = DevExpress.Utils.BeakPanelBeakLocation.Right
        Me.FlyoutPanelSeries.OptionsBeakPanel.CloseOnOuterClick = False
        Me.FlyoutPanelSeries.OwnerControl = Me
        Me.FlyoutPanelSeries.Size = New System.Drawing.Size(388, 674)
        Me.FlyoutPanelSeries.TabIndex = 738
        '
        'FlyoutPanelControl1
        '
        Me.FlyoutPanelControl1.Controls.Add(Me.btnSerieCerrarPanel)
        Me.FlyoutPanelControl1.Controls.Add(Me.dgvSeries)
        Me.FlyoutPanelControl1.Controls.Add(Me.btnSerieCancelar)
        Me.FlyoutPanelControl1.Controls.Add(Me.LabelControl5)
        Me.FlyoutPanelControl1.Controls.Add(Me.btnEliminarTodos)
        Me.FlyoutPanelControl1.Controls.Add(Me.btnSerieGuardar)
        Me.FlyoutPanelControl1.Controls.Add(Me.LabelControl4)
        Me.FlyoutPanelControl1.Controls.Add(Me.txtSerieColor)
        Me.FlyoutPanelControl1.Controls.Add(Me.LabelControl2)
        Me.FlyoutPanelControl1.Controls.Add(Me.txtSerieNoSerie)
        Me.FlyoutPanelControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.FlyoutPanelControl1.FlyoutPanel = Me.FlyoutPanelSeries
        Me.FlyoutPanelControl1.Location = New System.Drawing.Point(0, 0)
        Me.FlyoutPanelControl1.Name = "FlyoutPanelControl1"
        Me.FlyoutPanelControl1.Size = New System.Drawing.Size(388, 674)
        Me.FlyoutPanelControl1.TabIndex = 0
        '
        'btnSerieCerrarPanel
        '
        Me.btnSerieCerrarPanel.Location = New System.Drawing.Point(8, 6)
        Me.btnSerieCerrarPanel.Name = "btnSerieCerrarPanel"
        Me.btnSerieCerrarPanel.Size = New System.Drawing.Size(36, 22)
        Me.btnSerieCerrarPanel.TabIndex = 32
        Me.btnSerieCerrarPanel.Text = "x"
        '
        'dgvSeries
        '
        Me.dgvSeries.DataSource = Me.TblSeriesBindingSource1
        Me.dgvSeries.Location = New System.Drawing.Point(8, 165)
        Me.dgvSeries.MainView = Me.GridViewSeries
        Me.dgvSeries.MenuManager = Me.BarManager1
        Me.dgvSeries.Name = "dgvSeries"
        Me.dgvSeries.Size = New System.Drawing.Size(373, 468)
        Me.dgvSeries.TabIndex = 31
        Me.dgvSeries.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridViewSeries})
        '
        'TblSeriesBindingSource1
        '
        Me.TblSeriesBindingSource1.DataMember = "tblSeries"
        Me.TblSeriesBindingSource1.DataSource = Me.DSPRODUCTOSBindingSource
        '
        'GridViewSeries
        '
        Me.GridViewSeries.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.colID, Me.colNOSERIE, Me.colCOLOR})
        Me.GridViewSeries.GridControl = Me.dgvSeries
        Me.GridViewSeries.Name = "GridViewSeries"
        Me.GridViewSeries.OptionsBehavior.Editable = False
        Me.GridViewSeries.OptionsFind.AlwaysVisible = True
        Me.GridViewSeries.OptionsFind.FindNullPrompt = "Escriba para buscar..."
        Me.GridViewSeries.OptionsFind.ShowClearButton = False
        '
        'colID
        '
        Me.colID.FieldName = "ID"
        Me.colID.Name = "colID"
        '
        'colNOSERIE
        '
        Me.colNOSERIE.Caption = "No Serie"
        Me.colNOSERIE.FieldName = "NOSERIE"
        Me.colNOSERIE.Name = "colNOSERIE"
        Me.colNOSERIE.Visible = True
        Me.colNOSERIE.VisibleIndex = 0
        '
        'colCOLOR
        '
        Me.colCOLOR.Caption = "Color"
        Me.colCOLOR.FieldName = "COLOR"
        Me.colCOLOR.Name = "colCOLOR"
        Me.colCOLOR.Visible = True
        Me.colCOLOR.VisibleIndex = 1
        '
        'btnSerieCancelar
        '
        Me.btnSerieCancelar.ImageOptions.Image = CType(resources.GetObject("btnSerieCancelar.ImageOptions.Image"), System.Drawing.Image)
        Me.btnSerieCancelar.Location = New System.Drawing.Point(120, 112)
        Me.btnSerieCancelar.Name = "btnSerieCancelar"
        Me.btnSerieCancelar.Size = New System.Drawing.Size(106, 35)
        Me.btnSerieCancelar.TabIndex = 30
        Me.btnSerieCancelar.Text = "Cancelar"
        '
        'LabelControl5
        '
        Me.LabelControl5.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl5.Appearance.Options.UseFont = True
        Me.LabelControl5.Location = New System.Drawing.Point(94, 12)
        Me.LabelControl5.Name = "LabelControl5"
        Me.LabelControl5.Size = New System.Drawing.Size(213, 16)
        Me.LabelControl5.TabIndex = 29
        Me.LabelControl5.Text = "Agregar Nuevo Número de Serie:"
        '
        'btnEliminarTodos
        '
        Me.btnEliminarTodos.ImageOptions.Image = CType(resources.GetObject("btnEliminarTodos.ImageOptions.Image"), System.Drawing.Image)
        Me.btnEliminarTodos.Location = New System.Drawing.Point(267, 639)
        Me.btnEliminarTodos.Name = "btnEliminarTodos"
        Me.btnEliminarTodos.Size = New System.Drawing.Size(111, 30)
        Me.btnEliminarTodos.TabIndex = 27
        Me.btnEliminarTodos.Text = "Eliminar Todos"
        '
        'btnSerieGuardar
        '
        Me.btnSerieGuardar.ImageOptions.Image = CType(resources.GetObject("btnSerieGuardar.ImageOptions.Image"), System.Drawing.Image)
        Me.btnSerieGuardar.Location = New System.Drawing.Point(254, 112)
        Me.btnSerieGuardar.Name = "btnSerieGuardar"
        Me.btnSerieGuardar.Size = New System.Drawing.Size(106, 35)
        Me.btnSerieGuardar.TabIndex = 26
        Me.btnSerieGuardar.Text = "Guardar"
        '
        'LabelControl4
        '
        Me.LabelControl4.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl4.Appearance.Options.UseFont = True
        Me.LabelControl4.Location = New System.Drawing.Point(32, 78)
        Me.LabelControl4.Name = "LabelControl4"
        Me.LabelControl4.Size = New System.Drawing.Size(35, 16)
        Me.LabelControl4.TabIndex = 25
        Me.LabelControl4.Text = "Color:"
        '
        'txtSerieColor
        '
        Me.txtSerieColor.EnterMoveNextControl = True
        Me.txtSerieColor.Location = New System.Drawing.Point(100, 77)
        Me.txtSerieColor.MenuManager = Me.BarManager1
        Me.txtSerieColor.Name = "txtSerieColor"
        Me.txtSerieColor.Size = New System.Drawing.Size(260, 20)
        Me.txtSerieColor.TabIndex = 24
        '
        'LabelControl2
        '
        Me.LabelControl2.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl2.Appearance.Options.UseFont = True
        Me.LabelControl2.Location = New System.Drawing.Point(32, 47)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(54, 16)
        Me.LabelControl2.TabIndex = 23
        Me.LabelControl2.Text = "No Serie:"
        '
        'txtSerieNoSerie
        '
        Me.txtSerieNoSerie.EnterMoveNextControl = True
        Me.txtSerieNoSerie.Location = New System.Drawing.Point(100, 46)
        Me.txtSerieNoSerie.MenuManager = Me.BarManager1
        Me.txtSerieNoSerie.Name = "txtSerieNoSerie"
        Me.txtSerieNoSerie.Size = New System.Drawing.Size(260, 20)
        Me.txtSerieNoSerie.TabIndex = 0
        '
        'LabelControl8
        '
        Me.LabelControl8.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl8.Appearance.Options.UseFont = True
        Me.LabelControl8.Location = New System.Drawing.Point(464, 77)
        Me.LabelControl8.Name = "LabelControl8"
        Me.LabelControl8.Size = New System.Drawing.Size(32, 14)
        Me.LabelControl8.TabIndex = 743
        Me.LabelControl8.Text = "TIPO:"
        '
        'cmbTipoProd
        '
        Me.cmbTipoProd.Enabled = False
        Me.cmbTipoProd.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbTipoProd.FormattingEnabled = True
        Me.cmbTipoProd.Location = New System.Drawing.Point(464, 93)
        Me.cmbTipoProd.Name = "cmbTipoProd"
        Me.cmbTipoProd.Size = New System.Drawing.Size(99, 21)
        Me.cmbTipoProd.TabIndex = 742
        '
        'LabelControl7
        '
        Me.LabelControl7.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl7.Appearance.Options.UseFont = True
        Me.LabelControl7.Location = New System.Drawing.Point(464, 26)
        Me.LabelControl7.Name = "LabelControl7"
        Me.LabelControl7.Size = New System.Drawing.Size(80, 14)
        Me.LabelControl7.TabIndex = 740
        Me.LabelControl7.Text = "TIPO ALERTA:"
        '
        'SwitchExento
        '
        Me.SwitchExento.Location = New System.Drawing.Point(160, 116)
        Me.SwitchExento.MenuManager = Me.BarManager1
        Me.SwitchExento.Name = "SwitchExento"
        Me.SwitchExento.Properties.OffText = "NO"
        Me.SwitchExento.Properties.OnText = "SI"
        Me.SwitchExento.Size = New System.Drawing.Size(99, 18)
        Me.SwitchExento.TabIndex = 739
        Me.SwitchExento.Visible = False
        '
        'LabelControl6
        '
        Me.LabelControl6.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl6.Appearance.Options.UseFont = True
        Me.LabelControl6.Location = New System.Drawing.Point(160, 96)
        Me.LabelControl6.Name = "LabelControl6"
        Me.LabelControl6.Size = New System.Drawing.Size(85, 14)
        Me.LabelControl6.TabIndex = 738
        Me.LabelControl6.Text = "Exento de IVA:"
        Me.LabelControl6.Visible = False
        '
        'txtProductoInvMinimo
        '
        Me.txtProductoInvMinimo.Location = New System.Drawing.Point(424, 549)
        Me.txtProductoInvMinimo.MenuManager = Me.BarManager1
        Me.txtProductoInvMinimo.Name = "txtProductoInvMinimo"
        Me.txtProductoInvMinimo.Properties.Mask.EditMask = "n"
        Me.txtProductoInvMinimo.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.txtProductoInvMinimo.Size = New System.Drawing.Size(100, 20)
        Me.txtProductoInvMinimo.TabIndex = 737
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Location = New System.Drawing.Point(309, 551)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(108, 16)
        Me.LabelControl1.TabIndex = 736
        Me.LabelControl1.Text = "Inventario mínimo:"
        '
        'btnSeries
        '
        Me.btnSeries.Appearance.Font = New System.Drawing.Font("Tahoma", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSeries.Appearance.Options.UseFont = True
        Me.btnSeries.ImageOptions.Image = CType(resources.GetObject("btnSeries.ImageOptions.Image"), System.Drawing.Image)
        Me.btnSeries.Location = New System.Drawing.Point(160, 65)
        Me.btnSeries.Name = "btnSeries"
        Me.btnSeries.Size = New System.Drawing.Size(59, 23)
        Me.btnSeries.TabIndex = 735
        Me.btnSeries.Text = "Editar"
        Me.btnSeries.Visible = False
        '
        'SwitchSeries
        '
        Me.SwitchSeries.Location = New System.Drawing.Point(231, 65)
        Me.SwitchSeries.MenuManager = Me.BarManager1
        Me.SwitchSeries.Name = "SwitchSeries"
        Me.SwitchSeries.Properties.OffText = "NO"
        Me.SwitchSeries.Properties.OnText = "SI"
        Me.SwitchSeries.Size = New System.Drawing.Size(99, 18)
        Me.SwitchSeries.TabIndex = 734
        Me.SwitchSeries.Visible = False
        '
        'lbProductoSerie
        '
        Me.lbProductoSerie.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbProductoSerie.Appearance.Options.UseFont = True
        Me.lbProductoSerie.Location = New System.Drawing.Point(231, 45)
        Me.lbProductoSerie.Name = "lbProductoSerie"
        Me.lbProductoSerie.Size = New System.Drawing.Size(92, 14)
        Me.lbProductoSerie.TabIndex = 733
        Me.lbProductoSerie.Text = "Utiliza No. Serie :"
        Me.lbProductoSerie.Visible = False
        '
        'txtProductoFechaVence
        '
        Me.txtProductoFechaVence.EditValue = New Date(2000, 1, 1, 0, 0, 0, 0)
        Me.txtProductoFechaVence.EnterMoveNextControl = True
        Me.txtProductoFechaVence.Location = New System.Drawing.Point(186, 548)
        Me.txtProductoFechaVence.Name = "txtProductoFechaVence"
        Me.txtProductoFechaVence.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtProductoFechaVence.Properties.Appearance.Options.UseFont = True
        Me.txtProductoFechaVence.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.txtProductoFechaVence.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.txtProductoFechaVence.Size = New System.Drawing.Size(110, 22)
        Me.txtProductoFechaVence.TabIndex = 732
        '
        'LabelControl50
        '
        Me.LabelControl50.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl50.Appearance.Options.UseFont = True
        Me.LabelControl50.Location = New System.Drawing.Point(50, 549)
        Me.LabelControl50.Name = "LabelControl50"
        Me.LabelControl50.Size = New System.Drawing.Size(127, 18)
        Me.LabelControl50.TabIndex = 731
        Me.LabelControl50.Text = "Fecha Vencimiento:"
        '
        'LabelControl32
        '
        Me.LabelControl32.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl32.Appearance.Options.UseFont = True
        Me.LabelControl32.Location = New System.Drawing.Point(252, 351)
        Me.LabelControl32.Name = "LabelControl32"
        Me.LabelControl32.Size = New System.Drawing.Size(168, 18)
        Me.LabelControl32.TabIndex = 730
        Me.LabelControl32.Text = "Unidades por Caja (UxC):"
        '
        'txtProductosUxc
        '
        Me.txtProductosUxc.Location = New System.Drawing.Point(428, 347)
        Me.txtProductosUxc.Name = "txtProductosUxc"
        Me.txtProductosUxc.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtProductosUxc.Properties.Appearance.Options.UseFont = True
        Me.txtProductosUxc.Properties.Mask.EditMask = "n0"
        Me.txtProductosUxc.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.txtProductosUxc.Size = New System.Drawing.Size(88, 30)
        Me.txtProductosUxc.TabIndex = 705
        '
        'cmdProductosQuitarFoto
        '
        Me.cmdProductosQuitarFoto.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.cmdProductosQuitarFoto.Appearance.Font = New System.Drawing.Font("Tahoma", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdProductosQuitarFoto.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.cmdProductosQuitarFoto.Appearance.Options.UseBackColor = True
        Me.cmdProductosQuitarFoto.Appearance.Options.UseFont = True
        Me.cmdProductosQuitarFoto.Appearance.Options.UseForeColor = True
        Me.cmdProductosQuitarFoto.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.cmdProductosQuitarFoto.ImageOptions.Image = CType(resources.GetObject("cmdProductosQuitarFoto.ImageOptions.Image"), System.Drawing.Image)
        Me.cmdProductosQuitarFoto.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter
        Me.cmdProductosQuitarFoto.Location = New System.Drawing.Point(114, 34)
        Me.cmdProductosQuitarFoto.Name = "cmdProductosQuitarFoto"
        Me.cmdProductosQuitarFoto.Size = New System.Drawing.Size(26, 18)
        Me.cmdProductosQuitarFoto.TabIndex = 726
        Me.cmdProductosQuitarFoto.Visible = False
        '
        'txtProductosRutaFoto
        '
        Me.txtProductosRutaFoto.Enabled = False
        Me.txtProductosRutaFoto.Location = New System.Drawing.Point(264, 31)
        Me.txtProductosRutaFoto.Name = "txtProductosRutaFoto"
        Me.txtProductosRutaFoto.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtProductosRutaFoto.Properties.Appearance.Options.UseFont = True
        Me.txtProductosRutaFoto.Size = New System.Drawing.Size(31, 24)
        Me.txtProductosRutaFoto.TabIndex = 725
        Me.txtProductosRutaFoto.Visible = False
        '
        'cmdProductoTomarFoto
        '
        Me.cmdProductoTomarFoto.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.cmdProductoTomarFoto.Appearance.Font = New System.Drawing.Font("Tahoma", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdProductoTomarFoto.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.cmdProductoTomarFoto.Appearance.Options.UseBackColor = True
        Me.cmdProductoTomarFoto.Appearance.Options.UseFont = True
        Me.cmdProductoTomarFoto.Appearance.Options.UseForeColor = True
        Me.cmdProductoTomarFoto.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.cmdProductoTomarFoto.ImageOptions.Image = CType(resources.GetObject("cmdProductoTomarFoto.ImageOptions.Image"), System.Drawing.Image)
        Me.cmdProductoTomarFoto.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter
        Me.cmdProductoTomarFoto.Location = New System.Drawing.Point(114, 90)
        Me.cmdProductoTomarFoto.Name = "cmdProductoTomarFoto"
        Me.cmdProductoTomarFoto.Size = New System.Drawing.Size(25, 26)
        Me.cmdProductoTomarFoto.TabIndex = 716
        Me.cmdProductoTomarFoto.Visible = False
        '
        'cmdProductoBuscarFoto
        '
        Me.cmdProductoBuscarFoto.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.cmdProductoBuscarFoto.Appearance.Font = New System.Drawing.Font("Tahoma", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdProductoBuscarFoto.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.cmdProductoBuscarFoto.Appearance.Options.UseBackColor = True
        Me.cmdProductoBuscarFoto.Appearance.Options.UseFont = True
        Me.cmdProductoBuscarFoto.Appearance.Options.UseForeColor = True
        Me.cmdProductoBuscarFoto.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.cmdProductoBuscarFoto.ImageOptions.Image = CType(resources.GetObject("cmdProductoBuscarFoto.ImageOptions.Image"), System.Drawing.Image)
        Me.cmdProductoBuscarFoto.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter
        Me.cmdProductoBuscarFoto.Location = New System.Drawing.Point(114, 58)
        Me.cmdProductoBuscarFoto.Name = "cmdProductoBuscarFoto"
        Me.cmdProductoBuscarFoto.Size = New System.Drawing.Size(25, 26)
        Me.cmdProductoBuscarFoto.TabIndex = 715
        Me.cmdProductoBuscarFoto.Visible = False
        '
        'LabelControl30
        '
        Me.LabelControl30.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl30.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.LabelControl30.Appearance.Options.UseFont = True
        Me.LabelControl30.Appearance.Options.UseForeColor = True
        Me.LabelControl30.Location = New System.Drawing.Point(19, 502)
        Me.LabelControl30.Name = "LabelControl30"
        Me.LabelControl30.Size = New System.Drawing.Size(100, 16)
        Me.LabelControl30.TabIndex = 28
        Me.LabelControl30.Text = "Clasificación Dos:"
        '
        'cmbProductoClaseTres
        '
        Me.cmbProductoClaseTres.Enabled = False
        Me.cmbProductoClaseTres.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.cmbProductoClaseTres.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbProductoClaseTres.FormattingEnabled = True
        Me.cmbProductoClaseTres.Location = New System.Drawing.Point(125, 499)
        Me.cmbProductoClaseTres.Name = "cmbProductoClaseTres"
        Me.cmbProductoClaseTres.Size = New System.Drawing.Size(391, 24)
        Me.cmbProductoClaseTres.TabIndex = 712
        '
        'LabelControl29
        '
        Me.LabelControl29.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl29.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.LabelControl29.Appearance.Options.UseFont = True
        Me.LabelControl29.Appearance.Options.UseForeColor = True
        Me.LabelControl29.Location = New System.Drawing.Point(19, 465)
        Me.LabelControl29.Name = "LabelControl29"
        Me.LabelControl29.Size = New System.Drawing.Size(63, 16)
        Me.LabelControl29.TabIndex = 26
        Me.LabelControl29.Text = "Proveedor:"
        '
        'cmbProductoClaseDos
        '
        Me.cmbProductoClaseDos.Enabled = False
        Me.cmbProductoClaseDos.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.cmbProductoClaseDos.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbProductoClaseDos.FormattingEnabled = True
        Me.cmbProductoClaseDos.Location = New System.Drawing.Point(125, 462)
        Me.cmbProductoClaseDos.Name = "cmbProductoClaseDos"
        Me.cmbProductoClaseDos.Size = New System.Drawing.Size(391, 24)
        Me.cmbProductoClaseDos.TabIndex = 711
        '
        'LabelControl28
        '
        Me.LabelControl28.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl28.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.LabelControl28.Appearance.Options.UseFont = True
        Me.LabelControl28.Appearance.Options.UseForeColor = True
        Me.LabelControl28.Location = New System.Drawing.Point(19, 426)
        Me.LabelControl28.Name = "LabelControl28"
        Me.LabelControl28.Size = New System.Drawing.Size(65, 16)
        Me.LabelControl28.TabIndex = 24
        Me.LabelControl28.Text = "Fabricante:"
        '
        'cmbProductoClaseUno
        '
        Me.cmbProductoClaseUno.Enabled = False
        Me.cmbProductoClaseUno.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.cmbProductoClaseUno.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbProductoClaseUno.FormattingEnabled = True
        Me.cmbProductoClaseUno.Location = New System.Drawing.Point(125, 423)
        Me.cmbProductoClaseUno.Name = "cmbProductoClaseUno"
        Me.cmbProductoClaseUno.Size = New System.Drawing.Size(391, 24)
        Me.cmbProductoClaseUno.TabIndex = 710
        '
        'LabelControl27
        '
        Me.LabelControl27.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl27.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.LabelControl27.Appearance.Options.UseFont = True
        Me.LabelControl27.Appearance.Options.UseForeColor = True
        Me.LabelControl27.Location = New System.Drawing.Point(18, 390)
        Me.LabelControl27.Name = "LabelControl27"
        Me.LabelControl27.Size = New System.Drawing.Size(40, 16)
        Me.LabelControl27.TabIndex = 22
        Me.LabelControl27.Text = "Marca:"
        '
        'cmbProductoMarca
        '
        Me.cmbProductoMarca.Enabled = False
        Me.cmbProductoMarca.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.cmbProductoMarca.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbProductoMarca.FormattingEnabled = True
        Me.cmbProductoMarca.Location = New System.Drawing.Point(125, 387)
        Me.cmbProductoMarca.Name = "cmbProductoMarca"
        Me.cmbProductoMarca.Size = New System.Drawing.Size(391, 24)
        Me.cmbProductoMarca.TabIndex = 709
        '
        'LbProductosDesc3
        '
        Me.LbProductosDesc3.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LbProductosDesc3.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.LbProductosDesc3.Appearance.Options.UseFont = True
        Me.LbProductosDesc3.Appearance.Options.UseForeColor = True
        Me.LbProductosDesc3.Location = New System.Drawing.Point(10, 315)
        Me.LbProductosDesc3.Name = "LbProductosDesc3"
        Me.LbProductosDesc3.Size = New System.Drawing.Size(172, 18)
        Me.LbProductosDesc3.TabIndex = 9
        Me.LbProductosDesc3.Text = "Descripción Escalas Precio:"
        '
        'txtProductoDescripcion3
        '
        Me.txtProductoDescripcion3.Enabled = False
        Me.txtProductoDescripcion3.Location = New System.Drawing.Point(186, 312)
        Me.txtProductoDescripcion3.Name = "txtProductoDescripcion3"
        Me.txtProductoDescripcion3.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtProductoDescripcion3.Properties.Appearance.Options.UseFont = True
        Me.txtProductoDescripcion3.Size = New System.Drawing.Size(330, 24)
        Me.txtProductoDescripcion3.TabIndex = 704
        '
        'LbProductosDesc2
        '
        Me.LbProductosDesc2.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LbProductosDesc2.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.LbProductosDesc2.Appearance.Options.UseFont = True
        Me.LbProductosDesc2.Appearance.Options.UseForeColor = True
        Me.LbProductosDesc2.Location = New System.Drawing.Point(10, 276)
        Me.LbProductosDesc2.Name = "LbProductosDesc2"
        Me.LbProductosDesc2.Size = New System.Drawing.Size(85, 18)
        Me.LbProductosDesc2.TabIndex = 7
        Me.LbProductosDesc2.Text = "Descripción2:"
        '
        'txtProductoDescripcion2
        '
        Me.txtProductoDescripcion2.Enabled = False
        Me.txtProductoDescripcion2.Location = New System.Drawing.Point(123, 273)
        Me.txtProductoDescripcion2.Name = "txtProductoDescripcion2"
        Me.txtProductoDescripcion2.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtProductoDescripcion2.Properties.Appearance.Options.UseFont = True
        Me.txtProductoDescripcion2.Size = New System.Drawing.Size(393, 24)
        Me.txtProductoDescripcion2.TabIndex = 703
        '
        'LabelControl18
        '
        Me.LabelControl18.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl18.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.LabelControl18.Appearance.Options.UseFont = True
        Me.LabelControl18.Appearance.Options.UseForeColor = True
        Me.LabelControl18.Location = New System.Drawing.Point(10, 242)
        Me.LabelControl18.Name = "LabelControl18"
        Me.LabelControl18.Size = New System.Drawing.Size(77, 18)
        Me.LabelControl18.TabIndex = 5
        Me.LabelControl18.Text = "Descripción:"
        '
        'txtProductoDescripcion
        '
        Me.txtProductoDescripcion.Enabled = False
        Me.txtProductoDescripcion.Location = New System.Drawing.Point(123, 239)
        Me.txtProductoDescripcion.Name = "txtProductoDescripcion"
        Me.txtProductoDescripcion.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtProductoDescripcion.Properties.Appearance.Options.UseFont = True
        Me.txtProductoDescripcion.Size = New System.Drawing.Size(393, 24)
        Me.txtProductoDescripcion.TabIndex = 702
        '
        'LabelControl16
        '
        Me.LabelControl16.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl16.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.LabelControl16.Appearance.Options.UseFont = True
        Me.LabelControl16.Appearance.Options.UseForeColor = True
        Me.LabelControl16.Location = New System.Drawing.Point(10, 203)
        Me.LabelControl16.Name = "LabelControl16"
        Me.LabelControl16.Size = New System.Drawing.Size(98, 18)
        Me.LabelControl16.TabIndex = 3
        Me.LabelControl16.Text = "Código Alterno:"
        '
        'txtProductoCodigo2
        '
        Me.txtProductoCodigo2.Enabled = False
        Me.txtProductoCodigo2.Location = New System.Drawing.Point(123, 200)
        Me.txtProductoCodigo2.Name = "txtProductoCodigo2"
        Me.txtProductoCodigo2.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtProductoCodigo2.Properties.Appearance.Options.UseFont = True
        Me.txtProductoCodigo2.Size = New System.Drawing.Size(238, 24)
        Me.txtProductoCodigo2.TabIndex = 701
        '
        'LabelControl15
        '
        Me.LabelControl15.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl15.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.LabelControl15.Appearance.Options.UseFont = True
        Me.LabelControl15.Appearance.Options.UseForeColor = True
        Me.LabelControl15.Location = New System.Drawing.Point(10, 169)
        Me.LabelControl15.Name = "LabelControl15"
        Me.LabelControl15.Size = New System.Drawing.Size(48, 18)
        Me.LabelControl15.TabIndex = 1
        Me.LabelControl15.Text = "Código:"
        '
        'txtProductoCodigo
        '
        Me.txtProductoCodigo.Enabled = False
        Me.txtProductoCodigo.Location = New System.Drawing.Point(123, 166)
        Me.txtProductoCodigo.Name = "txtProductoCodigo"
        Me.txtProductoCodigo.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtProductoCodigo.Properties.Appearance.Options.UseFont = True
        Me.txtProductoCodigo.Size = New System.Drawing.Size(238, 24)
        Me.txtProductoCodigo.TabIndex = 700
        '
        'TblSeriesBindingSource
        '
        Me.TblSeriesBindingSource.DataMember = "tblSeries"
        Me.TblSeriesBindingSource.DataSource = Me.DSPRODUCTOSBindingSource
        '
        'RadialMenu1
        '
        Me.RadialMenu1.AutoExpand = True
        Me.RadialMenu1.Glyph = CType(resources.GetObject("RadialMenu1.Glyph"), System.Drawing.Image)
        Me.RadialMenu1.ItemAutoSize = DevExpress.XtraBars.Ribbon.RadialMenuItemAutoSize.Spring
        Me.RadialMenu1.Name = "RadialMenu1"
        '
        'TblRecetaBindingSource
        '
        Me.TblRecetaBindingSource.DataMember = "tblReceta"
        Me.TblRecetaBindingSource.DataSource = Me.DSPRODUCTOSBindingSource
        '
        'TimerLoader
        '
        Me.TimerLoader.Interval = 2000
        '
        'CODMEDIDADataGridViewTextBoxColumn2
        '
        Me.CODMEDIDADataGridViewTextBoxColumn2.DataPropertyName = "CODMEDIDA"
        Me.CODMEDIDADataGridViewTextBoxColumn2.HeaderText = "MEDIDA"
        Me.CODMEDIDADataGridViewTextBoxColumn2.Name = "CODMEDIDADataGridViewTextBoxColumn2"
        '
        'EQUIVALEDataGridViewTextBoxColumn1
        '
        Me.EQUIVALEDataGridViewTextBoxColumn1.DataPropertyName = "EQUIVALE"
        Me.EQUIVALEDataGridViewTextBoxColumn1.HeaderText = "EQ"
        Me.EQUIVALEDataGridViewTextBoxColumn1.Name = "EQUIVALEDataGridViewTextBoxColumn1"
        Me.EQUIVALEDataGridViewTextBoxColumn1.Width = 30
        '
        'COSTODataGridViewTextBoxColumn2
        '
        Me.COSTODataGridViewTextBoxColumn2.DataPropertyName = "COSTO"
        Me.COSTODataGridViewTextBoxColumn2.HeaderText = "COSTO"
        Me.COSTODataGridViewTextBoxColumn2.Name = "COSTODataGridViewTextBoxColumn2"
        Me.COSTODataGridViewTextBoxColumn2.Width = 70
        '
        'PRECIODataGridViewTextBoxColumn1
        '
        Me.PRECIODataGridViewTextBoxColumn1.DataPropertyName = "PRECIO"
        Me.PRECIODataGridViewTextBoxColumn1.HeaderText = "PRECIO C"
        Me.PRECIODataGridViewTextBoxColumn1.Name = "PRECIODataGridViewTextBoxColumn1"
        Me.PRECIODataGridViewTextBoxColumn1.Width = 70
        '
        'MAYOREOADataGridViewTextBoxColumn1
        '
        Me.MAYOREOADataGridViewTextBoxColumn1.DataPropertyName = "MAYOREOA"
        Me.MAYOREOADataGridViewTextBoxColumn1.HeaderText = "MAYOREO"
        Me.MAYOREOADataGridViewTextBoxColumn1.Name = "MAYOREOADataGridViewTextBoxColumn1"
        Me.MAYOREOADataGridViewTextBoxColumn1.Width = 70
        '
        'MAYOREOBDataGridViewTextBoxColumn1
        '
        Me.MAYOREOBDataGridViewTextBoxColumn1.DataPropertyName = "MAYOREOB"
        Me.MAYOREOBDataGridViewTextBoxColumn1.HeaderText = "PRECIO A"
        Me.MAYOREOBDataGridViewTextBoxColumn1.Name = "MAYOREOBDataGridViewTextBoxColumn1"
        Me.MAYOREOBDataGridViewTextBoxColumn1.Width = 70
        '
        'MAYOREOCDataGridViewTextBoxColumn1
        '
        Me.MAYOREOCDataGridViewTextBoxColumn1.DataPropertyName = "MAYOREOC"
        Me.MAYOREOCDataGridViewTextBoxColumn1.HeaderText = "PRECIO B"
        Me.MAYOREOCDataGridViewTextBoxColumn1.Name = "MAYOREOCDataGridViewTextBoxColumn1"
        Me.MAYOREOCDataGridViewTextBoxColumn1.Width = 70
        '
        'ViewProductos
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.NavigationFrame)
        Me.Controls.Add(Me.barDockControlLeft)
        Me.Controls.Add(Me.barDockControlRight)
        Me.Controls.Add(Me.barDockControlBottom)
        Me.Controls.Add(Me.barDockControlTop)
        Me.Name = "ViewProductos"
        Me.Size = New System.Drawing.Size(1233, 696)
        CType(Me.RadialMenuProductos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BarManager1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.NavigationFrame, System.ComponentModel.ISupportInitialize).EndInit()
        Me.NavigationFrame.ResumeLayout(False)
        Me.NP_Listado.ResumeLayout(False)
        Me.NP_Listado.PerformLayout()
        CType(Me.SplitContainerControl1.Panel1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainerControl1.Panel1.ResumeLayout(False)
        CType(Me.SplitContainerControl1.Panel2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainerControl1.Panel2.ResumeLayout(False)
        CType(Me.SplitContainerControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainerControl1.ResumeLayout(False)
        CType(Me.GridProductos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblProductosBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DSGeneral, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridViewProductos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FlyoutOpcionesAvanzadas, System.ComponentModel.ISupportInitialize).EndInit()
        Me.FlyoutOpcionesAvanzadas.ResumeLayout(False)
        CType(Me.FlyoutPanelControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.FlyoutPanelControl2.ResumeLayout(False)
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl2.ResumeLayout(False)
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        Me.GroupControl1.PerformLayout()
        CType(Me.dgvMedidasPrecios, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblPreciosBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DSPRODUCTOSBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DSPRODUCTOS, System.ComponentModel.ISupportInitialize).EndInit()
        Me.productos_WindowsUIButton.ResumeLayout(False)
        CType(Me.GridProductosKardex, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lbNewProductosCodigo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.NP_Detalle.ResumeLayout(False)
        Me.NP_Detalle.PerformLayout()
        CType(Me.GroupControl6, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl6.ResumeLayout(False)
        Me.GroupControl6.PerformLayout()
        CType(Me.DgwReceta, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblRecetaBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridProductoPrecios, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtProductoCostoUnitario.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgProductosFotoProducto.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.groupproducots, System.ComponentModel.ISupportInitialize).EndInit()
        Me.groupproducots.ResumeLayout(False)
        Me.groupproducots.PerformLayout()
        CType(Me.FlyoutPanelSeries, System.ComponentModel.ISupportInitialize).EndInit()
        Me.FlyoutPanelSeries.ResumeLayout(False)
        CType(Me.FlyoutPanelControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.FlyoutPanelControl1.ResumeLayout(False)
        Me.FlyoutPanelControl1.PerformLayout()
        CType(Me.dgvSeries, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblSeriesBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridViewSeries, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtSerieColor.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtSerieNoSerie.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchExento.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtProductoInvMinimo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchSeries.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtProductoFechaVence.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtProductoFechaVence.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtProductosUxc.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtProductosRutaFoto.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtProductoDescripcion3.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtProductoDescripcion2.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtProductoDescripcion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtProductoCodigo2.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtProductoCodigo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblSeriesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadialMenu1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblRecetaBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents RadialMenuProductos As DevExpress.XtraBars.Ribbon.RadialMenu
    Friend WithEvents barDockControlTop As DevExpress.XtraBars.BarDockControl
    Friend WithEvents barDockControlBottom As DevExpress.XtraBars.BarDockControl
    Friend WithEvents barDockControlLeft As DevExpress.XtraBars.BarDockControl
    Friend WithEvents barDockControlRight As DevExpress.XtraBars.BarDockControl
    Friend WithEvents NavigationFrame As DevExpress.XtraBars.Navigation.NavigationFrame
    Friend WithEvents NP_Listado As DevExpress.XtraBars.Navigation.NavigationPage
    Friend WithEvents NP_Detalle As DevExpress.XtraBars.Navigation.NavigationPage
    Friend WithEvents LabelControl31 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmbProductosFiltroHabilitado As ComboBox
    Friend WithEvents SplitContainerControl1 As DevExpress.XtraEditors.SplitContainerControl
    Friend WithEvents GridProductos As DevExpress.XtraGrid.GridControl
    Friend WithEvents GridViewProductos As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents colCodprod As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDesprod As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDesprod2 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDesprod3 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents coluxc As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCostoUnitario As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDesMarca As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDesClaUno As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDesClaDos As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDesClaTres As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colFotoProd As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colTipoProd As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents GridProductosKardex As DevExpress.XtraGrid.GridControl
    Friend WithEvents GridView1 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents productos_WindowsUIButton As DevExpress.XtraBars.Docking2010.WindowsUIButtonPanel
    Friend WithEvents lbNewProductosDesc3 As TextBox
    Friend WithEvents lbNewProductosDescripcion As TextBox
    Friend WithEvents lbNewProductosCodigo As DevExpress.XtraEditors.TextEdit
    Friend WithEvents lbNewProductosDescripcion3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl176 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl175 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbNewProductosCosto As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl174 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmdNewProductosNuevo As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents GroupControl6 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents cmdProductoAgregarPrecio As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents imgProductosFotoProducto As DevExpress.XtraEditors.PictureEdit
    Friend WithEvents LabelControl49 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmdProductoCancelarEdicion As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents cmdProductoGuardar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents groupproducots As DevExpress.XtraEditors.GroupControl
    Friend WithEvents txtProductoFechaVence As DevExpress.XtraEditors.DateEdit
    Friend WithEvents LabelControl50 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl32 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtProductosUxc As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl19 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl180 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtProductoCostoUnitario As DevExpress.XtraEditors.TextEdit
    Friend WithEvents cmdProductosQuitarFoto As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents txtProductosRutaFoto As DevExpress.XtraEditors.TextEdit
    Friend WithEvents cmdProductoTomarFoto As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents cmdProductoBuscarFoto As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl30 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmbProductoClaseTres As ComboBox
    Friend WithEvents LabelControl29 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmbProductoClaseDos As ComboBox
    Friend WithEvents LabelControl28 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmbProductoClaseUno As ComboBox
    Friend WithEvents LabelControl27 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmbProductoMarca As ComboBox
    Friend WithEvents LbProductosDesc3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtProductoDescripcion3 As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LbProductosDesc2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtProductoDescripcion2 As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl18 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtProductoDescripcion As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl16 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtProductoCodigo2 As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl15 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtProductoCodigo As DevExpress.XtraEditors.TextEdit
    Friend WithEvents btnAtras As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents RadialMenu1 As DevExpress.XtraBars.Ribbon.RadialMenu
    Friend WithEvents BarButtonItemProductosCambiar As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarButtonItemVentas As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarButtonItemCompras As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarButtonItemKardex As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarButtonItemInfo As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarButtonItemEditar As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarButtonItemDesactivar As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarButtonItemEliminar As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents SwitchSeries As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents lbProductoSerie As DevExpress.XtraEditors.LabelControl
    Friend WithEvents btnSeries As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents FlyoutPanelSeries As DevExpress.Utils.FlyoutPanel
    Friend WithEvents FlyoutPanelControl1 As DevExpress.Utils.FlyoutPanelControl
    Friend WithEvents btnEliminarTodos As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnSerieGuardar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl4 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtSerieColor As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtSerieNoSerie As DevExpress.XtraEditors.TextEdit
    Friend WithEvents btnSerieCancelar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl5 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents TblSeriesBindingSource As BindingSource
    Friend WithEvents DSPRODUCTOSBindingSource As BindingSource
    Friend WithEvents DSPRODUCTOS As DSPRODUCTOS
    Friend WithEvents dgvSeries As DevExpress.XtraGrid.GridControl
    Friend WithEvents TblSeriesBindingSource1 As BindingSource
    Friend WithEvents GridViewSeries As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents colID As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colNOSERIE As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCOLOR As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents btnSerieCerrarPanel As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents txtProductoInvMinimo As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents btnRadMenPreciosCompetencia As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents GridProductoPrecios As DataGridView
    Friend WithEvents SwitchExento As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents LabelControl6 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents TblPreciosBindingSource As BindingSource
    Private WithEvents BarManager1 As DevExpress.XtraBars.BarManager
    Friend WithEvents LabelControl7 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmbTipoProd As ComboBox
    Friend WithEvents LabelControl8 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents TblProductosBindingSource As BindingSource
    Friend WithEvents DSGeneral As DSGeneral
    Friend WithEvents LabelControl9 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents btnAgregarReceta As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents DgwReceta As DataGridView
    Friend WithEvents TblRecetaBindingSource As BindingSource
    Friend WithEvents CODPRODDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents DESPRODDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents CODMEDIDADataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents CANTIDADDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents TOTALUNIDADESDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents COSTODataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents TOTALCOSTODataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents TblRecetaBindingSource1 As BindingSource
    Friend WithEvents btnProductoEliminarReceta As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl10 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents btnSincronizarTodo As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents TimerLoader As Timer
    Friend WithEvents cmbColor As ComboBox
    Friend WithEvents FlyoutOpcionesAvanzadas As DevExpress.Utils.FlyoutPanel
    Friend WithEvents FlyoutPanelControl2 As DevExpress.Utils.FlyoutPanelControl
    Friend WithEvents GroupControl2 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents btnConfigActualizarCostos As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents SimpleButton1 As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl11 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents dgvMedidasPrecios As DataGridView
    Friend WithEvents btnDesEscalasPrecio As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents GridColumn1 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents lbTotalProductos As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl12 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents IDDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents CODMEDIDADataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents EQUIVALEDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents COSTODataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents PRECIODataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents UTILIDADDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents MARGENDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents MAYOREOADataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents MAYOREOBDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents MAYOREOCDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents HABILITADODataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents MARGENCONFIG As DataGridViewTextBoxColumn
    Friend WithEvents CODMEDIDADataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents EQUIVALEDataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents COSTODataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents PRECIODataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents MAYOREOADataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents MAYOREOBDataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents MAYOREOCDataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
End Class

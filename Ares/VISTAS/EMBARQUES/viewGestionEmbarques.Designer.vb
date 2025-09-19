<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class viewGestionEmbarques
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(viewGestionEmbarques))
        Dim GridLevelNode1 As DevExpress.XtraGrid.GridLevelNode = New DevExpress.XtraGrid.GridLevelNode()
        Dim GridLevelNode2 As DevExpress.XtraGrid.GridLevelNode = New DevExpress.XtraGrid.GridLevelNode()
        Me.LabelControl161 = New DevExpress.XtraEditors.LabelControl()
        Me.GroupControl1 = New DevExpress.XtraEditors.GroupControl()
        Me.tabContenedor = New DevExpress.XtraTab.XtraTabControl()
        Me.tabPageFacturas = New DevExpress.XtraTab.XtraTabPage()
        Me.btnPickingVendedor = New DevExpress.XtraEditors.SimpleButton()
        Me.btnImprimirDocumentos = New DevExpress.XtraEditors.SimpleButton()
        Me.btnCargarGridFacturas = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl9 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl8 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl7 = New DevExpress.XtraEditors.LabelControl()
        Me.txtFechaFinal = New DevExpress.XtraEditors.DateEdit()
        Me.LabelControl6 = New DevExpress.XtraEditors.LabelControl()
        Me.txtFechaInicial = New DevExpress.XtraEditors.DateEdit()
        Me.btnAsignarVendedor = New DevExpress.XtraEditors.SimpleButton()
        Me.btnAsignarEmbarque = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl5 = New DevExpress.XtraEditors.LabelControl()
        Me.cmbVendedor = New System.Windows.Forms.ComboBox()
        Me.LabelControl4 = New DevExpress.XtraEditors.LabelControl()
        Me.cmbEmbarque = New System.Windows.Forms.ComboBox()
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        Me.txtFacFinal = New DevExpress.XtraEditors.TextEdit()
        Me.txtFacInicial = New DevExpress.XtraEditors.TextEdit()
        Me.cmbCoddoc = New System.Windows.Forms.ComboBox()
        Me.gridFacturas = New DevExpress.XtraGrid.GridControl()
        Me.TblFacturasBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSet1 = New Ares.DataSet1()
        Me.GridViewFacturas = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.colFECHA = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCODDOC = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCORRELATIVO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colNIT = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCLIENTE = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDIRECCION = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colIMPORTE = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCODVEN = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colVENDEDOR = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colEMBARQUE = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colST = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.GridView2 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.tabPageEmbarques = New DevExpress.XtraTab.XtraTabPage()
        Me.FlyoutPanelImpresion = New DevExpress.Utils.FlyoutPanel()
        Me.FlyoutPanelControl1 = New DevExpress.Utils.FlyoutPanelControl()
        Me.GroupControl3 = New DevExpress.XtraEditors.GroupControl()
        Me.btnImprimirBoletasFel = New DevExpress.XtraEditors.SimpleButton()
        Me.lbMensajePicking = New DevExpress.XtraEditors.LabelControl()
        Me.btnImprimirErrores = New DevExpress.XtraEditors.SimpleButton()
        Me.btnImprimirPickingDevoluciones = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl31 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl30 = New DevExpress.XtraEditors.LabelControl()
        Me.btnImprimirSoloTickets = New DevExpress.XtraEditors.SimpleButton()
        Me.btnImprimirFELTICKETS = New DevExpress.XtraEditors.SimpleButton()
        Me.btnImprimirFEL = New DevExpress.XtraEditors.SimpleButton()
        Me.btnCerrarFlyoutImpresion = New DevExpress.XtraEditors.SimpleButton()
        Me.btnImprimirTickets = New DevExpress.XtraEditors.SimpleButton()
        Me.btnImprimirBoletas = New DevExpress.XtraEditors.SimpleButton()
        Me.btnImprimirListaFacturas = New DevExpress.XtraEditors.SimpleButton()
        Me.lbCodEmbarqueSeleccionado = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl12 = New DevExpress.XtraEditors.LabelControl()
        Me.btnImprimirPicking = New DevExpress.XtraEditors.SimpleButton()
        Me.btnEmbarquesCargarGridEmbarques = New DevExpress.XtraEditors.SimpleButton()
        Me.btnEmbarques = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl11 = New DevExpress.XtraEditors.LabelControl()
        Me.cmbEmbarquesAnio = New System.Windows.Forms.ComboBox()
        Me.cmbEmbarquesMes = New System.Windows.Forms.ComboBox()
        Me.LabelControl10 = New DevExpress.XtraEditors.LabelControl()
        Me.switchCompletosFinalizados = New DevExpress.XtraEditors.ToggleSwitch()
        Me.GroupControl2 = New DevExpress.XtraEditors.GroupControl()
        Me.GridEmbarques = New DevExpress.XtraGrid.GridControl()
        Me.TblEmbarquesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.GridViewEmbarques = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.colCODEMBARQUE = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDESCRIPCION = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCODREPARTIDOR = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colNOMEMPLEADO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.GridColumn1 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colTOTALVENTA = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colAUX_REPARTIDOR = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.GridView1 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.tabPageReportes = New DevExpress.XtraTab.XtraTabPage()
        Me.gridRptDevoluciones = New DevExpress.XtraGrid.GridControl()
        Me.GridView8 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.BarManager1 = New DevExpress.XtraBars.BarManager(Me.components)
        Me.barDockControlTop = New DevExpress.XtraBars.BarDockControl()
        Me.barDockControlBottom = New DevExpress.XtraBars.BarDockControl()
        Me.barDockControlLeft = New DevExpress.XtraBars.BarDockControl()
        Me.barDockControlRight = New DevExpress.XtraBars.BarDockControl()
        Me.btnRadMenEmbarquesEditar = New DevExpress.XtraBars.BarButtonItem()
        Me.btnRadMenEmbarquesFinalizar = New DevExpress.XtraBars.BarButtonItem()
        Me.btnRadMenEmbarquesEliminar = New DevExpress.XtraBars.BarButtonItem()
        Me.btnRadMenEmbarquesDocumentos = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButtonItem1 = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButtonItem2 = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButtonItem3 = New DevExpress.XtraBars.BarButtonItem()
        Me.btnRadMenEmbarquesHabilitar = New DevExpress.XtraBars.BarButtonItem()
        Me.btnRadMenEmbarquesCreditos = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButtonItem4 = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButtonItem5 = New DevExpress.XtraBars.BarButtonItem()
        Me.btnReporteDevoluciones = New DevExpress.XtraEditors.SimpleButton()
        Me.gridExportProductosBajaRotacion = New DevExpress.XtraGrid.GridControl()
        Me.GridView7 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.btnReporteBajarRotacion = New DevExpress.XtraEditors.SimpleButton()
        Me.btnReporteCambiosPreview = New DevExpress.XtraEditors.SimpleButton()
        Me.gridInventarioExports = New DevExpress.XtraGrid.GridControl()
        Me.TblInventarioExportBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetInventarios = New Ares.DataSetInventarios()
        Me.GridView6 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.colEMPRESA = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCODPROD1 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCODIGOALTERNO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDESPROD1 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colUXC1 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colEXISTENCIA = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colFARDOS = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCOSTO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colTOTALCOSTO1 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDESMARCA = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.btnRepMarca = New DevExpress.XtraEditors.SimpleButton()
        Me.btnReporteGeneralProveedor = New DevExpress.XtraEditors.SimpleButton()
        Me.cmbReporteProveedor = New System.Windows.Forms.ComboBox()
        Me.LabelControl33 = New DevExpress.XtraEditors.LabelControl()
        Me.gridRptCambiosProducto = New DevExpress.XtraGrid.GridControl()
        Me.GridView4 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.btnReportesSubirDatos = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl21 = New DevExpress.XtraEditors.LabelControl()
        Me.btnReporteCambios = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl22 = New DevExpress.XtraEditors.LabelControl()
        Me.txtRepCambioFechaInicial = New DevExpress.XtraEditors.DateEdit()
        Me.LabelControl23 = New DevExpress.XtraEditors.LabelControl()
        Me.txtRepCambioFechaFinal = New DevExpress.XtraEditors.DateEdit()
        Me.LabelControl20 = New DevExpress.XtraEditors.LabelControl()
        Me.cmdInventariosImprimirEXCEL = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl19 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl18 = New DevExpress.XtraEditors.LabelControl()
        Me.btnReporteGeneral = New DevExpress.XtraEditors.SimpleButton()
        Me.btnExportPedidosVendedor = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl171 = New DevExpress.XtraEditors.LabelControl()
        Me.btnRptPedidosVendedor = New DevExpress.XtraEditors.SimpleButton()
        Me.txtReportesFechaInicial = New DevExpress.XtraEditors.DateEdit()
        Me.LabelControl15 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl172 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl14 = New DevExpress.XtraEditors.LabelControl()
        Me.txtReportesFechaFinal = New DevExpress.XtraEditors.DateEdit()
        Me.txtFRptFinal = New DevExpress.XtraEditors.DateEdit()
        Me.txtFRptInicial = New DevExpress.XtraEditors.DateEdit()
        Me.GroupControl4 = New DevExpress.XtraEditors.GroupControl()
        Me.gridReportPedidosVendedor = New DevExpress.XtraGrid.GridControl()
        Me.GridViewReportPedidosVendedor = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.LabelControl13 = New DevExpress.XtraEditors.LabelControl()
        Me.tabRutasReparto = New DevExpress.XtraTab.XtraTabPage()
        Me.btnCrearRutaReparto = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl16 = New DevExpress.XtraEditors.LabelControl()
        Me.txtDesRutaReparto = New DevExpress.XtraEditors.TextEdit()
        Me.gridRutasReparto = New DevExpress.XtraGrid.GridControl()
        Me.TblRutasRepartoBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DSGeneral = New Ares.DSGeneral()
        Me.GridViewRutasReparto = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.colCODRUTAREPARTO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.coldESRUTAREPARTO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.XtraTabPage1 = New DevExpress.XtraTab.XtraTabPage()
        Me.NavigationFrameComparar = New DevExpress.XtraBars.Navigation.NavigationFrame()
        Me.NavPage_TipoPrecio = New DevExpress.XtraBars.Navigation.NavigationPage()
        Me.GroupControl8 = New DevExpress.XtraEditors.GroupControl()
        Me.gridVerifTipoPrecio = New DevExpress.XtraGrid.GridControl()
        Me.GridViewVerifTipoPrecio = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.NavPage_Existencia = New DevExpress.XtraBars.Navigation.NavigationPage()
        Me.GroupControl5 = New DevExpress.XtraEditors.GroupControl()
        Me.GridControlVerInvProductos = New DevExpress.XtraGrid.GridControl()
        Me.TblRptPickingBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DSReports = New Ares.DSReports()
        Me.GridViewVerInvProductos = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.colCODPROD = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDESPROD = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colTOTALUNIDADES = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colTOTALCOSTO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colTOTALPRECIO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCODEMBARQUE1 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colUXC = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCAJAS = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colUNIDADES = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDESEMBARQUE = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colREPARTIDOR = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colTOTALDOCUMENTOS = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.GroupControl7 = New DevExpress.XtraEditors.GroupControl()
        Me.GridVerInvDocumentos = New DevExpress.XtraGrid.GridControl()
        Me.TblDocsProductoBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.GridViewVerInvDocumentos = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.colCODDOC1 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCORRELATIVO1 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colUNIDADES1 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.NavPage_Obs = New DevExpress.XtraBars.Navigation.NavigationPage()
        Me.GroupControl9 = New DevExpress.XtraEditors.GroupControl()
        Me.GridVerifObs = New DevExpress.XtraGrid.GridControl()
        Me.GridViewVerifObs = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.GroupControl6 = New DevExpress.XtraEditors.GroupControl()
        Me.btnVerifObs = New DevExpress.XtraEditors.SimpleButton()
        Me.btnVerifTipoPrecio = New DevExpress.XtraEditors.SimpleButton()
        Me.btnVerInvCargarPicking = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl17 = New DevExpress.XtraEditors.LabelControl()
        Me.cmbVerInvEmbarques = New System.Windows.Forms.ComboBox()
        Me.XtraTabPageFEL = New DevExpress.XtraTab.XtraTabPage()
        Me.btnTabFELOpcionesCert = New DevExpress.XtraEditors.SimpleButton()
        Me.FlyoutPanelAutoCertificacion = New DevExpress.Utils.FlyoutPanel()
        Me.FlyoutPanelControl2 = New DevExpress.Utils.FlyoutPanelControl()
        Me.SimpleButton1 = New DevExpress.XtraEditors.SimpleButton()
        Me.GroupControl11 = New DevExpress.XtraEditors.GroupControl()
        Me.LabelControl37 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl35 = New DevExpress.XtraEditors.LabelControl()
        Me.btnFELAutocertifVendedor = New DevExpress.XtraEditors.SimpleButton()
        Me.txtFELCantidadVendedor = New DevExpress.XtraEditors.TextEdit()
        Me.cmbFELVendedor = New System.Windows.Forms.ComboBox()
        Me.GroupControl10 = New DevExpress.XtraEditors.GroupControl()
        Me.LabelControl38 = New DevExpress.XtraEditors.LabelControl()
        Me.txtFELCantidadFactGeneral = New DevExpress.XtraEditors.TextEdit()
        Me.btnFELAutocertificar = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl32 = New DevExpress.XtraEditors.LabelControl()
        Me.switchFELNormal = New DevExpress.XtraEditors.ToggleSwitch()
        Me.GridFacturasFel = New DevExpress.XtraGrid.GridControl()
        Me.GridViewFacturasFel = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.GridColumn2 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.GridColumn3 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.GridColumn4 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.GridColumn5 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.GridColumn6 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.GridColumn7 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.GridColumn8 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.GridColumn9 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.GridColumn10 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.GridColumn11 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.GridColumn13 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.GridColumn17 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.GridColumn16 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.GridColumn15 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.GridColumn14 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.GridColumn18 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.GridColumn19 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.GridView5 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.lbTotalFELPendientes = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl36 = New DevExpress.XtraEditors.LabelControl()
        Me.cmbFELFiltroLista = New System.Windows.Forms.ComboBox()
        Me.LabelControl29 = New DevExpress.XtraEditors.LabelControl()
        Me.switchMostrarNavegador = New DevExpress.XtraEditors.ToggleSwitch()
        Me.PictureEdit1 = New DevExpress.XtraEditors.PictureEdit()
        Me.lbTotalFELPedidos = New DevExpress.XtraEditors.LabelControl()
        Me.lbTotalFELImporte = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl28 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl27 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl24 = New DevExpress.XtraEditors.LabelControl()
        Me.btnFelCargarGrid = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl25 = New DevExpress.XtraEditors.LabelControl()
        Me.txtFelFechaInicial = New DevExpress.XtraEditors.DateEdit()
        Me.LabelControl26 = New DevExpress.XtraEditors.LabelControl()
        Me.txtFelFechaFinal = New DevExpress.XtraEditors.DateEdit()
        Me.RadialMenuEmbarques = New DevExpress.XtraBars.Ribbon.RadialMenu(Me.components)
        Me.TimerCargarEmbarques = New System.Windows.Forms.Timer(Me.components)
        Me.TblRutasClientesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.dgvExports = New System.Windows.Forms.DataGridView()
        Me.gridExports = New DevExpress.XtraGrid.GridControl()
        Me.GridView3 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.RadialMenu1 = New DevExpress.XtraBars.Ribbon.RadialMenu(Me.components)
        Me.GridColumn12 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.RadialMenuFEL = New DevExpress.XtraBars.Ribbon.RadialMenu(Me.components)
        Me.btnPedidosOnline = New DevExpress.XtraEditors.SimpleButton()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl1.SuspendLayout()
        CType(Me.tabContenedor, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tabContenedor.SuspendLayout()
        Me.tabPageFacturas.SuspendLayout()
        CType(Me.txtFechaFinal.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtFechaFinal.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtFechaInicial.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtFechaInicial.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtFacFinal.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtFacInicial.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gridFacturas, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblFacturasBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSet1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridViewFacturas, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tabPageEmbarques.SuspendLayout()
        CType(Me.FlyoutPanelImpresion, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.FlyoutPanelImpresion.SuspendLayout()
        CType(Me.FlyoutPanelControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.FlyoutPanelControl1.SuspendLayout()
        CType(Me.GroupControl3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl3.SuspendLayout()
        CType(Me.switchCompletosFinalizados.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl2.SuspendLayout()
        CType(Me.GridEmbarques, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblEmbarquesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridViewEmbarques, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tabPageReportes.SuspendLayout()
        CType(Me.gridRptDevoluciones, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView8, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BarManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gridExportProductosBajaRotacion, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView7, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gridInventarioExports, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblInventarioExportBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetInventarios, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView6, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gridRptCambiosProducto, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtRepCambioFechaInicial.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtRepCambioFechaInicial.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtRepCambioFechaFinal.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtRepCambioFechaFinal.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtReportesFechaInicial.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtReportesFechaInicial.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtReportesFechaFinal.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtReportesFechaFinal.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtFRptFinal.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtFRptFinal.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtFRptInicial.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtFRptInicial.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl4, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl4.SuspendLayout()
        CType(Me.gridReportPedidosVendedor, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridViewReportPedidosVendedor, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tabRutasReparto.SuspendLayout()
        CType(Me.txtDesRutaReparto.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gridRutasReparto, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblRutasRepartoBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DSGeneral, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridViewRutasReparto, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraTabPage1.SuspendLayout()
        CType(Me.NavigationFrameComparar, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.NavigationFrameComparar.SuspendLayout()
        Me.NavPage_TipoPrecio.SuspendLayout()
        CType(Me.GroupControl8, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl8.SuspendLayout()
        CType(Me.gridVerifTipoPrecio, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridViewVerifTipoPrecio, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.NavPage_Existencia.SuspendLayout()
        CType(Me.GroupControl5, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl5.SuspendLayout()
        CType(Me.GridControlVerInvProductos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblRptPickingBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DSReports, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridViewVerInvProductos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl7, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl7.SuspendLayout()
        CType(Me.GridVerInvDocumentos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblDocsProductoBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridViewVerInvDocumentos, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.NavPage_Obs.SuspendLayout()
        CType(Me.GroupControl9, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl9.SuspendLayout()
        CType(Me.GridVerifObs, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridViewVerifObs, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl6, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl6.SuspendLayout()
        Me.XtraTabPageFEL.SuspendLayout()
        CType(Me.FlyoutPanelAutoCertificacion, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.FlyoutPanelAutoCertificacion.SuspendLayout()
        CType(Me.FlyoutPanelControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.FlyoutPanelControl2.SuspendLayout()
        CType(Me.GroupControl11, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl11.SuspendLayout()
        CType(Me.txtFELCantidadVendedor.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl10, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl10.SuspendLayout()
        CType(Me.txtFELCantidadFactGeneral.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.switchFELNormal.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridFacturasFel, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridViewFacturasFel, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.switchMostrarNavegador.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureEdit1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtFelFechaInicial.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtFelFechaInicial.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtFelFechaFinal.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtFelFechaFinal.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadialMenuEmbarques, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblRutasClientesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvExports, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gridExports, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadialMenu1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadialMenuFEL, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'LabelControl161
        '
        Me.LabelControl161.Appearance.Font = New System.Drawing.Font("Tahoma", 20.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl161.Appearance.ForeColor = System.Drawing.Color.SteelBlue
        Me.LabelControl161.Appearance.Options.UseFont = True
        Me.LabelControl161.Appearance.Options.UseForeColor = True
        Me.LabelControl161.Location = New System.Drawing.Point(15, 10)
        Me.LabelControl161.Name = "LabelControl161"
        Me.LabelControl161.Size = New System.Drawing.Size(423, 33)
        Me.LabelControl161.TabIndex = 180
        Me.LabelControl161.Text = "Módulo para Gestión de Embarques"
        '
        'GroupControl1
        '
        Me.GroupControl1.Controls.Add(Me.tabContenedor)
        Me.GroupControl1.Location = New System.Drawing.Point(6, 48)
        Me.GroupControl1.Name = "GroupControl1"
        Me.GroupControl1.Size = New System.Drawing.Size(1268, 602)
        Me.GroupControl1.TabIndex = 178
        '
        'tabContenedor
        '
        Me.tabContenedor.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tabContenedor.Location = New System.Drawing.Point(2, 23)
        Me.tabContenedor.Name = "tabContenedor"
        Me.tabContenedor.SelectedTabPage = Me.tabPageFacturas
        Me.tabContenedor.ShowHeaderFocus = DevExpress.Utils.DefaultBoolean.[True]
        Me.tabContenedor.Size = New System.Drawing.Size(1264, 577)
        Me.tabContenedor.TabIndex = 0
        Me.tabContenedor.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.tabPageFacturas, Me.tabPageEmbarques, Me.tabPageReportes, Me.tabRutasReparto, Me.XtraTabPage1, Me.XtraTabPageFEL})
        '
        'tabPageFacturas
        '
        Me.tabPageFacturas.Controls.Add(Me.btnPickingVendedor)
        Me.tabPageFacturas.Controls.Add(Me.btnImprimirDocumentos)
        Me.tabPageFacturas.Controls.Add(Me.btnCargarGridFacturas)
        Me.tabPageFacturas.Controls.Add(Me.LabelControl9)
        Me.tabPageFacturas.Controls.Add(Me.LabelControl8)
        Me.tabPageFacturas.Controls.Add(Me.LabelControl7)
        Me.tabPageFacturas.Controls.Add(Me.txtFechaFinal)
        Me.tabPageFacturas.Controls.Add(Me.LabelControl6)
        Me.tabPageFacturas.Controls.Add(Me.txtFechaInicial)
        Me.tabPageFacturas.Controls.Add(Me.btnAsignarVendedor)
        Me.tabPageFacturas.Controls.Add(Me.btnAsignarEmbarque)
        Me.tabPageFacturas.Controls.Add(Me.LabelControl5)
        Me.tabPageFacturas.Controls.Add(Me.cmbVendedor)
        Me.tabPageFacturas.Controls.Add(Me.LabelControl4)
        Me.tabPageFacturas.Controls.Add(Me.cmbEmbarque)
        Me.tabPageFacturas.Controls.Add(Me.LabelControl3)
        Me.tabPageFacturas.Controls.Add(Me.LabelControl2)
        Me.tabPageFacturas.Controls.Add(Me.LabelControl1)
        Me.tabPageFacturas.Controls.Add(Me.txtFacFinal)
        Me.tabPageFacturas.Controls.Add(Me.txtFacInicial)
        Me.tabPageFacturas.Controls.Add(Me.cmbCoddoc)
        Me.tabPageFacturas.Controls.Add(Me.gridFacturas)
        Me.tabPageFacturas.Name = "tabPageFacturas"
        Me.tabPageFacturas.Size = New System.Drawing.Size(1262, 552)
        Me.tabPageFacturas.Text = "Gestión de Facturas"
        '
        'btnPickingVendedor
        '
        Me.btnPickingVendedor.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnPickingVendedor.ImageOptions.Image = CType(resources.GetObject("btnPickingVendedor.ImageOptions.Image"), System.Drawing.Image)
        Me.btnPickingVendedor.Location = New System.Drawing.Point(946, 84)
        Me.btnPickingVendedor.Name = "btnPickingVendedor"
        Me.btnPickingVendedor.Size = New System.Drawing.Size(112, 23)
        Me.btnPickingVendedor.TabIndex = 21
        Me.btnPickingVendedor.Text = "Ver Embarque"
        '
        'btnImprimirDocumentos
        '
        Me.btnImprimirDocumentos.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnImprimirDocumentos.ImageOptions.Image = CType(resources.GetObject("btnImprimirDocumentos.ImageOptions.Image"), System.Drawing.Image)
        Me.btnImprimirDocumentos.Location = New System.Drawing.Point(946, 49)
        Me.btnImprimirDocumentos.Name = "btnImprimirDocumentos"
        Me.btnImprimirDocumentos.Size = New System.Drawing.Size(152, 23)
        Me.btnImprimirDocumentos.TabIndex = 20
        Me.btnImprimirDocumentos.Text = "Imprimir Documentos"
        '
        'btnCargarGridFacturas
        '
        Me.btnCargarGridFacturas.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCargarGridFacturas.ImageOptions.Image = CType(resources.GetObject("btnCargarGridFacturas.ImageOptions.Image"), System.Drawing.Image)
        Me.btnCargarGridFacturas.Location = New System.Drawing.Point(198, 79)
        Me.btnCargarGridFacturas.Name = "btnCargarGridFacturas"
        Me.btnCargarGridFacturas.Size = New System.Drawing.Size(81, 31)
        Me.btnCargarGridFacturas.TabIndex = 19
        Me.btnCargarGridFacturas.Text = "Cargar"
        '
        'LabelControl9
        '
        Me.LabelControl9.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.LabelControl9.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.LabelControl9.Appearance.Options.UseFont = True
        Me.LabelControl9.Appearance.Options.UseForeColor = True
        Me.LabelControl9.Location = New System.Drawing.Point(25, 18)
        Me.LabelControl9.Name = "LabelControl9"
        Me.LabelControl9.Size = New System.Drawing.Size(67, 13)
        Me.LabelControl9.TabIndex = 18
        Me.LabelControl9.Text = "Parámetros"
        '
        'LabelControl8
        '
        Me.LabelControl8.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.LabelControl8.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.LabelControl8.Appearance.Options.UseFont = True
        Me.LabelControl8.Appearance.Options.UseForeColor = True
        Me.LabelControl8.Location = New System.Drawing.Point(326, 18)
        Me.LabelControl8.Name = "LabelControl8"
        Me.LabelControl8.Size = New System.Drawing.Size(205, 13)
        Me.LabelControl8.TabIndex = 17
        Me.LabelControl8.Text = "Asignación de Embarque y Vendedor"
        '
        'LabelControl7
        '
        Me.LabelControl7.Location = New System.Drawing.Point(25, 82)
        Me.LabelControl7.Name = "LabelControl7"
        Me.LabelControl7.Size = New System.Drawing.Size(13, 13)
        Me.LabelControl7.TabIndex = 16
        Me.LabelControl7.Text = "Al:"
        '
        'txtFechaFinal
        '
        Me.txtFechaFinal.EditValue = Nothing
        Me.txtFechaFinal.Location = New System.Drawing.Point(50, 79)
        Me.txtFechaFinal.Name = "txtFechaFinal"
        Me.txtFechaFinal.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.txtFechaFinal.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.txtFechaFinal.Size = New System.Drawing.Size(100, 20)
        Me.txtFechaFinal.TabIndex = 15
        '
        'LabelControl6
        '
        Me.LabelControl6.Location = New System.Drawing.Point(25, 51)
        Me.LabelControl6.Name = "LabelControl6"
        Me.LabelControl6.Size = New System.Drawing.Size(19, 13)
        Me.LabelControl6.TabIndex = 14
        Me.LabelControl6.Text = "Del:"
        '
        'txtFechaInicial
        '
        Me.txtFechaInicial.EditValue = Nothing
        Me.txtFechaInicial.Location = New System.Drawing.Point(50, 48)
        Me.txtFechaInicial.Name = "txtFechaInicial"
        Me.txtFechaInicial.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.txtFechaInicial.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.txtFechaInicial.Size = New System.Drawing.Size(100, 20)
        Me.txtFechaInicial.TabIndex = 13
        '
        'btnAsignarVendedor
        '
        Me.btnAsignarVendedor.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnAsignarVendedor.ImageOptions.Image = CType(resources.GetObject("btnAsignarVendedor.ImageOptions.Image"), System.Drawing.Image)
        Me.btnAsignarVendedor.Location = New System.Drawing.Point(824, 84)
        Me.btnAsignarVendedor.Name = "btnAsignarVendedor"
        Me.btnAsignarVendedor.Size = New System.Drawing.Size(75, 23)
        Me.btnAsignarVendedor.TabIndex = 12
        Me.btnAsignarVendedor.Text = "Asignar"
        '
        'btnAsignarEmbarque
        '
        Me.btnAsignarEmbarque.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnAsignarEmbarque.ImageOptions.Image = CType(resources.GetObject("btnAsignarEmbarque.ImageOptions.Image"), System.Drawing.Image)
        Me.btnAsignarEmbarque.Location = New System.Drawing.Point(824, 49)
        Me.btnAsignarEmbarque.Name = "btnAsignarEmbarque"
        Me.btnAsignarEmbarque.Size = New System.Drawing.Size(75, 23)
        Me.btnAsignarEmbarque.TabIndex = 11
        Me.btnAsignarEmbarque.Text = "Asignar"
        '
        'LabelControl5
        '
        Me.LabelControl5.Location = New System.Drawing.Point(493, 89)
        Me.LabelControl5.Name = "LabelControl5"
        Me.LabelControl5.Size = New System.Drawing.Size(50, 13)
        Me.LabelControl5.TabIndex = 10
        Me.LabelControl5.Text = "Vendedor:"
        '
        'cmbVendedor
        '
        Me.cmbVendedor.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbVendedor.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbVendedor.FormattingEnabled = True
        Me.cmbVendedor.Location = New System.Drawing.Point(549, 86)
        Me.cmbVendedor.Name = "cmbVendedor"
        Me.cmbVendedor.Size = New System.Drawing.Size(261, 21)
        Me.cmbVendedor.TabIndex = 9
        '
        'LabelControl4
        '
        Me.LabelControl4.Location = New System.Drawing.Point(493, 54)
        Me.LabelControl4.Name = "LabelControl4"
        Me.LabelControl4.Size = New System.Drawing.Size(52, 13)
        Me.LabelControl4.TabIndex = 8
        Me.LabelControl4.Text = "Embarque:"
        '
        'cmbEmbarque
        '
        Me.cmbEmbarque.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbEmbarque.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbEmbarque.FormattingEnabled = True
        Me.cmbEmbarque.Location = New System.Drawing.Point(549, 51)
        Me.cmbEmbarque.Name = "cmbEmbarque"
        Me.cmbEmbarque.Size = New System.Drawing.Size(261, 21)
        Me.cmbEmbarque.TabIndex = 7
        '
        'LabelControl3
        '
        Me.LabelControl3.Location = New System.Drawing.Point(169, 31)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(83, 13)
        Me.LabelControl3.TabIndex = 6
        Me.LabelControl3.Text = "Serie de Factura:"
        '
        'LabelControl2
        '
        Me.LabelControl2.Location = New System.Drawing.Point(317, 85)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(13, 13)
        Me.LabelControl2.TabIndex = 5
        Me.LabelControl2.Text = "Al:"
        '
        'LabelControl1
        '
        Me.LabelControl1.Location = New System.Drawing.Point(317, 51)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(19, 13)
        Me.LabelControl1.TabIndex = 4
        Me.LabelControl1.Text = "Del:"
        '
        'txtFacFinal
        '
        Me.txtFacFinal.Location = New System.Drawing.Point(342, 83)
        Me.txtFacFinal.Name = "txtFacFinal"
        Me.txtFacFinal.Properties.Mask.EditMask = "n0"
        Me.txtFacFinal.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.txtFacFinal.Size = New System.Drawing.Size(100, 20)
        Me.txtFacFinal.TabIndex = 3
        '
        'txtFacInicial
        '
        Me.txtFacInicial.Location = New System.Drawing.Point(342, 48)
        Me.txtFacInicial.Name = "txtFacInicial"
        Me.txtFacInicial.Properties.Mask.EditMask = "n0"
        Me.txtFacInicial.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.txtFacInicial.Size = New System.Drawing.Size(100, 20)
        Me.txtFacInicial.TabIndex = 2
        '
        'cmbCoddoc
        '
        Me.cmbCoddoc.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbCoddoc.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbCoddoc.FormattingEnabled = True
        Me.cmbCoddoc.Location = New System.Drawing.Point(169, 48)
        Me.cmbCoddoc.Name = "cmbCoddoc"
        Me.cmbCoddoc.Size = New System.Drawing.Size(110, 21)
        Me.cmbCoddoc.TabIndex = 1
        '
        'gridFacturas
        '
        Me.gridFacturas.DataSource = Me.TblFacturasBindingSource
        GridLevelNode1.RelationName = "Level1"
        Me.gridFacturas.LevelTree.Nodes.AddRange(New DevExpress.XtraGrid.GridLevelNode() {GridLevelNode1})
        Me.gridFacturas.Location = New System.Drawing.Point(12, 126)
        Me.gridFacturas.MainView = Me.GridViewFacturas
        Me.gridFacturas.Name = "gridFacturas"
        Me.gridFacturas.Size = New System.Drawing.Size(1243, 389)
        Me.gridFacturas.TabIndex = 0
        Me.gridFacturas.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridViewFacturas, Me.GridView2})
        '
        'TblFacturasBindingSource
        '
        Me.TblFacturasBindingSource.DataMember = "tblFacturas"
        Me.TblFacturasBindingSource.DataSource = Me.DataSet1
        '
        'DataSet1
        '
        Me.DataSet1.DataSetName = "DataSet1"
        Me.DataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'GridViewFacturas
        '
        Me.GridViewFacturas.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.colFECHA, Me.colCODDOC, Me.colCORRELATIVO, Me.colNIT, Me.colCLIENTE, Me.colDIRECCION, Me.colIMPORTE, Me.colCODVEN, Me.colVENDEDOR, Me.colEMBARQUE, Me.colST})
        Me.GridViewFacturas.GridControl = Me.gridFacturas
        Me.GridViewFacturas.GroupCount = 1
        Me.GridViewFacturas.GroupSummary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Count, "CODDOC", Nothing, "(PEDIDOS: {0})"), New DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "IMPORTE", Nothing, "(TOTAL VENDIDO: {0:0.##})")})
        Me.GridViewFacturas.Name = "GridViewFacturas"
        Me.GridViewFacturas.OptionsBehavior.Editable = False
        Me.GridViewFacturas.OptionsView.ShowAutoFilterRow = True
        Me.GridViewFacturas.OptionsView.ShowFooter = True
        Me.GridViewFacturas.OptionsView.ShowGroupedColumns = True
        Me.GridViewFacturas.SortInfo.AddRange(New DevExpress.XtraGrid.Columns.GridColumnSortInfo() {New DevExpress.XtraGrid.Columns.GridColumnSortInfo(Me.colEMBARQUE, DevExpress.Data.ColumnSortOrder.Ascending)})
        '
        'colFECHA
        '
        Me.colFECHA.FieldName = "FECHA"
        Me.colFECHA.Name = "colFECHA"
        Me.colFECHA.Visible = True
        Me.colFECHA.VisibleIndex = 0
        Me.colFECHA.Width = 73
        '
        'colCODDOC
        '
        Me.colCODDOC.FieldName = "CODDOC"
        Me.colCODDOC.Name = "colCODDOC"
        Me.colCODDOC.Visible = True
        Me.colCODDOC.VisibleIndex = 1
        Me.colCODDOC.Width = 58
        '
        'colCORRELATIVO
        '
        Me.colCORRELATIVO.FieldName = "CORRELATIVO"
        Me.colCORRELATIVO.Name = "colCORRELATIVO"
        Me.colCORRELATIVO.Visible = True
        Me.colCORRELATIVO.VisibleIndex = 2
        Me.colCORRELATIVO.Width = 83
        '
        'colNIT
        '
        Me.colNIT.FieldName = "NIT"
        Me.colNIT.Name = "colNIT"
        Me.colNIT.Visible = True
        Me.colNIT.VisibleIndex = 3
        Me.colNIT.Width = 91
        '
        'colCLIENTE
        '
        Me.colCLIENTE.FieldName = "CLIENTE"
        Me.colCLIENTE.Name = "colCLIENTE"
        Me.colCLIENTE.Visible = True
        Me.colCLIENTE.VisibleIndex = 4
        Me.colCLIENTE.Width = 121
        '
        'colDIRECCION
        '
        Me.colDIRECCION.Caption = "MUNICIPIO"
        Me.colDIRECCION.FieldName = "DIRECCION"
        Me.colDIRECCION.Name = "colDIRECCION"
        Me.colDIRECCION.Visible = True
        Me.colDIRECCION.VisibleIndex = 5
        Me.colDIRECCION.Width = 100
        '
        'colIMPORTE
        '
        Me.colIMPORTE.FieldName = "IMPORTE"
        Me.colIMPORTE.Name = "colIMPORTE"
        Me.colIMPORTE.Visible = True
        Me.colIMPORTE.VisibleIndex = 6
        Me.colIMPORTE.Width = 84
        '
        'colCODVEN
        '
        Me.colCODVEN.FieldName = "CODVEN"
        Me.colCODVEN.Name = "colCODVEN"
        '
        'colVENDEDOR
        '
        Me.colVENDEDOR.FieldName = "VENDEDOR"
        Me.colVENDEDOR.Name = "colVENDEDOR"
        Me.colVENDEDOR.Visible = True
        Me.colVENDEDOR.VisibleIndex = 7
        Me.colVENDEDOR.Width = 95
        '
        'colEMBARQUE
        '
        Me.colEMBARQUE.FieldName = "EMBARQUE"
        Me.colEMBARQUE.Name = "colEMBARQUE"
        Me.colEMBARQUE.Visible = True
        Me.colEMBARQUE.VisibleIndex = 8
        Me.colEMBARQUE.Width = 124
        '
        'colST
        '
        Me.colST.FieldName = "ST"
        Me.colST.Name = "colST"
        Me.colST.Visible = True
        Me.colST.VisibleIndex = 9
        Me.colST.Width = 44
        '
        'GridView2
        '
        Me.GridView2.GridControl = Me.gridFacturas
        Me.GridView2.Name = "GridView2"
        '
        'tabPageEmbarques
        '
        Me.tabPageEmbarques.Controls.Add(Me.FlyoutPanelImpresion)
        Me.tabPageEmbarques.Controls.Add(Me.btnEmbarquesCargarGridEmbarques)
        Me.tabPageEmbarques.Controls.Add(Me.btnEmbarques)
        Me.tabPageEmbarques.Controls.Add(Me.LabelControl11)
        Me.tabPageEmbarques.Controls.Add(Me.cmbEmbarquesAnio)
        Me.tabPageEmbarques.Controls.Add(Me.cmbEmbarquesMes)
        Me.tabPageEmbarques.Controls.Add(Me.LabelControl10)
        Me.tabPageEmbarques.Controls.Add(Me.switchCompletosFinalizados)
        Me.tabPageEmbarques.Controls.Add(Me.GroupControl2)
        Me.tabPageEmbarques.Name = "tabPageEmbarques"
        Me.tabPageEmbarques.Size = New System.Drawing.Size(1262, 552)
        Me.tabPageEmbarques.Text = "Gestión de Embarques"
        '
        'FlyoutPanelImpresion
        '
        Me.FlyoutPanelImpresion.Controls.Add(Me.FlyoutPanelControl1)
        Me.FlyoutPanelImpresion.Location = New System.Drawing.Point(930, 79)
        Me.FlyoutPanelImpresion.Name = "FlyoutPanelImpresion"
        Me.FlyoutPanelImpresion.Options.AnchorType = DevExpress.Utils.Win.PopupToolWindowAnchor.Right
        Me.FlyoutPanelImpresion.OptionsBeakPanel.BeakLocation = DevExpress.Utils.BeakPanelBeakLocation.Right
        Me.FlyoutPanelImpresion.OwnerControl = Me
        Me.FlyoutPanelImpresion.Size = New System.Drawing.Size(636, 608)
        Me.FlyoutPanelImpresion.TabIndex = 185
        '
        'FlyoutPanelControl1
        '
        Me.FlyoutPanelControl1.Controls.Add(Me.GroupControl3)
        Me.FlyoutPanelControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.FlyoutPanelControl1.FlyoutPanel = Me.FlyoutPanelImpresion
        Me.FlyoutPanelControl1.Location = New System.Drawing.Point(0, 0)
        Me.FlyoutPanelControl1.Name = "FlyoutPanelControl1"
        Me.FlyoutPanelControl1.Size = New System.Drawing.Size(636, 608)
        Me.FlyoutPanelControl1.TabIndex = 0
        '
        'GroupControl3
        '
        Me.GroupControl3.Controls.Add(Me.btnImprimirBoletasFel)
        Me.GroupControl3.Controls.Add(Me.lbMensajePicking)
        Me.GroupControl3.Controls.Add(Me.btnImprimirErrores)
        Me.GroupControl3.Controls.Add(Me.btnImprimirPickingDevoluciones)
        Me.GroupControl3.Controls.Add(Me.LabelControl31)
        Me.GroupControl3.Controls.Add(Me.LabelControl30)
        Me.GroupControl3.Controls.Add(Me.btnImprimirSoloTickets)
        Me.GroupControl3.Controls.Add(Me.btnImprimirFELTICKETS)
        Me.GroupControl3.Controls.Add(Me.btnImprimirFEL)
        Me.GroupControl3.Controls.Add(Me.btnCerrarFlyoutImpresion)
        Me.GroupControl3.Controls.Add(Me.btnImprimirTickets)
        Me.GroupControl3.Controls.Add(Me.btnImprimirBoletas)
        Me.GroupControl3.Controls.Add(Me.btnImprimirListaFacturas)
        Me.GroupControl3.Controls.Add(Me.lbCodEmbarqueSeleccionado)
        Me.GroupControl3.Controls.Add(Me.LabelControl12)
        Me.GroupControl3.Controls.Add(Me.btnImprimirPicking)
        Me.GroupControl3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupControl3.Location = New System.Drawing.Point(2, 2)
        Me.GroupControl3.Name = "GroupControl3"
        Me.GroupControl3.Size = New System.Drawing.Size(632, 604)
        Me.GroupControl3.TabIndex = 0
        Me.GroupControl3.Text = "Opciones de Impresión"
        '
        'btnImprimirBoletasFel
        '
        Me.btnImprimirBoletasFel.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnImprimirBoletasFel.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.btnImprimirBoletasFel.Appearance.Options.UseFont = True
        Me.btnImprimirBoletasFel.Appearance.Options.UseForeColor = True
        Me.btnImprimirBoletasFel.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnImprimirBoletasFel.ImageOptions.Image = CType(resources.GetObject("btnImprimirBoletasFel.ImageOptions.Image"), System.Drawing.Image)
        Me.btnImprimirBoletasFel.Location = New System.Drawing.Point(297, 513)
        Me.btnImprimirBoletasFel.Name = "btnImprimirBoletasFel"
        Me.btnImprimirBoletasFel.Size = New System.Drawing.Size(253, 59)
        Me.btnImprimirBoletasFel.TabIndex = 15
        Me.btnImprimirBoletasFel.Text = "FACTURA MEDIA CARTA (FEL)"
        '
        'lbMensajePicking
        '
        Me.lbMensajePicking.Appearance.Font = New System.Drawing.Font("Tahoma", 6.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbMensajePicking.Appearance.ForeColor = System.Drawing.Color.Red
        Me.lbMensajePicking.Appearance.Options.UseFont = True
        Me.lbMensajePicking.Appearance.Options.UseForeColor = True
        Me.lbMensajePicking.Location = New System.Drawing.Point(78, 72)
        Me.lbMensajePicking.Name = "lbMensajePicking"
        Me.lbMensajePicking.Size = New System.Drawing.Size(36, 11)
        Me.lbMensajePicking.TabIndex = 14
        Me.lbMensajePicking.Text = "---------"
        '
        'btnImprimirErrores
        '
        Me.btnImprimirErrores.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnImprimirErrores.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.btnImprimirErrores.Appearance.Options.UseFont = True
        Me.btnImprimirErrores.Appearance.Options.UseForeColor = True
        Me.btnImprimirErrores.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnImprimirErrores.ImageOptions.Image = CType(resources.GetObject("btnImprimirErrores.ImageOptions.Image"), System.Drawing.Image)
        Me.btnImprimirErrores.Location = New System.Drawing.Point(477, 134)
        Me.btnImprimirErrores.Name = "btnImprimirErrores"
        Me.btnImprimirErrores.Size = New System.Drawing.Size(112, 54)
        Me.btnImprimirErrores.TabIndex = 13
        Me.btnImprimirErrores.Text = "Buscar Errores"
        '
        'btnImprimirPickingDevoluciones
        '
        Me.btnImprimirPickingDevoluciones.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnImprimirPickingDevoluciones.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.btnImprimirPickingDevoluciones.Appearance.Options.UseFont = True
        Me.btnImprimirPickingDevoluciones.Appearance.Options.UseForeColor = True
        Me.btnImprimirPickingDevoluciones.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnImprimirPickingDevoluciones.ImageOptions.Image = CType(resources.GetObject("btnImprimirPickingDevoluciones.ImageOptions.Image"), System.Drawing.Image)
        Me.btnImprimirPickingDevoluciones.Location = New System.Drawing.Point(28, 199)
        Me.btnImprimirPickingDevoluciones.Name = "btnImprimirPickingDevoluciones"
        Me.btnImprimirPickingDevoluciones.Size = New System.Drawing.Size(187, 54)
        Me.btnImprimirPickingDevoluciones.TabIndex = 12
        Me.btnImprimirPickingDevoluciones.Text = "PICKING DEVOLUCIONES"
        '
        'LabelControl31
        '
        Me.LabelControl31.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.LabelControl31.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.LabelControl31.Appearance.Options.UseFont = True
        Me.LabelControl31.Appearance.Options.UseForeColor = True
        Me.LabelControl31.Location = New System.Drawing.Point(26, 395)
        Me.LabelControl31.Name = "LabelControl31"
        Me.LabelControl31.Size = New System.Drawing.Size(113, 13)
        Me.LabelControl31.TabIndex = 11
        Me.LabelControl31.Text = "Impresión Selectiva"
        '
        'LabelControl30
        '
        Me.LabelControl30.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.LabelControl30.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.LabelControl30.Appearance.Options.UseFont = True
        Me.LabelControl30.Appearance.Options.UseForeColor = True
        Me.LabelControl30.Location = New System.Drawing.Point(23, 292)
        Me.LabelControl30.Name = "LabelControl30"
        Me.LabelControl30.Size = New System.Drawing.Size(208, 13)
        Me.LabelControl30.TabIndex = 10
        Me.LabelControl30.Text = "Impresión de TODOS los documentos"
        '
        'btnImprimirSoloTickets
        '
        Me.btnImprimirSoloTickets.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnImprimirSoloTickets.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.btnImprimirSoloTickets.Appearance.Options.UseFont = True
        Me.btnImprimirSoloTickets.Appearance.Options.UseForeColor = True
        Me.btnImprimirSoloTickets.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnImprimirSoloTickets.ImageOptions.Image = CType(resources.GetObject("btnImprimirSoloTickets.ImageOptions.Image"), System.Drawing.Image)
        Me.btnImprimirSoloTickets.Location = New System.Drawing.Point(23, 417)
        Me.btnImprimirSoloTickets.Name = "btnImprimirSoloTickets"
        Me.btnImprimirSoloTickets.Size = New System.Drawing.Size(218, 59)
        Me.btnImprimirSoloTickets.TabIndex = 9
        Me.btnImprimirSoloTickets.Text = "TICKETS (NO CERTIF)"
        '
        'btnImprimirFELTICKETS
        '
        Me.btnImprimirFELTICKETS.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnImprimirFELTICKETS.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.btnImprimirFELTICKETS.Appearance.Options.UseFont = True
        Me.btnImprimirFELTICKETS.Appearance.Options.UseForeColor = True
        Me.btnImprimirFELTICKETS.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnImprimirFELTICKETS.ImageOptions.Image = CType(resources.GetObject("btnImprimirFELTICKETS.ImageOptions.Image"), System.Drawing.Image)
        Me.btnImprimirFELTICKETS.Location = New System.Drawing.Point(297, 311)
        Me.btnImprimirFELTICKETS.Name = "btnImprimirFELTICKETS"
        Me.btnImprimirFELTICKETS.Size = New System.Drawing.Size(227, 56)
        Me.btnImprimirFELTICKETS.TabIndex = 8
        Me.btnImprimirFELTICKETS.Text = "FACTURA FEL (CONTABLE)"
        '
        'btnImprimirFEL
        '
        Me.btnImprimirFEL.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnImprimirFEL.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.btnImprimirFEL.Appearance.Options.UseFont = True
        Me.btnImprimirFEL.Appearance.Options.UseForeColor = True
        Me.btnImprimirFEL.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnImprimirFEL.ImageOptions.Image = CType(resources.GetObject("btnImprimirFEL.ImageOptions.Image"), System.Drawing.Image)
        Me.btnImprimirFEL.Location = New System.Drawing.Point(306, 417)
        Me.btnImprimirFEL.Name = "btnImprimirFEL"
        Me.btnImprimirFEL.Size = New System.Drawing.Size(218, 59)
        Me.btnImprimirFEL.TabIndex = 7
        Me.btnImprimirFEL.Text = "FEL (SOLO CERTIF)"
        '
        'btnCerrarFlyoutImpresion
        '
        Me.btnCerrarFlyoutImpresion.Appearance.ForeColor = System.Drawing.Color.LightSeaGreen
        Me.btnCerrarFlyoutImpresion.Appearance.Options.UseForeColor = True
        Me.btnCerrarFlyoutImpresion.ImageOptions.Image = CType(resources.GetObject("btnCerrarFlyoutImpresion.ImageOptions.Image"), System.Drawing.Image)
        Me.btnCerrarFlyoutImpresion.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter
        Me.btnCerrarFlyoutImpresion.Location = New System.Drawing.Point(8, 22)
        Me.btnCerrarFlyoutImpresion.Name = "btnCerrarFlyoutImpresion"
        Me.btnCerrarFlyoutImpresion.Size = New System.Drawing.Size(58, 36)
        Me.btnCerrarFlyoutImpresion.TabIndex = 6
        '
        'btnImprimirTickets
        '
        Me.btnImprimirTickets.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnImprimirTickets.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.btnImprimirTickets.Appearance.Options.UseFont = True
        Me.btnImprimirTickets.Appearance.Options.UseForeColor = True
        Me.btnImprimirTickets.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnImprimirTickets.ImageOptions.Image = CType(resources.GetObject("btnImprimirTickets.ImageOptions.Image"), System.Drawing.Image)
        Me.btnImprimirTickets.Location = New System.Drawing.Point(23, 311)
        Me.btnImprimirTickets.Name = "btnImprimirTickets"
        Me.btnImprimirTickets.Size = New System.Drawing.Size(227, 56)
        Me.btnImprimirTickets.TabIndex = 5
        Me.btnImprimirTickets.Text = "FORMATO TICKET (ENVIOS)"
        '
        'btnImprimirBoletas
        '
        Me.btnImprimirBoletas.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnImprimirBoletas.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.btnImprimirBoletas.Appearance.Options.UseFont = True
        Me.btnImprimirBoletas.Appearance.Options.UseForeColor = True
        Me.btnImprimirBoletas.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnImprimirBoletas.ImageOptions.Image = CType(resources.GetObject("btnImprimirBoletas.ImageOptions.Image"), System.Drawing.Image)
        Me.btnImprimirBoletas.Location = New System.Drawing.Point(23, 513)
        Me.btnImprimirBoletas.Name = "btnImprimirBoletas"
        Me.btnImprimirBoletas.Size = New System.Drawing.Size(253, 59)
        Me.btnImprimirBoletas.TabIndex = 4
        Me.btnImprimirBoletas.Text = "BOLETAS MEDIA CARTA (ENVIO)"
        '
        'btnImprimirListaFacturas
        '
        Me.btnImprimirListaFacturas.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnImprimirListaFacturas.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.btnImprimirListaFacturas.Appearance.Options.UseFont = True
        Me.btnImprimirListaFacturas.Appearance.Options.UseForeColor = True
        Me.btnImprimirListaFacturas.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnImprimirListaFacturas.ImageOptions.Image = CType(resources.GetObject("btnImprimirListaFacturas.ImageOptions.Image"), System.Drawing.Image)
        Me.btnImprimirListaFacturas.Location = New System.Drawing.Point(232, 134)
        Me.btnImprimirListaFacturas.Name = "btnImprimirListaFacturas"
        Me.btnImprimirListaFacturas.Size = New System.Drawing.Size(187, 54)
        Me.btnImprimirListaFacturas.TabIndex = 3
        Me.btnImprimirListaFacturas.Text = "RESUMEN DE FACTURAS"
        '
        'lbCodEmbarqueSeleccionado
        '
        Me.lbCodEmbarqueSeleccionado.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbCodEmbarqueSeleccionado.Appearance.Options.UseFont = True
        Me.lbCodEmbarqueSeleccionado.Location = New System.Drawing.Point(78, 42)
        Me.lbCodEmbarqueSeleccionado.Name = "lbCodEmbarqueSeleccionado"
        Me.lbCodEmbarqueSeleccionado.Size = New System.Drawing.Size(181, 16)
        Me.lbCodEmbarqueSeleccionado.TabIndex = 2
        Me.lbCodEmbarqueSeleccionado.Text = "00-00-0000-RUTA-A-LUGAR"
        '
        'LabelControl12
        '
        Me.LabelControl12.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.LabelControl12.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.LabelControl12.Appearance.Options.UseFont = True
        Me.LabelControl12.Appearance.Options.UseForeColor = True
        Me.LabelControl12.Location = New System.Drawing.Point(78, 25)
        Me.LabelControl12.Name = "LabelControl12"
        Me.LabelControl12.Size = New System.Drawing.Size(137, 13)
        Me.LabelControl12.TabIndex = 1
        Me.LabelControl12.Text = "Embarque Seleccionado:"
        '
        'btnImprimirPicking
        '
        Me.btnImprimirPicking.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnImprimirPicking.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.btnImprimirPicking.Appearance.Options.UseFont = True
        Me.btnImprimirPicking.Appearance.Options.UseForeColor = True
        Me.btnImprimirPicking.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnImprimirPicking.ImageOptions.Image = CType(resources.GetObject("btnImprimirPicking.ImageOptions.Image"), System.Drawing.Image)
        Me.btnImprimirPicking.Location = New System.Drawing.Point(29, 134)
        Me.btnImprimirPicking.Name = "btnImprimirPicking"
        Me.btnImprimirPicking.Size = New System.Drawing.Size(187, 54)
        Me.btnImprimirPicking.TabIndex = 0
        Me.btnImprimirPicking.Text = "PICKING VENTAS"
        '
        'btnEmbarquesCargarGridEmbarques
        '
        Me.btnEmbarquesCargarGridEmbarques.ImageOptions.Image = CType(resources.GetObject("btnEmbarquesCargarGridEmbarques.ImageOptions.Image"), System.Drawing.Image)
        Me.btnEmbarquesCargarGridEmbarques.Location = New System.Drawing.Point(503, 72)
        Me.btnEmbarquesCargarGridEmbarques.Name = "btnEmbarquesCargarGridEmbarques"
        Me.btnEmbarquesCargarGridEmbarques.Size = New System.Drawing.Size(102, 31)
        Me.btnEmbarquesCargarGridEmbarques.TabIndex = 20
        Me.btnEmbarquesCargarGridEmbarques.Text = "Cargar"
        '
        'btnEmbarques
        '
        Me.btnEmbarques.ImageOptions.Image = Global.Ares.My.Resources.Resources.bt21
        Me.btnEmbarques.Location = New System.Drawing.Point(1035, 57)
        Me.btnEmbarques.Name = "btnEmbarques"
        Me.btnEmbarques.Size = New System.Drawing.Size(154, 67)
        Me.btnEmbarques.TabIndex = 179
        Me.btnEmbarques.Text = "Nuevo Embarque"
        '
        'LabelControl11
        '
        Me.LabelControl11.Location = New System.Drawing.Point(34, 79)
        Me.LabelControl11.Name = "LabelControl11"
        Me.LabelControl11.Size = New System.Drawing.Size(51, 13)
        Me.LabelControl11.TabIndex = 15
        Me.LabelControl11.Text = "Filtrar por:"
        '
        'cmbEmbarquesAnio
        '
        Me.cmbEmbarquesAnio.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbEmbarquesAnio.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbEmbarquesAnio.FormattingEnabled = True
        Me.cmbEmbarquesAnio.Items.AddRange(New Object() {"2017", "2018", "2019", "2020", "2021", "2022", "2023", "2024", "2025", "2026", "2027", "2028", "2029", "2030", "2031", "2032", "2033", "2034", "2035", "2036", "2037", "2038", "2039", "2040", "2041", "2042", "2043", "2044", "2045", "2046", "2047", "2048", "2049", "2050"})
        Me.cmbEmbarquesAnio.Location = New System.Drawing.Point(228, 77)
        Me.cmbEmbarquesAnio.Name = "cmbEmbarquesAnio"
        Me.cmbEmbarquesAnio.Size = New System.Drawing.Size(91, 21)
        Me.cmbEmbarquesAnio.TabIndex = 14
        '
        'cmbEmbarquesMes
        '
        Me.cmbEmbarquesMes.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbEmbarquesMes.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbEmbarquesMes.FormattingEnabled = True
        Me.cmbEmbarquesMes.Location = New System.Drawing.Point(98, 77)
        Me.cmbEmbarquesMes.Name = "cmbEmbarquesMes"
        Me.cmbEmbarquesMes.Size = New System.Drawing.Size(124, 21)
        Me.cmbEmbarquesMes.TabIndex = 13
        '
        'LabelControl10
        '
        Me.LabelControl10.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl10.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.LabelControl10.Appearance.Options.UseFont = True
        Me.LabelControl10.Appearance.Options.UseForeColor = True
        Me.LabelControl10.Location = New System.Drawing.Point(34, 36)
        Me.LabelControl10.Name = "LabelControl10"
        Me.LabelControl10.Size = New System.Drawing.Size(182, 19)
        Me.LabelControl10.TabIndex = 12
        Me.LabelControl10.Text = "Gestion de Embarques"
        '
        'switchCompletosFinalizados
        '
        Me.switchCompletosFinalizados.Location = New System.Drawing.Point(330, 76)
        Me.switchCompletosFinalizados.Name = "switchCompletosFinalizados"
        Me.switchCompletosFinalizados.Properties.OffText = "Pendientes"
        Me.switchCompletosFinalizados.Properties.OnText = "Finalizados"
        Me.switchCompletosFinalizados.Size = New System.Drawing.Size(156, 18)
        Me.switchCompletosFinalizados.TabIndex = 11
        '
        'GroupControl2
        '
        Me.GroupControl2.Controls.Add(Me.GridEmbarques)
        Me.GroupControl2.Location = New System.Drawing.Point(32, 130)
        Me.GroupControl2.Name = "GroupControl2"
        Me.GroupControl2.Size = New System.Drawing.Size(1159, 370)
        Me.GroupControl2.TabIndex = 10
        Me.GroupControl2.Text = "Embarques Disponibles / Doble clic o Enter para Ver Opciones"
        '
        'GridEmbarques
        '
        Me.GridEmbarques.DataSource = Me.TblEmbarquesBindingSource
        Me.GridEmbarques.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GridEmbarques.Location = New System.Drawing.Point(2, 23)
        Me.GridEmbarques.MainView = Me.GridViewEmbarques
        Me.GridEmbarques.Name = "GridEmbarques"
        Me.GridEmbarques.Size = New System.Drawing.Size(1155, 345)
        Me.GridEmbarques.TabIndex = 0
        Me.GridEmbarques.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridViewEmbarques, Me.GridView1})
        '
        'TblEmbarquesBindingSource
        '
        Me.TblEmbarquesBindingSource.DataMember = "tblEmbarques"
        Me.TblEmbarquesBindingSource.DataSource = Me.DataSet1
        '
        'GridViewEmbarques
        '
        Me.GridViewEmbarques.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.colCODEMBARQUE, Me.colDESCRIPCION, Me.colCODREPARTIDOR, Me.colNOMEMPLEADO, Me.GridColumn1, Me.colTOTALVENTA, Me.colAUX_REPARTIDOR})
        Me.GridViewEmbarques.GridControl = Me.GridEmbarques
        Me.GridViewEmbarques.Name = "GridViewEmbarques"
        Me.GridViewEmbarques.OptionsBehavior.Editable = False
        Me.GridViewEmbarques.OptionsView.ShowAutoFilterRow = True
        '
        'colCODEMBARQUE
        '
        Me.colCODEMBARQUE.Caption = "EMBARQUE"
        Me.colCODEMBARQUE.FieldName = "CODEMBARQUE"
        Me.colCODEMBARQUE.Name = "colCODEMBARQUE"
        Me.colCODEMBARQUE.Visible = True
        Me.colCODEMBARQUE.VisibleIndex = 0
        Me.colCODEMBARQUE.Width = 163
        '
        'colDESCRIPCION
        '
        Me.colDESCRIPCION.FieldName = "DESCRIPCION"
        Me.colDESCRIPCION.Name = "colDESCRIPCION"
        Me.colDESCRIPCION.Visible = True
        Me.colDESCRIPCION.VisibleIndex = 1
        Me.colDESCRIPCION.Width = 396
        '
        'colCODREPARTIDOR
        '
        Me.colCODREPARTIDOR.FieldName = "CODREPARTIDOR"
        Me.colCODREPARTIDOR.Name = "colCODREPARTIDOR"
        '
        'colNOMEMPLEADO
        '
        Me.colNOMEMPLEADO.Caption = "REPARTIDOR"
        Me.colNOMEMPLEADO.FieldName = "NOMEMPLEADO"
        Me.colNOMEMPLEADO.Name = "colNOMEMPLEADO"
        Me.colNOMEMPLEADO.Visible = True
        Me.colNOMEMPLEADO.VisibleIndex = 2
        Me.colNOMEMPLEADO.Width = 227
        '
        'GridColumn1
        '
        Me.GridColumn1.FieldName = "FECHA"
        Me.GridColumn1.Name = "GridColumn1"
        Me.GridColumn1.Visible = True
        Me.GridColumn1.VisibleIndex = 3
        Me.GridColumn1.Width = 99
        '
        'colTOTALVENTA
        '
        Me.colTOTALVENTA.Caption = "IMPORTE"
        Me.colTOTALVENTA.FieldName = "TOTALVENTA"
        Me.colTOTALVENTA.Name = "colTOTALVENTA"
        Me.colTOTALVENTA.Visible = True
        Me.colTOTALVENTA.VisibleIndex = 4
        Me.colTOTALVENTA.Width = 100
        '
        'colAUX_REPARTIDOR
        '
        Me.colAUX_REPARTIDOR.Caption = "AUXILIAR REPARTO"
        Me.colAUX_REPARTIDOR.FieldName = "AUX_REPARTIDOR"
        Me.colAUX_REPARTIDOR.Name = "colAUX_REPARTIDOR"
        Me.colAUX_REPARTIDOR.Visible = True
        Me.colAUX_REPARTIDOR.VisibleIndex = 5
        '
        'GridView1
        '
        Me.GridView1.GridControl = Me.GridEmbarques
        Me.GridView1.Name = "GridView1"
        '
        'tabPageReportes
        '
        Me.tabPageReportes.Controls.Add(Me.gridRptDevoluciones)
        Me.tabPageReportes.Controls.Add(Me.btnReporteDevoluciones)
        Me.tabPageReportes.Controls.Add(Me.gridExportProductosBajaRotacion)
        Me.tabPageReportes.Controls.Add(Me.btnReporteBajarRotacion)
        Me.tabPageReportes.Controls.Add(Me.btnReporteCambiosPreview)
        Me.tabPageReportes.Controls.Add(Me.gridInventarioExports)
        Me.tabPageReportes.Controls.Add(Me.btnRepMarca)
        Me.tabPageReportes.Controls.Add(Me.btnReporteGeneralProveedor)
        Me.tabPageReportes.Controls.Add(Me.cmbReporteProveedor)
        Me.tabPageReportes.Controls.Add(Me.LabelControl33)
        Me.tabPageReportes.Controls.Add(Me.gridRptCambiosProducto)
        Me.tabPageReportes.Controls.Add(Me.btnReportesSubirDatos)
        Me.tabPageReportes.Controls.Add(Me.LabelControl21)
        Me.tabPageReportes.Controls.Add(Me.btnReporteCambios)
        Me.tabPageReportes.Controls.Add(Me.LabelControl22)
        Me.tabPageReportes.Controls.Add(Me.txtRepCambioFechaInicial)
        Me.tabPageReportes.Controls.Add(Me.LabelControl23)
        Me.tabPageReportes.Controls.Add(Me.txtRepCambioFechaFinal)
        Me.tabPageReportes.Controls.Add(Me.LabelControl20)
        Me.tabPageReportes.Controls.Add(Me.cmdInventariosImprimirEXCEL)
        Me.tabPageReportes.Controls.Add(Me.LabelControl19)
        Me.tabPageReportes.Controls.Add(Me.LabelControl18)
        Me.tabPageReportes.Controls.Add(Me.btnReporteGeneral)
        Me.tabPageReportes.Controls.Add(Me.btnExportPedidosVendedor)
        Me.tabPageReportes.Controls.Add(Me.LabelControl171)
        Me.tabPageReportes.Controls.Add(Me.btnRptPedidosVendedor)
        Me.tabPageReportes.Controls.Add(Me.txtReportesFechaInicial)
        Me.tabPageReportes.Controls.Add(Me.LabelControl15)
        Me.tabPageReportes.Controls.Add(Me.LabelControl172)
        Me.tabPageReportes.Controls.Add(Me.LabelControl14)
        Me.tabPageReportes.Controls.Add(Me.txtReportesFechaFinal)
        Me.tabPageReportes.Controls.Add(Me.txtFRptFinal)
        Me.tabPageReportes.Controls.Add(Me.txtFRptInicial)
        Me.tabPageReportes.Controls.Add(Me.GroupControl4)
        Me.tabPageReportes.Controls.Add(Me.LabelControl13)
        Me.tabPageReportes.Name = "tabPageReportes"
        Me.tabPageReportes.Size = New System.Drawing.Size(1262, 552)
        Me.tabPageReportes.Text = "Reportes Diarios"
        '
        'gridRptDevoluciones
        '
        Me.gridRptDevoluciones.Location = New System.Drawing.Point(43, 410)
        Me.gridRptDevoluciones.MainView = Me.GridView8
        Me.gridRptDevoluciones.MenuManager = Me.BarManager1
        Me.gridRptDevoluciones.Name = "gridRptDevoluciones"
        Me.gridRptDevoluciones.Size = New System.Drawing.Size(1190, 42)
        Me.gridRptDevoluciones.TabIndex = 787
        Me.gridRptDevoluciones.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridView8})
        Me.gridRptDevoluciones.Visible = False
        '
        'GridView8
        '
        Me.GridView8.GridControl = Me.gridRptDevoluciones
        Me.GridView8.Name = "GridView8"
        '
        'BarManager1
        '
        Me.BarManager1.DockControls.Add(Me.barDockControlTop)
        Me.BarManager1.DockControls.Add(Me.barDockControlBottom)
        Me.BarManager1.DockControls.Add(Me.barDockControlLeft)
        Me.BarManager1.DockControls.Add(Me.barDockControlRight)
        Me.BarManager1.Form = Me
        Me.BarManager1.Items.AddRange(New DevExpress.XtraBars.BarItem() {Me.btnRadMenEmbarquesEditar, Me.btnRadMenEmbarquesFinalizar, Me.btnRadMenEmbarquesEliminar, Me.btnRadMenEmbarquesDocumentos, Me.BarButtonItem1, Me.BarButtonItem2, Me.BarButtonItem3, Me.btnRadMenEmbarquesHabilitar, Me.btnRadMenEmbarquesCreditos, Me.BarButtonItem4, Me.BarButtonItem5})
        Me.BarManager1.MaxItemId = 11
        '
        'barDockControlTop
        '
        Me.barDockControlTop.CausesValidation = False
        Me.barDockControlTop.Dock = System.Windows.Forms.DockStyle.Top
        Me.barDockControlTop.Location = New System.Drawing.Point(0, 0)
        Me.barDockControlTop.Manager = Me.BarManager1
        Me.barDockControlTop.Size = New System.Drawing.Size(1280, 0)
        '
        'barDockControlBottom
        '
        Me.barDockControlBottom.CausesValidation = False
        Me.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.barDockControlBottom.Location = New System.Drawing.Point(0, 687)
        Me.barDockControlBottom.Manager = Me.BarManager1
        Me.barDockControlBottom.Size = New System.Drawing.Size(1280, 0)
        '
        'barDockControlLeft
        '
        Me.barDockControlLeft.CausesValidation = False
        Me.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left
        Me.barDockControlLeft.Location = New System.Drawing.Point(0, 0)
        Me.barDockControlLeft.Manager = Me.BarManager1
        Me.barDockControlLeft.Size = New System.Drawing.Size(0, 687)
        '
        'barDockControlRight
        '
        Me.barDockControlRight.CausesValidation = False
        Me.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right
        Me.barDockControlRight.Location = New System.Drawing.Point(1280, 0)
        Me.barDockControlRight.Manager = Me.BarManager1
        Me.barDockControlRight.Size = New System.Drawing.Size(0, 687)
        '
        'btnRadMenEmbarquesEditar
        '
        Me.btnRadMenEmbarquesEditar.Caption = "Editar"
        Me.btnRadMenEmbarquesEditar.CloseRadialMenuOnItemClick = True
        Me.btnRadMenEmbarquesEditar.Id = 0
        Me.btnRadMenEmbarquesEditar.ImageOptions.Image = CType(resources.GetObject("btnRadMenEmbarquesEditar.ImageOptions.Image"), System.Drawing.Image)
        Me.btnRadMenEmbarquesEditar.Name = "btnRadMenEmbarquesEditar"
        '
        'btnRadMenEmbarquesFinalizar
        '
        Me.btnRadMenEmbarquesFinalizar.Caption = "Finalizar"
        Me.btnRadMenEmbarquesFinalizar.CloseRadialMenuOnItemClick = True
        Me.btnRadMenEmbarquesFinalizar.Id = 1
        Me.btnRadMenEmbarquesFinalizar.ImageOptions.Image = CType(resources.GetObject("btnRadMenEmbarquesFinalizar.ImageOptions.Image"), System.Drawing.Image)
        Me.btnRadMenEmbarquesFinalizar.Name = "btnRadMenEmbarquesFinalizar"
        '
        'btnRadMenEmbarquesEliminar
        '
        Me.btnRadMenEmbarquesEliminar.Caption = "Eliminar"
        Me.btnRadMenEmbarquesEliminar.CloseRadialMenuOnItemClick = True
        Me.btnRadMenEmbarquesEliminar.Id = 2
        Me.btnRadMenEmbarquesEliminar.ImageOptions.Image = CType(resources.GetObject("btnRadMenEmbarquesEliminar.ImageOptions.Image"), System.Drawing.Image)
        Me.btnRadMenEmbarquesEliminar.Name = "btnRadMenEmbarquesEliminar"
        '
        'btnRadMenEmbarquesDocumentos
        '
        Me.btnRadMenEmbarquesDocumentos.Caption = "Impresión de Documentos"
        Me.btnRadMenEmbarquesDocumentos.CloseRadialMenuOnItemClick = True
        Me.btnRadMenEmbarquesDocumentos.Id = 3
        Me.btnRadMenEmbarquesDocumentos.ImageOptions.Image = CType(resources.GetObject("btnRadMenEmbarquesDocumentos.ImageOptions.Image"), System.Drawing.Image)
        Me.btnRadMenEmbarquesDocumentos.Name = "btnRadMenEmbarquesDocumentos"
        '
        'BarButtonItem1
        '
        Me.BarButtonItem1.Caption = "Certificar Normal"
        Me.BarButtonItem1.CloseRadialMenuOnItemClick = True
        Me.BarButtonItem1.Id = 4
        Me.BarButtonItem1.ImageOptions.Image = CType(resources.GetObject("BarButtonItem1.ImageOptions.Image"), System.Drawing.Image)
        Me.BarButtonItem1.Name = "BarButtonItem1"
        Me.BarButtonItem1.Tag = "CERTIFICAR"
        '
        'BarButtonItem2
        '
        Me.BarButtonItem2.Caption = "Anular"
        Me.BarButtonItem2.CloseRadialMenuOnItemClick = True
        Me.BarButtonItem2.Id = 5
        Me.BarButtonItem2.ImageOptions.Image = CType(resources.GetObject("BarButtonItem2.ImageOptions.Image"), System.Drawing.Image)
        Me.BarButtonItem2.Name = "BarButtonItem2"
        Me.BarButtonItem2.Tag = "ANULAR"
        '
        'BarButtonItem3
        '
        Me.BarButtonItem3.Caption = "Ver Online"
        Me.BarButtonItem3.CloseRadialMenuOnItemClick = True
        Me.BarButtonItem3.Id = 6
        Me.BarButtonItem3.ImageOptions.Image = CType(resources.GetObject("BarButtonItem3.ImageOptions.Image"), System.Drawing.Image)
        Me.BarButtonItem3.Name = "BarButtonItem3"
        Me.BarButtonItem3.Tag = "VER"
        '
        'btnRadMenEmbarquesHabilitar
        '
        Me.btnRadMenEmbarquesHabilitar.Caption = "Volver Habilitar"
        Me.btnRadMenEmbarquesHabilitar.CloseRadialMenuOnItemClick = True
        Me.btnRadMenEmbarquesHabilitar.Id = 7
        Me.btnRadMenEmbarquesHabilitar.ImageOptions.Image = CType(resources.GetObject("btnRadMenEmbarquesHabilitar.ImageOptions.Image"), System.Drawing.Image)
        Me.btnRadMenEmbarquesHabilitar.Name = "btnRadMenEmbarquesHabilitar"
        '
        'btnRadMenEmbarquesCreditos
        '
        Me.btnRadMenEmbarquesCreditos.Caption = "Ver Créditos"
        Me.btnRadMenEmbarquesCreditos.CloseRadialMenuOnItemClick = True
        Me.btnRadMenEmbarquesCreditos.Id = 8
        Me.btnRadMenEmbarquesCreditos.ImageOptions.Image = CType(resources.GetObject("btnRadMenEmbarquesCreditos.ImageOptions.Image"), System.Drawing.Image)
        Me.btnRadMenEmbarquesCreditos.Name = "btnRadMenEmbarquesCreditos"
        '
        'BarButtonItem4
        '
        Me.BarButtonItem4.Caption = "Certificar Cambiaria"
        Me.BarButtonItem4.CloseRadialMenuOnItemClick = True
        Me.BarButtonItem4.Id = 9
        Me.BarButtonItem4.ImageOptions.Image = CType(resources.GetObject("BarButtonItem4.ImageOptions.Image"), System.Drawing.Image)
        Me.BarButtonItem4.Name = "BarButtonItem4"
        Me.BarButtonItem4.Tag = "CERTIFICAR_CAMBIARIA"
        '
        'BarButtonItem5
        '
        Me.BarButtonItem5.Caption = "Exportar PDF"
        Me.BarButtonItem5.CloseRadialMenuOnItemClick = True
        Me.BarButtonItem5.Id = 10
        Me.BarButtonItem5.ImageOptions.Image = CType(resources.GetObject("BarButtonItem5.ImageOptions.Image"), System.Drawing.Image)
        Me.BarButtonItem5.Name = "BarButtonItem5"
        Me.BarButtonItem5.Tag = "EXPORTAR_PDF"
        '
        'btnReporteDevoluciones
        '
        Me.btnReporteDevoluciones.Appearance.BackColor = System.Drawing.Color.DarkTurquoise
        Me.btnReporteDevoluciones.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnReporteDevoluciones.Appearance.ForeColor = System.Drawing.Color.Black
        Me.btnReporteDevoluciones.Appearance.Options.UseBackColor = True
        Me.btnReporteDevoluciones.Appearance.Options.UseFont = True
        Me.btnReporteDevoluciones.Appearance.Options.UseForeColor = True
        Me.btnReporteDevoluciones.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnReporteDevoluciones.ImageOptions.Image = CType(resources.GetObject("btnReporteDevoluciones.ImageOptions.Image"), System.Drawing.Image)
        Me.btnReporteDevoluciones.Location = New System.Drawing.Point(823, 186)
        Me.btnReporteDevoluciones.Name = "btnReporteDevoluciones"
        Me.btnReporteDevoluciones.Size = New System.Drawing.Size(188, 40)
        Me.btnReporteDevoluciones.TabIndex = 786
        Me.btnReporteDevoluciones.Text = "Devoluciones por Fechas"
        '
        'gridExportProductosBajaRotacion
        '
        Me.gridExportProductosBajaRotacion.Location = New System.Drawing.Point(22, 464)
        Me.gridExportProductosBajaRotacion.MainView = Me.GridView7
        Me.gridExportProductosBajaRotacion.MenuManager = Me.BarManager1
        Me.gridExportProductosBajaRotacion.Name = "gridExportProductosBajaRotacion"
        Me.gridExportProductosBajaRotacion.Size = New System.Drawing.Size(1413, 200)
        Me.gridExportProductosBajaRotacion.TabIndex = 785
        Me.gridExportProductosBajaRotacion.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridView7})
        Me.gridExportProductosBajaRotacion.Visible = False
        '
        'GridView7
        '
        Me.GridView7.GridControl = Me.gridExportProductosBajaRotacion
        Me.GridView7.Name = "GridView7"
        '
        'btnReporteBajarRotacion
        '
        Me.btnReporteBajarRotacion.Appearance.BackColor = System.Drawing.Color.DarkTurquoise
        Me.btnReporteBajarRotacion.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnReporteBajarRotacion.Appearance.ForeColor = System.Drawing.Color.Black
        Me.btnReporteBajarRotacion.Appearance.Options.UseBackColor = True
        Me.btnReporteBajarRotacion.Appearance.Options.UseFont = True
        Me.btnReporteBajarRotacion.Appearance.Options.UseForeColor = True
        Me.btnReporteBajarRotacion.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnReporteBajarRotacion.ImageOptions.Image = CType(resources.GetObject("btnReporteBajarRotacion.ImageOptions.Image"), System.Drawing.Image)
        Me.btnReporteBajarRotacion.Location = New System.Drawing.Point(1020, 131)
        Me.btnReporteBajarRotacion.Name = "btnReporteBajarRotacion"
        Me.btnReporteBajarRotacion.Size = New System.Drawing.Size(192, 40)
        Me.btnReporteBajarRotacion.TabIndex = 784
        Me.btnReporteBajarRotacion.Text = "Productos baja Rotación"
        '
        'btnReporteCambiosPreview
        '
        Me.btnReporteCambiosPreview.Appearance.BackColor = System.Drawing.Color.DarkTurquoise
        Me.btnReporteCambiosPreview.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnReporteCambiosPreview.Appearance.ForeColor = System.Drawing.Color.Black
        Me.btnReporteCambiosPreview.Appearance.Options.UseBackColor = True
        Me.btnReporteCambiosPreview.Appearance.Options.UseFont = True
        Me.btnReporteCambiosPreview.Appearance.Options.UseForeColor = True
        Me.btnReporteCambiosPreview.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnReporteCambiosPreview.ImageOptions.Image = CType(resources.GetObject("btnReporteCambiosPreview.ImageOptions.Image"), System.Drawing.Image)
        Me.btnReporteCambiosPreview.Location = New System.Drawing.Point(813, 352)
        Me.btnReporteCambiosPreview.Name = "btnReporteCambiosPreview"
        Me.btnReporteCambiosPreview.Size = New System.Drawing.Size(115, 46)
        Me.btnReporteCambiosPreview.TabIndex = 783
        Me.btnReporteCambiosPreview.Text = "Imprimir"
        '
        'gridInventarioExports
        '
        Me.gridInventarioExports.DataSource = Me.TblInventarioExportBindingSource
        Me.gridInventarioExports.Location = New System.Drawing.Point(160, 453)
        Me.gridInventarioExports.MainView = Me.GridView6
        Me.gridInventarioExports.MenuManager = Me.BarManager1
        Me.gridInventarioExports.Name = "gridInventarioExports"
        Me.gridInventarioExports.Size = New System.Drawing.Size(1073, 179)
        Me.gridInventarioExports.TabIndex = 782
        Me.gridInventarioExports.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridView6})
        Me.gridInventarioExports.Visible = False
        '
        'TblInventarioExportBindingSource
        '
        Me.TblInventarioExportBindingSource.DataMember = "tblInventarioExport"
        Me.TblInventarioExportBindingSource.DataSource = Me.DataSetInventarios
        '
        'DataSetInventarios
        '
        Me.DataSetInventarios.DataSetName = "DataSetInventarios"
        Me.DataSetInventarios.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'GridView6
        '
        Me.GridView6.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.colEMPRESA, Me.colCODPROD1, Me.colCODIGOALTERNO, Me.colDESPROD1, Me.colUXC1, Me.colEXISTENCIA, Me.colFARDOS, Me.colCOSTO, Me.colTOTALCOSTO1, Me.colDESMARCA})
        Me.GridView6.GridControl = Me.gridInventarioExports
        Me.GridView6.Name = "GridView6"
        Me.GridView6.OptionsView.ShowFooter = True
        '
        'colEMPRESA
        '
        Me.colEMPRESA.FieldName = "EMPRESA"
        Me.colEMPRESA.Name = "colEMPRESA"
        Me.colEMPRESA.Visible = True
        Me.colEMPRESA.VisibleIndex = 0
        '
        'colCODPROD1
        '
        Me.colCODPROD1.FieldName = "CODPROD"
        Me.colCODPROD1.Name = "colCODPROD1"
        Me.colCODPROD1.Visible = True
        Me.colCODPROD1.VisibleIndex = 1
        '
        'colCODIGOALTERNO
        '
        Me.colCODIGOALTERNO.FieldName = "CODIGOALTERNO"
        Me.colCODIGOALTERNO.Name = "colCODIGOALTERNO"
        Me.colCODIGOALTERNO.Visible = True
        Me.colCODIGOALTERNO.VisibleIndex = 2
        '
        'colDESPROD1
        '
        Me.colDESPROD1.FieldName = "DESPROD"
        Me.colDESPROD1.Name = "colDESPROD1"
        Me.colDESPROD1.Visible = True
        Me.colDESPROD1.VisibleIndex = 3
        '
        'colUXC1
        '
        Me.colUXC1.FieldName = "UXC"
        Me.colUXC1.Name = "colUXC1"
        Me.colUXC1.Visible = True
        Me.colUXC1.VisibleIndex = 4
        '
        'colEXISTENCIA
        '
        Me.colEXISTENCIA.FieldName = "EXISTENCIA"
        Me.colEXISTENCIA.Name = "colEXISTENCIA"
        Me.colEXISTENCIA.Visible = True
        Me.colEXISTENCIA.VisibleIndex = 5
        '
        'colFARDOS
        '
        Me.colFARDOS.FieldName = "FARDOS"
        Me.colFARDOS.Name = "colFARDOS"
        Me.colFARDOS.Visible = True
        Me.colFARDOS.VisibleIndex = 6
        '
        'colCOSTO
        '
        Me.colCOSTO.FieldName = "COSTO"
        Me.colCOSTO.Name = "colCOSTO"
        Me.colCOSTO.Visible = True
        Me.colCOSTO.VisibleIndex = 7
        '
        'colTOTALCOSTO1
        '
        Me.colTOTALCOSTO1.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.colTOTALCOSTO1.FieldName = "TOTALCOSTO"
        Me.colTOTALCOSTO1.Name = "colTOTALCOSTO1"
        Me.colTOTALCOSTO1.Summary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "TOTALCOSTO", "{0:0.##}")})
        Me.colTOTALCOSTO1.Visible = True
        Me.colTOTALCOSTO1.VisibleIndex = 8
        '
        'colDESMARCA
        '
        Me.colDESMARCA.FieldName = "DESMARCA"
        Me.colDESMARCA.Name = "colDESMARCA"
        Me.colDESMARCA.Visible = True
        Me.colDESMARCA.VisibleIndex = 9
        '
        'btnRepMarca
        '
        Me.btnRepMarca.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btnRepMarca.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRepMarca.Appearance.ForeColor = System.Drawing.Color.Black
        Me.btnRepMarca.Appearance.Options.UseBackColor = True
        Me.btnRepMarca.Appearance.Options.UseFont = True
        Me.btnRepMarca.Appearance.Options.UseForeColor = True
        Me.btnRepMarca.AppearanceHovered.BackColor = System.Drawing.Color.AliceBlue
        Me.btnRepMarca.AppearanceHovered.Options.UseBackColor = True
        Me.btnRepMarca.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnRepMarca.ImageOptions.Image = CType(resources.GetObject("btnRepMarca.ImageOptions.Image"), System.Drawing.Image)
        Me.btnRepMarca.Location = New System.Drawing.Point(813, 256)
        Me.btnRepMarca.Name = "btnRepMarca"
        Me.btnRepMarca.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.[False]
        Me.btnRepMarca.Size = New System.Drawing.Size(188, 36)
        Me.btnRepMarca.TabIndex = 781
        Me.btnRepMarca.Text = "para Proveedor/Marca"
        '
        'btnReporteGeneralProveedor
        '
        Me.btnReporteGeneralProveedor.Appearance.BackColor = System.Drawing.Color.DarkTurquoise
        Me.btnReporteGeneralProveedor.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnReporteGeneralProveedor.Appearance.ForeColor = System.Drawing.Color.Black
        Me.btnReporteGeneralProveedor.Appearance.Options.UseBackColor = True
        Me.btnReporteGeneralProveedor.Appearance.Options.UseFont = True
        Me.btnReporteGeneralProveedor.Appearance.Options.UseForeColor = True
        Me.btnReporteGeneralProveedor.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnReporteGeneralProveedor.ImageOptions.Image = CType(resources.GetObject("btnReporteGeneralProveedor.ImageOptions.Image"), System.Drawing.Image)
        Me.btnReporteGeneralProveedor.Location = New System.Drawing.Point(823, 131)
        Me.btnReporteGeneralProveedor.Name = "btnReporteGeneralProveedor"
        Me.btnReporteGeneralProveedor.Size = New System.Drawing.Size(188, 40)
        Me.btnReporteGeneralProveedor.TabIndex = 780
        Me.btnReporteGeneralProveedor.Text = "para Proveedor/Marca"
        '
        'cmbReporteProveedor
        '
        Me.cmbReporteProveedor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbReporteProveedor.FormattingEnabled = True
        Me.cmbReporteProveedor.Location = New System.Drawing.Point(459, 68)
        Me.cmbReporteProveedor.Name = "cmbReporteProveedor"
        Me.cmbReporteProveedor.Size = New System.Drawing.Size(329, 21)
        Me.cmbReporteProveedor.TabIndex = 779
        '
        'LabelControl33
        '
        Me.LabelControl33.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl33.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.LabelControl33.Appearance.Options.UseFont = True
        Me.LabelControl33.Appearance.Options.UseForeColor = True
        Me.LabelControl33.Location = New System.Drawing.Point(452, 43)
        Me.LabelControl33.Name = "LabelControl33"
        Me.LabelControl33.Size = New System.Drawing.Size(360, 19)
        Me.LabelControl33.TabIndex = 778
        Me.LabelControl33.Text = "Proveedor/Marca para Reporte o Inventario"
        '
        'gridRptCambiosProducto
        '
        Me.gridRptCambiosProducto.Location = New System.Drawing.Point(11, 458)
        Me.gridRptCambiosProducto.MainView = Me.GridView4
        Me.gridRptCambiosProducto.MenuManager = Me.BarManager1
        Me.gridRptCambiosProducto.Name = "gridRptCambiosProducto"
        Me.gridRptCambiosProducto.Size = New System.Drawing.Size(981, 217)
        Me.gridRptCambiosProducto.TabIndex = 777
        Me.gridRptCambiosProducto.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridView4})
        Me.gridRptCambiosProducto.Visible = False
        '
        'GridView4
        '
        Me.GridView4.GridControl = Me.gridRptCambiosProducto
        Me.GridView4.Name = "GridView4"
        '
        'btnReportesSubirDatos
        '
        Me.btnReportesSubirDatos.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnReportesSubirDatos.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnReportesSubirDatos.Appearance.ForeColor = System.Drawing.Color.Black
        Me.btnReportesSubirDatos.Appearance.Options.UseBackColor = True
        Me.btnReportesSubirDatos.Appearance.Options.UseFont = True
        Me.btnReportesSubirDatos.Appearance.Options.UseForeColor = True
        Me.btnReportesSubirDatos.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnReportesSubirDatos.ImageOptions.Image = CType(resources.GetObject("btnReportesSubirDatos.ImageOptions.Image"), System.Drawing.Image)
        Me.btnReportesSubirDatos.Location = New System.Drawing.Point(684, 186)
        Me.btnReportesSubirDatos.Name = "btnReportesSubirDatos"
        Me.btnReportesSubirDatos.Size = New System.Drawing.Size(115, 40)
        Me.btnReportesSubirDatos.TabIndex = 776
        Me.btnReportesSubirDatos.Text = "Subir datos"
        '
        'LabelControl21
        '
        Me.LabelControl21.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl21.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.LabelControl21.Appearance.Options.UseFont = True
        Me.LabelControl21.Appearance.Options.UseForeColor = True
        Me.LabelControl21.Location = New System.Drawing.Point(452, 319)
        Me.LabelControl21.Name = "LabelControl21"
        Me.LabelControl21.Size = New System.Drawing.Size(362, 19)
        Me.LabelControl21.TabIndex = 775
        Me.LabelControl21.Text = "Reporte de Pedidos con Cambio de Producto"
        '
        'btnReporteCambios
        '
        Me.btnReporteCambios.Appearance.BackColor = System.Drawing.Color.DarkTurquoise
        Me.btnReporteCambios.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnReporteCambios.Appearance.ForeColor = System.Drawing.Color.Black
        Me.btnReporteCambios.Appearance.Options.UseBackColor = True
        Me.btnReporteCambios.Appearance.Options.UseFont = True
        Me.btnReporteCambios.Appearance.Options.UseForeColor = True
        Me.btnReporteCambios.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnReporteCambios.ImageOptions.Image = CType(resources.GetObject("btnReporteCambios.ImageOptions.Image"), System.Drawing.Image)
        Me.btnReporteCambios.Location = New System.Drawing.Point(684, 352)
        Me.btnReporteCambios.Name = "btnReporteCambios"
        Me.btnReporteCambios.Size = New System.Drawing.Size(115, 46)
        Me.btnReporteCambios.TabIndex = 774
        Me.btnReporteCambios.Text = "Generar"
        '
        'LabelControl22
        '
        Me.LabelControl22.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl22.Appearance.Options.UseFont = True
        Me.LabelControl22.Location = New System.Drawing.Point(459, 352)
        Me.LabelControl22.Name = "LabelControl22"
        Me.LabelControl22.Size = New System.Drawing.Size(76, 16)
        Me.LabelControl22.TabIndex = 770
        Me.LabelControl22.Text = "Fecha Inicial:"
        '
        'txtRepCambioFechaInicial
        '
        Me.txtRepCambioFechaInicial.EditValue = Nothing
        Me.txtRepCambioFechaInicial.Location = New System.Drawing.Point(551, 349)
        Me.txtRepCambioFechaInicial.Name = "txtRepCambioFechaInicial"
        Me.txtRepCambioFechaInicial.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRepCambioFechaInicial.Properties.Appearance.Options.UseFont = True
        Me.txtRepCambioFechaInicial.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.txtRepCambioFechaInicial.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.txtRepCambioFechaInicial.Size = New System.Drawing.Size(114, 22)
        Me.txtRepCambioFechaInicial.TabIndex = 772
        '
        'LabelControl23
        '
        Me.LabelControl23.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl23.Appearance.Options.UseFont = True
        Me.LabelControl23.Location = New System.Drawing.Point(459, 380)
        Me.LabelControl23.Name = "LabelControl23"
        Me.LabelControl23.Size = New System.Drawing.Size(70, 16)
        Me.LabelControl23.TabIndex = 771
        Me.LabelControl23.Text = "Fecha Final:"
        '
        'txtRepCambioFechaFinal
        '
        Me.txtRepCambioFechaFinal.EditValue = Nothing
        Me.txtRepCambioFechaFinal.Location = New System.Drawing.Point(551, 377)
        Me.txtRepCambioFechaFinal.Name = "txtRepCambioFechaFinal"
        Me.txtRepCambioFechaFinal.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRepCambioFechaFinal.Properties.Appearance.Options.UseFont = True
        Me.txtRepCambioFechaFinal.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.txtRepCambioFechaFinal.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.txtRepCambioFechaFinal.Size = New System.Drawing.Size(114, 22)
        Me.txtRepCambioFechaFinal.TabIndex = 773
        '
        'LabelControl20
        '
        Me.LabelControl20.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl20.Appearance.Options.UseFont = True
        Me.LabelControl20.Location = New System.Drawing.Point(463, 266)
        Me.LabelControl20.Name = "LabelControl20"
        Me.LabelControl20.Size = New System.Drawing.Size(202, 16)
        Me.LabelControl20.TabIndex = 769
        Me.LabelControl20.Text = "Generar inventario general a excel:"
        '
        'cmdInventariosImprimirEXCEL
        '
        Me.cmdInventariosImprimirEXCEL.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.cmdInventariosImprimirEXCEL.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdInventariosImprimirEXCEL.Appearance.ForeColor = System.Drawing.Color.Black
        Me.cmdInventariosImprimirEXCEL.Appearance.Options.UseBackColor = True
        Me.cmdInventariosImprimirEXCEL.Appearance.Options.UseFont = True
        Me.cmdInventariosImprimirEXCEL.Appearance.Options.UseForeColor = True
        Me.cmdInventariosImprimirEXCEL.AppearanceHovered.BackColor = System.Drawing.Color.AliceBlue
        Me.cmdInventariosImprimirEXCEL.AppearanceHovered.Options.UseBackColor = True
        Me.cmdInventariosImprimirEXCEL.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cmdInventariosImprimirEXCEL.ImageOptions.Image = CType(resources.GetObject("cmdInventariosImprimirEXCEL.ImageOptions.Image"), System.Drawing.Image)
        Me.cmdInventariosImprimirEXCEL.Location = New System.Drawing.Point(684, 256)
        Me.cmdInventariosImprimirEXCEL.Name = "cmdInventariosImprimirEXCEL"
        Me.cmdInventariosImprimirEXCEL.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.[False]
        Me.cmdInventariosImprimirEXCEL.Size = New System.Drawing.Size(98, 36)
        Me.cmdInventariosImprimirEXCEL.TabIndex = 768
        Me.cmdInventariosImprimirEXCEL.Text = "Generar"
        '
        'LabelControl19
        '
        Me.LabelControl19.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl19.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.LabelControl19.Appearance.Options.UseFont = True
        Me.LabelControl19.Appearance.Options.UseForeColor = True
        Me.LabelControl19.Location = New System.Drawing.Point(452, 230)
        Me.LabelControl19.Name = "LabelControl19"
        Me.LabelControl19.Size = New System.Drawing.Size(154, 19)
        Me.LabelControl19.TabIndex = 257
        Me.LabelControl19.Text = "Inventario General"
        '
        'LabelControl18
        '
        Me.LabelControl18.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl18.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.LabelControl18.Appearance.Options.UseFont = True
        Me.LabelControl18.Appearance.Options.UseForeColor = True
        Me.LabelControl18.Location = New System.Drawing.Point(452, 102)
        Me.LabelControl18.Name = "LabelControl18"
        Me.LabelControl18.Size = New System.Drawing.Size(337, 19)
        Me.LabelControl18.TabIndex = 256
        Me.LabelControl18.Text = "Reporte General de Ventas/Devoluciones"
        '
        'btnReporteGeneral
        '
        Me.btnReporteGeneral.Appearance.BackColor = System.Drawing.Color.DarkTurquoise
        Me.btnReporteGeneral.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnReporteGeneral.Appearance.ForeColor = System.Drawing.Color.Black
        Me.btnReporteGeneral.Appearance.Options.UseBackColor = True
        Me.btnReporteGeneral.Appearance.Options.UseFont = True
        Me.btnReporteGeneral.Appearance.Options.UseForeColor = True
        Me.btnReporteGeneral.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnReporteGeneral.ImageOptions.Image = CType(resources.GetObject("btnReporteGeneral.ImageOptions.Image"), System.Drawing.Image)
        Me.btnReporteGeneral.Location = New System.Drawing.Point(684, 131)
        Me.btnReporteGeneral.Name = "btnReporteGeneral"
        Me.btnReporteGeneral.Size = New System.Drawing.Size(115, 46)
        Me.btnReporteGeneral.TabIndex = 255
        Me.btnReporteGeneral.Text = "Generar"
        '
        'btnExportPedidosVendedor
        '
        Me.btnExportPedidosVendedor.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnExportPedidosVendedor.ImageOptions.Image = CType(resources.GetObject("btnExportPedidosVendedor.ImageOptions.Image"), System.Drawing.Image)
        Me.btnExportPedidosVendedor.Location = New System.Drawing.Point(317, 43)
        Me.btnExportPedidosVendedor.Name = "btnExportPedidosVendedor"
        Me.btnExportPedidosVendedor.Size = New System.Drawing.Size(62, 23)
        Me.btnExportPedidosVendedor.TabIndex = 8
        Me.btnExportPedidosVendedor.Text = "Excel"
        '
        'LabelControl171
        '
        Me.LabelControl171.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl171.Appearance.Options.UseFont = True
        Me.LabelControl171.Location = New System.Drawing.Point(459, 135)
        Me.LabelControl171.Name = "LabelControl171"
        Me.LabelControl171.Size = New System.Drawing.Size(76, 16)
        Me.LabelControl171.TabIndex = 251
        Me.LabelControl171.Text = "Fecha Inicial:"
        '
        'btnRptPedidosVendedor
        '
        Me.btnRptPedidosVendedor.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnRptPedidosVendedor.ImageOptions.Image = CType(resources.GetObject("btnRptPedidosVendedor.ImageOptions.Image"), System.Drawing.Image)
        Me.btnRptPedidosVendedor.Location = New System.Drawing.Point(246, 44)
        Me.btnRptPedidosVendedor.Name = "btnRptPedidosVendedor"
        Me.btnRptPedidosVendedor.Size = New System.Drawing.Size(65, 23)
        Me.btnRptPedidosVendedor.TabIndex = 7
        Me.btnRptPedidosVendedor.Text = "Cargar"
        '
        'txtReportesFechaInicial
        '
        Me.txtReportesFechaInicial.EditValue = Nothing
        Me.txtReportesFechaInicial.Location = New System.Drawing.Point(551, 132)
        Me.txtReportesFechaInicial.Name = "txtReportesFechaInicial"
        Me.txtReportesFechaInicial.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtReportesFechaInicial.Properties.Appearance.Options.UseFont = True
        Me.txtReportesFechaInicial.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.txtReportesFechaInicial.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.txtReportesFechaInicial.Size = New System.Drawing.Size(114, 22)
        Me.txtReportesFechaInicial.TabIndex = 253
        '
        'LabelControl15
        '
        Me.LabelControl15.Location = New System.Drawing.Point(23, 64)
        Me.LabelControl15.Name = "LabelControl15"
        Me.LabelControl15.Size = New System.Drawing.Size(13, 13)
        Me.LabelControl15.TabIndex = 6
        Me.LabelControl15.Text = "Al:"
        '
        'LabelControl172
        '
        Me.LabelControl172.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl172.Appearance.Options.UseFont = True
        Me.LabelControl172.Location = New System.Drawing.Point(459, 165)
        Me.LabelControl172.Name = "LabelControl172"
        Me.LabelControl172.Size = New System.Drawing.Size(70, 16)
        Me.LabelControl172.TabIndex = 252
        Me.LabelControl172.Text = "Fecha Final:"
        '
        'LabelControl14
        '
        Me.LabelControl14.Location = New System.Drawing.Point(16, 37)
        Me.LabelControl14.Name = "LabelControl14"
        Me.LabelControl14.Size = New System.Drawing.Size(19, 13)
        Me.LabelControl14.TabIndex = 5
        Me.LabelControl14.Text = "Del:"
        '
        'txtReportesFechaFinal
        '
        Me.txtReportesFechaFinal.EditValue = Nothing
        Me.txtReportesFechaFinal.Location = New System.Drawing.Point(551, 162)
        Me.txtReportesFechaFinal.Name = "txtReportesFechaFinal"
        Me.txtReportesFechaFinal.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtReportesFechaFinal.Properties.Appearance.Options.UseFont = True
        Me.txtReportesFechaFinal.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.txtReportesFechaFinal.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.txtReportesFechaFinal.Size = New System.Drawing.Size(114, 22)
        Me.txtReportesFechaFinal.TabIndex = 254
        '
        'txtFRptFinal
        '
        Me.txtFRptFinal.EditValue = Nothing
        Me.txtFRptFinal.Location = New System.Drawing.Point(43, 61)
        Me.txtFRptFinal.MenuManager = Me.BarManager1
        Me.txtFRptFinal.Name = "txtFRptFinal"
        Me.txtFRptFinal.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.txtFRptFinal.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.txtFRptFinal.Size = New System.Drawing.Size(97, 20)
        Me.txtFRptFinal.TabIndex = 4
        '
        'txtFRptInicial
        '
        Me.txtFRptInicial.EditValue = Nothing
        Me.txtFRptInicial.Location = New System.Drawing.Point(43, 35)
        Me.txtFRptInicial.MenuManager = Me.BarManager1
        Me.txtFRptInicial.Name = "txtFRptInicial"
        Me.txtFRptInicial.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.txtFRptInicial.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.txtFRptInicial.Size = New System.Drawing.Size(97, 20)
        Me.txtFRptInicial.TabIndex = 3
        '
        'GroupControl4
        '
        Me.GroupControl4.Controls.Add(Me.gridReportPedidosVendedor)
        Me.GroupControl4.Location = New System.Drawing.Point(11, 87)
        Me.GroupControl4.Name = "GroupControl4"
        Me.GroupControl4.Size = New System.Drawing.Size(368, 319)
        Me.GroupControl4.TabIndex = 2
        Me.GroupControl4.Text = "Pedidos por Vendedor"
        '
        'gridReportPedidosVendedor
        '
        Me.gridReportPedidosVendedor.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gridReportPedidosVendedor.Location = New System.Drawing.Point(2, 23)
        Me.gridReportPedidosVendedor.MainView = Me.GridViewReportPedidosVendedor
        Me.gridReportPedidosVendedor.MenuManager = Me.BarManager1
        Me.gridReportPedidosVendedor.Name = "gridReportPedidosVendedor"
        Me.gridReportPedidosVendedor.Size = New System.Drawing.Size(364, 294)
        Me.gridReportPedidosVendedor.TabIndex = 0
        Me.gridReportPedidosVendedor.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridViewReportPedidosVendedor})
        '
        'GridViewReportPedidosVendedor
        '
        Me.GridViewReportPedidosVendedor.GridControl = Me.gridReportPedidosVendedor
        Me.GridViewReportPedidosVendedor.Name = "GridViewReportPedidosVendedor"
        '
        'LabelControl13
        '
        Me.LabelControl13.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl13.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.LabelControl13.Appearance.Options.UseFont = True
        Me.LabelControl13.Appearance.Options.UseForeColor = True
        Me.LabelControl13.Location = New System.Drawing.Point(11, 10)
        Me.LabelControl13.Name = "LabelControl13"
        Me.LabelControl13.Size = New System.Drawing.Size(179, 19)
        Me.LabelControl13.TabIndex = 1
        Me.LabelControl13.Text = "Pedidos por Vendedor"
        '
        'tabRutasReparto
        '
        Me.tabRutasReparto.Controls.Add(Me.btnCrearRutaReparto)
        Me.tabRutasReparto.Controls.Add(Me.LabelControl16)
        Me.tabRutasReparto.Controls.Add(Me.txtDesRutaReparto)
        Me.tabRutasReparto.Controls.Add(Me.gridRutasReparto)
        Me.tabRutasReparto.Name = "tabRutasReparto"
        Me.tabRutasReparto.Size = New System.Drawing.Size(1262, 552)
        Me.tabRutasReparto.Text = "Rutas Reparto"
        '
        'btnCrearRutaReparto
        '
        Me.btnCrearRutaReparto.ImageOptions.Image = CType(resources.GetObject("btnCrearRutaReparto.ImageOptions.Image"), System.Drawing.Image)
        Me.btnCrearRutaReparto.Location = New System.Drawing.Point(680, 53)
        Me.btnCrearRutaReparto.Name = "btnCrearRutaReparto"
        Me.btnCrearRutaReparto.Size = New System.Drawing.Size(75, 23)
        Me.btnCrearRutaReparto.TabIndex = 4
        Me.btnCrearRutaReparto.Text = "Crear"
        '
        'LabelControl16
        '
        Me.LabelControl16.Location = New System.Drawing.Point(26, 40)
        Me.LabelControl16.Name = "LabelControl16"
        Me.LabelControl16.Size = New System.Drawing.Size(110, 13)
        Me.LabelControl16.TabIndex = 3
        Me.LabelControl16.Text = "Descripción de la Ruta:"
        '
        'txtDesRutaReparto
        '
        Me.txtDesRutaReparto.Location = New System.Drawing.Point(26, 56)
        Me.txtDesRutaReparto.MenuManager = Me.BarManager1
        Me.txtDesRutaReparto.Name = "txtDesRutaReparto"
        Me.txtDesRutaReparto.Properties.MaxLength = 250
        Me.txtDesRutaReparto.Size = New System.Drawing.Size(648, 20)
        Me.txtDesRutaReparto.TabIndex = 2
        '
        'gridRutasReparto
        '
        Me.gridRutasReparto.DataSource = Me.TblRutasRepartoBindingSource
        Me.gridRutasReparto.Location = New System.Drawing.Point(26, 103)
        Me.gridRutasReparto.MainView = Me.GridViewRutasReparto
        Me.gridRutasReparto.MenuManager = Me.BarManager1
        Me.gridRutasReparto.Name = "gridRutasReparto"
        Me.gridRutasReparto.Size = New System.Drawing.Size(729, 409)
        Me.gridRutasReparto.TabIndex = 0
        Me.gridRutasReparto.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridViewRutasReparto})
        '
        'TblRutasRepartoBindingSource
        '
        Me.TblRutasRepartoBindingSource.DataMember = "tblRutasReparto"
        Me.TblRutasRepartoBindingSource.DataSource = Me.DSGeneral
        '
        'DSGeneral
        '
        Me.DSGeneral.DataSetName = "DSGeneral"
        Me.DSGeneral.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'GridViewRutasReparto
        '
        Me.GridViewRutasReparto.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.colCODRUTAREPARTO, Me.coldESRUTAREPARTO})
        Me.GridViewRutasReparto.GridControl = Me.gridRutasReparto
        Me.GridViewRutasReparto.Name = "GridViewRutasReparto"
        Me.GridViewRutasReparto.OptionsBehavior.Editable = False
        Me.GridViewRutasReparto.OptionsView.ShowAutoFilterRow = True
        Me.GridViewRutasReparto.OptionsView.ShowGroupPanel = False
        '
        'colCODRUTAREPARTO
        '
        Me.colCODRUTAREPARTO.Caption = "CODRUTAREPARTO"
        Me.colCODRUTAREPARTO.FieldName = "CODRUTAREPARTO"
        Me.colCODRUTAREPARTO.Name = "colCODRUTAREPARTO"
        Me.colCODRUTAREPARTO.Width = 103
        '
        'coldESRUTAREPARTO
        '
        Me.coldESRUTAREPARTO.Caption = "DESCRIPCION DE LA RUTA"
        Me.coldESRUTAREPARTO.FieldName = "DESRUTAREPARTO"
        Me.coldESRUTAREPARTO.Name = "coldESRUTAREPARTO"
        Me.coldESRUTAREPARTO.Visible = True
        Me.coldESRUTAREPARTO.VisibleIndex = 0
        Me.coldESRUTAREPARTO.Width = 480
        '
        'XtraTabPage1
        '
        Me.XtraTabPage1.Controls.Add(Me.NavigationFrameComparar)
        Me.XtraTabPage1.Controls.Add(Me.GroupControl6)
        Me.XtraTabPage1.Name = "XtraTabPage1"
        Me.XtraTabPage1.Size = New System.Drawing.Size(1262, 552)
        Me.XtraTabPage1.Text = "Verificación de Existencias"
        '
        'NavigationFrameComparar
        '
        Me.NavigationFrameComparar.Controls.Add(Me.NavPage_TipoPrecio)
        Me.NavigationFrameComparar.Controls.Add(Me.NavPage_Existencia)
        Me.NavigationFrameComparar.Controls.Add(Me.NavPage_Obs)
        Me.NavigationFrameComparar.Location = New System.Drawing.Point(11, 96)
        Me.NavigationFrameComparar.Name = "NavigationFrameComparar"
        Me.NavigationFrameComparar.Pages.AddRange(New DevExpress.XtraBars.Navigation.NavigationPageBase() {Me.NavPage_TipoPrecio, Me.NavPage_Existencia, Me.NavPage_Obs})
        Me.NavigationFrameComparar.SelectedPage = Me.NavPage_Existencia
        Me.NavigationFrameComparar.Size = New System.Drawing.Size(1218, 437)
        Me.NavigationFrameComparar.TabIndex = 6
        Me.NavigationFrameComparar.Text = "NavigationFrame1"
        Me.NavigationFrameComparar.TransitionAnimationProperties.FrameCount = 500
        Me.NavigationFrameComparar.TransitionAnimationProperties.FrameInterval = 5000
        '
        'NavPage_TipoPrecio
        '
        Me.NavPage_TipoPrecio.Controls.Add(Me.GroupControl8)
        Me.NavPage_TipoPrecio.Name = "NavPage_TipoPrecio"
        Me.NavPage_TipoPrecio.Size = New System.Drawing.Size(1218, 437)
        '
        'GroupControl8
        '
        Me.GroupControl8.Controls.Add(Me.gridVerifTipoPrecio)
        Me.GroupControl8.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupControl8.Location = New System.Drawing.Point(0, 0)
        Me.GroupControl8.Name = "GroupControl8"
        Me.GroupControl8.Size = New System.Drawing.Size(1218, 437)
        Me.GroupControl8.TabIndex = 0
        Me.GroupControl8.Text = "Tipo de Precios en Facturas"
        '
        'gridVerifTipoPrecio
        '
        Me.gridVerifTipoPrecio.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gridVerifTipoPrecio.Location = New System.Drawing.Point(2, 23)
        Me.gridVerifTipoPrecio.MainView = Me.GridViewVerifTipoPrecio
        Me.gridVerifTipoPrecio.MenuManager = Me.BarManager1
        Me.gridVerifTipoPrecio.Name = "gridVerifTipoPrecio"
        Me.gridVerifTipoPrecio.Size = New System.Drawing.Size(1214, 412)
        Me.gridVerifTipoPrecio.TabIndex = 0
        Me.gridVerifTipoPrecio.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridViewVerifTipoPrecio})
        '
        'GridViewVerifTipoPrecio
        '
        Me.GridViewVerifTipoPrecio.GridControl = Me.gridVerifTipoPrecio
        Me.GridViewVerifTipoPrecio.Name = "GridViewVerifTipoPrecio"
        Me.GridViewVerifTipoPrecio.OptionsBehavior.Editable = False
        Me.GridViewVerifTipoPrecio.OptionsView.ShowAutoFilterRow = True
        '
        'NavPage_Existencia
        '
        Me.NavPage_Existencia.Controls.Add(Me.GroupControl5)
        Me.NavPage_Existencia.Controls.Add(Me.GroupControl7)
        Me.NavPage_Existencia.Name = "NavPage_Existencia"
        Me.NavPage_Existencia.Size = New System.Drawing.Size(1218, 437)
        '
        'GroupControl5
        '
        Me.GroupControl5.Controls.Add(Me.GridControlVerInvProductos)
        Me.GroupControl5.Location = New System.Drawing.Point(5, 6)
        Me.GroupControl5.Name = "GroupControl5"
        Me.GroupControl5.Size = New System.Drawing.Size(823, 428)
        Me.GroupControl5.TabIndex = 3
        Me.GroupControl5.Text = "Productos contenidos en el Picking  // DELETE  para eliminar producto de todos lo" &
    "s pedidos"
        '
        'GridControlVerInvProductos
        '
        Me.GridControlVerInvProductos.DataSource = Me.TblRptPickingBindingSource
        Me.GridControlVerInvProductos.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GridControlVerInvProductos.Location = New System.Drawing.Point(2, 23)
        Me.GridControlVerInvProductos.MainView = Me.GridViewVerInvProductos
        Me.GridControlVerInvProductos.MenuManager = Me.BarManager1
        Me.GridControlVerInvProductos.Name = "GridControlVerInvProductos"
        Me.GridControlVerInvProductos.Size = New System.Drawing.Size(819, 403)
        Me.GridControlVerInvProductos.TabIndex = 0
        Me.GridControlVerInvProductos.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridViewVerInvProductos})
        '
        'TblRptPickingBindingSource
        '
        Me.TblRptPickingBindingSource.DataMember = "tblRptPicking"
        Me.TblRptPickingBindingSource.DataSource = Me.DSReports
        '
        'DSReports
        '
        Me.DSReports.DataSetName = "DSReports"
        Me.DSReports.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'GridViewVerInvProductos
        '
        Me.GridViewVerInvProductos.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.colCODPROD, Me.colDESPROD, Me.colTOTALUNIDADES, Me.colTOTALCOSTO, Me.colTOTALPRECIO, Me.colCODEMBARQUE1, Me.colUXC, Me.colCAJAS, Me.colUNIDADES, Me.colDESEMBARQUE, Me.colREPARTIDOR, Me.colTOTALDOCUMENTOS})
        Me.GridViewVerInvProductos.GridControl = Me.GridControlVerInvProductos
        Me.GridViewVerInvProductos.Name = "GridViewVerInvProductos"
        Me.GridViewVerInvProductos.OptionsBehavior.Editable = False
        Me.GridViewVerInvProductos.OptionsView.ShowAutoFilterRow = True
        Me.GridViewVerInvProductos.OptionsView.ShowGroupPanel = False
        '
        'colCODPROD
        '
        Me.colCODPROD.FieldName = "CODPROD"
        Me.colCODPROD.Name = "colCODPROD"
        Me.colCODPROD.Visible = True
        Me.colCODPROD.VisibleIndex = 0
        Me.colCODPROD.Width = 93
        '
        'colDESPROD
        '
        Me.colDESPROD.FieldName = "DESPROD"
        Me.colDESPROD.Name = "colDESPROD"
        Me.colDESPROD.Visible = True
        Me.colDESPROD.VisibleIndex = 1
        Me.colDESPROD.Width = 336
        '
        'colTOTALUNIDADES
        '
        Me.colTOTALUNIDADES.Caption = "UNIDADES"
        Me.colTOTALUNIDADES.FieldName = "TOTALUNIDADES"
        Me.colTOTALUNIDADES.Name = "colTOTALUNIDADES"
        Me.colTOTALUNIDADES.Visible = True
        Me.colTOTALUNIDADES.VisibleIndex = 2
        Me.colTOTALUNIDADES.Width = 70
        '
        'colTOTALCOSTO
        '
        Me.colTOTALCOSTO.FieldName = "TOTALCOSTO"
        Me.colTOTALCOSTO.Name = "colTOTALCOSTO"
        '
        'colTOTALPRECIO
        '
        Me.colTOTALPRECIO.Caption = "IMPORTE"
        Me.colTOTALPRECIO.FieldName = "TOTALPRECIO"
        Me.colTOTALPRECIO.Name = "colTOTALPRECIO"
        Me.colTOTALPRECIO.Width = 67
        '
        'colCODEMBARQUE1
        '
        Me.colCODEMBARQUE1.FieldName = "CODEMBARQUE"
        Me.colCODEMBARQUE1.Name = "colCODEMBARQUE1"
        '
        'colUXC
        '
        Me.colUXC.Caption = "EXISTENCIA"
        Me.colUXC.FieldName = "UXC"
        Me.colUXC.Name = "colUXC"
        Me.colUXC.Visible = True
        Me.colUXC.VisibleIndex = 3
        Me.colUXC.Width = 72
        '
        'colCAJAS
        '
        Me.colCAJAS.FieldName = "CAJAS"
        Me.colCAJAS.Name = "colCAJAS"
        Me.colCAJAS.Width = 57
        '
        'colUNIDADES
        '
        Me.colUNIDADES.Caption = "FALTAN"
        Me.colUNIDADES.FieldName = "UNIDADES"
        Me.colUNIDADES.Name = "colUNIDADES"
        Me.colUNIDADES.Visible = True
        Me.colUNIDADES.VisibleIndex = 4
        Me.colUNIDADES.Width = 77
        '
        'colDESEMBARQUE
        '
        Me.colDESEMBARQUE.FieldName = "DESEMBARQUE"
        Me.colDESEMBARQUE.Name = "colDESEMBARQUE"
        '
        'colREPARTIDOR
        '
        Me.colREPARTIDOR.FieldName = "REPARTIDOR"
        Me.colREPARTIDOR.Name = "colREPARTIDOR"
        '
        'colTOTALDOCUMENTOS
        '
        Me.colTOTALDOCUMENTOS.FieldName = "TOTALDOCUMENTOS"
        Me.colTOTALDOCUMENTOS.Name = "colTOTALDOCUMENTOS"
        '
        'GroupControl7
        '
        Me.GroupControl7.Controls.Add(Me.GridVerInvDocumentos)
        Me.GroupControl7.Location = New System.Drawing.Point(834, 6)
        Me.GroupControl7.Name = "GroupControl7"
        Me.GroupControl7.Size = New System.Drawing.Size(375, 428)
        Me.GroupControl7.TabIndex = 5
        Me.GroupControl7.Text = "Facturas Producto // Doble clic para editar factura"
        '
        'GridVerInvDocumentos
        '
        Me.GridVerInvDocumentos.DataSource = Me.TblDocsProductoBindingSource
        Me.GridVerInvDocumentos.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GridVerInvDocumentos.Location = New System.Drawing.Point(2, 23)
        Me.GridVerInvDocumentos.MainView = Me.GridViewVerInvDocumentos
        Me.GridVerInvDocumentos.MenuManager = Me.BarManager1
        Me.GridVerInvDocumentos.Name = "GridVerInvDocumentos"
        Me.GridVerInvDocumentos.Size = New System.Drawing.Size(371, 403)
        Me.GridVerInvDocumentos.TabIndex = 0
        Me.GridVerInvDocumentos.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridViewVerInvDocumentos})
        '
        'TblDocsProductoBindingSource
        '
        Me.TblDocsProductoBindingSource.DataMember = "tblDocsProducto"
        Me.TblDocsProductoBindingSource.DataSource = Me.DataSet1
        '
        'GridViewVerInvDocumentos
        '
        Me.GridViewVerInvDocumentos.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.colCODDOC1, Me.colCORRELATIVO1, Me.colUNIDADES1})
        Me.GridViewVerInvDocumentos.GridControl = Me.GridVerInvDocumentos
        Me.GridViewVerInvDocumentos.Name = "GridViewVerInvDocumentos"
        Me.GridViewVerInvDocumentos.OptionsBehavior.Editable = False
        Me.GridViewVerInvDocumentos.OptionsView.ShowAutoFilterRow = True
        Me.GridViewVerInvDocumentos.OptionsView.ShowGroupPanel = False
        '
        'colCODDOC1
        '
        Me.colCODDOC1.FieldName = "CODDOC"
        Me.colCODDOC1.Name = "colCODDOC1"
        Me.colCODDOC1.Visible = True
        Me.colCODDOC1.VisibleIndex = 0
        Me.colCODDOC1.Width = 105
        '
        'colCORRELATIVO1
        '
        Me.colCORRELATIVO1.FieldName = "CORRELATIVO"
        Me.colCORRELATIVO1.Name = "colCORRELATIVO1"
        Me.colCORRELATIVO1.Visible = True
        Me.colCORRELATIVO1.VisibleIndex = 1
        Me.colCORRELATIVO1.Width = 110
        '
        'colUNIDADES1
        '
        Me.colUNIDADES1.FieldName = "UNIDADES"
        Me.colUNIDADES1.Name = "colUNIDADES1"
        Me.colUNIDADES1.Visible = True
        Me.colUNIDADES1.VisibleIndex = 2
        Me.colUNIDADES1.Width = 163
        '
        'NavPage_Obs
        '
        Me.NavPage_Obs.Controls.Add(Me.GroupControl9)
        Me.NavPage_Obs.Name = "NavPage_Obs"
        Me.NavPage_Obs.Size = New System.Drawing.Size(1218, 437)
        '
        'GroupControl9
        '
        Me.GroupControl9.Controls.Add(Me.GridVerifObs)
        Me.GroupControl9.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupControl9.Location = New System.Drawing.Point(0, 0)
        Me.GroupControl9.Name = "GroupControl9"
        Me.GroupControl9.Size = New System.Drawing.Size(1218, 437)
        Me.GroupControl9.TabIndex = 0
        Me.GroupControl9.Text = "Doble clic para abrir pedido"
        '
        'GridVerifObs
        '
        Me.GridVerifObs.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GridVerifObs.Location = New System.Drawing.Point(2, 23)
        Me.GridVerifObs.MainView = Me.GridViewVerifObs
        Me.GridVerifObs.MenuManager = Me.BarManager1
        Me.GridVerifObs.Name = "GridVerifObs"
        Me.GridVerifObs.Size = New System.Drawing.Size(1214, 412)
        Me.GridVerifObs.TabIndex = 0
        Me.GridVerifObs.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridViewVerifObs})
        '
        'GridViewVerifObs
        '
        Me.GridViewVerifObs.GridControl = Me.GridVerifObs
        Me.GridViewVerifObs.Name = "GridViewVerifObs"
        Me.GridViewVerifObs.OptionsBehavior.Editable = False
        Me.GridViewVerifObs.OptionsView.ShowAutoFilterRow = True
        '
        'GroupControl6
        '
        Me.GroupControl6.Controls.Add(Me.btnVerifObs)
        Me.GroupControl6.Controls.Add(Me.btnVerifTipoPrecio)
        Me.GroupControl6.Controls.Add(Me.btnVerInvCargarPicking)
        Me.GroupControl6.Controls.Add(Me.LabelControl17)
        Me.GroupControl6.Controls.Add(Me.cmbVerInvEmbarques)
        Me.GroupControl6.Location = New System.Drawing.Point(16, 19)
        Me.GroupControl6.Name = "GroupControl6"
        Me.GroupControl6.Size = New System.Drawing.Size(1213, 70)
        Me.GroupControl6.TabIndex = 4
        Me.GroupControl6.Text = "Seleccione un Picking para Comparar"
        '
        'btnVerifObs
        '
        Me.btnVerifObs.ImageOptions.Image = CType(resources.GetObject("btnVerifObs.ImageOptions.Image"), System.Drawing.Image)
        Me.btnVerifObs.Location = New System.Drawing.Point(804, 28)
        Me.btnVerifObs.Name = "btnVerifObs"
        Me.btnVerifObs.Size = New System.Drawing.Size(162, 31)
        Me.btnVerifObs.TabIndex = 24
        Me.btnVerifObs.Text = "Verificar Observaciones"
        '
        'btnVerifTipoPrecio
        '
        Me.btnVerifTipoPrecio.ImageOptions.Image = CType(resources.GetObject("btnVerifTipoPrecio.ImageOptions.Image"), System.Drawing.Image)
        Me.btnVerifTipoPrecio.Location = New System.Drawing.Point(635, 28)
        Me.btnVerifTipoPrecio.Name = "btnVerifTipoPrecio"
        Me.btnVerifTipoPrecio.Size = New System.Drawing.Size(130, 31)
        Me.btnVerifTipoPrecio.TabIndex = 23
        Me.btnVerifTipoPrecio.Text = "Verificar Precios"
        '
        'btnVerInvCargarPicking
        '
        Me.btnVerInvCargarPicking.ImageOptions.Image = CType(resources.GetObject("btnVerInvCargarPicking.ImageOptions.Image"), System.Drawing.Image)
        Me.btnVerInvCargarPicking.Location = New System.Drawing.Point(469, 28)
        Me.btnVerInvCargarPicking.Name = "btnVerInvCargarPicking"
        Me.btnVerInvCargarPicking.Size = New System.Drawing.Size(130, 31)
        Me.btnVerInvCargarPicking.TabIndex = 22
        Me.btnVerInvCargarPicking.Text = "Verificar Existencias"
        '
        'LabelControl17
        '
        Me.LabelControl17.Location = New System.Drawing.Point(18, 35)
        Me.LabelControl17.Name = "LabelControl17"
        Me.LabelControl17.Size = New System.Drawing.Size(52, 13)
        Me.LabelControl17.TabIndex = 21
        Me.LabelControl17.Text = "Embarque:"
        '
        'cmbVerInvEmbarques
        '
        Me.cmbVerInvEmbarques.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbVerInvEmbarques.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbVerInvEmbarques.FormattingEnabled = True
        Me.cmbVerInvEmbarques.Location = New System.Drawing.Point(77, 33)
        Me.cmbVerInvEmbarques.Name = "cmbVerInvEmbarques"
        Me.cmbVerInvEmbarques.Size = New System.Drawing.Size(373, 21)
        Me.cmbVerInvEmbarques.TabIndex = 20
        '
        'XtraTabPageFEL
        '
        Me.XtraTabPageFEL.Controls.Add(Me.btnTabFELOpcionesCert)
        Me.XtraTabPageFEL.Controls.Add(Me.FlyoutPanelAutoCertificacion)
        Me.XtraTabPageFEL.Controls.Add(Me.GridFacturasFel)
        Me.XtraTabPageFEL.Controls.Add(Me.lbTotalFELPendientes)
        Me.XtraTabPageFEL.Controls.Add(Me.LabelControl36)
        Me.XtraTabPageFEL.Controls.Add(Me.cmbFELFiltroLista)
        Me.XtraTabPageFEL.Controls.Add(Me.LabelControl29)
        Me.XtraTabPageFEL.Controls.Add(Me.switchMostrarNavegador)
        Me.XtraTabPageFEL.Controls.Add(Me.PictureEdit1)
        Me.XtraTabPageFEL.Controls.Add(Me.lbTotalFELPedidos)
        Me.XtraTabPageFEL.Controls.Add(Me.lbTotalFELImporte)
        Me.XtraTabPageFEL.Controls.Add(Me.LabelControl28)
        Me.XtraTabPageFEL.Controls.Add(Me.LabelControl27)
        Me.XtraTabPageFEL.Controls.Add(Me.LabelControl24)
        Me.XtraTabPageFEL.Controls.Add(Me.btnFelCargarGrid)
        Me.XtraTabPageFEL.Controls.Add(Me.LabelControl25)
        Me.XtraTabPageFEL.Controls.Add(Me.txtFelFechaInicial)
        Me.XtraTabPageFEL.Controls.Add(Me.LabelControl26)
        Me.XtraTabPageFEL.Controls.Add(Me.txtFelFechaFinal)
        Me.XtraTabPageFEL.Name = "XtraTabPageFEL"
        Me.XtraTabPageFEL.Size = New System.Drawing.Size(1262, 552)
        Me.XtraTabPageFEL.Text = "FACTURACIÓN ELECTRÓNICA"
        '
        'btnTabFELOpcionesCert
        '
        Me.btnTabFELOpcionesCert.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnTabFELOpcionesCert.ImageOptions.Image = CType(resources.GetObject("btnTabFELOpcionesCert.ImageOptions.Image"), System.Drawing.Image)
        Me.btnTabFELOpcionesCert.Location = New System.Drawing.Point(913, 13)
        Me.btnTabFELOpcionesCert.Name = "btnTabFELOpcionesCert"
        Me.btnTabFELOpcionesCert.Size = New System.Drawing.Size(196, 36)
        Me.btnTabFELOpcionesCert.TabIndex = 279
        Me.btnTabFELOpcionesCert.Text = "Opciones de Autocertificación"
        '
        'FlyoutPanelAutoCertificacion
        '
        Me.FlyoutPanelAutoCertificacion.Controls.Add(Me.FlyoutPanelControl2)
        Me.FlyoutPanelAutoCertificacion.Location = New System.Drawing.Point(728, 55)
        Me.FlyoutPanelAutoCertificacion.Name = "FlyoutPanelAutoCertificacion"
        Me.FlyoutPanelAutoCertificacion.Options.AnchorType = DevExpress.Utils.Win.PopupToolWindowAnchor.Right
        Me.FlyoutPanelAutoCertificacion.Options.CloseOnOuterClick = True
        Me.FlyoutPanelAutoCertificacion.OptionsBeakPanel.BeakLocation = DevExpress.Utils.BeakPanelBeakLocation.Right
        Me.FlyoutPanelAutoCertificacion.OwnerControl = Me.XtraTabPageFEL
        Me.FlyoutPanelAutoCertificacion.Size = New System.Drawing.Size(474, 527)
        Me.FlyoutPanelAutoCertificacion.TabIndex = 278
        '
        'FlyoutPanelControl2
        '
        Me.FlyoutPanelControl2.Controls.Add(Me.SimpleButton1)
        Me.FlyoutPanelControl2.Controls.Add(Me.GroupControl11)
        Me.FlyoutPanelControl2.Controls.Add(Me.GroupControl10)
        Me.FlyoutPanelControl2.Controls.Add(Me.LabelControl32)
        Me.FlyoutPanelControl2.Controls.Add(Me.switchFELNormal)
        Me.FlyoutPanelControl2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.FlyoutPanelControl2.FlyoutPanel = Me.FlyoutPanelAutoCertificacion
        Me.FlyoutPanelControl2.Location = New System.Drawing.Point(0, 0)
        Me.FlyoutPanelControl2.Name = "FlyoutPanelControl2"
        Me.FlyoutPanelControl2.Size = New System.Drawing.Size(474, 527)
        Me.FlyoutPanelControl2.TabIndex = 0
        '
        'SimpleButton1
        '
        Me.SimpleButton1.Location = New System.Drawing.Point(5, 13)
        Me.SimpleButton1.Name = "SimpleButton1"
        Me.SimpleButton1.Size = New System.Drawing.Size(84, 29)
        Me.SimpleButton1.TabIndex = 278
        Me.SimpleButton1.Text = "<--Cerrar"
        '
        'GroupControl11
        '
        Me.GroupControl11.Controls.Add(Me.LabelControl37)
        Me.GroupControl11.Controls.Add(Me.LabelControl35)
        Me.GroupControl11.Controls.Add(Me.btnFELAutocertifVendedor)
        Me.GroupControl11.Controls.Add(Me.txtFELCantidadVendedor)
        Me.GroupControl11.Controls.Add(Me.cmbFELVendedor)
        Me.GroupControl11.Location = New System.Drawing.Point(5, 267)
        Me.GroupControl11.Name = "GroupControl11"
        Me.GroupControl11.Size = New System.Drawing.Size(464, 201)
        Me.GroupControl11.TabIndex = 277
        Me.GroupControl11.Text = "Certificación por Vendedor"
        '
        'LabelControl37
        '
        Me.LabelControl37.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl37.Appearance.Options.UseFont = True
        Me.LabelControl37.Location = New System.Drawing.Point(19, 124)
        Me.LabelControl37.Name = "LabelControl37"
        Me.LabelControl37.Size = New System.Drawing.Size(189, 16)
        Me.LabelControl37.TabIndex = 276
        Me.LabelControl37.Text = "Cantidad Facturas (0 para todas)"
        '
        'LabelControl35
        '
        Me.LabelControl35.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl35.Appearance.Options.UseFont = True
        Me.LabelControl35.Location = New System.Drawing.Point(19, 60)
        Me.LabelControl35.Name = "LabelControl35"
        Me.LabelControl35.Size = New System.Drawing.Size(201, 16)
        Me.LabelControl35.TabIndex = 275
        Me.LabelControl35.Text = "Seleccione el Vendedor a Certificar"
        '
        'btnFELAutocertifVendedor
        '
        Me.btnFELAutocertifVendedor.Appearance.BackColor = System.Drawing.Color.DarkTurquoise
        Me.btnFELAutocertifVendedor.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnFELAutocertifVendedor.Appearance.ForeColor = System.Drawing.Color.Black
        Me.btnFELAutocertifVendedor.Appearance.Options.UseBackColor = True
        Me.btnFELAutocertifVendedor.Appearance.Options.UseFont = True
        Me.btnFELAutocertifVendedor.Appearance.Options.UseForeColor = True
        Me.btnFELAutocertifVendedor.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnFELAutocertifVendedor.ImageOptions.Image = CType(resources.GetObject("btnFELAutocertifVendedor.ImageOptions.Image"), System.Drawing.Image)
        Me.btnFELAutocertifVendedor.Location = New System.Drawing.Point(281, 60)
        Me.btnFELAutocertifVendedor.Name = "btnFELAutocertifVendedor"
        Me.btnFELAutocertifVendedor.Size = New System.Drawing.Size(159, 87)
        Me.btnFELAutocertifVendedor.TabIndex = 274
        Me.btnFELAutocertifVendedor.Text = "Iniciar " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "AutoCertificación"
        '
        'txtFELCantidadVendedor
        '
        Me.txtFELCantidadVendedor.Location = New System.Drawing.Point(108, 146)
        Me.txtFELCantidadVendedor.MenuManager = Me.BarManager1
        Me.txtFELCantidadVendedor.Name = "txtFELCantidadVendedor"
        Me.txtFELCantidadVendedor.Properties.Mask.EditMask = "n0"
        Me.txtFELCantidadVendedor.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.txtFELCantidadVendedor.Size = New System.Drawing.Size(100, 20)
        Me.txtFELCantidadVendedor.TabIndex = 1
        '
        'cmbFELVendedor
        '
        Me.cmbFELVendedor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbFELVendedor.FormattingEnabled = True
        Me.cmbFELVendedor.Location = New System.Drawing.Point(19, 81)
        Me.cmbFELVendedor.Name = "cmbFELVendedor"
        Me.cmbFELVendedor.Size = New System.Drawing.Size(215, 21)
        Me.cmbFELVendedor.TabIndex = 0
        '
        'GroupControl10
        '
        Me.GroupControl10.Controls.Add(Me.LabelControl38)
        Me.GroupControl10.Controls.Add(Me.txtFELCantidadFactGeneral)
        Me.GroupControl10.Controls.Add(Me.btnFELAutocertificar)
        Me.GroupControl10.Location = New System.Drawing.Point(5, 81)
        Me.GroupControl10.Name = "GroupControl10"
        Me.GroupControl10.Size = New System.Drawing.Size(464, 148)
        Me.GroupControl10.TabIndex = 276
        Me.GroupControl10.Text = "Certificación General"
        '
        'LabelControl38
        '
        Me.LabelControl38.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl38.Appearance.Options.UseFont = True
        Me.LabelControl38.Location = New System.Drawing.Point(5, 65)
        Me.LabelControl38.Name = "LabelControl38"
        Me.LabelControl38.Size = New System.Drawing.Size(189, 16)
        Me.LabelControl38.TabIndex = 278
        Me.LabelControl38.Text = "Cantidad Facturas (0 para todas)"
        '
        'txtFELCantidadFactGeneral
        '
        Me.txtFELCantidadFactGeneral.Location = New System.Drawing.Point(94, 87)
        Me.txtFELCantidadFactGeneral.MenuManager = Me.BarManager1
        Me.txtFELCantidadFactGeneral.Name = "txtFELCantidadFactGeneral"
        Me.txtFELCantidadFactGeneral.Properties.Mask.EditMask = "n0"
        Me.txtFELCantidadFactGeneral.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.txtFELCantidadFactGeneral.Size = New System.Drawing.Size(100, 20)
        Me.txtFELCantidadFactGeneral.TabIndex = 277
        '
        'btnFELAutocertificar
        '
        Me.btnFELAutocertificar.Appearance.BackColor = System.Drawing.Color.DarkTurquoise
        Me.btnFELAutocertificar.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnFELAutocertificar.Appearance.ForeColor = System.Drawing.Color.Black
        Me.btnFELAutocertificar.Appearance.Options.UseBackColor = True
        Me.btnFELAutocertificar.Appearance.Options.UseFont = True
        Me.btnFELAutocertificar.Appearance.Options.UseForeColor = True
        Me.btnFELAutocertificar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnFELAutocertificar.ImageOptions.Image = CType(resources.GetObject("btnFELAutocertificar.ImageOptions.Image"), System.Drawing.Image)
        Me.btnFELAutocertificar.Location = New System.Drawing.Point(281, 41)
        Me.btnFELAutocertificar.Name = "btnFELAutocertificar"
        Me.btnFELAutocertificar.Size = New System.Drawing.Size(159, 87)
        Me.btnFELAutocertificar.TabIndex = 273
        Me.btnFELAutocertificar.Text = "Iniciar " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "AutoCertificación"
        '
        'LabelControl32
        '
        Me.LabelControl32.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl32.Appearance.Options.UseFont = True
        Me.LabelControl32.Location = New System.Drawing.Point(193, 36)
        Me.LabelControl32.Name = "LabelControl32"
        Me.LabelControl32.Size = New System.Drawing.Size(70, 16)
        Me.LabelControl32.TabIndex = 272
        Me.LabelControl32.Text = "FEL Normal:"
        '
        'switchFELNormal
        '
        Me.switchFELNormal.EditValue = True
        Me.switchFELNormal.Location = New System.Drawing.Point(269, 35)
        Me.switchFELNormal.MenuManager = Me.BarManager1
        Me.switchFELNormal.Name = "switchFELNormal"
        Me.switchFELNormal.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.switchFELNormal.Properties.Appearance.Options.UseFont = True
        Me.switchFELNormal.Properties.OffText = "NO"
        Me.switchFELNormal.Properties.OnText = "SI"
        Me.switchFELNormal.Size = New System.Drawing.Size(95, 15)
        Me.switchFELNormal.TabIndex = 271
        '
        'GridFacturasFel
        '
        Me.GridFacturasFel.DataSource = Me.TblFacturasBindingSource
        Me.GridFacturasFel.Location = New System.Drawing.Point(8, 148)
        Me.GridFacturasFel.MainView = Me.GridViewFacturasFel
        Me.GridFacturasFel.Name = "GridFacturasFel"
        Me.GridFacturasFel.Size = New System.Drawing.Size(1219, 387)
        Me.GridFacturasFel.TabIndex = 1
        Me.GridFacturasFel.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridViewFacturasFel, Me.GridView5})
        '
        'GridViewFacturasFel
        '
        Me.GridViewFacturasFel.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.GridColumn2, Me.GridColumn3, Me.GridColumn4, Me.GridColumn5, Me.GridColumn6, Me.GridColumn7, Me.GridColumn8, Me.GridColumn9, Me.GridColumn10, Me.GridColumn11, Me.GridColumn13, Me.GridColumn17, Me.GridColumn16, Me.GridColumn15, Me.GridColumn14, Me.GridColumn18, Me.GridColumn19})
        Me.GridViewFacturasFel.GridControl = Me.GridFacturasFel
        Me.GridViewFacturasFel.GroupCount = 1
        Me.GridViewFacturasFel.GroupSummary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Count, "CODDOC", Nothing, "(PEDIDOS: {0})"), New DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "IMPORTE", Nothing, "(TOTAL VENDIDO: {0:0.##})")})
        Me.GridViewFacturasFel.Name = "GridViewFacturasFel"
        Me.GridViewFacturasFel.OptionsBehavior.AutoExpandAllGroups = True
        Me.GridViewFacturasFel.OptionsBehavior.Editable = False
        Me.GridViewFacturasFel.OptionsView.ShowAutoFilterRow = True
        Me.GridViewFacturasFel.OptionsView.ShowFooter = True
        Me.GridViewFacturasFel.SortInfo.AddRange(New DevExpress.XtraGrid.Columns.GridColumnSortInfo() {New DevExpress.XtraGrid.Columns.GridColumnSortInfo(Me.GridColumn11, DevExpress.Data.ColumnSortOrder.Ascending)})
        '
        'GridColumn2
        '
        Me.GridColumn2.FieldName = "FECHA"
        Me.GridColumn2.Name = "GridColumn2"
        Me.GridColumn2.Visible = True
        Me.GridColumn2.VisibleIndex = 0
        Me.GridColumn2.Width = 77
        '
        'GridColumn3
        '
        Me.GridColumn3.FieldName = "CODDOC"
        Me.GridColumn3.Name = "GridColumn3"
        Me.GridColumn3.Visible = True
        Me.GridColumn3.VisibleIndex = 1
        Me.GridColumn3.Width = 62
        '
        'GridColumn4
        '
        Me.GridColumn4.FieldName = "CORRELATIVO"
        Me.GridColumn4.Name = "GridColumn4"
        Me.GridColumn4.Visible = True
        Me.GridColumn4.VisibleIndex = 2
        Me.GridColumn4.Width = 88
        '
        'GridColumn5
        '
        Me.GridColumn5.Caption = "NIT / DPI"
        Me.GridColumn5.FieldName = "NIT"
        Me.GridColumn5.Name = "GridColumn5"
        Me.GridColumn5.Visible = True
        Me.GridColumn5.VisibleIndex = 3
        Me.GridColumn5.Width = 92
        '
        'GridColumn6
        '
        Me.GridColumn6.FieldName = "CLIENTE"
        Me.GridColumn6.Name = "GridColumn6"
        Me.GridColumn6.Visible = True
        Me.GridColumn6.VisibleIndex = 4
        Me.GridColumn6.Width = 132
        '
        'GridColumn7
        '
        Me.GridColumn7.Caption = "DIRECCION"
        Me.GridColumn7.FieldName = "DIRECCION"
        Me.GridColumn7.Name = "GridColumn7"
        Me.GridColumn7.Visible = True
        Me.GridColumn7.VisibleIndex = 10
        Me.GridColumn7.Width = 171
        '
        'GridColumn8
        '
        Me.GridColumn8.FieldName = "IMPORTE"
        Me.GridColumn8.Name = "GridColumn8"
        Me.GridColumn8.Visible = True
        Me.GridColumn8.VisibleIndex = 5
        Me.GridColumn8.Width = 89
        '
        'GridColumn9
        '
        Me.GridColumn9.FieldName = "CODVEN"
        Me.GridColumn9.Name = "GridColumn9"
        '
        'GridColumn10
        '
        Me.GridColumn10.FieldName = "VENDEDOR"
        Me.GridColumn10.Name = "GridColumn10"
        Me.GridColumn10.Visible = True
        Me.GridColumn10.VisibleIndex = 6
        Me.GridColumn10.Width = 72
        '
        'GridColumn11
        '
        Me.GridColumn11.FieldName = "EMBARQUE"
        Me.GridColumn11.Name = "GridColumn11"
        Me.GridColumn11.Visible = True
        Me.GridColumn11.VisibleIndex = 0
        Me.GridColumn11.Width = 104
        '
        'GridColumn13
        '
        Me.GridColumn13.FieldName = "ST"
        Me.GridColumn13.Name = "GridColumn13"
        Me.GridColumn13.Visible = True
        Me.GridColumn13.VisibleIndex = 7
        Me.GridColumn13.Width = 30
        '
        'GridColumn17
        '
        Me.GridColumn17.Caption = "CERTIFICACION"
        Me.GridColumn17.FieldName = "FEL_UUDI"
        Me.GridColumn17.Name = "GridColumn17"
        Me.GridColumn17.Visible = True
        Me.GridColumn17.VisibleIndex = 8
        Me.GridColumn17.Width = 110
        '
        'GridColumn16
        '
        Me.GridColumn16.Caption = "FECHA_CERT"
        Me.GridColumn16.FieldName = "FEL_FECHA"
        Me.GridColumn16.Name = "GridColumn16"
        Me.GridColumn16.Visible = True
        Me.GridColumn16.VisibleIndex = 9
        Me.GridColumn16.Width = 82
        '
        'GridColumn15
        '
        Me.GridColumn15.Caption = "FEL_SERIE"
        Me.GridColumn15.FieldName = "FEL_SERIE"
        Me.GridColumn15.Name = "GridColumn15"
        Me.GridColumn15.Width = 64
        '
        'GridColumn14
        '
        Me.GridColumn14.Caption = "FEL_NUMERO"
        Me.GridColumn14.FieldName = "FEL_NUMERO"
        Me.GridColumn14.Name = "GridColumn14"
        Me.GridColumn14.Width = 71
        '
        'GridColumn18
        '
        Me.GridColumn18.Caption = "CONCRE"
        Me.GridColumn18.FieldName = "CONCRE"
        Me.GridColumn18.Name = "GridColumn18"
        Me.GridColumn18.Visible = True
        Me.GridColumn18.VisibleIndex = 11
        Me.GridColumn18.Width = 48
        '
        'GridColumn19
        '
        Me.GridColumn19.Caption = "OBSERVACIONES"
        Me.GridColumn19.FieldName = "OBSERVACIONES"
        Me.GridColumn19.Name = "GridColumn19"
        Me.GridColumn19.Visible = True
        Me.GridColumn19.VisibleIndex = 12
        Me.GridColumn19.Width = 147
        '
        'GridView5
        '
        Me.GridView5.GridControl = Me.GridFacturasFel
        Me.GridView5.Name = "GridView5"
        '
        'lbTotalFELPendientes
        '
        Me.lbTotalFELPendientes.Appearance.Font = New System.Drawing.Font("Tahoma", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbTotalFELPendientes.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lbTotalFELPendientes.Appearance.Options.UseFont = True
        Me.lbTotalFELPendientes.Appearance.Options.UseForeColor = True
        Me.lbTotalFELPendientes.Location = New System.Drawing.Point(670, 72)
        Me.lbTotalFELPendientes.Name = "lbTotalFELPendientes"
        Me.lbTotalFELPendientes.Size = New System.Drawing.Size(9, 25)
        Me.lbTotalFELPendientes.TabIndex = 277
        Me.lbTotalFELPendientes.Text = "-"
        '
        'LabelControl36
        '
        Me.LabelControl36.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl36.Appearance.Options.UseFont = True
        Me.LabelControl36.Location = New System.Drawing.Point(481, 77)
        Me.LabelControl36.Name = "LabelControl36"
        Me.LabelControl36.Size = New System.Drawing.Size(151, 16)
        Me.LabelControl36.TabIndex = 276
        Me.LabelControl36.Text = "Documentos sin Certificar:"
        '
        'cmbFELFiltroLista
        '
        Me.cmbFELFiltroLista.FormattingEnabled = True
        Me.cmbFELFiltroLista.Items.AddRange(New Object() {"TODAS", "ACTIVAS", "ANULADAS"})
        Me.cmbFELFiltroLista.Location = New System.Drawing.Point(314, 90)
        Me.cmbFELFiltroLista.Name = "cmbFELFiltroLista"
        Me.cmbFELFiltroLista.Size = New System.Drawing.Size(121, 21)
        Me.cmbFELFiltroLista.TabIndex = 270
        '
        'LabelControl29
        '
        Me.LabelControl29.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl29.Appearance.Options.UseFont = True
        Me.LabelControl29.Location = New System.Drawing.Point(481, 111)
        Me.LabelControl29.Name = "LabelControl29"
        Me.LabelControl29.Size = New System.Drawing.Size(151, 16)
        Me.LabelControl29.TabIndex = 269
        Me.LabelControl29.Text = "Mostrar el navegador FEL:"
        '
        'switchMostrarNavegador
        '
        Me.switchMostrarNavegador.Location = New System.Drawing.Point(642, 110)
        Me.switchMostrarNavegador.MenuManager = Me.BarManager1
        Me.switchMostrarNavegador.Name = "switchMostrarNavegador"
        Me.switchMostrarNavegador.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.switchMostrarNavegador.Properties.Appearance.Options.UseFont = True
        Me.switchMostrarNavegador.Properties.OffText = "NO"
        Me.switchMostrarNavegador.Properties.OnText = "SI"
        Me.switchMostrarNavegador.Size = New System.Drawing.Size(95, 15)
        Me.switchMostrarNavegador.TabIndex = 268
        '
        'PictureEdit1
        '
        Me.PictureEdit1.EditValue = Global.Ares.My.Resources.Resources.LOGO_FEL
        Me.PictureEdit1.Location = New System.Drawing.Point(6, 6)
        Me.PictureEdit1.MenuManager = Me.BarManager1
        Me.PictureEdit1.Name = "PictureEdit1"
        Me.PictureEdit1.Properties.ShowCameraMenuItem = DevExpress.XtraEditors.Controls.CameraMenuItemVisibility.[Auto]
        Me.PictureEdit1.Properties.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Zoom
        Me.PictureEdit1.Size = New System.Drawing.Size(72, 50)
        Me.PictureEdit1.TabIndex = 267
        '
        'lbTotalFELPedidos
        '
        Me.lbTotalFELPedidos.Appearance.Font = New System.Drawing.Font("Tahoma", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbTotalFELPedidos.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lbTotalFELPedidos.Appearance.Options.UseFont = True
        Me.lbTotalFELPedidos.Appearance.Options.UseForeColor = True
        Me.lbTotalFELPedidos.Location = New System.Drawing.Point(670, 41)
        Me.lbTotalFELPedidos.Name = "lbTotalFELPedidos"
        Me.lbTotalFELPedidos.Size = New System.Drawing.Size(9, 25)
        Me.lbTotalFELPedidos.TabIndex = 266
        Me.lbTotalFELPedidos.Text = "-"
        '
        'lbTotalFELImporte
        '
        Me.lbTotalFELImporte.Appearance.Font = New System.Drawing.Font("Tahoma", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbTotalFELImporte.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lbTotalFELImporte.Appearance.Options.UseFont = True
        Me.lbTotalFELImporte.Appearance.Options.UseForeColor = True
        Me.lbTotalFELImporte.Location = New System.Drawing.Point(670, 15)
        Me.lbTotalFELImporte.Name = "lbTotalFELImporte"
        Me.lbTotalFELImporte.Size = New System.Drawing.Size(9, 25)
        Me.lbTotalFELImporte.TabIndex = 265
        Me.lbTotalFELImporte.Text = "-"
        '
        'LabelControl28
        '
        Me.LabelControl28.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl28.Appearance.Options.UseFont = True
        Me.LabelControl28.Location = New System.Drawing.Point(481, 46)
        Me.LabelControl28.Name = "LabelControl28"
        Me.LabelControl28.Size = New System.Drawing.Size(178, 16)
        Me.LabelControl28.TabIndex = 264
        Me.LabelControl28.Text = "Cantidad de Facturas Emitidas:"
        '
        'LabelControl27
        '
        Me.LabelControl27.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl27.Appearance.Options.UseFont = True
        Me.LabelControl27.Location = New System.Drawing.Point(481, 19)
        Me.LabelControl27.Name = "LabelControl27"
        Me.LabelControl27.Size = New System.Drawing.Size(159, 16)
        Me.LabelControl27.TabIndex = 263
        Me.LabelControl27.Text = "Total Facturas Electrónicas:"
        '
        'LabelControl24
        '
        Me.LabelControl24.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl24.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.LabelControl24.Appearance.Options.UseFont = True
        Me.LabelControl24.Appearance.Options.UseForeColor = True
        Me.LabelControl24.Location = New System.Drawing.Point(88, 8)
        Me.LabelControl24.Name = "LabelControl24"
        Me.LabelControl24.Size = New System.Drawing.Size(294, 19)
        Me.LabelControl24.TabIndex = 262
        Me.LabelControl24.Text = "Generación de Facturas Electrónicas"
        '
        'btnFelCargarGrid
        '
        Me.btnFelCargarGrid.Appearance.BackColor = System.Drawing.Color.DarkTurquoise
        Me.btnFelCargarGrid.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnFelCargarGrid.Appearance.ForeColor = System.Drawing.Color.Black
        Me.btnFelCargarGrid.Appearance.Options.UseBackColor = True
        Me.btnFelCargarGrid.Appearance.Options.UseFont = True
        Me.btnFelCargarGrid.Appearance.Options.UseForeColor = True
        Me.btnFelCargarGrid.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnFelCargarGrid.ImageOptions.Image = CType(resources.GetObject("btnFelCargarGrid.ImageOptions.Image"), System.Drawing.Image)
        Me.btnFelCargarGrid.Location = New System.Drawing.Point(314, 37)
        Me.btnFelCargarGrid.Name = "btnFelCargarGrid"
        Me.btnFelCargarGrid.Size = New System.Drawing.Size(134, 44)
        Me.btnFelCargarGrid.TabIndex = 261
        Me.btnFelCargarGrid.Text = "Cargar Datos"
        '
        'LabelControl25
        '
        Me.LabelControl25.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl25.Appearance.Options.UseFont = True
        Me.LabelControl25.Location = New System.Drawing.Point(88, 40)
        Me.LabelControl25.Name = "LabelControl25"
        Me.LabelControl25.Size = New System.Drawing.Size(76, 16)
        Me.LabelControl25.TabIndex = 257
        Me.LabelControl25.Text = "Fecha Inicial:"
        '
        'txtFelFechaInicial
        '
        Me.txtFelFechaInicial.EditValue = Nothing
        Me.txtFelFechaInicial.Location = New System.Drawing.Point(187, 38)
        Me.txtFelFechaInicial.Name = "txtFelFechaInicial"
        Me.txtFelFechaInicial.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtFelFechaInicial.Properties.Appearance.Options.UseFont = True
        Me.txtFelFechaInicial.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.txtFelFechaInicial.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.txtFelFechaInicial.Size = New System.Drawing.Size(114, 22)
        Me.txtFelFechaInicial.TabIndex = 259
        '
        'LabelControl26
        '
        Me.LabelControl26.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl26.Appearance.Options.UseFont = True
        Me.LabelControl26.Location = New System.Drawing.Point(88, 71)
        Me.LabelControl26.Name = "LabelControl26"
        Me.LabelControl26.Size = New System.Drawing.Size(70, 16)
        Me.LabelControl26.TabIndex = 258
        Me.LabelControl26.Text = "Fecha Final:"
        '
        'txtFelFechaFinal
        '
        Me.txtFelFechaFinal.EditValue = Nothing
        Me.txtFelFechaFinal.Location = New System.Drawing.Point(187, 68)
        Me.txtFelFechaFinal.Name = "txtFelFechaFinal"
        Me.txtFelFechaFinal.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtFelFechaFinal.Properties.Appearance.Options.UseFont = True
        Me.txtFelFechaFinal.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.txtFelFechaFinal.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.txtFelFechaFinal.Size = New System.Drawing.Size(114, 22)
        Me.txtFelFechaFinal.TabIndex = 260
        '
        'RadialMenuEmbarques
        '
        Me.RadialMenuEmbarques.AutoExpand = True
        Me.RadialMenuEmbarques.Glyph = CType(resources.GetObject("RadialMenuEmbarques.Glyph"), System.Drawing.Image)
        Me.RadialMenuEmbarques.ItemAutoSize = DevExpress.XtraBars.Ribbon.RadialMenuItemAutoSize.Spring
        Me.RadialMenuEmbarques.LinksPersistInfo.AddRange(New DevExpress.XtraBars.LinkPersistInfo() {New DevExpress.XtraBars.LinkPersistInfo(Me.btnRadMenEmbarquesEditar), New DevExpress.XtraBars.LinkPersistInfo(Me.btnRadMenEmbarquesFinalizar), New DevExpress.XtraBars.LinkPersistInfo(Me.btnRadMenEmbarquesEliminar), New DevExpress.XtraBars.LinkPersistInfo(Me.btnRadMenEmbarquesDocumentos), New DevExpress.XtraBars.LinkPersistInfo(Me.btnRadMenEmbarquesHabilitar), New DevExpress.XtraBars.LinkPersistInfo(Me.btnRadMenEmbarquesCreditos)})
        Me.RadialMenuEmbarques.Manager = Me.BarManager1
        Me.RadialMenuEmbarques.Name = "RadialMenuEmbarques"
        '
        'TimerCargarEmbarques
        '
        Me.TimerCargarEmbarques.Interval = 4000
        '
        'TblRutasClientesBindingSource
        '
        Me.TblRutasClientesBindingSource.DataMember = "tblRutasClientes"
        Me.TblRutasClientesBindingSource.DataSource = Me.DSGeneral
        '
        'dgvExports
        '
        Me.dgvExports.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvExports.Location = New System.Drawing.Point(235, 86)
        Me.dgvExports.Name = "dgvExports"
        Me.dgvExports.Size = New System.Drawing.Size(786, 182)
        Me.dgvExports.TabIndex = 257
        '
        'gridExports
        '
        GridLevelNode2.RelationName = "Level1"
        Me.gridExports.LevelTree.Nodes.AddRange(New DevExpress.XtraGrid.GridLevelNode() {GridLevelNode2})
        Me.gridExports.Location = New System.Drawing.Point(31, 85)
        Me.gridExports.MainView = Me.GridView3
        Me.gridExports.Name = "gridExports"
        Me.gridExports.Size = New System.Drawing.Size(984, 208)
        Me.gridExports.TabIndex = 768
        Me.gridExports.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridView3})
        '
        'GridView3
        '
        Me.GridView3.GridControl = Me.gridExports
        Me.GridView3.Name = "GridView3"
        '
        'RadialMenu1
        '
        Me.RadialMenu1.Manager = Me.BarManager1
        Me.RadialMenu1.Name = "RadialMenu1"
        '
        'GridColumn12
        '
        Me.GridColumn12.FieldName = "ST"
        Me.GridColumn12.Name = "GridColumn12"
        Me.GridColumn12.Width = 44
        '
        'RadialMenuFEL
        '
        Me.RadialMenuFEL.AutoExpand = True
        Me.RadialMenuFEL.ItemAutoSize = DevExpress.XtraBars.Ribbon.RadialMenuItemAutoSize.Spring
        Me.RadialMenuFEL.LinksPersistInfo.AddRange(New DevExpress.XtraBars.LinkPersistInfo() {New DevExpress.XtraBars.LinkPersistInfo(Me.BarButtonItem1), New DevExpress.XtraBars.LinkPersistInfo(Me.BarButtonItem2), New DevExpress.XtraBars.LinkPersistInfo(Me.BarButtonItem3), New DevExpress.XtraBars.LinkPersistInfo(Me.BarButtonItem4), New DevExpress.XtraBars.LinkPersistInfo(Me.BarButtonItem5)})
        Me.RadialMenuFEL.Manager = Me.BarManager1
        Me.RadialMenuFEL.Name = "RadialMenuFEL"
        '
        'btnPedidosOnline
        '
        Me.btnPedidosOnline.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnPedidosOnline.ImageOptions.Image = CType(resources.GetObject("btnPedidosOnline.ImageOptions.Image"), System.Drawing.Image)
        Me.btnPedidosOnline.Location = New System.Drawing.Point(877, 6)
        Me.btnPedidosOnline.Name = "btnPedidosOnline"
        Me.btnPedidosOnline.Size = New System.Drawing.Size(174, 37)
        Me.btnPedidosOnline.TabIndex = 773
        Me.btnPedidosOnline.Text = "Ir a Pedidos En Linea"
        '
        'viewGestionEmbarques
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.btnPedidosOnline)
        Me.Controls.Add(Me.LabelControl161)
        Me.Controls.Add(Me.GroupControl1)
        Me.Controls.Add(Me.dgvExports)
        Me.Controls.Add(Me.gridExports)
        Me.Controls.Add(Me.barDockControlLeft)
        Me.Controls.Add(Me.barDockControlRight)
        Me.Controls.Add(Me.barDockControlBottom)
        Me.Controls.Add(Me.barDockControlTop)
        Me.Name = "viewGestionEmbarques"
        Me.Size = New System.Drawing.Size(1280, 687)
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        CType(Me.tabContenedor, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tabContenedor.ResumeLayout(False)
        Me.tabPageFacturas.ResumeLayout(False)
        Me.tabPageFacturas.PerformLayout()
        CType(Me.txtFechaFinal.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtFechaFinal.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtFechaInicial.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtFechaInicial.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtFacFinal.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtFacInicial.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gridFacturas, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblFacturasBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSet1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridViewFacturas, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tabPageEmbarques.ResumeLayout(False)
        Me.tabPageEmbarques.PerformLayout()
        CType(Me.FlyoutPanelImpresion, System.ComponentModel.ISupportInitialize).EndInit()
        Me.FlyoutPanelImpresion.ResumeLayout(False)
        CType(Me.FlyoutPanelControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.FlyoutPanelControl1.ResumeLayout(False)
        CType(Me.GroupControl3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl3.ResumeLayout(False)
        Me.GroupControl3.PerformLayout()
        CType(Me.switchCompletosFinalizados.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl2.ResumeLayout(False)
        CType(Me.GridEmbarques, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblEmbarquesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridViewEmbarques, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tabPageReportes.ResumeLayout(False)
        Me.tabPageReportes.PerformLayout()
        CType(Me.gridRptDevoluciones, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView8, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BarManager1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gridExportProductosBajaRotacion, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView7, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gridInventarioExports, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblInventarioExportBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetInventarios, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView6, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gridRptCambiosProducto, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtRepCambioFechaInicial.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtRepCambioFechaInicial.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtRepCambioFechaFinal.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtRepCambioFechaFinal.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtReportesFechaInicial.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtReportesFechaInicial.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtReportesFechaFinal.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtReportesFechaFinal.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtFRptFinal.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtFRptFinal.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtFRptInicial.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtFRptInicial.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl4, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl4.ResumeLayout(False)
        CType(Me.gridReportPedidosVendedor, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridViewReportPedidosVendedor, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tabRutasReparto.ResumeLayout(False)
        Me.tabRutasReparto.PerformLayout()
        CType(Me.txtDesRutaReparto.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gridRutasReparto, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblRutasRepartoBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DSGeneral, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridViewRutasReparto, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabPage1.ResumeLayout(False)
        CType(Me.NavigationFrameComparar, System.ComponentModel.ISupportInitialize).EndInit()
        Me.NavigationFrameComparar.ResumeLayout(False)
        Me.NavPage_TipoPrecio.ResumeLayout(False)
        CType(Me.GroupControl8, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl8.ResumeLayout(False)
        CType(Me.gridVerifTipoPrecio, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridViewVerifTipoPrecio, System.ComponentModel.ISupportInitialize).EndInit()
        Me.NavPage_Existencia.ResumeLayout(False)
        CType(Me.GroupControl5, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl5.ResumeLayout(False)
        CType(Me.GridControlVerInvProductos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblRptPickingBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DSReports, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridViewVerInvProductos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl7, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl7.ResumeLayout(False)
        CType(Me.GridVerInvDocumentos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblDocsProductoBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridViewVerInvDocumentos, System.ComponentModel.ISupportInitialize).EndInit()
        Me.NavPage_Obs.ResumeLayout(False)
        CType(Me.GroupControl9, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl9.ResumeLayout(False)
        CType(Me.GridVerifObs, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridViewVerifObs, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl6, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl6.ResumeLayout(False)
        Me.GroupControl6.PerformLayout()
        Me.XtraTabPageFEL.ResumeLayout(False)
        Me.XtraTabPageFEL.PerformLayout()
        CType(Me.FlyoutPanelAutoCertificacion, System.ComponentModel.ISupportInitialize).EndInit()
        Me.FlyoutPanelAutoCertificacion.ResumeLayout(False)
        CType(Me.FlyoutPanelControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.FlyoutPanelControl2.ResumeLayout(False)
        Me.FlyoutPanelControl2.PerformLayout()
        CType(Me.GroupControl11, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl11.ResumeLayout(False)
        Me.GroupControl11.PerformLayout()
        CType(Me.txtFELCantidadVendedor.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl10, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl10.ResumeLayout(False)
        Me.GroupControl10.PerformLayout()
        CType(Me.txtFELCantidadFactGeneral.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.switchFELNormal.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridFacturasFel, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridViewFacturasFel, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.switchMostrarNavegador.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureEdit1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtFelFechaInicial.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtFelFechaInicial.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtFelFechaFinal.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtFelFechaFinal.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadialMenuEmbarques, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblRutasClientesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvExports, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gridExports, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadialMenu1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadialMenuFEL, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents LabelControl161 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents TblFacturasBindingSource As BindingSource
    Friend WithEvents DataSet1 As DataSet1
    Friend WithEvents RadialMenuEmbarques As DevExpress.XtraBars.Ribbon.RadialMenu
    Friend WithEvents btnRadMenEmbarquesEditar As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btnRadMenEmbarquesFinalizar As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btnRadMenEmbarquesEliminar As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarManager1 As DevExpress.XtraBars.BarManager
    Friend WithEvents barDockControlTop As DevExpress.XtraBars.BarDockControl
    Friend WithEvents barDockControlBottom As DevExpress.XtraBars.BarDockControl
    Friend WithEvents barDockControlLeft As DevExpress.XtraBars.BarDockControl
    Friend WithEvents barDockControlRight As DevExpress.XtraBars.BarDockControl
    Friend WithEvents btnRadMenEmbarquesDocumentos As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents tabContenedor As DevExpress.XtraTab.XtraTabControl
    Friend WithEvents tabPageFacturas As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents btnCargarGridFacturas As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl9 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl8 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl7 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtFechaFinal As DevExpress.XtraEditors.DateEdit
    Friend WithEvents LabelControl6 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtFechaInicial As DevExpress.XtraEditors.DateEdit
    Friend WithEvents btnAsignarVendedor As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnAsignarEmbarque As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl5 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmbVendedor As ComboBox
    Friend WithEvents LabelControl4 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmbEmbarque As ComboBox
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtFacFinal As DevExpress.XtraEditors.TextEdit
    Friend WithEvents txtFacInicial As DevExpress.XtraEditors.TextEdit
    Friend WithEvents cmbCoddoc As ComboBox
    Friend WithEvents gridFacturas As DevExpress.XtraGrid.GridControl
    Friend WithEvents GridViewFacturas As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents colFECHA As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCODDOC As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCORRELATIVO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colNIT As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCLIENTE As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDIRECCION As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colIMPORTE As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCODVEN As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colVENDEDOR As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colEMBARQUE As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colST As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents tabPageEmbarques As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents btnEmbarquesCargarGridEmbarques As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnEmbarques As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl11 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmbEmbarquesAnio As ComboBox
    Friend WithEvents cmbEmbarquesMes As ComboBox
    Friend WithEvents LabelControl10 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents switchCompletosFinalizados As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents GroupControl2 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents GridEmbarques As DevExpress.XtraGrid.GridControl
    Friend WithEvents GridViewEmbarques As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents colCODEMBARQUE As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDESCRIPCION As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCODREPARTIDOR As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colNOMEMPLEADO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents GridColumn1 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents GridView1 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GridView2 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents btnImprimirDocumentos As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents FlyoutPanelImpresion As DevExpress.Utils.FlyoutPanel
    Friend WithEvents FlyoutPanelControl1 As DevExpress.Utils.FlyoutPanelControl
    Friend WithEvents GroupControl3 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents btnImprimirTickets As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnImprimirBoletas As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnImprimirListaFacturas As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents lbCodEmbarqueSeleccionado As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl12 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents btnImprimirPicking As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnCerrarFlyoutImpresion As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents TimerCargarEmbarques As Timer
    Friend WithEvents tabPageReportes As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents LabelControl13 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents gridReportPedidosVendedor As DevExpress.XtraGrid.GridControl
    Friend WithEvents GridViewReportPedidosVendedor As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents LabelControl15 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl14 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtFRptFinal As DevExpress.XtraEditors.DateEdit
    Friend WithEvents txtFRptInicial As DevExpress.XtraEditors.DateEdit
    Friend WithEvents GroupControl4 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents btnExportPedidosVendedor As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnRptPedidosVendedor As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents tabRutasReparto As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents btnCrearRutaReparto As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl16 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtDesRutaReparto As DevExpress.XtraEditors.TextEdit
    Friend WithEvents gridRutasReparto As DevExpress.XtraGrid.GridControl
    Friend WithEvents GridViewRutasReparto As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents TblRutasRepartoBindingSource As BindingSource
    Friend WithEvents DSGeneral As DSGeneral
    Friend WithEvents colCODRUTAREPARTO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents coldESRUTAREPARTO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents TblRutasClientesBindingSource As BindingSource
    Friend WithEvents colTOTALVENTA As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents XtraTabPage1 As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents GroupControl7 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents GroupControl6 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents GroupControl5 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents btnVerInvCargarPicking As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl17 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmbVerInvEmbarques As ComboBox
    Friend WithEvents GridVerInvDocumentos As DevExpress.XtraGrid.GridControl
    Friend WithEvents GridViewVerInvDocumentos As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GridControlVerInvProductos As DevExpress.XtraGrid.GridControl
    Friend WithEvents GridViewVerInvProductos As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents TblRptPickingBindingSource As BindingSource
    Friend WithEvents DSReports As DSReports
    Friend WithEvents colCODPROD As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDESPROD As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colTOTALUNIDADES As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colTOTALCOSTO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colTOTALPRECIO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCODEMBARQUE1 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colUXC As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCAJAS As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colUNIDADES As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDESEMBARQUE As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colREPARTIDOR As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colTOTALDOCUMENTOS As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents TblDocsProductoBindingSource As BindingSource
    Friend WithEvents colCODDOC1 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCORRELATIVO1 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colUNIDADES1 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents LabelControl18 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents btnReporteGeneral As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl171 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtReportesFechaInicial As DevExpress.XtraEditors.DateEdit
    Friend WithEvents LabelControl172 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtReportesFechaFinal As DevExpress.XtraEditors.DateEdit
    Friend WithEvents dgvExports As DataGridView
    Friend WithEvents LabelControl19 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl20 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmdInventariosImprimirEXCEL As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents gridExports As DevExpress.XtraGrid.GridControl
    Friend WithEvents GridView3 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents NavigationFrameComparar As DevExpress.XtraBars.Navigation.NavigationFrame
    Friend WithEvents NavPage_TipoPrecio As DevExpress.XtraBars.Navigation.NavigationPage
    Friend WithEvents NavPage_Existencia As DevExpress.XtraBars.Navigation.NavigationPage
    Friend WithEvents btnVerifTipoPrecio As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents GroupControl8 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents gridVerifTipoPrecio As DevExpress.XtraGrid.GridControl
    Friend WithEvents GridViewVerifTipoPrecio As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents btnVerifObs As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents NavPage_Obs As DevExpress.XtraBars.Navigation.NavigationPage
    Friend WithEvents GroupControl9 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents GridVerifObs As DevExpress.XtraGrid.GridControl
    Friend WithEvents GridViewVerifObs As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents LabelControl21 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents btnReporteCambios As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl22 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtRepCambioFechaInicial As DevExpress.XtraEditors.DateEdit
    Friend WithEvents LabelControl23 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtRepCambioFechaFinal As DevExpress.XtraEditors.DateEdit
    Friend WithEvents RadialMenu1 As DevExpress.XtraBars.Ribbon.RadialMenu
    Friend WithEvents XtraTabPageFEL As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents GridFacturasFel As DevExpress.XtraGrid.GridControl
    Friend WithEvents GridViewFacturasFel As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GridColumn2 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents GridColumn3 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents GridColumn4 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents GridColumn5 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents GridColumn6 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents GridColumn7 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents GridColumn8 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents GridColumn9 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents GridColumn10 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents GridColumn11 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents GridColumn13 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents GridColumn14 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents GridView5 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GridColumn12 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents LabelControl24 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents btnFelCargarGrid As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl25 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtFelFechaInicial As DevExpress.XtraEditors.DateEdit
    Friend WithEvents LabelControl26 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtFelFechaFinal As DevExpress.XtraEditors.DateEdit
    Friend WithEvents GridColumn17 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents GridColumn16 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents GridColumn15 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents BarButtonItem1 As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarButtonItem2 As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarButtonItem3 As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents RadialMenuFEL As DevExpress.XtraBars.Ribbon.RadialMenu
    Friend WithEvents lbTotalFELPedidos As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbTotalFELImporte As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl28 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl27 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents btnImprimirFEL As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents PictureEdit1 As DevExpress.XtraEditors.PictureEdit
    Friend WithEvents LabelControl29 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents switchMostrarNavegador As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents cmbFELFiltroLista As ComboBox
    Friend WithEvents btnImprimirFELTICKETS As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnReportesSubirDatos As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl31 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl30 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents btnImprimirSoloTickets As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnImprimirPickingDevoluciones As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents gridRptCambiosProducto As DevExpress.XtraGrid.GridControl
    Friend WithEvents GridView4 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents LabelControl32 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents switchFELNormal As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents btnFELAutocertificar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnRadMenEmbarquesHabilitar As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btnRadMenEmbarquesCreditos As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarButtonItem4 As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents GridColumn18 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents btnPickingVendedor As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnImprimirErrores As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnPedidosOnline As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents lbMensajePicking As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmbReporteProveedor As ComboBox
    Friend WithEvents LabelControl33 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents btnReporteGeneralProveedor As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnRepMarca As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents gridInventarioExports As DevExpress.XtraGrid.GridControl
    Friend WithEvents TblInventarioExportBindingSource As BindingSource
    Friend WithEvents DataSetInventarios As DataSetInventarios
    Friend WithEvents GridView6 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents colEMPRESA As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCODPROD1 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCODIGOALTERNO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDESPROD1 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colUXC1 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colEXISTENCIA As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colFARDOS As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCOSTO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colTOTALCOSTO1 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDESMARCA As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents GridColumn19 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents btnReporteCambiosPreview As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents lbTotalFELPendientes As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl36 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents FlyoutPanelAutoCertificacion As DevExpress.Utils.FlyoutPanel
    Friend WithEvents FlyoutPanelControl2 As DevExpress.Utils.FlyoutPanelControl
    Friend WithEvents btnTabFELOpcionesCert As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents GroupControl11 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents LabelControl37 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl35 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents btnFELAutocertifVendedor As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents txtFELCantidadVendedor As DevExpress.XtraEditors.TextEdit
    Friend WithEvents cmbFELVendedor As ComboBox
    Friend WithEvents GroupControl10 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents LabelControl38 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtFELCantidadFactGeneral As DevExpress.XtraEditors.TextEdit
    Friend WithEvents SimpleButton1 As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnReporteBajarRotacion As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents gridExportProductosBajaRotacion As DevExpress.XtraGrid.GridControl
    Friend WithEvents GridView7 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents btnImprimirBoletasFel As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents BarButtonItem5 As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btnReporteDevoluciones As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents gridRptDevoluciones As DevExpress.XtraGrid.GridControl
    Friend WithEvents GridView8 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents colAUX_REPARTIDOR As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents TblEmbarquesBindingSource As BindingSource
End Class

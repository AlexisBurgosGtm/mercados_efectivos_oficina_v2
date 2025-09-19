Partial Public Class Form1
    ''' <summary>
    ''' Required designer variable.
    ''' </summary>
    Private components As System.ComponentModel.IContainer = Nothing

    ''' <summary>
    ''' Clean up any resources being used.
    ''' </summary>
    ''' <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso (components IsNot Nothing) Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

#Region "Windows Form Designer generated code"

    ''' <summary>
    ''' Required method for Designer support - do not modify
    ''' the contents of this method with the code editor.
    ''' </summary>
    <STAThread()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Dim TileViewItemElement1 As DevExpress.XtraGrid.Views.Tile.TileViewItemElement = New DevExpress.XtraGrid.Views.Tile.TileViewItemElement()
        Dim TileViewItemElement2 As DevExpress.XtraGrid.Views.Tile.TileViewItemElement = New DevExpress.XtraGrid.Views.Tile.TileViewItemElement()
        Dim TileViewItemElement3 As DevExpress.XtraGrid.Views.Tile.TileViewItemElement = New DevExpress.XtraGrid.Views.Tile.TileViewItemElement()
        Dim TileViewItemElement4 As DevExpress.XtraGrid.Views.Tile.TileViewItemElement = New DevExpress.XtraGrid.Views.Tile.TileViewItemElement()
        Dim TileViewItemElement5 As DevExpress.XtraGrid.Views.Tile.TileViewItemElement = New DevExpress.XtraGrid.Views.Tile.TileViewItemElement()
        Dim TileViewItemElement6 As DevExpress.XtraGrid.Views.Tile.TileViewItemElement = New DevExpress.XtraGrid.Views.Tile.TileViewItemElement()
        Dim TileViewItemElement7 As DevExpress.XtraGrid.Views.Tile.TileViewItemElement = New DevExpress.XtraGrid.Views.Tile.TileViewItemElement()
        Dim TileViewItemElement8 As DevExpress.XtraGrid.Views.Tile.TileViewItemElement = New DevExpress.XtraGrid.Views.Tile.TileViewItemElement()
        Dim TileViewItemElement9 As DevExpress.XtraGrid.Views.Tile.TileViewItemElement = New DevExpress.XtraGrid.Views.Tile.TileViewItemElement()
        Dim TileViewItemElement10 As DevExpress.XtraGrid.Views.Tile.TileViewItemElement = New DevExpress.XtraGrid.Views.Tile.TileViewItemElement()
        Dim TileViewItemElement11 As DevExpress.XtraGrid.Views.Tile.TileViewItemElement = New DevExpress.XtraGrid.Views.Tile.TileViewItemElement()
        Dim TileViewItemElement12 As DevExpress.XtraGrid.Views.Tile.TileViewItemElement = New DevExpress.XtraGrid.Views.Tile.TileViewItemElement()
        Dim TileViewItemElement13 As DevExpress.XtraGrid.Views.Tile.TileViewItemElement = New DevExpress.XtraGrid.Views.Tile.TileViewItemElement()
        Dim TileViewItemElement14 As DevExpress.XtraGrid.Views.Tile.TileViewItemElement = New DevExpress.XtraGrid.Views.Tile.TileViewItemElement()
        Dim TileViewItemElement15 As DevExpress.XtraGrid.Views.Tile.TileViewItemElement = New DevExpress.XtraGrid.Views.Tile.TileViewItemElement()
        Me.ribbonControl1 = New DevExpress.XtraBars.Ribbon.RibbonControl()
        Me.BarButtonItemProductosEditar = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButtonItemProductosEliminar = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButtonItemProductosDeshabilitar = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButtonItemProductosVentas = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButtonItemCompras = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButtonItemProductosVerInfo = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButtonItemProductosKardex = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButtonItemClientesVerInfo = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButtonItemClientesEditar = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButtonItemClientesVentasMes = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButtonItemClientesCalificar = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButtonItemClientesEliminar = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButtonItemVendedoresEditar = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButtonItemHabilitar = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButtonItemEliminar = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButRadMenListadosImprimir = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButRadMenListadosAnular = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButRadMenListadosEditar = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButRadMenListadosEliminar = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButRadMenListadosMarcar = New DevExpress.XtraBars.BarButtonItem()
        Me.cmdRadMenProveedoresInfo = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButtonItem2 = New DevExpress.XtraBars.BarButtonItem()
        Me.cmdRadMenProveedoresCompras = New DevExpress.XtraBars.BarButtonItem()
        Me.cmdRadMenProveedoresEliminar = New DevExpress.XtraBars.BarButtonItem()
        Me.cmdRadMenProveedoresEditar = New DevExpress.XtraBars.BarButtonItem()
        Me.cmdRadMenEditar = New DevExpress.XtraBars.BarButtonItem()
        Me.cmdRadMenEliminar = New DevExpress.XtraBars.BarButtonItem()
        Me.cmdRadMenMantenimientosEditar = New DevExpress.XtraBars.BarButtonItem()
        Me.cmdRadMenMantenimientosEliminar = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButRadMenListadosEmail = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButtonItemProductosCambiar = New DevExpress.XtraBars.BarButtonItem()
        Me.SkinRibbonGallery = New DevExpress.XtraBars.SkinRibbonGalleryBarItem()
        Me.BarButRadMenListadosObsMarca = New DevExpress.XtraBars.BarButtonItem()
        Me.SkinRibbonGalleryBarItem1 = New DevExpress.XtraBars.SkinRibbonGalleryBarItem()
        Me.SkinRibbonGalleryBarItem2 = New DevExpress.XtraBars.SkinRibbonGalleryBarItem()
        Me.RibbonStatusBar2 = New DevExpress.XtraBars.Ribbon.RibbonStatusBar()
        Me.RibbonStatusBar1 = New DevExpress.XtraBars.Ribbon.RibbonStatusBar()
        Me.DefaultLookAndFeel1 = New DevExpress.LookAndFeel.DefaultLookAndFeel(Me.components)
        Me.NavigationFrame1 = New DevExpress.XtraBars.Navigation.NavigationFrame()
        Me.NP_Inicio = New DevExpress.XtraBars.Navigation.NavigationPage()
        Me.SplitContainerControl1 = New DevExpress.XtraEditors.SplitContainerControl()
        Me.AccordionControlMenuGeneral = New DevExpress.XtraBars.Navigation.AccordionControl()
        Me.AccordionControlElement55 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement56 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement57 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement58 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement59 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement30 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement60 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement7 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement1 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement5 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement6 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement8 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement9 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement45 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement16 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement12 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement13 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement14 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement15 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement48 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement29 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement2 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement17 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement18 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement19 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement20 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement21 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement24 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement25 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement41 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement42 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement43 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement36 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement50 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement3 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement31 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement44 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement33 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement34 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement35 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement37 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement46 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement4 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement38 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement39 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement40 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement47 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement49 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.btnMenuPlantillaProductos = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement26 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement28 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.btnConfigProgramador = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement61 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement10 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement11 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement51 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement53 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement32 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement54 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement52 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.XtraTabControlTest = New DevExpress.XtraTab.XtraTabControl()
        Me.LbMesProceso = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl59 = New DevExpress.XtraEditors.LabelControl()
        Me.NP_Config = New DevExpress.XtraBars.Navigation.NavigationPage()
        Me.btnConfigExperto = New DevExpress.XtraEditors.SimpleButton()
        Me.btnConfigCredenciales = New DevExpress.XtraEditors.SimpleButton()
        Me.cmdConfigUsuarios = New DevExpress.XtraEditors.SimpleButton()
        Me.cmdConfigEmpresas = New DevExpress.XtraEditors.SimpleButton()
        Me.cmdConfigNotificaciones = New DevExpress.XtraEditors.SimpleButton()
        Me.cmdConfigPermisos = New DevExpress.XtraEditors.SimpleButton()
        Me.cmdConfigGenerales = New DevExpress.XtraEditors.SimpleButton()
        Me.cmdConfigLogo = New DevExpress.XtraEditors.SimpleButton()
        Me.NavigationFrameConfig = New DevExpress.XtraBars.Navigation.NavigationFrame()
        Me.NPConfig_Logo = New DevExpress.XtraBars.Navigation.NavigationPage()
        Me.imgLogo = New DevExpress.XtraEditors.PictureEdit()
        Me.cmdConfigCargarLogo = New DevExpress.XtraEditors.SimpleButton()
        Me.NP_GEN = New DevExpress.XtraBars.Navigation.NavigationPage()
        Me.btnConfigGuardarEmpnitBodega = New DevExpress.XtraEditors.SimpleButton()
        Me.txtConfigEmpnitBodegaCentral = New System.Windows.Forms.TextBox()
        Me.LabelControl80 = New DevExpress.XtraEditors.LabelControl()
        Me.txtConfigClaveVerificaOperador = New System.Windows.Forms.TextBox()
        Me.LabelControl79 = New DevExpress.XtraEditors.LabelControl()
        Me.cmdConfigVerPassAutorizaOp = New DevExpress.XtraEditors.SimpleButton()
        Me.btnConfigGuardarClaveOp = New DevExpress.XtraEditors.SimpleButton()
        Me.btnConfigVencimientoMeses = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl23 = New DevExpress.XtraEditors.LabelControl()
        Me.txtConfigVencimientoMeses = New DevExpress.XtraEditors.TextEdit()
        Me.btnConfigGuardarPorcentajeTarjeta = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl21 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl20 = New DevExpress.XtraEditors.LabelControl()
        Me.txtConfigPorcentajeTarjeta = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl211 = New DevExpress.XtraEditors.LabelControl()
        Me.SwitchConfigClaveVendedor = New DevExpress.XtraEditors.ToggleSwitch()
        Me.LabelControl201 = New DevExpress.XtraEditors.LabelControl()
        Me.SwitchConfigFormatoCorte = New DevExpress.XtraEditors.ToggleSwitch()
        Me.LabelControl193 = New DevExpress.XtraEditors.LabelControl()
        Me.SwitchConfigConCre = New DevExpress.XtraEditors.ToggleSwitch()
        Me.lbventasImprime = New DevExpress.XtraEditors.LabelControl()
        Me.SwitchImprimirTicket = New DevExpress.XtraEditors.ToggleSwitch()
        Me.LabelControl48 = New DevExpress.XtraEditors.LabelControl()
        Me.SwitchConfigVerificaExistencia = New DevExpress.XtraEditors.ToggleSwitch()
        Me.LabelControl47 = New DevExpress.XtraEditors.LabelControl()
        Me.txtConfigClaveVerificaExistencia = New System.Windows.Forms.TextBox()
        Me.LabelControl51 = New DevExpress.XtraEditors.LabelControl()
        Me.SwitchConfigModoPOS = New DevExpress.XtraEditors.ToggleSwitch()
        Me.LabelControl67 = New DevExpress.XtraEditors.LabelControl()
        Me.SwitchConfigInternet = New DevExpress.XtraEditors.ToggleSwitch()
        Me.LabelControl68 = New DevExpress.XtraEditors.LabelControl()
        Me.cmdConfigVerPassAutoriza = New DevExpress.XtraEditors.SimpleButton()
        Me.cmdConfigGuardarClave = New DevExpress.XtraEditors.SimpleButton()
        Me.NPConfig_Permisos = New DevExpress.XtraBars.Navigation.NavigationPage()
        Me.btnConfigPermisosP2 = New DevExpress.XtraEditors.SimpleButton()
        Me.XtraScrollableControl1 = New DevExpress.XtraEditors.XtraScrollableControl()
        Me.SwitchPermisoN618 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoN518 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoN418 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoSup18 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoOp18 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.LabelControl54 = New DevExpress.XtraEditors.LabelControl()
        Me.SwitchPermisoN617 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoN517 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoN417 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoSup17 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoOp17 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.LabelControl52 = New DevExpress.XtraEditors.LabelControl()
        Me.SwitchPermisoN616 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoN516 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoN416 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoSup16 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoOp16 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.LabelControl50 = New DevExpress.XtraEditors.LabelControl()
        Me.SwitchPermisoN615 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoN515 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoN415 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoSup15 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoOp15 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.LabelControl49 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl62 = New DevExpress.XtraEditors.LabelControl()
        Me.SwitchPermisoN614 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoSup5 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoN514 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoSup4 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoN414 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.LabelControl103 = New DevExpress.XtraEditors.LabelControl()
        Me.SwitchPermisoSup14 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoSup3 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoOp14 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoOp6 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.LabelControl210 = New DevExpress.XtraEditors.LabelControl()
        Me.SwitchPermisoSup2 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoN613 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoSup6 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoN513 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoSup1 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoN413 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.LabelControl117 = New DevExpress.XtraEditors.LabelControl()
        Me.SwitchPermisoSup13 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoOp5 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoOp13 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoOp7 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.LabelControl209 = New DevExpress.XtraEditors.LabelControl()
        Me.SwitchPermisoOp4 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoN612 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoSup7 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoN611 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoOp3 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoN610 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoOp2 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoN61 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.LabelControl66 = New DevExpress.XtraEditors.LabelControl()
        Me.SwitchPermisoN69 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.LabelControl123 = New DevExpress.XtraEditors.LabelControl()
        Me.SwitchPermisoN68 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.LabelControl65 = New DevExpress.XtraEditors.LabelControl()
        Me.SwitchPermisoN62 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoOp8 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoN63 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.LabelControl64 = New DevExpress.XtraEditors.LabelControl()
        Me.SwitchPermisoN64 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoSup8 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoN67 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.LabelControl63 = New DevExpress.XtraEditors.LabelControl()
        Me.SwitchPermisoN65 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.LabelControl134 = New DevExpress.XtraEditors.LabelControl()
        Me.SwitchPermisoN66 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoOp9 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoOp1 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoN512 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoSup9 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoN511 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.LabelControl149 = New DevExpress.XtraEditors.LabelControl()
        Me.SwitchPermisoN510 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoOp10 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoN51 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoSup10 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoN59 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.LabelControl162 = New DevExpress.XtraEditors.LabelControl()
        Me.SwitchPermisoN58 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoOp11 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoN52 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoSup11 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoN53 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.LabelControl33 = New DevExpress.XtraEditors.LabelControl()
        Me.SwitchPermisoN54 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoOp12 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoN57 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoSup12 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoN55 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoN46 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoN56 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoN45 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoN47 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoN412 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoN44 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoN411 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoN43 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoN410 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoN42 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoN41 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoN48 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoN49 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.LabelControl186 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl185 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl184 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl61 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl102 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl101 = New DevExpress.XtraEditors.LabelControl()
        Me.NPConfig_Notificaciones = New DevExpress.XtraBars.Navigation.NavigationPage()
        Me.GroupControl3 = New DevExpress.XtraEditors.GroupControl()
        Me.LabelControl16 = New DevExpress.XtraEditors.LabelControl()
        Me.txtConfigCredencialesTwilioNumber = New DevExpress.XtraEditors.TextEdit()
        Me.btnConfigGuardarTwilio = New DevExpress.XtraEditors.SimpleButton()
        Me.txtConfigCredencialesTwilioId = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl19 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl18 = New DevExpress.XtraEditors.LabelControl()
        Me.txtConfigCredencialesTwilioToken = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl69 = New DevExpress.XtraEditors.LabelControl()
        Me.cmdConfigGuardarEmails = New DevExpress.XtraEditors.SimpleButton()
        Me.GroupControl1 = New DevExpress.XtraEditors.GroupControl()
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl()
        Me.txtConfigCredencialesGmail = New DevExpress.XtraEditors.TextEdit()
        Me.btnConfigGuardarGmail = New DevExpress.XtraEditors.SimpleButton()
        Me.txtConfigCredencialesGmailPass = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl15 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl58 = New DevExpress.XtraEditors.LabelControl()
        Me.txtConfigNotEmail3 = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl55 = New DevExpress.XtraEditors.LabelControl()
        Me.txtConfigNotEmail2 = New DevExpress.XtraEditors.TextEdit()
        Me.txtConfigNotEmail1 = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl53 = New DevExpress.XtraEditors.LabelControl()
        Me.SwitchConfigNotSalInv = New DevExpress.XtraEditors.ToggleSwitch()
        Me.LabelControl164 = New DevExpress.XtraEditors.LabelControl()
        Me.SwitchConfigNotIngInv = New DevExpress.XtraEditors.ToggleSwitch()
        Me.LabelControl163 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl44 = New DevExpress.XtraEditors.LabelControl()
        Me.SwitchConfigNotVentas = New DevExpress.XtraEditors.ToggleSwitch()
        Me.LabelControl39 = New DevExpress.XtraEditors.LabelControl()
        Me.SwitchConfigNotCompras = New DevExpress.XtraEditors.ToggleSwitch()
        Me.LabelControl40 = New DevExpress.XtraEditors.LabelControl()
        Me.SwitchConfigNotProducto = New DevExpress.XtraEditors.ToggleSwitch()
        Me.LabelControl41 = New DevExpress.XtraEditors.LabelControl()
        Me.SwitchConfigNotVentaSinExistencia = New DevExpress.XtraEditors.ToggleSwitch()
        Me.LabelControl42 = New DevExpress.XtraEditors.LabelControl()
        Me.SwitchConfigNotLimiteCaja = New DevExpress.XtraEditors.ToggleSwitch()
        Me.LabelControl43 = New DevExpress.XtraEditors.LabelControl()
        Me.NPConfig_Empresas = New DevExpress.XtraBars.Navigation.NavigationPage()
        Me.btnConfigNuevaEmpresa = New DevExpress.XtraEditors.SimpleButton()
        Me.GridEmpresas = New DevExpress.XtraGrid.GridControl()
        Me.TileViewEmpresas = New DevExpress.XtraGrid.Views.Tile.TileView()
        Me.NPConfig_Usuarios = New DevExpress.XtraBars.Navigation.NavigationPage()
        Me.GridUsuarios = New DevExpress.XtraGrid.GridControl()
        Me.TileViewUsuarios = New DevExpress.XtraGrid.Views.Tile.TileView()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.GroupControl2 = New DevExpress.XtraEditors.GroupControl()
        Me.cmdUsuariosVerPass = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl98 = New DevExpress.XtraEditors.LabelControl()
        Me.cmbUsuariosNivel = New System.Windows.Forms.ComboBox()
        Me.LabelControl97 = New DevExpress.XtraEditors.LabelControl()
        Me.txtUsuariosEmail = New DevExpress.XtraEditors.TextEdit()
        Me.cmdUsuariosGuardar = New DevExpress.XtraEditors.SimpleButton()
        Me.txtUsuariosPass = New System.Windows.Forms.TextBox()
        Me.LabelControl96 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl95 = New DevExpress.XtraEditors.LabelControl()
        Me.txtUsuariosUsuario = New DevExpress.XtraEditors.TextEdit()
        Me.NP_CREDENCIALES = New DevExpress.XtraBars.Navigation.NavigationPage()
        Me.switchConfigPcConexionesRemotas = New DevExpress.XtraEditors.ToggleSwitch()
        Me.LabelControl8 = New DevExpress.XtraEditors.LabelControl()
        Me.GroupControl7 = New DevExpress.XtraEditors.GroupControl()
        Me.LabelControl109 = New DevExpress.XtraEditors.LabelControl()
        Me.cmbConfigClienteEnviaFel = New System.Windows.Forms.ComboBox()
        Me.LabelControl110 = New DevExpress.XtraEditors.LabelControl()
        Me.cmbConfigClienteTipoTomarDatos = New System.Windows.Forms.ComboBox()
        Me.LabelControl111 = New DevExpress.XtraEditors.LabelControl()
        Me.cmbConfigClienteTipoPrecio = New System.Windows.Forms.ComboBox()
        Me.cmbConfigClienteSerieFac = New System.Windows.Forms.ComboBox()
        Me.LabelControl112 = New DevExpress.XtraEditors.LabelControl()
        Me.cmbConfigClienteTipoProd = New System.Windows.Forms.ComboBox()
        Me.cmbConfigClienteCaja = New System.Windows.Forms.ComboBox()
        Me.LabelControl113 = New DevExpress.XtraEditors.LabelControl()
        Me.cmbConfigClienteSerieRecc = New System.Windows.Forms.ComboBox()
        Me.LabelControl114 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl115 = New DevExpress.XtraEditors.LabelControl()
        Me.cmbConfigClienteSerieCot = New System.Windows.Forms.ComboBox()
        Me.LabelControl116 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl118 = New DevExpress.XtraEditors.LabelControl()
        Me.cmbConfigClienteSerieTsSal = New System.Windows.Forms.ComboBox()
        Me.cmbConfigClienteSerieCom = New System.Windows.Forms.ComboBox()
        Me.LabelControl119 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl120 = New DevExpress.XtraEditors.LabelControl()
        Me.cmbConfigClienteSerieTsEnt = New System.Windows.Forms.ComboBox()
        Me.cmbConfigClienteSerieDev = New System.Windows.Forms.ComboBox()
        Me.LabelControl122 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl125 = New DevExpress.XtraEditors.LabelControl()
        Me.cmbConfigClienteSerieTbSal = New System.Windows.Forms.ComboBox()
        Me.cmbConfigClienteSerieFacInginv = New System.Windows.Forms.ComboBox()
        Me.LabelControl126 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl136 = New DevExpress.XtraEditors.LabelControl()
        Me.cmbConfigClienteSerieTbEnt = New System.Windows.Forms.ComboBox()
        Me.cmbConfigClienteSerieSalinv = New System.Windows.Forms.ComboBox()
        Me.LabelControl139 = New DevExpress.XtraEditors.LabelControl()
        Me.NavigationPage1 = New DevExpress.XtraBars.Navigation.NavigationPage()
        Me.ToggleSwitch1 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.LabelControl38 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl87 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl94 = New DevExpress.XtraEditors.LabelControl()
        Me.ComboBox1 = New System.Windows.Forms.ComboBox()
        Me.LabelControl99 = New DevExpress.XtraEditors.LabelControl()
        Me.ComboBox2 = New System.Windows.Forms.ComboBox()
        Me.ToggleSwitch2 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.LabelControl100 = New DevExpress.XtraEditors.LabelControl()
        Me.SimpleButton1 = New DevExpress.XtraEditors.SimpleButton()
        Me.TextEdit1 = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl104 = New DevExpress.XtraEditors.LabelControl()
        Me.ToggleSwitch3 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.LabelControl105 = New DevExpress.XtraEditors.LabelControl()
        Me.ToggleSwitch4 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.LabelControl106 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl107 = New DevExpress.XtraEditors.LabelControl()
        Me.ToggleSwitch5 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.LabelControl108 = New DevExpress.XtraEditors.LabelControl()
        Me.switchConfigClienteTipoCorteCaja = New DevExpress.XtraEditors.ToggleSwitch()
        Me.LabelControl92 = New DevExpress.XtraEditors.LabelControl()
        Me.switchConfigClienteTipoCobro = New DevExpress.XtraEditors.ToggleSwitch()
        Me.LabelControl88 = New DevExpress.XtraEditors.LabelControl()
        Me.btnConfigClienteUrlGuardar = New DevExpress.XtraEditors.SimpleButton()
        Me.txtConfigClienteUrl = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl32 = New DevExpress.XtraEditors.LabelControl()
        Me.switchConfigClienteRecordatorios = New DevExpress.XtraEditors.ToggleSwitch()
        Me.LabelControl31 = New DevExpress.XtraEditors.LabelControl()
        Me.switchConfigClienteHora = New DevExpress.XtraEditors.ToggleSwitch()
        Me.LabelControl30 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl28 = New DevExpress.XtraEditors.LabelControl()
        Me.switchConfigClienteModoPOS = New DevExpress.XtraEditors.ToggleSwitch()
        Me.LabelControl29 = New DevExpress.XtraEditors.LabelControl()
        Me.NPConfig_experto = New DevExpress.XtraBars.Navigation.NavigationPage()
        Me.GroupControl5 = New DevExpress.XtraEditors.GroupControl()
        Me.btnGenerarPlantillaProductos = New DevExpress.XtraEditors.SimpleButton()
        Me.btnConfigExperto_mayoreoa = New DevExpress.XtraEditors.SimpleButton()
        Me.btnConfigExperto_mayoreoc = New DevExpress.XtraEditors.SimpleButton()
        Me.btnConfigExperto_mayoreob = New DevExpress.XtraEditors.SimpleButton()
        Me.NPConfig_Permisos2 = New DevExpress.XtraBars.Navigation.NavigationPage()
        Me.LabelControl78 = New DevExpress.XtraEditors.LabelControl()
        Me.SwitchPermisoSup21 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoOp21 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoN521 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoN421 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoN621 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.btnConfigPermisosp1 = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl72 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl73 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl74 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl75 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl76 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl77 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl70 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl71 = New DevExpress.XtraEditors.LabelControl()
        Me.SwitchPermisoOp19 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoSup20 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoOp20 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoN419 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoSup19 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoN520 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoN420 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoN619 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoN519 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.SwitchPermisoN620 = New DevExpress.XtraEditors.ToggleSwitch()
        Me.LabelControl60 = New DevExpress.XtraEditors.LabelControl()
        Me.cmdConfigAtras = New DevExpress.XtraEditors.SimpleButton()
        Me.NP_POS = New DevExpress.XtraBars.Navigation.NavigationPage()
        Me.GridExportsGeneral = New DevExpress.XtraGrid.GridControl()
        Me.GridView1 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.LabelControl173 = New DevExpress.XtraEditors.LabelControl()
        Me.cmdPOSAtras = New DevExpress.XtraEditors.SimpleButton()
        Me.NP_GENERAL = New DevExpress.XtraBars.Navigation.NavigationPage()
        Me.btnGeneralAtras = New DevExpress.XtraEditors.SimpleButton()
        Me.NP_Login = New DevExpress.XtraBars.Navigation.NavigationPage()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.SimpleButton2 = New DevExpress.XtraEditors.SimpleButton()
        Me.btnModoRemoto = New DevExpress.XtraEditors.SimpleButton()
        Me.btnModoLocal = New DevExpress.XtraEditors.SimpleButton()
        Me.NavFrame_Login = New DevExpress.XtraBars.Navigation.NavigationFrame()
        Me.NP_Modo_Local = New DevExpress.XtraBars.Navigation.NavigationPage()
        Me.GroupControl4 = New DevExpress.XtraEditors.GroupControl()
        Me.btnRecargarEmpresasLocales = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl160 = New DevExpress.XtraEditors.LabelControl()
        Me.txtPass = New System.Windows.Forms.TextBox()
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl()
        Me.txtUser = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        Me.cmdIngresar = New DevExpress.XtraEditors.SimpleButton()
        Me.cmbLoginEmpresa = New System.Windows.Forms.ComboBox()
        Me.imgLogoPrinc = New System.Windows.Forms.PictureBox()
        Me.NP_Modo_Vpn = New DevExpress.XtraBars.Navigation.NavigationPage()
        Me.GroupControl8 = New DevExpress.XtraEditors.GroupControl()
        Me.btnLoginRecargarSucursales = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl7 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl4 = New DevExpress.XtraEditors.LabelControl()
        Me.PictureEdit2 = New DevExpress.XtraEditors.PictureEdit()
        Me.txtLoginVpnPass = New System.Windows.Forms.TextBox()
        Me.LabelControl5 = New DevExpress.XtraEditors.LabelControl()
        Me.txtLoginVpnUser = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl6 = New DevExpress.XtraEditors.LabelControl()
        Me.btnLoginVpnIniciar = New DevExpress.XtraEditors.SimpleButton()
        Me.cmbLoginVpnSede = New System.Windows.Forms.ComboBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.LabelControl86 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl85 = New DevExpress.XtraEditors.LabelControl()
        Me.btnConfigServer = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl135 = New DevExpress.XtraEditors.LabelControl()
        Me.lbTituloSistema = New DevExpress.XtraEditors.LabelControl()
        Me.cmdAnioProceso = New System.Windows.Forms.ComboBox()
        Me.LabelControl13 = New DevExpress.XtraEditors.LabelControl()
        Me.cmdMesProceso = New System.Windows.Forms.ComboBox()
        Me.TblBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.VENTASDataSetBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.VENTASDataSet = New Ares.VENTASDataSet()
        Me.TblProductosBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DSGeneral = New Ares.DSGeneral()
        Me.TblTempVentaBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TblBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.NotifyIcon1 = New System.Windows.Forms.NotifyIcon(Me.components)
        Me.BackgroundWorkerNotificacion = New System.ComponentModel.BackgroundWorker()
        Me.BackgroundWorkerCargar = New System.ComponentModel.BackgroundWorker()
        Me.RadMenProveedores = New DevExpress.XtraBars.Ribbon.RadialMenu(Me.components)
        Me.RadMenEmpresas = New DevExpress.XtraBars.Ribbon.RadialMenu(Me.components)
        Me.TimerRecordatorio = New System.Windows.Forms.Timer(Me.components)
        Me.BackgroundWorkerRecordatorios = New System.ComponentModel.BackgroundWorker()
        Me.BackstageViewButtonItem1 = New DevExpress.XtraBars.Ribbon.BackstageViewButtonItem()
        Me.TimerVoice = New System.Windows.Forms.Timer(Me.components)
        Me.PopupMenu1 = New DevExpress.XtraBars.PopupMenu(Me.components)
        Me.PaneMain = New DevExpress.XtraEditors.PanelControl()
        Me.DataSetInventarios1 = New Ares.DataSetInventarios()
        Me.TimerSync = New System.Windows.Forms.Timer(Me.components)
        Me.BackgroundWorkerSync = New System.ComponentModel.BackgroundWorker()
        Me.BgWorkerInicializar = New System.ComponentModel.BackgroundWorker()
        Me.TimerHora = New System.Windows.Forms.Timer(Me.components)
        Me.TimerBitacora = New System.Windows.Forms.Timer(Me.components)
        Me.BackgroundWorkerBitacora = New System.ComponentModel.BackgroundWorker()
        Me.AccordionControlElement22 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement23 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        Me.AccordionControlElement27 = New DevExpress.XtraBars.Navigation.AccordionControlElement()
        CType(Me.ribbonControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.NavigationFrame1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.NavigationFrame1.SuspendLayout()
        Me.NP_Inicio.SuspendLayout()
        CType(Me.SplitContainerControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SplitContainerControl1.Panel1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainerControl1.Panel1.SuspendLayout()
        CType(Me.SplitContainerControl1.Panel2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainerControl1.Panel2.SuspendLayout()
        Me.SplitContainerControl1.SuspendLayout()
        CType(Me.AccordionControlMenuGeneral, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.XtraTabControlTest, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.NP_Config.SuspendLayout()
        CType(Me.NavigationFrameConfig, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.NavigationFrameConfig.SuspendLayout()
        Me.NPConfig_Logo.SuspendLayout()
        CType(Me.imgLogo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.NP_GEN.SuspendLayout()
        CType(Me.txtConfigVencimientoMeses.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtConfigPorcentajeTarjeta.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchConfigClaveVendedor.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchConfigFormatoCorte.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchConfigConCre.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchImprimirTicket.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchConfigVerificaExistencia.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchConfigModoPOS.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchConfigInternet.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.NPConfig_Permisos.SuspendLayout()
        Me.XtraScrollableControl1.SuspendLayout()
        CType(Me.SwitchPermisoN618.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN518.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN418.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoSup18.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoOp18.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN617.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN517.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN417.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoSup17.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoOp17.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN616.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN516.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN416.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoSup16.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoOp16.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN615.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN515.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN415.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoSup15.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoOp15.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN614.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoSup5.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN514.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoSup4.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN414.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoSup14.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoSup3.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoOp14.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoOp6.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoSup2.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN613.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoSup6.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN513.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoSup1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN413.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoSup13.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoOp5.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoOp13.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoOp7.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoOp4.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN612.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoSup7.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN611.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoOp3.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN610.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoOp2.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN61.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN69.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN68.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN62.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoOp8.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN63.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN64.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoSup8.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN67.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN65.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN66.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoOp9.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoOp1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN512.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoSup9.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN511.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN510.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoOp10.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN51.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoSup10.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN59.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN58.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoOp11.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN52.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoSup11.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN53.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN54.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoOp12.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN57.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoSup12.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN55.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN46.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN56.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN45.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN47.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN412.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN44.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN411.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN43.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN410.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN42.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN41.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN48.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN49.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.NPConfig_Notificaciones.SuspendLayout()
        CType(Me.GroupControl3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl3.SuspendLayout()
        CType(Me.txtConfigCredencialesTwilioNumber.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtConfigCredencialesTwilioId.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtConfigCredencialesTwilioToken.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl1.SuspendLayout()
        CType(Me.txtConfigCredencialesGmail.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtConfigCredencialesGmailPass.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtConfigNotEmail3.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtConfigNotEmail2.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtConfigNotEmail1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchConfigNotSalInv.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchConfigNotIngInv.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchConfigNotVentas.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchConfigNotCompras.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchConfigNotProducto.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchConfigNotVentaSinExistencia.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchConfigNotLimiteCaja.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.NPConfig_Empresas.SuspendLayout()
        CType(Me.GridEmpresas, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TileViewEmpresas, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.NPConfig_Usuarios.SuspendLayout()
        CType(Me.GridUsuarios, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TileViewUsuarios, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl2.SuspendLayout()
        CType(Me.txtUsuariosEmail.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtUsuariosUsuario.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.NP_CREDENCIALES.SuspendLayout()
        CType(Me.switchConfigPcConexionesRemotas.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl7, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl7.SuspendLayout()
        Me.NavigationPage1.SuspendLayout()
        CType(Me.ToggleSwitch1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ToggleSwitch2.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TextEdit1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ToggleSwitch3.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ToggleSwitch4.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ToggleSwitch5.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.switchConfigClienteTipoCorteCaja.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.switchConfigClienteTipoCobro.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtConfigClienteUrl.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.switchConfigClienteRecordatorios.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.switchConfigClienteHora.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.switchConfigClienteModoPOS.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.NPConfig_experto.SuspendLayout()
        CType(Me.GroupControl5, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl5.SuspendLayout()
        Me.NPConfig_Permisos2.SuspendLayout()
        CType(Me.SwitchPermisoSup21.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoOp21.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN521.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN421.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN621.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoOp19.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoSup20.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoOp20.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN419.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoSup19.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN520.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN420.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN619.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN519.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchPermisoN620.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.NP_POS.SuspendLayout()
        CType(Me.GridExportsGeneral, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.NP_GENERAL.SuspendLayout()
        Me.NP_Login.SuspendLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.NavFrame_Login, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.NavFrame_Login.SuspendLayout()
        Me.NP_Modo_Local.SuspendLayout()
        CType(Me.GroupControl4, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl4.SuspendLayout()
        CType(Me.txtUser.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgLogoPrinc, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.NP_Modo_Vpn.SuspendLayout()
        CType(Me.GroupControl8, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl8.SuspendLayout()
        CType(Me.PictureEdit2.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtLoginVpnUser.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.VENTASDataSetBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.VENTASDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblProductosBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DSGeneral, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblTempVentaBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadMenProveedores, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadMenEmpresas, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PopupMenu1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PaneMain, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PaneMain.SuspendLayout()
        CType(Me.DataSetInventarios1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ribbonControl1
        '
        Me.ribbonControl1.ExpandCollapseItem.Id = 0
        Me.ribbonControl1.Items.AddRange(New DevExpress.XtraBars.BarItem() {Me.ribbonControl1.ExpandCollapseItem, Me.ribbonControl1.SearchEditItem, Me.BarButtonItemProductosEditar, Me.BarButtonItemProductosEliminar, Me.BarButtonItemProductosDeshabilitar, Me.BarButtonItemProductosVentas, Me.BarButtonItemCompras, Me.BarButtonItemProductosVerInfo, Me.BarButtonItemProductosKardex, Me.BarButtonItemClientesVerInfo, Me.BarButtonItemClientesEditar, Me.BarButtonItemClientesVentasMes, Me.BarButtonItemClientesCalificar, Me.BarButtonItemClientesEliminar, Me.BarButtonItemVendedoresEditar, Me.BarButtonItemHabilitar, Me.BarButtonItemEliminar, Me.BarButRadMenListadosImprimir, Me.BarButRadMenListadosAnular, Me.BarButRadMenListadosEditar, Me.BarButRadMenListadosEliminar, Me.BarButRadMenListadosMarcar, Me.cmdRadMenProveedoresInfo, Me.BarButtonItem2, Me.cmdRadMenProveedoresCompras, Me.cmdRadMenProveedoresEliminar, Me.cmdRadMenProveedoresEditar, Me.cmdRadMenEditar, Me.cmdRadMenEliminar, Me.cmdRadMenMantenimientosEditar, Me.cmdRadMenMantenimientosEliminar, Me.BarButRadMenListadosEmail, Me.BarButtonItemProductosCambiar, Me.SkinRibbonGallery, Me.BarButRadMenListadosObsMarca, Me.SkinRibbonGalleryBarItem1, Me.SkinRibbonGalleryBarItem2})
        Me.ribbonControl1.Location = New System.Drawing.Point(0, 0)
        Me.ribbonControl1.MaxItemId = 3
        Me.ribbonControl1.Name = "ribbonControl1"
        Me.ribbonControl1.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonControlStyle.Office2010
        Me.ribbonControl1.Size = New System.Drawing.Size(1384, 31)
        Me.ribbonControl1.StatusBar = Me.RibbonStatusBar1
        '
        'BarButtonItemProductosEditar
        '
        Me.BarButtonItemProductosEditar.Caption = "Editar"
        Me.BarButtonItemProductosEditar.CloseRadialMenuOnItemClick = True
        Me.BarButtonItemProductosEditar.Id = 1
        Me.BarButtonItemProductosEditar.ImageOptions.Image = CType(resources.GetObject("BarButtonItemProductosEditar.ImageOptions.Image"), System.Drawing.Image)
        Me.BarButtonItemProductosEditar.Name = "BarButtonItemProductosEditar"
        '
        'BarButtonItemProductosEliminar
        '
        Me.BarButtonItemProductosEliminar.Caption = "Eliminar"
        Me.BarButtonItemProductosEliminar.CloseRadialMenuOnItemClick = True
        Me.BarButtonItemProductosEliminar.Id = 2
        Me.BarButtonItemProductosEliminar.ImageOptions.Image = CType(resources.GetObject("BarButtonItemProductosEliminar.ImageOptions.Image"), System.Drawing.Image)
        Me.BarButtonItemProductosEliminar.Name = "BarButtonItemProductosEliminar"
        '
        'BarButtonItemProductosDeshabilitar
        '
        Me.BarButtonItemProductosDeshabilitar.Caption = "Deshabilitar"
        Me.BarButtonItemProductosDeshabilitar.CloseRadialMenuOnItemClick = True
        Me.BarButtonItemProductosDeshabilitar.Id = 3
        Me.BarButtonItemProductosDeshabilitar.ImageOptions.Image = CType(resources.GetObject("BarButtonItemProductosDeshabilitar.ImageOptions.Image"), System.Drawing.Image)
        Me.BarButtonItemProductosDeshabilitar.Name = "BarButtonItemProductosDeshabilitar"
        '
        'BarButtonItemProductosVentas
        '
        Me.BarButtonItemProductosVentas.Caption = "Ventas del Mes"
        Me.BarButtonItemProductosVentas.CloseRadialMenuOnItemClick = True
        Me.BarButtonItemProductosVentas.Id = 4
        Me.BarButtonItemProductosVentas.ImageOptions.Image = CType(resources.GetObject("BarButtonItemProductosVentas.ImageOptions.Image"), System.Drawing.Image)
        Me.BarButtonItemProductosVentas.Name = "BarButtonItemProductosVentas"
        '
        'BarButtonItemCompras
        '
        Me.BarButtonItemCompras.Caption = "Compras del Mes"
        Me.BarButtonItemCompras.CloseRadialMenuOnItemClick = True
        Me.BarButtonItemCompras.Id = 5
        Me.BarButtonItemCompras.ImageOptions.Image = CType(resources.GetObject("BarButtonItemCompras.ImageOptions.Image"), System.Drawing.Image)
        Me.BarButtonItemCompras.Name = "BarButtonItemCompras"
        Me.BarButtonItemCompras.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        '
        'BarButtonItemProductosVerInfo
        '
        Me.BarButtonItemProductosVerInfo.Caption = "Ver Información"
        Me.BarButtonItemProductosVerInfo.CloseRadialMenuOnItemClick = True
        Me.BarButtonItemProductosVerInfo.Id = 6
        Me.BarButtonItemProductosVerInfo.ImageOptions.Image = CType(resources.GetObject("BarButtonItemProductosVerInfo.ImageOptions.Image"), System.Drawing.Image)
        Me.BarButtonItemProductosVerInfo.Name = "BarButtonItemProductosVerInfo"
        '
        'BarButtonItemProductosKardex
        '
        Me.BarButtonItemProductosKardex.Caption = "Ver Kardex del Año"
        Me.BarButtonItemProductosKardex.CloseRadialMenuOnItemClick = True
        Me.BarButtonItemProductosKardex.Id = 7
        Me.BarButtonItemProductosKardex.ImageOptions.Image = CType(resources.GetObject("BarButtonItemProductosKardex.ImageOptions.Image"), System.Drawing.Image)
        Me.BarButtonItemProductosKardex.Name = "BarButtonItemProductosKardex"
        '
        'BarButtonItemClientesVerInfo
        '
        Me.BarButtonItemClientesVerInfo.Caption = "Ver Información"
        Me.BarButtonItemClientesVerInfo.CloseRadialMenuOnItemClick = True
        Me.BarButtonItemClientesVerInfo.Id = 8
        Me.BarButtonItemClientesVerInfo.ImageOptions.Image = CType(resources.GetObject("BarButtonItemClientesVerInfo.ImageOptions.Image"), System.Drawing.Image)
        Me.BarButtonItemClientesVerInfo.Name = "BarButtonItemClientesVerInfo"
        '
        'BarButtonItemClientesEditar
        '
        Me.BarButtonItemClientesEditar.Caption = "Editar"
        Me.BarButtonItemClientesEditar.CloseRadialMenuOnItemClick = True
        Me.BarButtonItemClientesEditar.Id = 9
        Me.BarButtonItemClientesEditar.ImageOptions.Image = CType(resources.GetObject("BarButtonItemClientesEditar.ImageOptions.Image"), System.Drawing.Image)
        Me.BarButtonItemClientesEditar.Name = "BarButtonItemClientesEditar"
        '
        'BarButtonItemClientesVentasMes
        '
        Me.BarButtonItemClientesVentasMes.Caption = "Ventas del Año"
        Me.BarButtonItemClientesVentasMes.CloseRadialMenuOnItemClick = True
        Me.BarButtonItemClientesVentasMes.Id = 10
        Me.BarButtonItemClientesVentasMes.ImageOptions.Image = CType(resources.GetObject("BarButtonItemClientesVentasMes.ImageOptions.Image"), System.Drawing.Image)
        Me.BarButtonItemClientesVentasMes.Name = "BarButtonItemClientesVentasMes"
        '
        'BarButtonItemClientesCalificar
        '
        Me.BarButtonItemClientesCalificar.Caption = "Hab/DesHabiltar"
        Me.BarButtonItemClientesCalificar.CloseRadialMenuOnItemClick = True
        Me.BarButtonItemClientesCalificar.Id = 11
        Me.BarButtonItemClientesCalificar.ImageOptions.Image = CType(resources.GetObject("BarButtonItemClientesCalificar.ImageOptions.Image"), System.Drawing.Image)
        Me.BarButtonItemClientesCalificar.Name = "BarButtonItemClientesCalificar"
        '
        'BarButtonItemClientesEliminar
        '
        Me.BarButtonItemClientesEliminar.Caption = "Eliminar"
        Me.BarButtonItemClientesEliminar.CloseRadialMenuOnItemClick = True
        Me.BarButtonItemClientesEliminar.Id = 12
        Me.BarButtonItemClientesEliminar.ImageOptions.Image = CType(resources.GetObject("BarButtonItemClientesEliminar.ImageOptions.Image"), System.Drawing.Image)
        Me.BarButtonItemClientesEliminar.Name = "BarButtonItemClientesEliminar"
        '
        'BarButtonItemVendedoresEditar
        '
        Me.BarButtonItemVendedoresEditar.Caption = "Editar"
        Me.BarButtonItemVendedoresEditar.CloseRadialMenuOnItemClick = True
        Me.BarButtonItemVendedoresEditar.Id = 13
        Me.BarButtonItemVendedoresEditar.ImageOptions.Image = CType(resources.GetObject("BarButtonItemVendedoresEditar.ImageOptions.Image"), System.Drawing.Image)
        Me.BarButtonItemVendedoresEditar.Name = "BarButtonItemVendedoresEditar"
        '
        'BarButtonItemHabilitar
        '
        Me.BarButtonItemHabilitar.Caption = "Habilitar/Deshabilitar"
        Me.BarButtonItemHabilitar.CloseRadialMenuOnItemClick = True
        Me.BarButtonItemHabilitar.Id = 14
        Me.BarButtonItemHabilitar.ImageOptions.Image = CType(resources.GetObject("BarButtonItemHabilitar.ImageOptions.Image"), System.Drawing.Image)
        Me.BarButtonItemHabilitar.Name = "BarButtonItemHabilitar"
        '
        'BarButtonItemEliminar
        '
        Me.BarButtonItemEliminar.Caption = "Eliminar"
        Me.BarButtonItemEliminar.CloseRadialMenuOnItemClick = True
        Me.BarButtonItemEliminar.Id = 15
        Me.BarButtonItemEliminar.ImageOptions.Image = CType(resources.GetObject("BarButtonItemEliminar.ImageOptions.Image"), System.Drawing.Image)
        Me.BarButtonItemEliminar.Name = "BarButtonItemEliminar"
        '
        'BarButRadMenListadosImprimir
        '
        Me.BarButRadMenListadosImprimir.Caption = "Re-Imprimir"
        Me.BarButRadMenListadosImprimir.CloseRadialMenuOnItemClick = True
        Me.BarButRadMenListadosImprimir.Id = 16
        Me.BarButRadMenListadosImprimir.ImageOptions.Image = CType(resources.GetObject("BarButRadMenListadosImprimir.ImageOptions.Image"), System.Drawing.Image)
        Me.BarButRadMenListadosImprimir.Name = "BarButRadMenListadosImprimir"
        '
        'BarButRadMenListadosAnular
        '
        Me.BarButRadMenListadosAnular.Caption = "Anular"
        Me.BarButRadMenListadosAnular.CloseRadialMenuOnItemClick = True
        Me.BarButRadMenListadosAnular.Id = 17
        Me.BarButRadMenListadosAnular.ImageOptions.Image = CType(resources.GetObject("BarButRadMenListadosAnular.ImageOptions.Image"), System.Drawing.Image)
        Me.BarButRadMenListadosAnular.Name = "BarButRadMenListadosAnular"
        '
        'BarButRadMenListadosEditar
        '
        Me.BarButRadMenListadosEditar.Caption = "Editar"
        Me.BarButRadMenListadosEditar.CloseRadialMenuOnItemClick = True
        Me.BarButRadMenListadosEditar.Enabled = False
        Me.BarButRadMenListadosEditar.Id = 18
        Me.BarButRadMenListadosEditar.ImageOptions.Image = CType(resources.GetObject("BarButRadMenListadosEditar.ImageOptions.Image"), System.Drawing.Image)
        Me.BarButRadMenListadosEditar.Name = "BarButRadMenListadosEditar"
        '
        'BarButRadMenListadosEliminar
        '
        Me.BarButRadMenListadosEliminar.Caption = "Eliminar"
        Me.BarButRadMenListadosEliminar.CloseRadialMenuOnItemClick = True
        Me.BarButRadMenListadosEliminar.Id = 19
        Me.BarButRadMenListadosEliminar.ImageOptions.Image = CType(resources.GetObject("BarButRadMenListadosEliminar.ImageOptions.Image"), System.Drawing.Image)
        Me.BarButRadMenListadosEliminar.Name = "BarButRadMenListadosEliminar"
        '
        'BarButRadMenListadosMarcar
        '
        Me.BarButRadMenListadosMarcar.Caption = "Marcar"
        Me.BarButRadMenListadosMarcar.CloseRadialMenuOnItemClick = True
        Me.BarButRadMenListadosMarcar.Id = 20
        Me.BarButRadMenListadosMarcar.ImageOptions.Image = CType(resources.GetObject("BarButRadMenListadosMarcar.ImageOptions.Image"), System.Drawing.Image)
        Me.BarButRadMenListadosMarcar.Name = "BarButRadMenListadosMarcar"
        '
        'cmdRadMenProveedoresInfo
        '
        Me.cmdRadMenProveedoresInfo.Caption = "Ver Información"
        Me.cmdRadMenProveedoresInfo.CloseRadialMenuOnItemClick = True
        Me.cmdRadMenProveedoresInfo.Id = 21
        Me.cmdRadMenProveedoresInfo.ImageOptions.Image = CType(resources.GetObject("cmdRadMenProveedoresInfo.ImageOptions.Image"), System.Drawing.Image)
        Me.cmdRadMenProveedoresInfo.Name = "cmdRadMenProveedoresInfo"
        '
        'BarButtonItem2
        '
        Me.BarButtonItem2.Caption = "Editar"
        Me.BarButtonItem2.CloseRadialMenuOnItemClick = True
        Me.BarButtonItem2.Id = 22
        Me.BarButtonItem2.ImageOptions.Image = CType(resources.GetObject("BarButtonItem2.ImageOptions.Image"), System.Drawing.Image)
        Me.BarButtonItem2.Name = "BarButtonItem2"
        '
        'cmdRadMenProveedoresCompras
        '
        Me.cmdRadMenProveedoresCompras.Caption = "Compras del Mes"
        Me.cmdRadMenProveedoresCompras.CloseRadialMenuOnItemClick = True
        Me.cmdRadMenProveedoresCompras.Id = 23
        Me.cmdRadMenProveedoresCompras.ImageOptions.Image = CType(resources.GetObject("cmdRadMenProveedoresCompras.ImageOptions.Image"), System.Drawing.Image)
        Me.cmdRadMenProveedoresCompras.Name = "cmdRadMenProveedoresCompras"
        '
        'cmdRadMenProveedoresEliminar
        '
        Me.cmdRadMenProveedoresEliminar.Caption = "Eliminar"
        Me.cmdRadMenProveedoresEliminar.CloseRadialMenuOnItemClick = True
        Me.cmdRadMenProveedoresEliminar.Id = 24
        Me.cmdRadMenProveedoresEliminar.ImageOptions.Image = CType(resources.GetObject("cmdRadMenProveedoresEliminar.ImageOptions.Image"), System.Drawing.Image)
        Me.cmdRadMenProveedoresEliminar.Name = "cmdRadMenProveedoresEliminar"
        '
        'cmdRadMenProveedoresEditar
        '
        Me.cmdRadMenProveedoresEditar.Caption = "Editar"
        Me.cmdRadMenProveedoresEditar.CloseRadialMenuOnItemClick = True
        Me.cmdRadMenProveedoresEditar.Id = 25
        Me.cmdRadMenProveedoresEditar.ImageOptions.Image = CType(resources.GetObject("cmdRadMenProveedoresEditar.ImageOptions.Image"), System.Drawing.Image)
        Me.cmdRadMenProveedoresEditar.Name = "cmdRadMenProveedoresEditar"
        '
        'cmdRadMenEditar
        '
        Me.cmdRadMenEditar.Caption = "Editar"
        Me.cmdRadMenEditar.CloseRadialMenuOnItemClick = True
        Me.cmdRadMenEditar.Id = 26
        Me.cmdRadMenEditar.ImageOptions.Image = CType(resources.GetObject("cmdRadMenEditar.ImageOptions.Image"), System.Drawing.Image)
        Me.cmdRadMenEditar.Name = "cmdRadMenEditar"
        '
        'cmdRadMenEliminar
        '
        Me.cmdRadMenEliminar.Caption = "Eliminar"
        Me.cmdRadMenEliminar.CloseRadialMenuOnItemClick = True
        Me.cmdRadMenEliminar.Id = 27
        Me.cmdRadMenEliminar.ImageOptions.Image = CType(resources.GetObject("cmdRadMenEliminar.ImageOptions.Image"), System.Drawing.Image)
        Me.cmdRadMenEliminar.Name = "cmdRadMenEliminar"
        '
        'cmdRadMenMantenimientosEditar
        '
        Me.cmdRadMenMantenimientosEditar.Caption = "Editar"
        Me.cmdRadMenMantenimientosEditar.CloseRadialMenuOnItemClick = True
        Me.cmdRadMenMantenimientosEditar.Id = 28
        Me.cmdRadMenMantenimientosEditar.ImageOptions.Image = CType(resources.GetObject("cmdRadMenMantenimientosEditar.ImageOptions.Image"), System.Drawing.Image)
        Me.cmdRadMenMantenimientosEditar.Name = "cmdRadMenMantenimientosEditar"
        '
        'cmdRadMenMantenimientosEliminar
        '
        Me.cmdRadMenMantenimientosEliminar.Caption = "Eliminar"
        Me.cmdRadMenMantenimientosEliminar.CloseRadialMenuOnItemClick = True
        Me.cmdRadMenMantenimientosEliminar.Id = 29
        Me.cmdRadMenMantenimientosEliminar.ImageOptions.Image = CType(resources.GetObject("cmdRadMenMantenimientosEliminar.ImageOptions.Image"), System.Drawing.Image)
        Me.cmdRadMenMantenimientosEliminar.Name = "cmdRadMenMantenimientosEliminar"
        '
        'BarButRadMenListadosEmail
        '
        Me.BarButRadMenListadosEmail.Caption = "Enviar por Email"
        Me.BarButRadMenListadosEmail.CloseRadialMenuOnItemClick = True
        Me.BarButRadMenListadosEmail.Enabled = False
        Me.BarButRadMenListadosEmail.Id = 30
        Me.BarButRadMenListadosEmail.ImageOptions.Image = CType(resources.GetObject("BarButRadMenListadosEmail.ImageOptions.Image"), System.Drawing.Image)
        Me.BarButRadMenListadosEmail.Name = "BarButRadMenListadosEmail"
        '
        'BarButtonItemProductosCambiar
        '
        Me.BarButtonItemProductosCambiar.Caption = "Cambiar Código"
        Me.BarButtonItemProductosCambiar.CloseRadialMenuOnItemClick = True
        Me.BarButtonItemProductosCambiar.Id = 31
        Me.BarButtonItemProductosCambiar.ImageOptions.Image = CType(resources.GetObject("BarButtonItemProductosCambiar.ImageOptions.Image"), System.Drawing.Image)
        Me.BarButtonItemProductosCambiar.Name = "BarButtonItemProductosCambiar"
        '
        'SkinRibbonGallery
        '
        Me.SkinRibbonGallery.Caption = "Skins"
        Me.SkinRibbonGallery.Id = 32
        Me.SkinRibbonGallery.ImageOptions.Image = CType(resources.GetObject("SkinRibbonGallery.ImageOptions.Image"), System.Drawing.Image)
        Me.SkinRibbonGallery.Name = "SkinRibbonGallery"
        '
        'BarButRadMenListadosObsMarca
        '
        Me.BarButRadMenListadosObsMarca.Caption = "Nota de la Marca"
        Me.BarButRadMenListadosObsMarca.CloseRadialMenuOnItemClick = True
        Me.BarButRadMenListadosObsMarca.Id = 33
        Me.BarButRadMenListadosObsMarca.ImageOptions.Image = CType(resources.GetObject("BarButRadMenListadosObsMarca.ImageOptions.Image"), System.Drawing.Image)
        Me.BarButRadMenListadosObsMarca.Name = "BarButRadMenListadosObsMarca"
        '
        'SkinRibbonGalleryBarItem1
        '
        Me.SkinRibbonGalleryBarItem1.Caption = "Skins"
        Me.SkinRibbonGalleryBarItem1.Id = 1
        Me.SkinRibbonGalleryBarItem1.ImageOptions.Image = CType(resources.GetObject("SkinRibbonGalleryBarItem1.ImageOptions.Image"), System.Drawing.Image)
        Me.SkinRibbonGalleryBarItem1.Name = "SkinRibbonGalleryBarItem1"
        '
        'SkinRibbonGalleryBarItem2
        '
        Me.SkinRibbonGalleryBarItem2.Caption = "SKINS"
        Me.SkinRibbonGalleryBarItem2.Id = 2
        Me.SkinRibbonGalleryBarItem2.ImageOptions.Image = CType(resources.GetObject("SkinRibbonGalleryBarItem2.ImageOptions.Image"), System.Drawing.Image)
        Me.SkinRibbonGalleryBarItem2.Name = "SkinRibbonGalleryBarItem2"
        '
        'RibbonStatusBar2
        '
        Me.RibbonStatusBar2.ItemLinks.Add(Me.SkinRibbonGalleryBarItem1)
        Me.RibbonStatusBar2.Location = New System.Drawing.Point(0, 725)
        Me.RibbonStatusBar2.Name = "RibbonStatusBar2"
        Me.RibbonStatusBar2.Ribbon = Me.ribbonControl1
        Me.RibbonStatusBar2.Size = New System.Drawing.Size(1380, 30)
        '
        'RibbonStatusBar1
        '
        Me.RibbonStatusBar1.ItemLinks.Add(Me.SkinRibbonGalleryBarItem2)
        Me.RibbonStatusBar1.Location = New System.Drawing.Point(0, 725)
        Me.RibbonStatusBar1.Name = "RibbonStatusBar1"
        Me.RibbonStatusBar1.Ribbon = Me.ribbonControl1
        Me.RibbonStatusBar1.Size = New System.Drawing.Size(1380, 30)
        '
        'DefaultLookAndFeel1
        '
        Me.DefaultLookAndFeel1.LookAndFeel.SkinName = "McSkin"
        '
        'NavigationFrame1
        '
        Me.NavigationFrame1.Controls.Add(Me.NP_Inicio)
        Me.NavigationFrame1.Controls.Add(Me.NP_Config)
        Me.NavigationFrame1.Controls.Add(Me.NP_POS)
        Me.NavigationFrame1.Controls.Add(Me.NP_GENERAL)
        Me.NavigationFrame1.Controls.Add(Me.NP_Login)
        Me.NavigationFrame1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.NavigationFrame1.Location = New System.Drawing.Point(2, 2)
        Me.NavigationFrame1.Name = "NavigationFrame1"
        Me.NavigationFrame1.Pages.AddRange(New DevExpress.XtraBars.Navigation.NavigationPageBase() {Me.NP_Login, Me.NP_Inicio, Me.NP_Config, Me.NP_POS, Me.NP_GENERAL})
        Me.NavigationFrame1.SelectedPage = Me.NP_Login
        Me.NavigationFrame1.Size = New System.Drawing.Size(1380, 755)
        Me.NavigationFrame1.TabIndex = 1
        Me.NavigationFrame1.Text = "NavigationFrame1"
        Me.NavigationFrame1.TransitionAnimationProperties.FrameCount = 500
        Me.NavigationFrame1.TransitionAnimationProperties.FrameInterval = 5000
        '
        'NP_Inicio
        '
        Me.NP_Inicio.Controls.Add(Me.SplitContainerControl1)
        Me.NP_Inicio.Controls.Add(Me.LbMesProceso)
        Me.NP_Inicio.Controls.Add(Me.LabelControl59)
        Me.NP_Inicio.Controls.Add(Me.RibbonStatusBar1)
        Me.NP_Inicio.Name = "NP_Inicio"
        Me.NP_Inicio.Size = New System.Drawing.Size(1380, 755)
        '
        'SplitContainerControl1
        '
        Me.SplitContainerControl1.CollapsePanel = DevExpress.XtraEditors.SplitCollapsePanel.Panel1
        Me.SplitContainerControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainerControl1.IsSplitterFixed = True
        Me.SplitContainerControl1.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainerControl1.Name = "SplitContainerControl1"
        '
        'SplitContainerControl1.Panel1
        '
        Me.SplitContainerControl1.Panel1.Controls.Add(Me.AccordionControlMenuGeneral)
        Me.SplitContainerControl1.Panel1.Text = "Panel1"
        '
        'SplitContainerControl1.Panel2
        '
        Me.SplitContainerControl1.Panel2.Controls.Add(Me.XtraTabControlTest)
        Me.SplitContainerControl1.Panel2.Text = "Panel2"
        Me.SplitContainerControl1.Size = New System.Drawing.Size(1380, 725)
        Me.SplitContainerControl1.SplitterPosition = 188
        Me.SplitContainerControl1.TabIndex = 275
        Me.SplitContainerControl1.Text = "SplitContainerControl1"
        '
        'AccordionControlMenuGeneral
        '
        Me.AccordionControlMenuGeneral.Cursor = System.Windows.Forms.Cursors.Hand
        Me.AccordionControlMenuGeneral.Dock = System.Windows.Forms.DockStyle.Fill
        Me.AccordionControlMenuGeneral.Elements.AddRange(New DevExpress.XtraBars.Navigation.AccordionControlElement() {Me.AccordionControlElement55, Me.AccordionControlElement1, Me.AccordionControlElement2, Me.AccordionControlElement41, Me.AccordionControlElement3, Me.AccordionControlElement4, Me.AccordionControlElement10, Me.AccordionControlElement53})
        Me.AccordionControlMenuGeneral.Location = New System.Drawing.Point(0, 0)
        Me.AccordionControlMenuGeneral.Name = "AccordionControlMenuGeneral"
        Me.AccordionControlMenuGeneral.Size = New System.Drawing.Size(188, 725)
        Me.AccordionControlMenuGeneral.TabIndex = 273
        '
        'AccordionControlElement55
        '
        Me.AccordionControlElement55.Elements.AddRange(New DevExpress.XtraBars.Navigation.AccordionControlElement() {Me.AccordionControlElement56, Me.AccordionControlElement57, Me.AccordionControlElement58, Me.AccordionControlElement59, Me.AccordionControlElement30, Me.AccordionControlElement60, Me.AccordionControlElement7})
        Me.AccordionControlElement55.Expanded = True
        Me.AccordionControlElement55.Name = "AccordionControlElement55"
        Me.AccordionControlElement55.Text = "DIGITADORES"
        '
        'AccordionControlElement56
        '
        Me.AccordionControlElement56.ImageOptions.Image = CType(resources.GetObject("AccordionControlElement56.ImageOptions.Image"), System.Drawing.Image)
        Me.AccordionControlElement56.Name = "AccordionControlElement56"
        Me.AccordionControlElement56.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item
        Me.AccordionControlElement56.Tag = "ONLINE_PREVENTAS"
        Me.AccordionControlElement56.Text = "GESTIONES EN LINEA"
        '
        'AccordionControlElement57
        '
        Me.AccordionControlElement57.ImageOptions.Image = CType(resources.GetObject("AccordionControlElement57.ImageOptions.Image"), System.Drawing.Image)
        Me.AccordionControlElement57.Name = "AccordionControlElement57"
        Me.AccordionControlElement57.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item
        Me.AccordionControlElement57.Tag = "EMBARQUES"
        Me.AccordionControlElement57.Text = "EMBARQUES"
        '
        'AccordionControlElement58
        '
        Me.AccordionControlElement58.ImageOptions.Image = CType(resources.GetObject("AccordionControlElement58.ImageOptions.Image"), System.Drawing.Image)
        Me.AccordionControlElement58.Name = "AccordionControlElement58"
        Me.AccordionControlElement58.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item
        Me.AccordionControlElement58.Tag = "VENTAS"
        Me.AccordionControlElement58.Text = "FACTURACIÓN(VENTAS)"
        '
        'AccordionControlElement59
        '
        Me.AccordionControlElement59.ImageOptions.Image = CType(resources.GetObject("AccordionControlElement59.ImageOptions.Image"), System.Drawing.Image)
        Me.AccordionControlElement59.Name = "AccordionControlElement59"
        Me.AccordionControlElement59.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item
        Me.AccordionControlElement59.Tag = "DEVOLUCIONES"
        Me.AccordionControlElement59.Text = "DEVOLUCIONES"
        '
        'AccordionControlElement30
        '
        Me.AccordionControlElement30.ImageOptions.Image = CType(resources.GetObject("AccordionControlElement30.ImageOptions.Image"), System.Drawing.Image)
        Me.AccordionControlElement30.Name = "AccordionControlElement30"
        Me.AccordionControlElement30.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item
        Me.AccordionControlElement30.Tag = "BODEGA_DEVOLUCION"
        Me.AccordionControlElement30.Text = "DEVOLUCIÓN BODEGA"
        '
        'AccordionControlElement60
        '
        Me.AccordionControlElement60.ImageOptions.Image = CType(resources.GetObject("AccordionControlElement60.ImageOptions.Image"), System.Drawing.Image)
        Me.AccordionControlElement60.Name = "AccordionControlElement60"
        Me.AccordionControlElement60.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item
        Me.AccordionControlElement60.Tag = "MENU"
        Me.AccordionControlElement60.Text = "DASHBOARD INICIO"
        '
        'AccordionControlElement7
        '
        Me.AccordionControlElement7.ImageOptions.Image = CType(resources.GetObject("AccordionControlElement7.ImageOptions.Image"), System.Drawing.Image)
        Me.AccordionControlElement7.Name = "AccordionControlElement7"
        Me.AccordionControlElement7.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item
        Me.AccordionControlElement7.Tag = "ACTUALIZAR_INVENTARIO"
        Me.AccordionControlElement7.Text = "ACTUALIZAR INVENTARIO"
        '
        'AccordionControlElement1
        '
        Me.AccordionControlElement1.Elements.AddRange(New DevExpress.XtraBars.Navigation.AccordionControlElement() {Me.AccordionControlElement5, Me.AccordionControlElement6, Me.AccordionControlElement8, Me.AccordionControlElement9, Me.AccordionControlElement45, Me.AccordionControlElement16, Me.AccordionControlElement12, Me.AccordionControlElement13, Me.AccordionControlElement14, Me.AccordionControlElement15, Me.AccordionControlElement48, Me.AccordionControlElement29})
        Me.AccordionControlElement1.Name = "AccordionControlElement1"
        Me.AccordionControlElement1.Text = "OPERACIONES"
        '
        'AccordionControlElement5
        '
        Me.AccordionControlElement5.ImageOptions.Image = CType(resources.GetObject("AccordionControlElement5.ImageOptions.Image"), System.Drawing.Image)
        Me.AccordionControlElement5.Name = "AccordionControlElement5"
        Me.AccordionControlElement5.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item
        Me.AccordionControlElement5.Tag = "VENTAS"
        Me.AccordionControlElement5.Text = "VENTAS"
        '
        'AccordionControlElement6
        '
        Me.AccordionControlElement6.ImageOptions.Image = CType(resources.GetObject("AccordionControlElement6.ImageOptions.Image"), System.Drawing.Image)
        Me.AccordionControlElement6.Name = "AccordionControlElement6"
        Me.AccordionControlElement6.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item
        Me.AccordionControlElement6.Tag = "DEVOLUCIONES"
        Me.AccordionControlElement6.Text = "DEVOLUCIONES"
        '
        'AccordionControlElement8
        '
        Me.AccordionControlElement8.ImageOptions.Image = CType(resources.GetObject("AccordionControlElement8.ImageOptions.Image"), System.Drawing.Image)
        Me.AccordionControlElement8.Name = "AccordionControlElement8"
        Me.AccordionControlElement8.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item
        Me.AccordionControlElement8.Tag = "GASTOS"
        Me.AccordionControlElement8.Text = "GASTOS"
        '
        'AccordionControlElement9
        '
        Me.AccordionControlElement9.ImageOptions.Image = CType(resources.GetObject("AccordionControlElement9.ImageOptions.Image"), System.Drawing.Image)
        Me.AccordionControlElement9.Name = "AccordionControlElement9"
        Me.AccordionControlElement9.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item
        Me.AccordionControlElement9.Tag = "COMPRAS"
        Me.AccordionControlElement9.Text = "COMPRAS"
        '
        'AccordionControlElement45
        '
        Me.AccordionControlElement45.ImageOptions.Image = CType(resources.GetObject("AccordionControlElement45.ImageOptions.Image"), System.Drawing.Image)
        Me.AccordionControlElement45.Name = "AccordionControlElement45"
        Me.AccordionControlElement45.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item
        Me.AccordionControlElement45.Tag = "ORDENCOMPRA"
        Me.AccordionControlElement45.Text = "ORDEN DE COMPRA"
        '
        'AccordionControlElement16
        '
        Me.AccordionControlElement16.ImageOptions.Image = CType(resources.GetObject("AccordionControlElement16.ImageOptions.Image"), System.Drawing.Image)
        Me.AccordionControlElement16.Name = "AccordionControlElement16"
        Me.AccordionControlElement16.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item
        Me.AccordionControlElement16.Tag = "BANCOS"
        Me.AccordionControlElement16.Text = "MOVIMIENTOS BANCO"
        '
        'AccordionControlElement12
        '
        Me.AccordionControlElement12.ImageOptions.Image = CType(resources.GetObject("AccordionControlElement12.ImageOptions.Image"), System.Drawing.Image)
        Me.AccordionControlElement12.Name = "AccordionControlElement12"
        Me.AccordionControlElement12.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item
        Me.AccordionControlElement12.Tag = "CXC"
        Me.AccordionControlElement12.Text = "CUENTAS POR COBRAR"
        '
        'AccordionControlElement13
        '
        Me.AccordionControlElement13.ImageOptions.Image = CType(resources.GetObject("AccordionControlElement13.ImageOptions.Image"), System.Drawing.Image)
        Me.AccordionControlElement13.Name = "AccordionControlElement13"
        Me.AccordionControlElement13.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item
        Me.AccordionControlElement13.Tag = "CXP"
        Me.AccordionControlElement13.Text = "CUENTAS POR PAGAR"
        '
        'AccordionControlElement14
        '
        Me.AccordionControlElement14.ImageOptions.Image = CType(resources.GetObject("AccordionControlElement14.ImageOptions.Image"), System.Drawing.Image)
        Me.AccordionControlElement14.Name = "AccordionControlElement14"
        Me.AccordionControlElement14.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item
        Me.AccordionControlElement14.Tag = "ORDENPROD"
        Me.AccordionControlElement14.Text = "ORDEN DE PRODUCCION"
        '
        'AccordionControlElement15
        '
        Me.AccordionControlElement15.ImageOptions.Image = CType(resources.GetObject("AccordionControlElement15.ImageOptions.Image"), System.Drawing.Image)
        Me.AccordionControlElement15.Name = "AccordionControlElement15"
        Me.AccordionControlElement15.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item
        Me.AccordionControlElement15.Tag = "EMBARQUES"
        Me.AccordionControlElement15.Text = "EMBARQUES"
        '
        'AccordionControlElement48
        '
        Me.AccordionControlElement48.ImageOptions.Image = CType(resources.GetObject("AccordionControlElement48.ImageOptions.Image"), System.Drawing.Image)
        Me.AccordionControlElement48.Name = "AccordionControlElement48"
        Me.AccordionControlElement48.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item
        Me.AccordionControlElement48.Tag = "ONLINE_PREVENTAS"
        Me.AccordionControlElement48.Text = "PEDIDOS EN LINEA"
        '
        'AccordionControlElement29
        '
        Me.AccordionControlElement29.ImageOptions.Image = CType(resources.GetObject("AccordionControlElement29.ImageOptions.Image"), System.Drawing.Image)
        Me.AccordionControlElement29.Name = "AccordionControlElement29"
        Me.AccordionControlElement29.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item
        Me.AccordionControlElement29.Tag = "BODEGA_DEVOLUCION"
        Me.AccordionControlElement29.Text = "DEVOLUCIÓN BODEGA"
        '
        'AccordionControlElement2
        '
        Me.AccordionControlElement2.Elements.AddRange(New DevExpress.XtraBars.Navigation.AccordionControlElement() {Me.AccordionControlElement17, Me.AccordionControlElement18, Me.AccordionControlElement19, Me.AccordionControlElement20, Me.AccordionControlElement21, Me.AccordionControlElement24, Me.AccordionControlElement25})
        Me.AccordionControlElement2.Name = "AccordionControlElement2"
        Me.AccordionControlElement2.Text = "INVENTARIOS"
        '
        'AccordionControlElement17
        '
        Me.AccordionControlElement17.ImageOptions.Image = CType(resources.GetObject("AccordionControlElement17.ImageOptions.Image"), System.Drawing.Image)
        Me.AccordionControlElement17.Name = "AccordionControlElement17"
        Me.AccordionControlElement17.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item
        Me.AccordionControlElement17.Tag = "CATALOGO"
        Me.AccordionControlElement17.Text = "PRODUCTOS Y PRECIOS"
        '
        'AccordionControlElement18
        '
        Me.AccordionControlElement18.ImageOptions.Image = CType(resources.GetObject("AccordionControlElement18.ImageOptions.Image"), System.Drawing.Image)
        Me.AccordionControlElement18.Name = "AccordionControlElement18"
        Me.AccordionControlElement18.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item
        Me.AccordionControlElement18.Tag = "INVENTARIOS"
        Me.AccordionControlElement18.Text = "INVENTARIOS"
        '
        'AccordionControlElement19
        '
        Me.AccordionControlElement19.ImageOptions.Image = CType(resources.GetObject("AccordionControlElement19.ImageOptions.Image"), System.Drawing.Image)
        Me.AccordionControlElement19.Name = "AccordionControlElement19"
        Me.AccordionControlElement19.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item
        Me.AccordionControlElement19.Tag = "INGINV"
        Me.AccordionControlElement19.Text = "ENTRADAS DE INVENTARIO"
        '
        'AccordionControlElement20
        '
        Me.AccordionControlElement20.ImageOptions.Image = CType(resources.GetObject("AccordionControlElement20.ImageOptions.Image"), System.Drawing.Image)
        Me.AccordionControlElement20.Name = "AccordionControlElement20"
        Me.AccordionControlElement20.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item
        Me.AccordionControlElement20.Tag = "SALINV"
        Me.AccordionControlElement20.Text = "SALIDAS DE INVENTARIO"
        '
        'AccordionControlElement21
        '
        Me.AccordionControlElement21.ImageOptions.Image = CType(resources.GetObject("AccordionControlElement21.ImageOptions.Image"), System.Drawing.Image)
        Me.AccordionControlElement21.Name = "AccordionControlElement21"
        Me.AccordionControlElement21.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item
        Me.AccordionControlElement21.Tag = "INVFISICO"
        Me.AccordionControlElement21.Text = "INVENTARIO FISICO"
        '
        'AccordionControlElement24
        '
        Me.AccordionControlElement24.ImageOptions.Image = CType(resources.GetObject("AccordionControlElement24.ImageOptions.Image"), System.Drawing.Image)
        Me.AccordionControlElement24.Name = "AccordionControlElement24"
        Me.AccordionControlElement24.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item
        Me.AccordionControlElement24.Tag = "LISTAPRECIOS"
        Me.AccordionControlElement24.Text = "LISTADO DE PRECIOS"
        '
        'AccordionControlElement25
        '
        Me.AccordionControlElement25.ImageOptions.Image = CType(resources.GetObject("AccordionControlElement25.ImageOptions.Image"), System.Drawing.Image)
        Me.AccordionControlElement25.Name = "AccordionControlElement25"
        Me.AccordionControlElement25.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item
        Me.AccordionControlElement25.Tag = "ETIQUETAS"
        Me.AccordionControlElement25.Text = "ETIQUETAS"
        '
        'AccordionControlElement41
        '
        Me.AccordionControlElement41.Elements.AddRange(New DevExpress.XtraBars.Navigation.AccordionControlElement() {Me.AccordionControlElement42, Me.AccordionControlElement43, Me.AccordionControlElement36, Me.AccordionControlElement50})
        Me.AccordionControlElement41.Name = "AccordionControlElement41"
        Me.AccordionControlElement41.Text = "ARCHIVO"
        '
        'AccordionControlElement42
        '
        Me.AccordionControlElement42.ImageOptions.Image = CType(resources.GetObject("AccordionControlElement42.ImageOptions.Image"), System.Drawing.Image)
        Me.AccordionControlElement42.Name = "AccordionControlElement42"
        Me.AccordionControlElement42.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item
        Me.AccordionControlElement42.Tag = "DOCUMENTOS"
        Me.AccordionControlElement42.Text = "DOCUMENTOS"
        '
        'AccordionControlElement43
        '
        Me.AccordionControlElement43.ImageOptions.Image = CType(resources.GetObject("AccordionControlElement43.ImageOptions.Image"), System.Drawing.Image)
        Me.AccordionControlElement43.Name = "AccordionControlElement43"
        Me.AccordionControlElement43.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item
        Me.AccordionControlElement43.Tag = "REPORTES"
        Me.AccordionControlElement43.Text = "REPORTES"
        '
        'AccordionControlElement36
        '
        Me.AccordionControlElement36.ImageOptions.Image = CType(resources.GetObject("AccordionControlElement36.ImageOptions.Image"), System.Drawing.Image)
        Me.AccordionControlElement36.Name = "AccordionControlElement36"
        Me.AccordionControlElement36.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item
        Me.AccordionControlElement36.Tag = "DOCUMENTOS_ELIMINADOS"
        Me.AccordionControlElement36.Text = "DOCUMENTOS ELIMINADOS"
        '
        'AccordionControlElement50
        '
        Me.AccordionControlElement50.ImageOptions.Image = CType(resources.GetObject("AccordionControlElement50.ImageOptions.Image"), System.Drawing.Image)
        Me.AccordionControlElement50.Name = "AccordionControlElement50"
        Me.AccordionControlElement50.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item
        Me.AccordionControlElement50.Tag = "DASHBOARD"
        Me.AccordionControlElement50.Text = "DASHBOARD"
        '
        'AccordionControlElement3
        '
        Me.AccordionControlElement3.Elements.AddRange(New DevExpress.XtraBars.Navigation.AccordionControlElement() {Me.AccordionControlElement31, Me.AccordionControlElement44, Me.AccordionControlElement33, Me.AccordionControlElement34, Me.AccordionControlElement35, Me.AccordionControlElement37, Me.AccordionControlElement46})
        Me.AccordionControlElement3.Name = "AccordionControlElement3"
        Me.AccordionControlElement3.Text = "MANTENIMIENTOS"
        '
        'AccordionControlElement31
        '
        Me.AccordionControlElement31.ImageOptions.Image = CType(resources.GetObject("AccordionControlElement31.ImageOptions.Image"), System.Drawing.Image)
        Me.AccordionControlElement31.Name = "AccordionControlElement31"
        Me.AccordionControlElement31.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item
        Me.AccordionControlElement31.Tag = "CLIENTES"
        Me.AccordionControlElement31.Text = "CLIENTES"
        '
        'AccordionControlElement44
        '
        Me.AccordionControlElement44.ImageOptions.Image = CType(resources.GetObject("AccordionControlElement44.ImageOptions.Image"), System.Drawing.Image)
        Me.AccordionControlElement44.Name = "AccordionControlElement44"
        Me.AccordionControlElement44.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item
        Me.AccordionControlElement44.Tag = "RUTASCLIENTES"
        Me.AccordionControlElement44.Text = "RUTAS CLIENTES"
        '
        'AccordionControlElement33
        '
        Me.AccordionControlElement33.ImageOptions.Image = CType(resources.GetObject("AccordionControlElement33.ImageOptions.Image"), System.Drawing.Image)
        Me.AccordionControlElement33.Name = "AccordionControlElement33"
        Me.AccordionControlElement33.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item
        Me.AccordionControlElement33.Tag = "PROVEEDORES"
        Me.AccordionControlElement33.Text = "PROVEEDORES"
        '
        'AccordionControlElement34
        '
        Me.AccordionControlElement34.ImageOptions.Image = CType(resources.GetObject("AccordionControlElement34.ImageOptions.Image"), System.Drawing.Image)
        Me.AccordionControlElement34.Name = "AccordionControlElement34"
        Me.AccordionControlElement34.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item
        Me.AccordionControlElement34.Tag = "MANTENIMIENTOS"
        Me.AccordionControlElement34.Text = "MARCAS/MEDIDAS/CLASIF"
        '
        'AccordionControlElement35
        '
        Me.AccordionControlElement35.ImageOptions.Image = CType(resources.GetObject("AccordionControlElement35.ImageOptions.Image"), System.Drawing.Image)
        Me.AccordionControlElement35.Name = "AccordionControlElement35"
        Me.AccordionControlElement35.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item
        Me.AccordionControlElement35.Tag = "REPARTIDORES"
        Me.AccordionControlElement35.Text = "REPARTIDORES"
        '
        'AccordionControlElement37
        '
        Me.AccordionControlElement37.ImageOptions.Image = CType(resources.GetObject("AccordionControlElement37.ImageOptions.Image"), System.Drawing.Image)
        Me.AccordionControlElement37.Name = "AccordionControlElement37"
        Me.AccordionControlElement37.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item
        Me.AccordionControlElement37.Tag = "CLIENTES_VEHICULOS"
        Me.AccordionControlElement37.Text = "VEHICULOS"
        '
        'AccordionControlElement46
        '
        Me.AccordionControlElement46.ImageOptions.Image = CType(resources.GetObject("AccordionControlElement46.ImageOptions.Image"), System.Drawing.Image)
        Me.AccordionControlElement46.Name = "AccordionControlElement46"
        Me.AccordionControlElement46.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item
        Me.AccordionControlElement46.Tag = "MUNICIPIOS"
        Me.AccordionControlElement46.Text = "MUNICIPIOS /DEPTOS"
        '
        'AccordionControlElement4
        '
        Me.AccordionControlElement4.Elements.AddRange(New DevExpress.XtraBars.Navigation.AccordionControlElement() {Me.AccordionControlElement38, Me.AccordionControlElement39, Me.AccordionControlElement40, Me.AccordionControlElement47, Me.AccordionControlElement49, Me.btnMenuPlantillaProductos, Me.AccordionControlElement26, Me.AccordionControlElement28, Me.btnConfigProgramador, Me.AccordionControlElement61})
        Me.AccordionControlElement4.HeaderTemplate.AddRange(New DevExpress.XtraBars.Navigation.HeaderElementInfo() {New DevExpress.XtraBars.Navigation.HeaderElementInfo(DevExpress.XtraBars.Navigation.HeaderElementType.Text), New DevExpress.XtraBars.Navigation.HeaderElementInfo(DevExpress.XtraBars.Navigation.HeaderElementType.Image), New DevExpress.XtraBars.Navigation.HeaderElementInfo(DevExpress.XtraBars.Navigation.HeaderElementType.HeaderControl), New DevExpress.XtraBars.Navigation.HeaderElementInfo(DevExpress.XtraBars.Navigation.HeaderElementType.ContextButtons)})
        Me.AccordionControlElement4.Name = "AccordionControlElement4"
        Me.AccordionControlElement4.Text = "PARAMETROS"
        '
        'AccordionControlElement38
        '
        Me.AccordionControlElement38.ImageOptions.Image = CType(resources.GetObject("AccordionControlElement38.ImageOptions.Image"), System.Drawing.Image)
        Me.AccordionControlElement38.Name = "AccordionControlElement38"
        Me.AccordionControlElement38.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item
        Me.AccordionControlElement38.Tag = "TIPODOCUMENTOS"
        Me.AccordionControlElement38.Text = "TIPOS DE DOCUMENTOS"
        '
        'AccordionControlElement39
        '
        Me.AccordionControlElement39.ImageOptions.Image = CType(resources.GetObject("AccordionControlElement39.ImageOptions.Image"), System.Drawing.Image)
        Me.AccordionControlElement39.Name = "AccordionControlElement39"
        Me.AccordionControlElement39.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item
        Me.AccordionControlElement39.Tag = "BITACORA"
        Me.AccordionControlElement39.Text = "BITACORA"
        '
        'AccordionControlElement40
        '
        Me.AccordionControlElement40.ImageOptions.Image = CType(resources.GetObject("AccordionControlElement40.ImageOptions.Image"), System.Drawing.Image)
        Me.AccordionControlElement40.Name = "AccordionControlElement40"
        Me.AccordionControlElement40.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item
        Me.AccordionControlElement40.Tag = "CONFIG"
        Me.AccordionControlElement40.Text = "CONFIGURACIONES"
        '
        'AccordionControlElement47
        '
        Me.AccordionControlElement47.ImageOptions.Image = CType(resources.GetObject("AccordionControlElement47.ImageOptions.Image"), System.Drawing.Image)
        Me.AccordionControlElement47.Name = "AccordionControlElement47"
        Me.AccordionControlElement47.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item
        Me.AccordionControlElement47.Tag = "VPN"
        Me.AccordionControlElement47.Text = "VPNs"
        '
        'AccordionControlElement49
        '
        Me.AccordionControlElement49.ImageOptions.Image = CType(resources.GetObject("AccordionControlElement49.ImageOptions.Image"), System.Drawing.Image)
        Me.AccordionControlElement49.Name = "AccordionControlElement49"
        Me.AccordionControlElement49.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item
        Me.AccordionControlElement49.Tag = "MENCARGADATOS"
        Me.AccordionControlElement49.Text = "CARGA DE DATOS"
        '
        'btnMenuPlantillaProductos
        '
        Me.btnMenuPlantillaProductos.ImageOptions.Image = CType(resources.GetObject("btnMenuPlantillaProductos.ImageOptions.Image"), System.Drawing.Image)
        Me.btnMenuPlantillaProductos.Name = "btnMenuPlantillaProductos"
        Me.btnMenuPlantillaProductos.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item
        Me.btnMenuPlantillaProductos.Tag = "PLANTILLAPRODUCTOS"
        Me.btnMenuPlantillaProductos.Text = "SUBIR PLANTILLA PRECIOS"
        '
        'AccordionControlElement26
        '
        Me.AccordionControlElement26.ImageOptions.Image = CType(resources.GetObject("AccordionControlElement26.ImageOptions.Image"), System.Drawing.Image)
        Me.AccordionControlElement26.Name = "AccordionControlElement26"
        Me.AccordionControlElement26.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item
        Me.AccordionControlElement26.Tag = "CONFIG_FEL"
        Me.AccordionControlElement26.Text = "CONFIG FEL"
        '
        'AccordionControlElement28
        '
        Me.AccordionControlElement28.ImageOptions.Image = CType(resources.GetObject("AccordionControlElement28.ImageOptions.Image"), System.Drawing.Image)
        Me.AccordionControlElement28.Name = "AccordionControlElement28"
        Me.AccordionControlElement28.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item
        Me.AccordionControlElement28.Tag = "HOST"
        Me.AccordionControlElement28.Text = "CONFIG HOST"
        '
        'btnConfigProgramador
        '
        Me.btnConfigProgramador.ImageOptions.Image = CType(resources.GetObject("btnConfigProgramador.ImageOptions.Image"), System.Drawing.Image)
        Me.btnConfigProgramador.Name = "btnConfigProgramador"
        Me.btnConfigProgramador.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item
        Me.btnConfigProgramador.Text = "PROGRAMADOR"
        '
        'AccordionControlElement61
        '
        Me.AccordionControlElement61.ImageOptions.Image = CType(resources.GetObject("AccordionControlElement61.ImageOptions.Image"), System.Drawing.Image)
        Me.AccordionControlElement61.Name = "AccordionControlElement61"
        Me.AccordionControlElement61.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item
        Me.AccordionControlElement61.Tag = "UPDATER"
        Me.AccordionControlElement61.Text = "UPDATER"
        '
        'AccordionControlElement10
        '
        Me.AccordionControlElement10.Elements.AddRange(New DevExpress.XtraBars.Navigation.AccordionControlElement() {Me.AccordionControlElement11, Me.AccordionControlElement51})
        Me.AccordionControlElement10.Name = "AccordionControlElement10"
        Me.AccordionControlElement10.Text = "CONTABILIDAD"
        '
        'AccordionControlElement11
        '
        Me.AccordionControlElement11.Name = "AccordionControlElement11"
        Me.AccordionControlElement11.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item
        Me.AccordionControlElement11.Tag = "CONTA_FORMATOS"
        Me.AccordionControlElement11.Text = "FORMATOS"
        '
        'AccordionControlElement51
        '
        Me.AccordionControlElement51.Name = "AccordionControlElement51"
        Me.AccordionControlElement51.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item
        Me.AccordionControlElement51.Tag = "CONTA_CUENTAS"
        Me.AccordionControlElement51.Text = "CUENTAS"
        '
        'AccordionControlElement53
        '
        Me.AccordionControlElement53.Elements.AddRange(New DevExpress.XtraBars.Navigation.AccordionControlElement() {Me.AccordionControlElement32, Me.AccordionControlElement54, Me.AccordionControlElement52})
        Me.AccordionControlElement53.Name = "AccordionControlElement53"
        Me.AccordionControlElement53.Text = "PLANILLAS"
        '
        'AccordionControlElement32
        '
        Me.AccordionControlElement32.ImageOptions.Image = CType(resources.GetObject("AccordionControlElement32.ImageOptions.Image"), System.Drawing.Image)
        Me.AccordionControlElement32.Name = "AccordionControlElement32"
        Me.AccordionControlElement32.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item
        Me.AccordionControlElement32.Tag = "EMPLEADOS"
        Me.AccordionControlElement32.Text = "EMPLEADOS"
        '
        'AccordionControlElement54
        '
        Me.AccordionControlElement54.Name = "AccordionControlElement54"
        Me.AccordionControlElement54.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item
        Me.AccordionControlElement54.Text = "TIPOS DE PLANILLA"
        '
        'AccordionControlElement52
        '
        Me.AccordionControlElement52.Name = "AccordionControlElement52"
        Me.AccordionControlElement52.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item
        Me.AccordionControlElement52.Text = "CALCULO PLANILLA"
        '
        'XtraTabControlTest
        '
        Me.XtraTabControlTest.ClosePageButtonShowMode = DevExpress.XtraTab.ClosePageButtonShowMode.InActiveTabPageHeader
        Me.XtraTabControlTest.Dock = System.Windows.Forms.DockStyle.Fill
        Me.XtraTabControlTest.Location = New System.Drawing.Point(0, 0)
        Me.XtraTabControlTest.Name = "XtraTabControlTest"
        Me.XtraTabControlTest.Size = New System.Drawing.Size(1186, 725)
        Me.XtraTabControlTest.TabIndex = 11
        '
        'LbMesProceso
        '
        Me.LbMesProceso.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LbMesProceso.Appearance.Options.UseFont = True
        Me.LbMesProceso.Location = New System.Drawing.Point(546, 673)
        Me.LbMesProceso.Name = "LbMesProceso"
        Me.LbMesProceso.Size = New System.Drawing.Size(106, 16)
        Me.LbMesProceso.TabIndex = 9
        Me.LbMesProceso.Text = "Usuario - Empresa"
        '
        'LabelControl59
        '
        Me.LabelControl59.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl59.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.LabelControl59.Appearance.Options.UseFont = True
        Me.LabelControl59.Appearance.Options.UseForeColor = True
        Me.LabelControl59.Location = New System.Drawing.Point(490, 673)
        Me.LabelControl59.Name = "LabelControl59"
        Me.LabelControl59.Size = New System.Drawing.Size(53, 16)
        Me.LabelControl59.TabIndex = 8
        Me.LabelControl59.Text = "Usuario:"
        '
        'NP_Config
        '
        Me.NP_Config.Controls.Add(Me.btnConfigExperto)
        Me.NP_Config.Controls.Add(Me.btnConfigCredenciales)
        Me.NP_Config.Controls.Add(Me.cmdConfigUsuarios)
        Me.NP_Config.Controls.Add(Me.cmdConfigEmpresas)
        Me.NP_Config.Controls.Add(Me.cmdConfigNotificaciones)
        Me.NP_Config.Controls.Add(Me.cmdConfigPermisos)
        Me.NP_Config.Controls.Add(Me.cmdConfigGenerales)
        Me.NP_Config.Controls.Add(Me.cmdConfigLogo)
        Me.NP_Config.Controls.Add(Me.NavigationFrameConfig)
        Me.NP_Config.Controls.Add(Me.LabelControl60)
        Me.NP_Config.Controls.Add(Me.cmdConfigAtras)
        Me.NP_Config.Name = "NP_Config"
        Me.NP_Config.Size = New System.Drawing.Size(1380, 755)
        '
        'btnConfigExperto
        '
        Me.btnConfigExperto.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btnConfigExperto.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnConfigExperto.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.btnConfigExperto.Appearance.Options.UseBackColor = True
        Me.btnConfigExperto.Appearance.Options.UseFont = True
        Me.btnConfigExperto.Appearance.Options.UseForeColor = True
        Me.btnConfigExperto.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnConfigExperto.ImageOptions.Image = CType(resources.GetObject("btnConfigExperto.ImageOptions.Image"), System.Drawing.Image)
        Me.btnConfigExperto.Location = New System.Drawing.Point(900, 49)
        Me.btnConfigExperto.Name = "btnConfigExperto"
        Me.btnConfigExperto.Size = New System.Drawing.Size(120, 47)
        Me.btnConfigExperto.TabIndex = 95
        Me.btnConfigExperto.Text = "Experto"
        '
        'btnConfigCredenciales
        '
        Me.btnConfigCredenciales.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btnConfigCredenciales.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnConfigCredenciales.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.btnConfigCredenciales.Appearance.Options.UseBackColor = True
        Me.btnConfigCredenciales.Appearance.Options.UseFont = True
        Me.btnConfigCredenciales.Appearance.Options.UseForeColor = True
        Me.btnConfigCredenciales.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnConfigCredenciales.ImageOptions.Image = CType(resources.GetObject("btnConfigCredenciales.ImageOptions.Image"), System.Drawing.Image)
        Me.btnConfigCredenciales.Location = New System.Drawing.Point(135, 49)
        Me.btnConfigCredenciales.Name = "btnConfigCredenciales"
        Me.btnConfigCredenciales.Size = New System.Drawing.Size(120, 47)
        Me.btnConfigCredenciales.TabIndex = 94
        Me.btnConfigCredenciales.Text = "Config PC"
        '
        'cmdConfigUsuarios
        '
        Me.cmdConfigUsuarios.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.cmdConfigUsuarios.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdConfigUsuarios.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.cmdConfigUsuarios.Appearance.Options.UseBackColor = True
        Me.cmdConfigUsuarios.Appearance.Options.UseFont = True
        Me.cmdConfigUsuarios.Appearance.Options.UseForeColor = True
        Me.cmdConfigUsuarios.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cmdConfigUsuarios.ImageOptions.Image = CType(resources.GetObject("cmdConfigUsuarios.ImageOptions.Image"), System.Drawing.Image)
        Me.cmdConfigUsuarios.Location = New System.Drawing.Point(647, 49)
        Me.cmdConfigUsuarios.Name = "cmdConfigUsuarios"
        Me.cmdConfigUsuarios.Size = New System.Drawing.Size(120, 47)
        Me.cmdConfigUsuarios.TabIndex = 93
        Me.cmdConfigUsuarios.Text = "Usuarios"
        '
        'cmdConfigEmpresas
        '
        Me.cmdConfigEmpresas.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.cmdConfigEmpresas.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdConfigEmpresas.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.cmdConfigEmpresas.Appearance.Options.UseBackColor = True
        Me.cmdConfigEmpresas.Appearance.Options.UseFont = True
        Me.cmdConfigEmpresas.Appearance.Options.UseForeColor = True
        Me.cmdConfigEmpresas.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cmdConfigEmpresas.ImageOptions.Image = CType(resources.GetObject("cmdConfigEmpresas.ImageOptions.Image"), System.Drawing.Image)
        Me.cmdConfigEmpresas.Location = New System.Drawing.Point(519, 49)
        Me.cmdConfigEmpresas.Name = "cmdConfigEmpresas"
        Me.cmdConfigEmpresas.Size = New System.Drawing.Size(120, 47)
        Me.cmdConfigEmpresas.TabIndex = 92
        Me.cmdConfigEmpresas.Text = "Empresas"
        '
        'cmdConfigNotificaciones
        '
        Me.cmdConfigNotificaciones.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.cmdConfigNotificaciones.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdConfigNotificaciones.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.cmdConfigNotificaciones.Appearance.Options.UseBackColor = True
        Me.cmdConfigNotificaciones.Appearance.Options.UseFont = True
        Me.cmdConfigNotificaciones.Appearance.Options.UseForeColor = True
        Me.cmdConfigNotificaciones.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cmdConfigNotificaciones.ImageOptions.Image = CType(resources.GetObject("cmdConfigNotificaciones.ImageOptions.Image"), System.Drawing.Image)
        Me.cmdConfigNotificaciones.Location = New System.Drawing.Point(262, 49)
        Me.cmdConfigNotificaciones.Name = "cmdConfigNotificaciones"
        Me.cmdConfigNotificaciones.Size = New System.Drawing.Size(120, 47)
        Me.cmdConfigNotificaciones.TabIndex = 91
        Me.cmdConfigNotificaciones.Text = "Notificaciones"
        '
        'cmdConfigPermisos
        '
        Me.cmdConfigPermisos.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.cmdConfigPermisos.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdConfigPermisos.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.cmdConfigPermisos.Appearance.Options.UseBackColor = True
        Me.cmdConfigPermisos.Appearance.Options.UseFont = True
        Me.cmdConfigPermisos.Appearance.Options.UseForeColor = True
        Me.cmdConfigPermisos.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cmdConfigPermisos.ImageOptions.Image = CType(resources.GetObject("cmdConfigPermisos.ImageOptions.Image"), System.Drawing.Image)
        Me.cmdConfigPermisos.Location = New System.Drawing.Point(775, 49)
        Me.cmdConfigPermisos.Name = "cmdConfigPermisos"
        Me.cmdConfigPermisos.Size = New System.Drawing.Size(120, 47)
        Me.cmdConfigPermisos.TabIndex = 90
        Me.cmdConfigPermisos.Text = "Permisos"
        '
        'cmdConfigGenerales
        '
        Me.cmdConfigGenerales.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.cmdConfigGenerales.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdConfigGenerales.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.cmdConfigGenerales.Appearance.Options.UseBackColor = True
        Me.cmdConfigGenerales.Appearance.Options.UseFont = True
        Me.cmdConfigGenerales.Appearance.Options.UseForeColor = True
        Me.cmdConfigGenerales.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cmdConfigGenerales.ImageOptions.Image = CType(resources.GetObject("cmdConfigGenerales.ImageOptions.Image"), System.Drawing.Image)
        Me.cmdConfigGenerales.Location = New System.Drawing.Point(7, 49)
        Me.cmdConfigGenerales.Name = "cmdConfigGenerales"
        Me.cmdConfigGenerales.Size = New System.Drawing.Size(120, 47)
        Me.cmdConfigGenerales.TabIndex = 89
        Me.cmdConfigGenerales.Text = "Generales"
        '
        'cmdConfigLogo
        '
        Me.cmdConfigLogo.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.cmdConfigLogo.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdConfigLogo.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.cmdConfigLogo.Appearance.Options.UseBackColor = True
        Me.cmdConfigLogo.Appearance.Options.UseFont = True
        Me.cmdConfigLogo.Appearance.Options.UseForeColor = True
        Me.cmdConfigLogo.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cmdConfigLogo.ImageOptions.Image = CType(resources.GetObject("cmdConfigLogo.ImageOptions.Image"), System.Drawing.Image)
        Me.cmdConfigLogo.Location = New System.Drawing.Point(392, 49)
        Me.cmdConfigLogo.Name = "cmdConfigLogo"
        Me.cmdConfigLogo.Size = New System.Drawing.Size(120, 47)
        Me.cmdConfigLogo.TabIndex = 88
        Me.cmdConfigLogo.Text = "Logo"
        '
        'NavigationFrameConfig
        '
        Me.NavigationFrameConfig.Controls.Add(Me.NPConfig_Logo)
        Me.NavigationFrameConfig.Controls.Add(Me.NP_GEN)
        Me.NavigationFrameConfig.Controls.Add(Me.NPConfig_Permisos)
        Me.NavigationFrameConfig.Controls.Add(Me.NPConfig_Notificaciones)
        Me.NavigationFrameConfig.Controls.Add(Me.NPConfig_Empresas)
        Me.NavigationFrameConfig.Controls.Add(Me.NPConfig_Usuarios)
        Me.NavigationFrameConfig.Controls.Add(Me.NP_CREDENCIALES)
        Me.NavigationFrameConfig.Controls.Add(Me.NPConfig_experto)
        Me.NavigationFrameConfig.Controls.Add(Me.NPConfig_Permisos2)
        Me.NavigationFrameConfig.Location = New System.Drawing.Point(4, 102)
        Me.NavigationFrameConfig.Name = "NavigationFrameConfig"
        Me.NavigationFrameConfig.Pages.AddRange(New DevExpress.XtraBars.Navigation.NavigationPageBase() {Me.NP_GEN, Me.NPConfig_Notificaciones, Me.NPConfig_Logo, Me.NPConfig_Empresas, Me.NPConfig_Usuarios, Me.NPConfig_Permisos, Me.NPConfig_Permisos2, Me.NP_CREDENCIALES, Me.NPConfig_experto})
        Me.NavigationFrameConfig.SelectedPage = Me.NP_GEN
        Me.NavigationFrameConfig.Size = New System.Drawing.Size(1053, 582)
        Me.NavigationFrameConfig.TabIndex = 87
        Me.NavigationFrameConfig.Text = "NavigationFrame2"
        Me.NavigationFrameConfig.TransitionAnimationProperties.FrameCount = 500
        Me.NavigationFrameConfig.TransitionAnimationProperties.FrameInterval = 5000
        Me.NavigationFrameConfig.TransitionType = DevExpress.Utils.Animation.Transitions.Push
        '
        'NPConfig_Logo
        '
        Me.NPConfig_Logo.Controls.Add(Me.imgLogo)
        Me.NPConfig_Logo.Controls.Add(Me.cmdConfigCargarLogo)
        Me.NPConfig_Logo.Name = "NPConfig_Logo"
        Me.NPConfig_Logo.Size = New System.Drawing.Size(1053, 582)
        '
        'imgLogo
        '
        Me.imgLogo.Location = New System.Drawing.Point(42, 79)
        Me.imgLogo.MenuManager = Me.ribbonControl1
        Me.imgLogo.Name = "imgLogo"
        Me.imgLogo.Properties.ShowCameraMenuItem = DevExpress.XtraEditors.Controls.CameraMenuItemVisibility.[Auto]
        Me.imgLogo.Properties.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Zoom
        Me.imgLogo.Size = New System.Drawing.Size(363, 337)
        Me.imgLogo.TabIndex = 48
        '
        'cmdConfigCargarLogo
        '
        Me.cmdConfigCargarLogo.Appearance.BackColor = System.Drawing.Color.AliceBlue
        Me.cmdConfigCargarLogo.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.cmdConfigCargarLogo.Appearance.Options.UseBackColor = True
        Me.cmdConfigCargarLogo.Appearance.Options.UseForeColor = True
        Me.cmdConfigCargarLogo.ImageOptions.Image = CType(resources.GetObject("cmdConfigCargarLogo.ImageOptions.Image"), System.Drawing.Image)
        Me.cmdConfigCargarLogo.Location = New System.Drawing.Point(252, 426)
        Me.cmdConfigCargarLogo.Name = "cmdConfigCargarLogo"
        Me.cmdConfigCargarLogo.Size = New System.Drawing.Size(153, 51)
        Me.cmdConfigCargarLogo.TabIndex = 47
        Me.cmdConfigCargarLogo.Text = "Cargar nuevo Logo"
        '
        'NP_GEN
        '
        Me.NP_GEN.Controls.Add(Me.btnConfigGuardarEmpnitBodega)
        Me.NP_GEN.Controls.Add(Me.txtConfigEmpnitBodegaCentral)
        Me.NP_GEN.Controls.Add(Me.LabelControl80)
        Me.NP_GEN.Controls.Add(Me.txtConfigClaveVerificaOperador)
        Me.NP_GEN.Controls.Add(Me.LabelControl79)
        Me.NP_GEN.Controls.Add(Me.cmdConfigVerPassAutorizaOp)
        Me.NP_GEN.Controls.Add(Me.btnConfigGuardarClaveOp)
        Me.NP_GEN.Controls.Add(Me.btnConfigVencimientoMeses)
        Me.NP_GEN.Controls.Add(Me.LabelControl23)
        Me.NP_GEN.Controls.Add(Me.txtConfigVencimientoMeses)
        Me.NP_GEN.Controls.Add(Me.btnConfigGuardarPorcentajeTarjeta)
        Me.NP_GEN.Controls.Add(Me.LabelControl21)
        Me.NP_GEN.Controls.Add(Me.LabelControl20)
        Me.NP_GEN.Controls.Add(Me.txtConfigPorcentajeTarjeta)
        Me.NP_GEN.Controls.Add(Me.LabelControl211)
        Me.NP_GEN.Controls.Add(Me.SwitchConfigClaveVendedor)
        Me.NP_GEN.Controls.Add(Me.LabelControl201)
        Me.NP_GEN.Controls.Add(Me.SwitchConfigFormatoCorte)
        Me.NP_GEN.Controls.Add(Me.LabelControl193)
        Me.NP_GEN.Controls.Add(Me.SwitchConfigConCre)
        Me.NP_GEN.Controls.Add(Me.lbventasImprime)
        Me.NP_GEN.Controls.Add(Me.SwitchImprimirTicket)
        Me.NP_GEN.Controls.Add(Me.LabelControl48)
        Me.NP_GEN.Controls.Add(Me.SwitchConfigVerificaExistencia)
        Me.NP_GEN.Controls.Add(Me.LabelControl47)
        Me.NP_GEN.Controls.Add(Me.txtConfigClaveVerificaExistencia)
        Me.NP_GEN.Controls.Add(Me.LabelControl51)
        Me.NP_GEN.Controls.Add(Me.SwitchConfigModoPOS)
        Me.NP_GEN.Controls.Add(Me.LabelControl67)
        Me.NP_GEN.Controls.Add(Me.SwitchConfigInternet)
        Me.NP_GEN.Controls.Add(Me.LabelControl68)
        Me.NP_GEN.Controls.Add(Me.cmdConfigVerPassAutoriza)
        Me.NP_GEN.Controls.Add(Me.cmdConfigGuardarClave)
        Me.NP_GEN.Name = "NP_GEN"
        Me.NP_GEN.Size = New System.Drawing.Size(1053, 582)
        '
        'btnConfigGuardarEmpnitBodega
        '
        Me.btnConfigGuardarEmpnitBodega.ImageOptions.Image = CType(resources.GetObject("btnConfigGuardarEmpnitBodega.ImageOptions.Image"), System.Drawing.Image)
        Me.btnConfigGuardarEmpnitBodega.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter
        Me.btnConfigGuardarEmpnitBodega.Location = New System.Drawing.Point(856, 62)
        Me.btnConfigGuardarEmpnitBodega.Name = "btnConfigGuardarEmpnitBodega"
        Me.btnConfigGuardarEmpnitBodega.Size = New System.Drawing.Size(56, 28)
        Me.btnConfigGuardarEmpnitBodega.TabIndex = 115
        Me.btnConfigGuardarEmpnitBodega.TabStop = False
        '
        'txtConfigEmpnitBodegaCentral
        '
        Me.txtConfigEmpnitBodegaCentral.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtConfigEmpnitBodegaCentral.Location = New System.Drawing.Point(682, 66)
        Me.txtConfigEmpnitBodegaCentral.Name = "txtConfigEmpnitBodegaCentral"
        Me.txtConfigEmpnitBodegaCentral.Size = New System.Drawing.Size(158, 23)
        Me.txtConfigEmpnitBodegaCentral.TabIndex = 114
        '
        'LabelControl80
        '
        Me.LabelControl80.Location = New System.Drawing.Point(489, 71)
        Me.LabelControl80.Name = "LabelControl80"
        Me.LabelControl80.Size = New System.Drawing.Size(158, 13)
        Me.LabelControl80.TabIndex = 113
        Me.LabelControl80.Text = "CODIGO/NIT BODEGA CENTRAL:"
        '
        'txtConfigClaveVerificaOperador
        '
        Me.txtConfigClaveVerificaOperador.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtConfigClaveVerificaOperador.Location = New System.Drawing.Point(682, 174)
        Me.txtConfigClaveVerificaOperador.Name = "txtConfigClaveVerificaOperador"
        Me.txtConfigClaveVerificaOperador.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtConfigClaveVerificaOperador.Size = New System.Drawing.Size(125, 23)
        Me.txtConfigClaveVerificaOperador.TabIndex = 109
        '
        'LabelControl79
        '
        Me.LabelControl79.Location = New System.Drawing.Point(489, 179)
        Me.LabelControl79.Name = "LabelControl79"
        Me.LabelControl79.Size = New System.Drawing.Size(187, 13)
        Me.LabelControl79.TabIndex = 110
        Me.LabelControl79.Text = "Clave para autorizaciones OPERADOR:"
        '
        'cmdConfigVerPassAutorizaOp
        '
        Me.cmdConfigVerPassAutorizaOp.ImageOptions.Image = CType(resources.GetObject("cmdConfigVerPassAutorizaOp.ImageOptions.Image"), System.Drawing.Image)
        Me.cmdConfigVerPassAutorizaOp.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter
        Me.cmdConfigVerPassAutorizaOp.Location = New System.Drawing.Point(810, 173)
        Me.cmdConfigVerPassAutorizaOp.Name = "cmdConfigVerPassAutorizaOp"
        Me.cmdConfigVerPassAutorizaOp.Size = New System.Drawing.Size(30, 23)
        Me.cmdConfigVerPassAutorizaOp.TabIndex = 111
        Me.cmdConfigVerPassAutorizaOp.TabStop = False
        '
        'btnConfigGuardarClaveOp
        '
        Me.btnConfigGuardarClaveOp.ImageOptions.Image = CType(resources.GetObject("btnConfigGuardarClaveOp.ImageOptions.Image"), System.Drawing.Image)
        Me.btnConfigGuardarClaveOp.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter
        Me.btnConfigGuardarClaveOp.Location = New System.Drawing.Point(856, 170)
        Me.btnConfigGuardarClaveOp.Name = "btnConfigGuardarClaveOp"
        Me.btnConfigGuardarClaveOp.Size = New System.Drawing.Size(56, 28)
        Me.btnConfigGuardarClaveOp.TabIndex = 112
        Me.btnConfigGuardarClaveOp.TabStop = False
        '
        'btnConfigVencimientoMeses
        '
        Me.btnConfigVencimientoMeses.ImageOptions.Image = CType(resources.GetObject("btnConfigVencimientoMeses.ImageOptions.Image"), System.Drawing.Image)
        Me.btnConfigVencimientoMeses.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter
        Me.btnConfigVencimientoMeses.Location = New System.Drawing.Point(397, 407)
        Me.btnConfigVencimientoMeses.Name = "btnConfigVencimientoMeses"
        Me.btnConfigVencimientoMeses.Size = New System.Drawing.Size(56, 28)
        Me.btnConfigVencimientoMeses.TabIndex = 108
        Me.btnConfigVencimientoMeses.TabStop = False
        '
        'LabelControl23
        '
        Me.LabelControl23.Location = New System.Drawing.Point(75, 412)
        Me.LabelControl23.Name = "LabelControl23"
        Me.LabelControl23.Size = New System.Drawing.Size(146, 13)
        Me.LabelControl23.TabIndex = 106
        Me.LabelControl23.Text = "Aviso de Vencimiento (meses):"
        '
        'txtConfigVencimientoMeses
        '
        Me.txtConfigVencimientoMeses.Location = New System.Drawing.Point(296, 409)
        Me.txtConfigVencimientoMeses.MenuManager = Me.ribbonControl1
        Me.txtConfigVencimientoMeses.Name = "txtConfigVencimientoMeses"
        Me.txtConfigVencimientoMeses.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtConfigVencimientoMeses.Properties.Appearance.ForeColor = System.Drawing.Color.Red
        Me.txtConfigVencimientoMeses.Properties.Appearance.Options.UseFont = True
        Me.txtConfigVencimientoMeses.Properties.Appearance.Options.UseForeColor = True
        Me.txtConfigVencimientoMeses.Properties.Mask.BeepOnError = True
        Me.txtConfigVencimientoMeses.Properties.Mask.EditMask = "n0"
        Me.txtConfigVencimientoMeses.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.txtConfigVencimientoMeses.Size = New System.Drawing.Size(64, 26)
        Me.txtConfigVencimientoMeses.TabIndex = 105
        '
        'btnConfigGuardarPorcentajeTarjeta
        '
        Me.btnConfigGuardarPorcentajeTarjeta.ImageOptions.Image = CType(resources.GetObject("btnConfigGuardarPorcentajeTarjeta.ImageOptions.Image"), System.Drawing.Image)
        Me.btnConfigGuardarPorcentajeTarjeta.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter
        Me.btnConfigGuardarPorcentajeTarjeta.Location = New System.Drawing.Point(782, 238)
        Me.btnConfigGuardarPorcentajeTarjeta.Name = "btnConfigGuardarPorcentajeTarjeta"
        Me.btnConfigGuardarPorcentajeTarjeta.Size = New System.Drawing.Size(56, 28)
        Me.btnConfigGuardarPorcentajeTarjeta.TabIndex = 104
        Me.btnConfigGuardarPorcentajeTarjeta.TabStop = False
        '
        'LabelControl21
        '
        Me.LabelControl21.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl21.Appearance.Options.UseFont = True
        Me.LabelControl21.Location = New System.Drawing.Point(751, 242)
        Me.LabelControl21.Name = "LabelControl21"
        Me.LabelControl21.Size = New System.Drawing.Size(12, 16)
        Me.LabelControl21.TabIndex = 103
        Me.LabelControl21.Text = "%"
        '
        'LabelControl20
        '
        Me.LabelControl20.Location = New System.Drawing.Point(489, 246)
        Me.LabelControl20.Name = "LabelControl20"
        Me.LabelControl20.Size = New System.Drawing.Size(183, 13)
        Me.LabelControl20.TabIndex = 102
        Me.LabelControl20.Text = "Porcentaje de Recargo FEL (S/Costo):"
        '
        'txtConfigPorcentajeTarjeta
        '
        Me.txtConfigPorcentajeTarjeta.Location = New System.Drawing.Point(681, 240)
        Me.txtConfigPorcentajeTarjeta.MenuManager = Me.ribbonControl1
        Me.txtConfigPorcentajeTarjeta.Name = "txtConfigPorcentajeTarjeta"
        Me.txtConfigPorcentajeTarjeta.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtConfigPorcentajeTarjeta.Properties.Appearance.ForeColor = System.Drawing.Color.Red
        Me.txtConfigPorcentajeTarjeta.Properties.Appearance.Options.UseFont = True
        Me.txtConfigPorcentajeTarjeta.Properties.Appearance.Options.UseForeColor = True
        Me.txtConfigPorcentajeTarjeta.Properties.Mask.EditMask = "n2"
        Me.txtConfigPorcentajeTarjeta.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.txtConfigPorcentajeTarjeta.Size = New System.Drawing.Size(64, 26)
        Me.txtConfigPorcentajeTarjeta.TabIndex = 101
        '
        'LabelControl211
        '
        Me.LabelControl211.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl211.Appearance.Options.UseFont = True
        Me.LabelControl211.Location = New System.Drawing.Point(490, 293)
        Me.LabelControl211.Name = "LabelControl211"
        Me.LabelControl211.Size = New System.Drawing.Size(107, 13)
        Me.LabelControl211.TabIndex = 100
        Me.LabelControl211.Text = "Impresión FEL Normal:"
        '
        'SwitchConfigClaveVendedor
        '
        Me.SwitchConfigClaveVendedor.EditValue = True
        Me.SwitchConfigClaveVendedor.Location = New System.Drawing.Point(681, 286)
        Me.SwitchConfigClaveVendedor.MenuManager = Me.ribbonControl1
        Me.SwitchConfigClaveVendedor.Name = "SwitchConfigClaveVendedor"
        Me.SwitchConfigClaveVendedor.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SwitchConfigClaveVendedor.Properties.Appearance.Options.UseFont = True
        Me.SwitchConfigClaveVendedor.Properties.OffText = "NO"
        Me.SwitchConfigClaveVendedor.Properties.OnText = "SI"
        Me.SwitchConfigClaveVendedor.Size = New System.Drawing.Size(99, 24)
        Me.SwitchConfigClaveVendedor.TabIndex = 99
        '
        'LabelControl201
        '
        Me.LabelControl201.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl201.Appearance.Options.UseFont = True
        Me.LabelControl201.Location = New System.Drawing.Point(75, 249)
        Me.LabelControl201.Name = "LabelControl201"
        Me.LabelControl201.Size = New System.Drawing.Size(168, 26)
        Me.LabelControl201.TabIndex = 98
        Me.LabelControl201.Text = "MOSTRAR FACTURA EN PANTALLA" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "ANTES DE IMPRIMIR"
        '
        'SwitchConfigFormatoCorte
        '
        Me.SwitchConfigFormatoCorte.Location = New System.Drawing.Point(320, 252)
        Me.SwitchConfigFormatoCorte.MenuManager = Me.ribbonControl1
        Me.SwitchConfigFormatoCorte.Name = "SwitchConfigFormatoCorte"
        Me.SwitchConfigFormatoCorte.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SwitchConfigFormatoCorte.Properties.Appearance.Options.UseFont = True
        Me.SwitchConfigFormatoCorte.Properties.OffText = "NO"
        Me.SwitchConfigFormatoCorte.Properties.OnText = "SI"
        Me.SwitchConfigFormatoCorte.Size = New System.Drawing.Size(118, 24)
        Me.SwitchConfigFormatoCorte.TabIndex = 97
        '
        'LabelControl193
        '
        Me.LabelControl193.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl193.Appearance.Options.UseFont = True
        Me.LabelControl193.Location = New System.Drawing.Point(75, 220)
        Me.LabelControl193.Name = "LabelControl193"
        Me.LabelControl193.Size = New System.Drawing.Size(129, 13)
        Me.LabelControl193.TabIndex = 96
        Me.LabelControl193.Text = "Tipo cobro predeterminado"
        '
        'SwitchConfigConCre
        '
        Me.SwitchConfigConCre.Location = New System.Drawing.Point(320, 215)
        Me.SwitchConfigConCre.MenuManager = Me.ribbonControl1
        Me.SwitchConfigConCre.Name = "SwitchConfigConCre"
        Me.SwitchConfigConCre.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SwitchConfigConCre.Properties.Appearance.Options.UseFont = True
        Me.SwitchConfigConCre.Properties.OffText = "CONTADO"
        Me.SwitchConfigConCre.Properties.OnText = "CRÉDITO"
        Me.SwitchConfigConCre.Size = New System.Drawing.Size(129, 24)
        Me.SwitchConfigConCre.TabIndex = 95
        '
        'lbventasImprime
        '
        Me.lbventasImprime.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbventasImprime.Appearance.Options.UseFont = True
        Me.lbventasImprime.Location = New System.Drawing.Point(75, 130)
        Me.lbventasImprime.Name = "lbventasImprime"
        Me.lbventasImprime.Size = New System.Drawing.Size(157, 13)
        Me.lbventasImprime.TabIndex = 94
        Me.lbventasImprime.Text = "Imprime Ticket al Guardar Venta:"
        '
        'SwitchImprimirTicket
        '
        Me.SwitchImprimirTicket.Location = New System.Drawing.Point(319, 125)
        Me.SwitchImprimirTicket.MenuManager = Me.ribbonControl1
        Me.SwitchImprimirTicket.Name = "SwitchImprimirTicket"
        Me.SwitchImprimirTicket.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SwitchImprimirTicket.Properties.Appearance.Options.UseFont = True
        Me.SwitchImprimirTicket.Properties.OffText = "NO"
        Me.SwitchImprimirTicket.Properties.OnText = "SI"
        Me.SwitchImprimirTicket.Size = New System.Drawing.Size(99, 24)
        Me.SwitchImprimirTicket.TabIndex = 93
        '
        'LabelControl48
        '
        Me.LabelControl48.Appearance.Font = New System.Drawing.Font("Tahoma", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl48.Appearance.Options.UseFont = True
        Me.LabelControl48.Location = New System.Drawing.Point(71, 37)
        Me.LabelControl48.Name = "LabelControl48"
        Me.LabelControl48.Size = New System.Drawing.Size(278, 25)
        Me.LabelControl48.TabIndex = 82
        Me.LabelControl48.Text = "Configuraciones Generales"
        '
        'SwitchConfigVerificaExistencia
        '
        Me.SwitchConfigVerificaExistencia.Location = New System.Drawing.Point(319, 88)
        Me.SwitchConfigVerificaExistencia.MenuManager = Me.ribbonControl1
        Me.SwitchConfigVerificaExistencia.Name = "SwitchConfigVerificaExistencia"
        Me.SwitchConfigVerificaExistencia.Properties.OffText = "NO"
        Me.SwitchConfigVerificaExistencia.Properties.OnText = "SI"
        Me.SwitchConfigVerificaExistencia.Size = New System.Drawing.Size(95, 24)
        Me.SwitchConfigVerificaExistencia.TabIndex = 80
        '
        'LabelControl47
        '
        Me.LabelControl47.Location = New System.Drawing.Point(75, 93)
        Me.LabelControl47.Name = "LabelControl47"
        Me.LabelControl47.Size = New System.Drawing.Size(154, 13)
        Me.LabelControl47.TabIndex = 81
        Me.LabelControl47.Text = "Permitir inventario en negativo: "
        '
        'txtConfigClaveVerificaExistencia
        '
        Me.txtConfigClaveVerificaExistencia.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtConfigClaveVerificaExistencia.Location = New System.Drawing.Point(682, 125)
        Me.txtConfigClaveVerificaExistencia.Name = "txtConfigClaveVerificaExistencia"
        Me.txtConfigClaveVerificaExistencia.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtConfigClaveVerificaExistencia.Size = New System.Drawing.Size(125, 23)
        Me.txtConfigClaveVerificaExistencia.TabIndex = 83
        '
        'LabelControl51
        '
        Me.LabelControl51.Location = New System.Drawing.Point(489, 130)
        Me.LabelControl51.Name = "LabelControl51"
        Me.LabelControl51.Size = New System.Drawing.Size(164, 13)
        Me.LabelControl51.TabIndex = 84
        Me.LabelControl51.Text = "Clave para autorizaciones ADMIN:"
        '
        'SwitchConfigModoPOS
        '
        Me.SwitchConfigModoPOS.Location = New System.Drawing.Point(319, 310)
        Me.SwitchConfigModoPOS.MenuManager = Me.ribbonControl1
        Me.SwitchConfigModoPOS.Name = "SwitchConfigModoPOS"
        Me.SwitchConfigModoPOS.Properties.OffText = "NO"
        Me.SwitchConfigModoPOS.Properties.OnText = "SI"
        Me.SwitchConfigModoPOS.Size = New System.Drawing.Size(95, 24)
        Me.SwitchConfigModoPOS.TabIndex = 85
        '
        'LabelControl67
        '
        Me.LabelControl67.Location = New System.Drawing.Point(76, 315)
        Me.LabelControl67.Name = "LabelControl67"
        Me.LabelControl67.Size = New System.Drawing.Size(193, 13)
        Me.LabelControl67.TabIndex = 86
        Me.LabelControl67.Text = "Habilita uso de decimales en cantidades:"
        '
        'SwitchConfigInternet
        '
        Me.SwitchConfigInternet.Location = New System.Drawing.Point(319, 168)
        Me.SwitchConfigInternet.MenuManager = Me.ribbonControl1
        Me.SwitchConfigInternet.Name = "SwitchConfigInternet"
        Me.SwitchConfigInternet.Properties.OffText = "NO"
        Me.SwitchConfigInternet.Properties.OnText = "SI"
        Me.SwitchConfigInternet.Size = New System.Drawing.Size(95, 24)
        Me.SwitchConfigInternet.TabIndex = 87
        '
        'LabelControl68
        '
        Me.LabelControl68.Location = New System.Drawing.Point(75, 168)
        Me.LabelControl68.Name = "LabelControl68"
        Me.LabelControl68.Size = New System.Drawing.Size(179, 26)
        Me.LabelControl68.TabIndex = 88
        Me.LabelControl68.Text = "Solicita clave Administrador al asignar" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Embarque a Pedido con Cambio (K):"
        '
        'cmdConfigVerPassAutoriza
        '
        Me.cmdConfigVerPassAutoriza.ImageOptions.Image = CType(resources.GetObject("cmdConfigVerPassAutoriza.ImageOptions.Image"), System.Drawing.Image)
        Me.cmdConfigVerPassAutoriza.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter
        Me.cmdConfigVerPassAutoriza.Location = New System.Drawing.Point(810, 124)
        Me.cmdConfigVerPassAutoriza.Name = "cmdConfigVerPassAutoriza"
        Me.cmdConfigVerPassAutoriza.Size = New System.Drawing.Size(30, 23)
        Me.cmdConfigVerPassAutoriza.TabIndex = 89
        Me.cmdConfigVerPassAutoriza.TabStop = False
        '
        'cmdConfigGuardarClave
        '
        Me.cmdConfigGuardarClave.ImageOptions.Image = CType(resources.GetObject("cmdConfigGuardarClave.ImageOptions.Image"), System.Drawing.Image)
        Me.cmdConfigGuardarClave.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter
        Me.cmdConfigGuardarClave.Location = New System.Drawing.Point(856, 121)
        Me.cmdConfigGuardarClave.Name = "cmdConfigGuardarClave"
        Me.cmdConfigGuardarClave.Size = New System.Drawing.Size(56, 28)
        Me.cmdConfigGuardarClave.TabIndex = 90
        Me.cmdConfigGuardarClave.TabStop = False
        '
        'NPConfig_Permisos
        '
        Me.NPConfig_Permisos.Controls.Add(Me.btnConfigPermisosP2)
        Me.NPConfig_Permisos.Controls.Add(Me.XtraScrollableControl1)
        Me.NPConfig_Permisos.Controls.Add(Me.LabelControl186)
        Me.NPConfig_Permisos.Controls.Add(Me.LabelControl185)
        Me.NPConfig_Permisos.Controls.Add(Me.LabelControl184)
        Me.NPConfig_Permisos.Controls.Add(Me.LabelControl61)
        Me.NPConfig_Permisos.Controls.Add(Me.LabelControl102)
        Me.NPConfig_Permisos.Controls.Add(Me.LabelControl101)
        Me.NPConfig_Permisos.Name = "NPConfig_Permisos"
        Me.NPConfig_Permisos.Size = New System.Drawing.Size(1053, 582)
        '
        'btnConfigPermisosP2
        '
        Me.btnConfigPermisosP2.Location = New System.Drawing.Point(913, 61)
        Me.btnConfigPermisosP2.Name = "btnConfigPermisosP2"
        Me.btnConfigPermisosP2.Size = New System.Drawing.Size(103, 31)
        Me.btnConfigPermisosP2.TabIndex = 186
        Me.btnConfigPermisosP2.Text = "Permisos P.2 ->"
        '
        'XtraScrollableControl1
        '
        Me.XtraScrollableControl1.AllowTouchScroll = True
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoN618)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoN518)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoN418)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoSup18)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoOp18)
        Me.XtraScrollableControl1.Controls.Add(Me.LabelControl54)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoN617)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoN517)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoN417)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoSup17)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoOp17)
        Me.XtraScrollableControl1.Controls.Add(Me.LabelControl52)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoN616)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoN516)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoN416)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoSup16)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoOp16)
        Me.XtraScrollableControl1.Controls.Add(Me.LabelControl50)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoN615)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoN515)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoN415)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoSup15)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoOp15)
        Me.XtraScrollableControl1.Controls.Add(Me.LabelControl49)
        Me.XtraScrollableControl1.Controls.Add(Me.LabelControl62)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoN614)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoSup5)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoN514)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoSup4)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoN414)
        Me.XtraScrollableControl1.Controls.Add(Me.LabelControl103)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoSup14)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoSup3)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoOp14)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoOp6)
        Me.XtraScrollableControl1.Controls.Add(Me.LabelControl210)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoSup2)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoN613)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoSup6)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoN513)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoSup1)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoN413)
        Me.XtraScrollableControl1.Controls.Add(Me.LabelControl117)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoSup13)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoOp5)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoOp13)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoOp7)
        Me.XtraScrollableControl1.Controls.Add(Me.LabelControl209)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoOp4)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoN612)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoSup7)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoN611)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoOp3)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoN610)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoOp2)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoN61)
        Me.XtraScrollableControl1.Controls.Add(Me.LabelControl66)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoN69)
        Me.XtraScrollableControl1.Controls.Add(Me.LabelControl123)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoN68)
        Me.XtraScrollableControl1.Controls.Add(Me.LabelControl65)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoN62)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoOp8)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoN63)
        Me.XtraScrollableControl1.Controls.Add(Me.LabelControl64)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoN64)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoSup8)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoN67)
        Me.XtraScrollableControl1.Controls.Add(Me.LabelControl63)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoN65)
        Me.XtraScrollableControl1.Controls.Add(Me.LabelControl134)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoN66)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoOp9)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoOp1)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoN512)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoSup9)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoN511)
        Me.XtraScrollableControl1.Controls.Add(Me.LabelControl149)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoN510)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoOp10)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoN51)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoSup10)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoN59)
        Me.XtraScrollableControl1.Controls.Add(Me.LabelControl162)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoN58)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoOp11)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoN52)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoSup11)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoN53)
        Me.XtraScrollableControl1.Controls.Add(Me.LabelControl33)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoN54)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoOp12)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoN57)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoSup12)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoN55)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoN46)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoN56)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoN45)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoN47)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoN412)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoN44)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoN411)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoN43)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoN410)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoN42)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoN41)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoN48)
        Me.XtraScrollableControl1.Controls.Add(Me.SwitchPermisoN49)
        Me.XtraScrollableControl1.FireScrollEventOnMouseWheel = True
        Me.XtraScrollableControl1.Location = New System.Drawing.Point(15, 40)
        Me.XtraScrollableControl1.Name = "XtraScrollableControl1"
        Me.XtraScrollableControl1.Size = New System.Drawing.Size(892, 614)
        Me.XtraScrollableControl1.TabIndex = 185
        '
        'SwitchPermisoN618
        '
        Me.SwitchPermisoN618.Location = New System.Drawing.Point(746, 485)
        Me.SwitchPermisoN618.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN618.Name = "SwitchPermisoN618"
        Me.SwitchPermisoN618.Properties.OffText = "NO"
        Me.SwitchPermisoN618.Properties.OnText = "SI"
        Me.SwitchPermisoN618.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN618.TabIndex = 208
        '
        'SwitchPermisoN518
        '
        Me.SwitchPermisoN518.Location = New System.Drawing.Point(640, 485)
        Me.SwitchPermisoN518.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN518.Name = "SwitchPermisoN518"
        Me.SwitchPermisoN518.Properties.OffText = "NO"
        Me.SwitchPermisoN518.Properties.OnText = "SI"
        Me.SwitchPermisoN518.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN518.TabIndex = 207
        '
        'SwitchPermisoN418
        '
        Me.SwitchPermisoN418.Location = New System.Drawing.Point(532, 485)
        Me.SwitchPermisoN418.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN418.Name = "SwitchPermisoN418"
        Me.SwitchPermisoN418.Properties.OffText = "NO"
        Me.SwitchPermisoN418.Properties.OnText = "SI"
        Me.SwitchPermisoN418.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN418.TabIndex = 206
        '
        'SwitchPermisoSup18
        '
        Me.SwitchPermisoSup18.Location = New System.Drawing.Point(285, 485)
        Me.SwitchPermisoSup18.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoSup18.Name = "SwitchPermisoSup18"
        Me.SwitchPermisoSup18.Properties.Appearance.ForeColor = System.Drawing.Color.DarkCyan
        Me.SwitchPermisoSup18.Properties.Appearance.Options.UseForeColor = True
        Me.SwitchPermisoSup18.Properties.OffText = "NO"
        Me.SwitchPermisoSup18.Properties.OnText = "SI"
        Me.SwitchPermisoSup18.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoSup18.TabIndex = 205
        '
        'SwitchPermisoOp18
        '
        Me.SwitchPermisoOp18.Location = New System.Drawing.Point(398, 485)
        Me.SwitchPermisoOp18.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoOp18.Name = "SwitchPermisoOp18"
        Me.SwitchPermisoOp18.Properties.OffText = "NO"
        Me.SwitchPermisoOp18.Properties.OnText = "SI"
        Me.SwitchPermisoOp18.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoOp18.TabIndex = 204
        '
        'LabelControl54
        '
        Me.LabelControl54.Location = New System.Drawing.Point(27, 490)
        Me.LabelControl54.Name = "LabelControl54"
        Me.LabelControl54.Size = New System.Drawing.Size(178, 13)
        Me.LabelControl54.TabIndex = 203
        Me.LabelControl54.Text = "18) Oculta las existencias en VENTAS"
        '
        'SwitchPermisoN617
        '
        Me.SwitchPermisoN617.Location = New System.Drawing.Point(746, 457)
        Me.SwitchPermisoN617.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN617.Name = "SwitchPermisoN617"
        Me.SwitchPermisoN617.Properties.OffText = "NO"
        Me.SwitchPermisoN617.Properties.OnText = "SI"
        Me.SwitchPermisoN617.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN617.TabIndex = 202
        '
        'SwitchPermisoN517
        '
        Me.SwitchPermisoN517.Location = New System.Drawing.Point(640, 457)
        Me.SwitchPermisoN517.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN517.Name = "SwitchPermisoN517"
        Me.SwitchPermisoN517.Properties.OffText = "NO"
        Me.SwitchPermisoN517.Properties.OnText = "SI"
        Me.SwitchPermisoN517.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN517.TabIndex = 201
        '
        'SwitchPermisoN417
        '
        Me.SwitchPermisoN417.Location = New System.Drawing.Point(532, 457)
        Me.SwitchPermisoN417.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN417.Name = "SwitchPermisoN417"
        Me.SwitchPermisoN417.Properties.OffText = "NO"
        Me.SwitchPermisoN417.Properties.OnText = "SI"
        Me.SwitchPermisoN417.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN417.TabIndex = 200
        '
        'SwitchPermisoSup17
        '
        Me.SwitchPermisoSup17.Location = New System.Drawing.Point(285, 457)
        Me.SwitchPermisoSup17.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoSup17.Name = "SwitchPermisoSup17"
        Me.SwitchPermisoSup17.Properties.Appearance.ForeColor = System.Drawing.Color.DarkCyan
        Me.SwitchPermisoSup17.Properties.Appearance.Options.UseForeColor = True
        Me.SwitchPermisoSup17.Properties.OffText = "NO"
        Me.SwitchPermisoSup17.Properties.OnText = "SI"
        Me.SwitchPermisoSup17.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoSup17.TabIndex = 199
        '
        'SwitchPermisoOp17
        '
        Me.SwitchPermisoOp17.Location = New System.Drawing.Point(398, 457)
        Me.SwitchPermisoOp17.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoOp17.Name = "SwitchPermisoOp17"
        Me.SwitchPermisoOp17.Properties.OffText = "NO"
        Me.SwitchPermisoOp17.Properties.OnText = "SI"
        Me.SwitchPermisoOp17.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoOp17.TabIndex = 198
        '
        'LabelControl52
        '
        Me.LabelControl52.Location = New System.Drawing.Point(27, 462)
        Me.LabelControl52.Name = "LabelControl52"
        Me.LabelControl52.Size = New System.Drawing.Size(227, 13)
        Me.LabelControl52.TabIndex = 197
        Me.LabelControl52.Text = "17) Establecer plantilla de productos en la nube"
        '
        'SwitchPermisoN616
        '
        Me.SwitchPermisoN616.Location = New System.Drawing.Point(746, 429)
        Me.SwitchPermisoN616.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN616.Name = "SwitchPermisoN616"
        Me.SwitchPermisoN616.Properties.OffText = "NO"
        Me.SwitchPermisoN616.Properties.OnText = "SI"
        Me.SwitchPermisoN616.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN616.TabIndex = 196
        '
        'SwitchPermisoN516
        '
        Me.SwitchPermisoN516.Location = New System.Drawing.Point(640, 429)
        Me.SwitchPermisoN516.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN516.Name = "SwitchPermisoN516"
        Me.SwitchPermisoN516.Properties.OffText = "NO"
        Me.SwitchPermisoN516.Properties.OnText = "SI"
        Me.SwitchPermisoN516.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN516.TabIndex = 195
        '
        'SwitchPermisoN416
        '
        Me.SwitchPermisoN416.Location = New System.Drawing.Point(532, 429)
        Me.SwitchPermisoN416.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN416.Name = "SwitchPermisoN416"
        Me.SwitchPermisoN416.Properties.OffText = "NO"
        Me.SwitchPermisoN416.Properties.OnText = "SI"
        Me.SwitchPermisoN416.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN416.TabIndex = 194
        '
        'SwitchPermisoSup16
        '
        Me.SwitchPermisoSup16.Location = New System.Drawing.Point(285, 429)
        Me.SwitchPermisoSup16.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoSup16.Name = "SwitchPermisoSup16"
        Me.SwitchPermisoSup16.Properties.Appearance.ForeColor = System.Drawing.Color.DarkCyan
        Me.SwitchPermisoSup16.Properties.Appearance.Options.UseForeColor = True
        Me.SwitchPermisoSup16.Properties.OffText = "NO"
        Me.SwitchPermisoSup16.Properties.OnText = "SI"
        Me.SwitchPermisoSup16.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoSup16.TabIndex = 193
        '
        'SwitchPermisoOp16
        '
        Me.SwitchPermisoOp16.Location = New System.Drawing.Point(398, 429)
        Me.SwitchPermisoOp16.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoOp16.Name = "SwitchPermisoOp16"
        Me.SwitchPermisoOp16.Properties.OffText = "NO"
        Me.SwitchPermisoOp16.Properties.OnText = "SI"
        Me.SwitchPermisoOp16.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoOp16.TabIndex = 192
        '
        'LabelControl50
        '
        Me.LabelControl50.Location = New System.Drawing.Point(27, 434)
        Me.LabelControl50.Name = "LabelControl50"
        Me.LabelControl50.Size = New System.Drawing.Size(170, 13)
        Me.LabelControl50.TabIndex = 191
        Me.LabelControl50.Text = "16) Realizar SALIDAS de Inventario"
        '
        'SwitchPermisoN615
        '
        Me.SwitchPermisoN615.Location = New System.Drawing.Point(746, 399)
        Me.SwitchPermisoN615.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN615.Name = "SwitchPermisoN615"
        Me.SwitchPermisoN615.Properties.OffText = "NO"
        Me.SwitchPermisoN615.Properties.OnText = "SI"
        Me.SwitchPermisoN615.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN615.TabIndex = 190
        '
        'SwitchPermisoN515
        '
        Me.SwitchPermisoN515.Location = New System.Drawing.Point(640, 399)
        Me.SwitchPermisoN515.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN515.Name = "SwitchPermisoN515"
        Me.SwitchPermisoN515.Properties.OffText = "NO"
        Me.SwitchPermisoN515.Properties.OnText = "SI"
        Me.SwitchPermisoN515.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN515.TabIndex = 189
        '
        'SwitchPermisoN415
        '
        Me.SwitchPermisoN415.Location = New System.Drawing.Point(532, 399)
        Me.SwitchPermisoN415.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN415.Name = "SwitchPermisoN415"
        Me.SwitchPermisoN415.Properties.OffText = "NO"
        Me.SwitchPermisoN415.Properties.OnText = "SI"
        Me.SwitchPermisoN415.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN415.TabIndex = 188
        '
        'SwitchPermisoSup15
        '
        Me.SwitchPermisoSup15.Location = New System.Drawing.Point(285, 399)
        Me.SwitchPermisoSup15.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoSup15.Name = "SwitchPermisoSup15"
        Me.SwitchPermisoSup15.Properties.Appearance.ForeColor = System.Drawing.Color.DarkCyan
        Me.SwitchPermisoSup15.Properties.Appearance.Options.UseForeColor = True
        Me.SwitchPermisoSup15.Properties.OffText = "NO"
        Me.SwitchPermisoSup15.Properties.OnText = "SI"
        Me.SwitchPermisoSup15.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoSup15.TabIndex = 187
        '
        'SwitchPermisoOp15
        '
        Me.SwitchPermisoOp15.Location = New System.Drawing.Point(398, 399)
        Me.SwitchPermisoOp15.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoOp15.Name = "SwitchPermisoOp15"
        Me.SwitchPermisoOp15.Properties.OffText = "NO"
        Me.SwitchPermisoOp15.Properties.OnText = "SI"
        Me.SwitchPermisoOp15.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoOp15.TabIndex = 186
        '
        'LabelControl49
        '
        Me.LabelControl49.Location = New System.Drawing.Point(27, 404)
        Me.LabelControl49.Name = "LabelControl49"
        Me.LabelControl49.Size = New System.Drawing.Size(181, 13)
        Me.LabelControl49.TabIndex = 185
        Me.LabelControl49.Text = "15) Realizar ENTRADAS de Inventario"
        '
        'LabelControl62
        '
        Me.LabelControl62.Location = New System.Drawing.Point(27, 3)
        Me.LabelControl62.Name = "LabelControl62"
        Me.LabelControl62.Size = New System.Drawing.Size(149, 13)
        Me.LabelControl62.TabIndex = 97
        Me.LabelControl62.Text = "1) Ingresar VENTAS / PEDIDOS"
        '
        'SwitchPermisoN614
        '
        Me.SwitchPermisoN614.Location = New System.Drawing.Point(746, 369)
        Me.SwitchPermisoN614.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN614.Name = "SwitchPermisoN614"
        Me.SwitchPermisoN614.Properties.OffText = "NO"
        Me.SwitchPermisoN614.Properties.OnText = "SI"
        Me.SwitchPermisoN614.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN614.TabIndex = 184
        '
        'SwitchPermisoSup5
        '
        Me.SwitchPermisoSup5.Location = New System.Drawing.Point(285, 107)
        Me.SwitchPermisoSup5.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoSup5.Name = "SwitchPermisoSup5"
        Me.SwitchPermisoSup5.Properties.Appearance.ForeColor = System.Drawing.Color.DarkCyan
        Me.SwitchPermisoSup5.Properties.Appearance.Options.UseForeColor = True
        Me.SwitchPermisoSup5.Properties.OffText = "NO"
        Me.SwitchPermisoSup5.Properties.OnText = "SI"
        Me.SwitchPermisoSup5.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoSup5.TabIndex = 110
        '
        'SwitchPermisoN514
        '
        Me.SwitchPermisoN514.Location = New System.Drawing.Point(640, 369)
        Me.SwitchPermisoN514.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN514.Name = "SwitchPermisoN514"
        Me.SwitchPermisoN514.Properties.OffText = "NO"
        Me.SwitchPermisoN514.Properties.OnText = "SI"
        Me.SwitchPermisoN514.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN514.TabIndex = 183
        '
        'SwitchPermisoSup4
        '
        Me.SwitchPermisoSup4.Location = New System.Drawing.Point(285, 80)
        Me.SwitchPermisoSup4.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoSup4.Name = "SwitchPermisoSup4"
        Me.SwitchPermisoSup4.Properties.Appearance.ForeColor = System.Drawing.Color.DarkCyan
        Me.SwitchPermisoSup4.Properties.Appearance.Options.UseForeColor = True
        Me.SwitchPermisoSup4.Properties.OffText = "NO"
        Me.SwitchPermisoSup4.Properties.OnText = "SI"
        Me.SwitchPermisoSup4.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoSup4.TabIndex = 109
        '
        'SwitchPermisoN414
        '
        Me.SwitchPermisoN414.Location = New System.Drawing.Point(532, 369)
        Me.SwitchPermisoN414.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN414.Name = "SwitchPermisoN414"
        Me.SwitchPermisoN414.Properties.OffText = "NO"
        Me.SwitchPermisoN414.Properties.OnText = "SI"
        Me.SwitchPermisoN414.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN414.TabIndex = 182
        '
        'LabelControl103
        '
        Me.LabelControl103.Location = New System.Drawing.Point(27, 139)
        Me.LabelControl103.Name = "LabelControl103"
        Me.LabelControl103.Size = New System.Drawing.Size(132, 13)
        Me.LabelControl103.TabIndex = 113
        Me.LabelControl103.Text = "6) Cambiar Configuraciones"
        '
        'SwitchPermisoSup14
        '
        Me.SwitchPermisoSup14.Location = New System.Drawing.Point(285, 369)
        Me.SwitchPermisoSup14.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoSup14.Name = "SwitchPermisoSup14"
        Me.SwitchPermisoSup14.Properties.Appearance.ForeColor = System.Drawing.Color.DarkCyan
        Me.SwitchPermisoSup14.Properties.Appearance.Options.UseForeColor = True
        Me.SwitchPermisoSup14.Properties.OffText = "NO"
        Me.SwitchPermisoSup14.Properties.OnText = "SI"
        Me.SwitchPermisoSup14.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoSup14.TabIndex = 181
        '
        'SwitchPermisoSup3
        '
        Me.SwitchPermisoSup3.Location = New System.Drawing.Point(285, 53)
        Me.SwitchPermisoSup3.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoSup3.Name = "SwitchPermisoSup3"
        Me.SwitchPermisoSup3.Properties.Appearance.ForeColor = System.Drawing.Color.DarkCyan
        Me.SwitchPermisoSup3.Properties.Appearance.Options.UseForeColor = True
        Me.SwitchPermisoSup3.Properties.OffText = "NO"
        Me.SwitchPermisoSup3.Properties.OnText = "SI"
        Me.SwitchPermisoSup3.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoSup3.TabIndex = 108
        '
        'SwitchPermisoOp14
        '
        Me.SwitchPermisoOp14.Location = New System.Drawing.Point(398, 369)
        Me.SwitchPermisoOp14.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoOp14.Name = "SwitchPermisoOp14"
        Me.SwitchPermisoOp14.Properties.OffText = "NO"
        Me.SwitchPermisoOp14.Properties.OnText = "SI"
        Me.SwitchPermisoOp14.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoOp14.TabIndex = 180
        '
        'SwitchPermisoOp6
        '
        Me.SwitchPermisoOp6.Location = New System.Drawing.Point(398, 134)
        Me.SwitchPermisoOp6.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoOp6.Name = "SwitchPermisoOp6"
        Me.SwitchPermisoOp6.Properties.OffText = "NO"
        Me.SwitchPermisoOp6.Properties.OnText = "SI"
        Me.SwitchPermisoOp6.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoOp6.TabIndex = 114
        '
        'LabelControl210
        '
        Me.LabelControl210.Location = New System.Drawing.Point(27, 374)
        Me.LabelControl210.Name = "LabelControl210"
        Me.LabelControl210.Size = New System.Drawing.Size(199, 13)
        Me.LabelControl210.TabIndex = 179
        Me.LabelControl210.Text = "14) Realizar Transferencias de Inventario"
        '
        'SwitchPermisoSup2
        '
        Me.SwitchPermisoSup2.Location = New System.Drawing.Point(285, 25)
        Me.SwitchPermisoSup2.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoSup2.Name = "SwitchPermisoSup2"
        Me.SwitchPermisoSup2.Properties.Appearance.ForeColor = System.Drawing.Color.DarkCyan
        Me.SwitchPermisoSup2.Properties.Appearance.Options.UseForeColor = True
        Me.SwitchPermisoSup2.Properties.OffText = "NO"
        Me.SwitchPermisoSup2.Properties.OnText = "SI"
        Me.SwitchPermisoSup2.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoSup2.TabIndex = 107
        '
        'SwitchPermisoN613
        '
        Me.SwitchPermisoN613.Location = New System.Drawing.Point(746, 339)
        Me.SwitchPermisoN613.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN613.Name = "SwitchPermisoN613"
        Me.SwitchPermisoN613.Properties.OffText = "NO"
        Me.SwitchPermisoN613.Properties.OnText = "SI"
        Me.SwitchPermisoN613.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN613.TabIndex = 178
        '
        'SwitchPermisoSup6
        '
        Me.SwitchPermisoSup6.Location = New System.Drawing.Point(285, 134)
        Me.SwitchPermisoSup6.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoSup6.Name = "SwitchPermisoSup6"
        Me.SwitchPermisoSup6.Properties.Appearance.ForeColor = System.Drawing.Color.DarkCyan
        Me.SwitchPermisoSup6.Properties.Appearance.Options.UseForeColor = True
        Me.SwitchPermisoSup6.Properties.OffText = "NO"
        Me.SwitchPermisoSup6.Properties.OnText = "SI"
        Me.SwitchPermisoSup6.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoSup6.TabIndex = 115
        '
        'SwitchPermisoN513
        '
        Me.SwitchPermisoN513.Location = New System.Drawing.Point(640, 339)
        Me.SwitchPermisoN513.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN513.Name = "SwitchPermisoN513"
        Me.SwitchPermisoN513.Properties.OffText = "NO"
        Me.SwitchPermisoN513.Properties.OnText = "SI"
        Me.SwitchPermisoN513.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN513.TabIndex = 177
        '
        'SwitchPermisoSup1
        '
        Me.SwitchPermisoSup1.Location = New System.Drawing.Point(285, -2)
        Me.SwitchPermisoSup1.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoSup1.Name = "SwitchPermisoSup1"
        Me.SwitchPermisoSup1.Properties.Appearance.ForeColor = System.Drawing.Color.DarkCyan
        Me.SwitchPermisoSup1.Properties.Appearance.Options.UseForeColor = True
        Me.SwitchPermisoSup1.Properties.OffText = "NO"
        Me.SwitchPermisoSup1.Properties.OnText = "SI"
        Me.SwitchPermisoSup1.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoSup1.TabIndex = 106
        '
        'SwitchPermisoN413
        '
        Me.SwitchPermisoN413.Location = New System.Drawing.Point(532, 339)
        Me.SwitchPermisoN413.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN413.Name = "SwitchPermisoN413"
        Me.SwitchPermisoN413.Properties.OffText = "NO"
        Me.SwitchPermisoN413.Properties.OnText = "SI"
        Me.SwitchPermisoN413.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN413.TabIndex = 176
        '
        'LabelControl117
        '
        Me.LabelControl117.Location = New System.Drawing.Point(27, 167)
        Me.LabelControl117.Name = "LabelControl117"
        Me.LabelControl117.Size = New System.Drawing.Size(114, 13)
        Me.LabelControl117.TabIndex = 116
        Me.LabelControl117.Text = "7) Acceso a Inventarios"
        '
        'SwitchPermisoSup13
        '
        Me.SwitchPermisoSup13.Location = New System.Drawing.Point(285, 339)
        Me.SwitchPermisoSup13.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoSup13.Name = "SwitchPermisoSup13"
        Me.SwitchPermisoSup13.Properties.Appearance.ForeColor = System.Drawing.Color.DarkCyan
        Me.SwitchPermisoSup13.Properties.Appearance.Options.UseForeColor = True
        Me.SwitchPermisoSup13.Properties.OffText = "NO"
        Me.SwitchPermisoSup13.Properties.OnText = "SI"
        Me.SwitchPermisoSup13.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoSup13.TabIndex = 175
        '
        'SwitchPermisoOp5
        '
        Me.SwitchPermisoOp5.Location = New System.Drawing.Point(398, 107)
        Me.SwitchPermisoOp5.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoOp5.Name = "SwitchPermisoOp5"
        Me.SwitchPermisoOp5.Properties.OffText = "NO"
        Me.SwitchPermisoOp5.Properties.OnText = "SI"
        Me.SwitchPermisoOp5.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoOp5.TabIndex = 105
        '
        'SwitchPermisoOp13
        '
        Me.SwitchPermisoOp13.Location = New System.Drawing.Point(398, 339)
        Me.SwitchPermisoOp13.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoOp13.Name = "SwitchPermisoOp13"
        Me.SwitchPermisoOp13.Properties.OffText = "NO"
        Me.SwitchPermisoOp13.Properties.OnText = "SI"
        Me.SwitchPermisoOp13.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoOp13.TabIndex = 174
        '
        'SwitchPermisoOp7
        '
        Me.SwitchPermisoOp7.Location = New System.Drawing.Point(398, 162)
        Me.SwitchPermisoOp7.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoOp7.Name = "SwitchPermisoOp7"
        Me.SwitchPermisoOp7.Properties.OffText = "NO"
        Me.SwitchPermisoOp7.Properties.OnText = "SI"
        Me.SwitchPermisoOp7.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoOp7.TabIndex = 117
        '
        'LabelControl209
        '
        Me.LabelControl209.Location = New System.Drawing.Point(27, 344)
        Me.LabelControl209.Name = "LabelControl209"
        Me.LabelControl209.Size = New System.Drawing.Size(163, 13)
        Me.LabelControl209.TabIndex = 173
        Me.LabelControl209.Text = "13) Ingreso a Cuentas por Cobrar"
        '
        'SwitchPermisoOp4
        '
        Me.SwitchPermisoOp4.Location = New System.Drawing.Point(398, 80)
        Me.SwitchPermisoOp4.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoOp4.Name = "SwitchPermisoOp4"
        Me.SwitchPermisoOp4.Properties.OffText = "NO"
        Me.SwitchPermisoOp4.Properties.OnText = "SI"
        Me.SwitchPermisoOp4.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoOp4.TabIndex = 104
        '
        'SwitchPermisoN612
        '
        Me.SwitchPermisoN612.Location = New System.Drawing.Point(746, 310)
        Me.SwitchPermisoN612.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN612.Name = "SwitchPermisoN612"
        Me.SwitchPermisoN612.Properties.OffText = "NO"
        Me.SwitchPermisoN612.Properties.OnText = "SI"
        Me.SwitchPermisoN612.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN612.TabIndex = 172
        '
        'SwitchPermisoSup7
        '
        Me.SwitchPermisoSup7.Location = New System.Drawing.Point(285, 162)
        Me.SwitchPermisoSup7.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoSup7.Name = "SwitchPermisoSup7"
        Me.SwitchPermisoSup7.Properties.Appearance.ForeColor = System.Drawing.Color.DarkCyan
        Me.SwitchPermisoSup7.Properties.Appearance.Options.UseForeColor = True
        Me.SwitchPermisoSup7.Properties.OffText = "NO"
        Me.SwitchPermisoSup7.Properties.OnText = "SI"
        Me.SwitchPermisoSup7.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoSup7.TabIndex = 118
        '
        'SwitchPermisoN611
        '
        Me.SwitchPermisoN611.Location = New System.Drawing.Point(746, 280)
        Me.SwitchPermisoN611.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN611.Name = "SwitchPermisoN611"
        Me.SwitchPermisoN611.Properties.OffText = "NO"
        Me.SwitchPermisoN611.Properties.OnText = "SI"
        Me.SwitchPermisoN611.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN611.TabIndex = 171
        '
        'SwitchPermisoOp3
        '
        Me.SwitchPermisoOp3.Location = New System.Drawing.Point(398, 53)
        Me.SwitchPermisoOp3.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoOp3.Name = "SwitchPermisoOp3"
        Me.SwitchPermisoOp3.Properties.OffText = "NO"
        Me.SwitchPermisoOp3.Properties.OnText = "SI"
        Me.SwitchPermisoOp3.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoOp3.TabIndex = 103
        '
        'SwitchPermisoN610
        '
        Me.SwitchPermisoN610.Location = New System.Drawing.Point(746, 249)
        Me.SwitchPermisoN610.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN610.Name = "SwitchPermisoN610"
        Me.SwitchPermisoN610.Properties.OffText = "NO"
        Me.SwitchPermisoN610.Properties.OnText = "SI"
        Me.SwitchPermisoN610.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN610.TabIndex = 170
        '
        'SwitchPermisoOp2
        '
        Me.SwitchPermisoOp2.Location = New System.Drawing.Point(398, 25)
        Me.SwitchPermisoOp2.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoOp2.Name = "SwitchPermisoOp2"
        Me.SwitchPermisoOp2.Properties.OffText = "NO"
        Me.SwitchPermisoOp2.Properties.OnText = "SI"
        Me.SwitchPermisoOp2.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoOp2.TabIndex = 102
        '
        'SwitchPermisoN61
        '
        Me.SwitchPermisoN61.Location = New System.Drawing.Point(746, -2)
        Me.SwitchPermisoN61.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN61.Name = "SwitchPermisoN61"
        Me.SwitchPermisoN61.Properties.OffText = "NO"
        Me.SwitchPermisoN61.Properties.OnText = "SI"
        Me.SwitchPermisoN61.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN61.TabIndex = 160
        '
        'LabelControl66
        '
        Me.LabelControl66.Location = New System.Drawing.Point(27, 112)
        Me.LabelControl66.Name = "LabelControl66"
        Me.LabelControl66.Size = New System.Drawing.Size(97, 13)
        Me.LabelControl66.TabIndex = 101
        Me.LabelControl66.Text = "5) Ingresar GASTOS"
        '
        'SwitchPermisoN69
        '
        Me.SwitchPermisoN69.Location = New System.Drawing.Point(746, 220)
        Me.SwitchPermisoN69.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN69.Name = "SwitchPermisoN69"
        Me.SwitchPermisoN69.Properties.OffText = "NO"
        Me.SwitchPermisoN69.Properties.OnText = "SI"
        Me.SwitchPermisoN69.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN69.TabIndex = 169
        '
        'LabelControl123
        '
        Me.LabelControl123.Location = New System.Drawing.Point(27, 195)
        Me.LabelControl123.Name = "LabelControl123"
        Me.LabelControl123.Size = New System.Drawing.Size(100, 13)
        Me.LabelControl123.TabIndex = 119
        Me.LabelControl123.Text = "8) Crear Vendedores"
        '
        'SwitchPermisoN68
        '
        Me.SwitchPermisoN68.Location = New System.Drawing.Point(746, 190)
        Me.SwitchPermisoN68.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN68.Name = "SwitchPermisoN68"
        Me.SwitchPermisoN68.Properties.OffText = "NO"
        Me.SwitchPermisoN68.Properties.OnText = "SI"
        Me.SwitchPermisoN68.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN68.TabIndex = 168
        '
        'LabelControl65
        '
        Me.LabelControl65.Location = New System.Drawing.Point(27, 85)
        Me.LabelControl65.Name = "LabelControl65"
        Me.LabelControl65.Size = New System.Drawing.Size(142, 13)
        Me.LabelControl65.TabIndex = 100
        Me.LabelControl65.Text = "4) Ingresar CORTES DE CAJA"
        '
        'SwitchPermisoN62
        '
        Me.SwitchPermisoN62.Location = New System.Drawing.Point(746, 25)
        Me.SwitchPermisoN62.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN62.Name = "SwitchPermisoN62"
        Me.SwitchPermisoN62.Properties.OffText = "NO"
        Me.SwitchPermisoN62.Properties.OnText = "SI"
        Me.SwitchPermisoN62.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN62.TabIndex = 161
        '
        'SwitchPermisoOp8
        '
        Me.SwitchPermisoOp8.Location = New System.Drawing.Point(398, 190)
        Me.SwitchPermisoOp8.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoOp8.Name = "SwitchPermisoOp8"
        Me.SwitchPermisoOp8.Properties.OffText = "NO"
        Me.SwitchPermisoOp8.Properties.OnText = "SI"
        Me.SwitchPermisoOp8.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoOp8.TabIndex = 120
        '
        'SwitchPermisoN63
        '
        Me.SwitchPermisoN63.Location = New System.Drawing.Point(746, 53)
        Me.SwitchPermisoN63.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN63.Name = "SwitchPermisoN63"
        Me.SwitchPermisoN63.Properties.OffText = "NO"
        Me.SwitchPermisoN63.Properties.OnText = "SI"
        Me.SwitchPermisoN63.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN63.TabIndex = 162
        '
        'LabelControl64
        '
        Me.LabelControl64.Location = New System.Drawing.Point(27, 58)
        Me.LabelControl64.Name = "LabelControl64"
        Me.LabelControl64.Size = New System.Drawing.Size(146, 13)
        Me.LabelControl64.TabIndex = 99
        Me.LabelControl64.Text = "3) Crear y Modificar Productos"
        '
        'SwitchPermisoN64
        '
        Me.SwitchPermisoN64.Location = New System.Drawing.Point(746, 80)
        Me.SwitchPermisoN64.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN64.Name = "SwitchPermisoN64"
        Me.SwitchPermisoN64.Properties.OffText = "NO"
        Me.SwitchPermisoN64.Properties.OnText = "SI"
        Me.SwitchPermisoN64.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN64.TabIndex = 163
        '
        'SwitchPermisoSup8
        '
        Me.SwitchPermisoSup8.Location = New System.Drawing.Point(285, 190)
        Me.SwitchPermisoSup8.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoSup8.Name = "SwitchPermisoSup8"
        Me.SwitchPermisoSup8.Properties.Appearance.ForeColor = System.Drawing.Color.DarkCyan
        Me.SwitchPermisoSup8.Properties.Appearance.Options.UseForeColor = True
        Me.SwitchPermisoSup8.Properties.OffText = "NO"
        Me.SwitchPermisoSup8.Properties.OnText = "SI"
        Me.SwitchPermisoSup8.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoSup8.TabIndex = 121
        '
        'SwitchPermisoN67
        '
        Me.SwitchPermisoN67.Location = New System.Drawing.Point(746, 162)
        Me.SwitchPermisoN67.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN67.Name = "SwitchPermisoN67"
        Me.SwitchPermisoN67.Properties.OffText = "NO"
        Me.SwitchPermisoN67.Properties.OnText = "SI"
        Me.SwitchPermisoN67.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN67.TabIndex = 167
        '
        'LabelControl63
        '
        Me.LabelControl63.Location = New System.Drawing.Point(27, 30)
        Me.LabelControl63.Name = "LabelControl63"
        Me.LabelControl63.Size = New System.Drawing.Size(106, 13)
        Me.LabelControl63.TabIndex = 98
        Me.LabelControl63.Text = "2) Ingresar COMPRAS"
        '
        'SwitchPermisoN65
        '
        Me.SwitchPermisoN65.Location = New System.Drawing.Point(746, 107)
        Me.SwitchPermisoN65.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN65.Name = "SwitchPermisoN65"
        Me.SwitchPermisoN65.Properties.OffText = "NO"
        Me.SwitchPermisoN65.Properties.OnText = "SI"
        Me.SwitchPermisoN65.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN65.TabIndex = 164
        '
        'LabelControl134
        '
        Me.LabelControl134.Location = New System.Drawing.Point(27, 225)
        Me.LabelControl134.Name = "LabelControl134"
        Me.LabelControl134.Size = New System.Drawing.Size(104, 13)
        Me.LabelControl134.TabIndex = 122
        Me.LabelControl134.Text = "9) Crear Proveedores"
        '
        'SwitchPermisoN66
        '
        Me.SwitchPermisoN66.Location = New System.Drawing.Point(746, 134)
        Me.SwitchPermisoN66.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN66.Name = "SwitchPermisoN66"
        Me.SwitchPermisoN66.Properties.OffText = "NO"
        Me.SwitchPermisoN66.Properties.OnText = "SI"
        Me.SwitchPermisoN66.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN66.TabIndex = 166
        '
        'SwitchPermisoOp9
        '
        Me.SwitchPermisoOp9.Location = New System.Drawing.Point(398, 220)
        Me.SwitchPermisoOp9.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoOp9.Name = "SwitchPermisoOp9"
        Me.SwitchPermisoOp9.Properties.OffText = "NO"
        Me.SwitchPermisoOp9.Properties.OnText = "SI"
        Me.SwitchPermisoOp9.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoOp9.TabIndex = 123
        '
        'SwitchPermisoOp1
        '
        Me.SwitchPermisoOp1.Location = New System.Drawing.Point(398, -2)
        Me.SwitchPermisoOp1.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoOp1.Name = "SwitchPermisoOp1"
        Me.SwitchPermisoOp1.Properties.OffText = "NO"
        Me.SwitchPermisoOp1.Properties.OnText = "SI"
        Me.SwitchPermisoOp1.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoOp1.TabIndex = 96
        '
        'SwitchPermisoN512
        '
        Me.SwitchPermisoN512.Location = New System.Drawing.Point(640, 310)
        Me.SwitchPermisoN512.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN512.Name = "SwitchPermisoN512"
        Me.SwitchPermisoN512.Properties.OffText = "NO"
        Me.SwitchPermisoN512.Properties.OnText = "SI"
        Me.SwitchPermisoN512.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN512.TabIndex = 159
        '
        'SwitchPermisoSup9
        '
        Me.SwitchPermisoSup9.Location = New System.Drawing.Point(285, 220)
        Me.SwitchPermisoSup9.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoSup9.Name = "SwitchPermisoSup9"
        Me.SwitchPermisoSup9.Properties.Appearance.ForeColor = System.Drawing.Color.DarkCyan
        Me.SwitchPermisoSup9.Properties.Appearance.Options.UseForeColor = True
        Me.SwitchPermisoSup9.Properties.OffText = "NO"
        Me.SwitchPermisoSup9.Properties.OnText = "SI"
        Me.SwitchPermisoSup9.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoSup9.TabIndex = 124
        '
        'SwitchPermisoN511
        '
        Me.SwitchPermisoN511.Location = New System.Drawing.Point(640, 280)
        Me.SwitchPermisoN511.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN511.Name = "SwitchPermisoN511"
        Me.SwitchPermisoN511.Properties.OffText = "NO"
        Me.SwitchPermisoN511.Properties.OnText = "SI"
        Me.SwitchPermisoN511.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN511.TabIndex = 158
        '
        'LabelControl149
        '
        Me.LabelControl149.Location = New System.Drawing.Point(27, 254)
        Me.LabelControl149.Name = "LabelControl149"
        Me.LabelControl149.Size = New System.Drawing.Size(87, 13)
        Me.LabelControl149.TabIndex = 125
        Me.LabelControl149.Text = "10) Crear Clientes"
        '
        'SwitchPermisoN510
        '
        Me.SwitchPermisoN510.Location = New System.Drawing.Point(640, 249)
        Me.SwitchPermisoN510.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN510.Name = "SwitchPermisoN510"
        Me.SwitchPermisoN510.Properties.OffText = "NO"
        Me.SwitchPermisoN510.Properties.OnText = "SI"
        Me.SwitchPermisoN510.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN510.TabIndex = 157
        '
        'SwitchPermisoOp10
        '
        Me.SwitchPermisoOp10.Location = New System.Drawing.Point(398, 249)
        Me.SwitchPermisoOp10.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoOp10.Name = "SwitchPermisoOp10"
        Me.SwitchPermisoOp10.Properties.OffText = "NO"
        Me.SwitchPermisoOp10.Properties.OnText = "SI"
        Me.SwitchPermisoOp10.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoOp10.TabIndex = 126
        '
        'SwitchPermisoN51
        '
        Me.SwitchPermisoN51.Location = New System.Drawing.Point(640, -2)
        Me.SwitchPermisoN51.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN51.Name = "SwitchPermisoN51"
        Me.SwitchPermisoN51.Properties.OffText = "NO"
        Me.SwitchPermisoN51.Properties.OnText = "SI"
        Me.SwitchPermisoN51.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN51.TabIndex = 147
        '
        'SwitchPermisoSup10
        '
        Me.SwitchPermisoSup10.Location = New System.Drawing.Point(285, 249)
        Me.SwitchPermisoSup10.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoSup10.Name = "SwitchPermisoSup10"
        Me.SwitchPermisoSup10.Properties.Appearance.ForeColor = System.Drawing.Color.DarkCyan
        Me.SwitchPermisoSup10.Properties.Appearance.Options.UseForeColor = True
        Me.SwitchPermisoSup10.Properties.OffText = "NO"
        Me.SwitchPermisoSup10.Properties.OnText = "SI"
        Me.SwitchPermisoSup10.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoSup10.TabIndex = 127
        '
        'SwitchPermisoN59
        '
        Me.SwitchPermisoN59.Location = New System.Drawing.Point(640, 220)
        Me.SwitchPermisoN59.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN59.Name = "SwitchPermisoN59"
        Me.SwitchPermisoN59.Properties.OffText = "NO"
        Me.SwitchPermisoN59.Properties.OnText = "SI"
        Me.SwitchPermisoN59.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN59.TabIndex = 156
        '
        'LabelControl162
        '
        Me.LabelControl162.Location = New System.Drawing.Point(27, 285)
        Me.LabelControl162.Name = "LabelControl162"
        Me.LabelControl162.Size = New System.Drawing.Size(186, 13)
        Me.LabelControl162.TabIndex = 128
        Me.LabelControl162.Text = "11) Acceder a Listados de Documentos"
        '
        'SwitchPermisoN58
        '
        Me.SwitchPermisoN58.Location = New System.Drawing.Point(640, 190)
        Me.SwitchPermisoN58.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN58.Name = "SwitchPermisoN58"
        Me.SwitchPermisoN58.Properties.OffText = "NO"
        Me.SwitchPermisoN58.Properties.OnText = "SI"
        Me.SwitchPermisoN58.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN58.TabIndex = 155
        '
        'SwitchPermisoOp11
        '
        Me.SwitchPermisoOp11.Location = New System.Drawing.Point(398, 280)
        Me.SwitchPermisoOp11.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoOp11.Name = "SwitchPermisoOp11"
        Me.SwitchPermisoOp11.Properties.OffText = "NO"
        Me.SwitchPermisoOp11.Properties.OnText = "SI"
        Me.SwitchPermisoOp11.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoOp11.TabIndex = 129
        '
        'SwitchPermisoN52
        '
        Me.SwitchPermisoN52.Location = New System.Drawing.Point(640, 25)
        Me.SwitchPermisoN52.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN52.Name = "SwitchPermisoN52"
        Me.SwitchPermisoN52.Properties.OffText = "NO"
        Me.SwitchPermisoN52.Properties.OnText = "SI"
        Me.SwitchPermisoN52.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN52.TabIndex = 148
        '
        'SwitchPermisoSup11
        '
        Me.SwitchPermisoSup11.Location = New System.Drawing.Point(285, 280)
        Me.SwitchPermisoSup11.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoSup11.Name = "SwitchPermisoSup11"
        Me.SwitchPermisoSup11.Properties.Appearance.ForeColor = System.Drawing.Color.DarkCyan
        Me.SwitchPermisoSup11.Properties.Appearance.Options.UseForeColor = True
        Me.SwitchPermisoSup11.Properties.OffText = "NO"
        Me.SwitchPermisoSup11.Properties.OnText = "SI"
        Me.SwitchPermisoSup11.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoSup11.TabIndex = 130
        '
        'SwitchPermisoN53
        '
        Me.SwitchPermisoN53.Location = New System.Drawing.Point(640, 53)
        Me.SwitchPermisoN53.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN53.Name = "SwitchPermisoN53"
        Me.SwitchPermisoN53.Properties.OffText = "NO"
        Me.SwitchPermisoN53.Properties.OnText = "SI"
        Me.SwitchPermisoN53.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN53.TabIndex = 149
        '
        'LabelControl33
        '
        Me.LabelControl33.Location = New System.Drawing.Point(27, 315)
        Me.LabelControl33.Name = "LabelControl33"
        Me.LabelControl33.Size = New System.Drawing.Size(140, 13)
        Me.LabelControl33.TabIndex = 131
        Me.LabelControl33.Text = "12) Ingresar DEVOLUCIONES"
        '
        'SwitchPermisoN54
        '
        Me.SwitchPermisoN54.Location = New System.Drawing.Point(640, 80)
        Me.SwitchPermisoN54.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN54.Name = "SwitchPermisoN54"
        Me.SwitchPermisoN54.Properties.OffText = "NO"
        Me.SwitchPermisoN54.Properties.OnText = "SI"
        Me.SwitchPermisoN54.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN54.TabIndex = 150
        '
        'SwitchPermisoOp12
        '
        Me.SwitchPermisoOp12.Location = New System.Drawing.Point(398, 310)
        Me.SwitchPermisoOp12.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoOp12.Name = "SwitchPermisoOp12"
        Me.SwitchPermisoOp12.Properties.OffText = "NO"
        Me.SwitchPermisoOp12.Properties.OnText = "SI"
        Me.SwitchPermisoOp12.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoOp12.TabIndex = 132
        '
        'SwitchPermisoN57
        '
        Me.SwitchPermisoN57.Location = New System.Drawing.Point(640, 162)
        Me.SwitchPermisoN57.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN57.Name = "SwitchPermisoN57"
        Me.SwitchPermisoN57.Properties.OffText = "NO"
        Me.SwitchPermisoN57.Properties.OnText = "SI"
        Me.SwitchPermisoN57.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN57.TabIndex = 154
        '
        'SwitchPermisoSup12
        '
        Me.SwitchPermisoSup12.Location = New System.Drawing.Point(285, 310)
        Me.SwitchPermisoSup12.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoSup12.Name = "SwitchPermisoSup12"
        Me.SwitchPermisoSup12.Properties.Appearance.ForeColor = System.Drawing.Color.DarkCyan
        Me.SwitchPermisoSup12.Properties.Appearance.Options.UseForeColor = True
        Me.SwitchPermisoSup12.Properties.OffText = "NO"
        Me.SwitchPermisoSup12.Properties.OnText = "SI"
        Me.SwitchPermisoSup12.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoSup12.TabIndex = 133
        '
        'SwitchPermisoN55
        '
        Me.SwitchPermisoN55.Location = New System.Drawing.Point(640, 107)
        Me.SwitchPermisoN55.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN55.Name = "SwitchPermisoN55"
        Me.SwitchPermisoN55.Properties.OffText = "NO"
        Me.SwitchPermisoN55.Properties.OnText = "SI"
        Me.SwitchPermisoN55.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN55.TabIndex = 151
        '
        'SwitchPermisoN46
        '
        Me.SwitchPermisoN46.Location = New System.Drawing.Point(532, 134)
        Me.SwitchPermisoN46.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN46.Name = "SwitchPermisoN46"
        Me.SwitchPermisoN46.Properties.OffText = "NO"
        Me.SwitchPermisoN46.Properties.OnText = "SI"
        Me.SwitchPermisoN46.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN46.TabIndex = 140
        '
        'SwitchPermisoN56
        '
        Me.SwitchPermisoN56.Location = New System.Drawing.Point(640, 134)
        Me.SwitchPermisoN56.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN56.Name = "SwitchPermisoN56"
        Me.SwitchPermisoN56.Properties.OffText = "NO"
        Me.SwitchPermisoN56.Properties.OnText = "SI"
        Me.SwitchPermisoN56.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN56.TabIndex = 153
        '
        'SwitchPermisoN45
        '
        Me.SwitchPermisoN45.Location = New System.Drawing.Point(532, 107)
        Me.SwitchPermisoN45.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN45.Name = "SwitchPermisoN45"
        Me.SwitchPermisoN45.Properties.OffText = "NO"
        Me.SwitchPermisoN45.Properties.OnText = "SI"
        Me.SwitchPermisoN45.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN45.TabIndex = 138
        '
        'SwitchPermisoN47
        '
        Me.SwitchPermisoN47.Location = New System.Drawing.Point(532, 162)
        Me.SwitchPermisoN47.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN47.Name = "SwitchPermisoN47"
        Me.SwitchPermisoN47.Properties.OffText = "NO"
        Me.SwitchPermisoN47.Properties.OnText = "SI"
        Me.SwitchPermisoN47.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN47.TabIndex = 141
        '
        'SwitchPermisoN412
        '
        Me.SwitchPermisoN412.Location = New System.Drawing.Point(532, 310)
        Me.SwitchPermisoN412.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN412.Name = "SwitchPermisoN412"
        Me.SwitchPermisoN412.Properties.OffText = "NO"
        Me.SwitchPermisoN412.Properties.OnText = "SI"
        Me.SwitchPermisoN412.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN412.TabIndex = 146
        '
        'SwitchPermisoN44
        '
        Me.SwitchPermisoN44.Location = New System.Drawing.Point(532, 80)
        Me.SwitchPermisoN44.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN44.Name = "SwitchPermisoN44"
        Me.SwitchPermisoN44.Properties.OffText = "NO"
        Me.SwitchPermisoN44.Properties.OnText = "SI"
        Me.SwitchPermisoN44.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN44.TabIndex = 137
        '
        'SwitchPermisoN411
        '
        Me.SwitchPermisoN411.Location = New System.Drawing.Point(532, 280)
        Me.SwitchPermisoN411.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN411.Name = "SwitchPermisoN411"
        Me.SwitchPermisoN411.Properties.OffText = "NO"
        Me.SwitchPermisoN411.Properties.OnText = "SI"
        Me.SwitchPermisoN411.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN411.TabIndex = 145
        '
        'SwitchPermisoN43
        '
        Me.SwitchPermisoN43.Location = New System.Drawing.Point(532, 53)
        Me.SwitchPermisoN43.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN43.Name = "SwitchPermisoN43"
        Me.SwitchPermisoN43.Properties.OffText = "NO"
        Me.SwitchPermisoN43.Properties.OnText = "SI"
        Me.SwitchPermisoN43.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN43.TabIndex = 136
        '
        'SwitchPermisoN410
        '
        Me.SwitchPermisoN410.Location = New System.Drawing.Point(532, 249)
        Me.SwitchPermisoN410.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN410.Name = "SwitchPermisoN410"
        Me.SwitchPermisoN410.Properties.OffText = "NO"
        Me.SwitchPermisoN410.Properties.OnText = "SI"
        Me.SwitchPermisoN410.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN410.TabIndex = 144
        '
        'SwitchPermisoN42
        '
        Me.SwitchPermisoN42.Location = New System.Drawing.Point(532, 25)
        Me.SwitchPermisoN42.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN42.Name = "SwitchPermisoN42"
        Me.SwitchPermisoN42.Properties.OffText = "NO"
        Me.SwitchPermisoN42.Properties.OnText = "SI"
        Me.SwitchPermisoN42.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN42.TabIndex = 135
        '
        'SwitchPermisoN41
        '
        Me.SwitchPermisoN41.Location = New System.Drawing.Point(532, -2)
        Me.SwitchPermisoN41.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN41.Name = "SwitchPermisoN41"
        Me.SwitchPermisoN41.Properties.OffText = "NO"
        Me.SwitchPermisoN41.Properties.OnText = "SI"
        Me.SwitchPermisoN41.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN41.TabIndex = 134
        '
        'SwitchPermisoN48
        '
        Me.SwitchPermisoN48.Location = New System.Drawing.Point(532, 190)
        Me.SwitchPermisoN48.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN48.Name = "SwitchPermisoN48"
        Me.SwitchPermisoN48.Properties.OffText = "NO"
        Me.SwitchPermisoN48.Properties.OnText = "SI"
        Me.SwitchPermisoN48.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN48.TabIndex = 142
        '
        'SwitchPermisoN49
        '
        Me.SwitchPermisoN49.Location = New System.Drawing.Point(532, 220)
        Me.SwitchPermisoN49.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN49.Name = "SwitchPermisoN49"
        Me.SwitchPermisoN49.Properties.OffText = "NO"
        Me.SwitchPermisoN49.Properties.OnText = "SI"
        Me.SwitchPermisoN49.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN49.TabIndex = 143
        '
        'LabelControl186
        '
        Me.LabelControl186.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl186.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl186.Appearance.Options.UseFont = True
        Me.LabelControl186.Appearance.Options.UseForeColor = True
        Me.LabelControl186.Location = New System.Drawing.Point(757, 18)
        Me.LabelControl186.Name = "LabelControl186"
        Me.LabelControl186.Size = New System.Drawing.Size(42, 16)
        Me.LabelControl186.TabIndex = 165
        Me.LabelControl186.Text = "Nivel 6"
        '
        'LabelControl185
        '
        Me.LabelControl185.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl185.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl185.Appearance.Options.UseFont = True
        Me.LabelControl185.Appearance.Options.UseForeColor = True
        Me.LabelControl185.Location = New System.Drawing.Point(651, 18)
        Me.LabelControl185.Name = "LabelControl185"
        Me.LabelControl185.Size = New System.Drawing.Size(42, 16)
        Me.LabelControl185.TabIndex = 152
        Me.LabelControl185.Text = "Nivel 5"
        '
        'LabelControl184
        '
        Me.LabelControl184.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl184.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl184.Appearance.Options.UseFont = True
        Me.LabelControl184.Appearance.Options.UseForeColor = True
        Me.LabelControl184.Location = New System.Drawing.Point(543, 18)
        Me.LabelControl184.Name = "LabelControl184"
        Me.LabelControl184.Size = New System.Drawing.Size(42, 16)
        Me.LabelControl184.TabIndex = 139
        Me.LabelControl184.Text = "Nivel 4"
        '
        'LabelControl61
        '
        Me.LabelControl61.Appearance.Font = New System.Drawing.Font("Tahoma", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl61.Appearance.Options.UseFont = True
        Me.LabelControl61.Location = New System.Drawing.Point(15, 10)
        Me.LabelControl61.Name = "LabelControl61"
        Me.LabelControl61.Size = New System.Drawing.Size(274, 25)
        Me.LabelControl61.TabIndex = 95
        Me.LabelControl61.Text = "Permisos de Usuario (P.1)"
        '
        'LabelControl102
        '
        Me.LabelControl102.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl102.Appearance.ForeColor = System.Drawing.Color.DarkCyan
        Me.LabelControl102.Appearance.Options.UseFont = True
        Me.LabelControl102.Appearance.Options.UseForeColor = True
        Me.LabelControl102.Location = New System.Drawing.Point(322, 18)
        Me.LabelControl102.Name = "LabelControl102"
        Me.LabelControl102.Size = New System.Drawing.Size(42, 16)
        Me.LabelControl102.TabIndex = 112
        Me.LabelControl102.Text = "Nivel 2"
        '
        'LabelControl101
        '
        Me.LabelControl101.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl101.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl101.Appearance.Options.UseFont = True
        Me.LabelControl101.Appearance.Options.UseForeColor = True
        Me.LabelControl101.Location = New System.Drawing.Point(431, 18)
        Me.LabelControl101.Name = "LabelControl101"
        Me.LabelControl101.Size = New System.Drawing.Size(42, 16)
        Me.LabelControl101.TabIndex = 111
        Me.LabelControl101.Text = "Nivel 3"
        '
        'NPConfig_Notificaciones
        '
        Me.NPConfig_Notificaciones.Controls.Add(Me.GroupControl3)
        Me.NPConfig_Notificaciones.Controls.Add(Me.LabelControl69)
        Me.NPConfig_Notificaciones.Controls.Add(Me.cmdConfigGuardarEmails)
        Me.NPConfig_Notificaciones.Controls.Add(Me.GroupControl1)
        Me.NPConfig_Notificaciones.Controls.Add(Me.LabelControl58)
        Me.NPConfig_Notificaciones.Controls.Add(Me.txtConfigNotEmail3)
        Me.NPConfig_Notificaciones.Controls.Add(Me.LabelControl55)
        Me.NPConfig_Notificaciones.Controls.Add(Me.txtConfigNotEmail2)
        Me.NPConfig_Notificaciones.Controls.Add(Me.txtConfigNotEmail1)
        Me.NPConfig_Notificaciones.Controls.Add(Me.LabelControl53)
        Me.NPConfig_Notificaciones.Controls.Add(Me.SwitchConfigNotSalInv)
        Me.NPConfig_Notificaciones.Controls.Add(Me.LabelControl164)
        Me.NPConfig_Notificaciones.Controls.Add(Me.SwitchConfigNotIngInv)
        Me.NPConfig_Notificaciones.Controls.Add(Me.LabelControl163)
        Me.NPConfig_Notificaciones.Controls.Add(Me.LabelControl44)
        Me.NPConfig_Notificaciones.Controls.Add(Me.SwitchConfigNotVentas)
        Me.NPConfig_Notificaciones.Controls.Add(Me.LabelControl39)
        Me.NPConfig_Notificaciones.Controls.Add(Me.SwitchConfigNotCompras)
        Me.NPConfig_Notificaciones.Controls.Add(Me.LabelControl40)
        Me.NPConfig_Notificaciones.Controls.Add(Me.SwitchConfigNotProducto)
        Me.NPConfig_Notificaciones.Controls.Add(Me.LabelControl41)
        Me.NPConfig_Notificaciones.Controls.Add(Me.SwitchConfigNotVentaSinExistencia)
        Me.NPConfig_Notificaciones.Controls.Add(Me.LabelControl42)
        Me.NPConfig_Notificaciones.Controls.Add(Me.SwitchConfigNotLimiteCaja)
        Me.NPConfig_Notificaciones.Controls.Add(Me.LabelControl43)
        Me.NPConfig_Notificaciones.Name = "NPConfig_Notificaciones"
        Me.NPConfig_Notificaciones.Size = New System.Drawing.Size(1053, 582)
        '
        'GroupControl3
        '
        Me.GroupControl3.Controls.Add(Me.LabelControl16)
        Me.GroupControl3.Controls.Add(Me.txtConfigCredencialesTwilioNumber)
        Me.GroupControl3.Controls.Add(Me.btnConfigGuardarTwilio)
        Me.GroupControl3.Controls.Add(Me.txtConfigCredencialesTwilioId)
        Me.GroupControl3.Controls.Add(Me.LabelControl19)
        Me.GroupControl3.Controls.Add(Me.LabelControl18)
        Me.GroupControl3.Controls.Add(Me.txtConfigCredencialesTwilioToken)
        Me.GroupControl3.Location = New System.Drawing.Point(608, 391)
        Me.GroupControl3.Name = "GroupControl3"
        Me.GroupControl3.Size = New System.Drawing.Size(431, 179)
        Me.GroupControl3.TabIndex = 13
        Me.GroupControl3.Text = "Credenciales Whatsapp"
        '
        'LabelControl16
        '
        Me.LabelControl16.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl16.Appearance.Options.UseFont = True
        Me.LabelControl16.Location = New System.Drawing.Point(25, 34)
        Me.LabelControl16.Name = "LabelControl16"
        Me.LabelControl16.Size = New System.Drawing.Size(50, 16)
        Me.LabelControl16.TabIndex = 5
        Me.LabelControl16.Text = "Number:"
        '
        'txtConfigCredencialesTwilioNumber
        '
        Me.txtConfigCredencialesTwilioNumber.EnterMoveNextControl = True
        Me.txtConfigCredencialesTwilioNumber.Location = New System.Drawing.Point(86, 31)
        Me.txtConfigCredencialesTwilioNumber.MenuManager = Me.ribbonControl1
        Me.txtConfigCredencialesTwilioNumber.Name = "txtConfigCredencialesTwilioNumber"
        Me.txtConfigCredencialesTwilioNumber.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtConfigCredencialesTwilioNumber.Properties.Appearance.Options.UseFont = True
        Me.txtConfigCredencialesTwilioNumber.Size = New System.Drawing.Size(306, 22)
        Me.txtConfigCredencialesTwilioNumber.TabIndex = 4
        '
        'btnConfigGuardarTwilio
        '
        Me.btnConfigGuardarTwilio.ImageOptions.Image = CType(resources.GetObject("btnConfigGuardarTwilio.ImageOptions.Image"), System.Drawing.Image)
        Me.btnConfigGuardarTwilio.Location = New System.Drawing.Point(266, 118)
        Me.btnConfigGuardarTwilio.Name = "btnConfigGuardarTwilio"
        Me.btnConfigGuardarTwilio.Size = New System.Drawing.Size(126, 50)
        Me.btnConfigGuardarTwilio.TabIndex = 11
        Me.btnConfigGuardarTwilio.Text = "Guardar"
        '
        'txtConfigCredencialesTwilioId
        '
        Me.txtConfigCredencialesTwilioId.EnterMoveNextControl = True
        Me.txtConfigCredencialesTwilioId.Location = New System.Drawing.Point(86, 59)
        Me.txtConfigCredencialesTwilioId.MenuManager = Me.ribbonControl1
        Me.txtConfigCredencialesTwilioId.Name = "txtConfigCredencialesTwilioId"
        Me.txtConfigCredencialesTwilioId.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtConfigCredencialesTwilioId.Properties.Appearance.Options.UseFont = True
        Me.txtConfigCredencialesTwilioId.Size = New System.Drawing.Size(306, 22)
        Me.txtConfigCredencialesTwilioId.TabIndex = 6
        '
        'LabelControl19
        '
        Me.LabelControl19.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl19.Appearance.Options.UseFont = True
        Me.LabelControl19.Location = New System.Drawing.Point(25, 90)
        Me.LabelControl19.Name = "LabelControl19"
        Me.LabelControl19.Size = New System.Drawing.Size(40, 16)
        Me.LabelControl19.TabIndex = 9
        Me.LabelControl19.Text = "Token:"
        '
        'LabelControl18
        '
        Me.LabelControl18.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl18.Appearance.Options.UseFont = True
        Me.LabelControl18.Location = New System.Drawing.Point(25, 62)
        Me.LabelControl18.Name = "LabelControl18"
        Me.LabelControl18.Size = New System.Drawing.Size(17, 16)
        Me.LabelControl18.TabIndex = 7
        Me.LabelControl18.Text = "ID:"
        '
        'txtConfigCredencialesTwilioToken
        '
        Me.txtConfigCredencialesTwilioToken.EnterMoveNextControl = True
        Me.txtConfigCredencialesTwilioToken.Location = New System.Drawing.Point(86, 87)
        Me.txtConfigCredencialesTwilioToken.MenuManager = Me.ribbonControl1
        Me.txtConfigCredencialesTwilioToken.Name = "txtConfigCredencialesTwilioToken"
        Me.txtConfigCredencialesTwilioToken.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtConfigCredencialesTwilioToken.Properties.Appearance.Options.UseFont = True
        Me.txtConfigCredencialesTwilioToken.Properties.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtConfigCredencialesTwilioToken.Size = New System.Drawing.Size(306, 22)
        Me.txtConfigCredencialesTwilioToken.TabIndex = 8
        '
        'LabelControl69
        '
        Me.LabelControl69.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl69.Appearance.Options.UseFont = True
        Me.LabelControl69.Location = New System.Drawing.Point(511, 159)
        Me.LabelControl69.Name = "LabelControl69"
        Me.LabelControl69.Size = New System.Drawing.Size(426, 19)
        Me.LabelControl69.TabIndex = 90
        Me.LabelControl69.Text = "Whatsapp al que se notifica (incluya código de área)"
        Me.LabelControl69.Visible = False
        '
        'cmdConfigGuardarEmails
        '
        Me.cmdConfigGuardarEmails.Appearance.Font = New System.Drawing.Font("Tahoma", 6.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdConfigGuardarEmails.Appearance.ForeColor = System.Drawing.Color.DeepSkyBlue
        Me.cmdConfigGuardarEmails.Appearance.Options.UseFont = True
        Me.cmdConfigGuardarEmails.Appearance.Options.UseForeColor = True
        Me.cmdConfigGuardarEmails.AppearanceHovered.BackColor = System.Drawing.Color.AliceBlue
        Me.cmdConfigGuardarEmails.AppearanceHovered.Options.UseBackColor = True
        Me.cmdConfigGuardarEmails.ImageOptions.Image = Global.Ares.My.Resources.Resources.bt19
        Me.cmdConfigGuardarEmails.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.cmdConfigGuardarEmails.Location = New System.Drawing.Point(807, 190)
        Me.cmdConfigGuardarEmails.Name = "cmdConfigGuardarEmails"
        Me.cmdConfigGuardarEmails.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.[False]
        Me.cmdConfigGuardarEmails.Size = New System.Drawing.Size(130, 54)
        Me.cmdConfigGuardarEmails.TabIndex = 89
        Me.cmdConfigGuardarEmails.Text = "GUARDAR "
        Me.cmdConfigGuardarEmails.Visible = False
        '
        'GroupControl1
        '
        Me.GroupControl1.Controls.Add(Me.LabelControl3)
        Me.GroupControl1.Controls.Add(Me.txtConfigCredencialesGmail)
        Me.GroupControl1.Controls.Add(Me.btnConfigGuardarGmail)
        Me.GroupControl1.Controls.Add(Me.txtConfigCredencialesGmailPass)
        Me.GroupControl1.Controls.Add(Me.LabelControl15)
        Me.GroupControl1.Location = New System.Drawing.Point(88, 415)
        Me.GroupControl1.Name = "GroupControl1"
        Me.GroupControl1.Size = New System.Drawing.Size(413, 155)
        Me.GroupControl1.TabIndex = 12
        Me.GroupControl1.Text = "Configuración Gmail"
        '
        'LabelControl3
        '
        Me.LabelControl3.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl3.Appearance.Options.UseFont = True
        Me.LabelControl3.Location = New System.Drawing.Point(14, 29)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(89, 16)
        Me.LabelControl3.TabIndex = 1
        Me.LabelControl3.Text = "Correo (gmail):"
        '
        'txtConfigCredencialesGmail
        '
        Me.txtConfigCredencialesGmail.Enabled = False
        Me.txtConfigCredencialesGmail.EnterMoveNextControl = True
        Me.txtConfigCredencialesGmail.Location = New System.Drawing.Point(112, 26)
        Me.txtConfigCredencialesGmail.MenuManager = Me.ribbonControl1
        Me.txtConfigCredencialesGmail.Name = "txtConfigCredencialesGmail"
        Me.txtConfigCredencialesGmail.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtConfigCredencialesGmail.Properties.Appearance.Options.UseFont = True
        Me.txtConfigCredencialesGmail.Size = New System.Drawing.Size(273, 22)
        Me.txtConfigCredencialesGmail.TabIndex = 0
        '
        'btnConfigGuardarGmail
        '
        Me.btnConfigGuardarGmail.Enabled = False
        Me.btnConfigGuardarGmail.ImageOptions.Image = CType(resources.GetObject("btnConfigGuardarGmail.ImageOptions.Image"), System.Drawing.Image)
        Me.btnConfigGuardarGmail.Location = New System.Drawing.Point(268, 95)
        Me.btnConfigGuardarGmail.Name = "btnConfigGuardarGmail"
        Me.btnConfigGuardarGmail.Size = New System.Drawing.Size(126, 50)
        Me.btnConfigGuardarGmail.TabIndex = 3
        Me.btnConfigGuardarGmail.Text = "Guardar"
        '
        'txtConfigCredencialesGmailPass
        '
        Me.txtConfigCredencialesGmailPass.Enabled = False
        Me.txtConfigCredencialesGmailPass.EnterMoveNextControl = True
        Me.txtConfigCredencialesGmailPass.Location = New System.Drawing.Point(112, 64)
        Me.txtConfigCredencialesGmailPass.MenuManager = Me.ribbonControl1
        Me.txtConfigCredencialesGmailPass.Name = "txtConfigCredencialesGmailPass"
        Me.txtConfigCredencialesGmailPass.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtConfigCredencialesGmailPass.Properties.Appearance.Options.UseFont = True
        Me.txtConfigCredencialesGmailPass.Properties.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtConfigCredencialesGmailPass.Size = New System.Drawing.Size(273, 22)
        Me.txtConfigCredencialesGmailPass.TabIndex = 2
        '
        'LabelControl15
        '
        Me.LabelControl15.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl15.Appearance.Options.UseFont = True
        Me.LabelControl15.Location = New System.Drawing.Point(14, 67)
        Me.LabelControl15.Name = "LabelControl15"
        Me.LabelControl15.Size = New System.Drawing.Size(70, 16)
        Me.LabelControl15.TabIndex = 3
        Me.LabelControl15.Text = "Contraseña:"
        '
        'LabelControl58
        '
        Me.LabelControl58.Appearance.Font = New System.Drawing.Font("Tahoma", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl58.Appearance.Options.UseFont = True
        Me.LabelControl58.Location = New System.Drawing.Point(509, 53)
        Me.LabelControl58.Name = "LabelControl58"
        Me.LabelControl58.Size = New System.Drawing.Size(297, 25)
        Me.LabelControl58.TabIndex = 88
        Me.LabelControl58.Text = "Correos a los que se Notifica"
        Me.LabelControl58.Visible = False
        '
        'txtConfigNotEmail3
        '
        Me.txtConfigNotEmail3.Location = New System.Drawing.Point(570, 206)
        Me.txtConfigNotEmail3.MenuManager = Me.ribbonControl1
        Me.txtConfigNotEmail3.Name = "txtConfigNotEmail3"
        Me.txtConfigNotEmail3.Size = New System.Drawing.Size(207, 20)
        Me.txtConfigNotEmail3.TabIndex = 87
        Me.txtConfigNotEmail3.Visible = False
        '
        'LabelControl55
        '
        Me.LabelControl55.Location = New System.Drawing.Point(511, 209)
        Me.LabelControl55.Name = "LabelControl55"
        Me.LabelControl55.Size = New System.Drawing.Size(46, 13)
        Me.LabelControl55.TabIndex = 86
        Me.LabelControl55.Text = "Teléfono:"
        Me.LabelControl55.Visible = False
        '
        'txtConfigNotEmail2
        '
        Me.txtConfigNotEmail2.Location = New System.Drawing.Point(596, 124)
        Me.txtConfigNotEmail2.MenuManager = Me.ribbonControl1
        Me.txtConfigNotEmail2.Name = "txtConfigNotEmail2"
        Me.txtConfigNotEmail2.Size = New System.Drawing.Size(244, 20)
        Me.txtConfigNotEmail2.TabIndex = 85
        Me.txtConfigNotEmail2.Visible = False
        '
        'txtConfigNotEmail1
        '
        Me.txtConfigNotEmail1.Location = New System.Drawing.Point(596, 96)
        Me.txtConfigNotEmail1.MenuManager = Me.ribbonControl1
        Me.txtConfigNotEmail1.Name = "txtConfigNotEmail1"
        Me.txtConfigNotEmail1.Size = New System.Drawing.Size(434, 20)
        Me.txtConfigNotEmail1.TabIndex = 83
        Me.txtConfigNotEmail1.Visible = False
        '
        'LabelControl53
        '
        Me.LabelControl53.Location = New System.Drawing.Point(509, 98)
        Me.LabelControl53.Name = "LabelControl53"
        Me.LabelControl53.Size = New System.Drawing.Size(70, 13)
        Me.LabelControl53.TabIndex = 82
        Me.LabelControl53.Text = "Primer Correo:"
        Me.LabelControl53.Visible = False
        '
        'SwitchConfigNotSalInv
        '
        Me.SwitchConfigNotSalInv.Location = New System.Drawing.Point(342, 358)
        Me.SwitchConfigNotSalInv.MenuManager = Me.ribbonControl1
        Me.SwitchConfigNotSalInv.Name = "SwitchConfigNotSalInv"
        Me.SwitchConfigNotSalInv.Properties.OffText = "NO"
        Me.SwitchConfigNotSalInv.Properties.OnText = "SI"
        Me.SwitchConfigNotSalInv.Size = New System.Drawing.Size(95, 24)
        Me.SwitchConfigNotSalInv.TabIndex = 80
        '
        'LabelControl164
        '
        Me.LabelControl164.Location = New System.Drawing.Point(105, 354)
        Me.LabelControl164.Name = "LabelControl164"
        Me.LabelControl164.Size = New System.Drawing.Size(218, 26)
        Me.LabelControl164.TabIndex = 81
        Me.LabelControl164.Text = "Notificar cuando se haga Salida de Inventario" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "o una Transferencia a otra Empresa" &
    ""
        '
        'SwitchConfigNotIngInv
        '
        Me.SwitchConfigNotIngInv.Location = New System.Drawing.Point(342, 307)
        Me.SwitchConfigNotIngInv.MenuManager = Me.ribbonControl1
        Me.SwitchConfigNotIngInv.Name = "SwitchConfigNotIngInv"
        Me.SwitchConfigNotIngInv.Properties.OffText = "NO"
        Me.SwitchConfigNotIngInv.Properties.OnText = "SI"
        Me.SwitchConfigNotIngInv.Size = New System.Drawing.Size(95, 24)
        Me.SwitchConfigNotIngInv.TabIndex = 78
        '
        'LabelControl163
        '
        Me.LabelControl163.Location = New System.Drawing.Point(105, 312)
        Me.LabelControl163.Name = "LabelControl163"
        Me.LabelControl163.Size = New System.Drawing.Size(227, 13)
        Me.LabelControl163.TabIndex = 79
        Me.LabelControl163.Text = "Notificar cuando se haga Ingreso de Inventario"
        '
        'LabelControl44
        '
        Me.LabelControl44.Appearance.Font = New System.Drawing.Font("Tahoma", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl44.Appearance.Options.UseFont = True
        Me.LabelControl44.Location = New System.Drawing.Point(104, 53)
        Me.LabelControl44.Name = "LabelControl44"
        Me.LabelControl44.Size = New System.Drawing.Size(249, 25)
        Me.LabelControl44.TabIndex = 77
        Me.LabelControl44.Text = "Notificaciones al Correo"
        '
        'SwitchConfigNotVentas
        '
        Me.SwitchConfigNotVentas.Location = New System.Drawing.Point(342, 95)
        Me.SwitchConfigNotVentas.MenuManager = Me.ribbonControl1
        Me.SwitchConfigNotVentas.Name = "SwitchConfigNotVentas"
        Me.SwitchConfigNotVentas.Properties.OffText = "NO"
        Me.SwitchConfigNotVentas.Properties.OnText = "SI"
        Me.SwitchConfigNotVentas.Size = New System.Drawing.Size(95, 24)
        Me.SwitchConfigNotVentas.TabIndex = 67
        '
        'LabelControl39
        '
        Me.LabelControl39.Location = New System.Drawing.Point(105, 102)
        Me.LabelControl39.Name = "LabelControl39"
        Me.LabelControl39.Size = New System.Drawing.Size(186, 13)
        Me.LabelControl39.TabIndex = 68
        Me.LabelControl39.Text = "Notificar cuando se ingrese una VENTA"
        '
        'SwitchConfigNotCompras
        '
        Me.SwitchConfigNotCompras.Location = New System.Drawing.Point(342, 132)
        Me.SwitchConfigNotCompras.MenuManager = Me.ribbonControl1
        Me.SwitchConfigNotCompras.Name = "SwitchConfigNotCompras"
        Me.SwitchConfigNotCompras.Properties.OffText = "NO"
        Me.SwitchConfigNotCompras.Properties.OnText = "SI"
        Me.SwitchConfigNotCompras.Size = New System.Drawing.Size(95, 24)
        Me.SwitchConfigNotCompras.TabIndex = 69
        '
        'LabelControl40
        '
        Me.LabelControl40.Location = New System.Drawing.Point(105, 139)
        Me.LabelControl40.Name = "LabelControl40"
        Me.LabelControl40.Size = New System.Drawing.Size(197, 13)
        Me.LabelControl40.TabIndex = 70
        Me.LabelControl40.Text = "Notificar cuando se ingrese una COMPRA"
        '
        'SwitchConfigNotProducto
        '
        Me.SwitchConfigNotProducto.Location = New System.Drawing.Point(342, 175)
        Me.SwitchConfigNotProducto.MenuManager = Me.ribbonControl1
        Me.SwitchConfigNotProducto.Name = "SwitchConfigNotProducto"
        Me.SwitchConfigNotProducto.Properties.OffText = "NO"
        Me.SwitchConfigNotProducto.Properties.OnText = "SI"
        Me.SwitchConfigNotProducto.Size = New System.Drawing.Size(95, 24)
        Me.SwitchConfigNotProducto.TabIndex = 71
        '
        'LabelControl41
        '
        Me.LabelControl41.Location = New System.Drawing.Point(105, 182)
        Me.LabelControl41.Name = "LabelControl41"
        Me.LabelControl41.Size = New System.Drawing.Size(227, 13)
        Me.LabelControl41.TabIndex = 72
        Me.LabelControl41.Text = "Notificar cuando se cree un NUEVO PRODUCTO"
        '
        'SwitchConfigNotVentaSinExistencia
        '
        Me.SwitchConfigNotVentaSinExistencia.Location = New System.Drawing.Point(342, 218)
        Me.SwitchConfigNotVentaSinExistencia.MenuManager = Me.ribbonControl1
        Me.SwitchConfigNotVentaSinExistencia.Name = "SwitchConfigNotVentaSinExistencia"
        Me.SwitchConfigNotVentaSinExistencia.Properties.OffText = "NO"
        Me.SwitchConfigNotVentaSinExistencia.Properties.OnText = "SI"
        Me.SwitchConfigNotVentaSinExistencia.Size = New System.Drawing.Size(95, 24)
        Me.SwitchConfigNotVentaSinExistencia.TabIndex = 73
        '
        'LabelControl42
        '
        Me.LabelControl42.Location = New System.Drawing.Point(105, 218)
        Me.LabelControl42.Name = "LabelControl42"
        Me.LabelControl42.Size = New System.Drawing.Size(227, 26)
        Me.LabelControl42.TabIndex = 74
        Me.LabelControl42.Text = "Notificar cuando se intente vender un producto " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "SIN EXISTENCIA"
        '
        'SwitchConfigNotLimiteCaja
        '
        Me.SwitchConfigNotLimiteCaja.Location = New System.Drawing.Point(342, 263)
        Me.SwitchConfigNotLimiteCaja.MenuManager = Me.ribbonControl1
        Me.SwitchConfigNotLimiteCaja.Name = "SwitchConfigNotLimiteCaja"
        Me.SwitchConfigNotLimiteCaja.Properties.OffText = "NO"
        Me.SwitchConfigNotLimiteCaja.Properties.OnText = "SI"
        Me.SwitchConfigNotLimiteCaja.Size = New System.Drawing.Size(95, 24)
        Me.SwitchConfigNotLimiteCaja.TabIndex = 75
        '
        'LabelControl43
        '
        Me.LabelControl43.Location = New System.Drawing.Point(105, 268)
        Me.LabelControl43.Name = "LabelControl43"
        Me.LabelControl43.Size = New System.Drawing.Size(205, 13)
        Me.LabelControl43.TabIndex = 76
        Me.LabelControl43.Text = "Notificar cuando se Haga un Corte de Caja"
        '
        'NPConfig_Empresas
        '
        Me.NPConfig_Empresas.Controls.Add(Me.btnConfigNuevaEmpresa)
        Me.NPConfig_Empresas.Controls.Add(Me.GridEmpresas)
        Me.NPConfig_Empresas.Name = "NPConfig_Empresas"
        Me.NPConfig_Empresas.Size = New System.Drawing.Size(1053, 582)
        '
        'btnConfigNuevaEmpresa
        '
        Me.btnConfigNuevaEmpresa.Appearance.BackColor = System.Drawing.Color.White
        Me.btnConfigNuevaEmpresa.Appearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnConfigNuevaEmpresa.Appearance.Font = New System.Drawing.Font("Tahoma", 6.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnConfigNuevaEmpresa.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnConfigNuevaEmpresa.Appearance.Options.UseBackColor = True
        Me.btnConfigNuevaEmpresa.Appearance.Options.UseBorderColor = True
        Me.btnConfigNuevaEmpresa.Appearance.Options.UseFont = True
        Me.btnConfigNuevaEmpresa.Appearance.Options.UseForeColor = True
        Me.btnConfigNuevaEmpresa.AppearanceHovered.BackColor = System.Drawing.Color.AliceBlue
        Me.btnConfigNuevaEmpresa.AppearanceHovered.Options.UseBackColor = True
        Me.btnConfigNuevaEmpresa.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.btnConfigNuevaEmpresa.ImageOptions.Image = Global.Ares.My.Resources.Resources.bt21
        Me.btnConfigNuevaEmpresa.Location = New System.Drawing.Point(848, 40)
        Me.btnConfigNuevaEmpresa.Name = "btnConfigNuevaEmpresa"
        Me.btnConfigNuevaEmpresa.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.[False]
        Me.btnConfigNuevaEmpresa.Size = New System.Drawing.Size(159, 55)
        Me.btnConfigNuevaEmpresa.TabIndex = 690
        Me.btnConfigNuevaEmpresa.Text = "NUEVA EMPRESA"
        '
        'GridEmpresas
        '
        Me.GridEmpresas.Location = New System.Drawing.Point(29, 54)
        Me.GridEmpresas.MainView = Me.TileViewEmpresas
        Me.GridEmpresas.MenuManager = Me.ribbonControl1
        Me.GridEmpresas.Name = "GridEmpresas"
        Me.GridEmpresas.Size = New System.Drawing.Size(892, 452)
        Me.GridEmpresas.TabIndex = 144
        Me.GridEmpresas.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.TileViewEmpresas})
        '
        'TileViewEmpresas
        '
        Me.TileViewEmpresas.GridControl = Me.GridEmpresas
        Me.TileViewEmpresas.Name = "TileViewEmpresas"
        Me.TileViewEmpresas.OptionsFind.FindNullPrompt = "Escriba para buscar en Empresas..."
        Me.TileViewEmpresas.OptionsTiles.ColumnCount = 2
        Me.TileViewEmpresas.OptionsTiles.ItemSize = New System.Drawing.Size(245, 210)
        Me.TileViewEmpresas.OptionsTiles.Orientation = System.Windows.Forms.Orientation.Vertical
        Me.TileViewEmpresas.OptionsTiles.RowCount = 10
        TileViewItemElement1.Text = "NIT"
        TileViewItemElement1.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.Manual
        TileViewItemElement1.TextLocation = New System.Drawing.Point(40, 0)
        TileViewItemElement2.Text = "EMPRESA"
        TileViewItemElement2.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.Manual
        TileViewItemElement2.TextLocation = New System.Drawing.Point(0, 40)
        TileViewItemElement3.Text = "RAZON SOCIAL"
        TileViewItemElement3.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.Manual
        TileViewItemElement3.TextLocation = New System.Drawing.Point(0, 60)
        TileViewItemElement4.Text = "DIRECCION"
        TileViewItemElement4.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.Manual
        TileViewItemElement4.TextLocation = New System.Drawing.Point(0, 80)
        TileViewItemElement5.Text = "TEL EMPRESA"
        TileViewItemElement5.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.Manual
        TileViewItemElement5.TextLocation = New System.Drawing.Point(60, 120)
        TileViewItemElement6.Text = "EMAIL"
        TileViewItemElement6.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.Manual
        TileViewItemElement6.TextLocation = New System.Drawing.Point(0, 150)
        TileViewItemElement7.Appearance.Normal.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        TileViewItemElement7.Appearance.Normal.Options.UseFont = True
        TileViewItemElement7.Text = "NIT:"
        TileViewItemElement7.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.Manual
        TileViewItemElement8.Appearance.Normal.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        TileViewItemElement8.Appearance.Normal.Options.UseFont = True
        TileViewItemElement8.Text = "Empresa:"
        TileViewItemElement8.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.Manual
        TileViewItemElement8.TextLocation = New System.Drawing.Point(0, 20)
        TileViewItemElement9.Appearance.Normal.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        TileViewItemElement9.Appearance.Normal.Options.UseFont = True
        TileViewItemElement9.Text = "Teléfono:"
        TileViewItemElement9.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.Manual
        TileViewItemElement9.TextLocation = New System.Drawing.Point(0, 120)
        TileViewItemElement10.ImageOptions.ImageAlignment = DevExpress.XtraEditors.TileItemContentAlignment.BottomRight
        TileViewItemElement10.ImageOptions.ImageScaleMode = DevExpress.XtraEditors.TileItemImageScaleMode.ZoomInside
        TileViewItemElement10.ImageOptions.ImageSize = New System.Drawing.Size(40, 40)
        TileViewItemElement10.Text = ""
        Me.TileViewEmpresas.TileTemplate.Add(TileViewItemElement1)
        Me.TileViewEmpresas.TileTemplate.Add(TileViewItemElement2)
        Me.TileViewEmpresas.TileTemplate.Add(TileViewItemElement3)
        Me.TileViewEmpresas.TileTemplate.Add(TileViewItemElement4)
        Me.TileViewEmpresas.TileTemplate.Add(TileViewItemElement5)
        Me.TileViewEmpresas.TileTemplate.Add(TileViewItemElement6)
        Me.TileViewEmpresas.TileTemplate.Add(TileViewItemElement7)
        Me.TileViewEmpresas.TileTemplate.Add(TileViewItemElement8)
        Me.TileViewEmpresas.TileTemplate.Add(TileViewItemElement9)
        Me.TileViewEmpresas.TileTemplate.Add(TileViewItemElement10)
        '
        'NPConfig_Usuarios
        '
        Me.NPConfig_Usuarios.Controls.Add(Me.GridUsuarios)
        Me.NPConfig_Usuarios.Controls.Add(Me.Label1)
        Me.NPConfig_Usuarios.Controls.Add(Me.GroupControl2)
        Me.NPConfig_Usuarios.Name = "NPConfig_Usuarios"
        Me.NPConfig_Usuarios.Size = New System.Drawing.Size(1053, 582)
        '
        'GridUsuarios
        '
        Me.GridUsuarios.Location = New System.Drawing.Point(333, 7)
        Me.GridUsuarios.MainView = Me.TileViewUsuarios
        Me.GridUsuarios.MenuManager = Me.ribbonControl1
        Me.GridUsuarios.Name = "GridUsuarios"
        Me.GridUsuarios.Size = New System.Drawing.Size(653, 524)
        Me.GridUsuarios.TabIndex = 52
        Me.GridUsuarios.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.TileViewUsuarios})
        '
        'TileViewUsuarios
        '
        Me.TileViewUsuarios.GridControl = Me.GridUsuarios
        Me.TileViewUsuarios.Name = "TileViewUsuarios"
        Me.TileViewUsuarios.OptionsFind.AlwaysVisible = True
        Me.TileViewUsuarios.OptionsFind.FindNullPrompt = "Escriba para buscar en Usuarios:"
        Me.TileViewUsuarios.OptionsTiles.ColumnCount = 2
        Me.TileViewUsuarios.OptionsTiles.Orientation = System.Windows.Forms.Orientation.Vertical
        Me.TileViewUsuarios.OptionsTiles.RowCount = 10
        TileViewItemElement11.Text = "UsuarioAlexis"
        TileViewItemElement11.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.Manual
        TileViewItemElement11.TextLocation = New System.Drawing.Point(0, 25)
        TileViewItemElement12.Appearance.Normal.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        TileViewItemElement12.Appearance.Normal.Options.UseFont = True
        TileViewItemElement12.Text = "ADMINISTRADOR"
        TileViewItemElement12.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.Manual
        TileViewItemElement12.TextLocation = New System.Drawing.Point(0, 50)
        TileViewItemElement13.Text = "ralexmailreu@gmail.com"
        TileViewItemElement13.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.Manual
        TileViewItemElement13.TextLocation = New System.Drawing.Point(0, 75)
        TileViewItemElement14.Appearance.Normal.Font = New System.Drawing.Font("Tahoma", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        TileViewItemElement14.Appearance.Normal.Options.UseFont = True
        TileViewItemElement14.Text = "Usuario:"
        TileViewItemElement14.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.Manual
        TileViewItemElement15.ImageOptions.ImageAlignment = DevExpress.XtraEditors.TileItemContentAlignment.TopRight
        TileViewItemElement15.Text = ""
        Me.TileViewUsuarios.TileTemplate.Add(TileViewItemElement11)
        Me.TileViewUsuarios.TileTemplate.Add(TileViewItemElement12)
        Me.TileViewUsuarios.TileTemplate.Add(TileViewItemElement13)
        Me.TileViewUsuarios.TileTemplate.Add(TileViewItemElement14)
        Me.TileViewUsuarios.TileTemplate.Add(TileViewItemElement15)
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.SteelBlue
        Me.Label1.Location = New System.Drawing.Point(16, 33)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(179, 19)
        Me.Label1.TabIndex = 51
        Me.Label1.Text = "Usuarios del Sistema"
        '
        'GroupControl2
        '
        Me.GroupControl2.Controls.Add(Me.cmdUsuariosVerPass)
        Me.GroupControl2.Controls.Add(Me.LabelControl98)
        Me.GroupControl2.Controls.Add(Me.cmbUsuariosNivel)
        Me.GroupControl2.Controls.Add(Me.LabelControl97)
        Me.GroupControl2.Controls.Add(Me.txtUsuariosEmail)
        Me.GroupControl2.Controls.Add(Me.cmdUsuariosGuardar)
        Me.GroupControl2.Controls.Add(Me.txtUsuariosPass)
        Me.GroupControl2.Controls.Add(Me.LabelControl96)
        Me.GroupControl2.Controls.Add(Me.LabelControl95)
        Me.GroupControl2.Controls.Add(Me.txtUsuariosUsuario)
        Me.GroupControl2.Location = New System.Drawing.Point(17, 76)
        Me.GroupControl2.Name = "GroupControl2"
        Me.GroupControl2.Size = New System.Drawing.Size(310, 455)
        Me.GroupControl2.TabIndex = 50
        Me.GroupControl2.Text = "Nuevo Usuario"
        '
        'cmdUsuariosVerPass
        '
        Me.cmdUsuariosVerPass.ImageOptions.Image = CType(resources.GetObject("cmdUsuariosVerPass.ImageOptions.Image"), System.Drawing.Image)
        Me.cmdUsuariosVerPass.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter
        Me.cmdUsuariosVerPass.Location = New System.Drawing.Point(276, 136)
        Me.cmdUsuariosVerPass.Name = "cmdUsuariosVerPass"
        Me.cmdUsuariosVerPass.Size = New System.Drawing.Size(30, 27)
        Me.cmdUsuariosVerPass.TabIndex = 108
        Me.cmdUsuariosVerPass.TabStop = False
        '
        'LabelControl98
        '
        Me.LabelControl98.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl98.Appearance.Options.UseFont = True
        Me.LabelControl98.Location = New System.Drawing.Point(14, 186)
        Me.LabelControl98.Name = "LabelControl98"
        Me.LabelControl98.Size = New System.Drawing.Size(32, 16)
        Me.LabelControl98.TabIndex = 107
        Me.LabelControl98.Text = "Nivel:"
        '
        'cmbUsuariosNivel
        '
        Me.cmbUsuariosNivel.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbUsuariosNivel.FormattingEnabled = True
        Me.cmbUsuariosNivel.Items.AddRange(New Object() {"ADMINISTRADOR", "NIVEL 2", "NIVEL 3", "NIVEL 4", "NIVEL 5", "NIVEL 6"})
        Me.cmbUsuariosNivel.Location = New System.Drawing.Point(88, 180)
        Me.cmbUsuariosNivel.Name = "cmbUsuariosNivel"
        Me.cmbUsuariosNivel.Size = New System.Drawing.Size(196, 27)
        Me.cmbUsuariosNivel.TabIndex = 102
        '
        'LabelControl97
        '
        Me.LabelControl97.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl97.Appearance.Options.UseFont = True
        Me.LabelControl97.Location = New System.Drawing.Point(14, 230)
        Me.LabelControl97.Name = "LabelControl97"
        Me.LabelControl97.Size = New System.Drawing.Size(36, 16)
        Me.LabelControl97.TabIndex = 104
        Me.LabelControl97.Text = "Email:"
        '
        'txtUsuariosEmail
        '
        Me.txtUsuariosEmail.Location = New System.Drawing.Point(56, 227)
        Me.txtUsuariosEmail.MenuManager = Me.ribbonControl1
        Me.txtUsuariosEmail.Name = "txtUsuariosEmail"
        Me.txtUsuariosEmail.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtUsuariosEmail.Properties.Appearance.Options.UseFont = True
        Me.txtUsuariosEmail.Size = New System.Drawing.Size(230, 26)
        Me.txtUsuariosEmail.TabIndex = 103
        '
        'cmdUsuariosGuardar
        '
        Me.cmdUsuariosGuardar.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdUsuariosGuardar.Appearance.ForeColor = System.Drawing.Color.DeepSkyBlue
        Me.cmdUsuariosGuardar.Appearance.Options.UseFont = True
        Me.cmdUsuariosGuardar.Appearance.Options.UseForeColor = True
        Me.cmdUsuariosGuardar.AppearanceHovered.BackColor = System.Drawing.Color.AliceBlue
        Me.cmdUsuariosGuardar.AppearanceHovered.Options.UseBackColor = True
        Me.cmdUsuariosGuardar.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat
        Me.cmdUsuariosGuardar.ImageOptions.Image = CType(resources.GetObject("cmdUsuariosGuardar.ImageOptions.Image"), System.Drawing.Image)
        Me.cmdUsuariosGuardar.Location = New System.Drawing.Point(70, 286)
        Me.cmdUsuariosGuardar.Name = "cmdUsuariosGuardar"
        Me.cmdUsuariosGuardar.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.[False]
        Me.cmdUsuariosGuardar.Size = New System.Drawing.Size(216, 90)
        Me.cmdUsuariosGuardar.TabIndex = 104
        Me.cmdUsuariosGuardar.Text = "GUARDAR (F5)"
        '
        'txtUsuariosPass
        '
        Me.txtUsuariosPass.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtUsuariosPass.Location = New System.Drawing.Point(88, 136)
        Me.txtUsuariosPass.Name = "txtUsuariosPass"
        Me.txtUsuariosPass.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtUsuariosPass.Size = New System.Drawing.Size(186, 27)
        Me.txtUsuariosPass.TabIndex = 101
        '
        'LabelControl96
        '
        Me.LabelControl96.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl96.Appearance.Options.UseFont = True
        Me.LabelControl96.Location = New System.Drawing.Point(12, 137)
        Me.LabelControl96.Name = "LabelControl96"
        Me.LabelControl96.Size = New System.Drawing.Size(70, 16)
        Me.LabelControl96.TabIndex = 2
        Me.LabelControl96.Text = "Contraseña:"
        '
        'LabelControl95
        '
        Me.LabelControl95.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl95.Appearance.Options.UseFont = True
        Me.LabelControl95.Location = New System.Drawing.Point(12, 95)
        Me.LabelControl95.Name = "LabelControl95"
        Me.LabelControl95.Size = New System.Drawing.Size(48, 16)
        Me.LabelControl95.TabIndex = 1
        Me.LabelControl95.Text = "Usuario:"
        '
        'txtUsuariosUsuario
        '
        Me.txtUsuariosUsuario.Location = New System.Drawing.Point(88, 92)
        Me.txtUsuariosUsuario.MenuManager = Me.ribbonControl1
        Me.txtUsuariosUsuario.Name = "txtUsuariosUsuario"
        Me.txtUsuariosUsuario.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtUsuariosUsuario.Properties.Appearance.Options.UseFont = True
        Me.txtUsuariosUsuario.Size = New System.Drawing.Size(196, 26)
        Me.txtUsuariosUsuario.TabIndex = 100
        '
        'NP_CREDENCIALES
        '
        Me.NP_CREDENCIALES.Controls.Add(Me.switchConfigPcConexionesRemotas)
        Me.NP_CREDENCIALES.Controls.Add(Me.LabelControl8)
        Me.NP_CREDENCIALES.Controls.Add(Me.GroupControl7)
        Me.NP_CREDENCIALES.Controls.Add(Me.NavigationPage1)
        Me.NP_CREDENCIALES.Controls.Add(Me.switchConfigClienteTipoCorteCaja)
        Me.NP_CREDENCIALES.Controls.Add(Me.LabelControl92)
        Me.NP_CREDENCIALES.Controls.Add(Me.switchConfigClienteTipoCobro)
        Me.NP_CREDENCIALES.Controls.Add(Me.LabelControl88)
        Me.NP_CREDENCIALES.Controls.Add(Me.btnConfigClienteUrlGuardar)
        Me.NP_CREDENCIALES.Controls.Add(Me.txtConfigClienteUrl)
        Me.NP_CREDENCIALES.Controls.Add(Me.LabelControl32)
        Me.NP_CREDENCIALES.Controls.Add(Me.switchConfigClienteRecordatorios)
        Me.NP_CREDENCIALES.Controls.Add(Me.LabelControl31)
        Me.NP_CREDENCIALES.Controls.Add(Me.switchConfigClienteHora)
        Me.NP_CREDENCIALES.Controls.Add(Me.LabelControl30)
        Me.NP_CREDENCIALES.Controls.Add(Me.LabelControl28)
        Me.NP_CREDENCIALES.Controls.Add(Me.switchConfigClienteModoPOS)
        Me.NP_CREDENCIALES.Controls.Add(Me.LabelControl29)
        Me.NP_CREDENCIALES.Name = "NP_CREDENCIALES"
        Me.NP_CREDENCIALES.Size = New System.Drawing.Size(1053, 582)
        '
        'switchConfigPcConexionesRemotas
        '
        Me.switchConfigPcConexionesRemotas.Location = New System.Drawing.Point(282, 303)
        Me.switchConfigPcConexionesRemotas.MenuManager = Me.ribbonControl1
        Me.switchConfigPcConexionesRemotas.Name = "switchConfigPcConexionesRemotas"
        Me.switchConfigPcConexionesRemotas.Properties.OffText = "NO"
        Me.switchConfigPcConexionesRemotas.Properties.OnText = "SI"
        Me.switchConfigPcConexionesRemotas.Size = New System.Drawing.Size(95, 24)
        Me.switchConfigPcConexionesRemotas.TabIndex = 126
        '
        'LabelControl8
        '
        Me.LabelControl8.Location = New System.Drawing.Point(38, 308)
        Me.LabelControl8.Name = "LabelControl8"
        Me.LabelControl8.Size = New System.Drawing.Size(196, 13)
        Me.LabelControl8.TabIndex = 125
        Me.LabelControl8.Text = "Habilita modo conexiones remotas (vpn):"
        '
        'GroupControl7
        '
        Me.GroupControl7.Controls.Add(Me.LabelControl109)
        Me.GroupControl7.Controls.Add(Me.cmbConfigClienteEnviaFel)
        Me.GroupControl7.Controls.Add(Me.LabelControl110)
        Me.GroupControl7.Controls.Add(Me.cmbConfigClienteTipoTomarDatos)
        Me.GroupControl7.Controls.Add(Me.LabelControl111)
        Me.GroupControl7.Controls.Add(Me.cmbConfigClienteTipoPrecio)
        Me.GroupControl7.Controls.Add(Me.cmbConfigClienteSerieFac)
        Me.GroupControl7.Controls.Add(Me.LabelControl112)
        Me.GroupControl7.Controls.Add(Me.cmbConfigClienteTipoProd)
        Me.GroupControl7.Controls.Add(Me.cmbConfigClienteCaja)
        Me.GroupControl7.Controls.Add(Me.LabelControl113)
        Me.GroupControl7.Controls.Add(Me.cmbConfigClienteSerieRecc)
        Me.GroupControl7.Controls.Add(Me.LabelControl114)
        Me.GroupControl7.Controls.Add(Me.LabelControl115)
        Me.GroupControl7.Controls.Add(Me.cmbConfigClienteSerieCot)
        Me.GroupControl7.Controls.Add(Me.LabelControl116)
        Me.GroupControl7.Controls.Add(Me.LabelControl118)
        Me.GroupControl7.Controls.Add(Me.cmbConfigClienteSerieTsSal)
        Me.GroupControl7.Controls.Add(Me.cmbConfigClienteSerieCom)
        Me.GroupControl7.Controls.Add(Me.LabelControl119)
        Me.GroupControl7.Controls.Add(Me.LabelControl120)
        Me.GroupControl7.Controls.Add(Me.cmbConfigClienteSerieTsEnt)
        Me.GroupControl7.Controls.Add(Me.cmbConfigClienteSerieDev)
        Me.GroupControl7.Controls.Add(Me.LabelControl122)
        Me.GroupControl7.Controls.Add(Me.LabelControl125)
        Me.GroupControl7.Controls.Add(Me.cmbConfigClienteSerieTbSal)
        Me.GroupControl7.Controls.Add(Me.cmbConfigClienteSerieFacInginv)
        Me.GroupControl7.Controls.Add(Me.LabelControl126)
        Me.GroupControl7.Controls.Add(Me.LabelControl136)
        Me.GroupControl7.Controls.Add(Me.cmbConfigClienteSerieTbEnt)
        Me.GroupControl7.Controls.Add(Me.cmbConfigClienteSerieSalinv)
        Me.GroupControl7.Controls.Add(Me.LabelControl139)
        Me.GroupControl7.Location = New System.Drawing.Point(418, 158)
        Me.GroupControl7.Name = "GroupControl7"
        Me.GroupControl7.Size = New System.Drawing.Size(555, 373)
        Me.GroupControl7.TabIndex = 123
        Me.GroupControl7.Text = "Series predeterminadas para Esta PC"
        '
        'LabelControl109
        '
        Me.LabelControl109.Location = New System.Drawing.Point(295, 275)
        Me.LabelControl109.Name = "LabelControl109"
        Me.LabelControl109.Size = New System.Drawing.Size(98, 13)
        Me.LabelControl109.TabIndex = 131
        Me.LabelControl109.Text = "Enviar Codprod FEL:"
        '
        'cmbConfigClienteEnviaFel
        '
        Me.cmbConfigClienteEnviaFel.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbConfigClienteEnviaFel.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbConfigClienteEnviaFel.FormattingEnabled = True
        Me.cmbConfigClienteEnviaFel.Items.AddRange(New Object() {"SI", "NO"})
        Me.cmbConfigClienteEnviaFel.Location = New System.Drawing.Point(399, 272)
        Me.cmbConfigClienteEnviaFel.Name = "cmbConfigClienteEnviaFel"
        Me.cmbConfigClienteEnviaFel.Size = New System.Drawing.Size(112, 21)
        Me.cmbConfigClienteEnviaFel.TabIndex = 130
        '
        'LabelControl110
        '
        Me.LabelControl110.Location = New System.Drawing.Point(295, 248)
        Me.LabelControl110.Name = "LabelControl110"
        Me.LabelControl110.Size = New System.Drawing.Size(65, 13)
        Me.LabelControl110.TabIndex = 129
        Me.LabelControl110.Text = "Tomar Datos:"
        '
        'cmbConfigClienteTipoTomarDatos
        '
        Me.cmbConfigClienteTipoTomarDatos.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbConfigClienteTipoTomarDatos.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbConfigClienteTipoTomarDatos.FormattingEnabled = True
        Me.cmbConfigClienteTipoTomarDatos.Items.AddRange(New Object() {"ENV", "COT"})
        Me.cmbConfigClienteTipoTomarDatos.Location = New System.Drawing.Point(399, 245)
        Me.cmbConfigClienteTipoTomarDatos.Name = "cmbConfigClienteTipoTomarDatos"
        Me.cmbConfigClienteTipoTomarDatos.Size = New System.Drawing.Size(112, 21)
        Me.cmbConfigClienteTipoTomarDatos.TabIndex = 128
        '
        'LabelControl111
        '
        Me.LabelControl111.Location = New System.Drawing.Point(295, 218)
        Me.LabelControl111.Name = "LabelControl111"
        Me.LabelControl111.Size = New System.Drawing.Size(75, 13)
        Me.LabelControl111.TabIndex = 127
        Me.LabelControl111.Text = "Tipo Precio Vta:"
        '
        'cmbConfigClienteTipoPrecio
        '
        Me.cmbConfigClienteTipoPrecio.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbConfigClienteTipoPrecio.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbConfigClienteTipoPrecio.FormattingEnabled = True
        Me.cmbConfigClienteTipoPrecio.Location = New System.Drawing.Point(399, 215)
        Me.cmbConfigClienteTipoPrecio.Name = "cmbConfigClienteTipoPrecio"
        Me.cmbConfigClienteTipoPrecio.Size = New System.Drawing.Size(112, 21)
        Me.cmbConfigClienteTipoPrecio.TabIndex = 126
        '
        'cmbConfigClienteSerieFac
        '
        Me.cmbConfigClienteSerieFac.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbConfigClienteSerieFac.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbConfigClienteSerieFac.FormattingEnabled = True
        Me.cmbConfigClienteSerieFac.Location = New System.Drawing.Point(110, 95)
        Me.cmbConfigClienteSerieFac.Name = "cmbConfigClienteSerieFac"
        Me.cmbConfigClienteSerieFac.Size = New System.Drawing.Size(141, 21)
        Me.cmbConfigClienteSerieFac.TabIndex = 97
        '
        'LabelControl112
        '
        Me.LabelControl112.Location = New System.Drawing.Point(295, 191)
        Me.LabelControl112.Name = "LabelControl112"
        Me.LabelControl112.Size = New System.Drawing.Size(89, 13)
        Me.LabelControl112.TabIndex = 125
        Me.LabelControl112.Text = "Tipo Producto Vta:"
        '
        'cmbConfigClienteTipoProd
        '
        Me.cmbConfigClienteTipoProd.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbConfigClienteTipoProd.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbConfigClienteTipoProd.FormattingEnabled = True
        Me.cmbConfigClienteTipoProd.Location = New System.Drawing.Point(399, 188)
        Me.cmbConfigClienteTipoProd.Name = "cmbConfigClienteTipoProd"
        Me.cmbConfigClienteTipoProd.Size = New System.Drawing.Size(112, 21)
        Me.cmbConfigClienteTipoProd.TabIndex = 124
        '
        'cmbConfigClienteCaja
        '
        Me.cmbConfigClienteCaja.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbConfigClienteCaja.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbConfigClienteCaja.FormattingEnabled = True
        Me.cmbConfigClienteCaja.Location = New System.Drawing.Point(110, 51)
        Me.cmbConfigClienteCaja.Name = "cmbConfigClienteCaja"
        Me.cmbConfigClienteCaja.Size = New System.Drawing.Size(242, 21)
        Me.cmbConfigClienteCaja.TabIndex = 95
        '
        'LabelControl113
        '
        Me.LabelControl113.Location = New System.Drawing.Point(295, 126)
        Me.LabelControl113.Name = "LabelControl113"
        Me.LabelControl113.Size = New System.Drawing.Size(57, 13)
        Me.LabelControl113.TabIndex = 123
        Me.LabelControl113.Text = "Recibo Cxc:"
        '
        'cmbConfigClienteSerieRecc
        '
        Me.cmbConfigClienteSerieRecc.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbConfigClienteSerieRecc.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbConfigClienteSerieRecc.FormattingEnabled = True
        Me.cmbConfigClienteSerieRecc.Location = New System.Drawing.Point(370, 123)
        Me.cmbConfigClienteSerieRecc.Name = "cmbConfigClienteSerieRecc"
        Me.cmbConfigClienteSerieRecc.Size = New System.Drawing.Size(141, 21)
        Me.cmbConfigClienteSerieRecc.TabIndex = 122
        '
        'LabelControl114
        '
        Me.LabelControl114.Location = New System.Drawing.Point(17, 59)
        Me.LabelControl114.Name = "LabelControl114"
        Me.LabelControl114.Size = New System.Drawing.Size(26, 13)
        Me.LabelControl114.TabIndex = 96
        Me.LabelControl114.Text = "Caja:"
        '
        'LabelControl115
        '
        Me.LabelControl115.Location = New System.Drawing.Point(295, 99)
        Me.LabelControl115.Name = "LabelControl115"
        Me.LabelControl115.Size = New System.Drawing.Size(64, 13)
        Me.LabelControl115.TabIndex = 121
        Me.LabelControl115.Text = "Cotizaciones:"
        '
        'cmbConfigClienteSerieCot
        '
        Me.cmbConfigClienteSerieCot.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbConfigClienteSerieCot.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbConfigClienteSerieCot.FormattingEnabled = True
        Me.cmbConfigClienteSerieCot.Location = New System.Drawing.Point(370, 96)
        Me.cmbConfigClienteSerieCot.Name = "cmbConfigClienteSerieCot"
        Me.cmbConfigClienteSerieCot.Size = New System.Drawing.Size(141, 21)
        Me.cmbConfigClienteSerieCot.TabIndex = 120
        '
        'LabelControl116
        '
        Me.LabelControl116.Location = New System.Drawing.Point(17, 332)
        Me.LabelControl116.Name = "LabelControl116"
        Me.LabelControl116.Size = New System.Drawing.Size(62, 13)
        Me.LabelControl116.TabIndex = 119
        Me.LabelControl116.Text = "TrasS Salida:"
        '
        'LabelControl118
        '
        Me.LabelControl118.Location = New System.Drawing.Point(17, 99)
        Me.LabelControl118.Name = "LabelControl118"
        Me.LabelControl118.Size = New System.Drawing.Size(60, 13)
        Me.LabelControl118.TabIndex = 98
        Me.LabelControl118.Text = "Facturación:"
        '
        'cmbConfigClienteSerieTsSal
        '
        Me.cmbConfigClienteSerieTsSal.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbConfigClienteSerieTsSal.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbConfigClienteSerieTsSal.FormattingEnabled = True
        Me.cmbConfigClienteSerieTsSal.Location = New System.Drawing.Point(110, 324)
        Me.cmbConfigClienteSerieTsSal.Name = "cmbConfigClienteSerieTsSal"
        Me.cmbConfigClienteSerieTsSal.Size = New System.Drawing.Size(141, 21)
        Me.cmbConfigClienteSerieTsSal.TabIndex = 118
        '
        'cmbConfigClienteSerieCom
        '
        Me.cmbConfigClienteSerieCom.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbConfigClienteSerieCom.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbConfigClienteSerieCom.FormattingEnabled = True
        Me.cmbConfigClienteSerieCom.Location = New System.Drawing.Point(110, 123)
        Me.cmbConfigClienteSerieCom.Name = "cmbConfigClienteSerieCom"
        Me.cmbConfigClienteSerieCom.Size = New System.Drawing.Size(141, 21)
        Me.cmbConfigClienteSerieCom.TabIndex = 104
        '
        'LabelControl119
        '
        Me.LabelControl119.Location = New System.Drawing.Point(17, 300)
        Me.LabelControl119.Name = "LabelControl119"
        Me.LabelControl119.Size = New System.Drawing.Size(72, 13)
        Me.LabelControl119.TabIndex = 117
        Me.LabelControl119.Text = "TrasS Entrada:"
        '
        'LabelControl120
        '
        Me.LabelControl120.Location = New System.Drawing.Point(17, 126)
        Me.LabelControl120.Name = "LabelControl120"
        Me.LabelControl120.Size = New System.Drawing.Size(46, 13)
        Me.LabelControl120.TabIndex = 105
        Me.LabelControl120.Text = "Compras:"
        '
        'cmbConfigClienteSerieTsEnt
        '
        Me.cmbConfigClienteSerieTsEnt.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbConfigClienteSerieTsEnt.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbConfigClienteSerieTsEnt.FormattingEnabled = True
        Me.cmbConfigClienteSerieTsEnt.Location = New System.Drawing.Point(110, 297)
        Me.cmbConfigClienteSerieTsEnt.Name = "cmbConfigClienteSerieTsEnt"
        Me.cmbConfigClienteSerieTsEnt.Size = New System.Drawing.Size(141, 21)
        Me.cmbConfigClienteSerieTsEnt.TabIndex = 116
        '
        'cmbConfigClienteSerieDev
        '
        Me.cmbConfigClienteSerieDev.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbConfigClienteSerieDev.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbConfigClienteSerieDev.FormattingEnabled = True
        Me.cmbConfigClienteSerieDev.Location = New System.Drawing.Point(110, 150)
        Me.cmbConfigClienteSerieDev.Name = "cmbConfigClienteSerieDev"
        Me.cmbConfigClienteSerieDev.Size = New System.Drawing.Size(141, 21)
        Me.cmbConfigClienteSerieDev.TabIndex = 106
        '
        'LabelControl122
        '
        Me.LabelControl122.Location = New System.Drawing.Point(17, 273)
        Me.LabelControl122.Name = "LabelControl122"
        Me.LabelControl122.Size = New System.Drawing.Size(62, 13)
        Me.LabelControl122.TabIndex = 115
        Me.LabelControl122.Text = "TrasB Salida:"
        '
        'LabelControl125
        '
        Me.LabelControl125.Location = New System.Drawing.Point(17, 153)
        Me.LabelControl125.Name = "LabelControl125"
        Me.LabelControl125.Size = New System.Drawing.Size(67, 13)
        Me.LabelControl125.TabIndex = 107
        Me.LabelControl125.Text = "Devoluciones:"
        '
        'cmbConfigClienteSerieTbSal
        '
        Me.cmbConfigClienteSerieTbSal.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbConfigClienteSerieTbSal.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbConfigClienteSerieTbSal.FormattingEnabled = True
        Me.cmbConfigClienteSerieTbSal.Location = New System.Drawing.Point(110, 270)
        Me.cmbConfigClienteSerieTbSal.Name = "cmbConfigClienteSerieTbSal"
        Me.cmbConfigClienteSerieTbSal.Size = New System.Drawing.Size(141, 21)
        Me.cmbConfigClienteSerieTbSal.TabIndex = 114
        '
        'cmbConfigClienteSerieFacInginv
        '
        Me.cmbConfigClienteSerieFacInginv.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbConfigClienteSerieFacInginv.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbConfigClienteSerieFacInginv.FormattingEnabled = True
        Me.cmbConfigClienteSerieFacInginv.Location = New System.Drawing.Point(110, 188)
        Me.cmbConfigClienteSerieFacInginv.Name = "cmbConfigClienteSerieFacInginv"
        Me.cmbConfigClienteSerieFacInginv.Size = New System.Drawing.Size(141, 21)
        Me.cmbConfigClienteSerieFacInginv.TabIndex = 108
        '
        'LabelControl126
        '
        Me.LabelControl126.Location = New System.Drawing.Point(17, 246)
        Me.LabelControl126.Name = "LabelControl126"
        Me.LabelControl126.Size = New System.Drawing.Size(72, 13)
        Me.LabelControl126.TabIndex = 113
        Me.LabelControl126.Text = "TrasB Entrada:"
        '
        'LabelControl136
        '
        Me.LabelControl136.Location = New System.Drawing.Point(17, 191)
        Me.LabelControl136.Name = "LabelControl136"
        Me.LabelControl136.Size = New System.Drawing.Size(61, 13)
        Me.LabelControl136.TabIndex = 109
        Me.LabelControl136.Text = "Entrada Inv:"
        '
        'cmbConfigClienteSerieTbEnt
        '
        Me.cmbConfigClienteSerieTbEnt.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbConfigClienteSerieTbEnt.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbConfigClienteSerieTbEnt.FormattingEnabled = True
        Me.cmbConfigClienteSerieTbEnt.Location = New System.Drawing.Point(110, 243)
        Me.cmbConfigClienteSerieTbEnt.Name = "cmbConfigClienteSerieTbEnt"
        Me.cmbConfigClienteSerieTbEnt.Size = New System.Drawing.Size(141, 21)
        Me.cmbConfigClienteSerieTbEnt.TabIndex = 112
        '
        'cmbConfigClienteSerieSalinv
        '
        Me.cmbConfigClienteSerieSalinv.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbConfigClienteSerieSalinv.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbConfigClienteSerieSalinv.FormattingEnabled = True
        Me.cmbConfigClienteSerieSalinv.Location = New System.Drawing.Point(110, 215)
        Me.cmbConfigClienteSerieSalinv.Name = "cmbConfigClienteSerieSalinv"
        Me.cmbConfigClienteSerieSalinv.Size = New System.Drawing.Size(141, 21)
        Me.cmbConfigClienteSerieSalinv.TabIndex = 110
        '
        'LabelControl139
        '
        Me.LabelControl139.Location = New System.Drawing.Point(17, 218)
        Me.LabelControl139.Name = "LabelControl139"
        Me.LabelControl139.Size = New System.Drawing.Size(51, 13)
        Me.LabelControl139.TabIndex = 111
        Me.LabelControl139.Text = "Salida Inv:"
        '
        'NavigationPage1
        '
        Me.NavigationPage1.Caption = "NavigationPage1"
        Me.NavigationPage1.Controls.Add(Me.ToggleSwitch1)
        Me.NavigationPage1.Controls.Add(Me.LabelControl38)
        Me.NavigationPage1.Controls.Add(Me.LabelControl87)
        Me.NavigationPage1.Controls.Add(Me.LabelControl94)
        Me.NavigationPage1.Controls.Add(Me.ComboBox1)
        Me.NavigationPage1.Controls.Add(Me.LabelControl99)
        Me.NavigationPage1.Controls.Add(Me.ComboBox2)
        Me.NavigationPage1.Controls.Add(Me.ToggleSwitch2)
        Me.NavigationPage1.Controls.Add(Me.LabelControl100)
        Me.NavigationPage1.Controls.Add(Me.SimpleButton1)
        Me.NavigationPage1.Controls.Add(Me.TextEdit1)
        Me.NavigationPage1.Controls.Add(Me.LabelControl104)
        Me.NavigationPage1.Controls.Add(Me.ToggleSwitch3)
        Me.NavigationPage1.Controls.Add(Me.LabelControl105)
        Me.NavigationPage1.Controls.Add(Me.ToggleSwitch4)
        Me.NavigationPage1.Controls.Add(Me.LabelControl106)
        Me.NavigationPage1.Controls.Add(Me.LabelControl107)
        Me.NavigationPage1.Controls.Add(Me.ToggleSwitch5)
        Me.NavigationPage1.Controls.Add(Me.LabelControl108)
        Me.NavigationPage1.Name = "NavigationPage1"
        Me.NavigationPage1.Size = New System.Drawing.Size(1053, 582)
        '
        'ToggleSwitch1
        '
        Me.ToggleSwitch1.Location = New System.Drawing.Point(228, 180)
        Me.ToggleSwitch1.MenuManager = Me.ribbonControl1
        Me.ToggleSwitch1.Name = "ToggleSwitch1"
        Me.ToggleSwitch1.Properties.OffText = "CARTA"
        Me.ToggleSwitch1.Properties.OnText = "TICKET"
        Me.ToggleSwitch1.Size = New System.Drawing.Size(125, 24)
        Me.ToggleSwitch1.TabIndex = 101
        '
        'LabelControl38
        '
        Me.LabelControl38.Location = New System.Drawing.Point(38, 185)
        Me.LabelControl38.Name = "LabelControl38"
        Me.LabelControl38.Size = New System.Drawing.Size(144, 13)
        Me.LabelControl38.TabIndex = 100
        Me.LabelControl38.Text = "Tipo de Impresión Corte Caja:"
        '
        'LabelControl87
        '
        Me.LabelControl87.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.LabelControl87.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.LabelControl87.Appearance.Options.UseFont = True
        Me.LabelControl87.Appearance.Options.UseForeColor = True
        Me.LabelControl87.Location = New System.Drawing.Point(418, 159)
        Me.LabelControl87.Name = "LabelControl87"
        Me.LabelControl87.Size = New System.Drawing.Size(250, 13)
        Me.LabelControl87.TabIndex = 99
        Me.LabelControl87.Text = "DOCUMENTOS PREDETERMINADOS EN ESTE PC"
        '
        'LabelControl94
        '
        Me.LabelControl94.Location = New System.Drawing.Point(418, 226)
        Me.LabelControl94.Name = "LabelControl94"
        Me.LabelControl94.Size = New System.Drawing.Size(87, 13)
        Me.LabelControl94.TabIndex = 98
        Me.LabelControl94.Text = "Serie Facturación:"
        '
        'ComboBox1
        '
        Me.ComboBox1.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.ComboBox1.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.ComboBox1.FormattingEnabled = True
        Me.ComboBox1.Location = New System.Drawing.Point(511, 223)
        Me.ComboBox1.Name = "ComboBox1"
        Me.ComboBox1.Size = New System.Drawing.Size(141, 21)
        Me.ComboBox1.TabIndex = 97
        '
        'LabelControl99
        '
        Me.LabelControl99.Location = New System.Drawing.Point(418, 190)
        Me.LabelControl99.Name = "LabelControl99"
        Me.LabelControl99.Size = New System.Drawing.Size(26, 13)
        Me.LabelControl99.TabIndex = 96
        Me.LabelControl99.Text = "Caja:"
        '
        'ComboBox2
        '
        Me.ComboBox2.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.ComboBox2.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.ComboBox2.FormattingEnabled = True
        Me.ComboBox2.Location = New System.Drawing.Point(511, 187)
        Me.ComboBox2.Name = "ComboBox2"
        Me.ComboBox2.Size = New System.Drawing.Size(242, 21)
        Me.ComboBox2.TabIndex = 95
        '
        'ToggleSwitch2
        '
        Me.ToggleSwitch2.Location = New System.Drawing.Point(228, 143)
        Me.ToggleSwitch2.MenuManager = Me.ribbonControl1
        Me.ToggleSwitch2.Name = "ToggleSwitch2"
        Me.ToggleSwitch2.Properties.OffText = "NO"
        Me.ToggleSwitch2.Properties.OnText = "SI"
        Me.ToggleSwitch2.Size = New System.Drawing.Size(95, 24)
        Me.ToggleSwitch2.TabIndex = 94
        '
        'LabelControl100
        '
        Me.LabelControl100.Location = New System.Drawing.Point(38, 148)
        Me.LabelControl100.Name = "LabelControl100"
        Me.LabelControl100.Size = New System.Drawing.Size(160, 13)
        Me.LabelControl100.TabIndex = 93
        Me.LabelControl100.Text = "Selecciona Tipo Cobro en Ventas:"
        '
        'SimpleButton1
        '
        Me.SimpleButton1.ImageOptions.Image = CType(resources.GetObject("SimpleButton1.ImageOptions.Image"), System.Drawing.Image)
        Me.SimpleButton1.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter
        Me.SimpleButton1.Location = New System.Drawing.Point(790, 102)
        Me.SimpleButton1.Name = "SimpleButton1"
        Me.SimpleButton1.Size = New System.Drawing.Size(56, 28)
        Me.SimpleButton1.TabIndex = 92
        Me.SimpleButton1.TabStop = False
        '
        'TextEdit1
        '
        Me.TextEdit1.Location = New System.Drawing.Point(493, 106)
        Me.TextEdit1.MenuManager = Me.ribbonControl1
        Me.TextEdit1.Name = "TextEdit1"
        Me.TextEdit1.Size = New System.Drawing.Size(291, 20)
        Me.TextEdit1.TabIndex = 91
        '
        'LabelControl104
        '
        Me.LabelControl104.Location = New System.Drawing.Point(418, 109)
        Me.LabelControl104.Name = "LabelControl104"
        Me.LabelControl104.Size = New System.Drawing.Size(60, 13)
        Me.LabelControl104.TabIndex = 90
        Me.LabelControl104.Text = "Url de Inicio:"
        '
        'ToggleSwitch3
        '
        Me.ToggleSwitch3.Location = New System.Drawing.Point(228, 260)
        Me.ToggleSwitch3.MenuManager = Me.ribbonControl1
        Me.ToggleSwitch3.Name = "ToggleSwitch3"
        Me.ToggleSwitch3.Properties.OffText = "NO"
        Me.ToggleSwitch3.Properties.OnText = "SI"
        Me.ToggleSwitch3.Size = New System.Drawing.Size(95, 24)
        Me.ToggleSwitch3.TabIndex = 89
        '
        'LabelControl105
        '
        Me.LabelControl105.Location = New System.Drawing.Point(38, 265)
        Me.LabelControl105.Name = "LabelControl105"
        Me.LabelControl105.Size = New System.Drawing.Size(182, 13)
        Me.LabelControl105.TabIndex = 88
        Me.LabelControl105.Text = "Habilita los Recordatorios en Voz Alta:"
        '
        'ToggleSwitch4
        '
        Me.ToggleSwitch4.Location = New System.Drawing.Point(228, 219)
        Me.ToggleSwitch4.MenuManager = Me.ribbonControl1
        Me.ToggleSwitch4.Name = "ToggleSwitch4"
        Me.ToggleSwitch4.Properties.OffText = "NO"
        Me.ToggleSwitch4.Properties.OnText = "SI"
        Me.ToggleSwitch4.Size = New System.Drawing.Size(95, 24)
        Me.ToggleSwitch4.TabIndex = 87
        '
        'LabelControl106
        '
        Me.LabelControl106.Location = New System.Drawing.Point(38, 224)
        Me.LabelControl106.Name = "LabelControl106"
        Me.LabelControl106.Size = New System.Drawing.Size(117, 13)
        Me.LabelControl106.TabIndex = 86
        Me.LabelControl106.Text = "Dice la Hora en voz alta:"
        '
        'LabelControl107
        '
        Me.LabelControl107.Appearance.Font = New System.Drawing.Font("Tahoma", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl107.Appearance.Options.UseFont = True
        Me.LabelControl107.Location = New System.Drawing.Point(34, 53)
        Me.LabelControl107.Name = "LabelControl107"
        Me.LabelControl107.Size = New System.Drawing.Size(543, 25)
        Me.LabelControl107.TabIndex = 85
        Me.LabelControl107.Text = "Configuraciones de la Estación de Trabajo (esta PC)"
        '
        'ToggleSwitch5
        '
        Me.ToggleSwitch5.Location = New System.Drawing.Point(228, 104)
        Me.ToggleSwitch5.MenuManager = Me.ribbonControl1
        Me.ToggleSwitch5.Name = "ToggleSwitch5"
        Me.ToggleSwitch5.Properties.OffText = "NO"
        Me.ToggleSwitch5.Properties.OnText = "SI"
        Me.ToggleSwitch5.Size = New System.Drawing.Size(95, 24)
        Me.ToggleSwitch5.TabIndex = 83
        '
        'LabelControl108
        '
        Me.LabelControl108.Location = New System.Drawing.Point(38, 109)
        Me.LabelControl108.Name = "LabelControl108"
        Me.LabelControl108.Size = New System.Drawing.Size(152, 13)
        Me.LabelControl108.TabIndex = 84
        Me.LabelControl108.Text = "Habilita MODO POS en VENTAS:"
        '
        'switchConfigClienteTipoCorteCaja
        '
        Me.switchConfigClienteTipoCorteCaja.Location = New System.Drawing.Point(282, 180)
        Me.switchConfigClienteTipoCorteCaja.MenuManager = Me.ribbonControl1
        Me.switchConfigClienteTipoCorteCaja.Name = "switchConfigClienteTipoCorteCaja"
        Me.switchConfigClienteTipoCorteCaja.Properties.OffText = "CARTA"
        Me.switchConfigClienteTipoCorteCaja.Properties.OnText = "TICKET"
        Me.switchConfigClienteTipoCorteCaja.Size = New System.Drawing.Size(125, 24)
        Me.switchConfigClienteTipoCorteCaja.TabIndex = 101
        '
        'LabelControl92
        '
        Me.LabelControl92.Location = New System.Drawing.Point(38, 185)
        Me.LabelControl92.Name = "LabelControl92"
        Me.LabelControl92.Size = New System.Drawing.Size(144, 13)
        Me.LabelControl92.TabIndex = 100
        Me.LabelControl92.Text = "Tipo de Impresión Corte Caja:"
        '
        'switchConfigClienteTipoCobro
        '
        Me.switchConfigClienteTipoCobro.Location = New System.Drawing.Point(282, 143)
        Me.switchConfigClienteTipoCobro.MenuManager = Me.ribbonControl1
        Me.switchConfigClienteTipoCobro.Name = "switchConfigClienteTipoCobro"
        Me.switchConfigClienteTipoCobro.Properties.OffText = "NO"
        Me.switchConfigClienteTipoCobro.Properties.OnText = "SI"
        Me.switchConfigClienteTipoCobro.Size = New System.Drawing.Size(95, 24)
        Me.switchConfigClienteTipoCobro.TabIndex = 94
        '
        'LabelControl88
        '
        Me.LabelControl88.Location = New System.Drawing.Point(38, 148)
        Me.LabelControl88.Name = "LabelControl88"
        Me.LabelControl88.Size = New System.Drawing.Size(160, 13)
        Me.LabelControl88.TabIndex = 93
        Me.LabelControl88.Text = "Selecciona Tipo Cobro en Ventas:"
        '
        'btnConfigClienteUrlGuardar
        '
        Me.btnConfigClienteUrlGuardar.ImageOptions.Image = CType(resources.GetObject("btnConfigClienteUrlGuardar.ImageOptions.Image"), System.Drawing.Image)
        Me.btnConfigClienteUrlGuardar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter
        Me.btnConfigClienteUrlGuardar.Location = New System.Drawing.Point(790, 102)
        Me.btnConfigClienteUrlGuardar.Name = "btnConfigClienteUrlGuardar"
        Me.btnConfigClienteUrlGuardar.Size = New System.Drawing.Size(56, 28)
        Me.btnConfigClienteUrlGuardar.TabIndex = 92
        Me.btnConfigClienteUrlGuardar.TabStop = False
        '
        'txtConfigClienteUrl
        '
        Me.txtConfigClienteUrl.Location = New System.Drawing.Point(493, 106)
        Me.txtConfigClienteUrl.MenuManager = Me.ribbonControl1
        Me.txtConfigClienteUrl.Name = "txtConfigClienteUrl"
        Me.txtConfigClienteUrl.Size = New System.Drawing.Size(291, 20)
        Me.txtConfigClienteUrl.TabIndex = 91
        '
        'LabelControl32
        '
        Me.LabelControl32.Location = New System.Drawing.Point(418, 109)
        Me.LabelControl32.Name = "LabelControl32"
        Me.LabelControl32.Size = New System.Drawing.Size(60, 13)
        Me.LabelControl32.TabIndex = 90
        Me.LabelControl32.Text = "Url de Inicio:"
        '
        'switchConfigClienteRecordatorios
        '
        Me.switchConfigClienteRecordatorios.Location = New System.Drawing.Point(282, 260)
        Me.switchConfigClienteRecordatorios.MenuManager = Me.ribbonControl1
        Me.switchConfigClienteRecordatorios.Name = "switchConfigClienteRecordatorios"
        Me.switchConfigClienteRecordatorios.Properties.OffText = "NO"
        Me.switchConfigClienteRecordatorios.Properties.OnText = "SI"
        Me.switchConfigClienteRecordatorios.Size = New System.Drawing.Size(95, 24)
        Me.switchConfigClienteRecordatorios.TabIndex = 89
        '
        'LabelControl31
        '
        Me.LabelControl31.Location = New System.Drawing.Point(38, 265)
        Me.LabelControl31.Name = "LabelControl31"
        Me.LabelControl31.Size = New System.Drawing.Size(182, 13)
        Me.LabelControl31.TabIndex = 88
        Me.LabelControl31.Text = "Habilita los Recordatorios en Voz Alta:"
        '
        'switchConfigClienteHora
        '
        Me.switchConfigClienteHora.Location = New System.Drawing.Point(282, 219)
        Me.switchConfigClienteHora.MenuManager = Me.ribbonControl1
        Me.switchConfigClienteHora.Name = "switchConfigClienteHora"
        Me.switchConfigClienteHora.Properties.OffText = "NO"
        Me.switchConfigClienteHora.Properties.OnText = "SI"
        Me.switchConfigClienteHora.Size = New System.Drawing.Size(95, 24)
        Me.switchConfigClienteHora.TabIndex = 87
        '
        'LabelControl30
        '
        Me.LabelControl30.Location = New System.Drawing.Point(38, 224)
        Me.LabelControl30.Name = "LabelControl30"
        Me.LabelControl30.Size = New System.Drawing.Size(117, 13)
        Me.LabelControl30.TabIndex = 86
        Me.LabelControl30.Text = "Dice la Hora en voz alta:"
        '
        'LabelControl28
        '
        Me.LabelControl28.Appearance.Font = New System.Drawing.Font("Tahoma", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl28.Appearance.Options.UseFont = True
        Me.LabelControl28.Location = New System.Drawing.Point(34, 53)
        Me.LabelControl28.Name = "LabelControl28"
        Me.LabelControl28.Size = New System.Drawing.Size(543, 25)
        Me.LabelControl28.TabIndex = 85
        Me.LabelControl28.Text = "Configuraciones de la Estación de Trabajo (esta PC)"
        '
        'switchConfigClienteModoPOS
        '
        Me.switchConfigClienteModoPOS.Location = New System.Drawing.Point(282, 104)
        Me.switchConfigClienteModoPOS.MenuManager = Me.ribbonControl1
        Me.switchConfigClienteModoPOS.Name = "switchConfigClienteModoPOS"
        Me.switchConfigClienteModoPOS.Properties.OffText = "NO"
        Me.switchConfigClienteModoPOS.Properties.OnText = "SI"
        Me.switchConfigClienteModoPOS.Size = New System.Drawing.Size(95, 24)
        Me.switchConfigClienteModoPOS.TabIndex = 83
        '
        'LabelControl29
        '
        Me.LabelControl29.Location = New System.Drawing.Point(38, 109)
        Me.LabelControl29.Name = "LabelControl29"
        Me.LabelControl29.Size = New System.Drawing.Size(232, 13)
        Me.LabelControl29.TabIndex = 84
        Me.LabelControl29.Text = "¿Esta PC actualiza Inventario Automáticamente?"
        '
        'NPConfig_experto
        '
        Me.NPConfig_experto.Controls.Add(Me.GroupControl5)
        Me.NPConfig_experto.Name = "NPConfig_experto"
        Me.NPConfig_experto.Size = New System.Drawing.Size(1053, 582)
        '
        'GroupControl5
        '
        Me.GroupControl5.Controls.Add(Me.btnGenerarPlantillaProductos)
        Me.GroupControl5.Controls.Add(Me.btnConfigExperto_mayoreoa)
        Me.GroupControl5.Controls.Add(Me.btnConfigExperto_mayoreoc)
        Me.GroupControl5.Controls.Add(Me.btnConfigExperto_mayoreob)
        Me.GroupControl5.Location = New System.Drawing.Point(20, 44)
        Me.GroupControl5.Name = "GroupControl5"
        Me.GroupControl5.Size = New System.Drawing.Size(332, 482)
        Me.GroupControl5.TabIndex = 3
        Me.GroupControl5.Text = "Alteración Masiva de Precios"
        '
        'btnGenerarPlantillaProductos
        '
        Me.btnGenerarPlantillaProductos.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnGenerarPlantillaProductos.Appearance.ForeColor = System.Drawing.Color.White
        Me.btnGenerarPlantillaProductos.Appearance.Options.UseBackColor = True
        Me.btnGenerarPlantillaProductos.Appearance.Options.UseForeColor = True
        Me.btnGenerarPlantillaProductos.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.btnGenerarPlantillaProductos.ImageOptions.Image = CType(resources.GetObject("btnGenerarPlantillaProductos.ImageOptions.Image"), System.Drawing.Image)
        Me.btnGenerarPlantillaProductos.Location = New System.Drawing.Point(43, 48)
        Me.btnGenerarPlantillaProductos.Name = "btnGenerarPlantillaProductos"
        Me.btnGenerarPlantillaProductos.Size = New System.Drawing.Size(185, 57)
        Me.btnGenerarPlantillaProductos.TabIndex = 4
        Me.btnGenerarPlantillaProductos.Text = "Generar Plantilla Precios"
        '
        'btnConfigExperto_mayoreoa
        '
        Me.btnConfigExperto_mayoreoa.Location = New System.Drawing.Point(43, 245)
        Me.btnConfigExperto_mayoreoa.Name = "btnConfigExperto_mayoreoa"
        Me.btnConfigExperto_mayoreoa.Size = New System.Drawing.Size(185, 45)
        Me.btnConfigExperto_mayoreoa.TabIndex = 0
        Me.btnConfigExperto_mayoreoa.Text = "Generar Precios Mayorista A"
        '
        'btnConfigExperto_mayoreoc
        '
        Me.btnConfigExperto_mayoreoc.Location = New System.Drawing.Point(43, 383)
        Me.btnConfigExperto_mayoreoc.Name = "btnConfigExperto_mayoreoc"
        Me.btnConfigExperto_mayoreoc.Size = New System.Drawing.Size(185, 45)
        Me.btnConfigExperto_mayoreoc.TabIndex = 2
        Me.btnConfigExperto_mayoreoc.Text = "Generar Precios Mayorista C"
        '
        'btnConfigExperto_mayoreob
        '
        Me.btnConfigExperto_mayoreob.Location = New System.Drawing.Point(43, 315)
        Me.btnConfigExperto_mayoreob.Name = "btnConfigExperto_mayoreob"
        Me.btnConfigExperto_mayoreob.Size = New System.Drawing.Size(185, 45)
        Me.btnConfigExperto_mayoreob.TabIndex = 1
        Me.btnConfigExperto_mayoreob.Text = "Generar Precios Mayorista B"
        '
        'NPConfig_Permisos2
        '
        Me.NPConfig_Permisos2.Controls.Add(Me.LabelControl78)
        Me.NPConfig_Permisos2.Controls.Add(Me.SwitchPermisoSup21)
        Me.NPConfig_Permisos2.Controls.Add(Me.SwitchPermisoOp21)
        Me.NPConfig_Permisos2.Controls.Add(Me.SwitchPermisoN521)
        Me.NPConfig_Permisos2.Controls.Add(Me.SwitchPermisoN421)
        Me.NPConfig_Permisos2.Controls.Add(Me.SwitchPermisoN621)
        Me.NPConfig_Permisos2.Controls.Add(Me.btnConfigPermisosp1)
        Me.NPConfig_Permisos2.Controls.Add(Me.LabelControl72)
        Me.NPConfig_Permisos2.Controls.Add(Me.LabelControl73)
        Me.NPConfig_Permisos2.Controls.Add(Me.LabelControl74)
        Me.NPConfig_Permisos2.Controls.Add(Me.LabelControl75)
        Me.NPConfig_Permisos2.Controls.Add(Me.LabelControl76)
        Me.NPConfig_Permisos2.Controls.Add(Me.LabelControl77)
        Me.NPConfig_Permisos2.Controls.Add(Me.LabelControl70)
        Me.NPConfig_Permisos2.Controls.Add(Me.LabelControl71)
        Me.NPConfig_Permisos2.Controls.Add(Me.SwitchPermisoOp19)
        Me.NPConfig_Permisos2.Controls.Add(Me.SwitchPermisoSup20)
        Me.NPConfig_Permisos2.Controls.Add(Me.SwitchPermisoOp20)
        Me.NPConfig_Permisos2.Controls.Add(Me.SwitchPermisoN419)
        Me.NPConfig_Permisos2.Controls.Add(Me.SwitchPermisoSup19)
        Me.NPConfig_Permisos2.Controls.Add(Me.SwitchPermisoN520)
        Me.NPConfig_Permisos2.Controls.Add(Me.SwitchPermisoN420)
        Me.NPConfig_Permisos2.Controls.Add(Me.SwitchPermisoN619)
        Me.NPConfig_Permisos2.Controls.Add(Me.SwitchPermisoN519)
        Me.NPConfig_Permisos2.Controls.Add(Me.SwitchPermisoN620)
        Me.NPConfig_Permisos2.Name = "NPConfig_Permisos2"
        Me.NPConfig_Permisos2.Size = New System.Drawing.Size(1053, 582)
        '
        'LabelControl78
        '
        Me.LabelControl78.Location = New System.Drawing.Point(166, 105)
        Me.LabelControl78.Name = "LabelControl78"
        Me.LabelControl78.Size = New System.Drawing.Size(98, 13)
        Me.LabelControl78.TabIndex = 240
        Me.LabelControl78.Text = "21) Inventario Físico"
        '
        'SwitchPermisoSup21
        '
        Me.SwitchPermisoSup21.Location = New System.Drawing.Point(440, 100)
        Me.SwitchPermisoSup21.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoSup21.Name = "SwitchPermisoSup21"
        Me.SwitchPermisoSup21.Properties.Appearance.ForeColor = System.Drawing.Color.DarkCyan
        Me.SwitchPermisoSup21.Properties.Appearance.Options.UseForeColor = True
        Me.SwitchPermisoSup21.Properties.OffText = "NO"
        Me.SwitchPermisoSup21.Properties.OnText = "SI"
        Me.SwitchPermisoSup21.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoSup21.TabIndex = 242
        '
        'SwitchPermisoOp21
        '
        Me.SwitchPermisoOp21.Location = New System.Drawing.Point(551, 100)
        Me.SwitchPermisoOp21.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoOp21.Name = "SwitchPermisoOp21"
        Me.SwitchPermisoOp21.Properties.OffText = "NO"
        Me.SwitchPermisoOp21.Properties.OnText = "SI"
        Me.SwitchPermisoOp21.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoOp21.TabIndex = 241
        '
        'SwitchPermisoN521
        '
        Me.SwitchPermisoN521.Location = New System.Drawing.Point(779, 100)
        Me.SwitchPermisoN521.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN521.Name = "SwitchPermisoN521"
        Me.SwitchPermisoN521.Properties.OffText = "NO"
        Me.SwitchPermisoN521.Properties.OnText = "SI"
        Me.SwitchPermisoN521.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN521.TabIndex = 244
        '
        'SwitchPermisoN421
        '
        Me.SwitchPermisoN421.Location = New System.Drawing.Point(671, 100)
        Me.SwitchPermisoN421.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN421.Name = "SwitchPermisoN421"
        Me.SwitchPermisoN421.Properties.OffText = "NO"
        Me.SwitchPermisoN421.Properties.OnText = "SI"
        Me.SwitchPermisoN421.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN421.TabIndex = 243
        '
        'SwitchPermisoN621
        '
        Me.SwitchPermisoN621.Location = New System.Drawing.Point(885, 100)
        Me.SwitchPermisoN621.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN621.Name = "SwitchPermisoN621"
        Me.SwitchPermisoN621.Properties.OffText = "NO"
        Me.SwitchPermisoN621.Properties.OnText = "SI"
        Me.SwitchPermisoN621.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN621.TabIndex = 245
        '
        'btnConfigPermisosp1
        '
        Me.btnConfigPermisosp1.Location = New System.Drawing.Point(20, 30)
        Me.btnConfigPermisosp1.Name = "btnConfigPermisosp1"
        Me.btnConfigPermisosp1.Size = New System.Drawing.Size(103, 31)
        Me.btnConfigPermisosp1.TabIndex = 239
        Me.btnConfigPermisosp1.Text = "<- Permisos P.1"
        '
        'LabelControl72
        '
        Me.LabelControl72.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl72.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl72.Appearance.Options.UseFont = True
        Me.LabelControl72.Appearance.Options.UseForeColor = True
        Me.LabelControl72.Location = New System.Drawing.Point(897, 17)
        Me.LabelControl72.Name = "LabelControl72"
        Me.LabelControl72.Size = New System.Drawing.Size(42, 16)
        Me.LabelControl72.TabIndex = 238
        Me.LabelControl72.Text = "Nivel 6"
        '
        'LabelControl73
        '
        Me.LabelControl73.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl73.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl73.Appearance.Options.UseFont = True
        Me.LabelControl73.Appearance.Options.UseForeColor = True
        Me.LabelControl73.Location = New System.Drawing.Point(791, 17)
        Me.LabelControl73.Name = "LabelControl73"
        Me.LabelControl73.Size = New System.Drawing.Size(42, 16)
        Me.LabelControl73.TabIndex = 237
        Me.LabelControl73.Text = "Nivel 5"
        '
        'LabelControl74
        '
        Me.LabelControl74.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl74.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl74.Appearance.Options.UseFont = True
        Me.LabelControl74.Appearance.Options.UseForeColor = True
        Me.LabelControl74.Location = New System.Drawing.Point(683, 17)
        Me.LabelControl74.Name = "LabelControl74"
        Me.LabelControl74.Size = New System.Drawing.Size(42, 16)
        Me.LabelControl74.TabIndex = 236
        Me.LabelControl74.Text = "Nivel 4"
        '
        'LabelControl75
        '
        Me.LabelControl75.Appearance.Font = New System.Drawing.Font("Tahoma", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl75.Appearance.Options.UseFont = True
        Me.LabelControl75.Location = New System.Drawing.Point(155, 9)
        Me.LabelControl75.Name = "LabelControl75"
        Me.LabelControl75.Size = New System.Drawing.Size(274, 25)
        Me.LabelControl75.TabIndex = 233
        Me.LabelControl75.Text = "Permisos de Usuario (P.2)"
        '
        'LabelControl76
        '
        Me.LabelControl76.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl76.Appearance.ForeColor = System.Drawing.Color.DarkCyan
        Me.LabelControl76.Appearance.Options.UseFont = True
        Me.LabelControl76.Appearance.Options.UseForeColor = True
        Me.LabelControl76.Location = New System.Drawing.Point(462, 17)
        Me.LabelControl76.Name = "LabelControl76"
        Me.LabelControl76.Size = New System.Drawing.Size(42, 16)
        Me.LabelControl76.TabIndex = 235
        Me.LabelControl76.Text = "Nivel 2"
        '
        'LabelControl77
        '
        Me.LabelControl77.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl77.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LabelControl77.Appearance.Options.UseFont = True
        Me.LabelControl77.Appearance.Options.UseForeColor = True
        Me.LabelControl77.Location = New System.Drawing.Point(571, 17)
        Me.LabelControl77.Name = "LabelControl77"
        Me.LabelControl77.Size = New System.Drawing.Size(42, 16)
        Me.LabelControl77.TabIndex = 234
        Me.LabelControl77.Text = "Nivel 3"
        '
        'LabelControl70
        '
        Me.LabelControl70.Location = New System.Drawing.Point(166, 45)
        Me.LabelControl70.Name = "LabelControl70"
        Me.LabelControl70.Size = New System.Drawing.Size(200, 13)
        Me.LabelControl70.TabIndex = 221
        Me.LabelControl70.Text = "19) Traslados de Bodega (Entrada/Salida)"
        '
        'LabelControl71
        '
        Me.LabelControl71.Location = New System.Drawing.Point(166, 75)
        Me.LabelControl71.Name = "LabelControl71"
        Me.LabelControl71.Size = New System.Drawing.Size(204, 13)
        Me.LabelControl71.TabIndex = 227
        Me.LabelControl71.Text = "20) Traslados de Sucursal (Entrada/Salida)"
        '
        'SwitchPermisoOp19
        '
        Me.SwitchPermisoOp19.Location = New System.Drawing.Point(551, 40)
        Me.SwitchPermisoOp19.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoOp19.Name = "SwitchPermisoOp19"
        Me.SwitchPermisoOp19.Properties.OffText = "NO"
        Me.SwitchPermisoOp19.Properties.OnText = "SI"
        Me.SwitchPermisoOp19.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoOp19.TabIndex = 222
        '
        'SwitchPermisoSup20
        '
        Me.SwitchPermisoSup20.Location = New System.Drawing.Point(440, 70)
        Me.SwitchPermisoSup20.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoSup20.Name = "SwitchPermisoSup20"
        Me.SwitchPermisoSup20.Properties.Appearance.ForeColor = System.Drawing.Color.DarkCyan
        Me.SwitchPermisoSup20.Properties.Appearance.Options.UseForeColor = True
        Me.SwitchPermisoSup20.Properties.OffText = "NO"
        Me.SwitchPermisoSup20.Properties.OnText = "SI"
        Me.SwitchPermisoSup20.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoSup20.TabIndex = 229
        '
        'SwitchPermisoOp20
        '
        Me.SwitchPermisoOp20.Location = New System.Drawing.Point(551, 70)
        Me.SwitchPermisoOp20.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoOp20.Name = "SwitchPermisoOp20"
        Me.SwitchPermisoOp20.Properties.OffText = "NO"
        Me.SwitchPermisoOp20.Properties.OnText = "SI"
        Me.SwitchPermisoOp20.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoOp20.TabIndex = 228
        '
        'SwitchPermisoN419
        '
        Me.SwitchPermisoN419.Location = New System.Drawing.Point(671, 40)
        Me.SwitchPermisoN419.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN419.Name = "SwitchPermisoN419"
        Me.SwitchPermisoN419.Properties.OffText = "NO"
        Me.SwitchPermisoN419.Properties.OnText = "SI"
        Me.SwitchPermisoN419.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN419.TabIndex = 224
        '
        'SwitchPermisoSup19
        '
        Me.SwitchPermisoSup19.Location = New System.Drawing.Point(440, 40)
        Me.SwitchPermisoSup19.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoSup19.Name = "SwitchPermisoSup19"
        Me.SwitchPermisoSup19.Properties.Appearance.ForeColor = System.Drawing.Color.DarkCyan
        Me.SwitchPermisoSup19.Properties.Appearance.Options.UseForeColor = True
        Me.SwitchPermisoSup19.Properties.OffText = "NO"
        Me.SwitchPermisoSup19.Properties.OnText = "SI"
        Me.SwitchPermisoSup19.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoSup19.TabIndex = 223
        '
        'SwitchPermisoN520
        '
        Me.SwitchPermisoN520.Location = New System.Drawing.Point(779, 70)
        Me.SwitchPermisoN520.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN520.Name = "SwitchPermisoN520"
        Me.SwitchPermisoN520.Properties.OffText = "NO"
        Me.SwitchPermisoN520.Properties.OnText = "SI"
        Me.SwitchPermisoN520.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN520.TabIndex = 231
        '
        'SwitchPermisoN420
        '
        Me.SwitchPermisoN420.Location = New System.Drawing.Point(671, 70)
        Me.SwitchPermisoN420.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN420.Name = "SwitchPermisoN420"
        Me.SwitchPermisoN420.Properties.OffText = "NO"
        Me.SwitchPermisoN420.Properties.OnText = "SI"
        Me.SwitchPermisoN420.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN420.TabIndex = 230
        '
        'SwitchPermisoN619
        '
        Me.SwitchPermisoN619.Location = New System.Drawing.Point(885, 40)
        Me.SwitchPermisoN619.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN619.Name = "SwitchPermisoN619"
        Me.SwitchPermisoN619.Properties.OffText = "NO"
        Me.SwitchPermisoN619.Properties.OnText = "SI"
        Me.SwitchPermisoN619.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN619.TabIndex = 226
        '
        'SwitchPermisoN519
        '
        Me.SwitchPermisoN519.Location = New System.Drawing.Point(779, 40)
        Me.SwitchPermisoN519.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN519.Name = "SwitchPermisoN519"
        Me.SwitchPermisoN519.Properties.OffText = "NO"
        Me.SwitchPermisoN519.Properties.OnText = "SI"
        Me.SwitchPermisoN519.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN519.TabIndex = 225
        '
        'SwitchPermisoN620
        '
        Me.SwitchPermisoN620.Location = New System.Drawing.Point(885, 70)
        Me.SwitchPermisoN620.MenuManager = Me.ribbonControl1
        Me.SwitchPermisoN620.Name = "SwitchPermisoN620"
        Me.SwitchPermisoN620.Properties.OffText = "NO"
        Me.SwitchPermisoN620.Properties.OnText = "SI"
        Me.SwitchPermisoN620.Size = New System.Drawing.Size(95, 24)
        Me.SwitchPermisoN620.TabIndex = 232
        '
        'LabelControl60
        '
        Me.LabelControl60.Appearance.Font = New System.Drawing.Font("Tahoma", 20.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl60.Appearance.ForeColor = System.Drawing.Color.SteelBlue
        Me.LabelControl60.Appearance.Options.UseFont = True
        Me.LabelControl60.Appearance.Options.UseForeColor = True
        Me.LabelControl60.Location = New System.Drawing.Point(70, 8)
        Me.LabelControl60.Name = "LabelControl60"
        Me.LabelControl60.Size = New System.Drawing.Size(189, 33)
        Me.LabelControl60.TabIndex = 45
        Me.LabelControl60.Text = "Configuraciones"
        '
        'cmdConfigAtras
        '
        Me.cmdConfigAtras.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.cmdConfigAtras.ImageOptions.Image = CType(resources.GetObject("cmdConfigAtras.ImageOptions.Image"), System.Drawing.Image)
        Me.cmdConfigAtras.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter
        Me.cmdConfigAtras.Location = New System.Drawing.Point(8, 5)
        Me.cmdConfigAtras.Name = "cmdConfigAtras"
        Me.cmdConfigAtras.Size = New System.Drawing.Size(57, 44)
        Me.cmdConfigAtras.TabIndex = 9
        '
        'NP_POS
        '
        Me.NP_POS.Controls.Add(Me.GridExportsGeneral)
        Me.NP_POS.Controls.Add(Me.LabelControl173)
        Me.NP_POS.Controls.Add(Me.cmdPOSAtras)
        Me.NP_POS.Name = "NP_POS"
        Me.NP_POS.Size = New System.Drawing.Size(1380, 755)
        '
        'GridExportsGeneral
        '
        Me.GridExportsGeneral.Location = New System.Drawing.Point(10, 294)
        Me.GridExportsGeneral.MainView = Me.GridView1
        Me.GridExportsGeneral.MenuManager = Me.ribbonControl1
        Me.GridExportsGeneral.Name = "GridExportsGeneral"
        Me.GridExportsGeneral.Size = New System.Drawing.Size(1051, 240)
        Me.GridExportsGeneral.TabIndex = 197
        Me.GridExportsGeneral.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridView1})
        '
        'GridView1
        '
        Me.GridView1.GridControl = Me.GridExportsGeneral
        Me.GridView1.Name = "GridView1"
        '
        'LabelControl173
        '
        Me.LabelControl173.Appearance.Font = New System.Drawing.Font("Tahoma", 20.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl173.Appearance.ForeColor = System.Drawing.Color.SteelBlue
        Me.LabelControl173.Appearance.Options.UseFont = True
        Me.LabelControl173.Appearance.Options.UseForeColor = True
        Me.LabelControl173.Location = New System.Drawing.Point(68, 12)
        Me.LabelControl173.Name = "LabelControl173"
        Me.LabelControl173.Size = New System.Drawing.Size(49, 33)
        Me.LabelControl173.TabIndex = 196
        Me.LabelControl173.Text = "POS"
        '
        'cmdPOSAtras
        '
        Me.cmdPOSAtras.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.cmdPOSAtras.ImageOptions.Image = CType(resources.GetObject("cmdPOSAtras.ImageOptions.Image"), System.Drawing.Image)
        Me.cmdPOSAtras.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter
        Me.cmdPOSAtras.Location = New System.Drawing.Point(10, 9)
        Me.cmdPOSAtras.Name = "cmdPOSAtras"
        Me.cmdPOSAtras.Size = New System.Drawing.Size(45, 41)
        Me.cmdPOSAtras.TabIndex = 169
        '
        'NP_GENERAL
        '
        Me.NP_GENERAL.Controls.Add(Me.btnGeneralAtras)
        Me.NP_GENERAL.Name = "NP_GENERAL"
        Me.NP_GENERAL.Size = New System.Drawing.Size(1380, 755)
        '
        'btnGeneralAtras
        '
        Me.btnGeneralAtras.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.btnGeneralAtras.ImageOptions.Image = CType(resources.GetObject("btnGeneralAtras.ImageOptions.Image"), System.Drawing.Image)
        Me.btnGeneralAtras.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter
        Me.btnGeneralAtras.Location = New System.Drawing.Point(11, 8)
        Me.btnGeneralAtras.Name = "btnGeneralAtras"
        Me.btnGeneralAtras.Size = New System.Drawing.Size(45, 41)
        Me.btnGeneralAtras.TabIndex = 197
        '
        'NP_Login
        '
        Me.NP_Login.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.NP_Login.Controls.Add(Me.PictureBox2)
        Me.NP_Login.Controls.Add(Me.SimpleButton2)
        Me.NP_Login.Controls.Add(Me.btnModoRemoto)
        Me.NP_Login.Controls.Add(Me.btnModoLocal)
        Me.NP_Login.Controls.Add(Me.NavFrame_Login)
        Me.NP_Login.Controls.Add(Me.RibbonStatusBar2)
        Me.NP_Login.Controls.Add(Me.LabelControl86)
        Me.NP_Login.Controls.Add(Me.LabelControl85)
        Me.NP_Login.Controls.Add(Me.btnConfigServer)
        Me.NP_Login.Controls.Add(Me.LabelControl135)
        Me.NP_Login.Controls.Add(Me.lbTituloSistema)
        Me.NP_Login.Controls.Add(Me.cmdAnioProceso)
        Me.NP_Login.Controls.Add(Me.LabelControl13)
        Me.NP_Login.Controls.Add(Me.cmdMesProceso)
        Me.NP_Login.Name = "NP_Login"
        Me.NP_Login.Size = New System.Drawing.Size(1380, 755)
        '
        'PictureBox2
        '
        Me.PictureBox2.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox2.Image = Global.Ares.My.Resources.Resources.logoag
        Me.PictureBox2.Location = New System.Drawing.Point(1195, 38)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(126, 119)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox2.TabIndex = 279
        Me.PictureBox2.TabStop = False
        '
        'SimpleButton2
        '
        Me.SimpleButton2.Location = New System.Drawing.Point(416, 44)
        Me.SimpleButton2.Name = "SimpleButton2"
        Me.SimpleButton2.Size = New System.Drawing.Size(115, 28)
        Me.SimpleButton2.TabIndex = 277
        Me.SimpleButton2.Text = "verificar backups"
        Me.SimpleButton2.Visible = False
        '
        'btnModoRemoto
        '
        Me.btnModoRemoto.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnModoRemoto.ImageOptions.Image = CType(resources.GetObject("btnModoRemoto.ImageOptions.Image"), System.Drawing.Image)
        Me.btnModoRemoto.Location = New System.Drawing.Point(24, 201)
        Me.btnModoRemoto.Name = "btnModoRemoto"
        Me.btnModoRemoto.Size = New System.Drawing.Size(122, 54)
        Me.btnModoRemoto.TabIndex = 275
        Me.btnModoRemoto.Text = "Modo Remoto"
        '
        'btnModoLocal
        '
        Me.btnModoLocal.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnModoLocal.ImageOptions.Image = CType(resources.GetObject("btnModoLocal.ImageOptions.Image"), System.Drawing.Image)
        Me.btnModoLocal.Location = New System.Drawing.Point(24, 134)
        Me.btnModoLocal.Name = "btnModoLocal"
        Me.btnModoLocal.Size = New System.Drawing.Size(122, 54)
        Me.btnModoLocal.TabIndex = 274
        Me.btnModoLocal.Text = "Modo Local"
        '
        'NavFrame_Login
        '
        Me.NavFrame_Login.Controls.Add(Me.NP_Modo_Local)
        Me.NavFrame_Login.Controls.Add(Me.NP_Modo_Vpn)
        Me.NavFrame_Login.Location = New System.Drawing.Point(178, 128)
        Me.NavFrame_Login.Name = "NavFrame_Login"
        Me.NavFrame_Login.Pages.AddRange(New DevExpress.XtraBars.Navigation.NavigationPageBase() {Me.NP_Modo_Local, Me.NP_Modo_Vpn})
        Me.NavFrame_Login.SelectedPage = Me.NP_Modo_Local
        Me.NavFrame_Login.Size = New System.Drawing.Size(720, 355)
        Me.NavFrame_Login.TabIndex = 273
        Me.NavFrame_Login.Text = "NavigationFrame2"
        Me.NavFrame_Login.TransitionAnimationProperties.FrameCount = 500
        Me.NavFrame_Login.TransitionAnimationProperties.FrameInterval = 5000
        '
        'NP_Modo_Local
        '
        Me.NP_Modo_Local.Controls.Add(Me.GroupControl4)
        Me.NP_Modo_Local.Name = "NP_Modo_Local"
        Me.NP_Modo_Local.Size = New System.Drawing.Size(720, 355)
        '
        'GroupControl4
        '
        Me.GroupControl4.Controls.Add(Me.btnRecargarEmpresasLocales)
        Me.GroupControl4.Controls.Add(Me.LabelControl160)
        Me.GroupControl4.Controls.Add(Me.txtPass)
        Me.GroupControl4.Controls.Add(Me.LabelControl2)
        Me.GroupControl4.Controls.Add(Me.txtUser)
        Me.GroupControl4.Controls.Add(Me.LabelControl1)
        Me.GroupControl4.Controls.Add(Me.cmdIngresar)
        Me.GroupControl4.Controls.Add(Me.cmbLoginEmpresa)
        Me.GroupControl4.Controls.Add(Me.imgLogoPrinc)
        Me.GroupControl4.Location = New System.Drawing.Point(10, 9)
        Me.GroupControl4.Name = "GroupControl4"
        Me.GroupControl4.Size = New System.Drawing.Size(702, 336)
        Me.GroupControl4.TabIndex = 269
        '
        'btnRecargarEmpresasLocales
        '
        Me.btnRecargarEmpresasLocales.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnRecargarEmpresasLocales.ImageOptions.Image = CType(resources.GetObject("btnRecargarEmpresasLocales.ImageOptions.Image"), System.Drawing.Image)
        Me.btnRecargarEmpresasLocales.Location = New System.Drawing.Point(587, 72)
        Me.btnRecargarEmpresasLocales.Name = "btnRecargarEmpresasLocales"
        Me.btnRecargarEmpresasLocales.Size = New System.Drawing.Size(40, 36)
        Me.btnRecargarEmpresasLocales.TabIndex = 1505
        '
        'LabelControl160
        '
        Me.LabelControl160.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl160.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.LabelControl160.Appearance.Options.UseFont = True
        Me.LabelControl160.Appearance.Options.UseForeColor = True
        Me.LabelControl160.Location = New System.Drawing.Point(161, 82)
        Me.LabelControl160.Name = "LabelControl160"
        Me.LabelControl160.Size = New System.Drawing.Size(55, 14)
        Me.LabelControl160.TabIndex = 12
        Me.LabelControl160.Text = "Empresa:"
        '
        'txtPass
        '
        Me.txtPass.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPass.ForeColor = System.Drawing.Color.Gray
        Me.txtPass.Location = New System.Drawing.Point(243, 171)
        Me.txtPass.Name = "txtPass"
        Me.txtPass.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtPass.Size = New System.Drawing.Size(248, 26)
        Me.txtPass.TabIndex = 2
        '
        'LabelControl2
        '
        Me.LabelControl2.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl2.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.LabelControl2.Appearance.Options.UseFont = True
        Me.LabelControl2.Appearance.Options.UseForeColor = True
        Me.LabelControl2.Location = New System.Drawing.Point(161, 171)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(74, 14)
        Me.LabelControl2.TabIndex = 4
        Me.LabelControl2.Text = "Contraseña:"
        '
        'txtUser
        '
        Me.txtUser.Location = New System.Drawing.Point(243, 123)
        Me.txtUser.MenuManager = Me.ribbonControl1
        Me.txtUser.Name = "txtUser"
        Me.txtUser.Properties.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtUser.Properties.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.txtUser.Properties.Appearance.Options.UseFont = True
        Me.txtUser.Properties.Appearance.Options.UseForeColor = True
        Me.txtUser.Size = New System.Drawing.Size(248, 26)
        Me.txtUser.TabIndex = 1
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl1.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Appearance.Options.UseForeColor = True
        Me.LabelControl1.Location = New System.Drawing.Point(161, 126)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(49, 14)
        Me.LabelControl1.TabIndex = 3
        Me.LabelControl1.Text = "Usuario:"
        '
        'cmdIngresar
        '
        Me.cmdIngresar.AllowHtmlDraw = DevExpress.Utils.DefaultBoolean.[True]
        Me.cmdIngresar.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.cmdIngresar.Appearance.BorderColor = System.Drawing.Color.Gray
        Me.cmdIngresar.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdIngresar.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.cmdIngresar.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal
        Me.cmdIngresar.Appearance.Options.UseBackColor = True
        Me.cmdIngresar.Appearance.Options.UseBorderColor = True
        Me.cmdIngresar.Appearance.Options.UseFont = True
        Me.cmdIngresar.Appearance.Options.UseForeColor = True
        Me.cmdIngresar.AppearanceHovered.BackColor = System.Drawing.Color.LightSkyBlue
        Me.cmdIngresar.AppearanceHovered.BorderColor = System.Drawing.Color.White
        Me.cmdIngresar.AppearanceHovered.Options.UseBackColor = True
        Me.cmdIngresar.AppearanceHovered.Options.UseBorderColor = True
        Me.cmdIngresar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cmdIngresar.ImageOptions.Image = CType(resources.GetObject("cmdIngresar.ImageOptions.Image"), System.Drawing.Image)
        Me.cmdIngresar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.cmdIngresar.Location = New System.Drawing.Point(347, 232)
        Me.cmdIngresar.Name = "cmdIngresar"
        Me.cmdIngresar.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.[False]
        Me.cmdIngresar.Size = New System.Drawing.Size(212, 62)
        Me.cmdIngresar.TabIndex = 3
        Me.cmdIngresar.Text = "Ingresar"
        '
        'cmbLoginEmpresa
        '
        Me.cmbLoginEmpresa.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbLoginEmpresa.ForeColor = System.Drawing.Color.DimGray
        Me.cmbLoginEmpresa.FormattingEnabled = True
        Me.cmbLoginEmpresa.Location = New System.Drawing.Point(243, 78)
        Me.cmbLoginEmpresa.Name = "cmbLoginEmpresa"
        Me.cmbLoginEmpresa.Size = New System.Drawing.Size(338, 27)
        Me.cmbLoginEmpresa.TabIndex = 0
        '
        'imgLogoPrinc
        '
        Me.imgLogoPrinc.BackColor = System.Drawing.Color.Transparent
        Me.imgLogoPrinc.Image = Global.Ares.My.Resources.Resources.logoag
        Me.imgLogoPrinc.Location = New System.Drawing.Point(8, 25)
        Me.imgLogoPrinc.Name = "imgLogoPrinc"
        Me.imgLogoPrinc.Size = New System.Drawing.Size(126, 119)
        Me.imgLogoPrinc.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.imgLogoPrinc.TabIndex = 5
        Me.imgLogoPrinc.TabStop = False
        '
        'NP_Modo_Vpn
        '
        Me.NP_Modo_Vpn.Controls.Add(Me.GroupControl8)
        Me.NP_Modo_Vpn.Name = "NP_Modo_Vpn"
        Me.NP_Modo_Vpn.Size = New System.Drawing.Size(720, 355)
        '
        'GroupControl8
        '
        Me.GroupControl8.Controls.Add(Me.btnLoginRecargarSucursales)
        Me.GroupControl8.Controls.Add(Me.LabelControl7)
        Me.GroupControl8.Controls.Add(Me.LabelControl4)
        Me.GroupControl8.Controls.Add(Me.PictureEdit2)
        Me.GroupControl8.Controls.Add(Me.txtLoginVpnPass)
        Me.GroupControl8.Controls.Add(Me.LabelControl5)
        Me.GroupControl8.Controls.Add(Me.txtLoginVpnUser)
        Me.GroupControl8.Controls.Add(Me.LabelControl6)
        Me.GroupControl8.Controls.Add(Me.btnLoginVpnIniciar)
        Me.GroupControl8.Controls.Add(Me.cmbLoginVpnSede)
        Me.GroupControl8.Controls.Add(Me.PictureBox1)
        Me.GroupControl8.Location = New System.Drawing.Point(9, 9)
        Me.GroupControl8.Name = "GroupControl8"
        Me.GroupControl8.Size = New System.Drawing.Size(702, 336)
        Me.GroupControl8.TabIndex = 270
        '
        'btnLoginRecargarSucursales
        '
        Me.btnLoginRecargarSucursales.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnLoginRecargarSucursales.ImageOptions.Image = CType(resources.GetObject("btnLoginRecargarSucursales.ImageOptions.Image"), System.Drawing.Image)
        Me.btnLoginRecargarSucursales.Location = New System.Drawing.Point(643, 86)
        Me.btnLoginRecargarSucursales.Name = "btnLoginRecargarSucursales"
        Me.btnLoginRecargarSucursales.Size = New System.Drawing.Size(40, 36)
        Me.btnLoginRecargarSucursales.TabIndex = 1504
        '
        'LabelControl7
        '
        Me.LabelControl7.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl7.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.LabelControl7.Appearance.Options.UseFont = True
        Me.LabelControl7.Appearance.Options.UseForeColor = True
        Me.LabelControl7.Location = New System.Drawing.Point(217, 44)
        Me.LabelControl7.Name = "LabelControl7"
        Me.LabelControl7.Size = New System.Drawing.Size(258, 23)
        Me.LabelControl7.TabIndex = 269
        Me.LabelControl7.Text = "Modo de Conexión Remoto"
        '
        'LabelControl4
        '
        Me.LabelControl4.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl4.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.LabelControl4.Appearance.Options.UseFont = True
        Me.LabelControl4.Appearance.Options.UseForeColor = True
        Me.LabelControl4.Location = New System.Drawing.Point(217, 96)
        Me.LabelControl4.Name = "LabelControl4"
        Me.LabelControl4.Size = New System.Drawing.Size(34, 14)
        Me.LabelControl4.TabIndex = 12
        Me.LabelControl4.Text = "Sede:"
        '
        'PictureEdit2
        '
        Me.PictureEdit2.EditValue = Global.Ares.My.Resources.Resources.btReportes
        Me.PictureEdit2.Location = New System.Drawing.Point(5, 224)
        Me.PictureEdit2.Name = "PictureEdit2"
        Me.PictureEdit2.Properties.ShowCameraMenuItem = DevExpress.XtraEditors.Controls.CameraMenuItemVisibility.[Auto]
        Me.PictureEdit2.Properties.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Zoom
        Me.PictureEdit2.Size = New System.Drawing.Size(129, 112)
        Me.PictureEdit2.TabIndex = 268
        '
        'txtLoginVpnPass
        '
        Me.txtLoginVpnPass.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtLoginVpnPass.ForeColor = System.Drawing.Color.Gray
        Me.txtLoginVpnPass.Location = New System.Drawing.Point(299, 185)
        Me.txtLoginVpnPass.Name = "txtLoginVpnPass"
        Me.txtLoginVpnPass.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtLoginVpnPass.Size = New System.Drawing.Size(248, 26)
        Me.txtLoginVpnPass.TabIndex = 1502
        '
        'LabelControl5
        '
        Me.LabelControl5.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl5.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.LabelControl5.Appearance.Options.UseFont = True
        Me.LabelControl5.Appearance.Options.UseForeColor = True
        Me.LabelControl5.Location = New System.Drawing.Point(217, 185)
        Me.LabelControl5.Name = "LabelControl5"
        Me.LabelControl5.Size = New System.Drawing.Size(74, 14)
        Me.LabelControl5.TabIndex = 4
        Me.LabelControl5.Text = "Contraseña:"
        '
        'txtLoginVpnUser
        '
        Me.txtLoginVpnUser.EnterMoveNextControl = True
        Me.txtLoginVpnUser.Location = New System.Drawing.Point(299, 137)
        Me.txtLoginVpnUser.MenuManager = Me.ribbonControl1
        Me.txtLoginVpnUser.Name = "txtLoginVpnUser"
        Me.txtLoginVpnUser.Properties.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtLoginVpnUser.Properties.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.txtLoginVpnUser.Properties.Appearance.Options.UseFont = True
        Me.txtLoginVpnUser.Properties.Appearance.Options.UseForeColor = True
        Me.txtLoginVpnUser.Size = New System.Drawing.Size(248, 26)
        Me.txtLoginVpnUser.TabIndex = 1501
        '
        'LabelControl6
        '
        Me.LabelControl6.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl6.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.LabelControl6.Appearance.Options.UseFont = True
        Me.LabelControl6.Appearance.Options.UseForeColor = True
        Me.LabelControl6.Location = New System.Drawing.Point(217, 140)
        Me.LabelControl6.Name = "LabelControl6"
        Me.LabelControl6.Size = New System.Drawing.Size(49, 14)
        Me.LabelControl6.TabIndex = 3
        Me.LabelControl6.Text = "Usuario:"
        '
        'btnLoginVpnIniciar
        '
        Me.btnLoginVpnIniciar.AllowHtmlDraw = DevExpress.Utils.DefaultBoolean.[True]
        Me.btnLoginVpnIniciar.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btnLoginVpnIniciar.Appearance.BorderColor = System.Drawing.Color.Gray
        Me.btnLoginVpnIniciar.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLoginVpnIniciar.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.btnLoginVpnIniciar.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal
        Me.btnLoginVpnIniciar.Appearance.Options.UseBackColor = True
        Me.btnLoginVpnIniciar.Appearance.Options.UseBorderColor = True
        Me.btnLoginVpnIniciar.Appearance.Options.UseFont = True
        Me.btnLoginVpnIniciar.Appearance.Options.UseForeColor = True
        Me.btnLoginVpnIniciar.AppearanceHovered.BackColor = System.Drawing.Color.LightSkyBlue
        Me.btnLoginVpnIniciar.AppearanceHovered.BorderColor = System.Drawing.Color.White
        Me.btnLoginVpnIniciar.AppearanceHovered.Options.UseBackColor = True
        Me.btnLoginVpnIniciar.AppearanceHovered.Options.UseBorderColor = True
        Me.btnLoginVpnIniciar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnLoginVpnIniciar.ImageOptions.Image = CType(resources.GetObject("btnLoginVpnIniciar.ImageOptions.Image"), System.Drawing.Image)
        Me.btnLoginVpnIniciar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnLoginVpnIniciar.Location = New System.Drawing.Point(403, 246)
        Me.btnLoginVpnIniciar.Name = "btnLoginVpnIniciar"
        Me.btnLoginVpnIniciar.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.[False]
        Me.btnLoginVpnIniciar.Size = New System.Drawing.Size(212, 62)
        Me.btnLoginVpnIniciar.TabIndex = 1503
        Me.btnLoginVpnIniciar.Text = "Ingresar"
        '
        'cmbLoginVpnSede
        '
        Me.cmbLoginVpnSede.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbLoginVpnSede.ForeColor = System.Drawing.Color.DimGray
        Me.cmbLoginVpnSede.FormattingEnabled = True
        Me.cmbLoginVpnSede.Location = New System.Drawing.Point(299, 92)
        Me.cmbLoginVpnSede.Name = "cmbLoginVpnSede"
        Me.cmbLoginVpnSede.Size = New System.Drawing.Size(338, 27)
        Me.cmbLoginVpnSede.TabIndex = 1500
        '
        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox1.Image = Global.Ares.My.Resources.Resources.logoMercadosEfectivos
        Me.PictureBox1.Location = New System.Drawing.Point(8, 25)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(126, 119)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox1.TabIndex = 5
        Me.PictureBox1.TabStop = False
        '
        'LabelControl86
        '
        Me.LabelControl86.Appearance.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl86.Appearance.ForeColor = System.Drawing.Color.DarkGray
        Me.LabelControl86.Appearance.Options.UseFont = True
        Me.LabelControl86.Appearance.Options.UseForeColor = True
        Me.LabelControl86.Location = New System.Drawing.Point(26, 94)
        Me.LabelControl86.Name = "LabelControl86"
        Me.LabelControl86.Size = New System.Drawing.Size(270, 15)
        Me.LabelControl86.TabIndex = 16
        Me.LabelControl86.Text = "Soporte: 5725-5092 / AlexisBurgosGtm@gmail.com"
        '
        'LabelControl85
        '
        Me.LabelControl85.Appearance.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl85.Appearance.ForeColor = System.Drawing.Color.CadetBlue
        Me.LabelControl85.Appearance.Options.UseFont = True
        Me.LabelControl85.Appearance.Options.UseForeColor = True
        Me.LabelControl85.Location = New System.Drawing.Point(26, 48)
        Me.LabelControl85.Name = "LabelControl85"
        Me.LabelControl85.Size = New System.Drawing.Size(220, 20)
        Me.LabelControl85.TabIndex = 15
        Me.LabelControl85.Text = "https://mercadosefectivos.com"
        '
        'btnConfigServer
        '
        Me.btnConfigServer.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnConfigServer.ImageOptions.Image = CType(resources.GetObject("btnConfigServer.ImageOptions.Image"), System.Drawing.Image)
        Me.btnConfigServer.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter
        Me.btnConfigServer.Location = New System.Drawing.Point(10, 441)
        Me.btnConfigServer.Name = "btnConfigServer"
        Me.btnConfigServer.Size = New System.Drawing.Size(38, 39)
        Me.btnConfigServer.TabIndex = 13
        '
        'LabelControl135
        '
        Me.LabelControl135.Appearance.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl135.Appearance.ForeColor = System.Drawing.Color.DarkGray
        Me.LabelControl135.Appearance.Options.UseFont = True
        Me.LabelControl135.Appearance.Options.UseForeColor = True
        Me.LabelControl135.Location = New System.Drawing.Point(26, 71)
        Me.LabelControl135.Name = "LabelControl135"
        Me.LabelControl135.Size = New System.Drawing.Size(113, 17)
        Me.LabelControl135.TabIndex = 10
        Me.LabelControl135.Text = "Guillermo Asencio"
        '
        'lbTituloSistema
        '
        Me.lbTituloSistema.Appearance.Font = New System.Drawing.Font("Segoe UI", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbTituloSistema.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.lbTituloSistema.Appearance.Options.UseFont = True
        Me.lbTituloSistema.Appearance.Options.UseForeColor = True
        Me.lbTituloSistema.Location = New System.Drawing.Point(21, 13)
        Me.lbTituloSistema.Name = "lbTituloSistema"
        Me.lbTituloSistema.Size = New System.Drawing.Size(345, 37)
        Me.lbTituloSistema.TabIndex = 9
        Me.lbTituloSistema.Text = "Oficina Mercados Efectivos"
        '
        'cmdAnioProceso
        '
        Me.cmdAnioProceso.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdAnioProceso.ForeColor = System.Drawing.Color.Black
        Me.cmdAnioProceso.FormattingEnabled = True
        Me.cmdAnioProceso.Items.AddRange(New Object() {"2016", "2017", "2018", "2019", "2020", "2021", "2022", "2023", "2024", "2025", "2026", "2027", "2028", "2029", "2030", "2031", "2032", "2033", "2034", "2035", "2036", "2037", "2038", "2039", "2040", "2041", "2042", "2043", "2044", "2045", "2046", "2047", "2048", "2049", "2050"})
        Me.cmdAnioProceso.Location = New System.Drawing.Point(546, 609)
        Me.cmdAnioProceso.Name = "cmdAnioProceso"
        Me.cmdAnioProceso.Size = New System.Drawing.Size(86, 24)
        Me.cmdAnioProceso.TabIndex = 8
        Me.cmdAnioProceso.Visible = False
        '
        'LabelControl13
        '
        Me.LabelControl13.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl13.Appearance.ForeColor = System.Drawing.Color.Black
        Me.LabelControl13.Appearance.Options.UseFont = True
        Me.LabelControl13.Appearance.Options.UseForeColor = True
        Me.LabelControl13.Location = New System.Drawing.Point(306, 612)
        Me.LabelControl13.Name = "LabelControl13"
        Me.LabelControl13.Size = New System.Drawing.Size(104, 16)
        Me.LabelControl13.TabIndex = 7
        Me.LabelControl13.Text = "Mes de Trabajo:"
        Me.LabelControl13.Visible = False
        '
        'cmdMesProceso
        '
        Me.cmdMesProceso.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdMesProceso.ForeColor = System.Drawing.Color.Black
        Me.cmdMesProceso.FormattingEnabled = True
        Me.cmdMesProceso.Location = New System.Drawing.Point(416, 609)
        Me.cmdMesProceso.Name = "cmdMesProceso"
        Me.cmdMesProceso.Size = New System.Drawing.Size(124, 24)
        Me.cmdMesProceso.TabIndex = 6
        Me.cmdMesProceso.Visible = False
        '
        'TblBindingSource1
        '
        Me.TblBindingSource1.DataMember = "tbl"
        Me.TblBindingSource1.DataSource = Me.VENTASDataSetBindingSource
        '
        'VENTASDataSetBindingSource
        '
        Me.VENTASDataSetBindingSource.DataSource = Me.VENTASDataSet
        Me.VENTASDataSetBindingSource.Position = 0
        '
        'VENTASDataSet
        '
        Me.VENTASDataSet.DataSetName = "VENTASDataSet"
        Me.VENTASDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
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
        'TblTempVentaBindingSource
        '
        Me.TblTempVentaBindingSource.DataMember = "tblTempVenta"
        Me.TblTempVentaBindingSource.DataSource = Me.VENTASDataSetBindingSource
        '
        'TblBindingSource
        '
        Me.TblBindingSource.DataMember = "tbl"
        Me.TblBindingSource.DataSource = Me.VENTASDataSetBindingSource
        '
        'NotifyIcon1
        '
        Me.NotifyIcon1.BalloonTipIcon = System.Windows.Forms.ToolTipIcon.Info
        Me.NotifyIcon1.Icon = CType(resources.GetObject("NotifyIcon1.Icon"), System.Drawing.Icon)
        Me.NotifyIcon1.Text = "Aviso"
        Me.NotifyIcon1.Visible = True
        '
        'BackgroundWorkerNotificacion
        '
        '
        'RadMenProveedores
        '
        Me.RadMenProveedores.AutoExpand = True
        Me.RadMenProveedores.Glyph = CType(resources.GetObject("RadMenProveedores.Glyph"), System.Drawing.Image)
        Me.RadMenProveedores.ItemAutoSize = DevExpress.XtraBars.Ribbon.RadialMenuItemAutoSize.Spring
        Me.RadMenProveedores.ItemLinks.Add(Me.cmdRadMenProveedoresInfo)
        Me.RadMenProveedores.ItemLinks.Add(Me.cmdRadMenProveedoresEditar)
        Me.RadMenProveedores.ItemLinks.Add(Me.cmdRadMenProveedoresCompras)
        Me.RadMenProveedores.ItemLinks.Add(Me.cmdRadMenProveedoresEliminar)
        Me.RadMenProveedores.Name = "RadMenProveedores"
        Me.RadMenProveedores.Ribbon = Me.ribbonControl1
        '
        'RadMenEmpresas
        '
        Me.RadMenEmpresas.AutoExpand = True
        Me.RadMenEmpresas.Glyph = CType(resources.GetObject("RadMenEmpresas.Glyph"), System.Drawing.Image)
        Me.RadMenEmpresas.ItemAutoSize = DevExpress.XtraBars.Ribbon.RadialMenuItemAutoSize.Spring
        Me.RadMenEmpresas.ItemLinks.Add(Me.cmdRadMenEditar)
        Me.RadMenEmpresas.ItemLinks.Add(Me.cmdRadMenEliminar)
        Me.RadMenEmpresas.Name = "RadMenEmpresas"
        Me.RadMenEmpresas.Ribbon = Me.ribbonControl1
        '
        'TimerRecordatorio
        '
        Me.TimerRecordatorio.Enabled = True
        Me.TimerRecordatorio.Interval = 40000
        '
        'BackstageViewButtonItem1
        '
        Me.BackstageViewButtonItem1.Caption = "Atras"
        Me.BackstageViewButtonItem1.ImageOptions.ItemNormal.Image = CType(resources.GetObject("BackstageViewButtonItem1.ImageOptions.ItemNormal.Image"), System.Drawing.Image)
        Me.BackstageViewButtonItem1.Name = "BackstageViewButtonItem1"
        '
        'PopupMenu1
        '
        Me.PopupMenu1.Name = "PopupMenu1"
        Me.PopupMenu1.Ribbon = Me.ribbonControl1
        '
        'PaneMain
        '
        Me.PaneMain.Controls.Add(Me.NavigationFrame1)
        Me.PaneMain.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PaneMain.Location = New System.Drawing.Point(0, 31)
        Me.PaneMain.Name = "PaneMain"
        Me.PaneMain.Size = New System.Drawing.Size(1384, 759)
        Me.PaneMain.TabIndex = 3
        '
        'DataSetInventarios1
        '
        Me.DataSetInventarios1.DataSetName = "DataSetInventarios"
        Me.DataSetInventarios1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'TimerSync
        '
        Me.TimerSync.Interval = 120000
        '
        'BackgroundWorkerSync
        '
        '
        'TimerHora
        '
        Me.TimerHora.Interval = 60000
        '
        'TimerBitacora
        '
        Me.TimerBitacora.Interval = 60000
        '
        'BackgroundWorkerBitacora
        '
        '
        'AccordionControlElement22
        '
        Me.AccordionControlElement22.ImageOptions.Image = CType(resources.GetObject("AccordionControlElement22.ImageOptions.Image"), System.Drawing.Image)
        Me.AccordionControlElement22.Name = "AccordionControlElement22"
        Me.AccordionControlElement22.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item
        Me.AccordionControlElement22.Tag = "MANTENIMIENTO_DB"
        Me.AccordionControlElement22.Text = "MANTENIMIENTO DB"
        '
        'AccordionControlElement23
        '
        Me.AccordionControlElement23.ImageOptions.Image = CType(resources.GetObject("AccordionControlElement23.ImageOptions.Image"), System.Drawing.Image)
        Me.AccordionControlElement23.Name = "AccordionControlElement23"
        Me.AccordionControlElement23.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item
        Me.AccordionControlElement23.Tag = "SUBIR_PRECIOS"
        Me.AccordionControlElement23.Text = "SUBIR PLANTILLA PROD"
        '
        'AccordionControlElement27
        '
        Me.AccordionControlElement27.ImageOptions.Image = CType(resources.GetObject("AccordionControlElement27.ImageOptions.Image"), System.Drawing.Image)
        Me.AccordionControlElement27.Name = "AccordionControlElement27"
        Me.AccordionControlElement27.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item
        Me.AccordionControlElement27.Tag = "CONFIG_HOST"
        Me.AccordionControlElement27.Text = "CONFIG HOST"
        '
        'Form1
        '
        Me.AllowFormGlass = DevExpress.Utils.DefaultBoolean.[True]
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1384, 790)
        Me.Controls.Add(Me.PaneMain)
        Me.Controls.Add(Me.ribbonControl1)
        Me.FormBorderEffect = DevExpress.XtraEditors.FormBorderEffect.Shadow
        Me.IconOptions.Icon = CType(resources.GetObject("Form1.IconOptions.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.Name = "Form1"
        Me.Ribbon = Me.ribbonControl1
        Me.RibbonVisibility = DevExpress.XtraBars.Ribbon.RibbonVisibility.Hidden
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.StatusBar = Me.RibbonStatusBar1
        CType(Me.ribbonControl1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.NavigationFrame1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.NavigationFrame1.ResumeLayout(False)
        Me.NP_Inicio.ResumeLayout(False)
        Me.NP_Inicio.PerformLayout()
        CType(Me.SplitContainerControl1.Panel1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainerControl1.Panel1.ResumeLayout(False)
        CType(Me.SplitContainerControl1.Panel2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainerControl1.Panel2.ResumeLayout(False)
        CType(Me.SplitContainerControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainerControl1.ResumeLayout(False)
        CType(Me.AccordionControlMenuGeneral, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.XtraTabControlTest, System.ComponentModel.ISupportInitialize).EndInit()
        Me.NP_Config.ResumeLayout(False)
        Me.NP_Config.PerformLayout()
        CType(Me.NavigationFrameConfig, System.ComponentModel.ISupportInitialize).EndInit()
        Me.NavigationFrameConfig.ResumeLayout(False)
        Me.NPConfig_Logo.ResumeLayout(False)
        CType(Me.imgLogo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.NP_GEN.ResumeLayout(False)
        Me.NP_GEN.PerformLayout()
        CType(Me.txtConfigVencimientoMeses.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtConfigPorcentajeTarjeta.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchConfigClaveVendedor.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchConfigFormatoCorte.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchConfigConCre.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchImprimirTicket.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchConfigVerificaExistencia.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchConfigModoPOS.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchConfigInternet.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.NPConfig_Permisos.ResumeLayout(False)
        Me.NPConfig_Permisos.PerformLayout()
        Me.XtraScrollableControl1.ResumeLayout(False)
        Me.XtraScrollableControl1.PerformLayout()
        CType(Me.SwitchPermisoN618.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN518.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN418.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoSup18.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoOp18.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN617.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN517.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN417.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoSup17.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoOp17.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN616.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN516.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN416.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoSup16.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoOp16.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN615.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN515.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN415.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoSup15.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoOp15.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN614.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoSup5.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN514.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoSup4.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN414.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoSup14.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoSup3.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoOp14.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoOp6.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoSup2.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN613.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoSup6.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN513.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoSup1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN413.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoSup13.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoOp5.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoOp13.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoOp7.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoOp4.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN612.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoSup7.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN611.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoOp3.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN610.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoOp2.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN61.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN69.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN68.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN62.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoOp8.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN63.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN64.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoSup8.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN67.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN65.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN66.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoOp9.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoOp1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN512.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoSup9.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN511.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN510.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoOp10.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN51.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoSup10.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN59.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN58.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoOp11.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN52.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoSup11.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN53.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN54.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoOp12.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN57.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoSup12.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN55.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN46.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN56.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN45.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN47.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN412.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN44.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN411.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN43.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN410.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN42.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN41.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN48.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN49.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.NPConfig_Notificaciones.ResumeLayout(False)
        Me.NPConfig_Notificaciones.PerformLayout()
        CType(Me.GroupControl3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl3.ResumeLayout(False)
        Me.GroupControl3.PerformLayout()
        CType(Me.txtConfigCredencialesTwilioNumber.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtConfigCredencialesTwilioId.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtConfigCredencialesTwilioToken.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        Me.GroupControl1.PerformLayout()
        CType(Me.txtConfigCredencialesGmail.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtConfigCredencialesGmailPass.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtConfigNotEmail3.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtConfigNotEmail2.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtConfigNotEmail1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchConfigNotSalInv.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchConfigNotIngInv.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchConfigNotVentas.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchConfigNotCompras.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchConfigNotProducto.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchConfigNotVentaSinExistencia.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchConfigNotLimiteCaja.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.NPConfig_Empresas.ResumeLayout(False)
        CType(Me.GridEmpresas, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TileViewEmpresas, System.ComponentModel.ISupportInitialize).EndInit()
        Me.NPConfig_Usuarios.ResumeLayout(False)
        Me.NPConfig_Usuarios.PerformLayout()
        CType(Me.GridUsuarios, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TileViewUsuarios, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl2.ResumeLayout(False)
        Me.GroupControl2.PerformLayout()
        CType(Me.txtUsuariosEmail.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtUsuariosUsuario.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.NP_CREDENCIALES.ResumeLayout(False)
        Me.NP_CREDENCIALES.PerformLayout()
        CType(Me.switchConfigPcConexionesRemotas.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl7, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl7.ResumeLayout(False)
        Me.GroupControl7.PerformLayout()
        Me.NavigationPage1.ResumeLayout(False)
        Me.NavigationPage1.PerformLayout()
        CType(Me.ToggleSwitch1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ToggleSwitch2.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TextEdit1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ToggleSwitch3.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ToggleSwitch4.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ToggleSwitch5.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.switchConfigClienteTipoCorteCaja.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.switchConfigClienteTipoCobro.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtConfigClienteUrl.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.switchConfigClienteRecordatorios.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.switchConfigClienteHora.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.switchConfigClienteModoPOS.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.NPConfig_experto.ResumeLayout(False)
        CType(Me.GroupControl5, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl5.ResumeLayout(False)
        Me.NPConfig_Permisos2.ResumeLayout(False)
        Me.NPConfig_Permisos2.PerformLayout()
        CType(Me.SwitchPermisoSup21.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoOp21.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN521.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN421.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN621.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoOp19.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoSup20.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoOp20.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN419.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoSup19.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN520.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN420.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN619.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN519.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchPermisoN620.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.NP_POS.ResumeLayout(False)
        Me.NP_POS.PerformLayout()
        CType(Me.GridExportsGeneral, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.NP_GENERAL.ResumeLayout(False)
        Me.NP_Login.ResumeLayout(False)
        Me.NP_Login.PerformLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.NavFrame_Login, System.ComponentModel.ISupportInitialize).EndInit()
        Me.NavFrame_Login.ResumeLayout(False)
        Me.NP_Modo_Local.ResumeLayout(False)
        CType(Me.GroupControl4, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl4.ResumeLayout(False)
        Me.GroupControl4.PerformLayout()
        CType(Me.txtUser.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgLogoPrinc, System.ComponentModel.ISupportInitialize).EndInit()
        Me.NP_Modo_Vpn.ResumeLayout(False)
        CType(Me.GroupControl8, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl8.ResumeLayout(False)
        Me.GroupControl8.PerformLayout()
        CType(Me.PictureEdit2.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtLoginVpnUser.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.VENTASDataSetBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.VENTASDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblProductosBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DSGeneral, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblTempVentaBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadMenProveedores, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadMenEmpresas, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PopupMenu1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PaneMain, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PaneMain.ResumeLayout(False)
        CType(Me.DataSetInventarios1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

#End Region

    Private WithEvents ribbonControl1 As DevExpress.XtraBars.Ribbon.RibbonControl
    Friend WithEvents DefaultLookAndFeel1 As DevExpress.LookAndFeel.DefaultLookAndFeel
    Friend WithEvents NavigationFrame1 As DevExpress.XtraBars.Navigation.NavigationFrame
    Friend WithEvents NP_Login As DevExpress.XtraBars.Navigation.NavigationPage
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmdIngresar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents txtPass As TextBox
    Friend WithEvents txtUser As DevExpress.XtraEditors.TextEdit
    Friend WithEvents NP_Inicio As DevExpress.XtraBars.Navigation.NavigationPage
    Friend WithEvents NP_Config As DevExpress.XtraBars.Navigation.NavigationPage
    Friend WithEvents cmdConfigAtras As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents TblBindingSource As BindingSource
    Friend WithEvents VENTASDataSetBindingSource As BindingSource
    Friend WithEvents VENTASDataSet As VENTASDataSet
    Friend WithEvents TblBindingSource1 As BindingSource
    Friend WithEvents imgLogoPrinc As PictureBox
    Friend WithEvents cmdAnioProceso As ComboBox
    Friend WithEvents LabelControl13 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmdMesProceso As ComboBox
    Friend WithEvents BarButtonItemProductosEditar As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarButtonItemProductosEliminar As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarButtonItemProductosDeshabilitar As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarButtonItemProductosVentas As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarButtonItemCompras As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarButtonItemProductosVerInfo As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents NotifyIcon1 As NotifyIcon
    Friend WithEvents LbMesProceso As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl59 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl60 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents BarButtonItemProductosKardex As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents lbTituloSistema As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl135 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents BackgroundWorkerNotificacion As System.ComponentModel.BackgroundWorker
    Friend WithEvents LabelControl160 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmbLoginEmpresa As ComboBox
    Friend WithEvents BackgroundWorkerCargar As System.ComponentModel.BackgroundWorker
    Friend WithEvents BarButtonItemClientesVerInfo As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarButtonItemClientesEditar As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarButtonItemClientesVentasMes As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarButtonItemClientesCalificar As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarButtonItemClientesEliminar As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarButtonItemVendedoresEditar As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarButtonItemHabilitar As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarButtonItemEliminar As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents cmdConfigEmpresas As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents cmdConfigNotificaciones As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents cmdConfigPermisos As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents cmdConfigGenerales As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents cmdConfigLogo As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents NPConfig_Logo As DevExpress.XtraBars.Navigation.NavigationPage
    Friend WithEvents imgLogo As DevExpress.XtraEditors.PictureEdit
    Friend WithEvents cmdConfigCargarLogo As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents NP_GEN As DevExpress.XtraBars.Navigation.NavigationPage
    Friend WithEvents LabelControl48 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents SwitchConfigVerificaExistencia As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents LabelControl47 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtConfigClaveVerificaExistencia As TextBox
    Friend WithEvents LabelControl51 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents SwitchConfigModoPOS As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents LabelControl67 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents SwitchConfigInternet As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents LabelControl68 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmdConfigVerPassAutoriza As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents cmdConfigGuardarClave As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents NPConfig_Permisos As DevExpress.XtraBars.Navigation.NavigationPage
    Friend WithEvents SwitchPermisoSup12 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoOp12 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents LabelControl33 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents SwitchPermisoSup11 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoOp11 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents LabelControl162 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents SwitchPermisoSup10 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoOp10 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents LabelControl149 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl61 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents SwitchPermisoSup9 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoOp1 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoOp9 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents LabelControl62 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl134 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl63 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents SwitchPermisoSup8 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents LabelControl64 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents SwitchPermisoOp8 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents LabelControl65 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl123 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl66 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents SwitchPermisoOp2 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoOp3 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoSup7 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoOp4 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoOp7 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoOp5 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents LabelControl117 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents SwitchPermisoSup1 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoSup6 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoSup2 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoOp6 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoSup3 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents LabelControl103 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents SwitchPermisoSup4 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents LabelControl102 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents SwitchPermisoSup5 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents LabelControl101 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents NPConfig_Notificaciones As DevExpress.XtraBars.Navigation.NavigationPage
    Friend WithEvents cmdConfigGuardarEmails As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl58 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtConfigNotEmail3 As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl55 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtConfigNotEmail2 As DevExpress.XtraEditors.TextEdit
    Friend WithEvents txtConfigNotEmail1 As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl53 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents SwitchConfigNotSalInv As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents LabelControl164 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents SwitchConfigNotIngInv As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents LabelControl163 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl44 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents SwitchConfigNotVentas As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents LabelControl39 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents SwitchConfigNotCompras As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents LabelControl40 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents SwitchConfigNotProducto As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents LabelControl41 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents SwitchConfigNotVentaSinExistencia As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents LabelControl42 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents SwitchConfigNotLimiteCaja As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents LabelControl43 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents NPConfig_Empresas As DevExpress.XtraBars.Navigation.NavigationPage
    Friend WithEvents GridEmpresas As DevExpress.XtraGrid.GridControl
    Friend WithEvents TileViewEmpresas As DevExpress.XtraGrid.Views.Tile.TileView
    Friend WithEvents BarButRadMenListadosImprimir As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarButRadMenListadosAnular As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarButRadMenListadosEditar As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarButRadMenListadosEliminar As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarButRadMenListadosMarcar As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents cmdConfigUsuarios As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents NPConfig_Usuarios As DevExpress.XtraBars.Navigation.NavigationPage
    Friend WithEvents GridUsuarios As DevExpress.XtraGrid.GridControl
    Friend WithEvents TileViewUsuarios As DevExpress.XtraGrid.Views.Tile.TileView
    Friend WithEvents Label1 As Label
    Friend WithEvents GroupControl2 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents LabelControl98 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmbUsuariosNivel As ComboBox
    Friend WithEvents LabelControl97 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtUsuariosEmail As DevExpress.XtraEditors.TextEdit
    Friend WithEvents cmdUsuariosGuardar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents txtUsuariosPass As TextBox
    Friend WithEvents LabelControl96 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl95 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtUsuariosUsuario As DevExpress.XtraEditors.TextEdit
    Private WithEvents NavigationFrameConfig As DevExpress.XtraBars.Navigation.NavigationFrame
    Friend WithEvents lbventasImprime As DevExpress.XtraEditors.LabelControl
    Friend WithEvents SwitchImprimirTicket As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents cmdRadMenProveedoresInfo As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarButtonItem2 As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents cmdRadMenProveedoresCompras As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents cmdRadMenProveedoresEliminar As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents RadMenProveedores As DevExpress.XtraBars.Ribbon.RadialMenu
    Friend WithEvents cmdRadMenProveedoresEditar As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents cmdRadMenEditar As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents cmdRadMenEliminar As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents RadMenEmpresas As DevExpress.XtraBars.Ribbon.RadialMenu
    Friend WithEvents SwitchPermisoN612 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoN611 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoN610 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoN61 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoN69 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoN68 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoN62 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoN63 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoN64 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoN67 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoN65 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoN66 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents LabelControl186 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents SwitchPermisoN512 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoN511 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoN510 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoN51 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoN59 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoN58 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoN52 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoN53 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoN54 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoN57 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoN55 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoN56 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents LabelControl185 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents SwitchPermisoN412 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoN411 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoN410 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoN41 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoN49 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoN48 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoN42 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoN43 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoN44 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoN47 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoN45 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoN46 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents LabelControl184 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents TimerRecordatorio As Timer
    Friend WithEvents BackgroundWorkerRecordatorios As System.ComponentModel.BackgroundWorker
    Friend WithEvents LabelControl193 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents SwitchConfigConCre As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents cmdRadMenMantenimientosEditar As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents cmdRadMenMantenimientosEliminar As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents cmdUsuariosVerPass As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl201 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents SwitchConfigFormatoCorte As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoN614 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoN514 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoN414 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoSup14 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoOp14 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents LabelControl210 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents SwitchPermisoN613 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoN513 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoN413 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoSup13 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoOp13 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents LabelControl209 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents XtraScrollableControl1 As DevExpress.XtraEditors.XtraScrollableControl
    Friend WithEvents LabelControl211 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents SwitchConfigClaveVendedor As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents BarButRadMenListadosEmail As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents NP_POS As DevExpress.XtraBars.Navigation.NavigationPage
    Friend WithEvents cmdPOSAtras As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents TblTempVentaBindingSource As BindingSource
    Friend WithEvents LabelControl173 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents BackstageViewButtonItem1 As DevExpress.XtraBars.Ribbon.BackstageViewButtonItem
    Friend WithEvents BarButtonItemProductosCambiar As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents TimerVoice As Timer
    Friend WithEvents NP_GENERAL As DevExpress.XtraBars.Navigation.NavigationPage
    Friend WithEvents btnGeneralAtras As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents PopupMenu1 As DevExpress.XtraBars.PopupMenu
    Friend WithEvents SkinRibbonGallery As DevExpress.XtraBars.SkinRibbonGalleryBarItem
    Friend WithEvents RibbonStatusBar1 As DevExpress.XtraBars.Ribbon.RibbonStatusBar
    Friend WithEvents BarButRadMenListadosObsMarca As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents PaneMain As DevExpress.XtraEditors.PanelControl
    Friend WithEvents TblProductosBindingSource As BindingSource
    Friend WithEvents DSGeneral As DSGeneral
    Friend WithEvents LabelControl69 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents NP_CREDENCIALES As DevExpress.XtraBars.Navigation.NavigationPage
    Friend WithEvents btnConfigGuardarTwilio As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnConfigGuardarGmail As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl19 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtConfigCredencialesTwilioToken As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl18 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtConfigCredencialesTwilioId As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl16 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtConfigCredencialesTwilioNumber As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl15 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtConfigCredencialesGmailPass As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtConfigCredencialesGmail As DevExpress.XtraEditors.TextEdit
    Friend WithEvents GroupControl3 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents btnConfigCredenciales As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents DataSetInventarios1 As DataSetInventarios
    Friend WithEvents TimerSync As Timer
    Friend WithEvents BackgroundWorkerSync As System.ComponentModel.BackgroundWorker
    Friend WithEvents LabelControl21 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl20 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtConfigPorcentajeTarjeta As DevExpress.XtraEditors.TextEdit
    Friend WithEvents btnConfigGuardarPorcentajeTarjeta As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnConfigVencimientoMeses As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl23 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtConfigVencimientoMeses As DevExpress.XtraEditors.TextEdit
    Friend WithEvents BgWorkerInicializar As System.ComponentModel.BackgroundWorker
    Friend WithEvents btnConfigExperto As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents NPConfig_experto As DevExpress.XtraBars.Navigation.NavigationPage
    Friend WithEvents btnConfigExperto_mayoreoc As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnConfigExperto_mayoreob As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnConfigExperto_mayoreoa As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents GroupControl5 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents btnGenerarPlantillaProductos As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnConfigServer As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents switchConfigClienteRecordatorios As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents LabelControl31 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents switchConfigClienteHora As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents LabelControl30 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl28 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents switchConfigClienteModoPOS As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents LabelControl29 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents btnConfigClienteUrlGuardar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents txtConfigClienteUrl As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl32 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents TimerHora As Timer
    Friend WithEvents SwitchPermisoN616 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoN516 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoN416 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoSup16 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoOp16 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents LabelControl50 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents SwitchPermisoN615 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoN515 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoN415 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoSup15 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoOp15 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents LabelControl49 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents NPConfig_Permisos2 As DevExpress.XtraBars.Navigation.NavigationPage
    Friend WithEvents LabelControl70 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl71 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents SwitchPermisoOp19 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoSup20 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoOp20 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoN419 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoSup19 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoN520 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoN420 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoN619 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoN519 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoN620 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents LabelControl72 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl73 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl74 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl75 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl76 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl77 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents btnConfigPermisosP2 As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents SwitchPermisoN618 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoN518 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoN418 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoSup18 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoOp18 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents LabelControl54 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents SwitchPermisoN617 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoN517 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoN417 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoSup17 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoOp17 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents LabelControl52 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents btnConfigPermisosp1 As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl78 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents SwitchPermisoSup21 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoOp21 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoN521 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoN421 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents SwitchPermisoN621 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents btnConfigGuardarEmpnitBodega As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents txtConfigEmpnitBodegaCentral As TextBox
    Friend WithEvents LabelControl80 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtConfigClaveVerificaOperador As TextBox
    Friend WithEvents LabelControl79 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmdConfigVerPassAutorizaOp As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnConfigGuardarClaveOp As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents GridExportsGeneral As DevExpress.XtraGrid.GridControl
    Friend WithEvents GridView1 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents LabelControl85 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl86 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents switchConfigClienteTipoCobro As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents LabelControl88 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmbConfigClienteCaja As ComboBox
    Friend WithEvents cmbConfigClienteSerieFac As ComboBox
    Friend WithEvents switchConfigClienteTipoCorteCaja As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents LabelControl92 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents btnConfigNuevaEmpresa As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents TimerBitacora As Timer
    Friend WithEvents BackgroundWorkerBitacora As System.ComponentModel.BackgroundWorker
    Friend WithEvents GroupControl4 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents SkinRibbonGalleryBarItem1 As DevExpress.XtraBars.SkinRibbonGalleryBarItem
    Friend WithEvents RibbonStatusBar2 As DevExpress.XtraBars.Ribbon.RibbonStatusBar
    Friend WithEvents GroupControl7 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents LabelControl109 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmbConfigClienteEnviaFel As ComboBox
    Friend WithEvents LabelControl110 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmbConfigClienteTipoTomarDatos As ComboBox
    Friend WithEvents LabelControl111 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmbConfigClienteTipoPrecio As ComboBox
    Friend WithEvents LabelControl112 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmbConfigClienteTipoProd As ComboBox
    Friend WithEvents LabelControl113 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmbConfigClienteSerieRecc As ComboBox
    Friend WithEvents LabelControl114 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl115 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmbConfigClienteSerieCot As ComboBox
    Friend WithEvents LabelControl116 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl118 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmbConfigClienteSerieTsSal As ComboBox
    Friend WithEvents cmbConfigClienteSerieCom As ComboBox
    Friend WithEvents LabelControl119 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl120 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmbConfigClienteSerieTsEnt As ComboBox
    Friend WithEvents cmbConfigClienteSerieDev As ComboBox
    Friend WithEvents LabelControl122 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl125 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmbConfigClienteSerieTbSal As ComboBox
    Friend WithEvents cmbConfigClienteSerieFacInginv As ComboBox
    Friend WithEvents LabelControl126 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl136 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmbConfigClienteSerieTbEnt As ComboBox
    Friend WithEvents cmbConfigClienteSerieSalinv As ComboBox
    Friend WithEvents LabelControl139 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents NavigationPage1 As DevExpress.XtraBars.Navigation.NavigationPage
    Friend WithEvents ToggleSwitch1 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents LabelControl38 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl87 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl94 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents LabelControl99 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents ComboBox2 As ComboBox
    Friend WithEvents ToggleSwitch2 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents LabelControl100 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents SimpleButton1 As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents TextEdit1 As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl104 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents ToggleSwitch3 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents LabelControl105 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents ToggleSwitch4 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents LabelControl106 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl107 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents ToggleSwitch5 As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents LabelControl108 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents XtraTabControlTest As DevExpress.XtraTab.XtraTabControl
    Friend WithEvents AccordionControlMenuGeneral As DevExpress.XtraBars.Navigation.AccordionControl
    Friend WithEvents AccordionControlElement1 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement5 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement6 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement8 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement9 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement45 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement16 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement12 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement13 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement14 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement15 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement48 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement2 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement17 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement18 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement19 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement20 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement21 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement24 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement25 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement41 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement42 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement43 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement36 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement3 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement31 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement44 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement32 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement33 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement34 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement35 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement37 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement46 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement4 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement38 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement39 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement40 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement47 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement49 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement50 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents SkinRibbonGalleryBarItem2 As DevExpress.XtraBars.SkinRibbonGalleryBarItem
    Friend WithEvents AccordionControlElement10 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement11 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement51 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement53 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement54 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents SplitContainerControl1 As DevExpress.XtraEditors.SplitContainerControl
    Friend WithEvents AccordionControlElement55 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement56 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement57 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement58 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement59 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement60 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement52 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement7 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement22 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement23 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents btnMenuPlantillaProductos As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement26 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement27 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement28 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents btnModoRemoto As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnModoLocal As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents NavFrame_Login As DevExpress.XtraBars.Navigation.NavigationFrame
    Friend WithEvents NP_Modo_Local As DevExpress.XtraBars.Navigation.NavigationPage
    Friend WithEvents NP_Modo_Vpn As DevExpress.XtraBars.Navigation.NavigationPage
    Friend WithEvents GroupControl8 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents LabelControl7 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl4 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents PictureEdit2 As DevExpress.XtraEditors.PictureEdit
    Friend WithEvents txtLoginVpnPass As TextBox
    Friend WithEvents LabelControl5 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtLoginVpnUser As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl6 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents btnLoginVpnIniciar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents cmbLoginVpnSede As ComboBox
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents AccordionControlElement30 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement29 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents btnLoginRecargarSucursales As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnRecargarEmpresasLocales As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents switchConfigPcConexionesRemotas As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents LabelControl8 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents SimpleButton2 As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnConfigProgramador As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents AccordionControlElement61 As DevExpress.XtraBars.Navigation.AccordionControlElement
    Friend WithEvents PictureBox2 As PictureBox
End Class

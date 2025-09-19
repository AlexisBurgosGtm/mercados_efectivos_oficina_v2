<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class viewPedidosPreventa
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(viewPedidosPreventa))
        Dim GridLevelNode1 As DevExpress.XtraGrid.GridLevelNode = New DevExpress.XtraGrid.GridLevelNode()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        Me.btnRecargar = New DevExpress.XtraEditors.SimpleButton()
        Me.GroupControl1 = New DevExpress.XtraEditors.GroupControl()
        Me.btnEmbarques = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl11 = New DevExpress.XtraEditors.LabelControl()
        Me.cmbPedPendientesStatus = New System.Windows.Forms.ComboBox()
        Me.btnTipoPrecio = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl()
        Me.gridPedidosPendientes = New DevExpress.XtraGrid.GridControl()
        Me.TblPedidosPendientesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DS_PEDIDOS_ONLINE = New Ares.DS_PEDIDOS_ONLINE()
        Me.GridViewPendientes = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.colEMBARQUE = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colVENDEDOR = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colFECHA2 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCODDOC2 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCORRELATIVO2 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colTIPO1 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCLIENTE1 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colMUNICIPIO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDIRECCION = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colIMPORTE1 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCONF = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colOBS = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.GridView1 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.TabPane1 = New DevExpress.XtraBars.Navigation.TabPane()
        Me.TabNavigationPage1 = New DevExpress.XtraBars.Navigation.TabNavigationPage()
        Me.GroupControl2 = New DevExpress.XtraEditors.GroupControl()
        Me.LabelControl18 = New DevExpress.XtraEditors.LabelControl()
        Me.btnGenerarLimpiarCache = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl16 = New DevExpress.XtraEditors.LabelControl()
        Me.txtFechaFacturas = New DevExpress.XtraEditors.DateEdit()
        Me.LabelControl15 = New DevExpress.XtraEditors.LabelControl()
        Me.cmbCoddocGenerar = New System.Windows.Forms.ComboBox()
        Me.btnCancelarGrid = New DevExpress.XtraEditors.SimpleButton()
        Me.btnGenerarPedidos = New DevExpress.XtraEditors.SimpleButton()
        Me.lbEmbarqueActual = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl14 = New DevExpress.XtraEditors.LabelControl()
        Me.btnCargarGrid = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl13 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl12 = New DevExpress.XtraEditors.LabelControl()
        Me.cmbVendedor = New System.Windows.Forms.ComboBox()
        Me.cmbEmbarque = New System.Windows.Forms.ComboBox()
        Me.GridPedidos = New DevExpress.XtraGrid.GridControl()
        Me.GridViewPedidos = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.colCODDOC = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCORRELATIVO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCLIENTE = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colIMPORTE = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colFECHA = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.GridView2 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.TabNavigationPage2 = New DevExpress.XtraBars.Navigation.TabNavigationPage()
        Me.TabNavigationPage3 = New DevExpress.XtraBars.Navigation.TabNavigationPage()
        Me.btnGetCenso = New DevExpress.XtraEditors.SimpleButton()
        Me.btnUploadProductosLocal = New DevExpress.XtraEditors.SimpleButton()
        Me.btnUploadEmbarques = New DevExpress.XtraEditors.SimpleButton()
        Me.btnUploadClientes = New DevExpress.XtraEditors.SimpleButton()
        Me.TabNavigationPage4 = New DevExpress.XtraBars.Navigation.TabNavigationPage()
        Me.GroupControl4 = New DevExpress.XtraEditors.GroupControl()
        Me.gridEmbarquesHost = New DevExpress.XtraGrid.GridControl()
        Me.GridViewEmbarquesHost = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.GroupControl3 = New DevExpress.XtraEditors.GroupControl()
        Me.gridEmbarquesLocales = New DevExpress.XtraGrid.GridControl()
        Me.TblEmbarquesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSet1 = New Ares.DataSet1()
        Me.GridViewEmbarquesLocales = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.colCODEMBARQUE = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDESCRIPCION = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCODREPARTIDOR = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colNOMEMPLEADO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colFECHA1 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.TabNavigationPage5 = New DevExpress.XtraBars.Navigation.TabNavigationPage()
        Me.LabelControl17 = New DevExpress.XtraEditors.LabelControl()
        Me.btnFacturadosCargarEmbarque = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl4 = New DevExpress.XtraEditors.LabelControl()
        Me.cmbFacturadosEmbarques = New System.Windows.Forms.ComboBox()
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl()
        Me.gridPedidosFacturados = New DevExpress.XtraGrid.GridControl()
        Me.GridViewPedidosFacturados = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.GridView4 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.TabNavigationPage6 = New DevExpress.XtraBars.Navigation.TabNavigationPage()
        Me.LabelControl20 = New DevExpress.XtraEditors.LabelControl()
        Me.btnUsuarioNuevo = New DevExpress.XtraEditors.SimpleButton()
        Me.cmbUsuarioTipoFiltro = New System.Windows.Forms.ComboBox()
        Me.GroupControl6 = New DevExpress.XtraEditors.GroupControl()
        Me.txtUsuarioCodigo = New System.Windows.Forms.ComboBox()
        Me.LabelControl21 = New DevExpress.XtraEditors.LabelControl()
        Me.btnUsuarioEliminar = New DevExpress.XtraEditors.SimpleButton()
        Me.cmbUsuarioTipo = New System.Windows.Forms.ComboBox()
        Me.txtUsuarioObjetivo = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl10 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl8 = New DevExpress.XtraEditors.LabelControl()
        Me.btnUsuarioGuardar = New DevExpress.XtraEditors.SimpleButton()
        Me.btnUsuarioActualizarCorrelativo = New DevExpress.XtraEditors.SimpleButton()
        Me.txtUsuarioTelefono = New DevExpress.XtraEditors.TextEdit()
        Me.txtUsuarioCorrelativo = New DevExpress.XtraEditors.TextEdit()
        Me.cmbUsuarioCoddoc = New System.Windows.Forms.ComboBox()
        Me.txtUsuarioClave = New DevExpress.XtraEditors.TextEdit()
        Me.txtUsuarioNombre = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl9 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl7 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl6 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl5 = New DevExpress.XtraEditors.LabelControl()
        Me.GroupControl5 = New DevExpress.XtraEditors.GroupControl()
        Me.GridUsuarios = New DevExpress.XtraGrid.GridControl()
        Me.TblUsuariosBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DS_Online = New Ares.DS_Online()
        Me.GridViewUsuarios = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.colID = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCODUSUARIO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colNOMBRE = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colPASS = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colTELEFONO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colTIPO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCODDOC1 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colLAT = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colLONG = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colHORAMIN = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCORRELATIVO1 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colOBJETIVOMES = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.TabNavigationPage7 = New DevExpress.XtraBars.Navigation.TabNavigationPage()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.GroupControl9 = New DevExpress.XtraEditors.GroupControl()
        Me.LabelControl24 = New DevExpress.XtraEditors.LabelControl()
        Me.lbOnlineProductos = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl26 = New DevExpress.XtraEditors.LabelControl()
        Me.lbOnlineClientes = New DevExpress.XtraEditors.LabelControl()
        Me.GroupControl8 = New DevExpress.XtraEditors.GroupControl()
        Me.LabelControl22 = New DevExpress.XtraEditors.LabelControl()
        Me.lbOnlineImporte = New DevExpress.XtraEditors.LabelControl()
        Me.GroupControl7 = New DevExpress.XtraEditors.GroupControl()
        Me.LabelControl19 = New DevExpress.XtraEditors.LabelControl()
        Me.lbOnlinePedidos = New DevExpress.XtraEditors.LabelControl()
        Me.SimpleButton1 = New DevExpress.XtraEditors.SimpleButton()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl1.SuspendLayout()
        CType(Me.gridPedidosPendientes, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblPedidosPendientesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DS_PEDIDOS_ONLINE, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridViewPendientes, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TabPane1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabPane1.SuspendLayout()
        Me.TabNavigationPage1.SuspendLayout()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl2.SuspendLayout()
        CType(Me.txtFechaFacturas.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtFechaFacturas.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridPedidos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridViewPedidos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabNavigationPage2.SuspendLayout()
        Me.TabNavigationPage3.SuspendLayout()
        Me.TabNavigationPage4.SuspendLayout()
        CType(Me.GroupControl4, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl4.SuspendLayout()
        CType(Me.gridEmbarquesHost, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridViewEmbarquesHost, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl3.SuspendLayout()
        CType(Me.gridEmbarquesLocales, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblEmbarquesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSet1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridViewEmbarquesLocales, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabNavigationPage5.SuspendLayout()
        CType(Me.gridPedidosFacturados, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridViewPedidosFacturados, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView4, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabNavigationPage6.SuspendLayout()
        CType(Me.GroupControl6, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl6.SuspendLayout()
        CType(Me.txtUsuarioObjetivo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtUsuarioTelefono.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtUsuarioCorrelativo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtUsuarioClave.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtUsuarioNombre.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl5, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl5.SuspendLayout()
        CType(Me.GridUsuarios, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblUsuariosBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DS_Online, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridViewUsuarios, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabNavigationPage7.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl9, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl9.SuspendLayout()
        CType(Me.GroupControl8, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl8.SuspendLayout()
        CType(Me.GroupControl7, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl7.SuspendLayout()
        Me.SuspendLayout()
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl1.Appearance.ForeColor = System.Drawing.Color.LightSeaGreen
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Appearance.Options.UseForeColor = True
        Me.LabelControl1.Location = New System.Drawing.Point(13, 15)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(156, 19)
        Me.LabelControl1.TabIndex = 27
        Me.LabelControl1.Text = "Gestión de Pedidos"
        '
        'btnRecargar
        '
        Me.btnRecargar.ImageOptions.Image = CType(resources.GetObject("btnRecargar.ImageOptions.Image"), System.Drawing.Image)
        Me.btnRecargar.Location = New System.Drawing.Point(313, 15)
        Me.btnRecargar.Name = "btnRecargar"
        Me.btnRecargar.Size = New System.Drawing.Size(109, 23)
        Me.btnRecargar.TabIndex = 28
        Me.btnRecargar.Text = "Recargar Info"
        '
        'GroupControl1
        '
        Me.GroupControl1.Controls.Add(Me.btnEmbarques)
        Me.GroupControl1.Controls.Add(Me.LabelControl11)
        Me.GroupControl1.Controls.Add(Me.cmbPedPendientesStatus)
        Me.GroupControl1.Controls.Add(Me.btnTipoPrecio)
        Me.GroupControl1.Controls.Add(Me.LabelControl2)
        Me.GroupControl1.Controls.Add(Me.gridPedidosPendientes)
        Me.GroupControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupControl1.Location = New System.Drawing.Point(0, 0)
        Me.GroupControl1.Name = "GroupControl1"
        Me.GroupControl1.Size = New System.Drawing.Size(1371, 599)
        Me.GroupControl1.TabIndex = 1
        '
        'btnEmbarques
        '
        Me.btnEmbarques.ImageOptions.Image = Global.Ares.My.Resources.Resources.bt21
        Me.btnEmbarques.Location = New System.Drawing.Point(1016, 25)
        Me.btnEmbarques.Name = "btnEmbarques"
        Me.btnEmbarques.Size = New System.Drawing.Size(154, 56)
        Me.btnEmbarques.TabIndex = 180
        Me.btnEmbarques.Text = "Nuevo Embarque"
        '
        'LabelControl11
        '
        Me.LabelControl11.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl11.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.LabelControl11.Appearance.Options.UseFont = True
        Me.LabelControl11.Appearance.Options.UseForeColor = True
        Me.LabelControl11.Location = New System.Drawing.Point(15, 55)
        Me.LabelControl11.Name = "LabelControl11"
        Me.LabelControl11.Size = New System.Drawing.Size(484, 16)
        Me.LabelControl11.TabIndex = 4
        Me.LabelControl11.Text = "* Para visualizar el pedido, selecciónelo y presione la letra P en su teclado."
        '
        'cmbPedPendientesStatus
        '
        Me.cmbPedPendientesStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbPedPendientesStatus.FormattingEnabled = True
        Me.cmbPedPendientesStatus.Items.AddRange(New Object() {"PENDIENTES", "ANULADAS"})
        Me.cmbPedPendientesStatus.Location = New System.Drawing.Point(573, 57)
        Me.cmbPedPendientesStatus.Name = "cmbPedPendientesStatus"
        Me.cmbPedPendientesStatus.Size = New System.Drawing.Size(168, 21)
        Me.cmbPedPendientesStatus.TabIndex = 3
        '
        'btnTipoPrecio
        '
        Me.btnTipoPrecio.ImageOptions.Image = CType(resources.GetObject("btnTipoPrecio.ImageOptions.Image"), System.Drawing.Image)
        Me.btnTipoPrecio.Location = New System.Drawing.Point(782, 50)
        Me.btnTipoPrecio.Name = "btnTipoPrecio"
        Me.btnTipoPrecio.Size = New System.Drawing.Size(129, 34)
        Me.btnTipoPrecio.TabIndex = 2
        Me.btnTipoPrecio.Text = "Ver Tipo Precios"
        '
        'LabelControl2
        '
        Me.LabelControl2.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl2.Appearance.Options.UseFont = True
        Me.LabelControl2.Location = New System.Drawing.Point(15, 28)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(760, 23)
        Me.LabelControl2.TabIndex = 1
        Me.LabelControl2.Text = "Pedidos Pendientes de Facturar  (Doble clic para asignar un picking o bloquear)"
        '
        'gridPedidosPendientes
        '
        Me.gridPedidosPendientes.DataSource = Me.TblPedidosPendientesBindingSource
        Me.gridPedidosPendientes.Location = New System.Drawing.Point(5, 84)
        Me.gridPedidosPendientes.MainView = Me.GridViewPendientes
        Me.gridPedidosPendientes.Name = "gridPedidosPendientes"
        Me.gridPedidosPendientes.Size = New System.Drawing.Size(1170, 448)
        Me.gridPedidosPendientes.TabIndex = 0
        Me.gridPedidosPendientes.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridViewPendientes, Me.GridView1})
        '
        'TblPedidosPendientesBindingSource
        '
        Me.TblPedidosPendientesBindingSource.DataMember = "tblPedidosPendientes"
        Me.TblPedidosPendientesBindingSource.DataSource = Me.DS_PEDIDOS_ONLINE
        '
        'DS_PEDIDOS_ONLINE
        '
        Me.DS_PEDIDOS_ONLINE.DataSetName = "DS_PEDIDOS_ONLINE"
        Me.DS_PEDIDOS_ONLINE.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'GridViewPendientes
        '
        Me.GridViewPendientes.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.colEMBARQUE, Me.colVENDEDOR, Me.colFECHA2, Me.colCODDOC2, Me.colCORRELATIVO2, Me.colTIPO1, Me.colCLIENTE1, Me.colMUNICIPIO, Me.colDIRECCION, Me.colIMPORTE1, Me.colCONF, Me.colOBS})
        Me.GridViewPendientes.GridControl = Me.gridPedidosPendientes
        Me.GridViewPendientes.GroupSummary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Count, "VENDEDOR", Nothing, ""), New DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "IMPORTE", Nothing, "")})
        Me.GridViewPendientes.Name = "GridViewPendientes"
        Me.GridViewPendientes.OptionsBehavior.Editable = False
        Me.GridViewPendientes.OptionsView.ShowAutoFilterRow = True
        Me.GridViewPendientes.OptionsView.ShowChildrenInGroupPanel = True
        '
        'colEMBARQUE
        '
        Me.colEMBARQUE.FieldName = "EMBARQUE"
        Me.colEMBARQUE.Name = "colEMBARQUE"
        Me.colEMBARQUE.Visible = True
        Me.colEMBARQUE.VisibleIndex = 0
        '
        'colVENDEDOR
        '
        Me.colVENDEDOR.FieldName = "VENDEDOR"
        Me.colVENDEDOR.Name = "colVENDEDOR"
        Me.colVENDEDOR.Visible = True
        Me.colVENDEDOR.VisibleIndex = 1
        '
        'colFECHA2
        '
        Me.colFECHA2.FieldName = "FECHA"
        Me.colFECHA2.Name = "colFECHA2"
        Me.colFECHA2.Visible = True
        Me.colFECHA2.VisibleIndex = 2
        '
        'colCODDOC2
        '
        Me.colCODDOC2.FieldName = "CODDOC"
        Me.colCODDOC2.Name = "colCODDOC2"
        Me.colCODDOC2.Visible = True
        Me.colCODDOC2.VisibleIndex = 3
        '
        'colCORRELATIVO2
        '
        Me.colCORRELATIVO2.FieldName = "CORRELATIVO"
        Me.colCORRELATIVO2.Name = "colCORRELATIVO2"
        Me.colCORRELATIVO2.Visible = True
        Me.colCORRELATIVO2.VisibleIndex = 4
        '
        'colTIPO1
        '
        Me.colTIPO1.FieldName = "TIPO"
        Me.colTIPO1.Name = "colTIPO1"
        Me.colTIPO1.Visible = True
        Me.colTIPO1.VisibleIndex = 5
        '
        'colCLIENTE1
        '
        Me.colCLIENTE1.FieldName = "CLIENTE"
        Me.colCLIENTE1.Name = "colCLIENTE1"
        Me.colCLIENTE1.Visible = True
        Me.colCLIENTE1.VisibleIndex = 6
        '
        'colMUNICIPIO
        '
        Me.colMUNICIPIO.FieldName = "MUNICIPIO"
        Me.colMUNICIPIO.Name = "colMUNICIPIO"
        Me.colMUNICIPIO.Visible = True
        Me.colMUNICIPIO.VisibleIndex = 7
        '
        'colDIRECCION
        '
        Me.colDIRECCION.FieldName = "DIRECCION"
        Me.colDIRECCION.Name = "colDIRECCION"
        Me.colDIRECCION.Visible = True
        Me.colDIRECCION.VisibleIndex = 8
        '
        'colIMPORTE1
        '
        Me.colIMPORTE1.FieldName = "IMPORTE"
        Me.colIMPORTE1.Name = "colIMPORTE1"
        Me.colIMPORTE1.Visible = True
        Me.colIMPORTE1.VisibleIndex = 9
        '
        'colCONF
        '
        Me.colCONF.FieldName = "CONF"
        Me.colCONF.Name = "colCONF"
        Me.colCONF.Visible = True
        Me.colCONF.VisibleIndex = 10
        '
        'colOBS
        '
        Me.colOBS.FieldName = "OBS"
        Me.colOBS.Name = "colOBS"
        Me.colOBS.Visible = True
        Me.colOBS.VisibleIndex = 11
        '
        'GridView1
        '
        Me.GridView1.GridControl = Me.gridPedidosPendientes
        Me.GridView1.Name = "GridView1"
        '
        'TabPane1
        '
        Me.TabPane1.AllowTransitionAnimation = DevExpress.Utils.DefaultBoolean.[True]
        Me.TabPane1.Controls.Add(Me.TabNavigationPage1)
        Me.TabPane1.Controls.Add(Me.TabNavigationPage2)
        Me.TabPane1.Controls.Add(Me.TabNavigationPage3)
        Me.TabPane1.Controls.Add(Me.TabNavigationPage4)
        Me.TabPane1.Controls.Add(Me.TabNavigationPage5)
        Me.TabPane1.Controls.Add(Me.TabNavigationPage6)
        Me.TabPane1.Controls.Add(Me.TabNavigationPage7)
        Me.TabPane1.Location = New System.Drawing.Point(13, 50)
        Me.TabPane1.Name = "TabPane1"
        Me.TabPane1.Pages.AddRange(New DevExpress.XtraBars.Navigation.NavigationPageBase() {Me.TabNavigationPage7, Me.TabNavigationPage1, Me.TabNavigationPage2, Me.TabNavigationPage3, Me.TabNavigationPage4, Me.TabNavigationPage5, Me.TabNavigationPage6})
        Me.TabPane1.RegularSize = New System.Drawing.Size(1371, 632)
        Me.TabPane1.SelectedPage = Me.TabNavigationPage7
        Me.TabPane1.Size = New System.Drawing.Size(1371, 632)
        Me.TabPane1.TabIndex = 24
        Me.TabPane1.Text = "TabPane1"
        Me.TabPane1.TransitionAnimationProperties.FrameCount = 500
        Me.TabPane1.TransitionAnimationProperties.FrameInterval = 5000
        '
        'TabNavigationPage1
        '
        Me.TabNavigationPage1.Caption = "Generar Pedidos"
        Me.TabNavigationPage1.Controls.Add(Me.GroupControl2)
        Me.TabNavigationPage1.Controls.Add(Me.GridPedidos)
        Me.TabNavigationPage1.Name = "TabNavigationPage1"
        Me.TabNavigationPage1.Size = New System.Drawing.Size(1371, 632)
        '
        'GroupControl2
        '
        Me.GroupControl2.Controls.Add(Me.LabelControl18)
        Me.GroupControl2.Controls.Add(Me.btnGenerarLimpiarCache)
        Me.GroupControl2.Controls.Add(Me.LabelControl16)
        Me.GroupControl2.Controls.Add(Me.txtFechaFacturas)
        Me.GroupControl2.Controls.Add(Me.LabelControl15)
        Me.GroupControl2.Controls.Add(Me.cmbCoddocGenerar)
        Me.GroupControl2.Controls.Add(Me.btnCancelarGrid)
        Me.GroupControl2.Controls.Add(Me.btnGenerarPedidos)
        Me.GroupControl2.Controls.Add(Me.lbEmbarqueActual)
        Me.GroupControl2.Controls.Add(Me.LabelControl14)
        Me.GroupControl2.Controls.Add(Me.btnCargarGrid)
        Me.GroupControl2.Controls.Add(Me.LabelControl13)
        Me.GroupControl2.Controls.Add(Me.LabelControl12)
        Me.GroupControl2.Controls.Add(Me.cmbVendedor)
        Me.GroupControl2.Controls.Add(Me.cmbEmbarque)
        Me.GroupControl2.Location = New System.Drawing.Point(6, 7)
        Me.GroupControl2.Name = "GroupControl2"
        Me.GroupControl2.Size = New System.Drawing.Size(1253, 149)
        Me.GroupControl2.TabIndex = 23
        Me.GroupControl2.Text = "Generación de Pedidos"
        '
        'LabelControl18
        '
        Me.LabelControl18.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl18.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.LabelControl18.Appearance.Options.UseFont = True
        Me.LabelControl18.Appearance.Options.UseForeColor = True
        Me.LabelControl18.Location = New System.Drawing.Point(1, 133)
        Me.LabelControl18.Name = "LabelControl18"
        Me.LabelControl18.Size = New System.Drawing.Size(263, 16)
        Me.LabelControl18.TabIndex = 30
        Me.LabelControl18.Text = "* Doble clic para generar un solo pedido."
        '
        'btnGenerarLimpiarCache
        '
        Me.btnGenerarLimpiarCache.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnGenerarLimpiarCache.ImageOptions.Image = CType(resources.GetObject("btnGenerarLimpiarCache.ImageOptions.Image"), System.Drawing.Image)
        Me.btnGenerarLimpiarCache.Location = New System.Drawing.Point(1113, 114)
        Me.btnGenerarLimpiarCache.Name = "btnGenerarLimpiarCache"
        Me.btnGenerarLimpiarCache.Size = New System.Drawing.Size(94, 23)
        Me.btnGenerarLimpiarCache.TabIndex = 29
        Me.btnGenerarLimpiarCache.Text = "Limpiar Caché"
        '
        'LabelControl16
        '
        Me.LabelControl16.Location = New System.Drawing.Point(428, 114)
        Me.LabelControl16.Name = "LabelControl16"
        Me.LabelControl16.Size = New System.Drawing.Size(78, 13)
        Me.LabelControl16.TabIndex = 28
        Me.LabelControl16.Text = "Fecha Facturas:"
        '
        'txtFechaFacturas
        '
        Me.txtFechaFacturas.EditValue = Nothing
        Me.txtFechaFacturas.Location = New System.Drawing.Point(517, 111)
        Me.txtFechaFacturas.Name = "txtFechaFacturas"
        Me.txtFechaFacturas.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.txtFechaFacturas.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.txtFechaFacturas.Size = New System.Drawing.Size(131, 20)
        Me.txtFechaFacturas.TabIndex = 27
        '
        'LabelControl15
        '
        Me.LabelControl15.Location = New System.Drawing.Point(428, 80)
        Me.LabelControl15.Name = "LabelControl15"
        Me.LabelControl15.Size = New System.Drawing.Size(83, 13)
        Me.LabelControl15.TabIndex = 26
        Me.LabelControl15.Text = "Generar Factura:"
        '
        'cmbCoddocGenerar
        '
        Me.cmbCoddocGenerar.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbCoddocGenerar.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbCoddocGenerar.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbCoddocGenerar.FormattingEnabled = True
        Me.cmbCoddocGenerar.Location = New System.Drawing.Point(517, 77)
        Me.cmbCoddocGenerar.Name = "cmbCoddocGenerar"
        Me.cmbCoddocGenerar.Size = New System.Drawing.Size(131, 21)
        Me.cmbCoddocGenerar.TabIndex = 25
        '
        'btnCancelarGrid
        '
        Me.btnCancelarGrid.ImageOptions.Image = CType(resources.GetObject("btnCancelarGrid.ImageOptions.Image"), System.Drawing.Image)
        Me.btnCancelarGrid.Location = New System.Drawing.Point(664, 88)
        Me.btnCancelarGrid.Name = "btnCancelarGrid"
        Me.btnCancelarGrid.Size = New System.Drawing.Size(81, 27)
        Me.btnCancelarGrid.TabIndex = 22
        Me.btnCancelarGrid.Text = "Cancelar"
        '
        'btnGenerarPedidos
        '
        Me.btnGenerarPedidos.ImageOptions.Image = CType(resources.GetObject("btnGenerarPedidos.ImageOptions.Image"), System.Drawing.Image)
        Me.btnGenerarPedidos.Location = New System.Drawing.Point(787, 40)
        Me.btnGenerarPedidos.Name = "btnGenerarPedidos"
        Me.btnGenerarPedidos.Size = New System.Drawing.Size(122, 75)
        Me.btnGenerarPedidos.TabIndex = 21
        Me.btnGenerarPedidos.Text = "Generar Pedidos " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Vendedor"
        '
        'lbEmbarqueActual
        '
        Me.lbEmbarqueActual.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbEmbarqueActual.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.lbEmbarqueActual.Appearance.Options.UseFont = True
        Me.lbEmbarqueActual.Appearance.Options.UseForeColor = True
        Me.lbEmbarqueActual.Location = New System.Drawing.Point(16, 95)
        Me.lbEmbarqueActual.Name = "lbEmbarqueActual"
        Me.lbEmbarqueActual.Size = New System.Drawing.Size(10, 14)
        Me.lbEmbarqueActual.TabIndex = 20
        Me.lbEmbarqueActual.Text = "--"
        '
        'LabelControl14
        '
        Me.LabelControl14.Location = New System.Drawing.Point(16, 77)
        Me.LabelControl14.Name = "LabelControl14"
        Me.LabelControl14.Size = New System.Drawing.Size(85, 13)
        Me.LabelControl14.TabIndex = 19
        Me.LabelControl14.Text = "Embarque Actual:"
        '
        'btnCargarGrid
        '
        Me.btnCargarGrid.ImageOptions.Image = CType(resources.GetObject("btnCargarGrid.ImageOptions.Image"), System.Drawing.Image)
        Me.btnCargarGrid.Location = New System.Drawing.Point(664, 40)
        Me.btnCargarGrid.Name = "btnCargarGrid"
        Me.btnCargarGrid.Size = New System.Drawing.Size(81, 37)
        Me.btnCargarGrid.TabIndex = 17
        Me.btnCargarGrid.Text = "Cargar"
        '
        'LabelControl13
        '
        Me.LabelControl13.Location = New System.Drawing.Point(372, 47)
        Me.LabelControl13.Name = "LabelControl13"
        Me.LabelControl13.Size = New System.Drawing.Size(50, 13)
        Me.LabelControl13.TabIndex = 16
        Me.LabelControl13.Text = "Vendedor:"
        '
        'LabelControl12
        '
        Me.LabelControl12.Location = New System.Drawing.Point(16, 25)
        Me.LabelControl12.Name = "LabelControl12"
        Me.LabelControl12.Size = New System.Drawing.Size(52, 13)
        Me.LabelControl12.TabIndex = 15
        Me.LabelControl12.Text = "Embarque:"
        '
        'cmbVendedor
        '
        Me.cmbVendedor.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbVendedor.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbVendedor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbVendedor.FormattingEnabled = True
        Me.cmbVendedor.Location = New System.Drawing.Point(428, 44)
        Me.cmbVendedor.Name = "cmbVendedor"
        Me.cmbVendedor.Size = New System.Drawing.Size(220, 21)
        Me.cmbVendedor.TabIndex = 14
        '
        'cmbEmbarque
        '
        Me.cmbEmbarque.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbEmbarque.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbEmbarque.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbEmbarque.FormattingEnabled = True
        Me.cmbEmbarque.Location = New System.Drawing.Point(16, 43)
        Me.cmbEmbarque.Name = "cmbEmbarque"
        Me.cmbEmbarque.Size = New System.Drawing.Size(333, 21)
        Me.cmbEmbarque.TabIndex = 13
        '
        'GridPedidos
        '
        Me.GridPedidos.Font = New System.Drawing.Font("Tahoma", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GridPedidos.Location = New System.Drawing.Point(6, 158)
        Me.GridPedidos.MainView = Me.GridViewPedidos
        Me.GridPedidos.Name = "GridPedidos"
        Me.GridPedidos.Size = New System.Drawing.Size(1253, 396)
        Me.GridPedidos.TabIndex = 22
        Me.GridPedidos.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridViewPedidos, Me.GridView2})
        '
        'GridViewPedidos
        '
        Me.GridViewPedidos.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.colCODDOC, Me.colCORRELATIVO, Me.colCLIENTE, Me.colIMPORTE, Me.colFECHA})
        Me.GridViewPedidos.GridControl = Me.GridPedidos
        Me.GridViewPedidos.GroupSummary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "IMPORTE", Nothing, "(IMPORTE: SUM={0:0.##})"), New DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Count, "CODDOC", Nothing, "(CODDOC: Count={0})")})
        Me.GridViewPedidos.Name = "GridViewPedidos"
        Me.GridViewPedidos.OptionsBehavior.Editable = False
        Me.GridViewPedidos.OptionsView.ShowFooter = True
        Me.GridViewPedidos.SortInfo.AddRange(New DevExpress.XtraGrid.Columns.GridColumnSortInfo() {New DevExpress.XtraGrid.Columns.GridColumnSortInfo(Me.colCORRELATIVO, DevExpress.Data.ColumnSortOrder.Ascending)})
        '
        'colCODDOC
        '
        Me.colCODDOC.FieldName = "CODDOC"
        Me.colCODDOC.Name = "colCODDOC"
        Me.colCODDOC.Summary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Count, "CODDOC", "{0}")})
        Me.colCODDOC.Visible = True
        Me.colCODDOC.VisibleIndex = 0
        Me.colCODDOC.Width = 72
        '
        'colCORRELATIVO
        '
        Me.colCORRELATIVO.FieldName = "CORRELATIVO"
        Me.colCORRELATIVO.Name = "colCORRELATIVO"
        Me.colCORRELATIVO.Visible = True
        Me.colCORRELATIVO.VisibleIndex = 1
        Me.colCORRELATIVO.Width = 87
        '
        'colCLIENTE
        '
        Me.colCLIENTE.FieldName = "CLIENTE"
        Me.colCLIENTE.Name = "colCLIENTE"
        Me.colCLIENTE.Visible = True
        Me.colCLIENTE.VisibleIndex = 2
        Me.colCLIENTE.Width = 432
        '
        'colIMPORTE
        '
        Me.colIMPORTE.FieldName = "IMPORTE"
        Me.colIMPORTE.Name = "colIMPORTE"
        Me.colIMPORTE.Summary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "IMPORTE", "SUM={0:0.##}")})
        Me.colIMPORTE.Visible = True
        Me.colIMPORTE.VisibleIndex = 3
        Me.colIMPORTE.Width = 146
        '
        'colFECHA
        '
        Me.colFECHA.FieldName = "FECHA"
        Me.colFECHA.Name = "colFECHA"
        Me.colFECHA.Visible = True
        Me.colFECHA.VisibleIndex = 4
        Me.colFECHA.Width = 135
        '
        'GridView2
        '
        Me.GridView2.GridControl = Me.GridPedidos
        Me.GridView2.Name = "GridView2"
        '
        'TabNavigationPage2
        '
        Me.TabNavigationPage2.Caption = "Pedidos Pendientes Facturar"
        Me.TabNavigationPage2.Controls.Add(Me.GroupControl1)
        Me.TabNavigationPage2.Name = "TabNavigationPage2"
        Me.TabNavigationPage2.Size = New System.Drawing.Size(1371, 599)
        '
        'TabNavigationPage3
        '
        Me.TabNavigationPage3.Caption = "Subida de Datos"
        Me.TabNavigationPage3.Controls.Add(Me.btnGetCenso)
        Me.TabNavigationPage3.Controls.Add(Me.btnUploadProductosLocal)
        Me.TabNavigationPage3.Controls.Add(Me.btnUploadEmbarques)
        Me.TabNavigationPage3.Controls.Add(Me.btnUploadClientes)
        Me.TabNavigationPage3.Name = "TabNavigationPage3"
        Me.TabNavigationPage3.Size = New System.Drawing.Size(1371, 632)
        '
        'btnGetCenso
        '
        Me.btnGetCenso.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnGetCenso.ImageOptions.Image = CType(resources.GetObject("btnGetCenso.ImageOptions.Image"), System.Drawing.Image)
        Me.btnGetCenso.Location = New System.Drawing.Point(368, 66)
        Me.btnGetCenso.Name = "btnGetCenso"
        Me.btnGetCenso.Size = New System.Drawing.Size(179, 66)
        Me.btnGetCenso.TabIndex = 13
        Me.btnGetCenso.Text = "Censo Clientes"
        '
        'btnUploadProductosLocal
        '
        Me.btnUploadProductosLocal.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnUploadProductosLocal.ImageOptions.Image = CType(resources.GetObject("btnUploadProductosLocal.ImageOptions.Image"), System.Drawing.Image)
        Me.btnUploadProductosLocal.Location = New System.Drawing.Point(25, 66)
        Me.btnUploadProductosLocal.Name = "btnUploadProductosLocal"
        Me.btnUploadProductosLocal.Size = New System.Drawing.Size(179, 66)
        Me.btnUploadProductosLocal.TabIndex = 12
        Me.btnUploadProductosLocal.Text = "Subir Productos"
        '
        'btnUploadEmbarques
        '
        Me.btnUploadEmbarques.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnUploadEmbarques.ImageOptions.Image = CType(resources.GetObject("btnUploadEmbarques.ImageOptions.Image"), System.Drawing.Image)
        Me.btnUploadEmbarques.Location = New System.Drawing.Point(25, 282)
        Me.btnUploadEmbarques.Name = "btnUploadEmbarques"
        Me.btnUploadEmbarques.Size = New System.Drawing.Size(179, 66)
        Me.btnUploadEmbarques.TabIndex = 11
        Me.btnUploadEmbarques.Text = "Subir Embarques"
        '
        'btnUploadClientes
        '
        Me.btnUploadClientes.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnUploadClientes.ImageOptions.Image = CType(resources.GetObject("btnUploadClientes.ImageOptions.Image"), System.Drawing.Image)
        Me.btnUploadClientes.Location = New System.Drawing.Point(25, 177)
        Me.btnUploadClientes.Name = "btnUploadClientes"
        Me.btnUploadClientes.Size = New System.Drawing.Size(179, 66)
        Me.btnUploadClientes.TabIndex = 10
        Me.btnUploadClientes.Text = "Subir Clientes"
        '
        'TabNavigationPage4
        '
        Me.TabNavigationPage4.Caption = "Gestion de Reparto Online"
        Me.TabNavigationPage4.Controls.Add(Me.GroupControl4)
        Me.TabNavigationPage4.Controls.Add(Me.GroupControl3)
        Me.TabNavigationPage4.Name = "TabNavigationPage4"
        Me.TabNavigationPage4.Size = New System.Drawing.Size(1371, 599)
        '
        'GroupControl4
        '
        Me.GroupControl4.Controls.Add(Me.gridEmbarquesHost)
        Me.GroupControl4.Location = New System.Drawing.Point(508, 13)
        Me.GroupControl4.Name = "GroupControl4"
        Me.GroupControl4.Size = New System.Drawing.Size(558, 532)
        Me.GroupControl4.TabIndex = 1
        Me.GroupControl4.Text = "Embarques Online para Repartidor / Doble Clic Para Eliminar "
        '
        'gridEmbarquesHost
        '
        Me.gridEmbarquesHost.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gridEmbarquesHost.Location = New System.Drawing.Point(2, 23)
        Me.gridEmbarquesHost.MainView = Me.GridViewEmbarquesHost
        Me.gridEmbarquesHost.Name = "gridEmbarquesHost"
        Me.gridEmbarquesHost.Size = New System.Drawing.Size(554, 507)
        Me.gridEmbarquesHost.TabIndex = 0
        Me.gridEmbarquesHost.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridViewEmbarquesHost})
        '
        'GridViewEmbarquesHost
        '
        Me.GridViewEmbarquesHost.GridControl = Me.gridEmbarquesHost
        Me.GridViewEmbarquesHost.Name = "GridViewEmbarquesHost"
        Me.GridViewEmbarquesHost.OptionsBehavior.Editable = False
        Me.GridViewEmbarquesHost.OptionsView.ShowGroupPanel = False
        '
        'GroupControl3
        '
        Me.GroupControl3.Controls.Add(Me.gridEmbarquesLocales)
        Me.GroupControl3.Location = New System.Drawing.Point(11, 13)
        Me.GroupControl3.Name = "GroupControl3"
        Me.GroupControl3.Size = New System.Drawing.Size(491, 532)
        Me.GroupControl3.TabIndex = 0
        Me.GroupControl3.Text = "Embarques Pendientes en Oficina / Doble clic para Subir"
        '
        'gridEmbarquesLocales
        '
        Me.gridEmbarquesLocales.DataSource = Me.TblEmbarquesBindingSource
        Me.gridEmbarquesLocales.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gridEmbarquesLocales.Location = New System.Drawing.Point(2, 23)
        Me.gridEmbarquesLocales.MainView = Me.GridViewEmbarquesLocales
        Me.gridEmbarquesLocales.Name = "gridEmbarquesLocales"
        Me.gridEmbarquesLocales.Size = New System.Drawing.Size(487, 507)
        Me.gridEmbarquesLocales.TabIndex = 0
        Me.gridEmbarquesLocales.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridViewEmbarquesLocales})
        '
        'TblEmbarquesBindingSource
        '
        Me.TblEmbarquesBindingSource.DataMember = "tblEmbarques"
        Me.TblEmbarquesBindingSource.DataSource = Me.DataSet1
        '
        'DataSet1
        '
        Me.DataSet1.DataSetName = "DataSet1"
        Me.DataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'GridViewEmbarquesLocales
        '
        Me.GridViewEmbarquesLocales.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.colCODEMBARQUE, Me.colDESCRIPCION, Me.colCODREPARTIDOR, Me.colNOMEMPLEADO, Me.colFECHA1})
        Me.GridViewEmbarquesLocales.GridControl = Me.gridEmbarquesLocales
        Me.GridViewEmbarquesLocales.Name = "GridViewEmbarquesLocales"
        Me.GridViewEmbarquesLocales.OptionsBehavior.Editable = False
        Me.GridViewEmbarquesLocales.OptionsView.ShowAutoFilterRow = True
        '
        'colCODEMBARQUE
        '
        Me.colCODEMBARQUE.FieldName = "CODEMBARQUE"
        Me.colCODEMBARQUE.Name = "colCODEMBARQUE"
        Me.colCODEMBARQUE.Visible = True
        Me.colCODEMBARQUE.VisibleIndex = 0
        Me.colCODEMBARQUE.Width = 184
        '
        'colDESCRIPCION
        '
        Me.colDESCRIPCION.FieldName = "DESCRIPCION"
        Me.colDESCRIPCION.Name = "colDESCRIPCION"
        '
        'colCODREPARTIDOR
        '
        Me.colCODREPARTIDOR.FieldName = "CODREPARTIDOR"
        Me.colCODREPARTIDOR.Name = "colCODREPARTIDOR"
        '
        'colNOMEMPLEADO
        '
        Me.colNOMEMPLEADO.FieldName = "NOMEMPLEADO"
        Me.colNOMEMPLEADO.Name = "colNOMEMPLEADO"
        Me.colNOMEMPLEADO.Visible = True
        Me.colNOMEMPLEADO.VisibleIndex = 2
        Me.colNOMEMPLEADO.Width = 103
        '
        'colFECHA1
        '
        Me.colFECHA1.FieldName = "FECHA"
        Me.colFECHA1.Name = "colFECHA1"
        Me.colFECHA1.Visible = True
        Me.colFECHA1.VisibleIndex = 1
        Me.colFECHA1.Width = 103
        '
        'TabNavigationPage5
        '
        Me.TabNavigationPage5.Caption = "Pedidos Descargados y Facturados"
        Me.TabNavigationPage5.Controls.Add(Me.LabelControl17)
        Me.TabNavigationPage5.Controls.Add(Me.btnFacturadosCargarEmbarque)
        Me.TabNavigationPage5.Controls.Add(Me.LabelControl4)
        Me.TabNavigationPage5.Controls.Add(Me.cmbFacturadosEmbarques)
        Me.TabNavigationPage5.Controls.Add(Me.LabelControl3)
        Me.TabNavigationPage5.Controls.Add(Me.gridPedidosFacturados)
        Me.TabNavigationPage5.Name = "TabNavigationPage5"
        Me.TabNavigationPage5.Size = New System.Drawing.Size(1371, 599)
        '
        'LabelControl17
        '
        Me.LabelControl17.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl17.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.LabelControl17.Appearance.Options.UseFont = True
        Me.LabelControl17.Appearance.Options.UseForeColor = True
        Me.LabelControl17.Location = New System.Drawing.Point(6, 103)
        Me.LabelControl17.Name = "LabelControl17"
        Me.LabelControl17.Size = New System.Drawing.Size(484, 16)
        Me.LabelControl17.TabIndex = 19
        Me.LabelControl17.Text = "* Para visualizar el pedido, selecciónelo y presione la letra P en su teclado."
        '
        'btnFacturadosCargarEmbarque
        '
        Me.btnFacturadosCargarEmbarque.ImageOptions.Image = CType(resources.GetObject("btnFacturadosCargarEmbarque.ImageOptions.Image"), System.Drawing.Image)
        Me.btnFacturadosCargarEmbarque.Location = New System.Drawing.Point(488, 53)
        Me.btnFacturadosCargarEmbarque.Name = "btnFacturadosCargarEmbarque"
        Me.btnFacturadosCargarEmbarque.Size = New System.Drawing.Size(109, 40)
        Me.btnFacturadosCargarEmbarque.TabIndex = 18
        Me.btnFacturadosCargarEmbarque.Text = "Cargar"
        '
        'LabelControl4
        '
        Me.LabelControl4.Location = New System.Drawing.Point(18, 44)
        Me.LabelControl4.Name = "LabelControl4"
        Me.LabelControl4.Size = New System.Drawing.Size(228, 13)
        Me.LabelControl4.TabIndex = 17
        Me.LabelControl4.Text = "Embarques activos (puede escribir uno antiguo)"
        '
        'cmbFacturadosEmbarques
        '
        Me.cmbFacturadosEmbarques.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbFacturadosEmbarques.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbFacturadosEmbarques.FormattingEnabled = True
        Me.cmbFacturadosEmbarques.Location = New System.Drawing.Point(18, 63)
        Me.cmbFacturadosEmbarques.Name = "cmbFacturadosEmbarques"
        Me.cmbFacturadosEmbarques.Size = New System.Drawing.Size(449, 21)
        Me.cmbFacturadosEmbarques.TabIndex = 16
        '
        'LabelControl3
        '
        Me.LabelControl3.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl3.Appearance.Options.UseFont = True
        Me.LabelControl3.Location = New System.Drawing.Point(6, 14)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(813, 23)
        Me.LabelControl3.TabIndex = 3
        Me.LabelControl3.Text = "Vuelva a Facturar un pedido facturado previamente (Doble click para volver a carg" &
    "ar)"
        '
        'gridPedidosFacturados
        '
        GridLevelNode1.RelationName = "Level1"
        Me.gridPedidosFacturados.LevelTree.Nodes.AddRange(New DevExpress.XtraGrid.GridLevelNode() {GridLevelNode1})
        Me.gridPedidosFacturados.Location = New System.Drawing.Point(6, 120)
        Me.gridPedidosFacturados.MainView = Me.GridViewPedidosFacturados
        Me.gridPedidosFacturados.Name = "gridPedidosFacturados"
        Me.gridPedidosFacturados.Size = New System.Drawing.Size(1146, 416)
        Me.gridPedidosFacturados.TabIndex = 2
        Me.gridPedidosFacturados.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridViewPedidosFacturados, Me.GridView4})
        '
        'GridViewPedidosFacturados
        '
        Me.GridViewPedidosFacturados.GridControl = Me.gridPedidosFacturados
        Me.GridViewPedidosFacturados.GroupSummary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Count, "VENDEDOR", Nothing, ""), New DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "IMPORTE", Nothing, "")})
        Me.GridViewPedidosFacturados.Name = "GridViewPedidosFacturados"
        Me.GridViewPedidosFacturados.OptionsBehavior.Editable = False
        Me.GridViewPedidosFacturados.OptionsView.ShowAutoFilterRow = True
        '
        'GridView4
        '
        Me.GridView4.GridControl = Me.gridPedidosFacturados
        Me.GridView4.Name = "GridView4"
        '
        'TabNavigationPage6
        '
        Me.TabNavigationPage6.Caption = "Usuarios"
        Me.TabNavigationPage6.Controls.Add(Me.LabelControl20)
        Me.TabNavigationPage6.Controls.Add(Me.btnUsuarioNuevo)
        Me.TabNavigationPage6.Controls.Add(Me.cmbUsuarioTipoFiltro)
        Me.TabNavigationPage6.Controls.Add(Me.GroupControl6)
        Me.TabNavigationPage6.Controls.Add(Me.GroupControl5)
        Me.TabNavigationPage6.Name = "TabNavigationPage6"
        Me.TabNavigationPage6.Size = New System.Drawing.Size(1347, 589)
        '
        'LabelControl20
        '
        Me.LabelControl20.Location = New System.Drawing.Point(163, 70)
        Me.LabelControl20.Name = "LabelControl20"
        Me.LabelControl20.Size = New System.Drawing.Size(78, 13)
        Me.LabelControl20.TabIndex = 14
        Me.LabelControl20.Text = "Tipo de Usuario:"
        '
        'btnUsuarioNuevo
        '
        Me.btnUsuarioNuevo.ImageOptions.Image = Global.Ares.My.Resources.Resources.bt21
        Me.btnUsuarioNuevo.Location = New System.Drawing.Point(654, 36)
        Me.btnUsuarioNuevo.Name = "btnUsuarioNuevo"
        Me.btnUsuarioNuevo.Size = New System.Drawing.Size(137, 52)
        Me.btnUsuarioNuevo.TabIndex = 12
        Me.btnUsuarioNuevo.Text = "NUEVO(+)"
        '
        'cmbUsuarioTipoFiltro
        '
        Me.cmbUsuarioTipoFiltro.FormattingEnabled = True
        Me.cmbUsuarioTipoFiltro.Items.AddRange(New Object() {"VENDEDOR", "REPARTIDOR", "SUPERVISOR"})
        Me.cmbUsuarioTipoFiltro.Location = New System.Drawing.Point(253, 67)
        Me.cmbUsuarioTipoFiltro.Name = "cmbUsuarioTipoFiltro"
        Me.cmbUsuarioTipoFiltro.Size = New System.Drawing.Size(212, 21)
        Me.cmbUsuarioTipoFiltro.TabIndex = 8
        Me.cmbUsuarioTipoFiltro.Text = "VENDEDOR"
        '
        'GroupControl6
        '
        Me.GroupControl6.Controls.Add(Me.txtUsuarioCodigo)
        Me.GroupControl6.Controls.Add(Me.LabelControl21)
        Me.GroupControl6.Controls.Add(Me.btnUsuarioEliminar)
        Me.GroupControl6.Controls.Add(Me.cmbUsuarioTipo)
        Me.GroupControl6.Controls.Add(Me.txtUsuarioObjetivo)
        Me.GroupControl6.Controls.Add(Me.LabelControl10)
        Me.GroupControl6.Controls.Add(Me.LabelControl8)
        Me.GroupControl6.Controls.Add(Me.btnUsuarioGuardar)
        Me.GroupControl6.Controls.Add(Me.btnUsuarioActualizarCorrelativo)
        Me.GroupControl6.Controls.Add(Me.txtUsuarioTelefono)
        Me.GroupControl6.Controls.Add(Me.txtUsuarioCorrelativo)
        Me.GroupControl6.Controls.Add(Me.cmbUsuarioCoddoc)
        Me.GroupControl6.Controls.Add(Me.txtUsuarioClave)
        Me.GroupControl6.Controls.Add(Me.txtUsuarioNombre)
        Me.GroupControl6.Controls.Add(Me.LabelControl9)
        Me.GroupControl6.Controls.Add(Me.LabelControl7)
        Me.GroupControl6.Controls.Add(Me.LabelControl6)
        Me.GroupControl6.Controls.Add(Me.LabelControl5)
        Me.GroupControl6.Location = New System.Drawing.Point(808, 36)
        Me.GroupControl6.Name = "GroupControl6"
        Me.GroupControl6.Size = New System.Drawing.Size(360, 493)
        Me.GroupControl6.TabIndex = 2
        Me.GroupControl6.Text = "Datos del Usuario"
        '
        'txtUsuarioCodigo
        '
        Me.txtUsuarioCodigo.FormattingEnabled = True
        Me.txtUsuarioCodigo.Location = New System.Drawing.Point(27, 142)
        Me.txtUsuarioCodigo.Name = "txtUsuarioCodigo"
        Me.txtUsuarioCodigo.Size = New System.Drawing.Size(297, 21)
        Me.txtUsuarioCodigo.TabIndex = 20
        '
        'LabelControl21
        '
        Me.LabelControl21.Location = New System.Drawing.Point(27, 58)
        Me.LabelControl21.Name = "LabelControl21"
        Me.LabelControl21.Size = New System.Drawing.Size(78, 13)
        Me.LabelControl21.TabIndex = 19
        Me.LabelControl21.Text = "Tipo de Usuario:"
        '
        'btnUsuarioEliminar
        '
        Me.btnUsuarioEliminar.Appearance.BackColor = System.Drawing.Color.Red
        Me.btnUsuarioEliminar.Appearance.Options.UseBackColor = True
        Me.btnUsuarioEliminar.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.btnUsuarioEliminar.ImageOptions.Image = Global.Ares.My.Resources.Resources.delete
        Me.btnUsuarioEliminar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter
        Me.btnUsuarioEliminar.Location = New System.Drawing.Point(5, 436)
        Me.btnUsuarioEliminar.Name = "btnUsuarioEliminar"
        Me.btnUsuarioEliminar.Size = New System.Drawing.Size(46, 52)
        Me.btnUsuarioEliminar.TabIndex = 18
        Me.btnUsuarioEliminar.Visible = False
        '
        'cmbUsuarioTipo
        '
        Me.cmbUsuarioTipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbUsuarioTipo.FormattingEnabled = True
        Me.cmbUsuarioTipo.Items.AddRange(New Object() {"VENDEDOR", "REPARTIDOR", "SUPERVISOR"})
        Me.cmbUsuarioTipo.Location = New System.Drawing.Point(119, 55)
        Me.cmbUsuarioTipo.Name = "cmbUsuarioTipo"
        Me.cmbUsuarioTipo.Size = New System.Drawing.Size(146, 21)
        Me.cmbUsuarioTipo.TabIndex = 17
        '
        'txtUsuarioObjetivo
        '
        Me.txtUsuarioObjetivo.Location = New System.Drawing.Point(197, 368)
        Me.txtUsuarioObjetivo.Name = "txtUsuarioObjetivo"
        Me.txtUsuarioObjetivo.Size = New System.Drawing.Size(141, 20)
        Me.txtUsuarioObjetivo.TabIndex = 16
        '
        'LabelControl10
        '
        Me.LabelControl10.Location = New System.Drawing.Point(198, 349)
        Me.LabelControl10.Name = "LabelControl10"
        Me.LabelControl10.Size = New System.Drawing.Size(67, 13)
        Me.LabelControl10.TabIndex = 15
        Me.LabelControl10.Text = "Objetivo Mes:"
        '
        'LabelControl8
        '
        Me.LabelControl8.Location = New System.Drawing.Point(26, 123)
        Me.LabelControl8.Name = "LabelControl8"
        Me.LabelControl8.Size = New System.Drawing.Size(86, 13)
        Me.LabelControl8.TabIndex = 13
        Me.LabelControl8.Text = "Código Empleado:"
        '
        'btnUsuarioGuardar
        '
        Me.btnUsuarioGuardar.ImageOptions.Image = Global.Ares.My.Resources.Resources.bt19
        Me.btnUsuarioGuardar.Location = New System.Drawing.Point(119, 417)
        Me.btnUsuarioGuardar.Name = "btnUsuarioGuardar"
        Me.btnUsuarioGuardar.Size = New System.Drawing.Size(219, 61)
        Me.btnUsuarioGuardar.TabIndex = 11
        Me.btnUsuarioGuardar.Text = "GUARDAR"
        '
        'btnUsuarioActualizarCorrelativo
        '
        Me.btnUsuarioActualizarCorrelativo.ImageOptions.Image = CType(resources.GetObject("btnUsuarioActualizarCorrelativo.ImageOptions.Image"), System.Drawing.Image)
        Me.btnUsuarioActualizarCorrelativo.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter
        Me.btnUsuarioActualizarCorrelativo.Location = New System.Drawing.Point(248, 299)
        Me.btnUsuarioActualizarCorrelativo.Name = "btnUsuarioActualizarCorrelativo"
        Me.btnUsuarioActualizarCorrelativo.Size = New System.Drawing.Size(37, 23)
        Me.btnUsuarioActualizarCorrelativo.TabIndex = 10
        Me.btnUsuarioActualizarCorrelativo.TabStop = False
        '
        'txtUsuarioTelefono
        '
        Me.txtUsuarioTelefono.Location = New System.Drawing.Point(26, 368)
        Me.txtUsuarioTelefono.Name = "txtUsuarioTelefono"
        Me.txtUsuarioTelefono.Properties.Mask.EditMask = "n0"
        Me.txtUsuarioTelefono.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.txtUsuarioTelefono.Size = New System.Drawing.Size(129, 20)
        Me.txtUsuarioTelefono.TabIndex = 9
        '
        'txtUsuarioCorrelativo
        '
        Me.txtUsuarioCorrelativo.Location = New System.Drawing.Point(142, 300)
        Me.txtUsuarioCorrelativo.Name = "txtUsuarioCorrelativo"
        Me.txtUsuarioCorrelativo.Properties.Mask.EditMask = "n0"
        Me.txtUsuarioCorrelativo.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.txtUsuarioCorrelativo.Size = New System.Drawing.Size(100, 20)
        Me.txtUsuarioCorrelativo.TabIndex = 8
        '
        'cmbUsuarioCoddoc
        '
        Me.cmbUsuarioCoddoc.FormattingEnabled = True
        Me.cmbUsuarioCoddoc.Location = New System.Drawing.Point(26, 300)
        Me.cmbUsuarioCoddoc.Name = "cmbUsuarioCoddoc"
        Me.cmbUsuarioCoddoc.Size = New System.Drawing.Size(110, 21)
        Me.cmbUsuarioCoddoc.TabIndex = 7
        '
        'txtUsuarioClave
        '
        Me.txtUsuarioClave.Location = New System.Drawing.Point(83, 236)
        Me.txtUsuarioClave.Name = "txtUsuarioClave"
        Me.txtUsuarioClave.Size = New System.Drawing.Size(241, 20)
        Me.txtUsuarioClave.TabIndex = 6
        '
        'txtUsuarioNombre
        '
        Me.txtUsuarioNombre.Location = New System.Drawing.Point(83, 184)
        Me.txtUsuarioNombre.Name = "txtUsuarioNombre"
        Me.txtUsuarioNombre.Size = New System.Drawing.Size(241, 20)
        Me.txtUsuarioNombre.TabIndex = 5
        '
        'LabelControl9
        '
        Me.LabelControl9.Location = New System.Drawing.Point(27, 349)
        Me.LabelControl9.Name = "LabelControl9"
        Me.LabelControl9.Size = New System.Drawing.Size(46, 13)
        Me.LabelControl9.TabIndex = 4
        Me.LabelControl9.Text = "Teléfono:"
        '
        'LabelControl7
        '
        Me.LabelControl7.Location = New System.Drawing.Point(26, 282)
        Me.LabelControl7.Name = "LabelControl7"
        Me.LabelControl7.Size = New System.Drawing.Size(40, 13)
        Me.LabelControl7.TabIndex = 2
        Me.LabelControl7.Text = "Coddoc:"
        '
        'LabelControl6
        '
        Me.LabelControl6.Location = New System.Drawing.Point(27, 239)
        Me.LabelControl6.Name = "LabelControl6"
        Me.LabelControl6.Size = New System.Drawing.Size(31, 13)
        Me.LabelControl6.TabIndex = 1
        Me.LabelControl6.Text = "Clave:"
        '
        'LabelControl5
        '
        Me.LabelControl5.Location = New System.Drawing.Point(26, 187)
        Me.LabelControl5.Name = "LabelControl5"
        Me.LabelControl5.Size = New System.Drawing.Size(40, 13)
        Me.LabelControl5.TabIndex = 0
        Me.LabelControl5.Text = "Usuario:"
        '
        'GroupControl5
        '
        Me.GroupControl5.Controls.Add(Me.GridUsuarios)
        Me.GroupControl5.Location = New System.Drawing.Point(22, 94)
        Me.GroupControl5.Name = "GroupControl5"
        Me.GroupControl5.Size = New System.Drawing.Size(769, 435)
        Me.GroupControl5.TabIndex = 1
        Me.GroupControl5.Text = "Listado de Usuarios Ventas // DOBLE CLIC PARA EDITAR"
        '
        'GridUsuarios
        '
        Me.GridUsuarios.DataSource = Me.TblUsuariosBindingSource
        Me.GridUsuarios.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GridUsuarios.Location = New System.Drawing.Point(2, 23)
        Me.GridUsuarios.MainView = Me.GridViewUsuarios
        Me.GridUsuarios.Name = "GridUsuarios"
        Me.GridUsuarios.Size = New System.Drawing.Size(765, 410)
        Me.GridUsuarios.TabIndex = 0
        Me.GridUsuarios.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridViewUsuarios})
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
        'GridViewUsuarios
        '
        Me.GridViewUsuarios.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.colID, Me.colCODUSUARIO, Me.colNOMBRE, Me.colPASS, Me.colTELEFONO, Me.colTIPO, Me.colCODDOC1, Me.colLAT, Me.colLONG, Me.colHORAMIN, Me.colCORRELATIVO1, Me.colOBJETIVOMES})
        Me.GridViewUsuarios.GridControl = Me.GridUsuarios
        Me.GridViewUsuarios.Name = "GridViewUsuarios"
        Me.GridViewUsuarios.OptionsBehavior.Editable = False
        Me.GridViewUsuarios.OptionsView.ShowAutoFilterRow = True
        Me.GridViewUsuarios.OptionsView.ShowGroupPanel = False
        '
        'colID
        '
        Me.colID.FieldName = "ID"
        Me.colID.Name = "colID"
        '
        'colCODUSUARIO
        '
        Me.colCODUSUARIO.Caption = "CODIGO"
        Me.colCODUSUARIO.FieldName = "CODUSUARIO"
        Me.colCODUSUARIO.Name = "colCODUSUARIO"
        Me.colCODUSUARIO.Visible = True
        Me.colCODUSUARIO.VisibleIndex = 0
        Me.colCODUSUARIO.Width = 65
        '
        'colNOMBRE
        '
        Me.colNOMBRE.Caption = "USUARIO"
        Me.colNOMBRE.FieldName = "NOMBRE"
        Me.colNOMBRE.Name = "colNOMBRE"
        Me.colNOMBRE.Visible = True
        Me.colNOMBRE.VisibleIndex = 1
        Me.colNOMBRE.Width = 102
        '
        'colPASS
        '
        Me.colPASS.Caption = "CLAVE"
        Me.colPASS.FieldName = "PASS"
        Me.colPASS.Name = "colPASS"
        Me.colPASS.Visible = True
        Me.colPASS.VisibleIndex = 2
        Me.colPASS.Width = 102
        '
        'colTELEFONO
        '
        Me.colTELEFONO.FieldName = "TELEFONO"
        Me.colTELEFONO.Name = "colTELEFONO"
        Me.colTELEFONO.Visible = True
        Me.colTELEFONO.VisibleIndex = 3
        Me.colTELEFONO.Width = 102
        '
        'colTIPO
        '
        Me.colTIPO.FieldName = "TIPO"
        Me.colTIPO.Name = "colTIPO"
        '
        'colCODDOC1
        '
        Me.colCODDOC1.FieldName = "CODDOC"
        Me.colCODDOC1.Name = "colCODDOC1"
        Me.colCODDOC1.Visible = True
        Me.colCODDOC1.VisibleIndex = 4
        Me.colCODDOC1.Width = 76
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
        'colCORRELATIVO1
        '
        Me.colCORRELATIVO1.FieldName = "CORRELATIVO"
        Me.colCORRELATIVO1.Name = "colCORRELATIVO1"
        '
        'colOBJETIVOMES
        '
        Me.colOBJETIVOMES.DisplayFormat.FormatString = "c2"
        Me.colOBJETIVOMES.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.colOBJETIVOMES.FieldName = "OBJETIVOMES"
        Me.colOBJETIVOMES.Name = "colOBJETIVOMES"
        Me.colOBJETIVOMES.Visible = True
        Me.colOBJETIVOMES.VisibleIndex = 5
        Me.colOBJETIVOMES.Width = 135
        '
        'TabNavigationPage7
        '
        Me.TabNavigationPage7.Caption = "Resumen"
        Me.TabNavigationPage7.Controls.Add(Me.PictureBox1)
        Me.TabNavigationPage7.Controls.Add(Me.GroupControl9)
        Me.TabNavigationPage7.Controls.Add(Me.GroupControl8)
        Me.TabNavigationPage7.Controls.Add(Me.GroupControl7)
        Me.TabNavigationPage7.Name = "TabNavigationPage7"
        Me.TabNavigationPage7.Size = New System.Drawing.Size(1371, 599)
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.Ares.My.Resources.Resources.btrep
        Me.PictureBox1.Location = New System.Drawing.Point(11, 41)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(245, 224)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox1.TabIndex = 11
        Me.PictureBox1.TabStop = False
        '
        'GroupControl9
        '
        Me.GroupControl9.Controls.Add(Me.LabelControl24)
        Me.GroupControl9.Controls.Add(Me.lbOnlineProductos)
        Me.GroupControl9.Controls.Add(Me.LabelControl26)
        Me.GroupControl9.Controls.Add(Me.lbOnlineClientes)
        Me.GroupControl9.Location = New System.Drawing.Point(747, 41)
        Me.GroupControl9.Name = "GroupControl9"
        Me.GroupControl9.Size = New System.Drawing.Size(305, 224)
        Me.GroupControl9.TabIndex = 10
        Me.GroupControl9.Text = "Datos para Ventas"
        '
        'LabelControl24
        '
        Me.LabelControl24.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl24.Appearance.Options.UseFont = True
        Me.LabelControl24.Location = New System.Drawing.Point(18, 45)
        Me.LabelControl24.Name = "LabelControl24"
        Me.LabelControl24.Size = New System.Drawing.Size(155, 19)
        Me.LabelControl24.TabIndex = 4
        Me.LabelControl24.Text = "Productos Subidos:"
        '
        'lbOnlineProductos
        '
        Me.lbOnlineProductos.Appearance.Font = New System.Drawing.Font("Tahoma", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbOnlineProductos.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lbOnlineProductos.Appearance.Options.UseFont = True
        Me.lbOnlineProductos.Appearance.Options.UseForeColor = True
        Me.lbOnlineProductos.Location = New System.Drawing.Point(223, 41)
        Me.lbOnlineProductos.Name = "lbOnlineProductos"
        Me.lbOnlineProductos.Size = New System.Drawing.Size(15, 29)
        Me.lbOnlineProductos.TabIndex = 5
        Me.lbOnlineProductos.Text = "0"
        '
        'LabelControl26
        '
        Me.LabelControl26.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl26.Appearance.Options.UseFont = True
        Me.LabelControl26.Location = New System.Drawing.Point(18, 139)
        Me.LabelControl26.Name = "LabelControl26"
        Me.LabelControl26.Size = New System.Drawing.Size(140, 19)
        Me.LabelControl26.TabIndex = 6
        Me.LabelControl26.Text = "Clientes Subidos:"
        '
        'lbOnlineClientes
        '
        Me.lbOnlineClientes.Appearance.Font = New System.Drawing.Font("Tahoma", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbOnlineClientes.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lbOnlineClientes.Appearance.Options.UseFont = True
        Me.lbOnlineClientes.Appearance.Options.UseForeColor = True
        Me.lbOnlineClientes.Location = New System.Drawing.Point(223, 135)
        Me.lbOnlineClientes.Name = "lbOnlineClientes"
        Me.lbOnlineClientes.Size = New System.Drawing.Size(15, 29)
        Me.lbOnlineClientes.TabIndex = 7
        Me.lbOnlineClientes.Text = "0"
        '
        'GroupControl8
        '
        Me.GroupControl8.Controls.Add(Me.LabelControl22)
        Me.GroupControl8.Controls.Add(Me.lbOnlineImporte)
        Me.GroupControl8.Location = New System.Drawing.Point(289, 165)
        Me.GroupControl8.Name = "GroupControl8"
        Me.GroupControl8.Size = New System.Drawing.Size(428, 100)
        Me.GroupControl8.TabIndex = 9
        Me.GroupControl8.Text = "Total importe pedidos pendientes"
        '
        'LabelControl22
        '
        Me.LabelControl22.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl22.Appearance.Options.UseFont = True
        Me.LabelControl22.Location = New System.Drawing.Point(17, 47)
        Me.LabelControl22.Name = "LabelControl22"
        Me.LabelControl22.Size = New System.Drawing.Size(168, 19)
        Me.LabelControl22.TabIndex = 2
        Me.LabelControl22.Text = "Importe Pendientes:"
        '
        'lbOnlineImporte
        '
        Me.lbOnlineImporte.Appearance.Font = New System.Drawing.Font("Tahoma", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbOnlineImporte.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lbOnlineImporte.Appearance.Options.UseFont = True
        Me.lbOnlineImporte.Appearance.Options.UseForeColor = True
        Me.lbOnlineImporte.Location = New System.Drawing.Point(222, 44)
        Me.lbOnlineImporte.Name = "lbOnlineImporte"
        Me.lbOnlineImporte.Size = New System.Drawing.Size(15, 29)
        Me.lbOnlineImporte.TabIndex = 3
        Me.lbOnlineImporte.Text = "0"
        '
        'GroupControl7
        '
        Me.GroupControl7.Controls.Add(Me.LabelControl19)
        Me.GroupControl7.Controls.Add(Me.lbOnlinePedidos)
        Me.GroupControl7.Location = New System.Drawing.Point(289, 41)
        Me.GroupControl7.Name = "GroupControl7"
        Me.GroupControl7.Size = New System.Drawing.Size(428, 100)
        Me.GroupControl7.TabIndex = 8
        Me.GroupControl7.Text = "Pedidos pendientes de Generar"
        '
        'LabelControl19
        '
        Me.LabelControl19.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl19.Appearance.Options.UseFont = True
        Me.LabelControl19.Location = New System.Drawing.Point(17, 47)
        Me.LabelControl19.Name = "LabelControl19"
        Me.LabelControl19.Size = New System.Drawing.Size(166, 19)
        Me.LabelControl19.TabIndex = 0
        Me.LabelControl19.Text = "Pedidos Pendientes:"
        '
        'lbOnlinePedidos
        '
        Me.lbOnlinePedidos.Appearance.Font = New System.Drawing.Font("Tahoma", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbOnlinePedidos.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lbOnlinePedidos.Appearance.Options.UseFont = True
        Me.lbOnlinePedidos.Appearance.Options.UseForeColor = True
        Me.lbOnlinePedidos.Location = New System.Drawing.Point(222, 43)
        Me.lbOnlinePedidos.Name = "lbOnlinePedidos"
        Me.lbOnlinePedidos.Size = New System.Drawing.Size(15, 29)
        Me.lbOnlinePedidos.TabIndex = 1
        Me.lbOnlinePedidos.Text = "0"
        '
        'SimpleButton1
        '
        Me.SimpleButton1.ImageOptions.Image = CType(resources.GetObject("SimpleButton1.ImageOptions.Image"), System.Drawing.Image)
        Me.SimpleButton1.Location = New System.Drawing.Point(769, 7)
        Me.SimpleButton1.Name = "SimpleButton1"
        Me.SimpleButton1.Size = New System.Drawing.Size(144, 35)
        Me.SimpleButton1.TabIndex = 29
        Me.SimpleButton1.Text = "Ir a Embarques"
        '
        'viewPedidosPreventa
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.SimpleButton1)
        Me.Controls.Add(Me.TabPane1)
        Me.Controls.Add(Me.btnRecargar)
        Me.Controls.Add(Me.LabelControl1)
        Me.Name = "viewPedidosPreventa"
        Me.Size = New System.Drawing.Size(1400, 700)
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        Me.GroupControl1.PerformLayout()
        CType(Me.gridPedidosPendientes, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblPedidosPendientesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DS_PEDIDOS_ONLINE, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridViewPendientes, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TabPane1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabPane1.ResumeLayout(False)
        Me.TabNavigationPage1.ResumeLayout(False)
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl2.ResumeLayout(False)
        Me.GroupControl2.PerformLayout()
        CType(Me.txtFechaFacturas.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtFechaFacturas.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridPedidos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridViewPedidos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabNavigationPage2.ResumeLayout(False)
        Me.TabNavigationPage3.ResumeLayout(False)
        Me.TabNavigationPage4.ResumeLayout(False)
        CType(Me.GroupControl4, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl4.ResumeLayout(False)
        CType(Me.gridEmbarquesHost, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridViewEmbarquesHost, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl3.ResumeLayout(False)
        CType(Me.gridEmbarquesLocales, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblEmbarquesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSet1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridViewEmbarquesLocales, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabNavigationPage5.ResumeLayout(False)
        Me.TabNavigationPage5.PerformLayout()
        CType(Me.gridPedidosFacturados, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridViewPedidosFacturados, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView4, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabNavigationPage6.ResumeLayout(False)
        Me.TabNavigationPage6.PerformLayout()
        CType(Me.GroupControl6, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl6.ResumeLayout(False)
        Me.GroupControl6.PerformLayout()
        CType(Me.txtUsuarioObjetivo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtUsuarioTelefono.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtUsuarioCorrelativo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtUsuarioClave.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtUsuarioNombre.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl5, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl5.ResumeLayout(False)
        CType(Me.GridUsuarios, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblUsuariosBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DS_Online, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridViewUsuarios, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabNavigationPage7.ResumeLayout(False)
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl9, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl9.ResumeLayout(False)
        Me.GroupControl9.PerformLayout()
        CType(Me.GroupControl8, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl8.ResumeLayout(False)
        Me.GroupControl8.PerformLayout()
        CType(Me.GroupControl7, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl7.ResumeLayout(False)
        Me.GroupControl7.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents btnRecargar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents gridPedidosPendientes As DevExpress.XtraGrid.GridControl
    Friend WithEvents GridViewPendientes As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GridView1 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents TabPane1 As DevExpress.XtraBars.Navigation.TabPane
    Friend WithEvents TabNavigationPage1 As DevExpress.XtraBars.Navigation.TabNavigationPage
    Friend WithEvents GroupControl2 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents LabelControl16 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtFechaFacturas As DevExpress.XtraEditors.DateEdit
    Friend WithEvents LabelControl15 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmbCoddocGenerar As ComboBox
    Friend WithEvents btnCancelarGrid As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnGenerarPedidos As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents lbEmbarqueActual As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl14 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents btnCargarGrid As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl13 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl12 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmbVendedor As ComboBox
    Friend WithEvents cmbEmbarque As ComboBox
    Friend WithEvents GridPedidos As DevExpress.XtraGrid.GridControl
    Friend WithEvents GridViewPedidos As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents colCODDOC As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCORRELATIVO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCLIENTE As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colIMPORTE As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colFECHA As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents TabNavigationPage2 As DevExpress.XtraBars.Navigation.TabNavigationPage
    Friend WithEvents GridView2 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents TabNavigationPage3 As DevExpress.XtraBars.Navigation.TabNavigationPage
    Friend WithEvents TabNavigationPage4 As DevExpress.XtraBars.Navigation.TabNavigationPage
    Friend WithEvents GroupControl4 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents gridEmbarquesHost As DevExpress.XtraGrid.GridControl
    Friend WithEvents GridViewEmbarquesHost As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GroupControl3 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents gridEmbarquesLocales As DevExpress.XtraGrid.GridControl
    Friend WithEvents GridViewEmbarquesLocales As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents TblEmbarquesBindingSource As BindingSource
    Friend WithEvents DataSet1 As DataSet1
    Friend WithEvents colCODEMBARQUE As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDESCRIPCION As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCODREPARTIDOR As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colNOMEMPLEADO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colFECHA1 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents btnTipoPrecio As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents TabNavigationPage5 As DevExpress.XtraBars.Navigation.TabNavigationPage
    Friend WithEvents LabelControl4 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmbFacturadosEmbarques As ComboBox
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents gridPedidosFacturados As DevExpress.XtraGrid.GridControl
    Friend WithEvents GridViewPedidosFacturados As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GridView4 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents btnFacturadosCargarEmbarque As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents cmbPedPendientesStatus As ComboBox
    Friend WithEvents TabNavigationPage6 As DevExpress.XtraBars.Navigation.TabNavigationPage
    Friend WithEvents GroupControl6 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents btnUsuarioGuardar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnUsuarioActualizarCorrelativo As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents txtUsuarioTelefono As DevExpress.XtraEditors.TextEdit
    Friend WithEvents txtUsuarioCorrelativo As DevExpress.XtraEditors.TextEdit
    Friend WithEvents cmbUsuarioCoddoc As ComboBox
    Friend WithEvents txtUsuarioClave As DevExpress.XtraEditors.TextEdit
    Friend WithEvents txtUsuarioNombre As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl9 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl7 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl6 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl5 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents GroupControl5 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents GridUsuarios As DevExpress.XtraGrid.GridControl
    Friend WithEvents GridViewUsuarios As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents LabelControl8 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents TblUsuariosBindingSource As BindingSource
    Friend WithEvents DS_Online As DS_Online
    Friend WithEvents colID As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCODUSUARIO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colNOMBRE As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colPASS As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colTELEFONO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colTIPO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCODDOC1 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colLAT As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colLONG As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colHORAMIN As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCORRELATIVO1 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colOBJETIVOMES As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents txtUsuarioObjetivo As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl10 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmbUsuarioTipoFiltro As ComboBox
    Friend WithEvents btnUsuarioNuevo As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents cmbUsuarioTipo As ComboBox
    Friend WithEvents btnUsuarioEliminar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnGenerarLimpiarCache As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl11 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl17 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents SimpleButton1 As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl18 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents btnGetCenso As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnUploadProductosLocal As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnUploadEmbarques As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnUploadClientes As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents TabNavigationPage7 As DevExpress.XtraBars.Navigation.TabNavigationPage
    Friend WithEvents GroupControl9 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents LabelControl24 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbOnlineProductos As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl26 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbOnlineClientes As DevExpress.XtraEditors.LabelControl
    Friend WithEvents GroupControl8 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents LabelControl22 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbOnlineImporte As DevExpress.XtraEditors.LabelControl
    Friend WithEvents GroupControl7 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents LabelControl19 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbOnlinePedidos As DevExpress.XtraEditors.LabelControl
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents btnEmbarques As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl20 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtUsuarioCodigo As ComboBox
    Friend WithEvents LabelControl21 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents TblPedidosPendientesBindingSource As BindingSource
    Friend WithEvents DS_PEDIDOS_ONLINE As DS_PEDIDOS_ONLINE
    Friend WithEvents colEMBARQUE As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colVENDEDOR As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colFECHA2 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCODDOC2 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCORRELATIVO2 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colTIPO1 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCLIENTE1 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colMUNICIPIO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDIRECCION As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colIMPORTE1 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCONF As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colOBS As DevExpress.XtraGrid.Columns.GridColumn
End Class

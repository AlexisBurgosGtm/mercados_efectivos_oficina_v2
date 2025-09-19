<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class viewDevoluciones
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(viewDevoluciones))
        Me.GroupControl2 = New DevExpress.XtraEditors.GroupControl()
        Me.switchFEL = New DevExpress.XtraEditors.ToggleSwitch()
        Me.BarManager1 = New DevExpress.XtraBars.BarManager(Me.components)
        Me.barDockControlTop = New DevExpress.XtraBars.BarDockControl()
        Me.barDockControlBottom = New DevExpress.XtraBars.BarDockControl()
        Me.barDockControlLeft = New DevExpress.XtraBars.BarDockControl()
        Me.barDockControlRight = New DevExpress.XtraBars.BarDockControl()
        Me.btnMenuEditar = New DevExpress.XtraBars.BarButtonItem()
        Me.btnMenuEliminar = New DevExpress.XtraBars.BarButtonItem()
        Me.LabelControl10 = New DevExpress.XtraEditors.LabelControl()
        Me.txtUUDI = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl9 = New DevExpress.XtraEditors.LabelControl()
        Me.cmbObs = New System.Windows.Forms.ComboBox()
        Me.btnBuscarFactura = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl8 = New DevExpress.XtraEditors.LabelControl()
        Me.cmbCaja = New System.Windows.Forms.ComboBox()
        Me.LabelControl7 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl4 = New DevExpress.XtraEditors.LabelControl()
        Me.lbTotalDevolucion = New DevExpress.XtraEditors.LabelControl()
        Me.GroupControl1 = New DevExpress.XtraEditors.GroupControl()
        Me.GridProductosFactura = New DevExpress.XtraGrid.GridControl()
        Me.TblProductosFacBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DSDEVOLUCIONESBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DS_DEVOLUCIONES = New Ares.DS_DEVOLUCIONES()
        Me.GridViewProductosFac = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.colCODPROD = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDESPROD = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCODMEDIDA = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCANTIDAD = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colTOTALUNIDADES = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colTOTALPRECIO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colID = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCOSTO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colPRECIO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colEQUIVALE = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colTOTALBONIF = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.LabelControl5 = New DevExpress.XtraEditors.LabelControl()
        Me.btnCancelar = New DevExpress.XtraEditors.SimpleButton()
        Me.btnGuardar = New DevExpress.XtraEditors.SimpleButton()
        Me.btnCargarFactura = New DevExpress.XtraEditors.SimpleButton()
        Me.cmbSerieFac = New System.Windows.Forms.ComboBox()
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl()
        Me.cmbVendedor = New System.Windows.Forms.ComboBox()
        Me.txtCodClie = New DevExpress.XtraEditors.TextEdit()
        Me.txtNomClie = New DevExpress.XtraEditors.TextEdit()
        Me.txtCorrelativoFac = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        Me.txtFecha = New DevExpress.XtraEditors.DateEdit()
        Me.LabelControl173 = New DevExpress.XtraEditors.LabelControl()
        Me.lbCorrelativo = New DevExpress.XtraEditors.LabelControl()
        Me.cmbCoddoc = New System.Windows.Forms.ComboBox()
        Me.LabelControl6 = New DevExpress.XtraEditors.LabelControl()
        Me.RadialMenuDevs = New DevExpress.XtraBars.Ribbon.RadialMenu(Me.components)
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl2.SuspendLayout()
        CType(Me.switchFEL.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BarManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtUUDI.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl1.SuspendLayout()
        CType(Me.GridProductosFactura, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblProductosFacBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DSDEVOLUCIONESBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DS_DEVOLUCIONES, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridViewProductosFac, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCodClie.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtNomClie.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCorrelativoFac.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtFecha.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtFecha.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadialMenuDevs, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupControl2
        '
        Me.GroupControl2.Controls.Add(Me.switchFEL)
        Me.GroupControl2.Controls.Add(Me.LabelControl10)
        Me.GroupControl2.Controls.Add(Me.txtUUDI)
        Me.GroupControl2.Controls.Add(Me.LabelControl9)
        Me.GroupControl2.Controls.Add(Me.cmbObs)
        Me.GroupControl2.Controls.Add(Me.btnBuscarFactura)
        Me.GroupControl2.Controls.Add(Me.LabelControl8)
        Me.GroupControl2.Controls.Add(Me.cmbCaja)
        Me.GroupControl2.Controls.Add(Me.LabelControl7)
        Me.GroupControl2.Controls.Add(Me.LabelControl4)
        Me.GroupControl2.Controls.Add(Me.lbTotalDevolucion)
        Me.GroupControl2.Controls.Add(Me.GroupControl1)
        Me.GroupControl2.Controls.Add(Me.LabelControl5)
        Me.GroupControl2.Controls.Add(Me.btnCancelar)
        Me.GroupControl2.Controls.Add(Me.btnGuardar)
        Me.GroupControl2.Controls.Add(Me.btnCargarFactura)
        Me.GroupControl2.Controls.Add(Me.cmbSerieFac)
        Me.GroupControl2.Controls.Add(Me.LabelControl3)
        Me.GroupControl2.Controls.Add(Me.cmbVendedor)
        Me.GroupControl2.Controls.Add(Me.txtCodClie)
        Me.GroupControl2.Controls.Add(Me.txtNomClie)
        Me.GroupControl2.Controls.Add(Me.txtCorrelativoFac)
        Me.GroupControl2.Controls.Add(Me.LabelControl2)
        Me.GroupControl2.Controls.Add(Me.LabelControl1)
        Me.GroupControl2.Controls.Add(Me.txtFecha)
        Me.GroupControl2.Location = New System.Drawing.Point(15, 64)
        Me.GroupControl2.Name = "GroupControl2"
        Me.GroupControl2.Size = New System.Drawing.Size(1055, 572)
        Me.GroupControl2.TabIndex = 1
        Me.GroupControl2.Text = "Detalle de la Devolución"
        '
        'switchFEL
        '
        Me.switchFEL.Location = New System.Drawing.Point(816, 104)
        Me.switchFEL.MenuManager = Me.BarManager1
        Me.switchFEL.Name = "switchFEL"
        Me.switchFEL.Properties.OffText = "NO EMITIR FEL"
        Me.switchFEL.Properties.OnText = "EMITIR NOTA ELECTRONICA"
        Me.switchFEL.Size = New System.Drawing.Size(234, 24)
        Me.switchFEL.TabIndex = 234
        '
        'BarManager1
        '
        Me.BarManager1.DockControls.Add(Me.barDockControlTop)
        Me.BarManager1.DockControls.Add(Me.barDockControlBottom)
        Me.BarManager1.DockControls.Add(Me.barDockControlLeft)
        Me.BarManager1.DockControls.Add(Me.barDockControlRight)
        Me.BarManager1.Form = Me
        Me.BarManager1.Items.AddRange(New DevExpress.XtraBars.BarItem() {Me.btnMenuEditar, Me.btnMenuEliminar})
        Me.BarManager1.MaxItemId = 2
        '
        'barDockControlTop
        '
        Me.barDockControlTop.CausesValidation = False
        Me.barDockControlTop.Dock = System.Windows.Forms.DockStyle.Top
        Me.barDockControlTop.Location = New System.Drawing.Point(0, 0)
        Me.barDockControlTop.Manager = Me.BarManager1
        Me.barDockControlTop.Size = New System.Drawing.Size(1090, 0)
        '
        'barDockControlBottom
        '
        Me.barDockControlBottom.CausesValidation = False
        Me.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.barDockControlBottom.Location = New System.Drawing.Point(0, 653)
        Me.barDockControlBottom.Manager = Me.BarManager1
        Me.barDockControlBottom.Size = New System.Drawing.Size(1090, 0)
        '
        'barDockControlLeft
        '
        Me.barDockControlLeft.CausesValidation = False
        Me.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left
        Me.barDockControlLeft.Location = New System.Drawing.Point(0, 0)
        Me.barDockControlLeft.Manager = Me.BarManager1
        Me.barDockControlLeft.Size = New System.Drawing.Size(0, 653)
        '
        'barDockControlRight
        '
        Me.barDockControlRight.CausesValidation = False
        Me.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right
        Me.barDockControlRight.Location = New System.Drawing.Point(1090, 0)
        Me.barDockControlRight.Manager = Me.BarManager1
        Me.barDockControlRight.Size = New System.Drawing.Size(0, 653)
        '
        'btnMenuEditar
        '
        Me.btnMenuEditar.Caption = "EDITAR"
        Me.btnMenuEditar.CloseRadialMenuOnItemClick = True
        Me.btnMenuEditar.Id = 0
        Me.btnMenuEditar.ImageOptions.Image = CType(resources.GetObject("btnMenuEditar.ImageOptions.Image"), System.Drawing.Image)
        Me.btnMenuEditar.Name = "btnMenuEditar"
        '
        'btnMenuEliminar
        '
        Me.btnMenuEliminar.Caption = "QUITAR"
        Me.btnMenuEliminar.CloseRadialMenuOnItemClick = True
        Me.btnMenuEliminar.Id = 1
        Me.btnMenuEliminar.ImageOptions.Image = CType(resources.GetObject("btnMenuEliminar.ImageOptions.Image"), System.Drawing.Image)
        Me.btnMenuEliminar.Name = "btnMenuEliminar"
        '
        'LabelControl10
        '
        Me.LabelControl10.Location = New System.Drawing.Point(507, 108)
        Me.LabelControl10.Name = "LabelControl10"
        Me.LabelControl10.Size = New System.Drawing.Size(83, 13)
        Me.LabelControl10.TabIndex = 233
        Me.LabelControl10.Text = "Certificación FEL:"
        '
        'txtUUDI
        '
        Me.txtUUDI.Enabled = False
        Me.txtUUDI.Location = New System.Drawing.Point(508, 123)
        Me.txtUUDI.Name = "txtUUDI"
        Me.txtUUDI.Size = New System.Drawing.Size(245, 20)
        Me.txtUUDI.TabIndex = 232
        '
        'LabelControl9
        '
        Me.LabelControl9.Location = New System.Drawing.Point(21, 109)
        Me.LabelControl9.Name = "LabelControl9"
        Me.LabelControl9.Size = New System.Drawing.Size(36, 13)
        Me.LabelControl9.TabIndex = 231
        Me.LabelControl9.Text = "Motivo:"
        '
        'cmbObs
        '
        Me.cmbObs.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbObs.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbObs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbObs.FormattingEnabled = True
        Me.cmbObs.Items.AddRange(New Object() {"DEVOLUCION PARCIAL", "CLIENTE NO LO RECIBIO", "NO SE VISITO EL CLIENTE", "NEGOCIO CERRADO", "NO ESTABA EL ENCARGADO(A)", "NO TENIA DINERO", "PASO BLOQUEADO", "MALA NEGOCIACION DE PARTE DEL VENDEDOR", "REINCIDENTE EN RECHAZAR"})
        Me.cmbObs.Location = New System.Drawing.Point(64, 106)
        Me.cmbObs.Name = "cmbObs"
        Me.cmbObs.Size = New System.Drawing.Size(427, 21)
        Me.cmbObs.TabIndex = 230
        '
        'btnBuscarFactura
        '
        Me.btnBuscarFactura.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btnBuscarFactura.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnBuscarFactura.Appearance.Options.UseBackColor = True
        Me.btnBuscarFactura.Appearance.Options.UseForeColor = True
        Me.btnBuscarFactura.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.btnBuscarFactura.ImageOptions.Image = CType(resources.GetObject("btnBuscarFactura.ImageOptions.Image"), System.Drawing.Image)
        Me.btnBuscarFactura.Location = New System.Drawing.Point(424, 30)
        Me.btnBuscarFactura.Name = "btnBuscarFactura"
        Me.btnBuscarFactura.Size = New System.Drawing.Size(67, 23)
        Me.btnBuscarFactura.TabIndex = 229
        Me.btnBuscarFactura.Text = "Buscar"
        '
        'LabelControl8
        '
        Me.LabelControl8.Location = New System.Drawing.Point(507, 83)
        Me.LabelControl8.Name = "LabelControl8"
        Me.LabelControl8.Size = New System.Drawing.Size(26, 13)
        Me.LabelControl8.TabIndex = 228
        Me.LabelControl8.Text = "Caja:"
        '
        'cmbCaja
        '
        Me.cmbCaja.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbCaja.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbCaja.FormattingEnabled = True
        Me.cmbCaja.Location = New System.Drawing.Point(563, 79)
        Me.cmbCaja.Name = "cmbCaja"
        Me.cmbCaja.Size = New System.Drawing.Size(190, 21)
        Me.cmbCaja.TabIndex = 227
        '
        'LabelControl7
        '
        Me.LabelControl7.Location = New System.Drawing.Point(880, 34)
        Me.LabelControl7.Name = "LabelControl7"
        Me.LabelControl7.Size = New System.Drawing.Size(83, 13)
        Me.LabelControl7.TabIndex = 226
        Me.LabelControl7.Text = "Total Devolución:"
        '
        'LabelControl4
        '
        Me.LabelControl4.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl4.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.LabelControl4.Appearance.Options.UseFont = True
        Me.LabelControl4.Appearance.Options.UseForeColor = True
        Me.LabelControl4.Location = New System.Drawing.Point(876, 52)
        Me.LabelControl4.Name = "LabelControl4"
        Me.LabelControl4.Size = New System.Drawing.Size(12, 19)
        Me.LabelControl4.TabIndex = 225
        Me.LabelControl4.Text = "Q"
        '
        'lbTotalDevolucion
        '
        Me.lbTotalDevolucion.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbTotalDevolucion.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lbTotalDevolucion.Appearance.Options.UseFont = True
        Me.lbTotalDevolucion.Appearance.Options.UseForeColor = True
        Me.lbTotalDevolucion.Location = New System.Drawing.Point(899, 52)
        Me.lbTotalDevolucion.Name = "lbTotalDevolucion"
        Me.lbTotalDevolucion.Size = New System.Drawing.Size(35, 19)
        Me.lbTotalDevolucion.TabIndex = 224
        Me.lbTotalDevolucion.Text = "0.00"
        '
        'GroupControl1
        '
        Me.GroupControl1.Controls.Add(Me.GridProductosFactura)
        Me.GroupControl1.Location = New System.Drawing.Point(13, 148)
        Me.GroupControl1.Name = "GroupControl1"
        Me.GroupControl1.Size = New System.Drawing.Size(804, 397)
        Me.GroupControl1.TabIndex = 223
        Me.GroupControl1.Text = "Productos devueltos   /   DOBLE CLIC o ENTER= Mostrar Menú    /   DELETE= elimina" &
    "r    /    E= Editar cantidad"
        '
        'GridProductosFactura
        '
        Me.GridProductosFactura.DataSource = Me.TblProductosFacBindingSource
        Me.GridProductosFactura.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GridProductosFactura.Location = New System.Drawing.Point(2, 22)
        Me.GridProductosFactura.MainView = Me.GridViewProductosFac
        Me.GridProductosFactura.Name = "GridProductosFactura"
        Me.GridProductosFactura.Size = New System.Drawing.Size(800, 373)
        Me.GridProductosFactura.TabIndex = 215
        Me.GridProductosFactura.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridViewProductosFac})
        '
        'TblProductosFacBindingSource
        '
        Me.TblProductosFacBindingSource.DataMember = "tblProductosFac"
        Me.TblProductosFacBindingSource.DataSource = Me.DSDEVOLUCIONESBindingSource
        '
        'DSDEVOLUCIONESBindingSource
        '
        Me.DSDEVOLUCIONESBindingSource.DataSource = Me.DS_DEVOLUCIONES
        Me.DSDEVOLUCIONESBindingSource.Position = 0
        '
        'DS_DEVOLUCIONES
        '
        Me.DS_DEVOLUCIONES.DataSetName = "DS_DEVOLUCIONES"
        Me.DS_DEVOLUCIONES.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'GridViewProductosFac
        '
        Me.GridViewProductosFac.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.colCODPROD, Me.colDESPROD, Me.colCODMEDIDA, Me.colCANTIDAD, Me.colTOTALUNIDADES, Me.colTOTALPRECIO, Me.colID, Me.colCOSTO, Me.colPRECIO, Me.colEQUIVALE, Me.colTOTALBONIF})
        Me.GridViewProductosFac.GridControl = Me.GridProductosFactura
        Me.GridViewProductosFac.Name = "GridViewProductosFac"
        Me.GridViewProductosFac.OptionsBehavior.Editable = False
        Me.GridViewProductosFac.OptionsCustomization.AllowGroup = False
        Me.GridViewProductosFac.OptionsView.ShowGroupPanel = False
        '
        'colCODPROD
        '
        Me.colCODPROD.FieldName = "CODPROD"
        Me.colCODPROD.Name = "colCODPROD"
        Me.colCODPROD.Visible = True
        Me.colCODPROD.VisibleIndex = 0
        Me.colCODPROD.Width = 86
        '
        'colDESPROD
        '
        Me.colDESPROD.FieldName = "DESPROD"
        Me.colDESPROD.Name = "colDESPROD"
        Me.colDESPROD.Visible = True
        Me.colDESPROD.VisibleIndex = 1
        Me.colDESPROD.Width = 274
        '
        'colCODMEDIDA
        '
        Me.colCODMEDIDA.FieldName = "CODMEDIDA"
        Me.colCODMEDIDA.Name = "colCODMEDIDA"
        Me.colCODMEDIDA.Visible = True
        Me.colCODMEDIDA.VisibleIndex = 2
        Me.colCODMEDIDA.Width = 79
        '
        'colCANTIDAD
        '
        Me.colCANTIDAD.FieldName = "CANTIDAD"
        Me.colCANTIDAD.Name = "colCANTIDAD"
        Me.colCANTIDAD.Visible = True
        Me.colCANTIDAD.VisibleIndex = 3
        Me.colCANTIDAD.Width = 69
        '
        'colTOTALUNIDADES
        '
        Me.colTOTALUNIDADES.Caption = "UNDEVUELTAS"
        Me.colTOTALUNIDADES.FieldName = "TOTALUNIDADES"
        Me.colTOTALUNIDADES.Name = "colTOTALUNIDADES"
        Me.colTOTALUNIDADES.Visible = True
        Me.colTOTALUNIDADES.VisibleIndex = 4
        Me.colTOTALUNIDADES.Width = 96
        '
        'colTOTALPRECIO
        '
        Me.colTOTALPRECIO.FieldName = "TOTALPRECIO"
        Me.colTOTALPRECIO.Name = "colTOTALPRECIO"
        Me.colTOTALPRECIO.Visible = True
        Me.colTOTALPRECIO.VisibleIndex = 5
        Me.colTOTALPRECIO.Width = 98
        '
        'colID
        '
        Me.colID.FieldName = "ID"
        Me.colID.Name = "colID"
        '
        'colCOSTO
        '
        Me.colCOSTO.FieldName = "COSTO"
        Me.colCOSTO.Name = "colCOSTO"
        '
        'colPRECIO
        '
        Me.colPRECIO.FieldName = "PRECIO"
        Me.colPRECIO.Name = "colPRECIO"
        '
        'colEQUIVALE
        '
        Me.colEQUIVALE.FieldName = "EQUIVALE"
        Me.colEQUIVALE.Name = "colEQUIVALE"
        '
        'colTOTALBONIF
        '
        Me.colTOTALBONIF.Caption = "UNIDADESFAC"
        Me.colTOTALBONIF.FieldName = "TOTALBONIF"
        Me.colTOTALBONIF.Name = "colTOTALBONIF"
        Me.colTOTALBONIF.Visible = True
        Me.colTOTALBONIF.VisibleIndex = 6
        Me.colTOTALBONIF.Width = 80
        '
        'LabelControl5
        '
        Me.LabelControl5.Location = New System.Drawing.Point(21, 68)
        Me.LabelControl5.Name = "LabelControl5"
        Me.LabelControl5.Size = New System.Drawing.Size(37, 13)
        Me.LabelControl5.TabIndex = 222
        Me.LabelControl5.Text = "Cliente:"
        '
        'btnCancelar
        '
        Me.btnCancelar.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btnCancelar.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnCancelar.Appearance.Options.UseBackColor = True
        Me.btnCancelar.Appearance.Options.UseForeColor = True
        Me.btnCancelar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCancelar.ImageOptions.Image = Global.Ares.My.Resources.Resources.bt20
        Me.btnCancelar.Location = New System.Drawing.Point(839, 192)
        Me.btnCancelar.Name = "btnCancelar"
        Me.btnCancelar.Size = New System.Drawing.Size(159, 63)
        Me.btnCancelar.TabIndex = 221
        Me.btnCancelar.Text = "CANCELAR"
        '
        'btnGuardar
        '
        Me.btnGuardar.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btnGuardar.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnGuardar.Appearance.Options.UseBackColor = True
        Me.btnGuardar.Appearance.Options.UseForeColor = True
        Me.btnGuardar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnGuardar.ImageOptions.Image = Global.Ares.My.Resources.Resources.bt19
        Me.btnGuardar.Location = New System.Drawing.Point(839, 289)
        Me.btnGuardar.Name = "btnGuardar"
        Me.btnGuardar.Size = New System.Drawing.Size(159, 63)
        Me.btnGuardar.TabIndex = 220
        Me.btnGuardar.Text = "GUARDAR"
        '
        'btnCargarFactura
        '
        Me.btnCargarFactura.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btnCargarFactura.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnCargarFactura.Appearance.Options.UseBackColor = True
        Me.btnCargarFactura.Appearance.Options.UseForeColor = True
        Me.btnCargarFactura.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.btnCargarFactura.ImageOptions.Image = CType(resources.GetObject("btnCargarFactura.ImageOptions.Image"), System.Drawing.Image)
        Me.btnCargarFactura.Location = New System.Drawing.Point(312, 30)
        Me.btnCargarFactura.Name = "btnCargarFactura"
        Me.btnCargarFactura.Size = New System.Drawing.Size(106, 23)
        Me.btnCargarFactura.TabIndex = 219
        Me.btnCargarFactura.Text = "Cargar Factura"
        '
        'cmbSerieFac
        '
        Me.cmbSerieFac.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbSerieFac.FormattingEnabled = True
        Me.cmbSerieFac.Location = New System.Drawing.Point(55, 32)
        Me.cmbSerieFac.Name = "cmbSerieFac"
        Me.cmbSerieFac.Size = New System.Drawing.Size(134, 21)
        Me.cmbSerieFac.TabIndex = 218
        '
        'LabelControl3
        '
        Me.LabelControl3.Location = New System.Drawing.Point(507, 58)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(50, 13)
        Me.LabelControl3.TabIndex = 217
        Me.LabelControl3.Text = "Vendedor:"
        '
        'cmbVendedor
        '
        Me.cmbVendedor.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbVendedor.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbVendedor.FormattingEnabled = True
        Me.cmbVendedor.Location = New System.Drawing.Point(563, 54)
        Me.cmbVendedor.Name = "cmbVendedor"
        Me.cmbVendedor.Size = New System.Drawing.Size(190, 21)
        Me.cmbVendedor.TabIndex = 216
        '
        'txtCodClie
        '
        Me.txtCodClie.Enabled = False
        Me.txtCodClie.Location = New System.Drawing.Point(64, 65)
        Me.txtCodClie.Name = "txtCodClie"
        Me.txtCodClie.Size = New System.Drawing.Size(111, 20)
        Me.txtCodClie.TabIndex = 214
        '
        'txtNomClie
        '
        Me.txtNomClie.Enabled = False
        Me.txtNomClie.Location = New System.Drawing.Point(181, 65)
        Me.txtNomClie.Name = "txtNomClie"
        Me.txtNomClie.Size = New System.Drawing.Size(257, 20)
        Me.txtNomClie.TabIndex = 212
        '
        'txtCorrelativoFac
        '
        Me.txtCorrelativoFac.Location = New System.Drawing.Point(195, 32)
        Me.txtCorrelativoFac.Name = "txtCorrelativoFac"
        Me.txtCorrelativoFac.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.txtCorrelativoFac.Properties.Appearance.Options.UseBackColor = True
        Me.txtCorrelativoFac.Properties.Mask.EditMask = "n0"
        Me.txtCorrelativoFac.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.txtCorrelativoFac.Size = New System.Drawing.Size(111, 20)
        Me.txtCorrelativoFac.TabIndex = 211
        '
        'LabelControl2
        '
        Me.LabelControl2.Location = New System.Drawing.Point(21, 34)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(28, 13)
        Me.LabelControl2.TabIndex = 210
        Me.LabelControl2.Text = "Serie:"
        '
        'LabelControl1
        '
        Me.LabelControl1.Location = New System.Drawing.Point(507, 34)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(33, 13)
        Me.LabelControl1.TabIndex = 209
        Me.LabelControl1.Text = "Fecha:"
        '
        'txtFecha
        '
        Me.txtFecha.EditValue = Nothing
        Me.txtFecha.Location = New System.Drawing.Point(563, 31)
        Me.txtFecha.Name = "txtFecha"
        Me.txtFecha.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.txtFecha.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.txtFecha.Size = New System.Drawing.Size(112, 20)
        Me.txtFecha.TabIndex = 208
        '
        'LabelControl173
        '
        Me.LabelControl173.Appearance.Font = New System.Drawing.Font("Tahoma", 20.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl173.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.LabelControl173.Appearance.Options.UseFont = True
        Me.LabelControl173.Appearance.Options.UseForeColor = True
        Me.LabelControl173.Location = New System.Drawing.Point(15, 16)
        Me.LabelControl173.Name = "LabelControl173"
        Me.LabelControl173.Size = New System.Drawing.Size(155, 33)
        Me.LabelControl173.TabIndex = 207
        Me.LabelControl173.Text = "Devoluciones"
        '
        'lbCorrelativo
        '
        Me.lbCorrelativo.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbCorrelativo.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lbCorrelativo.Appearance.Options.UseFont = True
        Me.lbCorrelativo.Appearance.Options.UseForeColor = True
        Me.lbCorrelativo.Location = New System.Drawing.Point(662, 37)
        Me.lbCorrelativo.Name = "lbCorrelativo"
        Me.lbCorrelativo.Size = New System.Drawing.Size(70, 19)
        Me.lbCorrelativo.TabIndex = 212
        Me.lbCorrelativo.Text = "0000000"
        '
        'cmbCoddoc
        '
        Me.cmbCoddoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbCoddoc.FormattingEnabled = True
        Me.cmbCoddoc.Location = New System.Drawing.Point(490, 37)
        Me.cmbCoddoc.Name = "cmbCoddoc"
        Me.cmbCoddoc.Size = New System.Drawing.Size(165, 21)
        Me.cmbCoddoc.TabIndex = 220
        '
        'LabelControl6
        '
        Me.LabelControl6.Location = New System.Drawing.Point(428, 39)
        Me.LabelControl6.Name = "LabelControl6"
        Me.LabelControl6.Size = New System.Drawing.Size(56, 13)
        Me.LabelControl6.TabIndex = 219
        Me.LabelControl6.Text = "Devolución:"
        '
        'RadialMenuDevs
        '
        Me.RadialMenuDevs.AutoExpand = True
        Me.RadialMenuDevs.Glyph = CType(resources.GetObject("RadialMenuDevs.Glyph"), System.Drawing.Image)
        Me.RadialMenuDevs.ItemAutoSize = DevExpress.XtraBars.Ribbon.RadialMenuItemAutoSize.Spring
        Me.RadialMenuDevs.LinksPersistInfo.AddRange(New DevExpress.XtraBars.LinkPersistInfo() {New DevExpress.XtraBars.LinkPersistInfo(Me.btnMenuEditar), New DevExpress.XtraBars.LinkPersistInfo(Me.btnMenuEliminar)})
        Me.RadialMenuDevs.Manager = Me.BarManager1
        Me.RadialMenuDevs.Name = "RadialMenuDevs"
        '
        'viewDevoluciones
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.cmbCoddoc)
        Me.Controls.Add(Me.LabelControl6)
        Me.Controls.Add(Me.lbCorrelativo)
        Me.Controls.Add(Me.LabelControl173)
        Me.Controls.Add(Me.GroupControl2)
        Me.Controls.Add(Me.barDockControlLeft)
        Me.Controls.Add(Me.barDockControlRight)
        Me.Controls.Add(Me.barDockControlBottom)
        Me.Controls.Add(Me.barDockControlTop)
        Me.Name = "viewDevoluciones"
        Me.Size = New System.Drawing.Size(1090, 653)
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl2.ResumeLayout(False)
        Me.GroupControl2.PerformLayout()
        CType(Me.switchFEL.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BarManager1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtUUDI.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        CType(Me.GridProductosFactura, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblProductosFacBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DSDEVOLUCIONESBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DS_DEVOLUCIONES, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridViewProductosFac, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCodClie.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtNomClie.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCorrelativoFac.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtFecha.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtFecha.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadialMenuDevs, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents GroupControl2 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents LabelControl173 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtFecha As DevExpress.XtraEditors.DateEdit
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtCodClie As DevExpress.XtraEditors.TextEdit
    Friend WithEvents txtNomClie As DevExpress.XtraEditors.TextEdit
    Friend WithEvents txtCorrelativoFac As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmbVendedor As ComboBox
    Friend WithEvents GridProductosFactura As DevExpress.XtraGrid.GridControl
    Friend WithEvents GridViewProductosFac As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents cmbSerieFac As ComboBox
    Friend WithEvents btnCargarFactura As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents lbCorrelativo As DevExpress.XtraEditors.LabelControl
    Friend WithEvents TblProductosFacBindingSource As BindingSource
    Friend WithEvents DSDEVOLUCIONESBindingSource As BindingSource
    Friend WithEvents DS_DEVOLUCIONES As DS_DEVOLUCIONES
    Friend WithEvents colCODPROD As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDESPROD As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCODMEDIDA As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCANTIDAD As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colTOTALUNIDADES As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colTOTALPRECIO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents btnCancelar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnGuardar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl5 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents cmbCoddoc As ComboBox
    Friend WithEvents LabelControl6 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents colID As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCOSTO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colPRECIO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colEQUIVALE As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents LabelControl7 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl4 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl8 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmbCaja As ComboBox
    Friend WithEvents lbTotalDevolucion As DevExpress.XtraEditors.LabelControl
    Friend WithEvents RadialMenuDevs As DevExpress.XtraBars.Ribbon.RadialMenu
    Friend WithEvents btnMenuEditar As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btnMenuEliminar As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarManager1 As DevExpress.XtraBars.BarManager
    Friend WithEvents barDockControlTop As DevExpress.XtraBars.BarDockControl
    Friend WithEvents barDockControlBottom As DevExpress.XtraBars.BarDockControl
    Friend WithEvents barDockControlLeft As DevExpress.XtraBars.BarDockControl
    Friend WithEvents barDockControlRight As DevExpress.XtraBars.BarDockControl
    Friend WithEvents btnBuscarFactura As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents colTOTALBONIF As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents LabelControl9 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmbObs As ComboBox
    Friend WithEvents LabelControl10 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtUUDI As DevExpress.XtraEditors.TextEdit
    Friend WithEvents switchFEL As DevExpress.XtraEditors.ToggleSwitch
End Class

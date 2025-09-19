<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class view_devoluciones_bodega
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(view_devoluciones_bodega))
        Me.LabelControl161 = New DevExpress.XtraEditors.LabelControl()
        Me.GroupControl1 = New DevExpress.XtraEditors.GroupControl()
        Me.gridDocumentos = New DevExpress.XtraGrid.GridControl()
        Me.TblDocumentosBodegaBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DS_bodega = New Ares.DS_bodega()
        Me.GridViewDocumentos = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.colCODDOC = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCORRELATIVO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colFECHA = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colNIT = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCLIENTE = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDIRECCION = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colIMPORTE = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colEMBARQUE = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colNOMEMPLEADO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.cmbEmbarque = New System.Windows.Forms.ComboBox()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        Me.FlyoutPanelDetalleDev = New DevExpress.Utils.FlyoutPanel()
        Me.FlyoutPanelControl1 = New DevExpress.Utils.FlyoutPanelControl()
        Me.GroupControl2 = New DevExpress.XtraEditors.GroupControl()
        Me.lbCorrelativoDev = New DevExpress.XtraEditors.LabelControl()
        Me.cmbCoddocDev = New System.Windows.Forms.ComboBox()
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl9 = New DevExpress.XtraEditors.LabelControl()
        Me.cmbObs = New System.Windows.Forms.ComboBox()
        Me.txtFechaDev = New DevExpress.XtraEditors.DateEdit()
        Me.lbTotalDev = New DevExpress.XtraEditors.LabelControl()
        Me.lbFactura = New DevExpress.XtraEditors.LabelControl()
        Me.lbCliente = New DevExpress.XtraEditors.LabelControl()
        Me.btnGenerarDevolucion = New DevExpress.XtraEditors.SimpleButton()
        Me.btnAtrasDetalle = New DevExpress.XtraEditors.SimpleButton()
        Me.GridDetalleDev = New DevExpress.XtraGrid.GridControl()
        Me.TblDetalleDevolucionBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.GridView1 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.colCODPROD = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDESPROD = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colUNVENDIDAS = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colUNDEVUELTAS = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colIMPORTE1 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.TblDetalleDevolucionBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl1.SuspendLayout()
        CType(Me.gridDocumentos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblDocumentosBodegaBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DS_bodega, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridViewDocumentos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FlyoutPanelDetalleDev, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.FlyoutPanelDetalleDev.SuspendLayout()
        CType(Me.FlyoutPanelControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.FlyoutPanelControl1.SuspendLayout()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl2.SuspendLayout()
        CType(Me.txtFechaDev.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtFechaDev.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridDetalleDev, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblDetalleDevolucionBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblDetalleDevolucionBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'LabelControl161
        '
        Me.LabelControl161.Appearance.Font = New System.Drawing.Font("Tahoma", 20.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl161.Appearance.ForeColor = System.Drawing.Color.SteelBlue
        Me.LabelControl161.Location = New System.Drawing.Point(17, 16)
        Me.LabelControl161.Name = "LabelControl161"
        Me.LabelControl161.Size = New System.Drawing.Size(549, 33)
        Me.LabelControl161.TabIndex = 181
        Me.LabelControl161.Text = "Devoluciones Pendientes de Generar (Bodega)"
        '
        'GroupControl1
        '
        Me.GroupControl1.Controls.Add(Me.gridDocumentos)
        Me.GroupControl1.Location = New System.Drawing.Point(15, 144)
        Me.GroupControl1.Name = "GroupControl1"
        Me.GroupControl1.Size = New System.Drawing.Size(1055, 523)
        Me.GroupControl1.TabIndex = 182
        Me.GroupControl1.Text = "Listado de Devoluciones pendientes"
        '
        'gridDocumentos
        '
        Me.gridDocumentos.DataSource = Me.TblDocumentosBodegaBindingSource
        Me.gridDocumentos.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gridDocumentos.Location = New System.Drawing.Point(2, 20)
        Me.gridDocumentos.MainView = Me.GridViewDocumentos
        Me.gridDocumentos.Name = "gridDocumentos"
        Me.gridDocumentos.Size = New System.Drawing.Size(1051, 501)
        Me.gridDocumentos.TabIndex = 0
        Me.gridDocumentos.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridViewDocumentos})
        '
        'TblDocumentosBodegaBindingSource
        '
        Me.TblDocumentosBodegaBindingSource.DataMember = "tblDocumentosBodega"
        Me.TblDocumentosBodegaBindingSource.DataSource = Me.DS_bodega
        '
        'DS_bodega
        '
        Me.DS_bodega.DataSetName = "DS_bodega"
        Me.DS_bodega.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'GridViewDocumentos
        '
        Me.GridViewDocumentos.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.colCODDOC, Me.colCORRELATIVO, Me.colFECHA, Me.colNIT, Me.colCLIENTE, Me.colDIRECCION, Me.colIMPORTE, Me.colEMBARQUE, Me.colNOMEMPLEADO})
        Me.GridViewDocumentos.GridControl = Me.gridDocumentos
        Me.GridViewDocumentos.Name = "GridViewDocumentos"
        Me.GridViewDocumentos.OptionsBehavior.Editable = False
        Me.GridViewDocumentos.OptionsView.ShowAutoFilterRow = True
        Me.GridViewDocumentos.OptionsView.ShowFooter = True
        '
        'colCODDOC
        '
        Me.colCODDOC.FieldName = "CODDOC"
        Me.colCODDOC.Name = "colCODDOC"
        Me.colCODDOC.Visible = True
        Me.colCODDOC.VisibleIndex = 0
        Me.colCODDOC.Width = 64
        '
        'colCORRELATIVO
        '
        Me.colCORRELATIVO.FieldName = "CORRELATIVO"
        Me.colCORRELATIVO.Name = "colCORRELATIVO"
        Me.colCORRELATIVO.Visible = True
        Me.colCORRELATIVO.VisibleIndex = 1
        Me.colCORRELATIVO.Width = 87
        '
        'colFECHA
        '
        Me.colFECHA.FieldName = "FECHA"
        Me.colFECHA.Name = "colFECHA"
        Me.colFECHA.Visible = True
        Me.colFECHA.VisibleIndex = 2
        Me.colFECHA.Width = 81
        '
        'colNIT
        '
        Me.colNIT.FieldName = "NIT"
        Me.colNIT.Name = "colNIT"
        Me.colNIT.Visible = True
        Me.colNIT.VisibleIndex = 3
        Me.colNIT.Width = 80
        '
        'colCLIENTE
        '
        Me.colCLIENTE.FieldName = "CLIENTE"
        Me.colCLIENTE.Name = "colCLIENTE"
        Me.colCLIENTE.Visible = True
        Me.colCLIENTE.VisibleIndex = 4
        Me.colCLIENTE.Width = 214
        '
        'colDIRECCION
        '
        Me.colDIRECCION.FieldName = "DIRECCION"
        Me.colDIRECCION.Name = "colDIRECCION"
        Me.colDIRECCION.Visible = True
        Me.colDIRECCION.VisibleIndex = 5
        Me.colDIRECCION.Width = 226
        '
        'colIMPORTE
        '
        Me.colIMPORTE.DisplayFormat.FormatString = "c2"
        Me.colIMPORTE.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.colIMPORTE.FieldName = "IMPORTE"
        Me.colIMPORTE.Name = "colIMPORTE"
        Me.colIMPORTE.Summary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "IMPORTE", "SUM={0:0.##}")})
        Me.colIMPORTE.Visible = True
        Me.colIMPORTE.VisibleIndex = 6
        Me.colIMPORTE.Width = 99
        '
        'colEMBARQUE
        '
        Me.colEMBARQUE.FieldName = "EMBARQUE"
        Me.colEMBARQUE.Name = "colEMBARQUE"
        Me.colEMBARQUE.Visible = True
        Me.colEMBARQUE.VisibleIndex = 7
        Me.colEMBARQUE.Width = 182
        '
        'colNOMEMPLEADO
        '
        Me.colNOMEMPLEADO.Caption = "GridColumn1"
        Me.colNOMEMPLEADO.FieldName = "NOMEMPLEADO"
        Me.colNOMEMPLEADO.Name = "colNOMEMPLEADO"
        Me.colNOMEMPLEADO.Visible = True
        Me.colNOMEMPLEADO.VisibleIndex = 8
        '
        'cmbEmbarque
        '
        Me.cmbEmbarque.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbEmbarque.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbEmbarque.FormattingEnabled = True
        Me.cmbEmbarque.Location = New System.Drawing.Point(168, 78)
        Me.cmbEmbarque.Name = "cmbEmbarque"
        Me.cmbEmbarque.Size = New System.Drawing.Size(409, 24)
        Me.cmbEmbarque.TabIndex = 183
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl1.Location = New System.Drawing.Point(17, 81)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(137, 16)
        Me.LabelControl1.TabIndex = 184
        Me.LabelControl1.Text = "Filtrar por Embarque:"
        '
        'FlyoutPanelDetalleDev
        '
        Me.FlyoutPanelDetalleDev.Controls.Add(Me.FlyoutPanelControl1)
        Me.FlyoutPanelDetalleDev.Location = New System.Drawing.Point(504, 16)
        Me.FlyoutPanelDetalleDev.Name = "FlyoutPanelDetalleDev"
        Me.FlyoutPanelDetalleDev.Options.AnchorType = DevExpress.Utils.Win.PopupToolWindowAnchor.Right
        Me.FlyoutPanelDetalleDev.OptionsBeakPanel.BeakLocation = DevExpress.Utils.BeakPanelBeakLocation.Right
        Me.FlyoutPanelDetalleDev.OwnerControl = Me
        Me.FlyoutPanelDetalleDev.Size = New System.Drawing.Size(540, 535)
        Me.FlyoutPanelDetalleDev.TabIndex = 185
        '
        'FlyoutPanelControl1
        '
        Me.FlyoutPanelControl1.Controls.Add(Me.GroupControl2)
        Me.FlyoutPanelControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.FlyoutPanelControl1.FlyoutPanel = Me.FlyoutPanelDetalleDev
        Me.FlyoutPanelControl1.Location = New System.Drawing.Point(0, 0)
        Me.FlyoutPanelControl1.Name = "FlyoutPanelControl1"
        Me.FlyoutPanelControl1.Size = New System.Drawing.Size(540, 535)
        Me.FlyoutPanelControl1.TabIndex = 0
        '
        'GroupControl2
        '
        Me.GroupControl2.Controls.Add(Me.lbCorrelativoDev)
        Me.GroupControl2.Controls.Add(Me.cmbCoddocDev)
        Me.GroupControl2.Controls.Add(Me.LabelControl3)
        Me.GroupControl2.Controls.Add(Me.LabelControl2)
        Me.GroupControl2.Controls.Add(Me.LabelControl9)
        Me.GroupControl2.Controls.Add(Me.cmbObs)
        Me.GroupControl2.Controls.Add(Me.txtFechaDev)
        Me.GroupControl2.Controls.Add(Me.lbTotalDev)
        Me.GroupControl2.Controls.Add(Me.lbFactura)
        Me.GroupControl2.Controls.Add(Me.lbCliente)
        Me.GroupControl2.Controls.Add(Me.btnGenerarDevolucion)
        Me.GroupControl2.Controls.Add(Me.btnAtrasDetalle)
        Me.GroupControl2.Controls.Add(Me.GridDetalleDev)
        Me.GroupControl2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupControl2.Location = New System.Drawing.Point(2, 2)
        Me.GroupControl2.Name = "GroupControl2"
        Me.GroupControl2.Size = New System.Drawing.Size(536, 531)
        Me.GroupControl2.TabIndex = 0
        Me.GroupControl2.Text = "Detalle de la Devolución"
        '
        'lbCorrelativoDev
        '
        Me.lbCorrelativoDev.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbCorrelativoDev.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.lbCorrelativoDev.Location = New System.Drawing.Point(237, 115)
        Me.lbCorrelativoDev.Name = "lbCorrelativoDev"
        Me.lbCorrelativoDev.Size = New System.Drawing.Size(136, 16)
        Me.lbCorrelativoDev.TabIndex = 237
        Me.lbCorrelativoDev.Text = "00000000000000001"
        '
        'cmbCoddocDev
        '
        Me.cmbCoddocDev.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbCoddocDev.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbCoddocDev.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbCoddocDev.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.cmbCoddocDev.FormattingEnabled = True
        Me.cmbCoddocDev.Items.AddRange(New Object() {"DEVOLUCION PARCIAL", "CLIENTE NO LO RECIBIO", "NO SE VISITO EL CLIENTE", "NEGOCIO CERRADO", "NO ESTABA EL ENCARGADO(A)", "NO TENIA DINERO", "PASO BLOQUEADO", "MALA NEGOCIACION DE PARTE DEL VENDEDOR", "REINCIDENTE EN RECHAZAR"})
        Me.cmbCoddocDev.Location = New System.Drawing.Point(128, 114)
        Me.cmbCoddocDev.Name = "cmbCoddocDev"
        Me.cmbCoddocDev.Size = New System.Drawing.Size(104, 21)
        Me.cmbCoddocDev.TabIndex = 236
        '
        'LabelControl3
        '
        Me.LabelControl3.Location = New System.Drawing.Point(13, 116)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(109, 13)
        Me.LabelControl3.TabIndex = 235
        Me.LabelControl3.Text = "Documento a Generar:"
        '
        'LabelControl2
        '
        Me.LabelControl2.Location = New System.Drawing.Point(398, 97)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(55, 13)
        Me.LabelControl2.TabIndex = 234
        Me.LabelControl2.Text = "Fecha Dev:"
        '
        'LabelControl9
        '
        Me.LabelControl9.Location = New System.Drawing.Point(13, 143)
        Me.LabelControl9.Name = "LabelControl9"
        Me.LabelControl9.Size = New System.Drawing.Size(36, 13)
        Me.LabelControl9.TabIndex = 233
        Me.LabelControl9.Text = "Motivo:"
        '
        'cmbObs
        '
        Me.cmbObs.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbObs.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbObs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbObs.FormattingEnabled = True
        Me.cmbObs.Items.AddRange(New Object() {"DEVOLUCION PARCIAL", "CLIENTE NO LO RECIBIO", "NO SE VISITO EL CLIENTE", "NEGOCIO CERRADO", "NO ESTABA EL ENCARGADO(A)", "NO TENIA DINERO", "PASO BLOQUEADO", "MALA NEGOCIACION DE PARTE DEL VENDEDOR", "REINCIDENTE EN RECHAZAR"})
        Me.cmbObs.Location = New System.Drawing.Point(55, 140)
        Me.cmbObs.Name = "cmbObs"
        Me.cmbObs.Size = New System.Drawing.Size(443, 21)
        Me.cmbObs.TabIndex = 232
        '
        'txtFechaDev
        '
        Me.txtFechaDev.EditValue = Nothing
        Me.txtFechaDev.Location = New System.Drawing.Point(398, 114)
        Me.txtFechaDev.Name = "txtFechaDev"
        Me.txtFechaDev.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.txtFechaDev.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.txtFechaDev.Size = New System.Drawing.Size(100, 20)
        Me.txtFechaDev.TabIndex = 6
        '
        'lbTotalDev
        '
        Me.lbTotalDev.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbTotalDev.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lbTotalDev.Location = New System.Drawing.Point(309, 60)
        Me.lbTotalDev.Name = "lbTotalDev"
        Me.lbTotalDev.Size = New System.Drawing.Size(189, 23)
        Me.lbTotalDev.TabIndex = 5
        Me.lbTotalDev.Text = "Q 0,000,000,000.00"
        '
        'lbFactura
        '
        Me.lbFactura.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbFactura.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lbFactura.Location = New System.Drawing.Point(11, 59)
        Me.lbFactura.Name = "lbFactura"
        Me.lbFactura.Size = New System.Drawing.Size(104, 16)
        Me.lbFactura.TabIndex = 4
        Me.lbFactura.Text = "FACA1 - 000001"
        '
        'lbCliente
        '
        Me.lbCliente.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbCliente.Location = New System.Drawing.Point(11, 29)
        Me.lbCliente.Name = "lbCliente"
        Me.lbCliente.Size = New System.Drawing.Size(203, 23)
        Me.lbCliente.TabIndex = 3
        Me.lbCliente.Text = "CONSUMIDOR FINAL"
        '
        'btnGenerarDevolucion
        '
        Me.btnGenerarDevolucion.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnGenerarDevolucion.Appearance.Options.UseFont = True
        Me.btnGenerarDevolucion.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnGenerarDevolucion.Image = CType(resources.GetObject("btnGenerarDevolucion.Image"), System.Drawing.Image)
        Me.btnGenerarDevolucion.Location = New System.Drawing.Point(178, 179)
        Me.btnGenerarDevolucion.Name = "btnGenerarDevolucion"
        Me.btnGenerarDevolucion.Size = New System.Drawing.Size(227, 39)
        Me.btnGenerarDevolucion.TabIndex = 2
        Me.btnGenerarDevolucion.Text = "Generar Devolución"
        '
        'btnAtrasDetalle
        '
        Me.btnAtrasDetalle.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAtrasDetalle.Appearance.Options.UseFont = True
        Me.btnAtrasDetalle.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnAtrasDetalle.Image = CType(resources.GetObject("btnAtrasDetalle.Image"), System.Drawing.Image)
        Me.btnAtrasDetalle.Location = New System.Drawing.Point(21, 179)
        Me.btnAtrasDetalle.Name = "btnAtrasDetalle"
        Me.btnAtrasDetalle.Size = New System.Drawing.Size(125, 39)
        Me.btnAtrasDetalle.TabIndex = 1
        Me.btnAtrasDetalle.Text = "Cancelar"
        '
        'GridDetalleDev
        '
        Me.GridDetalleDev.DataSource = Me.TblDetalleDevolucionBindingSource1
        Me.GridDetalleDev.Location = New System.Drawing.Point(4, 227)
        Me.GridDetalleDev.MainView = Me.GridView1
        Me.GridDetalleDev.Name = "GridDetalleDev"
        Me.GridDetalleDev.Size = New System.Drawing.Size(526, 282)
        Me.GridDetalleDev.TabIndex = 0
        Me.GridDetalleDev.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridView1})
        '
        'TblDetalleDevolucionBindingSource1
        '
        Me.TblDetalleDevolucionBindingSource1.DataMember = "tblDetalleDevolucion"
        Me.TblDetalleDevolucionBindingSource1.DataSource = Me.DS_bodega
        '
        'GridView1
        '
        Me.GridView1.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.colCODPROD, Me.colDESPROD, Me.colUNVENDIDAS, Me.colUNDEVUELTAS, Me.colIMPORTE1})
        Me.GridView1.GridControl = Me.GridDetalleDev
        Me.GridView1.Name = "GridView1"
        Me.GridView1.OptionsBehavior.Editable = False
        Me.GridView1.OptionsView.ShowGroupPanel = False
        '
        'colCODPROD
        '
        Me.colCODPROD.FieldName = "CODPROD"
        Me.colCODPROD.Name = "colCODPROD"
        Me.colCODPROD.Visible = True
        Me.colCODPROD.VisibleIndex = 0
        Me.colCODPROD.Width = 65
        '
        'colDESPROD
        '
        Me.colDESPROD.FieldName = "DESPROD"
        Me.colDESPROD.Name = "colDESPROD"
        Me.colDESPROD.Visible = True
        Me.colDESPROD.VisibleIndex = 1
        Me.colDESPROD.Width = 197
        '
        'colUNVENDIDAS
        '
        Me.colUNVENDIDAS.FieldName = "UNVENDIDAS"
        Me.colUNVENDIDAS.Name = "colUNVENDIDAS"
        Me.colUNVENDIDAS.Visible = True
        Me.colUNVENDIDAS.VisibleIndex = 2
        Me.colUNVENDIDAS.Width = 77
        '
        'colUNDEVUELTAS
        '
        Me.colUNDEVUELTAS.FieldName = "UNDEVUELTAS"
        Me.colUNDEVUELTAS.Name = "colUNDEVUELTAS"
        Me.colUNDEVUELTAS.Visible = True
        Me.colUNDEVUELTAS.VisibleIndex = 3
        Me.colUNDEVUELTAS.Width = 81
        '
        'colIMPORTE1
        '
        Me.colIMPORTE1.DisplayFormat.FormatString = "c2"
        Me.colIMPORTE1.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.colIMPORTE1.FieldName = "IMPORTE"
        Me.colIMPORTE1.Name = "colIMPORTE1"
        Me.colIMPORTE1.Visible = True
        Me.colIMPORTE1.VisibleIndex = 4
        Me.colIMPORTE1.Width = 88
        '
        'TblDetalleDevolucionBindingSource
        '
        Me.TblDetalleDevolucionBindingSource.DataMember = "tblDetalleDevolucion"
        Me.TblDetalleDevolucionBindingSource.DataSource = Me.DS_bodega
        '
        'view_devoluciones_bodega
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.FlyoutPanelDetalleDev)
        Me.Controls.Add(Me.LabelControl1)
        Me.Controls.Add(Me.cmbEmbarque)
        Me.Controls.Add(Me.GroupControl1)
        Me.Controls.Add(Me.LabelControl161)
        Me.Name = "view_devoluciones_bodega"
        Me.Size = New System.Drawing.Size(1090, 696)
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        CType(Me.gridDocumentos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblDocumentosBodegaBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DS_bodega, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridViewDocumentos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FlyoutPanelDetalleDev, System.ComponentModel.ISupportInitialize).EndInit()
        Me.FlyoutPanelDetalleDev.ResumeLayout(False)
        CType(Me.FlyoutPanelControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.FlyoutPanelControl1.ResumeLayout(False)
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl2.ResumeLayout(False)
        Me.GroupControl2.PerformLayout()
        CType(Me.txtFechaDev.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtFechaDev.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridDetalleDev, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblDetalleDevolucionBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblDetalleDevolucionBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents LabelControl161 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents gridDocumentos As DevExpress.XtraGrid.GridControl
    Friend WithEvents GridViewDocumentos As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents TblDocumentosBodegaBindingSource As BindingSource
    Friend WithEvents DS_bodega As DS_bodega
    Friend WithEvents colCODDOC As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCORRELATIVO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colFECHA As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colNIT As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCLIENTE As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDIRECCION As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colIMPORTE As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colEMBARQUE As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents cmbEmbarque As ComboBox
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents FlyoutPanelDetalleDev As DevExpress.Utils.FlyoutPanel
    Friend WithEvents FlyoutPanelControl1 As DevExpress.Utils.FlyoutPanelControl
    Friend WithEvents GroupControl2 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents lbTotalDev As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbFactura As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbCliente As DevExpress.XtraEditors.LabelControl
    Friend WithEvents btnGenerarDevolucion As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnAtrasDetalle As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents GridDetalleDev As DevExpress.XtraGrid.GridControl
    Friend WithEvents GridView1 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents TblDetalleDevolucionBindingSource1 As BindingSource
    Friend WithEvents colCODPROD As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDESPROD As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colUNVENDIDAS As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colUNDEVUELTAS As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colIMPORTE1 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents TblDetalleDevolucionBindingSource As BindingSource
    Friend WithEvents txtFechaDev As DevExpress.XtraEditors.DateEdit
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl9 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmbObs As ComboBox
    Friend WithEvents lbCorrelativoDev As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmbCoddocDev As ComboBox
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents colNOMEMPLEADO As DevExpress.XtraGrid.Columns.GridColumn
End Class

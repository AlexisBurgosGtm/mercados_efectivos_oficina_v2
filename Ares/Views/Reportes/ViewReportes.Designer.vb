<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ViewReportes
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ViewReportes))
        Me.cmdBiComprasFechas = New DevExpress.XtraEditors.SimpleButton()
        Me.cmdBiVentasMarca = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl136 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl216 = New DevExpress.XtraEditors.LabelControl()
        Me.btnVentasProducto = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl213 = New DevExpress.XtraEditors.LabelControl()
        Me.cmdBiVentasDocumento = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl114 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl172 = New DevExpress.XtraEditors.LabelControl()
        Me.txtReportesFechaFinal = New DevExpress.XtraEditors.DateEdit()
        Me.LabelControl171 = New DevExpress.XtraEditors.LabelControl()
        Me.txtReportesFechaInicial = New DevExpress.XtraEditors.DateEdit()
        Me.LabelControl170 = New DevExpress.XtraEditors.LabelControl()
        Me.btnRptVentasVendedorProductoExcel = New DevExpress.XtraEditors.SimpleButton()
        Me.btnReporteGeneral = New DevExpress.XtraEditors.SimpleButton()
        Me.btnRptVentasProductoVendedor = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl6 = New DevExpress.XtraEditors.LabelControl()
        Me.btnRptGastos = New DevExpress.XtraEditors.SimpleButton()
        Me.btnRptVentasRepartidor = New DevExpress.XtraEditors.SimpleButton()
        Me.btnRptVtaClientes = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl()
        Me.BarManager1 = New DevExpress.XtraBars.BarManager(Me.components)
        Me.barDockControlTop = New DevExpress.XtraBars.BarDockControl()
        Me.barDockControlBottom = New DevExpress.XtraBars.BarDockControl()
        Me.barDockControlLeft = New DevExpress.XtraBars.BarDockControl()
        Me.barDockControlRight = New DevExpress.XtraBars.BarDockControl()
        Me.RadMenBtnExportar = New DevExpress.XtraBars.BarButtonItem()
        Me.RadMenBtnImprimir = New DevExpress.XtraBars.BarButtonItem()
        Me.DsReports1 = New Ares.DSReports()
        Me.TblPivotGeneralBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DSReports = New Ares.DSReports()
        Me.RadMenPivot = New DevExpress.XtraBars.Ribbon.RadialMenu(Me.components)
        Me.GridReportes = New DevExpress.XtraGrid.GridControl()
        Me.GridView1 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.dgvExports = New System.Windows.Forms.DataGridView()
        Me.btnRptRevisionDatos = New DevExpress.XtraEditors.SimpleButton()
        Me.gridRevision = New DevExpress.XtraGrid.GridControl()
        Me.TblRepRevisionBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.GridView2 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.colTIPO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colNOMEMPLEADO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colMUNICIPIO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDEPARTAMENTO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCODPRODUCTO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colPRODUCTO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colTOTALUNIDADES = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colFARDOS = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colTOTALCOSTO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colTOTALPRECIO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colUTILIDADQ = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDESMARCA = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDESCLAUNO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCODIGORUTA = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.GroupControl1 = New DevExpress.XtraEditors.GroupControl()
        Me.GridExportInventario = New DevExpress.XtraGrid.GridControl()
        Me.TblInventarioExportBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetInventarios = New Ares.DataSetInventarios()
        Me.GridView3 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.colEMPRESA = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCODPROD = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCODIGOALTERNO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDESPROD = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colUXC = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colEXISTENCIA = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colFARDOS1 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCOSTO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colTOTALCOSTO1 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDESMARCA1 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.SimpleButton1 = New DevExpress.XtraEditors.SimpleButton()
        Me.SimpleButton2 = New DevExpress.XtraEditors.SimpleButton()
        Me.cmbReporteProveedor = New System.Windows.Forms.ComboBox()
        Me.LabelControl33 = New DevExpress.XtraEditors.LabelControl()
        Me.btnReporteGeneralProveedor = New DevExpress.XtraEditors.SimpleButton()
        Me.btnInventarioProveedor = New DevExpress.XtraEditors.SimpleButton()
        CType(Me.txtReportesFechaFinal.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtReportesFechaFinal.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtReportesFechaInicial.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtReportesFechaInicial.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BarManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DsReports1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblPivotGeneralBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DSReports, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadMenPivot, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridReportes, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        CType(Me.dgvExports, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gridRevision, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblRepRevisionBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl1.SuspendLayout()
        CType(Me.GridExportInventario, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblInventarioExportBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetInventarios, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'cmdBiComprasFechas
        '
        Me.cmdBiComprasFechas.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cmdBiComprasFechas.Appearance.BorderColor = System.Drawing.Color.Silver
        Me.cmdBiComprasFechas.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdBiComprasFechas.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.cmdBiComprasFechas.Appearance.Options.UseBackColor = True
        Me.cmdBiComprasFechas.Appearance.Options.UseBorderColor = True
        Me.cmdBiComprasFechas.Appearance.Options.UseFont = True
        Me.cmdBiComprasFechas.Appearance.Options.UseForeColor = True
        Me.cmdBiComprasFechas.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.cmdBiComprasFechas.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cmdBiComprasFechas.ImageOptions.Image = CType(resources.GetObject("cmdBiComprasFechas.ImageOptions.Image"), System.Drawing.Image)
        Me.cmdBiComprasFechas.Location = New System.Drawing.Point(564, 121)
        Me.cmdBiComprasFechas.Name = "cmdBiComprasFechas"
        Me.cmdBiComprasFechas.Size = New System.Drawing.Size(166, 41)
        Me.cmdBiComprasFechas.TabIndex = 240
        Me.cmdBiComprasFechas.Text = "Compras xFecha"
        '
        'cmdBiVentasMarca
        '
        Me.cmdBiVentasMarca.Appearance.BackColor = System.Drawing.Color.White
        Me.cmdBiVentasMarca.Appearance.BorderColor = System.Drawing.Color.Silver
        Me.cmdBiVentasMarca.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdBiVentasMarca.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.cmdBiVentasMarca.Appearance.Options.UseBackColor = True
        Me.cmdBiVentasMarca.Appearance.Options.UseBorderColor = True
        Me.cmdBiVentasMarca.Appearance.Options.UseFont = True
        Me.cmdBiVentasMarca.Appearance.Options.UseForeColor = True
        Me.cmdBiVentasMarca.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.cmdBiVentasMarca.ImageOptions.Image = CType(resources.GetObject("cmdBiVentasMarca.ImageOptions.Image"), System.Drawing.Image)
        Me.cmdBiVentasMarca.Location = New System.Drawing.Point(453, 80)
        Me.cmdBiVentasMarca.Name = "cmdBiVentasMarca"
        Me.cmdBiVentasMarca.Size = New System.Drawing.Size(97, 28)
        Me.cmdBiVentasMarca.TabIndex = 237
        Me.cmdBiVentasMarca.Text = "Ver"
        '
        'LabelControl136
        '
        Me.LabelControl136.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl136.Appearance.Options.UseFont = True
        Me.LabelControl136.Location = New System.Drawing.Point(14, 82)
        Me.LabelControl136.Name = "LabelControl136"
        Me.LabelControl136.Size = New System.Drawing.Size(133, 19)
        Me.LabelControl136.TabIndex = 235
        Me.LabelControl136.Text = "- Ventas por Marca"
        '
        'LabelControl216
        '
        Me.LabelControl216.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl216.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.LabelControl216.Appearance.Options.UseFont = True
        Me.LabelControl216.Appearance.Options.UseForeColor = True
        Me.LabelControl216.Location = New System.Drawing.Point(16, 57)
        Me.LabelControl216.Name = "LabelControl216"
        Me.LabelControl216.Size = New System.Drawing.Size(95, 19)
        Me.LabelControl216.TabIndex = 234
        Me.LabelControl216.Text = "Parámetros"
        '
        'btnVentasProducto
        '
        Me.btnVentasProducto.Appearance.BackColor = System.Drawing.Color.White
        Me.btnVentasProducto.Appearance.BorderColor = System.Drawing.Color.Silver
        Me.btnVentasProducto.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnVentasProducto.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.btnVentasProducto.Appearance.Options.UseBackColor = True
        Me.btnVentasProducto.Appearance.Options.UseBorderColor = True
        Me.btnVentasProducto.Appearance.Options.UseFont = True
        Me.btnVentasProducto.Appearance.Options.UseForeColor = True
        Me.btnVentasProducto.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.btnVentasProducto.ImageOptions.Image = CType(resources.GetObject("btnVentasProducto.ImageOptions.Image"), System.Drawing.Image)
        Me.btnVentasProducto.Location = New System.Drawing.Point(453, 39)
        Me.btnVentasProducto.Name = "btnVentasProducto"
        Me.btnVentasProducto.Size = New System.Drawing.Size(97, 28)
        Me.btnVentasProducto.TabIndex = 233
        Me.btnVentasProducto.Text = "Ver"
        '
        'LabelControl213
        '
        Me.LabelControl213.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl213.Appearance.Options.UseFont = True
        Me.LabelControl213.Location = New System.Drawing.Point(14, 42)
        Me.LabelControl213.Name = "LabelControl213"
        Me.LabelControl213.Size = New System.Drawing.Size(225, 19)
        Me.LabelControl213.TabIndex = 231
        Me.LabelControl213.Text = "- Ventas por Producto Resumen"
        '
        'cmdBiVentasDocumento
        '
        Me.cmdBiVentasDocumento.Appearance.BackColor = System.Drawing.Color.White
        Me.cmdBiVentasDocumento.Appearance.BorderColor = System.Drawing.Color.Silver
        Me.cmdBiVentasDocumento.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdBiVentasDocumento.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.cmdBiVentasDocumento.Appearance.Options.UseBackColor = True
        Me.cmdBiVentasDocumento.Appearance.Options.UseBorderColor = True
        Me.cmdBiVentasDocumento.Appearance.Options.UseFont = True
        Me.cmdBiVentasDocumento.Appearance.Options.UseForeColor = True
        Me.cmdBiVentasDocumento.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.cmdBiVentasDocumento.ImageOptions.Image = CType(resources.GetObject("cmdBiVentasDocumento.ImageOptions.Image"), System.Drawing.Image)
        Me.cmdBiVentasDocumento.Location = New System.Drawing.Point(268, 18)
        Me.cmdBiVentasDocumento.Name = "cmdBiVentasDocumento"
        Me.cmdBiVentasDocumento.Size = New System.Drawing.Size(97, 28)
        Me.cmdBiVentasDocumento.TabIndex = 227
        Me.cmdBiVentasDocumento.Text = "Ver"
        '
        'LabelControl114
        '
        Me.LabelControl114.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl114.Appearance.Options.UseFont = True
        Me.LabelControl114.Location = New System.Drawing.Point(6, 20)
        Me.LabelControl114.Name = "LabelControl114"
        Me.LabelControl114.Size = New System.Drawing.Size(173, 19)
        Me.LabelControl114.TabIndex = 220
        Me.LabelControl114.Text = "- Ventas por Documento"
        '
        'LabelControl172
        '
        Me.LabelControl172.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl172.Appearance.Options.UseFont = True
        Me.LabelControl172.Location = New System.Drawing.Point(250, 82)
        Me.LabelControl172.Name = "LabelControl172"
        Me.LabelControl172.Size = New System.Drawing.Size(84, 19)
        Me.LabelControl172.TabIndex = 217
        Me.LabelControl172.Text = "Fecha Final:"
        '
        'txtReportesFechaFinal
        '
        Me.txtReportesFechaFinal.EditValue = Nothing
        Me.txtReportesFechaFinal.Location = New System.Drawing.Point(342, 79)
        Me.txtReportesFechaFinal.Name = "txtReportesFechaFinal"
        Me.txtReportesFechaFinal.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtReportesFechaFinal.Properties.Appearance.Options.UseFont = True
        Me.txtReportesFechaFinal.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.txtReportesFechaFinal.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.txtReportesFechaFinal.Size = New System.Drawing.Size(114, 26)
        Me.txtReportesFechaFinal.TabIndex = 219
        '
        'LabelControl171
        '
        Me.LabelControl171.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl171.Appearance.Options.UseFont = True
        Me.LabelControl171.Location = New System.Drawing.Point(16, 81)
        Me.LabelControl171.Name = "LabelControl171"
        Me.LabelControl171.Size = New System.Drawing.Size(93, 19)
        Me.LabelControl171.TabIndex = 216
        Me.LabelControl171.Text = "Fecha Inicial:"
        '
        'txtReportesFechaInicial
        '
        Me.txtReportesFechaInicial.EditValue = Nothing
        Me.txtReportesFechaInicial.Location = New System.Drawing.Point(115, 79)
        Me.txtReportesFechaInicial.Name = "txtReportesFechaInicial"
        Me.txtReportesFechaInicial.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtReportesFechaInicial.Properties.Appearance.Options.UseFont = True
        Me.txtReportesFechaInicial.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.txtReportesFechaInicial.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.txtReportesFechaInicial.Size = New System.Drawing.Size(114, 26)
        Me.txtReportesFechaInicial.TabIndex = 218
        '
        'LabelControl170
        '
        Me.LabelControl170.Appearance.Font = New System.Drawing.Font("Tahoma", 20.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl170.Appearance.ForeColor = System.Drawing.Color.SteelBlue
        Me.LabelControl170.Appearance.Options.UseFont = True
        Me.LabelControl170.Appearance.Options.UseForeColor = True
        Me.LabelControl170.Location = New System.Drawing.Point(76, 15)
        Me.LabelControl170.Name = "LabelControl170"
        Me.LabelControl170.Size = New System.Drawing.Size(106, 33)
        Me.LabelControl170.TabIndex = 215
        Me.LabelControl170.Text = "Reportes"
        '
        'btnRptVentasVendedorProductoExcel
        '
        Me.btnRptVentasVendedorProductoExcel.Appearance.BackColor = System.Drawing.Color.DarkTurquoise
        Me.btnRptVentasVendedorProductoExcel.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRptVentasVendedorProductoExcel.Appearance.ForeColor = System.Drawing.Color.White
        Me.btnRptVentasVendedorProductoExcel.Appearance.Options.UseBackColor = True
        Me.btnRptVentasVendedorProductoExcel.Appearance.Options.UseFont = True
        Me.btnRptVentasVendedorProductoExcel.Appearance.Options.UseForeColor = True
        Me.btnRptVentasVendedorProductoExcel.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.btnRptVentasVendedorProductoExcel.ImageOptions.Image = CType(resources.GetObject("btnRptVentasVendedorProductoExcel.ImageOptions.Image"), System.Drawing.Image)
        Me.btnRptVentasVendedorProductoExcel.Location = New System.Drawing.Point(569, 168)
        Me.btnRptVentasVendedorProductoExcel.Name = "btnRptVentasVendedorProductoExcel"
        Me.btnRptVentasVendedorProductoExcel.Size = New System.Drawing.Size(124, 28)
        Me.btnRptVentasVendedorProductoExcel.TabIndex = 265
        Me.btnRptVentasVendedorProductoExcel.Text = "Exportar"
        '
        'btnReporteGeneral
        '
        Me.btnReporteGeneral.Appearance.BackColor = System.Drawing.Color.DarkTurquoise
        Me.btnReporteGeneral.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnReporteGeneral.Appearance.ForeColor = System.Drawing.Color.White
        Me.btnReporteGeneral.Appearance.Options.UseBackColor = True
        Me.btnReporteGeneral.Appearance.Options.UseFont = True
        Me.btnReporteGeneral.Appearance.Options.UseForeColor = True
        Me.btnReporteGeneral.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.btnReporteGeneral.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnReporteGeneral.ImageOptions.Image = CType(resources.GetObject("btnReporteGeneral.ImageOptions.Image"), System.Drawing.Image)
        Me.btnReporteGeneral.Location = New System.Drawing.Point(16, 121)
        Me.btnReporteGeneral.Name = "btnReporteGeneral"
        Me.btnReporteGeneral.Size = New System.Drawing.Size(145, 41)
        Me.btnReporteGeneral.TabIndex = 250
        Me.btnReporteGeneral.Text = "Reporte General"
        '
        'btnRptVentasProductoVendedor
        '
        Me.btnRptVentasProductoVendedor.Appearance.BackColor = System.Drawing.Color.White
        Me.btnRptVentasProductoVendedor.Appearance.BorderColor = System.Drawing.Color.Silver
        Me.btnRptVentasProductoVendedor.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRptVentasProductoVendedor.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.btnRptVentasProductoVendedor.Appearance.Options.UseBackColor = True
        Me.btnRptVentasProductoVendedor.Appearance.Options.UseBorderColor = True
        Me.btnRptVentasProductoVendedor.Appearance.Options.UseFont = True
        Me.btnRptVentasProductoVendedor.Appearance.Options.UseForeColor = True
        Me.btnRptVentasProductoVendedor.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.btnRptVentasProductoVendedor.ImageOptions.Image = CType(resources.GetObject("btnRptVentasProductoVendedor.ImageOptions.Image"), System.Drawing.Image)
        Me.btnRptVentasProductoVendedor.Location = New System.Drawing.Point(453, 168)
        Me.btnRptVentasProductoVendedor.Name = "btnRptVentasProductoVendedor"
        Me.btnRptVentasProductoVendedor.Size = New System.Drawing.Size(97, 28)
        Me.btnRptVentasProductoVendedor.TabIndex = 264
        Me.btnRptVentasProductoVendedor.Text = "Ver"
        '
        'LabelControl6
        '
        Me.LabelControl6.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl6.Appearance.Options.UseFont = True
        Me.LabelControl6.Location = New System.Drawing.Point(14, 171)
        Me.LabelControl6.Name = "LabelControl6"
        Me.LabelControl6.Size = New System.Drawing.Size(336, 19)
        Me.LabelControl6.TabIndex = 263
        Me.LabelControl6.Text = "- Ventas por Vendedor y Producto (comisiones)"
        '
        'btnRptGastos
        '
        Me.btnRptGastos.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnRptGastos.Appearance.BorderColor = System.Drawing.Color.Silver
        Me.btnRptGastos.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRptGastos.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.btnRptGastos.Appearance.Options.UseBackColor = True
        Me.btnRptGastos.Appearance.Options.UseBorderColor = True
        Me.btnRptGastos.Appearance.Options.UseFont = True
        Me.btnRptGastos.Appearance.Options.UseForeColor = True
        Me.btnRptGastos.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.btnRptGastos.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnRptGastos.ImageOptions.Image = CType(resources.GetObject("btnRptGastos.ImageOptions.Image"), System.Drawing.Image)
        Me.btnRptGastos.Location = New System.Drawing.Point(758, 121)
        Me.btnRptGastos.Name = "btnRptGastos"
        Me.btnRptGastos.Size = New System.Drawing.Size(166, 41)
        Me.btnRptGastos.TabIndex = 251
        Me.btnRptGastos.Text = "Gastos xFecha"
        '
        'btnRptVentasRepartidor
        '
        Me.btnRptVentasRepartidor.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnRptVentasRepartidor.Appearance.BorderColor = System.Drawing.Color.DimGray
        Me.btnRptVentasRepartidor.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRptVentasRepartidor.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.btnRptVentasRepartidor.Appearance.Options.UseBackColor = True
        Me.btnRptVentasRepartidor.Appearance.Options.UseBorderColor = True
        Me.btnRptVentasRepartidor.Appearance.Options.UseFont = True
        Me.btnRptVentasRepartidor.Appearance.Options.UseForeColor = True
        Me.btnRptVentasRepartidor.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.btnRptVentasRepartidor.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnRptVentasRepartidor.ImageOptions.Image = CType(resources.GetObject("btnRptVentasRepartidor.ImageOptions.Image"), System.Drawing.Image)
        Me.btnRptVentasRepartidor.Location = New System.Drawing.Point(187, 121)
        Me.btnRptVentasRepartidor.Name = "btnRptVentasRepartidor"
        Me.btnRptVentasRepartidor.Size = New System.Drawing.Size(166, 41)
        Me.btnRptVentasRepartidor.TabIndex = 247
        Me.btnRptVentasRepartidor.Text = "Efectividad Reparto"
        '
        'btnRptVtaClientes
        '
        Me.btnRptVtaClientes.Appearance.BackColor = System.Drawing.Color.White
        Me.btnRptVtaClientes.Appearance.BorderColor = System.Drawing.Color.Silver
        Me.btnRptVtaClientes.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRptVtaClientes.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.btnRptVtaClientes.Appearance.Options.UseBackColor = True
        Me.btnRptVtaClientes.Appearance.Options.UseBorderColor = True
        Me.btnRptVtaClientes.Appearance.Options.UseFont = True
        Me.btnRptVtaClientes.Appearance.Options.UseForeColor = True
        Me.btnRptVtaClientes.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.btnRptVtaClientes.ImageOptions.Image = CType(resources.GetObject("btnRptVtaClientes.ImageOptions.Image"), System.Drawing.Image)
        Me.btnRptVtaClientes.Location = New System.Drawing.Point(453, 121)
        Me.btnRptVtaClientes.Name = "btnRptVtaClientes"
        Me.btnRptVtaClientes.Size = New System.Drawing.Size(97, 28)
        Me.btnRptVtaClientes.TabIndex = 244
        Me.btnRptVtaClientes.Text = "Ver"
        '
        'LabelControl2
        '
        Me.LabelControl2.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl2.Appearance.Options.UseFont = True
        Me.LabelControl2.Location = New System.Drawing.Point(14, 123)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(266, 19)
        Me.LabelControl2.TabIndex = 242
        Me.LabelControl2.Text = "- Ventas por Cliente (mayor a menor)"
        '
        'BarManager1
        '
        Me.BarManager1.DockControls.Add(Me.barDockControlTop)
        Me.BarManager1.DockControls.Add(Me.barDockControlBottom)
        Me.BarManager1.DockControls.Add(Me.barDockControlLeft)
        Me.BarManager1.DockControls.Add(Me.barDockControlRight)
        Me.BarManager1.Form = Me
        Me.BarManager1.Items.AddRange(New DevExpress.XtraBars.BarItem() {Me.RadMenBtnExportar, Me.RadMenBtnImprimir})
        Me.BarManager1.MaxItemId = 2
        '
        'barDockControlTop
        '
        Me.barDockControlTop.CausesValidation = False
        Me.barDockControlTop.Dock = System.Windows.Forms.DockStyle.Top
        Me.barDockControlTop.Location = New System.Drawing.Point(0, 0)
        Me.barDockControlTop.Manager = Me.BarManager1
        Me.barDockControlTop.Size = New System.Drawing.Size(1113, 0)
        '
        'barDockControlBottom
        '
        Me.barDockControlBottom.CausesValidation = False
        Me.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.barDockControlBottom.Location = New System.Drawing.Point(0, 696)
        Me.barDockControlBottom.Manager = Me.BarManager1
        Me.barDockControlBottom.Size = New System.Drawing.Size(1113, 0)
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
        Me.barDockControlRight.Location = New System.Drawing.Point(1113, 0)
        Me.barDockControlRight.Manager = Me.BarManager1
        Me.barDockControlRight.Size = New System.Drawing.Size(0, 696)
        '
        'RadMenBtnExportar
        '
        Me.RadMenBtnExportar.Caption = "Exportar Excel"
        Me.RadMenBtnExportar.CloseRadialMenuOnItemClick = True
        Me.RadMenBtnExportar.Id = 0
        Me.RadMenBtnExportar.ImageOptions.Image = CType(resources.GetObject("RadMenBtnExportar.ImageOptions.Image"), System.Drawing.Image)
        Me.RadMenBtnExportar.Name = "RadMenBtnExportar"
        '
        'RadMenBtnImprimir
        '
        Me.RadMenBtnImprimir.Caption = "Imprimir"
        Me.RadMenBtnImprimir.CloseRadialMenuOnItemClick = True
        Me.RadMenBtnImprimir.Id = 1
        Me.RadMenBtnImprimir.ImageOptions.Image = CType(resources.GetObject("RadMenBtnImprimir.ImageOptions.Image"), System.Drawing.Image)
        Me.RadMenBtnImprimir.Name = "RadMenBtnImprimir"
        '
        'DsReports1
        '
        Me.DsReports1.DataSetName = "DSReports"
        Me.DsReports1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'TblPivotGeneralBindingSource
        '
        Me.TblPivotGeneralBindingSource.DataMember = "tblPivotGeneral"
        Me.TblPivotGeneralBindingSource.DataSource = Me.DSReports
        '
        'DSReports
        '
        Me.DSReports.DataSetName = "DSReports"
        Me.DSReports.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'RadMenPivot
        '
        Me.RadMenPivot.AutoExpand = True
        Me.RadMenPivot.Glyph = CType(resources.GetObject("RadMenPivot.Glyph"), System.Drawing.Image)
        Me.RadMenPivot.ItemAutoSize = DevExpress.XtraBars.Ribbon.RadialMenuItemAutoSize.Spring
        Me.RadMenPivot.LinksPersistInfo.AddRange(New DevExpress.XtraBars.LinkPersistInfo() {New DevExpress.XtraBars.LinkPersistInfo(Me.RadMenBtnExportar), New DevExpress.XtraBars.LinkPersistInfo(Me.RadMenBtnImprimir)})
        Me.RadMenPivot.Manager = Me.BarManager1
        Me.RadMenPivot.Name = "RadMenPivot"
        '
        'GridReportes
        '
        Me.GridReportes.Location = New System.Drawing.Point(5, -75)
        Me.GridReportes.MainView = Me.GridView1
        Me.GridReportes.MenuManager = Me.BarManager1
        Me.GridReportes.Name = "GridReportes"
        Me.GridReportes.Size = New System.Drawing.Size(1079, 62)
        Me.GridReportes.TabIndex = 251
        Me.GridReportes.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridView1})
        '
        'GridView1
        '
        Me.GridView1.GridControl = Me.GridReportes
        Me.GridView1.Name = "GridView1"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.btnRptVentasVendedorProductoExcel)
        Me.GroupBox1.Controls.Add(Me.btnVentasProducto)
        Me.GroupBox1.Controls.Add(Me.LabelControl213)
        Me.GroupBox1.Controls.Add(Me.btnRptVentasProductoVendedor)
        Me.GroupBox1.Controls.Add(Me.LabelControl136)
        Me.GroupBox1.Controls.Add(Me.cmdBiVentasMarca)
        Me.GroupBox1.Controls.Add(Me.LabelControl2)
        Me.GroupBox1.Controls.Add(Me.LabelControl114)
        Me.GroupBox1.Controls.Add(Me.LabelControl6)
        Me.GroupBox1.Controls.Add(Me.btnRptVtaClientes)
        Me.GroupBox1.Controls.Add(Me.cmdBiVentasDocumento)
        Me.GroupBox1.Location = New System.Drawing.Point(970, 9)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(114, 82)
        Me.GroupBox1.TabIndex = 266
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Reportes anteriores"
        Me.GroupBox1.Visible = False
        '
        'dgvExports
        '
        Me.dgvExports.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvExports.Location = New System.Drawing.Point(3, 711)
        Me.dgvExports.Name = "dgvExports"
        Me.dgvExports.Size = New System.Drawing.Size(1038, 198)
        Me.dgvExports.TabIndex = 267
        '
        'btnRptRevisionDatos
        '
        Me.btnRptRevisionDatos.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnRptRevisionDatos.Appearance.BorderColor = System.Drawing.Color.Silver
        Me.btnRptRevisionDatos.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRptRevisionDatos.Appearance.ForeColor = System.Drawing.Color.White
        Me.btnRptRevisionDatos.Appearance.Options.UseBackColor = True
        Me.btnRptRevisionDatos.Appearance.Options.UseBorderColor = True
        Me.btnRptRevisionDatos.Appearance.Options.UseFont = True
        Me.btnRptRevisionDatos.Appearance.Options.UseForeColor = True
        Me.btnRptRevisionDatos.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.btnRptRevisionDatos.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnRptRevisionDatos.ImageOptions.Image = CType(resources.GetObject("btnRptRevisionDatos.ImageOptions.Image"), System.Drawing.Image)
        Me.btnRptRevisionDatos.Location = New System.Drawing.Point(374, 121)
        Me.btnRptRevisionDatos.Name = "btnRptRevisionDatos"
        Me.btnRptRevisionDatos.Size = New System.Drawing.Size(166, 41)
        Me.btnRptRevisionDatos.TabIndex = 272
        Me.btnRptRevisionDatos.Text = "Revisión Datos"
        '
        'gridRevision
        '
        Me.gridRevision.DataSource = Me.TblRepRevisionBindingSource
        Me.gridRevision.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gridRevision.Location = New System.Drawing.Point(2, 22)
        Me.gridRevision.MainView = Me.GridView2
        Me.gridRevision.MenuManager = Me.BarManager1
        Me.gridRevision.Name = "gridRevision"
        Me.gridRevision.Size = New System.Drawing.Size(1064, 389)
        Me.gridRevision.TabIndex = 273
        Me.gridRevision.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridView2})
        '
        'TblRepRevisionBindingSource
        '
        Me.TblRepRevisionBindingSource.DataMember = "tblRepRevision"
        Me.TblRepRevisionBindingSource.DataSource = Me.DsReports1
        '
        'GridView2
        '
        Me.GridView2.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.colTIPO, Me.colNOMEMPLEADO, Me.colMUNICIPIO, Me.colDEPARTAMENTO, Me.colCODPRODUCTO, Me.colPRODUCTO, Me.colTOTALUNIDADES, Me.colFARDOS, Me.colTOTALCOSTO, Me.colTOTALPRECIO, Me.colUTILIDADQ, Me.colDESMARCA, Me.colDESCLAUNO, Me.colCODIGORUTA})
        Me.GridView2.GridControl = Me.gridRevision
        Me.GridView2.GroupSummary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "FARDOS", Nothing, "(FARDOS: SUM={0:0.##})"), New DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "TOTALCOSTO", Nothing, "c2"), New DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "TOTALPRECIO", Nothing, "(TOTALPRECIO: SUM={0:0.##})"), New DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "UTILIDADQ", Nothing, "(UTILIDADQ: SUM={0:0.##})")})
        Me.GridView2.Name = "GridView2"
        Me.GridView2.OptionsView.ShowFooter = True
        '
        'colTIPO
        '
        Me.colTIPO.FieldName = "TIPO"
        Me.colTIPO.Name = "colTIPO"
        Me.colTIPO.Visible = True
        Me.colTIPO.VisibleIndex = 0
        Me.colTIPO.Width = 46
        '
        'colNOMEMPLEADO
        '
        Me.colNOMEMPLEADO.FieldName = "NOMEMPLEADO"
        Me.colNOMEMPLEADO.Name = "colNOMEMPLEADO"
        Me.colNOMEMPLEADO.Visible = True
        Me.colNOMEMPLEADO.VisibleIndex = 1
        Me.colNOMEMPLEADO.Width = 76
        '
        'colMUNICIPIO
        '
        Me.colMUNICIPIO.FieldName = "MUNICIPIO"
        Me.colMUNICIPIO.Name = "colMUNICIPIO"
        Me.colMUNICIPIO.Visible = True
        Me.colMUNICIPIO.VisibleIndex = 2
        Me.colMUNICIPIO.Width = 76
        '
        'colDEPARTAMENTO
        '
        Me.colDEPARTAMENTO.FieldName = "DEPARTAMENTO"
        Me.colDEPARTAMENTO.Name = "colDEPARTAMENTO"
        Me.colDEPARTAMENTO.Visible = True
        Me.colDEPARTAMENTO.VisibleIndex = 3
        Me.colDEPARTAMENTO.Width = 76
        '
        'colCODPRODUCTO
        '
        Me.colCODPRODUCTO.FieldName = "CODPRODUCTO"
        Me.colCODPRODUCTO.Name = "colCODPRODUCTO"
        Me.colCODPRODUCTO.Visible = True
        Me.colCODPRODUCTO.VisibleIndex = 4
        Me.colCODPRODUCTO.Width = 76
        '
        'colPRODUCTO
        '
        Me.colPRODUCTO.FieldName = "PRODUCTO"
        Me.colPRODUCTO.Name = "colPRODUCTO"
        Me.colPRODUCTO.Visible = True
        Me.colPRODUCTO.VisibleIndex = 5
        Me.colPRODUCTO.Width = 76
        '
        'colTOTALUNIDADES
        '
        Me.colTOTALUNIDADES.FieldName = "TOTALUNIDADES"
        Me.colTOTALUNIDADES.Name = "colTOTALUNIDADES"
        Me.colTOTALUNIDADES.Visible = True
        Me.colTOTALUNIDADES.VisibleIndex = 6
        Me.colTOTALUNIDADES.Width = 76
        '
        'colFARDOS
        '
        Me.colFARDOS.FieldName = "FARDOS"
        Me.colFARDOS.Name = "colFARDOS"
        Me.colFARDOS.Visible = True
        Me.colFARDOS.VisibleIndex = 7
        Me.colFARDOS.Width = 76
        '
        'colTOTALCOSTO
        '
        Me.colTOTALCOSTO.FieldName = "TOTALCOSTO"
        Me.colTOTALCOSTO.Name = "colTOTALCOSTO"
        Me.colTOTALCOSTO.Visible = True
        Me.colTOTALCOSTO.VisibleIndex = 8
        Me.colTOTALCOSTO.Width = 76
        '
        'colTOTALPRECIO
        '
        Me.colTOTALPRECIO.FieldName = "TOTALPRECIO"
        Me.colTOTALPRECIO.Name = "colTOTALPRECIO"
        Me.colTOTALPRECIO.Visible = True
        Me.colTOTALPRECIO.VisibleIndex = 9
        Me.colTOTALPRECIO.Width = 76
        '
        'colUTILIDADQ
        '
        Me.colUTILIDADQ.FieldName = "UTILIDADQ"
        Me.colUTILIDADQ.Name = "colUTILIDADQ"
        Me.colUTILIDADQ.Visible = True
        Me.colUTILIDADQ.VisibleIndex = 10
        Me.colUTILIDADQ.Width = 76
        '
        'colDESMARCA
        '
        Me.colDESMARCA.FieldName = "DESMARCA"
        Me.colDESMARCA.Name = "colDESMARCA"
        Me.colDESMARCA.Visible = True
        Me.colDESMARCA.VisibleIndex = 11
        Me.colDESMARCA.Width = 76
        '
        'colDESCLAUNO
        '
        Me.colDESCLAUNO.FieldName = "DESCLAUNO"
        Me.colDESCLAUNO.Name = "colDESCLAUNO"
        Me.colDESCLAUNO.Visible = True
        Me.colDESCLAUNO.VisibleIndex = 12
        Me.colDESCLAUNO.Width = 76
        '
        'colCODIGORUTA
        '
        Me.colCODIGORUTA.FieldName = "CODIGORUTA"
        Me.colCODIGORUTA.Name = "colCODIGORUTA"
        Me.colCODIGORUTA.Visible = True
        Me.colCODIGORUTA.VisibleIndex = 13
        Me.colCODIGORUTA.Width = 88
        '
        'GroupControl1
        '
        Me.GroupControl1.Controls.Add(Me.GridExportInventario)
        Me.GroupControl1.Controls.Add(Me.gridRevision)
        Me.GroupControl1.Location = New System.Drawing.Point(16, 262)
        Me.GroupControl1.Name = "GroupControl1"
        Me.GroupControl1.Size = New System.Drawing.Size(1068, 413)
        Me.GroupControl1.TabIndex = 274
        Me.GroupControl1.Text = "Datos para Revisión"
        '
        'GridExportInventario
        '
        Me.GridExportInventario.DataSource = Me.TblInventarioExportBindingSource
        Me.GridExportInventario.Location = New System.Drawing.Point(19, 62)
        Me.GridExportInventario.MainView = Me.GridView3
        Me.GridExportInventario.MenuManager = Me.BarManager1
        Me.GridExportInventario.Name = "GridExportInventario"
        Me.GridExportInventario.Size = New System.Drawing.Size(1031, 200)
        Me.GridExportInventario.TabIndex = 788
        Me.GridExportInventario.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridView3})
        Me.GridExportInventario.Visible = False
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
        'GridView3
        '
        Me.GridView3.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.colEMPRESA, Me.colCODPROD, Me.colCODIGOALTERNO, Me.colDESPROD, Me.colUXC, Me.colEXISTENCIA, Me.colFARDOS1, Me.colCOSTO, Me.colTOTALCOSTO1, Me.colDESMARCA1})
        Me.GridView3.GridControl = Me.GridExportInventario
        Me.GridView3.Name = "GridView3"
        Me.GridView3.OptionsView.ShowFooter = True
        '
        'colEMPRESA
        '
        Me.colEMPRESA.FieldName = "EMPRESA"
        Me.colEMPRESA.Name = "colEMPRESA"
        Me.colEMPRESA.Visible = True
        Me.colEMPRESA.VisibleIndex = 0
        '
        'colCODPROD
        '
        Me.colCODPROD.FieldName = "CODPROD"
        Me.colCODPROD.Name = "colCODPROD"
        Me.colCODPROD.Visible = True
        Me.colCODPROD.VisibleIndex = 1
        '
        'colCODIGOALTERNO
        '
        Me.colCODIGOALTERNO.FieldName = "CODIGOALTERNO"
        Me.colCODIGOALTERNO.Name = "colCODIGOALTERNO"
        Me.colCODIGOALTERNO.Visible = True
        Me.colCODIGOALTERNO.VisibleIndex = 2
        '
        'colDESPROD
        '
        Me.colDESPROD.FieldName = "DESPROD"
        Me.colDESPROD.Name = "colDESPROD"
        Me.colDESPROD.Visible = True
        Me.colDESPROD.VisibleIndex = 3
        '
        'colUXC
        '
        Me.colUXC.FieldName = "UXC"
        Me.colUXC.Name = "colUXC"
        Me.colUXC.Visible = True
        Me.colUXC.VisibleIndex = 4
        '
        'colEXISTENCIA
        '
        Me.colEXISTENCIA.FieldName = "EXISTENCIA"
        Me.colEXISTENCIA.Name = "colEXISTENCIA"
        Me.colEXISTENCIA.Visible = True
        Me.colEXISTENCIA.VisibleIndex = 5
        '
        'colFARDOS1
        '
        Me.colFARDOS1.FieldName = "FARDOS"
        Me.colFARDOS1.Name = "colFARDOS1"
        Me.colFARDOS1.Visible = True
        Me.colFARDOS1.VisibleIndex = 6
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
        'colDESMARCA1
        '
        Me.colDESMARCA1.FieldName = "DESMARCA"
        Me.colDESMARCA1.Name = "colDESMARCA1"
        Me.colDESMARCA1.Visible = True
        Me.colDESMARCA1.VisibleIndex = 9
        '
        'SimpleButton1
        '
        Me.SimpleButton1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.SimpleButton1.ImageOptions.Image = CType(resources.GetObject("SimpleButton1.ImageOptions.Image"), System.Drawing.Image)
        Me.SimpleButton1.Location = New System.Drawing.Point(1009, 233)
        Me.SimpleButton1.Name = "SimpleButton1"
        Me.SimpleButton1.Size = New System.Drawing.Size(75, 23)
        Me.SimpleButton1.TabIndex = 279
        Me.SimpleButton1.Text = "Exportar"
        '
        'SimpleButton2
        '
        Me.SimpleButton2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.SimpleButton2.ImageOptions.Image = CType(resources.GetObject("SimpleButton2.ImageOptions.Image"), System.Drawing.Image)
        Me.SimpleButton2.Location = New System.Drawing.Point(941, 121)
        Me.SimpleButton2.Name = "SimpleButton2"
        Me.SimpleButton2.Size = New System.Drawing.Size(157, 38)
        Me.SimpleButton2.TabIndex = 284
        Me.SimpleButton2.Text = "Diseñador de Reportes"
        '
        'cmbReporteProveedor
        '
        Me.cmbReporteProveedor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbReporteProveedor.FormattingEnabled = True
        Me.cmbReporteProveedor.Location = New System.Drawing.Point(507, 83)
        Me.cmbReporteProveedor.Name = "cmbReporteProveedor"
        Me.cmbReporteProveedor.Size = New System.Drawing.Size(301, 21)
        Me.cmbReporteProveedor.TabIndex = 781
        '
        'LabelControl33
        '
        Me.LabelControl33.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl33.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.LabelControl33.Appearance.Options.UseFont = True
        Me.LabelControl33.Appearance.Options.UseForeColor = True
        Me.LabelControl33.Location = New System.Drawing.Point(507, 58)
        Me.LabelControl33.Name = "LabelControl33"
        Me.LabelControl33.Size = New System.Drawing.Size(142, 19)
        Me.LabelControl33.TabIndex = 780
        Me.LabelControl33.Text = "Proveedor/Marca"
        '
        'btnReporteGeneralProveedor
        '
        Me.btnReporteGeneralProveedor.Appearance.BackColor = System.Drawing.Color.CadetBlue
        Me.btnReporteGeneralProveedor.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnReporteGeneralProveedor.Appearance.ForeColor = System.Drawing.Color.White
        Me.btnReporteGeneralProveedor.Appearance.Options.UseBackColor = True
        Me.btnReporteGeneralProveedor.Appearance.Options.UseFont = True
        Me.btnReporteGeneralProveedor.Appearance.Options.UseForeColor = True
        Me.btnReporteGeneralProveedor.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.btnReporteGeneralProveedor.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnReporteGeneralProveedor.ImageOptions.Image = CType(resources.GetObject("btnReporteGeneralProveedor.ImageOptions.Image"), System.Drawing.Image)
        Me.btnReporteGeneralProveedor.Location = New System.Drawing.Point(18, 194)
        Me.btnReporteGeneralProveedor.Name = "btnReporteGeneralProveedor"
        Me.btnReporteGeneralProveedor.Size = New System.Drawing.Size(230, 41)
        Me.btnReporteGeneralProveedor.TabIndex = 782
        Me.btnReporteGeneralProveedor.Text = "Reporte General Proveedor"
        '
        'btnInventarioProveedor
        '
        Me.btnInventarioProveedor.Appearance.BackColor = System.Drawing.Color.DarkCyan
        Me.btnInventarioProveedor.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnInventarioProveedor.Appearance.ForeColor = System.Drawing.Color.White
        Me.btnInventarioProveedor.Appearance.Options.UseBackColor = True
        Me.btnInventarioProveedor.Appearance.Options.UseFont = True
        Me.btnInventarioProveedor.Appearance.Options.UseForeColor = True
        Me.btnInventarioProveedor.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.btnInventarioProveedor.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnInventarioProveedor.ImageOptions.Image = CType(resources.GetObject("btnInventarioProveedor.ImageOptions.Image"), System.Drawing.Image)
        Me.btnInventarioProveedor.Location = New System.Drawing.Point(268, 194)
        Me.btnInventarioProveedor.Name = "btnInventarioProveedor"
        Me.btnInventarioProveedor.Size = New System.Drawing.Size(188, 41)
        Me.btnInventarioProveedor.TabIndex = 787
        Me.btnInventarioProveedor.Text = "Inventario Proveedor"
        '
        'ViewReportes
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.btnInventarioProveedor)
        Me.Controls.Add(Me.btnReporteGeneralProveedor)
        Me.Controls.Add(Me.cmbReporteProveedor)
        Me.Controls.Add(Me.LabelControl33)
        Me.Controls.Add(Me.SimpleButton2)
        Me.Controls.Add(Me.SimpleButton1)
        Me.Controls.Add(Me.GroupControl1)
        Me.Controls.Add(Me.btnRptRevisionDatos)
        Me.Controls.Add(Me.dgvExports)
        Me.Controls.Add(Me.btnReporteGeneral)
        Me.Controls.Add(Me.GridReportes)
        Me.Controls.Add(Me.LabelControl216)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.txtReportesFechaFinal)
        Me.Controls.Add(Me.LabelControl170)
        Me.Controls.Add(Me.LabelControl171)
        Me.Controls.Add(Me.txtReportesFechaInicial)
        Me.Controls.Add(Me.btnRptGastos)
        Me.Controls.Add(Me.LabelControl172)
        Me.Controls.Add(Me.btnRptVentasRepartidor)
        Me.Controls.Add(Me.cmdBiComprasFechas)
        Me.Controls.Add(Me.barDockControlLeft)
        Me.Controls.Add(Me.barDockControlRight)
        Me.Controls.Add(Me.barDockControlBottom)
        Me.Controls.Add(Me.barDockControlTop)
        Me.Name = "ViewReportes"
        Me.Size = New System.Drawing.Size(1113, 696)
        CType(Me.txtReportesFechaFinal.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtReportesFechaFinal.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtReportesFechaInicial.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtReportesFechaInicial.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BarManager1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DsReports1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblPivotGeneralBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DSReports, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadMenPivot, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridReportes, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.dgvExports, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gridRevision, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblRepRevisionBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        CType(Me.GridExportInventario, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblInventarioExportBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetInventarios, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents cmdBiComprasFechas As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents cmdBiVentasMarca As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl136 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl216 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents btnVentasProducto As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl213 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmdBiVentasDocumento As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl114 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl172 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtReportesFechaFinal As DevExpress.XtraEditors.DateEdit
    Friend WithEvents LabelControl171 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtReportesFechaInicial As DevExpress.XtraEditors.DateEdit
    Friend WithEvents LabelControl170 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents TblPivotGeneralBindingSource As BindingSource
    Friend WithEvents DSReports As DSReports
    Friend WithEvents DsReports1 As DSReports
    Friend WithEvents RadMenPivot As DevExpress.XtraBars.Ribbon.RadialMenu
    Friend WithEvents RadMenBtnExportar As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents RadMenBtnImprimir As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarManager1 As DevExpress.XtraBars.BarManager
    Friend WithEvents barDockControlTop As DevExpress.XtraBars.BarDockControl
    Friend WithEvents barDockControlBottom As DevExpress.XtraBars.BarDockControl
    Friend WithEvents barDockControlLeft As DevExpress.XtraBars.BarDockControl
    Friend WithEvents barDockControlRight As DevExpress.XtraBars.BarDockControl
    Friend WithEvents btnRptVtaClientes As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents btnRptVentasRepartidor As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnReporteGeneral As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents GridReportes As DevExpress.XtraGrid.GridControl
    Friend WithEvents GridView1 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents btnRptGastos As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnRptVentasVendedorProductoExcel As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnRptVentasProductoVendedor As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl6 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents dgvExports As DataGridView
    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents gridRevision As DevExpress.XtraGrid.GridControl
    Friend WithEvents GridView2 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents btnRptRevisionDatos As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents TblRepRevisionBindingSource As BindingSource
    Friend WithEvents colTIPO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colNOMEMPLEADO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colMUNICIPIO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDEPARTAMENTO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCODPRODUCTO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colPRODUCTO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colTOTALUNIDADES As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colFARDOS As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colTOTALCOSTO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colTOTALPRECIO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colUTILIDADQ As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDESMARCA As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDESCLAUNO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCODIGORUTA As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents SimpleButton1 As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents SimpleButton2 As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnReporteGeneralProveedor As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents cmbReporteProveedor As ComboBox
    Friend WithEvents LabelControl33 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents btnInventarioProveedor As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents GridExportInventario As DevExpress.XtraGrid.GridControl
    Friend WithEvents TblInventarioExportBindingSource As BindingSource
    Friend WithEvents DataSetInventarios As DataSetInventarios
    Friend WithEvents GridView3 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents colEMPRESA As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCODPROD As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCODIGOALTERNO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDESPROD As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colUXC As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colEXISTENCIA As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colFARDOS1 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCOSTO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colTOTALCOSTO1 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDESMARCA1 As DevExpress.XtraGrid.Columns.GridColumn
End Class

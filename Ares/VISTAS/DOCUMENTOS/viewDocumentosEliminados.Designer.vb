<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class viewDocumentosEliminados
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(viewDocumentosEliminados))
        Me.GroupControl1 = New DevExpress.XtraEditors.GroupControl()
        Me.gridDocumentos = New DevExpress.XtraGrid.GridControl()
        Me.TblDocumentosEliminadosBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DSDOCUMENTOS = New Ares.DSDOCUMENTOS()
        Me.GridViewDocumentos = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.colTIPO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCODDOC = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCORRELATIVO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colFECHA = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCODCLIE = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colNOMCLIE = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDIRCLIE = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colUSUARIO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCODEMBARQUE = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colTOTALPRECIO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colST = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colOBSMARCA = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDIRENTREGA = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.cmbAnio = New System.Windows.Forms.ComboBox()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl()
        Me.RadialMenuDocumentos = New DevExpress.XtraBars.Ribbon.RadialMenu(Me.components)
        Me.BarButtonItemImprimir = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButtonItemRecuperar = New DevExpress.XtraBars.BarButtonItem()
        Me.BarManager1 = New DevExpress.XtraBars.BarManager(Me.components)
        Me.barDockControlTop = New DevExpress.XtraBars.BarDockControl()
        Me.barDockControlBottom = New DevExpress.XtraBars.BarDockControl()
        Me.barDockControlLeft = New DevExpress.XtraBars.BarDockControl()
        Me.barDockControlRight = New DevExpress.XtraBars.BarDockControl()
        Me.btnCargar = New DevExpress.XtraEditors.SimpleButton()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl1.SuspendLayout()
        CType(Me.gridDocumentos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblDocumentosEliminadosBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DSDOCUMENTOS, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridViewDocumentos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadialMenuDocumentos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BarManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupControl1
        '
        Me.GroupControl1.Controls.Add(Me.gridDocumentos)
        Me.GroupControl1.Location = New System.Drawing.Point(19, 91)
        Me.GroupControl1.Name = "GroupControl1"
        Me.GroupControl1.Size = New System.Drawing.Size(1310, 524)
        Me.GroupControl1.TabIndex = 0
        Me.GroupControl1.Text = "Doble clic para ver opciones del Documento"
        '
        'gridDocumentos
        '
        Me.gridDocumentos.DataSource = Me.TblDocumentosEliminadosBindingSource
        Me.gridDocumentos.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gridDocumentos.Location = New System.Drawing.Point(2, 22)
        Me.gridDocumentos.MainView = Me.GridViewDocumentos
        Me.gridDocumentos.Name = "gridDocumentos"
        Me.gridDocumentos.Size = New System.Drawing.Size(1306, 500)
        Me.gridDocumentos.TabIndex = 0
        Me.gridDocumentos.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridViewDocumentos})
        '
        'TblDocumentosEliminadosBindingSource
        '
        Me.TblDocumentosEliminadosBindingSource.DataMember = "tblDocumentosEliminados"
        Me.TblDocumentosEliminadosBindingSource.DataSource = Me.DSDOCUMENTOS
        '
        'DSDOCUMENTOS
        '
        Me.DSDOCUMENTOS.DataSetName = "DSDOCUMENTOS"
        Me.DSDOCUMENTOS.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'GridViewDocumentos
        '
        Me.GridViewDocumentos.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.colTIPO, Me.colCODDOC, Me.colCORRELATIVO, Me.colFECHA, Me.colCODCLIE, Me.colNOMCLIE, Me.colDIRCLIE, Me.colUSUARIO, Me.colCODEMBARQUE, Me.colTOTALPRECIO, Me.colST, Me.colOBSMARCA, Me.colDIRENTREGA})
        Me.GridViewDocumentos.GridControl = Me.gridDocumentos
        Me.GridViewDocumentos.Name = "GridViewDocumentos"
        Me.GridViewDocumentos.OptionsBehavior.Editable = False
        Me.GridViewDocumentos.OptionsView.ShowAutoFilterRow = True
        Me.GridViewDocumentos.OptionsView.ShowFooter = True
        '
        'colTIPO
        '
        Me.colTIPO.FieldName = "TIPO"
        Me.colTIPO.Name = "colTIPO"
        Me.colTIPO.Visible = True
        Me.colTIPO.VisibleIndex = 0
        Me.colTIPO.Width = 65
        '
        'colCODDOC
        '
        Me.colCODDOC.FieldName = "CODDOC"
        Me.colCODDOC.Name = "colCODDOC"
        Me.colCODDOC.Visible = True
        Me.colCODDOC.VisibleIndex = 1
        Me.colCODDOC.Width = 71
        '
        'colCORRELATIVO
        '
        Me.colCORRELATIVO.FieldName = "CORRELATIVO"
        Me.colCORRELATIVO.Name = "colCORRELATIVO"
        Me.colCORRELATIVO.Visible = True
        Me.colCORRELATIVO.VisibleIndex = 2
        Me.colCORRELATIVO.Width = 96
        '
        'colFECHA
        '
        Me.colFECHA.FieldName = "FECHA"
        Me.colFECHA.Name = "colFECHA"
        Me.colFECHA.Visible = True
        Me.colFECHA.VisibleIndex = 3
        Me.colFECHA.Width = 112
        '
        'colCODCLIE
        '
        Me.colCODCLIE.FieldName = "CODCLIE"
        Me.colCODCLIE.Name = "colCODCLIE"
        Me.colCODCLIE.Width = 65
        '
        'colNOMCLIE
        '
        Me.colNOMCLIE.Caption = "CLIENTE / PROVEEDOR"
        Me.colNOMCLIE.FieldName = "NOMCLIE"
        Me.colNOMCLIE.Name = "colNOMCLIE"
        Me.colNOMCLIE.Visible = True
        Me.colNOMCLIE.VisibleIndex = 4
        Me.colNOMCLIE.Width = 207
        '
        'colDIRCLIE
        '
        Me.colDIRCLIE.Caption = "DIRECCION"
        Me.colDIRCLIE.FieldName = "DIRCLIE"
        Me.colDIRCLIE.Name = "colDIRCLIE"
        Me.colDIRCLIE.Width = 121
        '
        'colUSUARIO
        '
        Me.colUSUARIO.Caption = "USUARIO CRE"
        Me.colUSUARIO.FieldName = "USUARIO"
        Me.colUSUARIO.Name = "colUSUARIO"
        Me.colUSUARIO.Width = 101
        '
        'colCODEMBARQUE
        '
        Me.colCODEMBARQUE.FieldName = "CODEMBARQUE"
        Me.colCODEMBARQUE.Name = "colCODEMBARQUE"
        Me.colCODEMBARQUE.Visible = True
        Me.colCODEMBARQUE.VisibleIndex = 5
        Me.colCODEMBARQUE.Width = 134
        '
        'colTOTALPRECIO
        '
        Me.colTOTALPRECIO.Caption = "IMPORTE"
        Me.colTOTALPRECIO.FieldName = "TOTALPRECIO"
        Me.colTOTALPRECIO.Name = "colTOTALPRECIO"
        Me.colTOTALPRECIO.Summary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "TOTALPRECIO", "SUM={0:0.##}")})
        Me.colTOTALPRECIO.Visible = True
        Me.colTOTALPRECIO.VisibleIndex = 6
        Me.colTOTALPRECIO.Width = 115
        '
        'colST
        '
        Me.colST.FieldName = "ST"
        Me.colST.Name = "colST"
        Me.colST.Visible = True
        Me.colST.VisibleIndex = 7
        Me.colST.Width = 33
        '
        'colOBSMARCA
        '
        Me.colOBSMARCA.Caption = "DETALLES"
        Me.colOBSMARCA.FieldName = "OBSMARCA"
        Me.colOBSMARCA.Name = "colOBSMARCA"
        Me.colOBSMARCA.Visible = True
        Me.colOBSMARCA.VisibleIndex = 8
        Me.colOBSMARCA.Width = 232
        '
        'colDIRENTREGA
        '
        Me.colDIRENTREGA.Caption = "EXPLICACION"
        Me.colDIRENTREGA.FieldName = "DIRENTREGA"
        Me.colDIRENTREGA.Name = "colDIRENTREGA"
        Me.colDIRENTREGA.Visible = True
        Me.colDIRENTREGA.VisibleIndex = 9
        Me.colDIRENTREGA.Width = 223
        '
        'cmbAnio
        '
        Me.cmbAnio.FormattingEnabled = True
        Me.cmbAnio.Location = New System.Drawing.Point(137, 56)
        Me.cmbAnio.Name = "cmbAnio"
        Me.cmbAnio.Size = New System.Drawing.Size(121, 21)
        Me.cmbAnio.TabIndex = 1
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Tahoma", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl1.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Appearance.Options.UseForeColor = True
        Me.LabelControl1.Location = New System.Drawing.Point(34, 20)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(429, 25)
        Me.LabelControl1.TabIndex = 2
        Me.LabelControl1.Text = "Recuperación de Documentos Eliminados"
        '
        'LabelControl2
        '
        Me.LabelControl2.Location = New System.Drawing.Point(34, 59)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(87, 13)
        Me.LabelControl2.TabIndex = 3
        Me.LabelControl2.Text = "Seleccione un Año"
        '
        'RadialMenuDocumentos
        '
        Me.RadialMenuDocumentos.AutoExpand = True
        Me.RadialMenuDocumentos.Glyph = CType(resources.GetObject("RadialMenuDocumentos.Glyph"), System.Drawing.Image)
        Me.RadialMenuDocumentos.ItemAutoSize = DevExpress.XtraBars.Ribbon.RadialMenuItemAutoSize.Spring
        Me.RadialMenuDocumentos.LinksPersistInfo.AddRange(New DevExpress.XtraBars.LinkPersistInfo() {New DevExpress.XtraBars.LinkPersistInfo(Me.BarButtonItemImprimir), New DevExpress.XtraBars.LinkPersistInfo(Me.BarButtonItemRecuperar)})
        Me.RadialMenuDocumentos.Manager = Me.BarManager1
        Me.RadialMenuDocumentos.Name = "RadialMenuDocumentos"
        '
        'BarButtonItemImprimir
        '
        Me.BarButtonItemImprimir.Caption = "IMPRIMIR"
        Me.BarButtonItemImprimir.CloseRadialMenuOnItemClick = True
        Me.BarButtonItemImprimir.Id = 0
        Me.BarButtonItemImprimir.ImageOptions.Image = CType(resources.GetObject("BarButtonItemImprimir.ImageOptions.Image"), System.Drawing.Image)
        Me.BarButtonItemImprimir.Name = "BarButtonItemImprimir"
        '
        'BarButtonItemRecuperar
        '
        Me.BarButtonItemRecuperar.Caption = "RECUPERAR"
        Me.BarButtonItemRecuperar.CloseRadialMenuOnItemClick = True
        Me.BarButtonItemRecuperar.Id = 1
        Me.BarButtonItemRecuperar.ImageOptions.Image = CType(resources.GetObject("BarButtonItemRecuperar.ImageOptions.Image"), System.Drawing.Image)
        Me.BarButtonItemRecuperar.Name = "BarButtonItemRecuperar"
        '
        'BarManager1
        '
        Me.BarManager1.DockControls.Add(Me.barDockControlTop)
        Me.BarManager1.DockControls.Add(Me.barDockControlBottom)
        Me.BarManager1.DockControls.Add(Me.barDockControlLeft)
        Me.BarManager1.DockControls.Add(Me.barDockControlRight)
        Me.BarManager1.Form = Me
        Me.BarManager1.Items.AddRange(New DevExpress.XtraBars.BarItem() {Me.BarButtonItemImprimir, Me.BarButtonItemRecuperar})
        Me.BarManager1.MaxItemId = 2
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
        Me.barDockControlBottom.Location = New System.Drawing.Point(0, 650)
        Me.barDockControlBottom.Manager = Me.BarManager1
        Me.barDockControlBottom.Size = New System.Drawing.Size(1400, 0)
        '
        'barDockControlLeft
        '
        Me.barDockControlLeft.CausesValidation = False
        Me.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left
        Me.barDockControlLeft.Location = New System.Drawing.Point(0, 0)
        Me.barDockControlLeft.Manager = Me.BarManager1
        Me.barDockControlLeft.Size = New System.Drawing.Size(0, 650)
        '
        'barDockControlRight
        '
        Me.barDockControlRight.CausesValidation = False
        Me.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right
        Me.barDockControlRight.Location = New System.Drawing.Point(1400, 0)
        Me.barDockControlRight.Manager = Me.BarManager1
        Me.barDockControlRight.Size = New System.Drawing.Size(0, 650)
        '
        'btnCargar
        '
        Me.btnCargar.Location = New System.Drawing.Point(280, 54)
        Me.btnCargar.Name = "btnCargar"
        Me.btnCargar.Size = New System.Drawing.Size(75, 23)
        Me.btnCargar.TabIndex = 8
        Me.btnCargar.Text = "Cargar"
        '
        'viewDocumentosEliminados
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.btnCargar)
        Me.Controls.Add(Me.LabelControl2)
        Me.Controls.Add(Me.LabelControl1)
        Me.Controls.Add(Me.cmbAnio)
        Me.Controls.Add(Me.GroupControl1)
        Me.Controls.Add(Me.barDockControlLeft)
        Me.Controls.Add(Me.barDockControlRight)
        Me.Controls.Add(Me.barDockControlBottom)
        Me.Controls.Add(Me.barDockControlTop)
        Me.Name = "viewDocumentosEliminados"
        Me.Size = New System.Drawing.Size(1400, 650)
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        CType(Me.gridDocumentos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblDocumentosEliminadosBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DSDOCUMENTOS, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridViewDocumentos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadialMenuDocumentos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BarManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents gridDocumentos As DevExpress.XtraGrid.GridControl
    Friend WithEvents GridViewDocumentos As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents cmbAnio As ComboBox
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents TblDocumentosEliminadosBindingSource As BindingSource
    Friend WithEvents DSDOCUMENTOS As DSDOCUMENTOS
    Friend WithEvents colTIPO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCODDOC As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCORRELATIVO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colFECHA As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCODCLIE As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colNOMCLIE As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDIRCLIE As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colUSUARIO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCODEMBARQUE As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colTOTALPRECIO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colST As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colOBSMARCA As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents RadialMenuDocumentos As DevExpress.XtraBars.Ribbon.RadialMenu
    Friend WithEvents BarButtonItemImprimir As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarButtonItemRecuperar As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarManager1 As DevExpress.XtraBars.BarManager
    Friend WithEvents barDockControlTop As DevExpress.XtraBars.BarDockControl
    Friend WithEvents barDockControlBottom As DevExpress.XtraBars.BarDockControl
    Friend WithEvents barDockControlLeft As DevExpress.XtraBars.BarDockControl
    Friend WithEvents barDockControlRight As DevExpress.XtraBars.BarDockControl
    Friend WithEvents btnCargar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents colDIRENTREGA As DevExpress.XtraGrid.Columns.GridColumn
End Class

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class view_formatos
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(view_formatos))
        Dim TileViewItemElement1 As DevExpress.XtraGrid.Views.Tile.TileViewItemElement = New DevExpress.XtraGrid.Views.Tile.TileViewItemElement()
        Dim TileViewItemElement2 As DevExpress.XtraGrid.Views.Tile.TileViewItemElement = New DevExpress.XtraGrid.Views.Tile.TileViewItemElement()
        Dim TileViewItemElement3 As DevExpress.XtraGrid.Views.Tile.TileViewItemElement = New DevExpress.XtraGrid.Views.Tile.TileViewItemElement()
        Dim TileViewItemElement4 As DevExpress.XtraGrid.Views.Tile.TileViewItemElement = New DevExpress.XtraGrid.Views.Tile.TileViewItemElement()
        Dim TileViewItemElement5 As DevExpress.XtraGrid.Views.Tile.TileViewItemElement = New DevExpress.XtraGrid.Views.Tile.TileViewItemElement()
        Dim TileViewItemElement6 As DevExpress.XtraGrid.Views.Tile.TileViewItemElement = New DevExpress.XtraGrid.Views.Tile.TileViewItemElement()
        Me.colCODCUENTA = New DevExpress.XtraGrid.Columns.TileViewColumn()
        Me.colDESCUENTA = New DevExpress.XtraGrid.Columns.TileViewColumn()
        Me.colDEBE = New DevExpress.XtraGrid.Columns.TileViewColumn()
        Me.colHABER = New DevExpress.XtraGrid.Columns.TileViewColumn()
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl()
        Me.GroupControl1 = New DevExpress.XtraEditors.GroupControl()
        Me.gridFormatosConta = New DevExpress.XtraGrid.GridControl()
        Me.TblFormatosContaBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DS_Conta = New Ares.DS_Conta()
        Me.gridViewFormatosConta = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.colID = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCODFORMATO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDESFORMATO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.btnNuevo = New DevExpress.XtraEditors.SimpleButton()
        Me.RadialMenuFormatos = New DevExpress.XtraBars.Ribbon.RadialMenu(Me.components)
        Me.BarButtonItemEDITAR = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButtonItemELIMINAR = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButtonItemPARTIDA = New DevExpress.XtraBars.BarButtonItem()
        Me.BarManager1 = New DevExpress.XtraBars.BarManager(Me.components)
        Me.barDockControlTop = New DevExpress.XtraBars.BarDockControl()
        Me.barDockControlBottom = New DevExpress.XtraBars.BarDockControl()
        Me.barDockControlLeft = New DevExpress.XtraBars.BarDockControl()
        Me.barDockControlRight = New DevExpress.XtraBars.BarDockControl()
        Me.GroupControl2 = New DevExpress.XtraEditors.GroupControl()
        Me.gridDetalleCuentas = New DevExpress.XtraGrid.GridControl()
        Me.TblCuentasFormatoBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TileViewDetalleCuenta = New DevExpress.XtraGrid.Views.Tile.TileView()
        Me.colCENTRO_COSTO = New DevExpress.XtraGrid.Columns.TileViewColumn()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl1.SuspendLayout()
        CType(Me.gridFormatosConta, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblFormatosContaBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DS_Conta, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gridViewFormatosConta, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadialMenuFormatos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BarManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl2.SuspendLayout()
        CType(Me.gridDetalleCuentas, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblCuentasFormatoBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TileViewDetalleCuenta, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'colCODCUENTA
        '
        Me.colCODCUENTA.FieldName = "CODCUENTA"
        Me.colCODCUENTA.Name = "colCODCUENTA"
        Me.colCODCUENTA.Visible = True
        Me.colCODCUENTA.VisibleIndex = 0
        '
        'colDESCUENTA
        '
        Me.colDESCUENTA.FieldName = "DESCUENTA"
        Me.colDESCUENTA.Name = "colDESCUENTA"
        Me.colDESCUENTA.Visible = True
        Me.colDESCUENTA.VisibleIndex = 1
        '
        'colDEBE
        '
        Me.colDEBE.FieldName = "DEBE"
        Me.colDEBE.Name = "colDEBE"
        Me.colDEBE.Visible = True
        Me.colDEBE.VisibleIndex = 2
        '
        'colHABER
        '
        Me.colHABER.FieldName = "HABER"
        Me.colHABER.Name = "colHABER"
        Me.colHABER.Visible = True
        Me.colHABER.VisibleIndex = 3
        '
        'LabelControl2
        '
        Me.LabelControl2.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl2.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.LabelControl2.Location = New System.Drawing.Point(133, 24)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(191, 23)
        Me.LabelControl2.TabIndex = 7
        Me.LabelControl2.Text = "Formatos Contables"
        '
        'GroupControl1
        '
        Me.GroupControl1.Controls.Add(Me.gridFormatosConta)
        Me.GroupControl1.Location = New System.Drawing.Point(18, 78)
        Me.GroupControl1.Name = "GroupControl1"
        Me.GroupControl1.Size = New System.Drawing.Size(662, 468)
        Me.GroupControl1.TabIndex = 8
        Me.GroupControl1.Text = "Listado de Formatos Creados Actualmente"
        '
        'gridFormatosConta
        '
        Me.gridFormatosConta.DataSource = Me.TblFormatosContaBindingSource
        Me.gridFormatosConta.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gridFormatosConta.Location = New System.Drawing.Point(2, 22)
        Me.gridFormatosConta.MainView = Me.gridViewFormatosConta
        Me.gridFormatosConta.Name = "gridFormatosConta"
        Me.gridFormatosConta.Size = New System.Drawing.Size(658, 444)
        Me.gridFormatosConta.TabIndex = 0
        Me.gridFormatosConta.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gridViewFormatosConta})
        '
        'TblFormatosContaBindingSource
        '
        Me.TblFormatosContaBindingSource.DataMember = "tblFormatosConta"
        Me.TblFormatosContaBindingSource.DataSource = Me.DS_Conta
        '
        'DS_Conta
        '
        Me.DS_Conta.DataSetName = "DS_Conta"
        Me.DS_Conta.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'gridViewFormatosConta
        '
        Me.gridViewFormatosConta.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.colID, Me.colCODFORMATO, Me.colDESFORMATO})
        Me.gridViewFormatosConta.GridControl = Me.gridFormatosConta
        Me.gridViewFormatosConta.Name = "gridViewFormatosConta"
        Me.gridViewFormatosConta.OptionsBehavior.Editable = False
        Me.gridViewFormatosConta.OptionsView.ShowAutoFilterRow = True
        Me.gridViewFormatosConta.OptionsView.ShowGroupPanel = False
        '
        'colID
        '
        Me.colID.FieldName = "ID"
        Me.colID.Name = "colID"
        '
        'colCODFORMATO
        '
        Me.colCODFORMATO.Caption = "CODIGO"
        Me.colCODFORMATO.FieldName = "CODFORMATO"
        Me.colCODFORMATO.Name = "colCODFORMATO"
        Me.colCODFORMATO.Visible = True
        Me.colCODFORMATO.VisibleIndex = 0
        Me.colCODFORMATO.Width = 164
        '
        'colDESFORMATO
        '
        Me.colDESFORMATO.Caption = "DESCRIPCION"
        Me.colDESFORMATO.FieldName = "DESFORMATO"
        Me.colDESFORMATO.Name = "colDESFORMATO"
        Me.colDESFORMATO.Visible = True
        Me.colDESFORMATO.VisibleIndex = 1
        Me.colDESFORMATO.Width = 599
        '
        'btnNuevo
        '
        Me.btnNuevo.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnNuevo.Image = CType(resources.GetObject("btnNuevo.Image"), System.Drawing.Image)
        Me.btnNuevo.Location = New System.Drawing.Point(469, 15)
        Me.btnNuevo.Name = "btnNuevo"
        Me.btnNuevo.Size = New System.Drawing.Size(135, 48)
        Me.btnNuevo.TabIndex = 9
        Me.btnNuevo.Text = "Nuevo"
        '
        'RadialMenuFormatos
        '
        Me.RadialMenuFormatos.AutoExpand = True
        Me.RadialMenuFormatos.Glyph = CType(resources.GetObject("RadialMenuFormatos.Glyph"), System.Drawing.Image)
        Me.RadialMenuFormatos.ItemAutoSize = DevExpress.XtraBars.Ribbon.RadialMenuItemAutoSize.Spring
        Me.RadialMenuFormatos.LinksPersistInfo.AddRange(New DevExpress.XtraBars.LinkPersistInfo() {New DevExpress.XtraBars.LinkPersistInfo(Me.BarButtonItemEDITAR), New DevExpress.XtraBars.LinkPersistInfo(Me.BarButtonItemELIMINAR), New DevExpress.XtraBars.LinkPersistInfo(Me.BarButtonItemPARTIDA)})
        Me.RadialMenuFormatos.Manager = Me.BarManager1
        Me.RadialMenuFormatos.Name = "RadialMenuFormatos"
        '
        'BarButtonItemEDITAR
        '
        Me.BarButtonItemEDITAR.Caption = "EDITAR"
        Me.BarButtonItemEDITAR.CloseRadialMenuOnItemClick = True
        Me.BarButtonItemEDITAR.Glyph = CType(resources.GetObject("BarButtonItemEDITAR.Glyph"), System.Drawing.Image)
        Me.BarButtonItemEDITAR.Id = 0
        Me.BarButtonItemEDITAR.Name = "BarButtonItemEDITAR"
        '
        'BarButtonItemELIMINAR
        '
        Me.BarButtonItemELIMINAR.Caption = "ELIMINAR"
        Me.BarButtonItemELIMINAR.CloseRadialMenuOnItemClick = True
        Me.BarButtonItemELIMINAR.Glyph = CType(resources.GetObject("BarButtonItemELIMINAR.Glyph"), System.Drawing.Image)
        Me.BarButtonItemELIMINAR.Id = 1
        Me.BarButtonItemELIMINAR.Name = "BarButtonItemELIMINAR"
        '
        'BarButtonItemPARTIDA
        '
        Me.BarButtonItemPARTIDA.Caption = "PARTIDA CONTABLE"
        Me.BarButtonItemPARTIDA.CloseRadialMenuOnItemClick = True
        Me.BarButtonItemPARTIDA.Glyph = CType(resources.GetObject("BarButtonItemPARTIDA.Glyph"), System.Drawing.Image)
        Me.BarButtonItemPARTIDA.Id = 2
        Me.BarButtonItemPARTIDA.Name = "BarButtonItemPARTIDA"
        '
        'BarManager1
        '
        Me.BarManager1.DockControls.Add(Me.barDockControlTop)
        Me.BarManager1.DockControls.Add(Me.barDockControlBottom)
        Me.BarManager1.DockControls.Add(Me.barDockControlLeft)
        Me.BarManager1.DockControls.Add(Me.barDockControlRight)
        Me.BarManager1.Form = Me
        Me.BarManager1.Items.AddRange(New DevExpress.XtraBars.BarItem() {Me.BarButtonItemEDITAR, Me.BarButtonItemELIMINAR, Me.BarButtonItemPARTIDA})
        Me.BarManager1.MaxItemId = 3
        '
        'barDockControlTop
        '
        Me.barDockControlTop.CausesValidation = False
        Me.barDockControlTop.Dock = System.Windows.Forms.DockStyle.Top
        Me.barDockControlTop.Location = New System.Drawing.Point(0, 0)
        Me.barDockControlTop.Size = New System.Drawing.Size(1105, 0)
        '
        'barDockControlBottom
        '
        Me.barDockControlBottom.CausesValidation = False
        Me.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.barDockControlBottom.Location = New System.Drawing.Point(0, 634)
        Me.barDockControlBottom.Size = New System.Drawing.Size(1105, 0)
        '
        'barDockControlLeft
        '
        Me.barDockControlLeft.CausesValidation = False
        Me.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left
        Me.barDockControlLeft.Location = New System.Drawing.Point(0, 0)
        Me.barDockControlLeft.Size = New System.Drawing.Size(0, 634)
        '
        'barDockControlRight
        '
        Me.barDockControlRight.CausesValidation = False
        Me.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right
        Me.barDockControlRight.Location = New System.Drawing.Point(1105, 0)
        Me.barDockControlRight.Size = New System.Drawing.Size(0, 634)
        '
        'GroupControl2
        '
        Me.GroupControl2.Controls.Add(Me.gridDetalleCuentas)
        Me.GroupControl2.Location = New System.Drawing.Point(686, 78)
        Me.GroupControl2.Name = "GroupControl2"
        Me.GroupControl2.Size = New System.Drawing.Size(406, 466)
        Me.GroupControl2.TabIndex = 14
        Me.GroupControl2.Text = "Cuentas asociadas al formato"
        '
        'gridDetalleCuentas
        '
        Me.gridDetalleCuentas.DataSource = Me.TblCuentasFormatoBindingSource
        Me.gridDetalleCuentas.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gridDetalleCuentas.Location = New System.Drawing.Point(2, 22)
        Me.gridDetalleCuentas.MainView = Me.TileViewDetalleCuenta
        Me.gridDetalleCuentas.MenuManager = Me.BarManager1
        Me.gridDetalleCuentas.Name = "gridDetalleCuentas"
        Me.gridDetalleCuentas.Size = New System.Drawing.Size(402, 442)
        Me.gridDetalleCuentas.TabIndex = 0
        Me.gridDetalleCuentas.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.TileViewDetalleCuenta})
        '
        'TblCuentasFormatoBindingSource
        '
        Me.TblCuentasFormatoBindingSource.DataMember = "tblCuentasFormato"
        Me.TblCuentasFormatoBindingSource.DataSource = Me.DS_Conta
        '
        'TileViewDetalleCuenta
        '
        Me.TileViewDetalleCuenta.Appearance.ItemNormal.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.TileViewDetalleCuenta.Appearance.ItemNormal.BorderColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.TileViewDetalleCuenta.Appearance.ItemNormal.Options.UseBackColor = True
        Me.TileViewDetalleCuenta.Appearance.ItemNormal.Options.UseBorderColor = True
        Me.TileViewDetalleCuenta.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.colCODCUENTA, Me.colDESCUENTA, Me.colDEBE, Me.colHABER, Me.colCENTRO_COSTO})
        Me.TileViewDetalleCuenta.GridControl = Me.gridDetalleCuentas
        Me.TileViewDetalleCuenta.Name = "TileViewDetalleCuenta"
        Me.TileViewDetalleCuenta.OptionsTiles.IndentBetweenItems = 5
        Me.TileViewDetalleCuenta.OptionsTiles.ItemSize = New System.Drawing.Size(360, 120)
        Me.TileViewDetalleCuenta.OptionsTiles.Orientation = System.Windows.Forms.Orientation.Vertical
        Me.TileViewDetalleCuenta.OptionsTiles.RowCount = 100
        Me.TileViewDetalleCuenta.OptionsTiles.VerticalContentAlignment = DevExpress.Utils.VertAlignment.Top
        Me.TileViewDetalleCuenta.OptionsView.ShowFilterPanelMode = DevExpress.XtraGrid.Views.Base.ShowFilterPanelMode.ShowAlways
        TileViewItemElement1.Column = Me.colCODCUENTA
        TileViewItemElement1.Text = "colCODCUENTA"
        TileViewItemElement2.Appearance.Normal.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        TileViewItemElement2.Appearance.Normal.Options.UseFont = True
        TileViewItemElement2.Column = Me.colDESCUENTA
        TileViewItemElement2.Text = "colDESCUENTA"
        TileViewItemElement2.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.Manual
        TileViewItemElement2.TextLocation = New System.Drawing.Point(0, 20)
        TileViewItemElement3.Appearance.Normal.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold)
        TileViewItemElement3.Appearance.Normal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        TileViewItemElement3.Appearance.Normal.Options.UseFont = True
        TileViewItemElement3.Appearance.Normal.Options.UseForeColor = True
        TileViewItemElement3.Column = Me.colDEBE
        TileViewItemElement3.Text = "colDEBE"
        TileViewItemElement3.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.Manual
        TileViewItemElement3.TextLocation = New System.Drawing.Point(0, 80)
        TileViewItemElement4.Appearance.Normal.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold)
        TileViewItemElement4.Appearance.Normal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        TileViewItemElement4.Appearance.Normal.Options.UseFont = True
        TileViewItemElement4.Appearance.Normal.Options.UseForeColor = True
        TileViewItemElement4.Column = Me.colHABER
        TileViewItemElement4.Text = "colHABER"
        TileViewItemElement4.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.Manual
        TileViewItemElement4.TextLocation = New System.Drawing.Point(180, 80)
        TileViewItemElement5.Appearance.Normal.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Underline)
        TileViewItemElement5.Appearance.Normal.Options.UseFont = True
        TileViewItemElement5.Text = "DEBE"
        TileViewItemElement5.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.Manual
        TileViewItemElement5.TextLocation = New System.Drawing.Point(0, 60)
        TileViewItemElement6.Appearance.Normal.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Underline)
        TileViewItemElement6.Appearance.Normal.Options.UseFont = True
        TileViewItemElement6.Text = "HABER"
        TileViewItemElement6.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.Manual
        TileViewItemElement6.TextLocation = New System.Drawing.Point(180, 60)
        Me.TileViewDetalleCuenta.TileTemplate.Add(TileViewItemElement1)
        Me.TileViewDetalleCuenta.TileTemplate.Add(TileViewItemElement2)
        Me.TileViewDetalleCuenta.TileTemplate.Add(TileViewItemElement3)
        Me.TileViewDetalleCuenta.TileTemplate.Add(TileViewItemElement4)
        Me.TileViewDetalleCuenta.TileTemplate.Add(TileViewItemElement5)
        Me.TileViewDetalleCuenta.TileTemplate.Add(TileViewItemElement6)
        '
        'colCENTRO_COSTO
        '
        Me.colCENTRO_COSTO.FieldName = "CENTRO_COSTO"
        Me.colCENTRO_COSTO.Name = "colCENTRO_COSTO"
        Me.colCENTRO_COSTO.Visible = True
        Me.colCENTRO_COSTO.VisibleIndex = 4
        '
        'view_formatos
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.GroupControl2)
        Me.Controls.Add(Me.btnNuevo)
        Me.Controls.Add(Me.GroupControl1)
        Me.Controls.Add(Me.LabelControl2)
        Me.Controls.Add(Me.barDockControlLeft)
        Me.Controls.Add(Me.barDockControlRight)
        Me.Controls.Add(Me.barDockControlBottom)
        Me.Controls.Add(Me.barDockControlTop)
        Me.Name = "view_formatos"
        Me.Size = New System.Drawing.Size(1105, 634)
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        CType(Me.gridFormatosConta, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblFormatosContaBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DS_Conta, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gridViewFormatosConta, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadialMenuFormatos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BarManager1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl2.ResumeLayout(False)
        CType(Me.gridDetalleCuentas, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblCuentasFormatoBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TileViewDetalleCuenta, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents gridFormatosConta As DevExpress.XtraGrid.GridControl
    Friend WithEvents gridViewFormatosConta As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents TblFormatosContaBindingSource As BindingSource
    Friend WithEvents DS_Conta As DS_Conta
    Friend WithEvents colID As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCODFORMATO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDESFORMATO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents btnNuevo As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents RadialMenuFormatos As DevExpress.XtraBars.Ribbon.RadialMenu
    Friend WithEvents BarButtonItemEDITAR As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarButtonItemELIMINAR As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarManager1 As DevExpress.XtraBars.BarManager
    Friend WithEvents barDockControlTop As DevExpress.XtraBars.BarDockControl
    Friend WithEvents barDockControlBottom As DevExpress.XtraBars.BarDockControl
    Friend WithEvents barDockControlLeft As DevExpress.XtraBars.BarDockControl
    Friend WithEvents barDockControlRight As DevExpress.XtraBars.BarDockControl
    Friend WithEvents BarButtonItemPARTIDA As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents GroupControl2 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents gridDetalleCuentas As DevExpress.XtraGrid.GridControl
    Friend WithEvents TblCuentasFormatoBindingSource As BindingSource
    Friend WithEvents TileViewDetalleCuenta As DevExpress.XtraGrid.Views.Tile.TileView
    Friend WithEvents colCODCUENTA As DevExpress.XtraGrid.Columns.TileViewColumn
    Friend WithEvents colDESCUENTA As DevExpress.XtraGrid.Columns.TileViewColumn
    Friend WithEvents colDEBE As DevExpress.XtraGrid.Columns.TileViewColumn
    Friend WithEvents colHABER As DevExpress.XtraGrid.Columns.TileViewColumn
    Friend WithEvents colCENTRO_COSTO As DevExpress.XtraGrid.Columns.TileViewColumn
End Class

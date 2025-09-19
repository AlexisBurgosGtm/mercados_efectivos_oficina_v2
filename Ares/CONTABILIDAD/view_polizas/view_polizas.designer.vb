<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class view_polizas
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(view_polizas))
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl()
        Me.GroupControl1 = New DevExpress.XtraEditors.GroupControl()
        Me.gridPolizas = New DevExpress.XtraGrid.GridControl()
        Me.TblPolizasBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DS_Conta = New Ares.DS_CONTA()
        Me.GridViewPolizas = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.colID = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colFECHA = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colNOPOLIZA = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDESPOLIZA = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colFECHAFIN = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colACTIVO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.cmbMes = New System.Windows.Forms.ComboBox()
        Me.cmbAnio = New System.Windows.Forms.ComboBox()
        Me.btnNuevo = New DevExpress.XtraEditors.SimpleButton()
        Me.RadialMenuPolizas = New DevExpress.XtraBars.Ribbon.RadialMenu(Me.components)
        Me.BarButtonItemEDITAR = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButtonItemELIMINAR = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButtonItemDESACTIVAR = New DevExpress.XtraBars.BarButtonItem()
        Me.BarManager1 = New DevExpress.XtraBars.BarManager(Me.components)
        Me.barDockControlTop = New DevExpress.XtraBars.BarDockControl()
        Me.barDockControlBottom = New DevExpress.XtraBars.BarDockControl()
        Me.barDockControlLeft = New DevExpress.XtraBars.BarDockControl()
        Me.barDockControlRight = New DevExpress.XtraBars.BarDockControl()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl1.SuspendLayout()
        CType(Me.gridPolizas, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblPolizasBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DS_Conta, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridViewPolizas, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadialMenuPolizas, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BarManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl1.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Appearance.Options.UseForeColor = True
        Me.LabelControl1.Location = New System.Drawing.Point(16, 24)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(175, 23)
        Me.LabelControl1.TabIndex = 0
        Me.LabelControl1.Text = "Gestión de Pólizas"
        '
        'LabelControl2
        '
        Me.LabelControl2.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl2.Appearance.Options.UseFont = True
        Me.LabelControl2.Location = New System.Drawing.Point(233, 54)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(134, 19)
        Me.LabelControl2.TabIndex = 1
        Me.LabelControl2.Text = "Seleccione un Mes:"
        '
        'GroupControl1
        '
        Me.GroupControl1.Controls.Add(Me.gridPolizas)
        Me.GroupControl1.Location = New System.Drawing.Point(14, 88)
        Me.GroupControl1.Name = "GroupControl1"
        Me.GroupControl1.Size = New System.Drawing.Size(984, 439)
        Me.GroupControl1.TabIndex = 2
        Me.GroupControl1.Text = "Listado de Pólizas por Mes y Año"
        '
        'gridPolizas
        '
        Me.gridPolizas.DataSource = Me.TblPolizasBindingSource
        Me.gridPolizas.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gridPolizas.Location = New System.Drawing.Point(2, 22)
        Me.gridPolizas.MainView = Me.GridViewPolizas
        Me.gridPolizas.Name = "gridPolizas"
        Me.gridPolizas.Size = New System.Drawing.Size(980, 415)
        Me.gridPolizas.TabIndex = 0
        Me.gridPolizas.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridViewPolizas})
        '
        'TblPolizasBindingSource
        '
        Me.TblPolizasBindingSource.DataMember = "tblPolizas"
        Me.TblPolizasBindingSource.DataSource = Me.DS_Conta
        '
        'DS_Conta
        '
        Me.DS_Conta.DataSetName = "DS_Conta"
        Me.DS_Conta.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'GridViewPolizas
        '
        Me.GridViewPolizas.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.colID, Me.colFECHA, Me.colNOPOLIZA, Me.colDESPOLIZA, Me.colFECHAFIN, Me.colACTIVO})
        Me.GridViewPolizas.GridControl = Me.gridPolizas
        Me.GridViewPolizas.Name = "GridViewPolizas"
        Me.GridViewPolizas.OptionsBehavior.Editable = False
        Me.GridViewPolizas.OptionsView.ShowGroupPanel = False
        '
        'colID
        '
        Me.colID.FieldName = "ID"
        Me.colID.Name = "colID"
        '
        'colFECHA
        '
        Me.colFECHA.FieldName = "FECHA"
        Me.colFECHA.Name = "colFECHA"
        Me.colFECHA.Visible = True
        Me.colFECHA.VisibleIndex = 0
        Me.colFECHA.Width = 124
        '
        'colNOPOLIZA
        '
        Me.colNOPOLIZA.FieldName = "NOPOLIZA"
        Me.colNOPOLIZA.Name = "colNOPOLIZA"
        Me.colNOPOLIZA.Visible = True
        Me.colNOPOLIZA.VisibleIndex = 1
        Me.colNOPOLIZA.Width = 135
        '
        'colDESPOLIZA
        '
        Me.colDESPOLIZA.FieldName = "DESPOLIZA"
        Me.colDESPOLIZA.Name = "colDESPOLIZA"
        Me.colDESPOLIZA.Visible = True
        Me.colDESPOLIZA.VisibleIndex = 2
        Me.colDESPOLIZA.Width = 418
        '
        'colFECHAFIN
        '
        Me.colFECHAFIN.FieldName = "FECHAFIN"
        Me.colFECHAFIN.Name = "colFECHAFIN"
        Me.colFECHAFIN.Visible = True
        Me.colFECHAFIN.VisibleIndex = 3
        Me.colFECHAFIN.Width = 179
        '
        'colACTIVO
        '
        Me.colACTIVO.FieldName = "ACTIVO"
        Me.colACTIVO.Name = "colACTIVO"
        Me.colACTIVO.Visible = True
        Me.colACTIVO.VisibleIndex = 4
        Me.colACTIVO.Width = 103
        '
        'cmbMes
        '
        Me.cmbMes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbMes.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbMes.FormattingEnabled = True
        Me.cmbMes.Location = New System.Drawing.Point(382, 51)
        Me.cmbMes.Name = "cmbMes"
        Me.cmbMes.Size = New System.Drawing.Size(145, 27)
        Me.cmbMes.TabIndex = 3
        '
        'cmbAnio
        '
        Me.cmbAnio.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbAnio.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbAnio.FormattingEnabled = True
        Me.cmbAnio.Location = New System.Drawing.Point(533, 52)
        Me.cmbAnio.Name = "cmbAnio"
        Me.cmbAnio.Size = New System.Drawing.Size(121, 27)
        Me.cmbAnio.TabIndex = 4
        '
        'btnNuevo
        '
        Me.btnNuevo.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnNuevo.ImageOptions.Image = CType(resources.GetObject("btnNuevo.ImageOptions.Image"), System.Drawing.Image)
        Me.btnNuevo.Location = New System.Drawing.Point(861, 34)
        Me.btnNuevo.Name = "btnNuevo"
        Me.btnNuevo.Size = New System.Drawing.Size(135, 48)
        Me.btnNuevo.TabIndex = 10
        Me.btnNuevo.Text = "Nueva Póliza"
        '
        'RadialMenuPolizas
        '
        Me.RadialMenuPolizas.AutoExpand = True
        Me.RadialMenuPolizas.Glyph = CType(resources.GetObject("RadialMenuPolizas.Glyph"), System.Drawing.Image)
        Me.RadialMenuPolizas.ItemAutoSize = DevExpress.XtraBars.Ribbon.RadialMenuItemAutoSize.Spring
        Me.RadialMenuPolizas.LinksPersistInfo.AddRange(New DevExpress.XtraBars.LinkPersistInfo() {New DevExpress.XtraBars.LinkPersistInfo(Me.BarButtonItemEDITAR), New DevExpress.XtraBars.LinkPersistInfo(Me.BarButtonItemELIMINAR), New DevExpress.XtraBars.LinkPersistInfo(Me.BarButtonItemDESACTIVAR)})
        Me.RadialMenuPolizas.Manager = Me.BarManager1
        Me.RadialMenuPolizas.Name = "RadialMenuPolizas"
        '
        'BarButtonItemEDITAR
        '
        Me.BarButtonItemEDITAR.Caption = "EDITAR"
        Me.BarButtonItemEDITAR.CloseRadialMenuOnItemClick = True
        Me.BarButtonItemEDITAR.Id = 0
        Me.BarButtonItemEDITAR.ImageOptions.Image = CType(resources.GetObject("BarButtonItemEDITAR.ImageOptions.Image"), System.Drawing.Image)
        Me.BarButtonItemEDITAR.Name = "BarButtonItemEDITAR"
        '
        'BarButtonItemELIMINAR
        '
        Me.BarButtonItemELIMINAR.Caption = "ELIMINAR"
        Me.BarButtonItemELIMINAR.CloseRadialMenuOnItemClick = True
        Me.BarButtonItemELIMINAR.Id = 1
        Me.BarButtonItemELIMINAR.ImageOptions.Image = CType(resources.GetObject("BarButtonItemELIMINAR.ImageOptions.Image"), System.Drawing.Image)
        Me.BarButtonItemELIMINAR.Name = "BarButtonItemELIMINAR"
        '
        'BarButtonItemDESACTIVAR
        '
        Me.BarButtonItemDESACTIVAR.Caption = "ACTIVAR-DESACTIVAR"
        Me.BarButtonItemDESACTIVAR.CloseRadialMenuOnItemClick = True
        Me.BarButtonItemDESACTIVAR.Id = 2
        Me.BarButtonItemDESACTIVAR.ImageOptions.Image = CType(resources.GetObject("BarButtonItemDESACTIVAR.ImageOptions.Image"), System.Drawing.Image)
        Me.BarButtonItemDESACTIVAR.Name = "BarButtonItemDESACTIVAR"
        '
        'BarManager1
        '
        Me.BarManager1.DockControls.Add(Me.barDockControlTop)
        Me.BarManager1.DockControls.Add(Me.barDockControlBottom)
        Me.BarManager1.DockControls.Add(Me.barDockControlLeft)
        Me.BarManager1.DockControls.Add(Me.barDockControlRight)
        Me.BarManager1.Form = Me
        Me.BarManager1.Items.AddRange(New DevExpress.XtraBars.BarItem() {Me.BarButtonItemEDITAR, Me.BarButtonItemELIMINAR, Me.BarButtonItemDESACTIVAR})
        Me.BarManager1.MaxItemId = 3
        '
        'barDockControlTop
        '
        Me.barDockControlTop.CausesValidation = False
        Me.barDockControlTop.Dock = System.Windows.Forms.DockStyle.Top
        Me.barDockControlTop.Location = New System.Drawing.Point(0, 0)
        Me.barDockControlTop.Manager = Me.BarManager1
        Me.barDockControlTop.Size = New System.Drawing.Size(1045, 0)
        '
        'barDockControlBottom
        '
        Me.barDockControlBottom.CausesValidation = False
        Me.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.barDockControlBottom.Location = New System.Drawing.Point(0, 560)
        Me.barDockControlBottom.Manager = Me.BarManager1
        Me.barDockControlBottom.Size = New System.Drawing.Size(1045, 0)
        '
        'barDockControlLeft
        '
        Me.barDockControlLeft.CausesValidation = False
        Me.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left
        Me.barDockControlLeft.Location = New System.Drawing.Point(0, 0)
        Me.barDockControlLeft.Manager = Me.BarManager1
        Me.barDockControlLeft.Size = New System.Drawing.Size(0, 560)
        '
        'barDockControlRight
        '
        Me.barDockControlRight.CausesValidation = False
        Me.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right
        Me.barDockControlRight.Location = New System.Drawing.Point(1045, 0)
        Me.barDockControlRight.Manager = Me.BarManager1
        Me.barDockControlRight.Size = New System.Drawing.Size(0, 560)
        '
        'view_polizas
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.btnNuevo)
        Me.Controls.Add(Me.cmbAnio)
        Me.Controls.Add(Me.cmbMes)
        Me.Controls.Add(Me.GroupControl1)
        Me.Controls.Add(Me.LabelControl2)
        Me.Controls.Add(Me.LabelControl1)
        Me.Controls.Add(Me.barDockControlLeft)
        Me.Controls.Add(Me.barDockControlRight)
        Me.Controls.Add(Me.barDockControlBottom)
        Me.Controls.Add(Me.barDockControlTop)
        Me.Name = "view_polizas"
        Me.Size = New System.Drawing.Size(1045, 560)
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        CType(Me.gridPolizas, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblPolizasBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DS_Conta, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridViewPolizas, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadialMenuPolizas, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BarManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents cmbMes As ComboBox
    Friend WithEvents cmbAnio As ComboBox
    Friend WithEvents gridPolizas As DevExpress.XtraGrid.GridControl
    Friend WithEvents GridViewPolizas As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents TblPolizasBindingSource As BindingSource
    Friend WithEvents DS_Conta As DS_Conta
    Friend WithEvents colID As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colFECHA As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colNOPOLIZA As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDESPOLIZA As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colFECHAFIN As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colACTIVO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents btnNuevo As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents RadialMenuPolizas As DevExpress.XtraBars.Ribbon.RadialMenu
    Friend WithEvents BarButtonItemEDITAR As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarButtonItemELIMINAR As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarButtonItemDESACTIVAR As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarManager1 As DevExpress.XtraBars.BarManager
    Friend WithEvents barDockControlTop As DevExpress.XtraBars.BarDockControl
    Friend WithEvents barDockControlBottom As DevExpress.XtraBars.BarDockControl
    Friend WithEvents barDockControlLeft As DevExpress.XtraBars.BarDockControl
    Friend WithEvents barDockControlRight As DevExpress.XtraBars.BarDockControl
End Class

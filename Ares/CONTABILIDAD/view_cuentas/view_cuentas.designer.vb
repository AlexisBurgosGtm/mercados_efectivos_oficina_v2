<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class view_cuentas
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(view_cuentas))
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl()
        Me.GroupControl1 = New DevExpress.XtraEditors.GroupControl()
        Me.gridCuentas = New DevExpress.XtraGrid.GridControl()
        Me.TblCuentasBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DS_Conta = New Ares.DS_CONTA()
        Me.GridViewCuentas = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.colID = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCODCUENTA = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDESCRIPCION = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colNIVEL = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDA = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colPD = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colESTFIN = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colTIPOEF = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colACTIVO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.btnNuevo = New DevExpress.XtraEditors.SimpleButton()
        Me.RadialMenuCuentas = New DevExpress.XtraBars.Ribbon.RadialMenu(Me.components)
        Me.BarButtonItemEDITAR = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButtonItemDESACTIVAR = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButtonItemELIMINAR = New DevExpress.XtraBars.BarButtonItem()
        Me.BarManager1 = New DevExpress.XtraBars.BarManager(Me.components)
        Me.barDockControlTop = New DevExpress.XtraBars.BarDockControl()
        Me.barDockControlBottom = New DevExpress.XtraBars.BarDockControl()
        Me.barDockControlLeft = New DevExpress.XtraBars.BarDockControl()
        Me.barDockControlRight = New DevExpress.XtraBars.BarDockControl()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl1.SuspendLayout()
        CType(Me.gridCuentas, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblCuentasBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DS_Conta, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridViewCuentas, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadialMenuCuentas, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BarManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'LabelControl2
        '
        Me.LabelControl2.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl2.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.LabelControl2.Appearance.Options.UseFont = True
        Me.LabelControl2.Appearance.Options.UseForeColor = True
        Me.LabelControl2.Location = New System.Drawing.Point(19, 32)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(444, 23)
        Me.LabelControl2.TabIndex = 8
        Me.LabelControl2.Text = "Gestión de Cuentas Contables (Nomenclatura)"
        '
        'GroupControl1
        '
        Me.GroupControl1.Controls.Add(Me.gridCuentas)
        Me.GroupControl1.Location = New System.Drawing.Point(17, 94)
        Me.GroupControl1.Name = "GroupControl1"
        Me.GroupControl1.Size = New System.Drawing.Size(1032, 452)
        Me.GroupControl1.TabIndex = 9
        Me.GroupControl1.Text = "Listado de Cuentas"
        '
        'gridCuentas
        '
        Me.gridCuentas.DataSource = Me.TblCuentasBindingSource
        Me.gridCuentas.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gridCuentas.Location = New System.Drawing.Point(2, 22)
        Me.gridCuentas.MainView = Me.GridViewCuentas
        Me.gridCuentas.Name = "gridCuentas"
        Me.gridCuentas.Size = New System.Drawing.Size(1028, 428)
        Me.gridCuentas.TabIndex = 0
        Me.gridCuentas.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridViewCuentas})
        '
        'TblCuentasBindingSource
        '
        Me.TblCuentasBindingSource.DataMember = "tblCuentas"
        Me.TblCuentasBindingSource.DataSource = Me.DS_Conta
        '
        'DS_Conta
        '
        Me.DS_Conta.DataSetName = "DS_Conta"
        Me.DS_Conta.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'GridViewCuentas
        '
        Me.GridViewCuentas.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.colID, Me.colCODCUENTA, Me.colDESCRIPCION, Me.colNIVEL, Me.colDA, Me.colPD, Me.colESTFIN, Me.colTIPOEF, Me.colACTIVO})
        Me.GridViewCuentas.GridControl = Me.gridCuentas
        Me.GridViewCuentas.Name = "GridViewCuentas"
        Me.GridViewCuentas.OptionsBehavior.Editable = False
        '
        'colID
        '
        Me.colID.FieldName = "ID"
        Me.colID.Name = "colID"
        '
        'colCODCUENTA
        '
        Me.colCODCUENTA.FieldName = "CODCUENTA"
        Me.colCODCUENTA.Name = "colCODCUENTA"
        Me.colCODCUENTA.Visible = True
        Me.colCODCUENTA.VisibleIndex = 0
        Me.colCODCUENTA.Width = 116
        '
        'colDESCRIPCION
        '
        Me.colDESCRIPCION.FieldName = "DESCRIPCION"
        Me.colDESCRIPCION.Name = "colDESCRIPCION"
        Me.colDESCRIPCION.Visible = True
        Me.colDESCRIPCION.VisibleIndex = 1
        Me.colDESCRIPCION.Width = 376
        '
        'colNIVEL
        '
        Me.colNIVEL.FieldName = "NIVEL"
        Me.colNIVEL.Name = "colNIVEL"
        Me.colNIVEL.Visible = True
        Me.colNIVEL.VisibleIndex = 2
        Me.colNIVEL.Width = 79
        '
        'colDA
        '
        Me.colDA.FieldName = "DA"
        Me.colDA.Name = "colDA"
        Me.colDA.Visible = True
        Me.colDA.VisibleIndex = 3
        Me.colDA.Width = 66
        '
        'colPD
        '
        Me.colPD.FieldName = "PD"
        Me.colPD.Name = "colPD"
        Me.colPD.Visible = True
        Me.colPD.VisibleIndex = 4
        Me.colPD.Width = 68
        '
        'colESTFIN
        '
        Me.colESTFIN.FieldName = "ESTFIN"
        Me.colESTFIN.Name = "colESTFIN"
        Me.colESTFIN.Visible = True
        Me.colESTFIN.VisibleIndex = 5
        Me.colESTFIN.Width = 102
        '
        'colTIPOEF
        '
        Me.colTIPOEF.FieldName = "TIPOEF"
        Me.colTIPOEF.Name = "colTIPOEF"
        Me.colTIPOEF.Visible = True
        Me.colTIPOEF.VisibleIndex = 6
        Me.colTIPOEF.Width = 113
        '
        'colACTIVO
        '
        Me.colACTIVO.Caption = "CTA.ACTIVA"
        Me.colACTIVO.FieldName = "ACTIVO"
        Me.colACTIVO.Name = "colACTIVO"
        Me.colACTIVO.Visible = True
        Me.colACTIVO.VisibleIndex = 7
        Me.colACTIVO.Width = 90
        '
        'btnNuevo
        '
        Me.btnNuevo.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnNuevo.ImageOptions.Image = CType(resources.GetObject("btnNuevo.ImageOptions.Image"), System.Drawing.Image)
        Me.btnNuevo.Location = New System.Drawing.Point(912, 32)
        Me.btnNuevo.Name = "btnNuevo"
        Me.btnNuevo.Size = New System.Drawing.Size(135, 41)
        Me.btnNuevo.TabIndex = 10
        Me.btnNuevo.Text = "Nuevo"
        '
        'RadialMenuCuentas
        '
        Me.RadialMenuCuentas.AutoExpand = True
        Me.RadialMenuCuentas.Glyph = CType(resources.GetObject("RadialMenuCuentas.Glyph"), System.Drawing.Image)
        Me.RadialMenuCuentas.ItemAutoSize = DevExpress.XtraBars.Ribbon.RadialMenuItemAutoSize.Spring
        Me.RadialMenuCuentas.LinksPersistInfo.AddRange(New DevExpress.XtraBars.LinkPersistInfo() {New DevExpress.XtraBars.LinkPersistInfo(Me.BarButtonItemEDITAR), New DevExpress.XtraBars.LinkPersistInfo(Me.BarButtonItemDESACTIVAR), New DevExpress.XtraBars.LinkPersistInfo(Me.BarButtonItemELIMINAR)})
        Me.RadialMenuCuentas.Manager = Me.BarManager1
        Me.RadialMenuCuentas.Name = "RadialMenuCuentas"
        '
        'BarButtonItemEDITAR
        '
        Me.BarButtonItemEDITAR.Caption = "EDITAR"
        Me.BarButtonItemEDITAR.CloseRadialMenuOnItemClick = True
        Me.BarButtonItemEDITAR.Id = 0
        Me.BarButtonItemEDITAR.ImageOptions.Image = CType(resources.GetObject("BarButtonItemEDITAR.ImageOptions.Image"), System.Drawing.Image)
        Me.BarButtonItemEDITAR.Name = "BarButtonItemEDITAR"
        '
        'BarButtonItemDESACTIVAR
        '
        Me.BarButtonItemDESACTIVAR.Caption = "ACTIVAR-DESACTIVAR"
        Me.BarButtonItemDESACTIVAR.CloseRadialMenuOnItemClick = True
        Me.BarButtonItemDESACTIVAR.Id = 1
        Me.BarButtonItemDESACTIVAR.ImageOptions.Image = CType(resources.GetObject("BarButtonItemDESACTIVAR.ImageOptions.Image"), System.Drawing.Image)
        Me.BarButtonItemDESACTIVAR.Name = "BarButtonItemDESACTIVAR"
        '
        'BarButtonItemELIMINAR
        '
        Me.BarButtonItemELIMINAR.Caption = "ELIMINAR"
        Me.BarButtonItemELIMINAR.CloseRadialMenuOnItemClick = True
        Me.BarButtonItemELIMINAR.Id = 2
        Me.BarButtonItemELIMINAR.ImageOptions.Image = CType(resources.GetObject("BarButtonItemELIMINAR.ImageOptions.Image"), System.Drawing.Image)
        Me.BarButtonItemELIMINAR.Name = "BarButtonItemELIMINAR"
        '
        'BarManager1
        '
        Me.BarManager1.DockControls.Add(Me.barDockControlTop)
        Me.BarManager1.DockControls.Add(Me.barDockControlBottom)
        Me.BarManager1.DockControls.Add(Me.barDockControlLeft)
        Me.BarManager1.DockControls.Add(Me.barDockControlRight)
        Me.BarManager1.Form = Me
        Me.BarManager1.Items.AddRange(New DevExpress.XtraBars.BarItem() {Me.BarButtonItemEDITAR, Me.BarButtonItemDESACTIVAR, Me.BarButtonItemELIMINAR})
        Me.BarManager1.MaxItemId = 3
        '
        'barDockControlTop
        '
        Me.barDockControlTop.CausesValidation = False
        Me.barDockControlTop.Dock = System.Windows.Forms.DockStyle.Top
        Me.barDockControlTop.Location = New System.Drawing.Point(0, 0)
        Me.barDockControlTop.Manager = Me.BarManager1
        Me.barDockControlTop.Size = New System.Drawing.Size(1065, 0)
        '
        'barDockControlBottom
        '
        Me.barDockControlBottom.CausesValidation = False
        Me.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.barDockControlBottom.Location = New System.Drawing.Point(0, 564)
        Me.barDockControlBottom.Manager = Me.BarManager1
        Me.barDockControlBottom.Size = New System.Drawing.Size(1065, 0)
        '
        'barDockControlLeft
        '
        Me.barDockControlLeft.CausesValidation = False
        Me.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left
        Me.barDockControlLeft.Location = New System.Drawing.Point(0, 0)
        Me.barDockControlLeft.Manager = Me.BarManager1
        Me.barDockControlLeft.Size = New System.Drawing.Size(0, 564)
        '
        'barDockControlRight
        '
        Me.barDockControlRight.CausesValidation = False
        Me.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right
        Me.barDockControlRight.Location = New System.Drawing.Point(1065, 0)
        Me.barDockControlRight.Manager = Me.BarManager1
        Me.barDockControlRight.Size = New System.Drawing.Size(0, 564)
        '
        'view_cuentas
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.btnNuevo)
        Me.Controls.Add(Me.GroupControl1)
        Me.Controls.Add(Me.LabelControl2)
        Me.Controls.Add(Me.barDockControlLeft)
        Me.Controls.Add(Me.barDockControlRight)
        Me.Controls.Add(Me.barDockControlBottom)
        Me.Controls.Add(Me.barDockControlTop)
        Me.Name = "view_cuentas"
        Me.Size = New System.Drawing.Size(1065, 564)
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        CType(Me.gridCuentas, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblCuentasBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DS_Conta, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridViewCuentas, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadialMenuCuentas, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BarManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents gridCuentas As DevExpress.XtraGrid.GridControl
    Friend WithEvents GridViewCuentas As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents TblCuentasBindingSource As BindingSource
    Friend WithEvents DS_Conta As DS_Conta
    Friend WithEvents colID As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCODCUENTA As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDESCRIPCION As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colNIVEL As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDA As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colPD As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colESTFIN As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colTIPOEF As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colACTIVO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents btnNuevo As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents RadialMenuCuentas As DevExpress.XtraBars.Ribbon.RadialMenu
    Friend WithEvents BarButtonItemEDITAR As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarButtonItemDESACTIVAR As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarButtonItemELIMINAR As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarManager1 As DevExpress.XtraBars.BarManager
    Friend WithEvents barDockControlTop As DevExpress.XtraBars.BarDockControl
    Friend WithEvents barDockControlBottom As DevExpress.XtraBars.BarDockControl
    Friend WithEvents barDockControlLeft As DevExpress.XtraBars.BarDockControl
    Friend WithEvents barDockControlRight As DevExpress.XtraBars.BarDockControl
End Class

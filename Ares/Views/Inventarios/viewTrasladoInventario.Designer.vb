<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class viewTrasladoInventario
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
        Dim TileViewItemElement1 As DevExpress.XtraGrid.Views.Tile.TileViewItemElement = New DevExpress.XtraGrid.Views.Tile.TileViewItemElement()
        Dim TileViewItemElement2 As DevExpress.XtraGrid.Views.Tile.TileViewItemElement = New DevExpress.XtraGrid.Views.Tile.TileViewItemElement()
        Dim TileViewItemElement3 As DevExpress.XtraGrid.Views.Tile.TileViewItemElement = New DevExpress.XtraGrid.Views.Tile.TileViewItemElement()
        Dim TileViewItemElement4 As DevExpress.XtraGrid.Views.Tile.TileViewItemElement = New DevExpress.XtraGrid.Views.Tile.TileViewItemElement()
        Dim TileViewItemElement5 As DevExpress.XtraGrid.Views.Tile.TileViewItemElement = New DevExpress.XtraGrid.Views.Tile.TileViewItemElement()
        Dim TileViewItemElement6 As DevExpress.XtraGrid.Views.Tile.TileViewItemElement = New DevExpress.XtraGrid.Views.Tile.TileViewItemElement()
        Me.GroupControl4 = New DevExpress.XtraEditors.GroupControl()
        Me.GridTransferirDisponibles = New DevExpress.XtraGrid.GridControl()
        Me.TileViewTransferirDisponible = New DevExpress.XtraGrid.Views.Tile.TileView()
        Me.LabelControl203 = New DevExpress.XtraEditors.LabelControl()
        Me.lbTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.SwitchTipoTraslado = New DevExpress.XtraEditors.ToggleSwitch()
        Me.cmbAnioDocumento = New System.Windows.Forms.ComboBox()
        Me.LabelControl13 = New DevExpress.XtraEditors.LabelControl()
        Me.cmbMesDocumento = New System.Windows.Forms.ComboBox()
        CType(Me.GroupControl4, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl4.SuspendLayout()
        CType(Me.GridTransferirDisponibles, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TileViewTransferirDisponible, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchTipoTraslado.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupControl4
        '
        Me.GroupControl4.Controls.Add(Me.GridTransferirDisponibles)
        Me.GroupControl4.Location = New System.Drawing.Point(33, 101)
        Me.GroupControl4.Name = "GroupControl4"
        Me.GroupControl4.Size = New System.Drawing.Size(964, 515)
        Me.GroupControl4.TabIndex = 57
        Me.GroupControl4.Text = "Doble clic para enviar una salida"
        '
        'GridTransferirDisponibles
        '
        Me.GridTransferirDisponibles.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GridTransferirDisponibles.Location = New System.Drawing.Point(2, 22)
        Me.GridTransferirDisponibles.MainView = Me.TileViewTransferirDisponible
        Me.GridTransferirDisponibles.Name = "GridTransferirDisponibles"
        Me.GridTransferirDisponibles.Size = New System.Drawing.Size(960, 491)
        Me.GridTransferirDisponibles.TabIndex = 52
        Me.GridTransferirDisponibles.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.TileViewTransferirDisponible})
        '
        'TileViewTransferirDisponible
        '
        Me.TileViewTransferirDisponible.GridControl = Me.GridTransferirDisponibles
        Me.TileViewTransferirDisponible.Name = "TileViewTransferirDisponible"
        Me.TileViewTransferirDisponible.OptionsFind.AlwaysVisible = True
        Me.TileViewTransferirDisponible.OptionsTiles.ColumnCount = 3
        Me.TileViewTransferirDisponible.OptionsTiles.HighlightfocusedTileOnGridLoad = True
        Me.TileViewTransferirDisponible.OptionsTiles.IndentBetweenItems = 10
        Me.TileViewTransferirDisponible.OptionsTiles.ItemSize = New System.Drawing.Size(250, 120)
        Me.TileViewTransferirDisponible.OptionsTiles.Orientation = System.Windows.Forms.Orientation.Vertical
        Me.TileViewTransferirDisponible.OptionsTiles.RowCount = 100
        TileViewItemElement1.Appearance.Normal.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        TileViewItemElement1.Appearance.Normal.Options.UseFont = True
        TileViewItemElement1.Text = "001"
        TileViewItemElement1.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.TopRight
        TileViewItemElement2.Appearance.Normal.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        TileViewItemElement2.Appearance.Normal.Options.UseFont = True
        TileViewItemElement2.Text = "Q 999,999.00"
        TileViewItemElement2.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.BottomRight
        TileViewItemElement3.Appearance.Normal.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        TileViewItemElement3.Appearance.Normal.Options.UseFont = True
        TileViewItemElement3.Text = "01/01/2017"
        TileViewItemElement3.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.Manual
        TileViewItemElement3.TextLocation = New System.Drawing.Point(50, 20)
        TileViewItemElement4.Text = "Anotaciones disponibles"
        TileViewItemElement4.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.Manual
        TileViewItemElement4.TextLocation = New System.Drawing.Point(0, 40)
        TileViewItemElement5.Text = "Salida No. : "
        TileViewItemElement5.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.Manual
        TileViewItemElement6.Text = "Fecha:"
        TileViewItemElement6.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.Manual
        TileViewItemElement6.TextLocation = New System.Drawing.Point(0, 20)
        Me.TileViewTransferirDisponible.TileTemplate.Add(TileViewItemElement1)
        Me.TileViewTransferirDisponible.TileTemplate.Add(TileViewItemElement2)
        Me.TileViewTransferirDisponible.TileTemplate.Add(TileViewItemElement3)
        Me.TileViewTransferirDisponible.TileTemplate.Add(TileViewItemElement4)
        Me.TileViewTransferirDisponible.TileTemplate.Add(TileViewItemElement5)
        Me.TileViewTransferirDisponible.TileTemplate.Add(TileViewItemElement6)
        '
        'LabelControl203
        '
        Me.LabelControl203.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl203.Appearance.ForeColor = System.Drawing.Color.DimGray
        Me.LabelControl203.Appearance.Options.UseFont = True
        Me.LabelControl203.Appearance.Options.UseForeColor = True
        Me.LabelControl203.Location = New System.Drawing.Point(44, 76)
        Me.LabelControl203.Name = "LabelControl203"
        Me.LabelControl203.Size = New System.Drawing.Size(156, 19)
        Me.LabelControl203.TabIndex = 56
        Me.LabelControl203.Text = "Salidas Disponibles"
        '
        'lbTitulo
        '
        Me.lbTitulo.Appearance.Font = New System.Drawing.Font("Tahoma", 20.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbTitulo.Appearance.ForeColor = System.Drawing.Color.SteelBlue
        Me.lbTitulo.Appearance.Options.UseFont = True
        Me.lbTitulo.Appearance.Options.UseForeColor = True
        Me.lbTitulo.Location = New System.Drawing.Point(44, 20)
        Me.lbTitulo.Name = "lbTitulo"
        Me.lbTitulo.Size = New System.Drawing.Size(202, 33)
        Me.lbTitulo.TabIndex = 55
        Me.lbTitulo.Text = "Transferir Salida "
        '
        'SwitchTipoTraslado
        '
        Me.SwitchTipoTraslado.Location = New System.Drawing.Point(760, 70)
        Me.SwitchTipoTraslado.Name = "SwitchTipoTraslado"
        Me.SwitchTipoTraslado.Properties.OffText = "TRASLADO ONLINE"
        Me.SwitchTipoTraslado.Properties.OnText = "TRASLADO ENTRE EMPRESAS"
        Me.SwitchTipoTraslado.Size = New System.Drawing.Size(235, 24)
        Me.SwitchTipoTraslado.TabIndex = 59
        '
        'cmbAnioDocumento
        '
        Me.cmbAnioDocumento.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbAnioDocumento.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbAnioDocumento.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbAnioDocumento.ForeColor = System.Drawing.Color.Black
        Me.cmbAnioDocumento.FormattingEnabled = True
        Me.cmbAnioDocumento.Items.AddRange(New Object() {"2016", "2017", "2018", "2019", "2020", "2021", "2022", "2023", "2024", "2025", "2026", "2027", "2028", "2029", "2030", "2031", "2032", "2033", "2034", "2035", "2036", "2037", "2038", "2039", "2040", "2041", "2042", "2043", "2044", "2045", "2046", "2047", "2048", "2049", "2050"})
        Me.cmbAnioDocumento.Location = New System.Drawing.Point(630, 71)
        Me.cmbAnioDocumento.Name = "cmbAnioDocumento"
        Me.cmbAnioDocumento.Size = New System.Drawing.Size(86, 24)
        Me.cmbAnioDocumento.TabIndex = 198
        '
        'LabelControl13
        '
        Me.LabelControl13.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl13.Appearance.ForeColor = System.Drawing.Color.Black
        Me.LabelControl13.Appearance.Options.UseFont = True
        Me.LabelControl13.Appearance.Options.UseForeColor = True
        Me.LabelControl13.Location = New System.Drawing.Point(390, 73)
        Me.LabelControl13.Name = "LabelControl13"
        Me.LabelControl13.Size = New System.Drawing.Size(104, 16)
        Me.LabelControl13.TabIndex = 197
        Me.LabelControl13.Text = "Mes de Trabajo:"
        '
        'cmbMesDocumento
        '
        Me.cmbMesDocumento.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbMesDocumento.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbMesDocumento.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbMesDocumento.ForeColor = System.Drawing.Color.Black
        Me.cmbMesDocumento.FormattingEnabled = True
        Me.cmbMesDocumento.Location = New System.Drawing.Point(500, 71)
        Me.cmbMesDocumento.Name = "cmbMesDocumento"
        Me.cmbMesDocumento.Size = New System.Drawing.Size(124, 24)
        Me.cmbMesDocumento.TabIndex = 196
        '
        'viewTrasladoInventario
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.cmbAnioDocumento)
        Me.Controls.Add(Me.LabelControl13)
        Me.Controls.Add(Me.cmbMesDocumento)
        Me.Controls.Add(Me.SwitchTipoTraslado)
        Me.Controls.Add(Me.GroupControl4)
        Me.Controls.Add(Me.LabelControl203)
        Me.Controls.Add(Me.lbTitulo)
        Me.Name = "viewTrasladoInventario"
        Me.Size = New System.Drawing.Size(1018, 686)
        CType(Me.GroupControl4, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl4.ResumeLayout(False)
        CType(Me.GridTransferirDisponibles, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TileViewTransferirDisponible, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchTipoTraslado.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents GroupControl4 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents GridTransferirDisponibles As DevExpress.XtraGrid.GridControl
    Friend WithEvents TileViewTransferirDisponible As DevExpress.XtraGrid.Views.Tile.TileView
    Friend WithEvents LabelControl203 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbTitulo As DevExpress.XtraEditors.LabelControl
    Friend WithEvents SwitchTipoTraslado As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents cmbAnioDocumento As ComboBox
    Friend WithEvents LabelControl13 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmbMesDocumento As ComboBox
End Class

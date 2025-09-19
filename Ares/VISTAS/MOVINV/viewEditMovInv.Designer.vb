<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class viewEditMovInv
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(viewEditMovInv))
        Dim TileViewItemElement1 As DevExpress.XtraGrid.Views.Tile.TileViewItemElement = New DevExpress.XtraGrid.Views.Tile.TileViewItemElement()
        Dim TileViewItemElement2 As DevExpress.XtraGrid.Views.Tile.TileViewItemElement = New DevExpress.XtraGrid.Views.Tile.TileViewItemElement()
        Dim TileViewItemElement3 As DevExpress.XtraGrid.Views.Tile.TileViewItemElement = New DevExpress.XtraGrid.Views.Tile.TileViewItemElement()
        Dim TileViewItemElement4 As DevExpress.XtraGrid.Views.Tile.TileViewItemElement = New DevExpress.XtraGrid.Views.Tile.TileViewItemElement()
        Dim TileViewItemElement5 As DevExpress.XtraGrid.Views.Tile.TileViewItemElement = New DevExpress.XtraGrid.Views.Tile.TileViewItemElement()
        Dim TileViewItemElement6 As DevExpress.XtraGrid.Views.Tile.TileViewItemElement = New DevExpress.XtraGrid.Views.Tile.TileViewItemElement()
        Dim TileViewItemElement7 As DevExpress.XtraGrid.Views.Tile.TileViewItemElement = New DevExpress.XtraGrid.Views.Tile.TileViewItemElement()
        Dim TileViewItemElement8 As DevExpress.XtraGrid.Views.Tile.TileViewItemElement = New DevExpress.XtraGrid.Views.Tile.TileViewItemElement()
        Me.btnCerrar = New DevExpress.XtraEditors.SimpleButton()
        Me.LbTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl84 = New DevExpress.XtraEditors.LabelControl()
        Me.cmbMovinvBodega = New System.Windows.Forms.ComboBox()
        Me.LabelControl27 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl179 = New DevExpress.XtraEditors.LabelControl()
        Me.txtMovInvObs = New System.Windows.Forms.TextBox()
        Me.LabelControl169 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl166 = New DevExpress.XtraEditors.LabelControl()
        Me.LbMovInvTotalPrecio = New DevExpress.XtraEditors.LabelControl()
        Me.LbMovInvTotalCosto = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl167 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl168 = New DevExpress.XtraEditors.LabelControl()
        Me.cmdMovInvGuardar = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl137 = New DevExpress.XtraEditors.LabelControl()
        Me.txtMovInvCodProd = New System.Windows.Forms.TextBox()
        Me.DGVMovInvListado = New System.Windows.Forms.DataGridView()
        Me.IdDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CODPRODDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CODPROD2DataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DESPRODDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DESPROD2DataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DESPROD3DataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.UXCDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CODMEDIDADataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.EQUIVALEDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.COSTODataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PRECIODataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CODMARCADataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DESMARCADataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CODCLAUNODataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DESCLAUNODataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CODCLADOSDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DESCLADOSDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.EXISTENCIADataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PRECIOQDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.MAYOREOADataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.MAYOREOBDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.MAYOREOCDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.EXENTODataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.NFDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TblBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.VENTASDataSet = New Ares.VENTASDataSet()
        Me.cmdMovInvFiltroDescripcion = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl138 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl140 = New DevExpress.XtraEditors.LabelControl()
        Me.txtMovInvFecha = New DevExpress.XtraEditors.DateEdit()
        Me.txtMovInvCorrelativo = New DevExpress.XtraEditors.TextEdit()
        Me.txtMovInvFiltro = New System.Windows.Forms.TextBox()
        Me.GridTempMovInv = New DevExpress.XtraGrid.GridControl()
        Me.TileViewTempMovInv = New DevExpress.XtraGrid.Views.Tile.TileView()
        Me.cmbSerieMovInv = New System.Windows.Forms.TextBox()
        CType(Me.DGVMovInvListado, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.VENTASDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtMovInvFecha.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtMovInvFecha.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtMovInvCorrelativo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridTempMovInv, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TileViewTempMovInv, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnCerrar
        '
        Me.btnCerrar.Appearance.Font = New System.Drawing.Font("Tahoma", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCerrar.Appearance.ForeColor = System.Drawing.Color.Red
        Me.btnCerrar.Appearance.Options.UseFont = True
        Me.btnCerrar.Appearance.Options.UseForeColor = True
        Me.btnCerrar.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btnCerrar.Location = New System.Drawing.Point(20, 13)
        Me.btnCerrar.Name = "btnCerrar"
        Me.btnCerrar.Size = New System.Drawing.Size(58, 36)
        Me.btnCerrar.TabIndex = 156
        Me.btnCerrar.Text = "X"
        '
        'LbTitulo
        '
        Me.LbTitulo.Appearance.Font = New System.Drawing.Font("Tahoma", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LbTitulo.Appearance.ForeColor = System.Drawing.Color.SteelBlue
        Me.LbTitulo.Appearance.Options.UseFont = True
        Me.LbTitulo.Appearance.Options.UseForeColor = True
        Me.LbTitulo.Location = New System.Drawing.Point(96, 16)
        Me.LbTitulo.Name = "LbTitulo"
        Me.LbTitulo.Size = New System.Drawing.Size(238, 25)
        Me.LbTitulo.TabIndex = 134
        Me.LbTitulo.Text = "Movimiento de Inventario"
        '
        'LabelControl84
        '
        Me.LabelControl84.Location = New System.Drawing.Point(39, 117)
        Me.LabelControl84.Name = "LabelControl84"
        Me.LabelControl84.Size = New System.Drawing.Size(40, 13)
        Me.LabelControl84.TabIndex = 197
        Me.LabelControl84.Text = "Bodega:"
        Me.LabelControl84.Visible = False
        '
        'cmbMovinvBodega
        '
        Me.cmbMovinvBodega.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbMovinvBodega.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbMovinvBodega.FormattingEnabled = True
        Me.cmbMovinvBodega.Location = New System.Drawing.Point(81, 114)
        Me.cmbMovinvBodega.Name = "cmbMovinvBodega"
        Me.cmbMovinvBodega.Size = New System.Drawing.Size(131, 21)
        Me.cmbMovinvBodega.TabIndex = 196
        Me.cmbMovinvBodega.Visible = False
        '
        'LabelControl27
        '
        Me.LabelControl27.Location = New System.Drawing.Point(39, 88)
        Me.LabelControl27.Name = "LabelControl27"
        Me.LabelControl27.Size = New System.Drawing.Size(28, 13)
        Me.LabelControl27.TabIndex = 195
        Me.LabelControl27.Text = "Serie:"
        '
        'LabelControl179
        '
        Me.LabelControl179.Location = New System.Drawing.Point(335, 132)
        Me.LabelControl179.Name = "LabelControl179"
        Me.LabelControl179.Size = New System.Drawing.Size(75, 13)
        Me.LabelControl179.TabIndex = 191
        Me.LabelControl179.Text = "Observaciones:"
        '
        'txtMovInvObs
        '
        Me.txtMovInvObs.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtMovInvObs.Location = New System.Drawing.Point(333, 149)
        Me.txtMovInvObs.MaxLength = 250
        Me.txtMovInvObs.Multiline = True
        Me.txtMovInvObs.Name = "txtMovInvObs"
        Me.txtMovInvObs.Size = New System.Drawing.Size(341, 54)
        Me.txtMovInvObs.TabIndex = 192
        '
        'LabelControl169
        '
        Me.LabelControl169.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl169.Appearance.Options.UseFont = True
        Me.LabelControl169.Location = New System.Drawing.Point(775, 36)
        Me.LabelControl169.Name = "LabelControl169"
        Me.LabelControl169.Size = New System.Drawing.Size(73, 16)
        Me.LabelControl169.TabIndex = 190
        Me.LabelControl169.Text = "Total Precio:"
        '
        'LabelControl166
        '
        Me.LabelControl166.Appearance.Font = New System.Drawing.Font("Tahoma", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl166.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.LabelControl166.Appearance.Options.UseFont = True
        Me.LabelControl166.Appearance.Options.UseForeColor = True
        Me.LabelControl166.Location = New System.Drawing.Point(863, 30)
        Me.LabelControl166.Name = "LabelControl166"
        Me.LabelControl166.Size = New System.Drawing.Size(16, 25)
        Me.LabelControl166.TabIndex = 189
        Me.LabelControl166.Text = "Q"
        '
        'LbMovInvTotalPrecio
        '
        Me.LbMovInvTotalPrecio.Appearance.Font = New System.Drawing.Font("Tahoma", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LbMovInvTotalPrecio.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.LbMovInvTotalPrecio.Appearance.Options.UseFont = True
        Me.LbMovInvTotalPrecio.Appearance.Options.UseForeColor = True
        Me.LbMovInvTotalPrecio.Location = New System.Drawing.Point(885, 30)
        Me.LbMovInvTotalPrecio.Name = "LbMovInvTotalPrecio"
        Me.LbMovInvTotalPrecio.Size = New System.Drawing.Size(105, 25)
        Me.LbMovInvTotalPrecio.TabIndex = 188
        Me.LbMovInvTotalPrecio.Text = "10,000.00"
        '
        'LbMovInvTotalCosto
        '
        Me.LbMovInvTotalCosto.Appearance.Font = New System.Drawing.Font("Tahoma", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LbMovInvTotalCosto.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.LbMovInvTotalCosto.Appearance.Options.UseFont = True
        Me.LbMovInvTotalCosto.Appearance.Options.UseForeColor = True
        Me.LbMovInvTotalCosto.Location = New System.Drawing.Point(885, 5)
        Me.LbMovInvTotalCosto.Name = "LbMovInvTotalCosto"
        Me.LbMovInvTotalCosto.Size = New System.Drawing.Size(105, 25)
        Me.LbMovInvTotalCosto.TabIndex = 187
        Me.LbMovInvTotalCosto.Text = "10,000.00"
        '
        'LabelControl167
        '
        Me.LabelControl167.Appearance.Font = New System.Drawing.Font("Tahoma", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl167.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.LabelControl167.Appearance.Options.UseFont = True
        Me.LabelControl167.Appearance.Options.UseForeColor = True
        Me.LabelControl167.Location = New System.Drawing.Point(863, 5)
        Me.LabelControl167.Name = "LabelControl167"
        Me.LabelControl167.Size = New System.Drawing.Size(16, 25)
        Me.LabelControl167.TabIndex = 186
        Me.LabelControl167.Text = "Q"
        '
        'LabelControl168
        '
        Me.LabelControl168.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl168.Appearance.Options.UseFont = True
        Me.LabelControl168.Location = New System.Drawing.Point(775, 10)
        Me.LabelControl168.Name = "LabelControl168"
        Me.LabelControl168.Size = New System.Drawing.Size(70, 16)
        Me.LabelControl168.TabIndex = 185
        Me.LabelControl168.Text = "Total Costo:"
        '
        'cmdMovInvGuardar
        '
        Me.cmdMovInvGuardar.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.cmdMovInvGuardar.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdMovInvGuardar.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.cmdMovInvGuardar.Appearance.Options.UseBackColor = True
        Me.cmdMovInvGuardar.Appearance.Options.UseFont = True
        Me.cmdMovInvGuardar.Appearance.Options.UseForeColor = True
        Me.cmdMovInvGuardar.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.cmdMovInvGuardar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cmdMovInvGuardar.ImageOptions.Image = CType(resources.GetObject("cmdMovInvGuardar.ImageOptions.Image"), System.Drawing.Image)
        Me.cmdMovInvGuardar.Location = New System.Drawing.Point(515, 17)
        Me.cmdMovInvGuardar.Name = "cmdMovInvGuardar"
        Me.cmdMovInvGuardar.Size = New System.Drawing.Size(140, 57)
        Me.cmdMovInvGuardar.TabIndex = 184
        Me.cmdMovInvGuardar.Text = "Terminar"
        '
        'LabelControl137
        '
        Me.LabelControl137.Location = New System.Drawing.Point(22, 162)
        Me.LabelControl137.Name = "LabelControl137"
        Me.LabelControl137.Size = New System.Drawing.Size(37, 13)
        Me.LabelControl137.TabIndex = 177
        Me.LabelControl137.Text = "Código:"
        '
        'txtMovInvCodProd
        '
        Me.txtMovInvCodProd.BackColor = System.Drawing.Color.LemonChiffon
        Me.txtMovInvCodProd.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtMovInvCodProd.Location = New System.Drawing.Point(62, 154)
        Me.txtMovInvCodProd.Name = "txtMovInvCodProd"
        Me.txtMovInvCodProd.Size = New System.Drawing.Size(223, 27)
        Me.txtMovInvCodProd.TabIndex = 180
        '
        'DGVMovInvListado
        '
        Me.DGVMovInvListado.AllowUserToAddRows = False
        Me.DGVMovInvListado.AllowUserToDeleteRows = False
        Me.DGVMovInvListado.AllowUserToOrderColumns = True
        Me.DGVMovInvListado.AutoGenerateColumns = False
        Me.DGVMovInvListado.BackgroundColor = System.Drawing.Color.White
        Me.DGVMovInvListado.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.DGVMovInvListado.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DGVMovInvListado.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.IdDataGridViewTextBoxColumn, Me.CODPRODDataGridViewTextBoxColumn, Me.CODPROD2DataGridViewTextBoxColumn, Me.DESPRODDataGridViewTextBoxColumn, Me.DESPROD2DataGridViewTextBoxColumn, Me.DESPROD3DataGridViewTextBoxColumn, Me.UXCDataGridViewTextBoxColumn, Me.CODMEDIDADataGridViewTextBoxColumn, Me.EQUIVALEDataGridViewTextBoxColumn, Me.COSTODataGridViewTextBoxColumn, Me.PRECIODataGridViewTextBoxColumn, Me.CODMARCADataGridViewTextBoxColumn, Me.DESMARCADataGridViewTextBoxColumn, Me.CODCLAUNODataGridViewTextBoxColumn, Me.DESCLAUNODataGridViewTextBoxColumn, Me.CODCLADOSDataGridViewTextBoxColumn, Me.DESCLADOSDataGridViewTextBoxColumn, Me.EXISTENCIADataGridViewTextBoxColumn, Me.PRECIOQDataGridViewTextBoxColumn, Me.MAYOREOADataGridViewTextBoxColumn, Me.MAYOREOBDataGridViewTextBoxColumn, Me.MAYOREOCDataGridViewTextBoxColumn, Me.EXENTODataGridViewTextBoxColumn, Me.NFDataGridViewTextBoxColumn})
        Me.DGVMovInvListado.DataSource = Me.TblBindingSource
        Me.DGVMovInvListado.GridColor = System.Drawing.SystemColors.ActiveCaption
        Me.DGVMovInvListado.Location = New System.Drawing.Point(11, 236)
        Me.DGVMovInvListado.MultiSelect = False
        Me.DGVMovInvListado.Name = "DGVMovInvListado"
        Me.DGVMovInvListado.ReadOnly = True
        Me.DGVMovInvListado.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DGVMovInvListado.Size = New System.Drawing.Size(663, 375)
        Me.DGVMovInvListado.TabIndex = 182
        '
        'IdDataGridViewTextBoxColumn
        '
        Me.IdDataGridViewTextBoxColumn.DataPropertyName = "Id"
        Me.IdDataGridViewTextBoxColumn.HeaderText = "Id"
        Me.IdDataGridViewTextBoxColumn.Name = "IdDataGridViewTextBoxColumn"
        Me.IdDataGridViewTextBoxColumn.ReadOnly = True
        Me.IdDataGridViewTextBoxColumn.Visible = False
        '
        'CODPRODDataGridViewTextBoxColumn
        '
        Me.CODPRODDataGridViewTextBoxColumn.DataPropertyName = "CODPROD"
        Me.CODPRODDataGridViewTextBoxColumn.HeaderText = "CODPROD"
        Me.CODPRODDataGridViewTextBoxColumn.Name = "CODPRODDataGridViewTextBoxColumn"
        Me.CODPRODDataGridViewTextBoxColumn.ReadOnly = True
        Me.CODPRODDataGridViewTextBoxColumn.Width = 5
        '
        'CODPROD2DataGridViewTextBoxColumn
        '
        Me.CODPROD2DataGridViewTextBoxColumn.DataPropertyName = "CODPROD2"
        Me.CODPROD2DataGridViewTextBoxColumn.HeaderText = "CODPROD2"
        Me.CODPROD2DataGridViewTextBoxColumn.Name = "CODPROD2DataGridViewTextBoxColumn"
        Me.CODPROD2DataGridViewTextBoxColumn.ReadOnly = True
        Me.CODPROD2DataGridViewTextBoxColumn.Visible = False
        '
        'DESPRODDataGridViewTextBoxColumn
        '
        Me.DESPRODDataGridViewTextBoxColumn.DataPropertyName = "DESPROD"
        Me.DESPRODDataGridViewTextBoxColumn.HeaderText = "DESPROD"
        Me.DESPRODDataGridViewTextBoxColumn.Name = "DESPRODDataGridViewTextBoxColumn"
        Me.DESPRODDataGridViewTextBoxColumn.ReadOnly = True
        Me.DESPRODDataGridViewTextBoxColumn.Width = 250
        '
        'DESPROD2DataGridViewTextBoxColumn
        '
        Me.DESPROD2DataGridViewTextBoxColumn.DataPropertyName = "DESPROD2"
        Me.DESPROD2DataGridViewTextBoxColumn.HeaderText = "DESPROD2"
        Me.DESPROD2DataGridViewTextBoxColumn.Name = "DESPROD2DataGridViewTextBoxColumn"
        Me.DESPROD2DataGridViewTextBoxColumn.ReadOnly = True
        Me.DESPROD2DataGridViewTextBoxColumn.Visible = False
        '
        'DESPROD3DataGridViewTextBoxColumn
        '
        Me.DESPROD3DataGridViewTextBoxColumn.DataPropertyName = "DESPROD3"
        Me.DESPROD3DataGridViewTextBoxColumn.HeaderText = "DESPROD3"
        Me.DESPROD3DataGridViewTextBoxColumn.Name = "DESPROD3DataGridViewTextBoxColumn"
        Me.DESPROD3DataGridViewTextBoxColumn.ReadOnly = True
        Me.DESPROD3DataGridViewTextBoxColumn.Visible = False
        '
        'UXCDataGridViewTextBoxColumn
        '
        Me.UXCDataGridViewTextBoxColumn.DataPropertyName = "UXC"
        Me.UXCDataGridViewTextBoxColumn.HeaderText = "UXC"
        Me.UXCDataGridViewTextBoxColumn.Name = "UXCDataGridViewTextBoxColumn"
        Me.UXCDataGridViewTextBoxColumn.ReadOnly = True
        Me.UXCDataGridViewTextBoxColumn.Visible = False
        '
        'CODMEDIDADataGridViewTextBoxColumn
        '
        Me.CODMEDIDADataGridViewTextBoxColumn.DataPropertyName = "CODMEDIDA"
        Me.CODMEDIDADataGridViewTextBoxColumn.HeaderText = "CODMEDIDA"
        Me.CODMEDIDADataGridViewTextBoxColumn.Name = "CODMEDIDADataGridViewTextBoxColumn"
        Me.CODMEDIDADataGridViewTextBoxColumn.ReadOnly = True
        '
        'EQUIVALEDataGridViewTextBoxColumn
        '
        Me.EQUIVALEDataGridViewTextBoxColumn.DataPropertyName = "EQUIVALE"
        Me.EQUIVALEDataGridViewTextBoxColumn.HeaderText = "EQUIVALE"
        Me.EQUIVALEDataGridViewTextBoxColumn.Name = "EQUIVALEDataGridViewTextBoxColumn"
        Me.EQUIVALEDataGridViewTextBoxColumn.ReadOnly = True
        Me.EQUIVALEDataGridViewTextBoxColumn.Visible = False
        '
        'COSTODataGridViewTextBoxColumn
        '
        Me.COSTODataGridViewTextBoxColumn.DataPropertyName = "COSTO"
        Me.COSTODataGridViewTextBoxColumn.HeaderText = "COSTO"
        Me.COSTODataGridViewTextBoxColumn.Name = "COSTODataGridViewTextBoxColumn"
        Me.COSTODataGridViewTextBoxColumn.ReadOnly = True
        Me.COSTODataGridViewTextBoxColumn.Width = 90
        '
        'PRECIODataGridViewTextBoxColumn
        '
        Me.PRECIODataGridViewTextBoxColumn.DataPropertyName = "PRECIO"
        Me.PRECIODataGridViewTextBoxColumn.HeaderText = "PRECIO"
        Me.PRECIODataGridViewTextBoxColumn.Name = "PRECIODataGridViewTextBoxColumn"
        Me.PRECIODataGridViewTextBoxColumn.ReadOnly = True
        Me.PRECIODataGridViewTextBoxColumn.Width = 90
        '
        'CODMARCADataGridViewTextBoxColumn
        '
        Me.CODMARCADataGridViewTextBoxColumn.DataPropertyName = "CODMARCA"
        Me.CODMARCADataGridViewTextBoxColumn.HeaderText = "CODMARCA"
        Me.CODMARCADataGridViewTextBoxColumn.Name = "CODMARCADataGridViewTextBoxColumn"
        Me.CODMARCADataGridViewTextBoxColumn.ReadOnly = True
        Me.CODMARCADataGridViewTextBoxColumn.Visible = False
        '
        'DESMARCADataGridViewTextBoxColumn
        '
        Me.DESMARCADataGridViewTextBoxColumn.DataPropertyName = "DESMARCA"
        Me.DESMARCADataGridViewTextBoxColumn.HeaderText = "DESMARCA"
        Me.DESMARCADataGridViewTextBoxColumn.Name = "DESMARCADataGridViewTextBoxColumn"
        Me.DESMARCADataGridViewTextBoxColumn.ReadOnly = True
        Me.DESMARCADataGridViewTextBoxColumn.Visible = False
        '
        'CODCLAUNODataGridViewTextBoxColumn
        '
        Me.CODCLAUNODataGridViewTextBoxColumn.DataPropertyName = "CODCLAUNO"
        Me.CODCLAUNODataGridViewTextBoxColumn.HeaderText = "CODCLAUNO"
        Me.CODCLAUNODataGridViewTextBoxColumn.Name = "CODCLAUNODataGridViewTextBoxColumn"
        Me.CODCLAUNODataGridViewTextBoxColumn.ReadOnly = True
        Me.CODCLAUNODataGridViewTextBoxColumn.Visible = False
        '
        'DESCLAUNODataGridViewTextBoxColumn
        '
        Me.DESCLAUNODataGridViewTextBoxColumn.DataPropertyName = "DESCLAUNO"
        Me.DESCLAUNODataGridViewTextBoxColumn.HeaderText = "DESCLAUNO"
        Me.DESCLAUNODataGridViewTextBoxColumn.Name = "DESCLAUNODataGridViewTextBoxColumn"
        Me.DESCLAUNODataGridViewTextBoxColumn.ReadOnly = True
        Me.DESCLAUNODataGridViewTextBoxColumn.Visible = False
        '
        'CODCLADOSDataGridViewTextBoxColumn
        '
        Me.CODCLADOSDataGridViewTextBoxColumn.DataPropertyName = "CODCLADOS"
        Me.CODCLADOSDataGridViewTextBoxColumn.HeaderText = "CODCLADOS"
        Me.CODCLADOSDataGridViewTextBoxColumn.Name = "CODCLADOSDataGridViewTextBoxColumn"
        Me.CODCLADOSDataGridViewTextBoxColumn.ReadOnly = True
        Me.CODCLADOSDataGridViewTextBoxColumn.Visible = False
        '
        'DESCLADOSDataGridViewTextBoxColumn
        '
        Me.DESCLADOSDataGridViewTextBoxColumn.DataPropertyName = "DESCLADOS"
        Me.DESCLADOSDataGridViewTextBoxColumn.HeaderText = "DESCLADOS"
        Me.DESCLADOSDataGridViewTextBoxColumn.Name = "DESCLADOSDataGridViewTextBoxColumn"
        Me.DESCLADOSDataGridViewTextBoxColumn.ReadOnly = True
        Me.DESCLADOSDataGridViewTextBoxColumn.Visible = False
        '
        'EXISTENCIADataGridViewTextBoxColumn
        '
        Me.EXISTENCIADataGridViewTextBoxColumn.DataPropertyName = "EXISTENCIA"
        Me.EXISTENCIADataGridViewTextBoxColumn.HeaderText = "EXISTENCIA"
        Me.EXISTENCIADataGridViewTextBoxColumn.Name = "EXISTENCIADataGridViewTextBoxColumn"
        Me.EXISTENCIADataGridViewTextBoxColumn.ReadOnly = True
        Me.EXISTENCIADataGridViewTextBoxColumn.Width = 80
        '
        'PRECIOQDataGridViewTextBoxColumn
        '
        Me.PRECIOQDataGridViewTextBoxColumn.DataPropertyName = "PRECIOQ"
        Me.PRECIOQDataGridViewTextBoxColumn.HeaderText = "PRECIOQ"
        Me.PRECIOQDataGridViewTextBoxColumn.Name = "PRECIOQDataGridViewTextBoxColumn"
        Me.PRECIOQDataGridViewTextBoxColumn.ReadOnly = True
        Me.PRECIOQDataGridViewTextBoxColumn.Visible = False
        '
        'MAYOREOADataGridViewTextBoxColumn
        '
        Me.MAYOREOADataGridViewTextBoxColumn.DataPropertyName = "MAYOREOA"
        Me.MAYOREOADataGridViewTextBoxColumn.HeaderText = "MAYOREOA"
        Me.MAYOREOADataGridViewTextBoxColumn.Name = "MAYOREOADataGridViewTextBoxColumn"
        Me.MAYOREOADataGridViewTextBoxColumn.ReadOnly = True
        Me.MAYOREOADataGridViewTextBoxColumn.Visible = False
        '
        'MAYOREOBDataGridViewTextBoxColumn
        '
        Me.MAYOREOBDataGridViewTextBoxColumn.DataPropertyName = "MAYOREOB"
        Me.MAYOREOBDataGridViewTextBoxColumn.HeaderText = "MAYOREOB"
        Me.MAYOREOBDataGridViewTextBoxColumn.Name = "MAYOREOBDataGridViewTextBoxColumn"
        Me.MAYOREOBDataGridViewTextBoxColumn.ReadOnly = True
        Me.MAYOREOBDataGridViewTextBoxColumn.Visible = False
        '
        'MAYOREOCDataGridViewTextBoxColumn
        '
        Me.MAYOREOCDataGridViewTextBoxColumn.DataPropertyName = "MAYOREOC"
        Me.MAYOREOCDataGridViewTextBoxColumn.HeaderText = "MAYOREOC"
        Me.MAYOREOCDataGridViewTextBoxColumn.Name = "MAYOREOCDataGridViewTextBoxColumn"
        Me.MAYOREOCDataGridViewTextBoxColumn.ReadOnly = True
        Me.MAYOREOCDataGridViewTextBoxColumn.Visible = False
        '
        'EXENTODataGridViewTextBoxColumn
        '
        Me.EXENTODataGridViewTextBoxColumn.DataPropertyName = "EXENTO"
        Me.EXENTODataGridViewTextBoxColumn.HeaderText = "EXENTO"
        Me.EXENTODataGridViewTextBoxColumn.Name = "EXENTODataGridViewTextBoxColumn"
        Me.EXENTODataGridViewTextBoxColumn.ReadOnly = True
        Me.EXENTODataGridViewTextBoxColumn.Visible = False
        '
        'NFDataGridViewTextBoxColumn
        '
        Me.NFDataGridViewTextBoxColumn.DataPropertyName = "NF"
        Me.NFDataGridViewTextBoxColumn.HeaderText = "NF"
        Me.NFDataGridViewTextBoxColumn.Name = "NFDataGridViewTextBoxColumn"
        Me.NFDataGridViewTextBoxColumn.ReadOnly = True
        Me.NFDataGridViewTextBoxColumn.Visible = False
        '
        'TblBindingSource
        '
        Me.TblBindingSource.DataMember = "tbl"
        Me.TblBindingSource.DataSource = Me.VENTASDataSet
        '
        'VENTASDataSet
        '
        Me.VENTASDataSet.DataSetName = "VENTASDataSet"
        Me.VENTASDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'cmdMovInvFiltroDescripcion
        '
        Me.cmdMovInvFiltroDescripcion.Appearance.BackColor = System.Drawing.Color.SteelBlue
        Me.cmdMovInvFiltroDescripcion.Appearance.Font = New System.Drawing.Font("Tahoma", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdMovInvFiltroDescripcion.Appearance.ForeColor = System.Drawing.Color.White
        Me.cmdMovInvFiltroDescripcion.Appearance.Options.UseBackColor = True
        Me.cmdMovInvFiltroDescripcion.Appearance.Options.UseFont = True
        Me.cmdMovInvFiltroDescripcion.Appearance.Options.UseForeColor = True
        Me.cmdMovInvFiltroDescripcion.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.cmdMovInvFiltroDescripcion.Location = New System.Drawing.Point(328, 209)
        Me.cmdMovInvFiltroDescripcion.Name = "cmdMovInvFiltroDescripcion"
        Me.cmdMovInvFiltroDescripcion.Size = New System.Drawing.Size(89, 21)
        Me.cmdMovInvFiltroDescripcion.TabIndex = 183
        Me.cmdMovInvFiltroDescripcion.Text = "Por Descripción" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "F1"
        '
        'LabelControl138
        '
        Me.LabelControl138.Location = New System.Drawing.Point(22, 198)
        Me.LabelControl138.Name = "LabelControl138"
        Me.LabelControl138.Size = New System.Drawing.Size(36, 13)
        Me.LabelControl138.TabIndex = 176
        Me.LabelControl138.Text = "Buscar:"
        '
        'LabelControl140
        '
        Me.LabelControl140.Location = New System.Drawing.Point(85, 59)
        Me.LabelControl140.Name = "LabelControl140"
        Me.LabelControl140.Size = New System.Drawing.Size(33, 13)
        Me.LabelControl140.TabIndex = 175
        Me.LabelControl140.Text = "Fecha:"
        '
        'txtMovInvFecha
        '
        Me.txtMovInvFecha.EditValue = Nothing
        Me.txtMovInvFecha.Location = New System.Drawing.Point(146, 56)
        Me.txtMovInvFecha.Name = "txtMovInvFecha"
        Me.txtMovInvFecha.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtMovInvFecha.Properties.Appearance.Options.UseFont = True
        Me.txtMovInvFecha.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.txtMovInvFecha.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.txtMovInvFecha.Size = New System.Drawing.Size(139, 22)
        Me.txtMovInvFecha.TabIndex = 178
        '
        'txtMovInvCorrelativo
        '
        Me.txtMovInvCorrelativo.Enabled = False
        Me.txtMovInvCorrelativo.Location = New System.Drawing.Point(208, 85)
        Me.txtMovInvCorrelativo.Name = "txtMovInvCorrelativo"
        Me.txtMovInvCorrelativo.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtMovInvCorrelativo.Properties.Appearance.Options.UseFont = True
        Me.txtMovInvCorrelativo.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.txtMovInvCorrelativo.Size = New System.Drawing.Size(139, 20)
        Me.txtMovInvCorrelativo.TabIndex = 179
        '
        'txtMovInvFiltro
        '
        Me.txtMovInvFiltro.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtMovInvFiltro.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtMovInvFiltro.Location = New System.Drawing.Point(62, 190)
        Me.txtMovInvFiltro.Name = "txtMovInvFiltro"
        Me.txtMovInvFiltro.Size = New System.Drawing.Size(223, 27)
        Me.txtMovInvFiltro.TabIndex = 181
        '
        'GridTempMovInv
        '
        Me.GridTempMovInv.Location = New System.Drawing.Point(678, 52)
        Me.GridTempMovInv.MainView = Me.TileViewTempMovInv
        Me.GridTempMovInv.Name = "GridTempMovInv"
        Me.GridTempMovInv.Size = New System.Drawing.Size(404, 559)
        Me.GridTempMovInv.TabIndex = 174
        Me.GridTempMovInv.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.TileViewTempMovInv})
        '
        'TileViewTempMovInv
        '
        Me.TileViewTempMovInv.GridControl = Me.GridTempMovInv
        Me.TileViewTempMovInv.Name = "TileViewTempMovInv"
        Me.TileViewTempMovInv.OptionsFind.AlwaysVisible = True
        Me.TileViewTempMovInv.OptionsFind.FindNullPrompt = "Escriba para buscar..."
        Me.TileViewTempMovInv.OptionsTiles.ColumnCount = 1
        Me.TileViewTempMovInv.OptionsTiles.ItemSize = New System.Drawing.Size(248, 130)
        Me.TileViewTempMovInv.OptionsTiles.Orientation = System.Windows.Forms.Orientation.Vertical
        Me.TileViewTempMovInv.OptionsTiles.RowCount = 50
        TileViewItemElement1.Appearance.Normal.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        TileViewItemElement1.Appearance.Normal.Options.UseFont = True
        TileViewItemElement1.Text = "001"
        TileViewItemElement1.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.Manual
        TileViewItemElement1.TextLocation = New System.Drawing.Point(80, 0)
        TileViewItemElement2.Appearance.Normal.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        TileViewItemElement2.Appearance.Normal.Options.UseFont = True
        TileViewItemElement2.Text = "ACETAMINOFEN"
        TileViewItemElement2.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.Manual
        TileViewItemElement2.TextLocation = New System.Drawing.Point(0, 20)
        TileViewItemElement3.Appearance.Normal.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        TileViewItemElement3.Appearance.Normal.Options.UseFont = True
        TileViewItemElement3.Text = "Q 200.00"
        TileViewItemElement3.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.Manual
        TileViewItemElement3.TextLocation = New System.Drawing.Point(130, 80)
        TileViewItemElement4.Appearance.Normal.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        TileViewItemElement4.Appearance.Normal.Options.UseFont = True
        TileViewItemElement4.Text = "100"
        TileViewItemElement4.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.Manual
        TileViewItemElement4.TextLocation = New System.Drawing.Point(0, 75)
        TileViewItemElement5.Text = "Cantidad:"
        TileViewItemElement5.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.Manual
        TileViewItemElement5.TextLocation = New System.Drawing.Point(0, 60)
        TileViewItemElement6.Text = "Código:"
        TileViewItemElement6.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.Manual
        TileViewItemElement7.Appearance.Normal.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        TileViewItemElement7.Appearance.Normal.Options.UseFont = True
        TileViewItemElement7.Text = "MEDIA DOCENA"
        TileViewItemElement7.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.Manual
        TileViewItemElement7.TextLocation = New System.Drawing.Point(0, 95)
        TileViewItemElement8.Appearance.Normal.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        TileViewItemElement8.Appearance.Normal.Options.UseFont = True
        TileViewItemElement8.Text = "Q 100.00"
        TileViewItemElement8.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.Manual
        TileViewItemElement8.TextLocation = New System.Drawing.Point(145, 60)
        TileViewItemElement8.UseImageInTransition = False
        Me.TileViewTempMovInv.TileTemplate.Add(TileViewItemElement1)
        Me.TileViewTempMovInv.TileTemplate.Add(TileViewItemElement2)
        Me.TileViewTempMovInv.TileTemplate.Add(TileViewItemElement3)
        Me.TileViewTempMovInv.TileTemplate.Add(TileViewItemElement4)
        Me.TileViewTempMovInv.TileTemplate.Add(TileViewItemElement5)
        Me.TileViewTempMovInv.TileTemplate.Add(TileViewItemElement6)
        Me.TileViewTempMovInv.TileTemplate.Add(TileViewItemElement7)
        Me.TileViewTempMovInv.TileTemplate.Add(TileViewItemElement8)
        '
        'cmbSerieMovInv
        '
        Me.cmbSerieMovInv.Enabled = False
        Me.cmbSerieMovInv.Location = New System.Drawing.Point(81, 84)
        Me.cmbSerieMovInv.Name = "cmbSerieMovInv"
        Me.cmbSerieMovInv.Size = New System.Drawing.Size(108, 21)
        Me.cmbSerieMovInv.TabIndex = 198
        '
        'viewEditMovInv
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.cmbSerieMovInv)
        Me.Controls.Add(Me.LabelControl84)
        Me.Controls.Add(Me.cmbMovinvBodega)
        Me.Controls.Add(Me.LabelControl27)
        Me.Controls.Add(Me.LabelControl179)
        Me.Controls.Add(Me.txtMovInvObs)
        Me.Controls.Add(Me.LabelControl169)
        Me.Controls.Add(Me.LabelControl166)
        Me.Controls.Add(Me.LbMovInvTotalPrecio)
        Me.Controls.Add(Me.LbMovInvTotalCosto)
        Me.Controls.Add(Me.LabelControl167)
        Me.Controls.Add(Me.LabelControl168)
        Me.Controls.Add(Me.cmdMovInvGuardar)
        Me.Controls.Add(Me.LabelControl137)
        Me.Controls.Add(Me.txtMovInvCodProd)
        Me.Controls.Add(Me.DGVMovInvListado)
        Me.Controls.Add(Me.cmdMovInvFiltroDescripcion)
        Me.Controls.Add(Me.LabelControl138)
        Me.Controls.Add(Me.LabelControl140)
        Me.Controls.Add(Me.txtMovInvFecha)
        Me.Controls.Add(Me.txtMovInvCorrelativo)
        Me.Controls.Add(Me.txtMovInvFiltro)
        Me.Controls.Add(Me.GridTempMovInv)
        Me.Controls.Add(Me.btnCerrar)
        Me.Controls.Add(Me.LbTitulo)
        Me.Name = "viewEditMovInv"
        Me.Size = New System.Drawing.Size(1090, 633)
        CType(Me.DGVMovInvListado, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.VENTASDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtMovInvFecha.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtMovInvFecha.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtMovInvCorrelativo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridTempMovInv, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TileViewTempMovInv, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents btnCerrar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LbTitulo As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl84 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmbMovinvBodega As ComboBox
    Friend WithEvents LabelControl27 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl179 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtMovInvObs As TextBox
    Friend WithEvents LabelControl169 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl166 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LbMovInvTotalPrecio As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LbMovInvTotalCosto As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl167 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl168 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmdMovInvGuardar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl137 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtMovInvCodProd As TextBox
    Friend WithEvents DGVMovInvListado As DataGridView
    Friend WithEvents cmdMovInvFiltroDescripcion As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl138 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl140 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtMovInvFecha As DevExpress.XtraEditors.DateEdit
    Friend WithEvents txtMovInvCorrelativo As DevExpress.XtraEditors.TextEdit
    Friend WithEvents txtMovInvFiltro As TextBox
    Friend WithEvents GridTempMovInv As DevExpress.XtraGrid.GridControl
    Friend WithEvents TileViewTempMovInv As DevExpress.XtraGrid.Views.Tile.TileView
    Friend WithEvents TblBindingSource As BindingSource
    Friend WithEvents VENTASDataSet As VENTASDataSet
    Friend WithEvents cmbSerieMovInv As TextBox
    Friend WithEvents IdDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents CODPRODDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents CODPROD2DataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents DESPRODDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents DESPROD2DataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents DESPROD3DataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents UXCDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents CODMEDIDADataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents EQUIVALEDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents COSTODataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents PRECIODataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents CODMARCADataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents DESMARCADataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents CODCLAUNODataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents DESCLAUNODataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents CODCLADOSDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents DESCLADOSDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents EXISTENCIADataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents PRECIOQDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents MAYOREOADataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents MAYOREOBDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents MAYOREOCDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents EXENTODataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents NFDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
End Class

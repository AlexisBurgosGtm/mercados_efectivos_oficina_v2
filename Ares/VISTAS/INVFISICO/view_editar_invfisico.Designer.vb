<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class view_editar_invfisico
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(view_editar_invfisico))
        Me.GroupControl2 = New DevExpress.XtraEditors.GroupControl()
        Me.txtVendedor = New DevExpress.XtraEditors.TextEdit()
        Me.btnImprimirIdentificador = New DevExpress.XtraEditors.SimpleButton()
        Me.btnExportarIdentificador = New DevExpress.XtraEditors.SimpleButton()
        Me.lbTotalAjuste = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl10 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl6 = New DevExpress.XtraEditors.LabelControl()
        Me.txtIdentificador = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl9 = New DevExpress.XtraEditors.LabelControl()
        Me.txtObs = New System.Windows.Forms.TextBox()
        Me.LabelControl8 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl5 = New DevExpress.XtraEditors.LabelControl()
        Me.txtFecha = New DevExpress.XtraEditors.DateEdit()
        Me.lbCorrelativo = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl7 = New DevExpress.XtraEditors.LabelControl()
        Me.cmbCoddoc = New System.Windows.Forms.ComboBox()
        Me.GroupControl1 = New DevExpress.XtraEditors.GroupControl()
        Me.GridTempVentas = New DevExpress.XtraGrid.GridControl()
        Me.TblTempInvFisicoBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetInventarios = New Ares.DataSetInventarios()
        Me.GridViewDetalle = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.colCODPROD = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDESPROD = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCODMEDIDA = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCONTEO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCOSTO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colTOTALCOSTO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colAJUSTE = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colPRECIO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colTOTALPRECIO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colOBS = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colOBSDOC = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colNOMEMP = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCODDOC = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCORRELATIVO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colFECHA = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colSALDO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl()
        Me.SimpleButton1 = New DevExpress.XtraEditors.SimpleButton()
        Me.gridExport = New DevExpress.XtraGrid.GridControl()
        Me.GridView1 = New DevExpress.XtraGrid.Views.Grid.GridView()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl2.SuspendLayout()
        CType(Me.txtVendedor.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtIdentificador.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtFecha.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtFecha.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl1.SuspendLayout()
        CType(Me.GridTempVentas, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblTempInvFisicoBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetInventarios, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridViewDetalle, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gridExport, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupControl2
        '
        Me.GroupControl2.Controls.Add(Me.txtVendedor)
        Me.GroupControl2.Controls.Add(Me.btnImprimirIdentificador)
        Me.GroupControl2.Controls.Add(Me.btnExportarIdentificador)
        Me.GroupControl2.Controls.Add(Me.lbTotalAjuste)
        Me.GroupControl2.Controls.Add(Me.LabelControl10)
        Me.GroupControl2.Controls.Add(Me.LabelControl6)
        Me.GroupControl2.Controls.Add(Me.txtIdentificador)
        Me.GroupControl2.Controls.Add(Me.LabelControl9)
        Me.GroupControl2.Controls.Add(Me.txtObs)
        Me.GroupControl2.Controls.Add(Me.LabelControl8)
        Me.GroupControl2.Controls.Add(Me.LabelControl5)
        Me.GroupControl2.Controls.Add(Me.txtFecha)
        Me.GroupControl2.Controls.Add(Me.lbCorrelativo)
        Me.GroupControl2.Controls.Add(Me.LabelControl7)
        Me.GroupControl2.Controls.Add(Me.cmbCoddoc)
        Me.GroupControl2.Location = New System.Drawing.Point(20, 36)
        Me.GroupControl2.Name = "GroupControl2"
        Me.GroupControl2.Size = New System.Drawing.Size(1016, 160)
        Me.GroupControl2.TabIndex = 17
        Me.GroupControl2.Text = "Datos el Documento"
        '
        'txtVendedor
        '
        Me.txtVendedor.Location = New System.Drawing.Point(106, 60)
        Me.txtVendedor.Name = "txtVendedor"
        Me.txtVendedor.Properties.Appearance.BackColor = System.Drawing.SystemColors.ControlLightLight
        Me.txtVendedor.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold)
        Me.txtVendedor.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.txtVendedor.Properties.Appearance.Options.UseBackColor = True
        Me.txtVendedor.Properties.Appearance.Options.UseFont = True
        Me.txtVendedor.Properties.Appearance.Options.UseForeColor = True
        Me.txtVendedor.Size = New System.Drawing.Size(306, 26)
        Me.txtVendedor.TabIndex = 22
        '
        'btnImprimirIdentificador
        '
        Me.btnImprimirIdentificador.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnImprimirIdentificador.Image = CType(resources.GetObject("btnImprimirIdentificador.Image"), System.Drawing.Image)
        Me.btnImprimirIdentificador.Location = New System.Drawing.Point(543, 92)
        Me.btnImprimirIdentificador.Name = "btnImprimirIdentificador"
        Me.btnImprimirIdentificador.Size = New System.Drawing.Size(99, 37)
        Me.btnImprimirIdentificador.TabIndex = 21
        Me.btnImprimirIdentificador.Text = "Imprimir"
        '
        'btnExportarIdentificador
        '
        Me.btnExportarIdentificador.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnExportarIdentificador.Image = CType(resources.GetObject("btnExportarIdentificador.Image"), System.Drawing.Image)
        Me.btnExportarIdentificador.Location = New System.Drawing.Point(427, 92)
        Me.btnExportarIdentificador.Name = "btnExportarIdentificador"
        Me.btnExportarIdentificador.Size = New System.Drawing.Size(99, 37)
        Me.btnExportarIdentificador.TabIndex = 16
        Me.btnExportarIdentificador.Text = "Exportar"
        '
        'lbTotalAjuste
        '
        Me.lbTotalAjuste.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbTotalAjuste.Appearance.ForeColor = System.Drawing.Color.Red
        Me.lbTotalAjuste.Location = New System.Drawing.Point(840, 34)
        Me.lbTotalAjuste.Name = "lbTotalAjuste"
        Me.lbTotalAjuste.Size = New System.Drawing.Size(110, 19)
        Me.lbTotalAjuste.TabIndex = 20
        Me.lbTotalAjuste.Text = "00000000000"
        '
        'LabelControl10
        '
        Me.LabelControl10.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.LabelControl10.Location = New System.Drawing.Point(714, 37)
        Me.LabelControl10.Name = "LabelControl10"
        Me.LabelControl10.Size = New System.Drawing.Size(114, 13)
        Me.LabelControl10.TabIndex = 19
        Me.LabelControl10.Text = "TOTAL COSTO AJUSTE:"
        '
        'LabelControl6
        '
        Me.LabelControl6.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.LabelControl6.Location = New System.Drawing.Point(15, 100)
        Me.LabelControl6.Name = "LabelControl6"
        Me.LabelControl6.Size = New System.Drawing.Size(84, 13)
        Me.LabelControl6.TabIndex = 18
        Me.LabelControl6.Text = "IDENTIFICADOR:"
        '
        'txtIdentificador
        '
        Me.txtIdentificador.Location = New System.Drawing.Point(105, 95)
        Me.txtIdentificador.Name = "txtIdentificador"
        Me.txtIdentificador.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtIdentificador.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold)
        Me.txtIdentificador.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.txtIdentificador.Properties.Appearance.Options.UseBackColor = True
        Me.txtIdentificador.Properties.Appearance.Options.UseFont = True
        Me.txtIdentificador.Properties.Appearance.Options.UseForeColor = True
        Me.txtIdentificador.Size = New System.Drawing.Size(306, 26)
        Me.txtIdentificador.TabIndex = 17
        '
        'LabelControl9
        '
        Me.LabelControl9.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.LabelControl9.Location = New System.Drawing.Point(714, 73)
        Me.LabelControl9.Name = "LabelControl9"
        Me.LabelControl9.Size = New System.Drawing.Size(88, 13)
        Me.LabelControl9.TabIndex = 16
        Me.LabelControl9.Text = "OBSERVACIONES:"
        '
        'txtObs
        '
        Me.txtObs.Location = New System.Drawing.Point(714, 92)
        Me.txtObs.MaxLength = 255
        Me.txtObs.Multiline = True
        Me.txtObs.Name = "txtObs"
        Me.txtObs.Size = New System.Drawing.Size(284, 50)
        Me.txtObs.TabIndex = 15
        '
        'LabelControl8
        '
        Me.LabelControl8.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.LabelControl8.Location = New System.Drawing.Point(15, 65)
        Me.LabelControl8.Name = "LabelControl8"
        Me.LabelControl8.Size = New System.Drawing.Size(85, 13)
        Me.LabelControl8.TabIndex = 13
        Me.LabelControl8.Text = "REALIZADO POR:"
        '
        'LabelControl5
        '
        Me.LabelControl5.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.LabelControl5.Location = New System.Drawing.Point(15, 34)
        Me.LabelControl5.Name = "LabelControl5"
        Me.LabelControl5.Size = New System.Drawing.Size(68, 13)
        Me.LabelControl5.TabIndex = 8
        Me.LabelControl5.Text = "DOCUMENTO:"
        '
        'txtFecha
        '
        Me.txtFecha.EditValue = Nothing
        Me.txtFecha.Location = New System.Drawing.Point(372, 32)
        Me.txtFecha.Name = "txtFecha"
        Me.txtFecha.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.txtFecha.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.txtFecha.Size = New System.Drawing.Size(112, 20)
        Me.txtFecha.TabIndex = 12
        '
        'lbCorrelativo
        '
        Me.lbCorrelativo.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbCorrelativo.Location = New System.Drawing.Point(192, 31)
        Me.lbCorrelativo.Name = "lbCorrelativo"
        Me.lbCorrelativo.Size = New System.Drawing.Size(110, 19)
        Me.lbCorrelativo.TabIndex = 9
        Me.lbCorrelativo.Text = "00000000000"
        '
        'LabelControl7
        '
        Me.LabelControl7.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.LabelControl7.Location = New System.Drawing.Point(331, 34)
        Me.LabelControl7.Name = "LabelControl7"
        Me.LabelControl7.Size = New System.Drawing.Size(37, 13)
        Me.LabelControl7.TabIndex = 11
        Me.LabelControl7.Text = "FECHA:"
        '
        'cmbCoddoc
        '
        Me.cmbCoddoc.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbCoddoc.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbCoddoc.Enabled = False
        Me.cmbCoddoc.FormattingEnabled = True
        Me.cmbCoddoc.Location = New System.Drawing.Point(89, 31)
        Me.cmbCoddoc.Name = "cmbCoddoc"
        Me.cmbCoddoc.Size = New System.Drawing.Size(100, 21)
        Me.cmbCoddoc.TabIndex = 10
        '
        'GroupControl1
        '
        Me.GroupControl1.Controls.Add(Me.GridTempVentas)
        Me.GroupControl1.Location = New System.Drawing.Point(20, 202)
        Me.GroupControl1.Name = "GroupControl1"
        Me.GroupControl1.Size = New System.Drawing.Size(1016, 482)
        Me.GroupControl1.TabIndex = 16
        Me.GroupControl1.Text = "Productos Contados"
        '
        'GridTempVentas
        '
        Me.GridTempVentas.DataSource = Me.TblTempInvFisicoBindingSource
        Me.GridTempVentas.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GridTempVentas.Location = New System.Drawing.Point(2, 20)
        Me.GridTempVentas.MainView = Me.GridViewDetalle
        Me.GridTempVentas.Name = "GridTempVentas"
        Me.GridTempVentas.Size = New System.Drawing.Size(1012, 460)
        Me.GridTempVentas.TabIndex = 0
        Me.GridTempVentas.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridViewDetalle})
        '
        'TblTempInvFisicoBindingSource
        '
        Me.TblTempInvFisicoBindingSource.DataMember = "tblTempInvFisico"
        Me.TblTempInvFisicoBindingSource.DataSource = Me.DataSetInventarios
        '
        'DataSetInventarios
        '
        Me.DataSetInventarios.DataSetName = "DataSetInventarios"
        Me.DataSetInventarios.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'GridViewDetalle
        '
        Me.GridViewDetalle.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.colCODPROD, Me.colDESPROD, Me.colCODMEDIDA, Me.colCONTEO, Me.colCOSTO, Me.colTOTALCOSTO, Me.colAJUSTE, Me.colPRECIO, Me.colTOTALPRECIO, Me.colOBS, Me.colOBSDOC, Me.colNOMEMP, Me.colCODDOC, Me.colCORRELATIVO, Me.colFECHA, Me.colSALDO})
        Me.GridViewDetalle.GridControl = Me.GridTempVentas
        Me.GridViewDetalle.Name = "GridViewDetalle"
        Me.GridViewDetalle.OptionsBehavior.Editable = False
        Me.GridViewDetalle.OptionsView.ShowGroupPanel = False
        '
        'colCODPROD
        '
        Me.colCODPROD.FieldName = "CODPROD"
        Me.colCODPROD.Name = "colCODPROD"
        Me.colCODPROD.Visible = True
        Me.colCODPROD.VisibleIndex = 0
        Me.colCODPROD.Width = 78
        '
        'colDESPROD
        '
        Me.colDESPROD.FieldName = "DESPROD"
        Me.colDESPROD.Name = "colDESPROD"
        Me.colDESPROD.Visible = True
        Me.colDESPROD.VisibleIndex = 1
        Me.colDESPROD.Width = 223
        '
        'colCODMEDIDA
        '
        Me.colCODMEDIDA.FieldName = "CODMEDIDA"
        Me.colCODMEDIDA.Name = "colCODMEDIDA"
        Me.colCODMEDIDA.Visible = True
        Me.colCODMEDIDA.VisibleIndex = 2
        Me.colCODMEDIDA.Width = 97
        '
        'colCONTEO
        '
        Me.colCONTEO.FieldName = "CONTEO"
        Me.colCONTEO.Name = "colCONTEO"
        Me.colCONTEO.Visible = True
        Me.colCONTEO.VisibleIndex = 3
        Me.colCONTEO.Width = 97
        '
        'colCOSTO
        '
        Me.colCOSTO.FieldName = "COSTO"
        Me.colCOSTO.Name = "colCOSTO"
        '
        'colTOTALCOSTO
        '
        Me.colTOTALCOSTO.FieldName = "TOTALCOSTO"
        Me.colTOTALCOSTO.Name = "colTOTALCOSTO"
        Me.colTOTALCOSTO.Visible = True
        Me.colTOTALCOSTO.VisibleIndex = 4
        Me.colTOTALCOSTO.Width = 119
        '
        'colAJUSTE
        '
        Me.colAJUSTE.FieldName = "AJUSTE"
        Me.colAJUSTE.Name = "colAJUSTE"
        Me.colAJUSTE.Visible = True
        Me.colAJUSTE.VisibleIndex = 5
        Me.colAJUSTE.Width = 89
        '
        'colPRECIO
        '
        Me.colPRECIO.FieldName = "PRECIO"
        Me.colPRECIO.Name = "colPRECIO"
        '
        'colTOTALPRECIO
        '
        Me.colTOTALPRECIO.FieldName = "TOTALPRECIO"
        Me.colTOTALPRECIO.Name = "colTOTALPRECIO"
        Me.colTOTALPRECIO.Visible = True
        Me.colTOTALPRECIO.VisibleIndex = 6
        Me.colTOTALPRECIO.Width = 125
        '
        'colOBS
        '
        Me.colOBS.FieldName = "OBS"
        Me.colOBS.Name = "colOBS"
        Me.colOBS.Visible = True
        Me.colOBS.VisibleIndex = 7
        Me.colOBS.Width = 166
        '
        'colOBSDOC
        '
        Me.colOBSDOC.FieldName = "OBSDOC"
        Me.colOBSDOC.Name = "colOBSDOC"
        '
        'colNOMEMP
        '
        Me.colNOMEMP.FieldName = "NOMEMP"
        Me.colNOMEMP.Name = "colNOMEMP"
        '
        'colCODDOC
        '
        Me.colCODDOC.FieldName = "CODDOC"
        Me.colCODDOC.Name = "colCODDOC"
        '
        'colCORRELATIVO
        '
        Me.colCORRELATIVO.FieldName = "CORRELATIVO"
        Me.colCORRELATIVO.Name = "colCORRELATIVO"
        '
        'colFECHA
        '
        Me.colFECHA.FieldName = "FECHA"
        Me.colFECHA.Name = "colFECHA"
        '
        'colSALDO
        '
        Me.colSALDO.FieldName = "SALDO"
        Me.colSALDO.Name = "colSALDO"
        '
        'LabelControl3
        '
        Me.LabelControl3.Appearance.Font = New System.Drawing.Font("Tahoma", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl3.Appearance.ForeColor = System.Drawing.Color.SteelBlue
        Me.LabelControl3.Location = New System.Drawing.Point(22, 8)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(305, 25)
        Me.LabelControl3.TabIndex = 19
        Me.LabelControl3.Text = "EDITAR INVENTARIO FÍSICO"
        '
        'SimpleButton1
        '
        Me.SimpleButton1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.SimpleButton1.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.SimpleButton1.Image = CType(resources.GetObject("SimpleButton1.Image"), System.Drawing.Image)
        Me.SimpleButton1.Location = New System.Drawing.Point(924, 3)
        Me.SimpleButton1.Name = "SimpleButton1"
        Me.SimpleButton1.Size = New System.Drawing.Size(110, 30)
        Me.SimpleButton1.TabIndex = 23
        Me.SimpleButton1.Text = "Cerrar (x)"
        '
        'gridExport
        '
        Me.gridExport.Location = New System.Drawing.Point(31, 217)
        Me.gridExport.MainView = Me.GridView1
        Me.gridExport.Name = "gridExport"
        Me.gridExport.Size = New System.Drawing.Size(996, 200)
        Me.gridExport.TabIndex = 24
        Me.gridExport.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridView1})
        '
        'GridView1
        '
        Me.GridView1.GridControl = Me.gridExport
        Me.GridView1.Name = "GridView1"
        '
        'view_editar_invfisico
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.SimpleButton1)
        Me.Controls.Add(Me.LabelControl3)
        Me.Controls.Add(Me.GroupControl2)
        Me.Controls.Add(Me.GroupControl1)
        Me.Controls.Add(Me.gridExport)
        Me.Name = "view_editar_invfisico"
        Me.Size = New System.Drawing.Size(1049, 696)
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl2.ResumeLayout(False)
        Me.GroupControl2.PerformLayout()
        CType(Me.txtVendedor.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtIdentificador.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtFecha.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtFecha.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        CType(Me.GridTempVentas, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblTempInvFisicoBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetInventarios, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridViewDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gridExport, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents GroupControl2 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents btnImprimirIdentificador As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnExportarIdentificador As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents lbTotalAjuste As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl10 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl6 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtIdentificador As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl9 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtObs As TextBox
    Friend WithEvents LabelControl8 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl5 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtFecha As DevExpress.XtraEditors.DateEdit
    Friend WithEvents lbCorrelativo As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl7 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmbCoddoc As ComboBox
    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtVendedor As DevExpress.XtraEditors.TextEdit
    Friend WithEvents GridTempVentas As DevExpress.XtraGrid.GridControl
    Friend WithEvents GridViewDetalle As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents TblTempInvFisicoBindingSource As BindingSource
    Friend WithEvents DataSetInventarios As DataSetInventarios
    Friend WithEvents colCODPROD As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDESPROD As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCODMEDIDA As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCONTEO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCOSTO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colTOTALCOSTO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colAJUSTE As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colPRECIO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colTOTALPRECIO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colOBS As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colOBSDOC As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colNOMEMP As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCODDOC As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCORRELATIVO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colFECHA As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colSALDO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents SimpleButton1 As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents gridExport As DevExpress.XtraGrid.GridControl
    Friend WithEvents GridView1 As DevExpress.XtraGrid.Views.Grid.GridView
End Class

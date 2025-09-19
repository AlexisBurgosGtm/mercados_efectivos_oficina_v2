<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class view_Embarques_lista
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
        Me.LabelControl11 = New DevExpress.XtraEditors.LabelControl()
        Me.cmbEmbarquesAnio = New System.Windows.Forms.ComboBox()
        Me.switchCompletosFinalizados = New DevExpress.XtraEditors.ToggleSwitch()
        Me.GroupControl2 = New DevExpress.XtraEditors.GroupControl()
        Me.GridEmbarques = New DevExpress.XtraGrid.GridControl()
        Me.GridViewEmbarques = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.colCODEMBARQUE = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDESCRIPCION = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCODREPARTIDOR = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colNOMEMPLEADO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.GridColumn1 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colTOTALVENTA = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.GridView1 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        Me.SimpleButton1 = New DevExpress.XtraEditors.SimpleButton()
        Me.btnAceptarTrue = New DevExpress.XtraEditors.SimpleButton()
        Me.cmbEmbarquesMes = New System.Windows.Forms.ComboBox()
        CType(Me.switchCompletosFinalizados.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl2.SuspendLayout()
        CType(Me.GridEmbarques, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridViewEmbarques, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'LabelControl11
        '
        Me.LabelControl11.Location = New System.Drawing.Point(21, 56)
        Me.LabelControl11.Name = "LabelControl11"
        Me.LabelControl11.Size = New System.Drawing.Size(51, 13)
        Me.LabelControl11.TabIndex = 25
        Me.LabelControl11.Text = "Filtrar por:"
        '
        'cmbEmbarquesAnio
        '
        Me.cmbEmbarquesAnio.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbEmbarquesAnio.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbEmbarquesAnio.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbEmbarquesAnio.FormattingEnabled = True
        Me.cmbEmbarquesAnio.Items.AddRange(New Object() {"2017", "2018", "2019", "2020", "2021", "2022", "2023", "2024", "2025", "2026", "2027", "2028", "2029", "2030", "2031", "2032", "2033", "2034", "2035", "2036", "2037", "2038", "2039", "2040", "2041", "2042", "2043", "2044", "2045", "2046", "2047", "2048", "2049", "2050"})
        Me.cmbEmbarquesAnio.Location = New System.Drawing.Point(215, 54)
        Me.cmbEmbarquesAnio.Name = "cmbEmbarquesAnio"
        Me.cmbEmbarquesAnio.Size = New System.Drawing.Size(91, 21)
        Me.cmbEmbarquesAnio.TabIndex = 24
        '
        'switchCompletosFinalizados
        '
        Me.switchCompletosFinalizados.Location = New System.Drawing.Point(317, 53)
        Me.switchCompletosFinalizados.Name = "switchCompletosFinalizados"
        Me.switchCompletosFinalizados.Properties.OffText = "Pendientes"
        Me.switchCompletosFinalizados.Properties.OnText = "Finalizados"
        Me.switchCompletosFinalizados.Size = New System.Drawing.Size(156, 24)
        Me.switchCompletosFinalizados.TabIndex = 22
        '
        'GroupControl2
        '
        Me.GroupControl2.Controls.Add(Me.GridEmbarques)
        Me.GroupControl2.Location = New System.Drawing.Point(19, 92)
        Me.GroupControl2.Name = "GroupControl2"
        Me.GroupControl2.Size = New System.Drawing.Size(1159, 370)
        Me.GroupControl2.TabIndex = 21
        Me.GroupControl2.Text = "Embarques Disponibles / Doble clic o Enter para Ver Opciones"
        '
        'GridEmbarques
        '
        Me.GridEmbarques.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GridEmbarques.Location = New System.Drawing.Point(2, 21)
        Me.GridEmbarques.MainView = Me.GridViewEmbarques
        Me.GridEmbarques.Name = "GridEmbarques"
        Me.GridEmbarques.Size = New System.Drawing.Size(1155, 347)
        Me.GridEmbarques.TabIndex = 0
        Me.GridEmbarques.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridViewEmbarques, Me.GridView1})
        '
        'GridViewEmbarques
        '
        Me.GridViewEmbarques.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.colCODEMBARQUE, Me.colDESCRIPCION, Me.colCODREPARTIDOR, Me.colNOMEMPLEADO, Me.GridColumn1, Me.colTOTALVENTA})
        Me.GridViewEmbarques.GridControl = Me.GridEmbarques
        Me.GridViewEmbarques.Name = "GridViewEmbarques"
        Me.GridViewEmbarques.OptionsBehavior.Editable = False
        Me.GridViewEmbarques.OptionsView.ShowAutoFilterRow = True
        '
        'colCODEMBARQUE
        '
        Me.colCODEMBARQUE.Caption = "EMBARQUE"
        Me.colCODEMBARQUE.FieldName = "CODEMBARQUE"
        Me.colCODEMBARQUE.Name = "colCODEMBARQUE"
        Me.colCODEMBARQUE.Visible = True
        Me.colCODEMBARQUE.VisibleIndex = 0
        Me.colCODEMBARQUE.Width = 163
        '
        'colDESCRIPCION
        '
        Me.colDESCRIPCION.FieldName = "DESCRIPCION"
        Me.colDESCRIPCION.Name = "colDESCRIPCION"
        Me.colDESCRIPCION.Visible = True
        Me.colDESCRIPCION.VisibleIndex = 1
        Me.colDESCRIPCION.Width = 396
        '
        'colCODREPARTIDOR
        '
        Me.colCODREPARTIDOR.FieldName = "CODREPARTIDOR"
        Me.colCODREPARTIDOR.Name = "colCODREPARTIDOR"
        '
        'colNOMEMPLEADO
        '
        Me.colNOMEMPLEADO.Caption = "REPARTIDOR"
        Me.colNOMEMPLEADO.FieldName = "NOMEMPLEADO"
        Me.colNOMEMPLEADO.Name = "colNOMEMPLEADO"
        Me.colNOMEMPLEADO.Visible = True
        Me.colNOMEMPLEADO.VisibleIndex = 2
        Me.colNOMEMPLEADO.Width = 252
        '
        'GridColumn1
        '
        Me.GridColumn1.FieldName = "FECHA"
        Me.GridColumn1.Name = "GridColumn1"
        Me.GridColumn1.Visible = True
        Me.GridColumn1.VisibleIndex = 3
        Me.GridColumn1.Width = 111
        '
        'colTOTALVENTA
        '
        Me.colTOTALVENTA.Caption = "IMPORTE"
        Me.colTOTALVENTA.FieldName = "TOTALVENTA"
        Me.colTOTALVENTA.Name = "colTOTALVENTA"
        Me.colTOTALVENTA.Visible = True
        Me.colTOTALVENTA.VisibleIndex = 4
        '
        'GridView1
        '
        Me.GridView1.GridControl = Me.GridEmbarques
        Me.GridView1.Name = "GridView1"
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl1.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.LabelControl1.Location = New System.Drawing.Point(21, 18)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(359, 19)
        Me.LabelControl1.TabIndex = 26
        Me.LabelControl1.Text = "Seleccione un Embarque (Doble clic o Enter)"
        '
        'SimpleButton1
        '
        Me.SimpleButton1.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.SimpleButton1.Location = New System.Drawing.Point(1046, 23)
        Me.SimpleButton1.Name = "SimpleButton1"
        Me.SimpleButton1.Size = New System.Drawing.Size(130, 46)
        Me.SimpleButton1.TabIndex = 27
        Me.SimpleButton1.Text = "CANCELAR (X)"
        '
        'btnAceptarTrue
        '
        Me.btnAceptarTrue.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.btnAceptarTrue.Location = New System.Drawing.Point(985, 487)
        Me.btnAceptarTrue.Name = "btnAceptarTrue"
        Me.btnAceptarTrue.Size = New System.Drawing.Size(75, 23)
        Me.btnAceptarTrue.TabIndex = 28
        Me.btnAceptarTrue.TabStop = False
        Me.btnAceptarTrue.Text = "Aceptar True"
        '
        'cmbEmbarquesMes
        '
        Me.cmbEmbarquesMes.FormattingEnabled = True
        Me.cmbEmbarquesMes.Location = New System.Drawing.Point(88, 54)
        Me.cmbEmbarquesMes.Name = "cmbEmbarquesMes"
        Me.cmbEmbarquesMes.Size = New System.Drawing.Size(121, 21)
        Me.cmbEmbarquesMes.TabIndex = 29
        '
        'view_Embarques_lista
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.cmbEmbarquesMes)
        Me.Controls.Add(Me.btnAceptarTrue)
        Me.Controls.Add(Me.SimpleButton1)
        Me.Controls.Add(Me.LabelControl1)
        Me.Controls.Add(Me.LabelControl11)
        Me.Controls.Add(Me.cmbEmbarquesAnio)
        Me.Controls.Add(Me.switchCompletosFinalizados)
        Me.Controls.Add(Me.GroupControl2)
        Me.Name = "view_Embarques_lista"
        Me.Size = New System.Drawing.Size(1198, 479)
        CType(Me.switchCompletosFinalizados.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl2.ResumeLayout(False)
        CType(Me.GridEmbarques, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridViewEmbarques, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents LabelControl11 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cmbEmbarquesAnio As ComboBox
    Friend WithEvents switchCompletosFinalizados As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents GroupControl2 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents GridEmbarques As DevExpress.XtraGrid.GridControl
    Friend WithEvents GridViewEmbarques As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents colCODEMBARQUE As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDESCRIPCION As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCODREPARTIDOR As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colNOMEMPLEADO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents GridColumn1 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colTOTALVENTA As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents GridView1 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents SimpleButton1 As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnAceptarTrue As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents cmbEmbarquesMes As ComboBox
End Class

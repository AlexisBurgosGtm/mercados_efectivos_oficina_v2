<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class viewConfigServer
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(viewConfigServer))
        Dim TileViewItemElement1 As DevExpress.XtraGrid.Views.Tile.TileViewItemElement = New DevExpress.XtraGrid.Views.Tile.TileViewItemElement()
        Dim TileViewItemElement2 As DevExpress.XtraGrid.Views.Tile.TileViewItemElement = New DevExpress.XtraGrid.Views.Tile.TileViewItemElement()
        Dim TileViewItemElement3 As DevExpress.XtraGrid.Views.Tile.TileViewItemElement = New DevExpress.XtraGrid.Views.Tile.TileViewItemElement()
        Dim TileViewItemElement4 As DevExpress.XtraGrid.Views.Tile.TileViewItemElement = New DevExpress.XtraGrid.Views.Tile.TileViewItemElement()
        Me.colSUCURSAL = New DevExpress.XtraGrid.Columns.TileViewColumn()
        Me.colTIPO = New DevExpress.XtraGrid.Columns.TileViewColumn()
        Me.txtDb = New DevExpress.XtraEditors.TextEdit()
        Me.txtUser = New DevExpress.XtraEditors.TextEdit()
        Me.txtPass = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl4 = New DevExpress.XtraEditors.LabelControl()
        Me.btnTest = New DevExpress.XtraEditors.SimpleButton()
        Me.btnSave = New DevExpress.XtraEditors.SimpleButton()
        Me.SimpleButton1 = New DevExpress.XtraEditors.SimpleButton()
        Me.SwitchLocalDb = New DevExpress.XtraEditors.ToggleSwitch()
        Me.LabelControl5 = New DevExpress.XtraEditors.LabelControl()
        Me.btnCrearPath = New DevExpress.XtraEditors.SimpleButton()
        Me.txtServer = New System.Windows.Forms.ComboBox()
        Me.cmbConRemota = New System.Windows.Forms.ComboBox()
        Me.LabelControl6 = New DevExpress.XtraEditors.LabelControl()
        Me.SimpleButton2 = New DevExpress.XtraEditors.SimpleButton()
        Me.GroupControl1 = New DevExpress.XtraEditors.GroupControl()
        Me.GroupControl2 = New DevExpress.XtraEditors.GroupControl()
        Me.GridVpn = New DevExpress.XtraGrid.GridControl()
        Me.TblVpnBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DSVpn = New Ares.DSVpn()
        Me.TileViewVpns = New DevExpress.XtraGrid.Views.Tile.TileView()
        Me.colEMPNIT = New DevExpress.XtraGrid.Columns.TileViewColumn()
        Me.colSERVIDOR = New DevExpress.XtraGrid.Columns.TileViewColumn()
        Me.colDB = New DevExpress.XtraGrid.Columns.TileViewColumn()
        Me.colUSER = New DevExpress.XtraGrid.Columns.TileViewColumn()
        Me.colPASS = New DevExpress.XtraGrid.Columns.TileViewColumn()
        CType(Me.txtDb.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtUser.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtPass.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SwitchLocalDb.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl1.SuspendLayout()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl2.SuspendLayout()
        CType(Me.GridVpn, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TblVpnBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DSVpn, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TileViewVpns, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'colSUCURSAL
        '
        Me.colSUCURSAL.FieldName = "SUCURSAL"
        Me.colSUCURSAL.Name = "colSUCURSAL"
        Me.colSUCURSAL.Visible = True
        Me.colSUCURSAL.VisibleIndex = 0
        '
        'colTIPO
        '
        Me.colTIPO.FieldName = "TIPO"
        Me.colTIPO.Name = "colTIPO"
        Me.colTIPO.Visible = True
        Me.colTIPO.VisibleIndex = 1
        '
        'txtDb
        '
        Me.txtDb.Location = New System.Drawing.Point(102, 134)
        Me.txtDb.Name = "txtDb"
        Me.txtDb.Size = New System.Drawing.Size(188, 20)
        Me.txtDb.TabIndex = 1
        '
        'txtUser
        '
        Me.txtUser.Location = New System.Drawing.Point(102, 171)
        Me.txtUser.Name = "txtUser"
        Me.txtUser.Size = New System.Drawing.Size(188, 20)
        Me.txtUser.TabIndex = 2
        '
        'txtPass
        '
        Me.txtPass.Location = New System.Drawing.Point(102, 208)
        Me.txtPass.Name = "txtPass"
        Me.txtPass.Properties.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtPass.Size = New System.Drawing.Size(188, 20)
        Me.txtPass.TabIndex = 3
        '
        'LabelControl1
        '
        Me.LabelControl1.Location = New System.Drawing.Point(37, 101)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(44, 13)
        Me.LabelControl1.TabIndex = 4
        Me.LabelControl1.Text = "Servidor:"
        '
        'LabelControl2
        '
        Me.LabelControl2.Location = New System.Drawing.Point(37, 137)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(50, 13)
        Me.LabelControl2.TabIndex = 5
        Me.LabelControl2.Text = "Database:"
        '
        'LabelControl3
        '
        Me.LabelControl3.Location = New System.Drawing.Point(37, 174)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(26, 13)
        Me.LabelControl3.TabIndex = 6
        Me.LabelControl3.Text = "User:"
        '
        'LabelControl4
        '
        Me.LabelControl4.Location = New System.Drawing.Point(37, 211)
        Me.LabelControl4.Name = "LabelControl4"
        Me.LabelControl4.Size = New System.Drawing.Size(26, 13)
        Me.LabelControl4.TabIndex = 7
        Me.LabelControl4.Text = "Pass:"
        '
        'btnTest
        '
        Me.btnTest.ImageOptions.Image = CType(resources.GetObject("btnTest.ImageOptions.Image"), System.Drawing.Image)
        Me.btnTest.Location = New System.Drawing.Point(396, 111)
        Me.btnTest.Name = "btnTest"
        Me.btnTest.Size = New System.Drawing.Size(119, 30)
        Me.btnTest.TabIndex = 9
        Me.btnTest.Text = "Probar"
        Me.btnTest.Visible = False
        '
        'btnSave
        '
        Me.btnSave.ImageOptions.Image = Global.Ares.My.Resources.Resources.bt19
        Me.btnSave.Location = New System.Drawing.Point(342, 168)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(135, 60)
        Me.btnSave.TabIndex = 8
        Me.btnSave.Text = "Guardar"
        '
        'SimpleButton1
        '
        Me.SimpleButton1.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.SimpleButton1.Location = New System.Drawing.Point(531, 13)
        Me.SimpleButton1.Name = "SimpleButton1"
        Me.SimpleButton1.Size = New System.Drawing.Size(75, 35)
        Me.SimpleButton1.TabIndex = 10
        Me.SimpleButton1.Text = "Cerrar(x)"
        '
        'SwitchLocalDb
        '
        Me.SwitchLocalDb.Location = New System.Drawing.Point(312, 31)
        Me.SwitchLocalDb.Name = "SwitchLocalDb"
        Me.SwitchLocalDb.Properties.OffText = "NO"
        Me.SwitchLocalDb.Properties.OnText = "SI"
        Me.SwitchLocalDb.Size = New System.Drawing.Size(95, 24)
        Me.SwitchLocalDb.TabIndex = 11
        Me.SwitchLocalDb.Visible = False
        '
        'LabelControl5
        '
        Me.LabelControl5.Location = New System.Drawing.Point(252, 36)
        Me.LabelControl5.Name = "LabelControl5"
        Me.LabelControl5.Size = New System.Drawing.Size(44, 13)
        Me.LabelControl5.TabIndex = 12
        Me.LabelControl5.Text = "Local DB:"
        Me.LabelControl5.Visible = False
        '
        'btnCrearPath
        '
        Me.btnCrearPath.ImageOptions.Image = CType(resources.GetObject("btnCrearPath.ImageOptions.Image"), System.Drawing.Image)
        Me.btnCrearPath.Location = New System.Drawing.Point(396, 162)
        Me.btnCrearPath.Name = "btnCrearPath"
        Me.btnCrearPath.Size = New System.Drawing.Size(119, 33)
        Me.btnCrearPath.TabIndex = 13
        Me.btnCrearPath.Text = "Crear Path"
        Me.btnCrearPath.Visible = False
        '
        'txtServer
        '
        Me.txtServer.FormattingEnabled = True
        Me.txtServer.Items.AddRange(New Object() {"CPU\SQLEXPRESS", "192.168.1.100\SQLEXPRESS", "192.168.0.100\SQLEXPRESS", "192.168.1.200\SQLEXPRESS", ".\SQLEXPRESS", "DATOS PC"})
        Me.txtServer.Location = New System.Drawing.Point(102, 98)
        Me.txtServer.Name = "txtServer"
        Me.txtServer.Size = New System.Drawing.Size(305, 21)
        Me.txtServer.TabIndex = 14
        '
        'cmbConRemota
        '
        Me.cmbConRemota.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbConRemota.FormattingEnabled = True
        Me.cmbConRemota.Items.AddRange(New Object() {"SEDE ZACAPA", "SEDE JUTIAPA", "SEDE IZABAL", "SEDE COBAN", "SEDE PETEN"})
        Me.cmbConRemota.Location = New System.Drawing.Point(364, 111)
        Me.cmbConRemota.Name = "cmbConRemota"
        Me.cmbConRemota.Size = New System.Drawing.Size(124, 24)
        Me.cmbConRemota.TabIndex = 16
        Me.cmbConRemota.Visible = False
        '
        'LabelControl6
        '
        Me.LabelControl6.Location = New System.Drawing.Point(364, 92)
        Me.LabelControl6.Name = "LabelControl6"
        Me.LabelControl6.Size = New System.Drawing.Size(89, 13)
        Me.LabelControl6.TabIndex = 15
        Me.LabelControl6.Text = "Conexión Remota:"
        Me.LabelControl6.Visible = False
        '
        'SimpleButton2
        '
        Me.SimpleButton2.ImageOptions.Image = CType(resources.GetObject("SimpleButton2.ImageOptions.Image"), System.Drawing.Image)
        Me.SimpleButton2.Location = New System.Drawing.Point(364, 141)
        Me.SimpleButton2.Name = "SimpleButton2"
        Me.SimpleButton2.Size = New System.Drawing.Size(111, 32)
        Me.SimpleButton2.TabIndex = 17
        Me.SimpleButton2.Text = "Usar una vez"
        Me.SimpleButton2.Visible = False
        '
        'GroupControl1
        '
        Me.GroupControl1.Controls.Add(Me.LabelControl1)
        Me.GroupControl1.Controls.Add(Me.txtDb)
        Me.GroupControl1.Controls.Add(Me.txtUser)
        Me.GroupControl1.Controls.Add(Me.txtPass)
        Me.GroupControl1.Controls.Add(Me.txtServer)
        Me.GroupControl1.Controls.Add(Me.LabelControl2)
        Me.GroupControl1.Controls.Add(Me.LabelControl3)
        Me.GroupControl1.Controls.Add(Me.LabelControl5)
        Me.GroupControl1.Controls.Add(Me.LabelControl4)
        Me.GroupControl1.Controls.Add(Me.SwitchLocalDb)
        Me.GroupControl1.Controls.Add(Me.btnSave)
        Me.GroupControl1.Location = New System.Drawing.Point(19, 13)
        Me.GroupControl1.Name = "GroupControl1"
        Me.GroupControl1.Size = New System.Drawing.Size(506, 314)
        Me.GroupControl1.TabIndex = 18
        Me.GroupControl1.Text = "Conexión Seleccionada"
        '
        'GroupControl2
        '
        Me.GroupControl2.Controls.Add(Me.GridVpn)
        Me.GroupControl2.Location = New System.Drawing.Point(17, 385)
        Me.GroupControl2.Name = "GroupControl2"
        Me.GroupControl2.Size = New System.Drawing.Size(216, 200)
        Me.GroupControl2.TabIndex = 19
        Me.GroupControl2.Text = "Conexión Remota // Doble clic para conectar una vez"
        Me.GroupControl2.Visible = False
        '
        'GridVpn
        '
        Me.GridVpn.DataSource = Me.TblVpnBindingSource
        Me.GridVpn.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GridVpn.Location = New System.Drawing.Point(2, 22)
        Me.GridVpn.MainView = Me.TileViewVpns
        Me.GridVpn.Name = "GridVpn"
        Me.GridVpn.Size = New System.Drawing.Size(212, 176)
        Me.GridVpn.TabIndex = 0
        Me.GridVpn.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.TileViewVpns})
        '
        'TblVpnBindingSource
        '
        Me.TblVpnBindingSource.DataMember = "tblVpn"
        Me.TblVpnBindingSource.DataSource = Me.DSVpn
        '
        'DSVpn
        '
        Me.DSVpn.DataSetName = "DSVpn"
        Me.DSVpn.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'TileViewVpns
        '
        Me.TileViewVpns.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.colSUCURSAL, Me.colTIPO, Me.colEMPNIT, Me.colSERVIDOR, Me.colDB, Me.colUSER, Me.colPASS})
        Me.TileViewVpns.GridControl = Me.GridVpn
        Me.TileViewVpns.Name = "TileViewVpns"
        Me.TileViewVpns.OptionsTiles.AllowItemHover = True
        Me.TileViewVpns.OptionsTiles.ColumnCount = 1
        Me.TileViewVpns.OptionsTiles.IndentBetweenItems = 5
        Me.TileViewVpns.OptionsTiles.ItemSize = New System.Drawing.Size(250, 100)
        Me.TileViewVpns.OptionsTiles.Orientation = System.Windows.Forms.Orientation.Vertical
        Me.TileViewVpns.OptionsTiles.VerticalContentAlignment = DevExpress.Utils.VertAlignment.Top
        TileViewItemElement1.Column = Me.colSUCURSAL
        TileViewItemElement1.Text = "colSUCURSAL"
        TileViewItemElement1.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.Manual
        TileViewItemElement1.TextLocation = New System.Drawing.Point(0, 20)
        TileViewItemElement2.Appearance.Normal.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        TileViewItemElement2.Appearance.Normal.Options.UseFont = True
        TileViewItemElement2.Text = "Sucursal:"
        TileViewItemElement2.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.Manual
        TileViewItemElement3.Appearance.Normal.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        TileViewItemElement3.Appearance.Normal.Options.UseFont = True
        TileViewItemElement3.Text = "Tipo:"
        TileViewItemElement3.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.Manual
        TileViewItemElement3.TextLocation = New System.Drawing.Point(0, 40)
        TileViewItemElement4.Column = Me.colTIPO
        TileViewItemElement4.Text = "colTIPO"
        TileViewItemElement4.TextAlignment = DevExpress.XtraEditors.TileItemContentAlignment.Manual
        TileViewItemElement4.TextLocation = New System.Drawing.Point(0, 60)
        Me.TileViewVpns.TileTemplate.Add(TileViewItemElement1)
        Me.TileViewVpns.TileTemplate.Add(TileViewItemElement2)
        Me.TileViewVpns.TileTemplate.Add(TileViewItemElement3)
        Me.TileViewVpns.TileTemplate.Add(TileViewItemElement4)
        '
        'colEMPNIT
        '
        Me.colEMPNIT.FieldName = "EMPNIT"
        Me.colEMPNIT.Name = "colEMPNIT"
        Me.colEMPNIT.Visible = True
        Me.colEMPNIT.VisibleIndex = 2
        '
        'colSERVIDOR
        '
        Me.colSERVIDOR.FieldName = "SERVIDOR"
        Me.colSERVIDOR.Name = "colSERVIDOR"
        Me.colSERVIDOR.Visible = True
        Me.colSERVIDOR.VisibleIndex = 3
        '
        'colDB
        '
        Me.colDB.FieldName = "DB"
        Me.colDB.Name = "colDB"
        Me.colDB.Visible = True
        Me.colDB.VisibleIndex = 4
        '
        'colUSER
        '
        Me.colUSER.FieldName = "USER"
        Me.colUSER.Name = "colUSER"
        Me.colUSER.Visible = True
        Me.colUSER.VisibleIndex = 5
        '
        'colPASS
        '
        Me.colPASS.FieldName = "PASS"
        Me.colPASS.Name = "colPASS"
        Me.colPASS.Visible = True
        Me.colPASS.VisibleIndex = 6
        '
        'viewConfigServer
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.GroupControl2)
        Me.Controls.Add(Me.GroupControl1)
        Me.Controls.Add(Me.SimpleButton2)
        Me.Controls.Add(Me.cmbConRemota)
        Me.Controls.Add(Me.LabelControl6)
        Me.Controls.Add(Me.btnCrearPath)
        Me.Controls.Add(Me.SimpleButton1)
        Me.Controls.Add(Me.btnTest)
        Me.Name = "viewConfigServer"
        Me.Size = New System.Drawing.Size(625, 355)
        CType(Me.txtDb.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtUser.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtPass.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SwitchLocalDb.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        Me.GroupControl1.PerformLayout()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl2.ResumeLayout(False)
        CType(Me.GridVpn, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TblVpnBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DSVpn, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TileViewVpns, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents txtDb As DevExpress.XtraEditors.TextEdit
    Friend WithEvents txtUser As DevExpress.XtraEditors.TextEdit
    Friend WithEvents txtPass As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl4 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents btnSave As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnTest As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents SimpleButton1 As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents SwitchLocalDb As DevExpress.XtraEditors.ToggleSwitch
    Friend WithEvents LabelControl5 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents btnCrearPath As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents txtServer As ComboBox
    Friend WithEvents cmbConRemota As ComboBox
    Friend WithEvents LabelControl6 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents SimpleButton2 As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents GroupControl2 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents GridVpn As DevExpress.XtraGrid.GridControl
    Friend WithEvents TblVpnBindingSource As BindingSource
    Friend WithEvents DSVpn As DSVpn
    Friend WithEvents TileViewVpns As DevExpress.XtraGrid.Views.Tile.TileView
    Friend WithEvents colSUCURSAL As DevExpress.XtraGrid.Columns.TileViewColumn
    Friend WithEvents colTIPO As DevExpress.XtraGrid.Columns.TileViewColumn
    Friend WithEvents colEMPNIT As DevExpress.XtraGrid.Columns.TileViewColumn
    Friend WithEvents colSERVIDOR As DevExpress.XtraGrid.Columns.TileViewColumn
    Friend WithEvents colDB As DevExpress.XtraGrid.Columns.TileViewColumn
    Friend WithEvents colUSER As DevExpress.XtraGrid.Columns.TileViewColumn
    Friend WithEvents colPASS As DevExpress.XtraGrid.Columns.TileViewColumn
End Class

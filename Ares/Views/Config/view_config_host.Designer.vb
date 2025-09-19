<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class view_config_host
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
        Me.GroupControl1 = New DevExpress.XtraEditors.GroupControl()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        Me.txtHostDb = New DevExpress.XtraEditors.TextEdit()
        Me.txtHostUser = New DevExpress.XtraEditors.TextEdit()
        Me.txtHostPass = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl4 = New DevExpress.XtraEditors.LabelControl()
        Me.btnHostSave = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl5 = New DevExpress.XtraEditors.LabelControl()
        Me.GroupControl2 = New DevExpress.XtraEditors.GroupControl()
        Me.LabelControl6 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl7 = New DevExpress.XtraEditors.LabelControl()
        Me.txtBiDb = New DevExpress.XtraEditors.TextEdit()
        Me.txtBiUser = New DevExpress.XtraEditors.TextEdit()
        Me.txtBiPass = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl8 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl9 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl10 = New DevExpress.XtraEditors.LabelControl()
        Me.btnBiSave = New DevExpress.XtraEditors.SimpleButton()
        Me.txtHostServer = New DevExpress.XtraEditors.TextEdit()
        Me.txtBiServer = New DevExpress.XtraEditors.TextEdit()
        Me.txtHostToken = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl11 = New DevExpress.XtraEditors.LabelControl()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl1.SuspendLayout()
        CType(Me.txtHostDb.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtHostUser.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtHostPass.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl2.SuspendLayout()
        CType(Me.txtBiDb.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtBiUser.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtBiPass.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtHostServer.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtBiServer.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtHostToken.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupControl1
        '
        Me.GroupControl1.Controls.Add(Me.txtHostToken)
        Me.GroupControl1.Controls.Add(Me.LabelControl11)
        Me.GroupControl1.Controls.Add(Me.txtHostServer)
        Me.GroupControl1.Controls.Add(Me.LabelControl5)
        Me.GroupControl1.Controls.Add(Me.LabelControl1)
        Me.GroupControl1.Controls.Add(Me.txtHostDb)
        Me.GroupControl1.Controls.Add(Me.txtHostUser)
        Me.GroupControl1.Controls.Add(Me.txtHostPass)
        Me.GroupControl1.Controls.Add(Me.LabelControl2)
        Me.GroupControl1.Controls.Add(Me.LabelControl3)
        Me.GroupControl1.Controls.Add(Me.LabelControl4)
        Me.GroupControl1.Controls.Add(Me.btnHostSave)
        Me.GroupControl1.Location = New System.Drawing.Point(32, 32)
        Me.GroupControl1.Name = "GroupControl1"
        Me.GroupControl1.Size = New System.Drawing.Size(548, 266)
        Me.GroupControl1.TabIndex = 19
        Me.GroupControl1.Text = "Conexión Sincronización Datos"
        '
        'LabelControl1
        '
        Me.LabelControl1.Location = New System.Drawing.Point(37, 119)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(44, 13)
        Me.LabelControl1.TabIndex = 4
        Me.LabelControl1.Text = "Servidor:"
        '
        'txtHostDb
        '
        Me.txtHostDb.Location = New System.Drawing.Point(102, 152)
        Me.txtHostDb.Name = "txtHostDb"
        Me.txtHostDb.Size = New System.Drawing.Size(188, 20)
        Me.txtHostDb.TabIndex = 1
        '
        'txtHostUser
        '
        Me.txtHostUser.Location = New System.Drawing.Point(102, 189)
        Me.txtHostUser.Name = "txtHostUser"
        Me.txtHostUser.Size = New System.Drawing.Size(188, 20)
        Me.txtHostUser.TabIndex = 2
        '
        'txtHostPass
        '
        Me.txtHostPass.Location = New System.Drawing.Point(102, 226)
        Me.txtHostPass.Name = "txtHostPass"
        Me.txtHostPass.Properties.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtHostPass.Size = New System.Drawing.Size(188, 20)
        Me.txtHostPass.TabIndex = 3
        '
        'LabelControl2
        '
        Me.LabelControl2.Location = New System.Drawing.Point(37, 155)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(50, 13)
        Me.LabelControl2.TabIndex = 5
        Me.LabelControl2.Text = "Database:"
        '
        'LabelControl3
        '
        Me.LabelControl3.Location = New System.Drawing.Point(37, 192)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(26, 13)
        Me.LabelControl3.TabIndex = 6
        Me.LabelControl3.Text = "User:"
        '
        'LabelControl4
        '
        Me.LabelControl4.Location = New System.Drawing.Point(37, 229)
        Me.LabelControl4.Name = "LabelControl4"
        Me.LabelControl4.Size = New System.Drawing.Size(26, 13)
        Me.LabelControl4.TabIndex = 7
        Me.LabelControl4.Text = "Pass:"
        '
        'btnHostSave
        '
        Me.btnHostSave.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnHostSave.Image = Global.Ares.My.Resources.Resources.bt19
        Me.btnHostSave.Location = New System.Drawing.Point(342, 186)
        Me.btnHostSave.Name = "btnHostSave"
        Me.btnHostSave.Size = New System.Drawing.Size(174, 60)
        Me.btnHostSave.TabIndex = 8
        Me.btnHostSave.Text = "Guardar"
        '
        'LabelControl5
        '
        Me.LabelControl5.Appearance.Font = New System.Drawing.Font("Tahoma", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl5.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.LabelControl5.Location = New System.Drawing.Point(37, 36)
        Me.LabelControl5.Name = "LabelControl5"
        Me.LabelControl5.Size = New System.Drawing.Size(391, 25)
        Me.LabelControl5.TabIndex = 15
        Me.LabelControl5.Text = "Hosting para Sincronización de Datos"
        '
        'GroupControl2
        '
        Me.GroupControl2.Controls.Add(Me.txtBiServer)
        Me.GroupControl2.Controls.Add(Me.LabelControl6)
        Me.GroupControl2.Controls.Add(Me.LabelControl7)
        Me.GroupControl2.Controls.Add(Me.txtBiDb)
        Me.GroupControl2.Controls.Add(Me.txtBiUser)
        Me.GroupControl2.Controls.Add(Me.txtBiPass)
        Me.GroupControl2.Controls.Add(Me.LabelControl8)
        Me.GroupControl2.Controls.Add(Me.LabelControl9)
        Me.GroupControl2.Controls.Add(Me.LabelControl10)
        Me.GroupControl2.Controls.Add(Me.btnBiSave)
        Me.GroupControl2.Location = New System.Drawing.Point(32, 327)
        Me.GroupControl2.Name = "GroupControl2"
        Me.GroupControl2.Size = New System.Drawing.Size(548, 260)
        Me.GroupControl2.TabIndex = 20
        Me.GroupControl2.Text = "Conexión Sincronización de Business Intelligence"
        '
        'LabelControl6
        '
        Me.LabelControl6.Appearance.Font = New System.Drawing.Font("Tahoma", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl6.Appearance.ForeColor = System.Drawing.Color.RoyalBlue
        Me.LabelControl6.Location = New System.Drawing.Point(37, 41)
        Me.LabelControl6.Name = "LabelControl6"
        Me.LabelControl6.Size = New System.Drawing.Size(361, 25)
        Me.LabelControl6.TabIndex = 15
        Me.LabelControl6.Text = "Hosting para Business Intelligence"
        '
        'LabelControl7
        '
        Me.LabelControl7.Location = New System.Drawing.Point(37, 99)
        Me.LabelControl7.Name = "LabelControl7"
        Me.LabelControl7.Size = New System.Drawing.Size(44, 13)
        Me.LabelControl7.TabIndex = 4
        Me.LabelControl7.Text = "Servidor:"
        '
        'txtBiDb
        '
        Me.txtBiDb.Location = New System.Drawing.Point(102, 132)
        Me.txtBiDb.Name = "txtBiDb"
        Me.txtBiDb.Size = New System.Drawing.Size(188, 20)
        Me.txtBiDb.TabIndex = 1
        '
        'txtBiUser
        '
        Me.txtBiUser.Location = New System.Drawing.Point(102, 169)
        Me.txtBiUser.Name = "txtBiUser"
        Me.txtBiUser.Size = New System.Drawing.Size(188, 20)
        Me.txtBiUser.TabIndex = 2
        '
        'txtBiPass
        '
        Me.txtBiPass.Location = New System.Drawing.Point(102, 206)
        Me.txtBiPass.Name = "txtBiPass"
        Me.txtBiPass.Properties.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtBiPass.Size = New System.Drawing.Size(188, 20)
        Me.txtBiPass.TabIndex = 3
        '
        'LabelControl8
        '
        Me.LabelControl8.Location = New System.Drawing.Point(37, 135)
        Me.LabelControl8.Name = "LabelControl8"
        Me.LabelControl8.Size = New System.Drawing.Size(50, 13)
        Me.LabelControl8.TabIndex = 5
        Me.LabelControl8.Text = "Database:"
        '
        'LabelControl9
        '
        Me.LabelControl9.Location = New System.Drawing.Point(37, 172)
        Me.LabelControl9.Name = "LabelControl9"
        Me.LabelControl9.Size = New System.Drawing.Size(26, 13)
        Me.LabelControl9.TabIndex = 6
        Me.LabelControl9.Text = "User:"
        '
        'LabelControl10
        '
        Me.LabelControl10.Location = New System.Drawing.Point(37, 209)
        Me.LabelControl10.Name = "LabelControl10"
        Me.LabelControl10.Size = New System.Drawing.Size(26, 13)
        Me.LabelControl10.TabIndex = 7
        Me.LabelControl10.Text = "Pass:"
        '
        'btnBiSave
        '
        Me.btnBiSave.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBiSave.Image = Global.Ares.My.Resources.Resources.bt19
        Me.btnBiSave.Location = New System.Drawing.Point(342, 166)
        Me.btnBiSave.Name = "btnBiSave"
        Me.btnBiSave.Size = New System.Drawing.Size(174, 60)
        Me.btnBiSave.TabIndex = 8
        Me.btnBiSave.Text = "Guardar"
        '
        'txtHostServer
        '
        Me.txtHostServer.Location = New System.Drawing.Point(102, 116)
        Me.txtHostServer.Name = "txtHostServer"
        Me.txtHostServer.Size = New System.Drawing.Size(296, 20)
        Me.txtHostServer.TabIndex = 16
        '
        'txtBiServer
        '
        Me.txtBiServer.Location = New System.Drawing.Point(102, 96)
        Me.txtBiServer.Name = "txtBiServer"
        Me.txtBiServer.Size = New System.Drawing.Size(296, 20)
        Me.txtBiServer.TabIndex = 17
        '
        'txtHostToken
        '
        Me.txtHostToken.Location = New System.Drawing.Point(102, 83)
        Me.txtHostToken.Name = "txtHostToken"
        Me.txtHostToken.Size = New System.Drawing.Size(296, 20)
        Me.txtHostToken.TabIndex = 18
        '
        'LabelControl11
        '
        Me.LabelControl11.Location = New System.Drawing.Point(37, 86)
        Me.LabelControl11.Name = "LabelControl11"
        Me.LabelControl11.Size = New System.Drawing.Size(33, 13)
        Me.LabelControl11.TabIndex = 17
        Me.LabelControl11.Text = "Token:"
        '
        'view_config_host
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.GroupControl2)
        Me.Controls.Add(Me.GroupControl1)
        Me.Name = "view_config_host"
        Me.Size = New System.Drawing.Size(782, 602)
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        Me.GroupControl1.PerformLayout()
        CType(Me.txtHostDb.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtHostUser.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtHostPass.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl2.ResumeLayout(False)
        Me.GroupControl2.PerformLayout()
        CType(Me.txtBiDb.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtBiUser.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtBiPass.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtHostServer.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtBiServer.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtHostToken.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents LabelControl5 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtHostDb As DevExpress.XtraEditors.TextEdit
    Friend WithEvents txtHostUser As DevExpress.XtraEditors.TextEdit
    Friend WithEvents txtHostPass As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl4 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents btnHostSave As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents GroupControl2 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents LabelControl6 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl7 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txtBiDb As DevExpress.XtraEditors.TextEdit
    Friend WithEvents txtBiUser As DevExpress.XtraEditors.TextEdit
    Friend WithEvents txtBiPass As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl8 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl9 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl10 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents btnBiSave As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents txtHostServer As DevExpress.XtraEditors.TextEdit
    Friend WithEvents txtBiServer As DevExpress.XtraEditors.TextEdit
    Friend WithEvents txtHostToken As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl11 As DevExpress.XtraEditors.LabelControl
End Class

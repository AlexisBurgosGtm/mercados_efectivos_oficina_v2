Imports Microsoft.Win32
Imports Security.Seguridad

Public Class viewConfigServer
    Private Sub viewConfigServer_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Call LeerDatosServer()
        'Call CargarGridVpn()
    End Sub

    Dim sc As New Security.Seguridad("razors1805")

    Private Sub LeerDatosServer()


        Try
            Dim localdb = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\POS\OnnePOS\Server", "LocalDb", Nothing).ToString
            Dim server = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\POS\OnnePOS\Server", "server", Nothing).ToString
            Dim db = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\POS\OnnePOS\Server", "db", Nothing).ToString
            Dim user = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\POS\OnnePOS\Server", "user", Nothing).ToString
            Dim pass = sc.DecryptData(My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\POS\OnnePOS\Server", "pass", Nothing).ToString)

            Me.txtServer.Text = server
            Me.txtDb.Text = db
            Me.txtUser.Text = user
            Me.txtPass.Text = pass

            If localdb = "SI" Then
                Me.SwitchLocalDb.IsOn = True
                strSqlConectionString = "Server=(localdb)\v11.0;Integrated Security=true;attachDbFileName=" + Application.StartupPath + "\SYNC\ARES.mdf;MultipleActiveResultSets=True"
            Else
                Me.SwitchLocalDb.IsOn = False
                strSqlConectionString = "Data Source=" & server & ";Initial Catalog=" & db & ";User ID=" & user & ";Password=" & pass & ";MultipleActiveResultSets=True"
            End If


        Catch ex As Exception
            If MsgBox("¿Desea crear la conexión al servidor?", MsgBoxStyle.OkCancel) = MsgBoxResult.Ok Then
                If fcnCreateConnection() = True Then
                    MsgBox("Path creada exitosamente, por favor, cierre y vuelva a abrir el sistema")
                Else
                    MsgBox("No se pudo crear el path")
                End If
            Else
                Me.txtServer.Text = ""
                Me.txtDb.Text = ""
                Me.txtUser.Text = ""
                Me.txtPass.Text = ""
            End If

        End Try

    End Sub

    Private Function fcnCreateConnection() As Boolean
        Dim result As Boolean

        Try
            Dim server = "Software\POS\OnnePOS\Server"
            Dim cliente = "Software\POS\OnnePOS\Client"

            Registry.CurrentUser.CreateSubKey(server)
            Registry.CurrentUser.CreateSubKey(cliente)

            Dim keyS As RegistryKey = Registry.CurrentUser.OpenSubKey(server, True) ' True indica que se abre para escritura
            keyS.SetValue("server", ".\SQLEXPRESS", RegistryValueKind.String)
            keyS.SetValue("LocalDb", "NO", RegistryValueKind.String)
            keyS.SetValue("db", "ONNE", RegistryValueKind.String)
            keyS.SetValue("user", "iEx", RegistryValueKind.String)
            keyS.SetValue("pass", "P5IzDpvfgus=", RegistryValueKind.String)
            keyS.Close()

            Dim keyC As RegistryKey = Registry.CurrentUser.OpenSubKey(cliente, True) ' True indica que se abre para escritura

            keyC.SetValue("modopos", "NO", RegistryValueKind.String)
            keyC.SetValue("hora", "SI", RegistryValueKind.String)
            keyC.SetValue("recordatorios", "NO", RegistryValueKind.String)
            keyC.SetValue("urlfront", "C:\\CommunityMarket\\web\\index.html", RegistryValueKind.String)
            keyC.Close()

            result = True

        Catch ex As Exception
            result = False
        End Try

        Return result
    End Function

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            Dim KeyPath As String = "Software\POS\OnnePOS\Server"

            Dim server As String = "server"
            Dim db As String = "db"
            Dim user As String = "user"
            Dim pass As String = "pass"

            Dim dblocal As String
            If Me.txtServer.Text = "DATOS PC" Then
                'If Me.SwitchLocalDb.IsOn = True Then
                dblocal = "SI"
            Else
                dblocal = "NO"
            End If


            Registry.CurrentUser.CreateSubKey(KeyPath)

            Dim key As RegistryKey = Registry.CurrentUser.OpenSubKey(KeyPath, True) ' True indica que se abre para escritura

            key.SetValue("LocalDb", dblocal, RegistryValueKind.String)

            key.SetValue(server, Me.txtServer.Text, RegistryValueKind.String)
            key.SetValue(db, Me.txtDb.Text, RegistryValueKind.String)
            key.SetValue(user, Me.txtUser.Text, RegistryValueKind.String)
            key.SetValue(pass, sc.EncryptData(Me.txtPass.Text), RegistryValueKind.String)

            If dblocal = "SI" Then
                strSqlConectionString = "Server=(localdb)\v11.0;Integrated Security=true;attachDbFileName=" + Application.StartupPath + "\SYNC\ARES.mdf;MultipleActiveResultSets=True"
            Else
                strSqlConectionString = "Data Source=" & Me.txtServer.Text & ";Initial Catalog=" & Me.txtDb.Text & ";User ID=" & Me.txtUser.Text & ";Password=" & Me.txtPass.Text & ";MultipleActiveResultSets=True"
            End If

            MessageBox.Show("Datos Actualizados Exitosamente")

        Catch ex As Exception
            MessageBox.Show("No se pudo actualizar los datos del servidor" & ex.ToString)
        End Try

    End Sub

    Private Sub btnTest_Click(sender As Object, e As EventArgs) Handles btnTest.Click

        Dim str As String

        If Me.txtServer.Text = "DATOS PC" Then 'SI ESTA COMO LOCALDB
            str = "Server=(localdb)\v11.0;Integrated Security=true;attachDbFileName=" + Application.StartupPath + "\SYNC\ARES.mdf;MultipleActiveResultSets=True"
        Else 'SI ES ALGUN SERVER
            Dim server = Me.txtServer.Text
            Dim db = Me.txtDb.Text
            Dim user = Me.txtUser.Text
            Dim pass = Me.txtPass.Text

            str = "Data Source=" & server & ";Initial Catalog=" & db & ";User ID=" & user & ";Password=" & pass & ";MultipleActiveResultSets=True"
        End If



        Using cn As New SqlClient.SqlConnection(str)
            Try
                cn.Open()
                cn.Close()
                MsgBox("Conexión realizada con éxito")
            Catch ex As Exception
                MsgBox("La conexión falló. Error: " & ex.ToString)
            End Try
        End Using



    End Sub



    Private Sub BloquearControles(ByVal sino As Boolean)
        Me.txtServer.Enabled = sino
        Me.txtDb.Enabled = sino
        Me.txtUser.Enabled = sino
        Me.txtPass.Enabled = sino
        Me.btnTest.Enabled = sino
    End Sub

    Private Sub btnCrearPath_Click(sender As Object, e As EventArgs) Handles btnCrearPath.Click
        If fcnCreateConnection() = True Then
            MsgBox("Path creada exitosamente, por favor, cierre y vuelva a abrir el sistema")
        Else
            MsgBox("No se pudo crear el path")
        End If
    End Sub

    Private Sub SimpleButton1_Click(sender As Object, e As EventArgs) Handles SimpleButton1.Click
        Try
            Form1.iniciarRutinasConConexion()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub txtServer_SelectedIndexChanged(sender As Object, e As EventArgs) Handles txtServer.SelectedIndexChanged

    End Sub

    Private Sub cmbConRemota_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbConRemota.SelectedIndexChanged
        Try
            Select Case Me.cmbConRemota.Text
                Case "SEDE ZACAPA"
                    Me.txtServer.Text = "172.25.0.100\SQLEXPRESS"
                    Me.txtDb.Text = "ONNE"
                    Me.txtUser.Text = "iEx"
                    Me.txtPass.Text = "iEx"
                Case "SEDE JUTIAPA"
                    Me.txtServer.Text = "172.25.0.102\SQLEXPRESS"
                    Me.txtDb.Text = "ONNE"
                    Me.txtUser.Text = "iEx"
                    Me.txtPass.Text = "iEx"
                Case "SEDE IZABAL"
                    Me.txtServer.Text = "172.25.0.101\SQLEXPRESS"
                    Me.txtDb.Text = "ONNE"
                    Me.txtUser.Text = "iEx"
                    Me.txtPass.Text = "iEx"
                Case "SEDE COBAN"
                    Me.txtServer.Text = "172.25.0.103\SQLEXPRESS"
                    Me.txtDb.Text = "ONNE"
                    Me.txtUser.Text = "iEx"
                    Me.txtPass.Text = "iEx"
                Case "SEDE PETEN"
                    Me.txtServer.Text = "172.25.0.104\SQLEXPRESS"
                    Me.txtDb.Text = "ONNE"
                    Me.txtUser.Text = "iEx"
                    Me.txtPass.Text = "iEx"
            End Select
        Catch ex As Exception

        End Try
    End Sub

    Private Sub SimpleButton2_Click(sender As Object, e As EventArgs) Handles SimpleButton2.Click

        If Me.cmbConRemota.Text <> "" Then

        Else
            MsgBox("Seleccione una sede para iniciar una conexión remota de un solo uso")
            Me.cmbConRemota.select()
            Exit Sub
        End If
        Try


            strSqlConectionString = "Data Source=" & Me.txtServer.Text & ";Initial Catalog=" & Me.txtDb.Text & ";User ID=" & Me.txtUser.Text & ";Password=" & Me.txtPass.Text & ";MultipleActiveResultSets=True"

            MessageBox.Show("Se iniciará el sistema con una conexión remota de un uso, es decir, el sistema se conectará a la conexión guardada previamente al reiniciarse")
            Me.SimpleButton1.PerformClick()

        Catch ex As Exception
            MessageBox.Show("No se pudo actualizar los datos del servidor" & ex.ToString)
        End Try

    End Sub



    Private Sub TileViewVpns_ItemDoubleClick(sender As Object, e As DevExpress.XtraGrid.Views.Tile.TileViewItemClickEventArgs) Handles TileViewVpns.ItemDoubleClick
        Try

            strSqlConectionString = "Data Source=" & Me.txtServer.Text & ";Initial Catalog=" & Me.txtDb.Text & ";User ID=" & Me.txtUser.Text & ";Password=" & Me.txtPass.Text & ";MultipleActiveResultSets=True"

            MessageBox.Show("Se iniciará el sistema con una conexión remota de un uso, es decir, el sistema se conectará a la conexión guardada previamente al reiniciarse")
            Me.SimpleButton1.PerformClick()


        Catch ex As Exception

        End Try


    End Sub

    Dim drwvpn As DataRow
    Private Sub TileViewVpns_focusedRowChanged(sender As Object, e As DevExpress.XtraGrid.Views.Base.focusedRowChangedEventArgs) Handles TileViewVpns.focusedRowChanged
        drwvpn = Nothing
        Try

            drwvpn = Me.TileViewVpns.GetfocusedDataRow

            Me.txtServer.Text = drwvpn.Item(3).ToString
            Me.txtDb.Text = drwvpn.Item(4).ToString
            Me.txtUser.Text = drwvpn.Item(5).ToString
            Me.txtPass.Text = drwvpn.Item(6).ToString

        Catch ex As Exception

        End Try
    End Sub

    Private Sub CargarGridVpn()
        Dim objVpns As New classVpn

        Me.GridVpn.DataSource = Nothing
        Me.GridVpn.DataSource = objVpns.getTblVpn

    End Sub

    Private Sub TileViewVpns_Click(sender As Object, e As EventArgs) Handles TileViewVpns.Click
        drwvpn = Nothing
        Try

            drwvpn = Me.TileViewVpns.GetfocusedDataRow

            Me.txtServer.Text = drwvpn.Item(3).ToString
            Me.txtDb.Text = drwvpn.Item(4).ToString
            Me.txtUser.Text = drwvpn.Item(5).ToString
            Me.txtPass.Text = drwvpn.Item(6).ToString

        Catch ex As Exception

        End Try
    End Sub
End Class

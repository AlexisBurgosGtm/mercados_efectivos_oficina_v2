Public Class view_token

    Private Sub view_token_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Call CargarDatosToken()

    End Sub

    Dim objToken As New classToken

    Private Sub CargarDatosToken()

        objToken.getDataToken()

        Me.txtTokenToken.Text = objToken.token
        Me.txtTokenHost.Text = objToken.host
        Me.txtTokenDb.Text = objToken.db
        Me.txtTokenUser.Text = objToken.user
        Me.txtTokenPass.Text = objToken.pass
        Me.txtTokenIntervalo.Text = objToken.intervalo.ToString


        objToken.getDataTokenBi()

        Me.txtBiHost.Text = objToken.Bihost
        Me.txtBiDb.Text = objToken.Bidb
        Me.txtBiUser.Text = objToken.Biuser
        Me.txtBiPass.Text = objToken.Bipass


    End Sub

    Private Sub btnTokenGuardar_Click(sender As Object, e As EventArgs) Handles btnTokenGuardar.Click

        If Me.txtTokenToken.Text <> "" Then
        Else
            Me.txtTokenToken.Text = "SN"
        End If

        If Me.txtTokenHost.Text <> "" Then
        Else
            Me.txtTokenHost.Text = "SN"
        End If

        If Me.txtTokenDb.Text <> "" Then
        Else
            Me.txtTokenDb.Text = "SN"
        End If

        If Me.txtTokenUser.Text <> "" Then
        Else
            Me.txtTokenUser.Text = "SN"
        End If

        If Me.txtTokenPass.Text <> "" Then
        Else
            Me.txtTokenPass.Text = "SN"
        End If

        If Me.txtTokenIntervalo.Text <> "" Then
        Else
            Me.txtTokenIntervalo.Text = "0"
        End If

        If objToken.update_dataToken(Me.txtTokenToken.Text, Me.txtTokenHost.Text, Me.txtTokenDb.Text, Me.txtTokenUser.Text, Me.txtTokenPass.Text, Integer.Parse(Me.txtTokenIntervalo.Text)) = True Then
            MsgBox("Token actualizado con éxito")
            If getToken() = True Then

            End If


        End If



    End Sub

    Private Sub SimpleButton2_Click(sender As Object, e As EventArgs) Handles SimpleButton2.Click

        MsgBox("No hacer más de una sola vez")

        If get_clave_verificaciones() = True Then
            If getConfirmacion("¿Está seguro que desea crear la tabla TOKEN?") = True Then

                If objToken.create_dataToken() = True Then

                Else

                End If

                MsgBox("Tabla creada con éxito")

            End If

        End If


    End Sub


    Private Sub btnTestHost_Click(sender As Object, e As EventArgs) Handles btnTestHost.Click
        Dim server = Me.txtTokenHost.Text
        Dim db = Me.txtTokenDb.Text
        Dim user = Me.txtTokenUser.Text
        Dim pass = Me.txtTokenPass.Text

        Dim str As String = "Data Source=" & server & ";Initial Catalog=" & db & ";User ID=" & user & ";Password=" & pass & ";MultipleActiveResultSets=True"
        Using cn As New SqlClient.SqlConnection(str)
            Try
                cn.Open()
                cn.Close()
                MsgBox("Conexión al HOSTING realizada con éxito")
            Catch ex As Exception
                MsgBox("La conexión falló. Error: " & ex.ToString)
            End Try
        End Using
    End Sub

    Private Sub btnBiGuardar_Click(sender As Object, e As EventArgs) Handles btnBiGuardar.Click

        If objToken.update_dataToken_bi("BI", Me.txtBiHost.Text, Me.txtBiDb.Text, Me.txtBiUser.Text, Me.txtBiPass.Text, 999999) = True Then
            MsgBox("TokenBi actualizado con éxito")
            If getToken() = True Then

            End If
        End If

    End Sub

    Private Sub btnBiCrear_Click(sender As Object, e As EventArgs) Handles btnBiCrear.Click

        MsgBox("No hacer más de una sola vez")


        If get_clave_verificaciones() = True Then
            If getConfirmacion("¿Está seguro que desea crear la tabla TOKEN BI?") = True Then

                objToken.create_dataToken_bi()

                MsgBox("Tabla BI token creada con éxito")

            End If
        End If

    End Sub

    Private Sub btnBiTest_Click(sender As Object, e As EventArgs) Handles btnBiTest.Click
        Dim server = Me.txtBiHost.Text
        Dim db = Me.txtBiDb.Text
        Dim user = Me.txtBiUser.Text
        Dim pass = Me.txtBiPass.Text

        Dim str As String = "Data Source=" & server & ";Initial Catalog=" & db & ";User ID=" & user & ";Password=" & pass & ";MultipleActiveResultSets=True"
        Using cnbi As New SqlClient.SqlConnection(str)
            Try
                cnbi.Open()
                cnbi.Close()
                MsgBox("Conexión al HOSTING realizada con éxito")
            Catch ex As Exception
                MsgBox("La conexión falló. Error: " & ex.ToString)
            End Try
        End Using
    End Sub
End Class

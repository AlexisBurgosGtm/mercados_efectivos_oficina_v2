Public Class viewVerificarNit
    Private Sub btnVerificar_Click(sender As Object, e As EventArgs) Handles btnVerificar.Click
        Dim fel As New classFEL

        If Me.txtNit.Text <> "" Then
        Else
            MsgBox("Debe escribir el número de NIT para buscar")
            Me.txtNit.select()
            Exit Sub

        End If

        If fel.getDataNIT(Me.txtNit.Text) = True Then

            Me.txtNombre.Text = GlobalSelectedNomCliente
            Me.txtDireccion.Text = GlobalSelectedDirCliente
            Me.txtTipo.Text = GlobalSelectedTipoNit

        Else
            MsgBox("No se pudo corroborar este nit")
        End If




    End Sub

    Private Sub viewVerificarNit_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.txtNit.Select()

    End Sub
End Class

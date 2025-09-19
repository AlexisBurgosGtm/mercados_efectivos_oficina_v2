Public Class viewCargaDatos




    Dim objCargaDatos As New classCargaDatos

    Private Sub viewCargaDatos_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Call CargarTempPrecios()

    End Sub


    Private Sub CargarTempPrecios()

        Me.GridPrecios.DataSource = Nothing
        Me.GridPrecios.DataSource = objCargaDatos.getTblPreciosCargados()

    End Sub

    Private Sub btnActualizarPrecios_Click(sender As Object, e As EventArgs) Handles btnActualizarPrecios.Click
        If Confirmacion("¿Está seguro que desea Cargar los precios Cargados?", Me.ParentForm) = True Then

            Call getLoader()

            If objCargaDatos.Select_Actualizacion_Precios() = True Then

                Call closeLoader()

                If objCargaDatos.delete_carga_precios() = True Then
                End If

                Call CargarTempPrecios()

            Else

                Call closeLoader()

            End If


        End If
    End Sub
End Class

Public Class rptInventarioMarcaRevision
    Private Sub rptInventarioMarcaRevision_BeforePrint(sender As Object, e As Printing.PrintEventArgs) Handles MyBase.BeforePrint
        Try

            Me.lbMarca.Text = SelectedDescripcion
        Catch ex As Exception

        End Try

        Try
            Me.imgLogo.ImageUrl = PathLogo
        Catch ex As Exception

        End Try
    End Sub

    Private Sub rptInventarioMarcaRevision_AfterPrint(sender As Object, e As EventArgs) Handles MyBase.AfterPrint
        Try
            Me.lbMarca.Text = SelectedDescripcion
        Catch ex As Exception

        End Try
        Try
            Me.imgLogo.ImageUrl = PathLogo
        Catch ex As Exception

        End Try

    End Sub
End Class
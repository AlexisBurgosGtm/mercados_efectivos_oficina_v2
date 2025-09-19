Public Class XtraReportCompra
    Private Sub XtraReportCompra_AfterPrint(sender As Object, e As EventArgs) Handles MyBase.AfterPrint
        Try
            Me.imgLogo.ImageUrl = PathLogo 'LogoEmpresa
        Catch ex As Exception

        End Try
    End Sub

    Private Sub XtraReportCompra_BeforePrint(sender As Object, e As Printing.PrintEventArgs) Handles MyBase.BeforePrint
        Try
            Me.imgLogo.ImageUrl = PathLogo
        Catch ex As Exception

        End Try
    End Sub
End Class
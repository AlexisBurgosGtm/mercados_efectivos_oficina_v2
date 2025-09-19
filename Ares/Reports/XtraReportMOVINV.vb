Public Class XtraReportMOVINV
    Private Sub XtraReportMOVINV_AfterPrint(sender As Object, e As EventArgs) Handles MyBase.AfterPrint
        Try
            Me.imgLogo.ImageUrl = PathLogo
        Catch ex As Exception

        End Try
    End Sub

    Private Sub XtraReportMOVINV_BeforePrint(sender As Object, e As Printing.PrintEventArgs) Handles MyBase.BeforePrint
        Try
            Me.imgLogo.ImageUrl = PathLogo
        Catch ex As Exception

        End Try
    End Sub
End Class
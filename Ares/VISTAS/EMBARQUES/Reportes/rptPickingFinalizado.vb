Public Class rptPickingFinalizado
    Private Sub rptPickingFinalizado_AfterPrint(sender As Object, e As EventArgs) Handles MyBase.AfterPrint
        Try
            Me.XrPictureBox1.ImageUrl = Application.StartupPath + "/src/logo.png"
            'Call CargarMovimientos()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub rptPickingFinalizado_BeforePrint(sender As Object, e As Printing.PrintEventArgs) Handles MyBase.BeforePrint
        Try
            Me.XrPictureBox1.ImageUrl = Application.StartupPath + "/src/logo.png"
            Call CargarMovimientos()
        Catch ex As Exception

        End Try
    End Sub


    Private Sub CargarMovimientos()


        Dim objBanco As New classBancos

        Dim Adapter As New SqlClient.SqlDataAdapter
        Dim repE As New rptMovEmbarqueEntrada
        repE.DataSource = objBanco.getTblListaMovimientosCuentaEmbarque(GlobalEmpNit, GlobalSelectedCodEmbarque, "E")
        repE.DataAdapter = Adapter
        repE.DataMember = "tblMovimientosEmbarque"
        repE.CreateDocument()

        Me.XrSubreport1.ReportSource = repE


        Dim Adapter2 As New SqlClient.SqlDataAdapter
        Dim repS As New rptMovSalidaEmbarque
        repS.DataSource = objBanco.getTblListaMovimientosCuentaEmbarque(GlobalEmpNit, GlobalSelectedCodEmbarque, "S")
        repS.DataAdapter = Adapter2
        repS.DataMember = "tblMovimientosEmbarque"
        repS.CreateDocument()

        Me.XrSubreport2.ReportSource = repS

        Dim Adapter3 As New SqlClient.SqlDataAdapter
        Dim repC As New rptEmbarqueCreditoFinalizado
        repC.DataSource = objBanco.getTblCreditosEmbarque(GlobalEmpNit, GlobalSelectedCodEmbarque)
        repC.DataAdapter = Adapter3
        repC.DataMember = "tblRptEmbarqueFinalizado"
        repC.CreateDocument()

        Me.XrSubreport3.ReportSource = repC

    End Sub



End Class
Public Class viewTipoPrecio

    Dim objGeneral As New classGeneralHost(strSqlConectionString, strHostConectionString, strHostBiConectionString)
    Private Sub viewTipoPrecio_Load(sender As Object, e As EventArgs) Handles MyBase.Load


        Call CargarGrid()

    End Sub

    Private Sub CargarGrid()
        Me.gridTipoPrecio.DataSource = Nothing
        Me.gridTipoPrecio.DataSource = objGeneral.tblTipoPrecio(GlobalEmpNit)
    End Sub

End Class

Public Class ViewBitacora


    Private Sub ViewBitacora_Load(sender As Object, e As EventArgs) Handles MyBase.Load



        Dim objTipodocumentos As New ClassTipoDocumentos(GlobalEmpNit)
        With Me.cmbMes
            .DataSource = objTipodocumentos.tblMeses
            .DisplayMember = "DESMES"
            .ValueMember = "CODMES"
            .SelectedValue = CType(Today.Month, Integer)
        End With

        With Me.cmbAnio
            .DataSource = objTipodocumentos.tblAnio
            .DisplayMember = "CODIGO"
            .ValueMember = "CODIGO"
            .SelectedValue = CType(Today.Year, Integer)
        End With

    End Sub


    Private Sub CargarGrid()
        Dim objBitacora As New ClassBitacora(CType(Me.cmbAnio.Text, Integer), CType(Me.cmbMes.SelectedValue.ToString, Integer))
        Me.GridBitacora.DataSource = Nothing
        Me.GridBitacora.DataSource = objBitacora.tblBitacoraMes()
    End Sub

    Private Sub cmbMes_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbMes.SelectedIndexChanged
        Try
            Call CargarGrid()

        Catch ex As Exception

        End Try
    End Sub

    Private Sub cmbAnio_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbAnio.SelectedIndexChanged
        Try
            Call CargarGrid()

        Catch ex As Exception

        End Try
    End Sub



End Class

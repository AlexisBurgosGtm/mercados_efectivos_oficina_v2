Public Class view_Embarques_lista

    Dim bolCargando As Boolean = False

    Private Sub view_Embarques_lista_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        bolCargando = False

        Dim objTipoDoc As New ClassTipoDocumentos(GlobalEmpNit)

        With Me.cmbEmbarquesMes
            .DataSource = objTipoDoc.tblMeses
            .DisplayMember = "DESMES"
            .ValueMember = "CODMES"
            .SelectedValue = Today.Month
        End With

        With Me.cmbEmbarquesAnio
            .DataSource = objTipoDoc.tblAnio
            .DisplayMember = "CODIGO"
            .ValueMember = "CODIGO"
            .SelectedValue = Today.Year
        End With

        bolCargando = True

        Call cargarGridEmbarques(Me.switchCompletosFinalizados.IsOn, CType(Me.cmbEmbarquesMes.SelectedValue, Integer), CType(Me.cmbEmbarquesAnio.Text, Integer))


    End Sub



    Private Sub cargarGridEmbarques(ByVal finalizados As Boolean, ByVal mes As Integer, ByVal anio As Integer)


        If bolCargando = False Then Exit Sub


        Dim objEmb As New classEmbarques
        Me.GridEmbarques.DataSource = Nothing

        If finalizados = False Then
            Me.GridEmbarques.DataSource = objEmb.tblEmbarquesPendientes(CType(Me.cmbEmbarquesMes.SelectedValue, Integer), CType(Me.cmbEmbarquesAnio.Text, Integer))
        Else
            Me.GridEmbarques.DataSource = objEmb.tblEmbarquesFinalizados(CType(Me.cmbEmbarquesMes.SelectedValue, Integer), CType(Me.cmbEmbarquesAnio.Text, Integer))
        End If

    End Sub

    Private Sub cmbEmbarquesMes_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbEmbarquesMes.SelectedIndexChanged

        If bolCargando = False Then Exit Sub

        Call cargarGridEmbarques(Me.switchCompletosFinalizados.IsOn, CType(Me.cmbEmbarquesMes.SelectedValue, Integer), CType(Me.cmbEmbarquesAnio.Text, Integer))
    End Sub

    Private Sub cmbEmbarquesAnio_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbEmbarquesAnio.SelectedIndexChanged
        If bolCargando = False Then Exit Sub
        Call cargarGridEmbarques(Me.switchCompletosFinalizados.IsOn, CType(Me.cmbEmbarquesMes.SelectedValue, Integer), CType(Me.cmbEmbarquesAnio.Text, Integer))
    End Sub

    Private Sub switchCompletosFinalizados_Toggled(sender As Object, e As EventArgs) Handles switchCompletosFinalizados.Toggled
        If bolCargando = False Then Exit Sub
        Call cargarGridEmbarques(Me.switchCompletosFinalizados.IsOn, CType(Me.cmbEmbarquesMes.SelectedValue, Integer), CType(Me.cmbEmbarquesAnio.Text, Integer))
    End Sub

    Dim drw As DataRow
    Private Sub GridViewEmbarques_focusedRowChanged(sender As Object, e As DevExpress.XtraGrid.Views.Base.focusedRowChangedEventArgs) Handles GridViewEmbarques.focusedRowChanged
        drw = Nothing
        Try
            drw = Me.GridViewEmbarques.GetfocusedDataRow
        Catch ex As Exception

        End Try
    End Sub

    Private Sub GridViewEmbarques_DoubleClick(sender As Object, e As EventArgs) Handles GridViewEmbarques.DoubleClick
        GlobalSelectedCodEmbarque = drw.Item(0).ToString
        Me.btnAceptarTrue.PerformClick()
    End Sub

    Private Sub GridViewEmbarques_KeyDown(sender As Object, e As KeyEventArgs) Handles GridViewEmbarques.KeyDown
        GlobalSelectedCodEmbarque = drw.Item(0).ToString
        Me.btnAceptarTrue.PerformClick()
    End Sub


End Class

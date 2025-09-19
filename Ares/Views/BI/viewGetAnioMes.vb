Public Class viewGetAnioMes
    Private Sub viewGetAnioMes_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        With Me.cmbMes
            .DataSource = getTblMeses()
            .ValueMember = "CODMES"
            .DisplayMember = "DESMES"
            .SelectedValue = Today.Month
        End With

        Me.cmbAnio.Text = Today.Year.ToString
        Me.cmbMes.Select()

    End Sub

    Private Sub SimpleButton1_Click(sender As Object, e As EventArgs) Handles SimpleButton1.Click
        If Me.cmbMes.SelectedIndex >= 0 Then
        Else
            MsgBox("Seleccione un Mes de la Lista")
            Exit Sub
        End If

        If Me.cmbAnio.Text <> "" Then
        Else
            MsgBox("Seleccione un año de la lista")
            Exit Sub
        End If

        GlobalSelectedMes = CType(Me.cmbMes.SelectedValue, Integer)
        GlobalSelectedAnio = CType(Me.cmbAnio.Text, Integer)

        Me.btnAceptarTrue.PerformClick()

    End Sub

    Private Sub cmbMes_KeyDown(sender As Object, e As KeyEventArgs) Handles cmbMes.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.cmbMes.select()
        End If
    End Sub

    Private Sub cmbAnio_KeyDown(sender As Object, e As KeyEventArgs) Handles cmbAnio.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.SimpleButton1.select()
        End If
    End Sub
End Class

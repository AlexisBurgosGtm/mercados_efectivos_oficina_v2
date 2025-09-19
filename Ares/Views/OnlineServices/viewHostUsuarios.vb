Public Class viewHostUsuarios


    Private Sub cmbCoddocUsuario_KeyDown(sender As Object, e As KeyEventArgs) Handles cmbCoddoc.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.txtCorrelativo.select()
        End If
    End Sub

    Private Sub cmbTipo_KeyDown(sender As Object, e As KeyEventArgs) Handles cmbTipo.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.txtObjetivoMes.select()
        End If
    End Sub



End Class

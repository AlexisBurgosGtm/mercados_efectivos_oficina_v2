Public Class viewNuevaCuenta
    Dim objBancos As New classBancos

    Private Sub viewNuevaCuenta_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        With Me.cmbBancos
            .DataSource = objBancos.getTblNomBancos()
            .ValueMember = "CODBANCO"
            .DisplayMember = "DESBANCO"
            .select()
        End With

        Me.cmbBancos.Select()


    End Sub

    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click

        If Me.cmbBancos.SelectedIndex >= 0 Then
        Else
            MsgBox("Seleccione un Banco de la Lista")
        End If

        If Me.txtNoCuenta.Text <> "" Then
            If objBancos.verify_nocuenta(Me.txtNoCuenta.Text) = True Then
                MsgBox("Este número de cuenta en este banco ya existe")
                Exit Sub
            End If
        End If

        If getConfirmacion("¿Está seguro que desea Guardar esta Nueva Cuenta?") = True Then
            If objBancos.insert_NuevaCuenta(CType(Me.cmbBancos.SelectedValue, Integer), Me.txtNoCuenta.Text) = True Then
                MsgBox("Cuenta Creada Exitosamente !!")
                Me.btnAceptarTrue.PerformClick()
            End If
        End If


    End Sub

    Private Sub cmbBancos_KeyDown(sender As Object, e As KeyEventArgs) Handles cmbBancos.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.txtNoCuenta.select()
        End If

    End Sub

    Private Sub txtNoCuenta_KeyDown(sender As Object, e As KeyEventArgs) Handles txtNoCuenta.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.btnGuardar.select()
        End If

    End Sub



End Class

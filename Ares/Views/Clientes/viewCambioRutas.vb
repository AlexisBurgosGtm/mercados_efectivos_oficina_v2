Public Class viewCambioRutas
    Private Sub viewCambioRutas_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Call CargarComboboxes()

        Me.cmbVendedorOrigen.Select()

    End Sub

    Dim objClientes As New classClientes(GlobalEmpNit)



    Private Sub CargarComboboxes()

        Dim objEmp As New ClassEmpleados()

        With Me.cmbVendedorOrigen
            .DataSource = objEmp.tblRutasVendedores(GlobalEmpNit)
            .ValueMember = "CODRUTA"
            .DisplayMember = "NOMEMPLEADO"
        End With

        With Me.cmbVendedorDestino
            .DataSource = objEmp.tblRutasVendedores(GlobalEmpNit)
            .ValueMember = "CODRUTA"
            .DisplayMember = "NOMEMPLEADO"
        End With



        With Me.cmbDiaDestino
            .DataSource = objClientes.tblDiaSemana()
            .DisplayMember = "DES"
            .ValueMember = "DES"
        End With
        With Me.cmbDiaOrigen
            .DataSource = objClientes.tblDiaSemana()
            .DisplayMember = "DES"
            .ValueMember = "DES"
        End With


    End Sub

    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click

        If Confirmacion("¿Está seguro que desea Cambiar los clientes de origen a los clientes de destino?", Form1) = True Then

            If Me.cmbVendedorOrigen.SelectedIndex >= 0 Then
            Else
                MsgBox("Seleccione un Vendedor de Origen")
                Exit Sub
            End If

            If Me.cmbVendedorDestino.SelectedIndex >= 0 Then
            Else
                MsgBox("Seleccione un Vendedor de Destino")
                Exit Sub
            End If

            If Me.cmbDiaOrigen.Text <> "" Then
            Else
                MsgBox("Seleccione un dia de Origen")
                Exit Sub
            End If

            If Me.cmbDiaDestino.Text <> "" Then
            Else
                MsgBox("Seleccione un dia de Destino")
                Exit Sub
            End If



            If objClientes.CambiarRutaVendedor(CType(Me.cmbVendedorOrigen.SelectedValue, Integer), Me.cmbDiaOrigen.Text, CType(Me.cmbVendedorDestino.SelectedValue, Integer), Me.cmbDiaDestino.Text) = True Then
                MsgBox("Ruta cambiada exitosamente !!")
                Me.btnAceptarTrue.PerformClick()
            Else
                MsgBox("No se pudo realizar el cambio")
            End If




        End If


    End Sub

    Private Sub cmbVendedorOrigen_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbVendedorOrigen.SelectedIndexChanged
        Try
            Me.lbTotalClientesOrigen.Text = objClientes.getTotalClientesRuta(CType(Me.cmbVendedorOrigen.SelectedValue, Integer), Me.cmbDiaOrigen.Text)
        Catch ex As Exception

        End Try
    End Sub

    Private Sub cmbDiaOrigen_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbDiaOrigen.SelectedIndexChanged
        Try
            Me.lbTotalClientesOrigen.Text = objClientes.getTotalClientesRuta(CType(Me.cmbVendedorOrigen.SelectedValue, Integer), Me.cmbDiaOrigen.Text)
        Catch ex As Exception

        End Try
    End Sub
End Class

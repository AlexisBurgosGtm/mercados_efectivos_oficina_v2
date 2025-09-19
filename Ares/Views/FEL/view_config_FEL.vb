Public Class view_config_FEL


    Private Sub view_config_FEL_Load(sender As Object, e As EventArgs) Handles MyBase.Load


        Call getDataFEL()


    End Sub



    'FEL
    '-----------------
    Private Sub getDataFEL()
        Dim objFel As New classFEL
        'objFel.CargarDatosClienteFEL()

        Me.txtFELCertificacionUsuario.Text = objFel.GlobalCertificacionUsuario
        Me.txtFELCertificacionLlave.Text = objFel.GlobalCertificacionLlave
        Me.txtFELFirmaAlias.Text = objFel.GlobalFirmaAlias
        Me.txtFELFirmaLlave.Text = objFel.GlobalFirmaLlave
        Me.txtFELEmisorCodigoEstablecimiento.Text = objFel.GlobalCodigoEstablecimientoEmisor.ToString
        Me.txtFELEmisorCodigoPostal.Text = objFel.GlobalCodigoPostalEmmisor
        Me.txtFELEmisorDepartamento.Text = objFel.GlobalDepartamentoEmisor
        Me.txtFELEmisorMunicipio.Text = objFel.GlobalMunicipioEmisor
        Me.txtFELEmisorDireccion.Text = objFel.GlobalDireccionEmisor
        Me.txtFELEmisorNombre.Text = objFel.GlobalNombreEmisor
        Me.txtFELEmisorNombreComercial.Text = objFel.GlobalNombreComercialEmisor
        Me.txtFELEmisorNit.Text = objFel.GlobalNitEmisor
        Me.txtFELEmisorFrase.Text = objFel.GlobalFraseFEL.ToString
        Me.txtFELEmisorEscenario.Text = objFel.GlobalEscenarioFEL.ToString
        Me.txtFELEmisorFrase2.Text = objFel.GlobalFraseFEL2.ToString
        Me.txtFELEmisorEscenario2.Text = objFel.GlobalEscenarioFEL2.ToString
        Me.txtFEL_SUCURSAL.Text = objFel.GlobalFELAdendas_SUCURSAL
        Me.txtFEL_TELSUCURSAL.Text = objFel.GlobalFELAdendas_TELSUCURSAL
        Me.txtFEL_TELSUPERVISOR.Text = objFel.GlobalFELAdendas_TELSUPERVISOR

    End Sub


    Private Sub btnFELGuardar_Click(sender As Object, e As EventArgs) Handles btnFELGuardar.Click
        If Confirmacion("¿Está seguro que desea actualizar las credenciales FEL?", Me.ParentForm) = True Then
            Dim objf As New classFEL()
            If objf.editCredenciales(
                    Me.txtFELCertificacionUsuario.Text, Me.txtFELCertificacionLlave.Text,
                    Me.txtFELFirmaAlias.Text, Me.txtFELFirmaLlave.Text,
                    Me.txtFELEmisorCodigoEstablecimiento.Text, Me.txtFELEmisorCodigoPostal.Text,
                    Me.txtFELEmisorDepartamento.Text, Me.txtFELEmisorDireccion.Text, Me.txtFELEmisorMunicipio.Text,
                    Me.txtFELEmisorNombre.Text, Me.txtFELEmisorNombreComercial.Text, Me.txtFELEmisorNit.Text,
                    Integer.Parse(Me.txtFELEmisorFrase.Text), Integer.Parse(Me.txtFELEmisorEscenario.Text),
                    Integer.Parse(Me.txtFELEmisorFrase2.Text), Integer.Parse(Me.txtFELEmisorEscenario2.Text),
                     Me.txtFEL_SUCURSAL.Text, Me.txtFEL_TELSUCURSAL.Text, Me.txtFEL_TELSUPERVISOR.Text
                ) = True Then
                MsgBox("Datos actualizados exitosamente !!")
            Else
                MsgBox("No se pudieron actualizar las credenciales, por favor rectifique")
            End If
        End If
    End Sub



End Class

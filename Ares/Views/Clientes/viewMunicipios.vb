Public Class viewMunicipios


    Private Sub viewMunicipios_Load(sender As Object, e As EventArgs) Handles MyBase.Load


        Call CargarGridDepartamentos()
        Call CargarGridMunicipios()

    End Sub

    Dim objclie As New classClientes(GlobalEmpNit)

    Private Sub CargarGridMunicipios()

        Me.GridMunicipios.DataSource = Nothing
        Me.GridMunicipios.DataSource = objclie.GetTblMunicipios()


    End Sub


    Private Sub CargarGridDepartamentos()
        Me.gridDepartamentos.DataSource = Nothing
        Me.gridDepartamentos.DataSource = objclie.GetTblDepartamentos

    End Sub

    Private Sub btnGuardarDepto_Click(sender As Object, e As EventArgs) Handles btnGuardarDepto.Click

        If Me.txtCodDepto.Text <> "" Then
        Else
            If objclie.verifyMunDepto(CType(Me.txtCodDepto.Text, Integer), "D") = True Then
                MsgBox("Este código de departamento ya existe, por favor escoja otro")
                Exit Sub
            End If
        End If

        If getConfirmacion("¿Está seguro que desea Guardar el Nuevo Departamento?") = True Then

            If objclie.insert_mundepto(CType(Me.txtCodDepto.Text, Integer), Me.txtDesDepto.Text, "D", 0, 0) = True Then

                Me.txtCodDepto.Text = ""
                Me.txtDesDepto.Text = ""


                Call CargarGridDepartamentos()

                Me.txtCodDepto.select()

            Else
                MsgBox("No se pudo guardar el Departamento")
            End If

        End If
    End Sub

    Private Sub btnGuardarMunicipio_Click(sender As Object, e As EventArgs) Handles btnGuardarMunicipio.Click


        If Me.txtCodMun.Text <> "" Then
        Else
            If objclie.verifyMunDepto(CType(Me.txtCodMun.Text, Integer), "M") = True Then
                MsgBox("Este código de municipio ya existe, por favor escoja otro")
                Exit Sub
            End If
        End If

        If getConfirmacion("¿Está seguro que desea Guardar el Nuevo Municipio?") = True Then

            If Me.txtMunLat.Text <> "" Then
            Else
                Me.txtMunLat.Text = "0"
            End If
            If Me.txtMunLong.Text <> "" Then
            Else
                Me.txtMunLong.Text = "0"
            End If



            If objclie.insert_mundepto(CType(Me.txtCodMun.Text, Integer), Me.txtDesMun.Text, "M", Double.Parse(Me.txtMunLat.Text), Double.Parse(Me.txtMunLong.Text)) = True Then
                Me.txtCodMun.Text = ""
                Me.txtDesMun.Text = ""
                Me.txtMunLat.Text = "0"
                Me.txtMunLong.Text = "0"
                Call CargarGridMunicipios()
                Me.txtCodMun.select()

            Else
                MsgBox("No se pudo guardar el Municipio")
            End If

        End If
    End Sub


    Dim drwd As DataRow

    Private Sub GridViewDepartamentos_focusedRowChanged(sender As Object, e As DevExpress.XtraGrid.Views.Base.focusedRowChangedEventArgs) Handles GridViewDepartamentos.focusedRowChanged
        drwd = Nothing

        Try
            drwd = Me.GridViewDepartamentos.GetfocusedDataRow
        Catch ex As Exception

        End Try

    End Sub

    Private Sub GridViewDepartamentos_DoubleClick(sender As Object, e As EventArgs) Handles GridViewDepartamentos.DoubleClick

        If getConfirmacion("¿Está seguro que desea ELIMINAR este Departamento?") = True Then

            If objclie.delete_mundepto(CType(drwd.Item(0), Integer), "D") = True Then
                Call CargarGridDepartamentos()
            Else
                MsgBox("No se pudo Eliminar este Departamento")
            End If

        End If


    End Sub



    Dim drwm As DataRow

    Private Sub GridViewMunicipios_focusedRowChanged(sender As Object, e As DevExpress.XtraGrid.Views.Base.focusedRowChangedEventArgs) Handles GridViewMunicipios.focusedRowChanged
        drwm = Nothing
        Try
            drwm = Me.GridViewMunicipios.GetfocusedDataRow
        Catch ex As Exception

        End Try
    End Sub

    Private Sub GridViewMunicipios_DoubleClick(sender As Object, e As EventArgs) Handles GridViewMunicipios.DoubleClick

        If getConfirmacion("¿Está seguro que desea ELIMINAR este Municipio?") = True Then

            If objclie.delete_mundepto(CType(drwm.Item(0), Integer), "M") = True Then
                Call CargarGridMunicipios()
            Else
                MsgBox("No se pudo Eliminar este Municipio")
            End If

        End If


    End Sub




End Class

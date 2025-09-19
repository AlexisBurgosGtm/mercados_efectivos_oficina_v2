Imports DevExpress.XtraBars.Docking2010.Customization

Public Class viewBancos

    Dim objBanco As New classBancos

    Private Sub viewBancos_Load(sender As Object, e As EventArgs) Handles MyBase.Load


        Dim objTipoDoc As New ClassTipoDocumentos(GlobalEmpNit)
        With Me.cmbMes
            .DataSource = objTipoDoc.tblMeses()
            .ValueMember = "CODMES"
            .DisplayMember = "DESMES"
            .SelectedValue = Today.Month
        End With

        Me.cmbAnio.Text = Today.Year.ToString


        Call CargarGridListado()
        Call CargarGridMovimientos()

        Me.cmbMes.select()
    End Sub



    Private Sub cmbMes_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbMes.SelectedIndexChanged
        Try
            Call CargarGridMovimientos()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub cmbAnio_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbAnio.SelectedIndexChanged
        Try
            Call CargarGridMovimientos()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub CargarGridListado()

        Me.gridCuentas.DataSource = Nothing
        Me.gridCuentas.DataSource = objBanco.getTblCuentas()
        Me.gridCuentas.Refresh()

    End Sub

    Private Sub CargarGridMovimientos()
        Me.gridMovimientos.DataSource = Nothing
        Me.gridMovimientos.DataSource = objBanco.getTblListaMovimientosMes(GlobalEmpNit, CType(Me.cmbMes.SelectedValue, Integer), CType(Me.cmbAnio.Text, Integer))
    End Sub


    Dim drwcuenta As DataRow
    Private Sub TileViewCuentas_focusedRowChanged(sender As Object, e As DevExpress.XtraGrid.Views.Base.focusedRowChangedEventArgs) Handles TileViewCuentas.focusedRowChanged
        drwcuenta = Nothing
        Try
            drwcuenta = Me.TileViewCuentas.GetfocusedDataRow
        Catch ex As Exception

        End Try
    End Sub

    Private Sub TileViewCuentas_DoubleClick(sender As Object, e As EventArgs) Handles TileViewCuentas.DoubleClick

        Me.RadialMenuCuentas.ShowPopup(MousePosition)

    End Sub

    Private Sub btnNuevo_Click(sender As Object, e As EventArgs) Handles btnNuevo.Click
        If FlyoutDialog.Show(Me.ParentForm, New viewNuevaCuenta) = DialogResult.OK Then
            Call CargarGridListado()
        End If
    End Sub

    Private Sub BarButtonItemHistorial_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItemHistorial.ItemClick
        Try
            objBanco.rptHistorialCuenta(Integer.Parse(drwcuenta.Item(0)))
        Catch ex As Exception

        End Try

    End Sub

    Private Sub BarButtonItemEliminar_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItemEliminar.ItemClick
        If Confirmacion("¿Está seguro que desea ELIMINAR esta Cuenta?", Me.ParentForm) = True Then

            If FlyoutDialog.Show(Me.ParentForm, New ViewClave(Form1.txtConfigClaveVerificaExistencia.Text)) = DialogResult.OK Then

                If objBanco.delete_Cuenta(CType(drwcuenta.Item(0), Integer)) = True Then
                    MsgBox("Cuenta ELIMINADA exitosamente!!")
                    Call CargarGridListado()
                End If

            End If
        End If
    End Sub

    Private Sub BarButtonItemMovImprimir_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItemMovImprimir.ItemClick
        Dim id As Integer = Integer.Parse(drwmov.Item(0))
        objBanco.rptBoletaMovimiento(id)

    End Sub

    Private Sub BarButtonItemMovEliminar_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItemMovEliminar.ItemClick

        If Confirmacion("¿Está seguro que desea ELIMINAR este movimiento?", Me.ParentForm) = True Then
            If FlyoutDialog.Show(Me.ParentForm, New ViewClave(Form1.txtConfigClaveVerificaExistencia.Text)) = DialogResult.OK Then

                If objBanco.delete_movimientoCuenta(CType(drwmov.Item(0), Integer)) = True Then


                    If Double.Parse(drwmov.Item(16)) = 0 Then
                    Else
                        Dim cxc As New ClassCxc
                        cxc.getSaldoDocumento(GlobalEmpNit, drwmov.Item(15).ToString, Double.Parse(drwmov.Item(16)))
                    End If

                    MsgBox("Movimiento ELIMINADO exitosamente!!")
                    Call CargarGridMovimientos()

                End If

            End If


        End If

    End Sub

    Private Sub BarButtonItemResumenCategoria_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItemResumenCategoria.ItemClick

        Try
            objBanco.rptHistorialCategoriaCuenta(CType(drwcuenta.Item(0), Integer), CType(Me.cmbMes.SelectedValue, Integer), CType(Me.cmbAnio.Text, Integer))
        Catch ex As Exception

        End Try


    End Sub



    Dim drwmov As DataRow
    Private Sub GridViewMovimientos_focusedRowChanged(sender As Object, e As DevExpress.XtraGrid.Views.Base.focusedRowChangedEventArgs) Handles GridViewMovimientos.focusedRowChanged
        drwmov = Nothing
        Try
            drwmov = Me.GridViewMovimientos.GetfocusedDataRow
        Catch ex As Exception

        End Try

    End Sub

    Private Sub btnHistorialCategoria_Click(sender As Object, e As EventArgs) Handles btnHistorialCategoria.Click

        Try
            objBanco.rptHistorialCategoria(CType(Me.cmbMes.SelectedValue, Integer), CType(Me.cmbAnio.Text, Integer))
        Catch ex As Exception

        End Try



    End Sub


    Private Sub btnNuevaSalida_Click(sender As Object, e As EventArgs) Handles btnNuevaSalida.Click
        If FlyoutDialog.Show(Me.ParentForm, New viewNuevoDeposito("GENERAL", "SALIDA")) = DialogResult.OK Then
            Call CargarGridMovimientos()
        End If
    End Sub

    Private Sub btnNuevaEntrada_Click(sender As Object, e As EventArgs) Handles btnNuevaEntrada.Click
        If FlyoutDialog.Show(Me.ParentForm, New viewNuevoDeposito("GENERAL", "ENTRADA")) = DialogResult.OK Then
            Call CargarGridMovimientos()
        End If
    End Sub

    Private Sub GridViewMovimientos_DoubleClick(sender As Object, e As EventArgs) Handles GridViewMovimientos.DoubleClick
        Me.RadialMenuMovimientos.ShowPopup(MousePosition)
    End Sub

    Private Sub GridViewMovimientos_KeyDown(sender As Object, e As KeyEventArgs) Handles GridViewMovimientos.KeyDown
        Me.RadialMenuMovimientos.ShowPopup(MousePosition)
    End Sub

    Private Sub TileViewCuentas_Click(sender As Object, e As EventArgs) Handles TileViewCuentas.Click
        drwcuenta = Nothing
        Try
            drwcuenta = Me.TileViewCuentas.GetfocusedDataRow
        Catch ex As Exception

        End Try
    End Sub




End Class

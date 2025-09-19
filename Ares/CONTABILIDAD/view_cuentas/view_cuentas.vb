Imports DevExpress.XtraBars.Docking2010.Customization

Public Class view_cuentas

    Dim objConta As New classConta("CUENTAS")

    Private Sub view_cuentas_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Call CargarGrid()

    End Sub

    Private Sub CargarGrid()

        Me.gridCuentas.DataSource = Nothing
        Me.gridCuentas.DataSource = objConta.tbl_cuentas(GlobalEmpNit)

    End Sub

    Private Sub btnNuevo_Click(sender As Object, e As EventArgs) Handles btnNuevo.Click

        If FlyoutDialog.Show(Me.ParentForm, New view_cuentas_nuevo(False)) = DialogResult.OK Then
            Call CargarGrid()
        End If

    End Sub

    Private Sub BarButtonItemEDITAR_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItemEDITAR.ItemClick
        If FlyoutDialog.Show(Me.ParentForm, New view_cuentas_nuevo(True, drw)) = DialogResult.OK Then
            Call CargarGrid()
        End If
    End Sub

    Private Sub BarButtonItemDESACTIVAR_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItemDESACTIVAR.ItemClick

        If drw.Item(8).ToString = "SI" Then
            If Confirmacion("¿Está seguro que desea DESACTIVAR esta Cuenta?", Me.ParentForm) = True Then
                If objConta.desactivar_cuenta(GlobalEmpNit, drw.Item(1).ToString) = True Then
                    MsgBox("Cuenta desactivada exitosamente!!")
                    Call CargarGrid()
                Else
                    MsgBox("No se pudo desactivar. Error: " + GlobalDesError)
                End If
            End If
        Else
            If Confirmacion("¿Está seguro que desea ACTIVAR esta Cuenta?", Me.ParentForm) = True Then
                If objConta.activar_cuenta(GlobalEmpNit, drw.Item(1).ToString) = True Then
                    MsgBox("Cuenta activada exitosamente!!")
                    Call CargarGrid()
                Else
                    MsgBox("No se pudo activar. Error: " + GlobalDesError)
                End If
            End If
        End If

    End Sub

    Private Sub BarButtonItemELIMINAR_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItemELIMINAR.ItemClick

    End Sub



    Dim drw As DataRow

    Private Sub GridViewCuentas_focusedRowChanged(sender As Object, e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles GridViewCuentas.FocusedRowChanged ''
        drw = Nothing
        Try
            drw = Me.GridViewCuentas.GetFocusedDataRow
        Catch ex As Exception

        End Try
    End Sub


    Private Sub GridViewCuentas_DoubleClick(sender As Object, e As EventArgs) Handles GridViewCuentas.DoubleClick
        Me.RadialMenuCuentas.ShowPopup(MousePosition)
    End Sub

    Private Sub GridViewCuentas_KeyDown(sender As Object, e As KeyEventArgs) Handles GridViewCuentas.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.RadialMenuCuentas.ShowPopup(MousePosition)
        End If
    End Sub





End Class

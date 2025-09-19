Imports DevExpress.XtraBars.Docking2010.Customization

Public Class view_formatos

    Dim objConta As New classConta("FORMATOS")

    Private Sub view_formatos_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Call CargarGrid()

    End Sub


    Private Sub CargarGrid()

        Me.gridFormatosConta.DataSource = Nothing
        Me.gridFormatosConta.DataSource = objConta.tbl_formatos(GlobalEmpNit)

    End Sub

    Dim drw As DataRow
    Private Sub gridViewFormatosConta_focusedRowChanged(sender As Object, e As DevExpress.XtraGrid.Views.Base.focusedRowChangedEventArgs) Handles gridViewFormatosConta.focusedRowChanged
        drw = Nothing
        Try
            drw = Me.gridViewFormatosConta.GetfocusedDataRow
            Call CargarDetalleCuentasformato(drw.Item(1).ToString)
        Catch ex As Exception

        End Try
    End Sub

    Private Sub CargarDetalleCuentasformato(ByVal codformato As String)
        Try
            Me.gridDetalleCuentas.DataSource = Nothing
            Me.gridDetalleCuentas.DataSource = objConta.tbl_formatos_cuentas_formato(GlobalEmpNit, codformato)
        Catch ex As Exception

        End Try
    End Sub

    Private Sub gridViewFormatosConta_DoubleClick(sender As Object, e As EventArgs) Handles gridViewFormatosConta.DoubleClick
        Me.RadialMenuFormatos.ShowPopup(MousePosition)
    End Sub

    Private Sub gridViewFormatosConta_KeyDown(sender As Object, e As KeyEventArgs) Handles gridViewFormatosConta.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.RadialMenuFormatos.ShowPopup(MousePosition)
        End If
    End Sub

    Private Sub btnNuevo_Click(sender As Object, e As EventArgs) Handles btnNuevo.Click
        If FlyoutDialog.Show(Me.ParentForm, New view_formatos_nuevo(False)) = DialogResult.OK Then
            Call CargarGrid()
        End If

    End Sub

    Private Sub BarButtonItemEDITAR_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItemEDITAR.ItemClick
        If Confirmacion("¿Está seguro que desea EDITAR la descripción de este formato?", Me.ParentForm) = True Then

            If FlyoutDialog.Show(Me.ParentForm, New view_formatos_nuevo(True, drw.Item(1).ToString, drw.Item(2).ToString)) = DialogResult.OK Then
                Call CargarGrid()
            End If

        End If
    End Sub

    Private Sub BarButtonItemELIMINAR_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItemELIMINAR.ItemClick
        If Confirmacion("¿Está seguro que desea ELIMINAR este formato?", Me.ParentForm) = True Then



        End If
    End Sub

    Private Sub BarButtonItemPARTIDA_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItemPARTIDA.ItemClick
        If FlyoutDialog.Show(Me.ParentForm, New view_formatos_formula(drw.Item(1).ToString, drw.Item(2).ToString)) = DialogResult.OK Then

        End If
    End Sub


End Class

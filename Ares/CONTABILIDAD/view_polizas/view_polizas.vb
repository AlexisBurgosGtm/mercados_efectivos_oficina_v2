Imports DevExpress.XtraBars.Docking2010.Customization

Public Class view_polizas

    Dim objConta As New classConta("POLIZAS")

    Private Sub view_polizas_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Dim objTipoDoc As New ClassTipoDocumentos(GlobalEmpNit)
        With Me.cmbMes
            .DataSource = objTipoDoc.tblMeses
            .ValueMember = "CODMES"
            .DisplayMember = "DESMES"
            .SelectedValue = Today.Month
        End With

        With Me.cmbAnio
            .DataSource = objTipoDoc.tblAnios
            .ValueMember = "CODANIO"
            .DisplayMember = "CODANIO"
            .SelectedValue = Today.Year
        End With



    End Sub

    Private Sub btnNuevo_Click(sender As Object, e As EventArgs) Handles btnNuevo.Click
        If FlyoutDialog.Show(Me.ParentForm, New view_polizas_nuevo(False)) = DialogResult.OK Then
            Call CargarGridPolizas()
        End If
    End Sub

    Private Sub CargarGridPolizas()
        Me.gridPolizas.DataSource = Nothing
        Me.gridPolizas.DataSource = objConta.tbl_polizas(GlobalEmpNit, CType(Me.cmbMes.SelectedValue, Integer), CType(Me.cmbAnio.Text, Integer))
    End Sub

    Private Sub cmbMes_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbMes.SelectedIndexChanged
        Try
            Call CargarGridPolizas()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub cmbAnio_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbAnio.SelectedIndexChanged
        Try
            Call CargarGridPolizas()
        Catch ex As Exception

        End Try
    End Sub


    Dim drw As DataRow
    Private Sub GridViewPolizas_focusedRowChanged(sender As Object, e As DevExpress.XtraGrid.Views.Base.focusedRowChangedEventArgs) Handles GridViewPolizas.focusedRowChanged
        drw = Nothing
        Try
            drw = Me.GridViewPolizas.GetfocusedDataRow
        Catch ex As Exception

        End Try
    End Sub

    Private Sub GridViewPolizas_DoubleClick(sender As Object, e As EventArgs) Handles GridViewPolizas.DoubleClick
        Me.RadialMenuPolizas.ShowPopup(MousePosition)
    End Sub

    Private Sub GridViewPolizas_KeyDown(sender As Object, e As KeyEventArgs) Handles GridViewPolizas.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.RadialMenuPolizas.ShowPopup(MousePosition)
        End If
    End Sub

    Private Sub BarButtonItemEDITAR_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItemEDITAR.ItemClick
        If FlyoutDialog.Show(Me.ParentForm, New view_polizas_nuevo(True, drw)) = DialogResult.OK Then
            Call CargarGridPolizas()
        End If
    End Sub

    Private Sub BarButtonItemELIMINAR_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItemELIMINAR.ItemClick
        If Confirmacion("¿Está seguro que desea ELIMINAR esta Póliza?", Me.ParentForm) = True Then
            If objConta.delete_poliza(GlobalEmpNit, CType(drw.Item(0), Integer)) = True Then
                Call CargarGridPolizas()
            Else
                MsgBox("No se pudo eliminar esta póliza. Error: " + GlobalDesError)
            End If
        End If
    End Sub

    Private Sub BarButtonItemDESACTIVAR_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItemDESACTIVAR.ItemClick
        If drw.Item(5).ToString = "SI" Then
            If Confirmacion("¿Está seguro que desea DESACTIVAR esta Póliza?", Me.ParentForm) = True Then
                If objConta.desactivar_poliza(GlobalEmpNit, CType(drw.Item(0), Integer)) = True Then
                    MsgBox("Póliza desactivada exitosamente!!")
                    Call CargarGridPolizas()
                Else
                    MsgBox("No se pudo desactivar esta póliza. Error: " + GlobalDesError)
                End If
            End If

            Else
            If Confirmacion("¿Está seguro que desea ACTIVAR esta Póliza?", Me.ParentForm) = True Then
                If objConta.activar_poliza(GlobalEmpNit, CType(drw.Item(0), Integer)) = True Then
                    MsgBox("Póliza activada exitosamente!!")
                    Call CargarGridPolizas()
                Else
                    MsgBox("No se pudo activar esta póliza. Error: " + GlobalDesError)
                End If

            End If
        End If
    End Sub


End Class

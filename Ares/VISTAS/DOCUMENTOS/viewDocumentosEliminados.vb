Imports DevExpress.XtraBars.Docking2010.Customization

Public Class viewDocumentosEliminados


    Private Sub viewDocumentosEliminados_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Dim objTipoDoc As New ClassTipoDocumentos(GlobalEmpNit)
        With Me.cmbAnio
            .DataSource = objTipoDoc.tblAnio
            .DisplayMember = "CODIGO"
            .ValueMember = "CODIGO"
            .SelectedValue = Today.Year
        End With

        Call CargarGrid()

    End Sub

    Dim objdoc As New ClassDocumentos

    Private Sub CargarGrid()
        Dim anio As Integer = Integer.Parse(Me.cmbAnio.SelectedValue)



        Me.gridDocumentos.DataSource = Nothing
        Me.gridDocumentos.DataSource = objdoc.getTblDocumentosEliminados(anio)


    End Sub

    Dim drw As DataRow

    Private Sub GridViewDocumentos_focusedRowChanged(sender As Object, e As DevExpress.XtraGrid.Views.Base.focusedRowChangedEventArgs) Handles GridViewDocumentos.focusedRowChanged
        drw = Nothing
        Try
            drw = Me.GridViewDocumentos.GetfocusedDataRow
        Catch ex As Exception

        End Try
    End Sub

    Private Sub GridViewDocumentos_DoubleClick(sender As Object, e As EventArgs) Handles GridViewDocumentos.DoubleClick

        Me.RadialMenuDocumentos.ShowPopup(MousePosition)


    End Sub

    Private Sub GridViewDocumentos_KeyDown(sender As Object, e As KeyEventArgs) Handles GridViewDocumentos.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.RadialMenuDocumentos.ShowPopup(MousePosition)
        End If
    End Sub




    'OPCIONES DEL RADIAL MENU
    Private Sub BarButtonItemImprimir_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItemImprimir.ItemClick
        Try
            Dim coddoc As String = drw.Item(1).ToString
            Dim correlativo As Double = Double.Parse(drw.Item(2))
            Dim fecha As Date = Date.Parse(drw.Item(3))

            Call AbrirReporte_TicketELIMIINADO(coddoc, correlativo)


        Catch ex As Exception

        End Try


    End Sub

    Private Sub BarButtonItemRecuperar_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItemRecuperar.ItemClick


        If Confirmacion("¿Está seguro que desea RECUPERAR este documento eliminado?", Me.ParentForm) = True Then
            If getClaveVerificaciones() = True Then

                Dim coddoc As String = drw.Item(1).ToString
                Dim correlativo As Double = Double.Parse(drw.Item(2))

                Call getLoader()

                If objdoc.reverse_DocumentoEliminado(coddoc, correlativo) = True Then
                    Call CargarGrid()

                Else
                    Form1.Mensaje("No se pudo recuperar este documento")
                End If

                Call closeLoader()

            End If

            End If

    End Sub

    Private Sub btnCargar_Click(sender As Object, e As EventArgs) Handles btnCargar.Click
        Call CargarGrid()
    End Sub



End Class

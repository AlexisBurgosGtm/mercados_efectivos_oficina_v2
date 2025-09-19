Public Class view_devoluciones_bodega

    Dim objDevBodega As New classDevolucionesBodega
    Dim objtipodoc As New ClassTipoDocumentos(GlobalEmpNit)

    Private Sub view_devoluciones_bodega_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        With Me.cmbEmbarque
            .DataSource = objDevBodega.get_tbl_embarques_devbodega()
            .DisplayMember = "CODEMBARQUE"
            .ValueMember = "CODEMBARQUE"

        End With

        With Me.cmbCoddocDev
            .DataSource = objtipodoc.tblCoddoc("DEV-FEL")
            .ValueMember = "CODDOC"
            .DisplayMember = "CODDOC"
            .SelectedValue = GlobalCoddocDev
        End With

        Me.lbCorrelativoDev.Text = objtipodoc.GetCorrelativoDoc(Me.cmbCoddocDev.SelectedValue.ToString)

        Try
            Me.cmbEmbarque.SelectedIndex = 0
            Call CargarDocumentos()

        Catch ex As Exception

        End Try

        Me.txtFechaDev.DateTime = Today.Date


    End Sub

    Private Sub CargarDocumentos()
        Me.gridDocumentos.DataSource = Nothing
        Me.gridDocumentos.DataSource = objDevBodega.get_tbl_documentos_devbodega(Me.cmbEmbarque.SelectedValue.ToString)
    End Sub

    Private Sub cmbEmbarque_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbEmbarque.SelectedIndexChanged
        Call CargarDocumentos()
    End Sub

    Private Sub GridViewDocumentos_DoubleClick(sender As Object, e As EventArgs) Handles GridViewDocumentos.DoubleClick

        Me.FlyoutPanelDetalleDev.ShowPopup()
        Call CargarDetalleDevolucion()

    End Sub

    Dim drwdev As DataRow

    Private Sub GridViewDocumentos_focusedRowChanged(sender As Object, e As DevExpress.XtraGrid.Views.Base.focusedRowChangedEventArgs) Handles GridViewDocumentos.focusedRowChanged

        drwdev = Nothing

        selected_coddoc_fac = ""
        selected_correlativo_fac = 0

        Try
            drwdev = Me.GridViewDocumentos.GetfocusedDataRow
        Catch ex As Exception

        End Try

    End Sub

    Private Sub CargarDetalleDevolucion()

        val_totalPrecio = 0
        val_totalCosto = 0

        Me.lbCliente.Text = drwdev.Item(4).ToString
        Me.lbFactura.Text = drwdev.Item(0).ToString + " - " + drwdev.Item(1).ToString

        selected_coddoc_fac = drwdev.Item(0).ToString
        selected_correlativo_fac = Double.Parse(drwdev.Item(1))

        Dim tbl As DataTable = objDevBodega.get_tbl_detalle_devolucion(drwdev.Item(0).ToString, Double.Parse(drwdev.Item(1)))

        Me.GridDetalleDev.DataSource = Nothing
        Me.GridDetalleDev.DataSource = tbl

        Dim totaldevuelto As Double = 0

        For Each row As DataRow In tbl.Rows
            totaldevuelto = totaldevuelto + CType(row("IMPORTE"), Double)
            val_totalCosto = val_totalCosto + CType(row("TOTALCOSTO"), Double)
            val_totalPrecio = val_totalPrecio + CType(row("IMPORTE"), Double)
        Next

        Me.lbTotalDev.Text = FormatCurrency(totaldevuelto)

    End Sub

    Private Sub btnAtrasDetalle_Click(sender As Object, e As EventArgs) Handles btnAtrasDetalle.Click
        Me.FlyoutPanelDetalleDev.HidePopup()
    End Sub

    Dim selected_coddoc_fac As String
    Dim selected_correlativo_fac As Double

    Dim val_totalCosto As Double = 0
    Dim val_totalPrecio As Double = 0


    Private Sub btnGenerarDevolucion_Click(sender As Object, e As EventArgs) Handles btnGenerarDevolucion.Click

        If Confirmacion("¿Está seguro que desea GENERAR ESTA DEVOLUCIÓN?", Me.ParentForm) = True Then
        Else
            Exit Sub
        End If

        GlobalDesError = ""

        If Me.cmbObs.Text <> "" Then
        Else
            MsgBox("Seleccione un motivo de devolución")
            Exit Sub
        End If

        Me.lbCorrelativoDev.Text = objtipodoc.GetCorrelativoDoc(Me.cmbCoddocDev.SelectedValue.ToString)

        Dim coddoc_dev As String = Me.cmbCoddocDev.SelectedValue.ToString
        Dim correlativo_dev As Double = Double.Parse(Me.lbCorrelativoDev.Text)



        If objDevBodega.insert_devolucion_fac(selected_coddoc_fac, selected_correlativo_fac, coddoc_dev, correlativo_dev, Me.txtFechaDev.DateTime, Me.cmbObs.Text, val_totalCosto, val_totalPrecio) = True Then

            MsgBox("DOCUMENTO GENERADO EXITOSAMENTE!!")

            Me.FlyoutPanelDetalleDev.HidePopup()
            Call CargarDocumentos()

            objtipodoc.UpdateCorrelativoDoc(coddoc_dev, correlativo_dev)

            Me.lbCorrelativoDev.Text = objtipodoc.GetCorrelativoDoc(Me.cmbCoddocDev.SelectedValue.ToString)

        Else
            MsgBox("No se pudo generar el documento: " + GlobalDesError)

        End If


    End Sub

    Private Sub cmbCoddocDev_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbCoddocDev.SelectedIndexChanged
        Try
            Dim OBJTD As New ClassTipoDocumentos(GlobalEmpNit)
            Me.lbCorrelativoDev.Text = OBJTD.GetCorrelativoDoc(Me.cmbCoddocDev.SelectedValue.ToString)
        Catch ex As Exception

        End Try
    End Sub


End Class

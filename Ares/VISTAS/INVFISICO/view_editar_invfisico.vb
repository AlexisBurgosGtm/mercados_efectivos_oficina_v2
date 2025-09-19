Imports System.Data.SqlClient

Public Class view_editar_invfisico

    Sub New(ByVal _coddoc As String, ByVal _correlativo As Double)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        coddoc = _coddoc
        correlativo = _correlativo
    End Sub


    Dim coddoc As String
    Dim correlativo As Double

    Dim objInvF As New classInvFisico(GlobalEmpNit, GlobalAnioProceso, GlobalMesProceso)


    Private Sub view_editar_invfisico_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Me.cmbCoddoc.Text = coddoc
        Me.lbCorrelativo.Text = correlativo

        Call Cargar_datos_documento()





    End Sub

    Private Sub Cargar_datos_documento()


        If get_data_documento() = True Then

            Call CargarGridDetalle()
        Else
            MsgBox("No se pudieron cargar los datos del documento")
        End If

    End Sub


    Private Sub CargarGridDetalle()


        Dim tbl As DataTable = objInvF.tblGridInvFisico(coddoc, correlativo)

        Me.GridTempVentas.DataSource = Nothing
        Me.GridTempVentas.DataSource = tbl


        Dim totalcosto As Double = 0

        For Each row As DataRow In tbl.Rows
            totalcosto = totalcosto + CType(row("TOTALCOSTO"), Double)
        Next

        Me.lbTotalAjuste.Text = FormatCurrency(totalcosto)

    End Sub


    Private Function get_data_documento() As Boolean

        Dim r As Boolean


        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("SELECT DOCUMENTOS.FECHA, 
                                                DOCUMENTOS.CODEMBARQUE, 
                                                DOCUMENTOS.OBS, 
                                                isnull(EMPLEADOS.NOMEMPLEADO,'SN') AS NOMEMPLEADO
                                            FROM DOCUMENTOS LEFT OUTER JOIN
                                                EMPLEADOS ON DOCUMENTOS.CODVEN = EMPLEADOS.CODEMPLEADO AND DOCUMENTOS.EMPNIT = EMPLEADOS.EMPNIT
                                            WHERE (DOCUMENTOS.EMPNIT = @E) AND (DOCUMENTOS.CODDOC = @C) AND (DOCUMENTOS.CORRELATIVO = @N)", cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@C", coddoc)
                cmd.Parameters.AddWithValue("@N", correlativo)

                Dim dr As SqlDataReader = cmd.ExecuteReader
                dr.Read()
                If dr.HasRows Then
                    Me.txtFecha.DateTime = Date.Parse(dr(0))
                    Me.txtIdentificador.Text = dr(1).ToString
                    Me.txtObs.Text = dr(2).ToString
                    Me.txtVendedor.Text = dr(3).ToString
                    r = True
                Else
                    r = False
                End If

            Catch ex As Exception
                r = False
            End Try
        End Using


        Return r

    End Function

    Dim drw As DataRow
    Private Sub GridViewDetalle_focusedRowChanged(sender As Object, e As DevExpress.XtraGrid.Views.Base.focusedRowChangedEventArgs) Handles GridViewDetalle.focusedRowChanged

        drw = Nothing

        Try
            drw = Me.GridViewDetalle.GetfocusedDataRow
        Catch ex As Exception

        End Try

    End Sub


    Private Sub GridViewDetalle_DoubleClick(sender As Object, e As EventArgs) Handles GridViewDetalle.DoubleClick

        If Confirmacion("¿Está completamente seguro que desea ELIMINAR este item?", Me.ParentForm) = True Then

            If objInvF.delete_item_invfisico(coddoc, correlativo, drw.Item(0).ToString) = True Then

                Form1.Mensaje("Actualizando inventario del producto eliminado...")

                Call Actualizar_inventario_producto(drw.Item(0).ToString)

                Call CargarGridDetalle()

            End If
        End If

    End Sub


    Private Sub Actualizar_inventario_producto(ByVal codprod As String)
        Dim objInventarios As New classInventario(GlobalEmpNit, GlobalAnioProceso, GlobalMesProceso)

        Call getLoader()

        Dim result As String

        If objInventarios.fcn_actualizar_inventario_producto(codprod) = True Then
            result = "Actualización completada exitosamente"
        Else
            result = "Algo salió mal. Error: " & GlobalDesError
        End If

        Call closeLoader()

        MsgBox(result.ToString)

    End Sub

    Private Sub btnExportarIdentificador_Click(sender As Object, e As EventArgs) Handles btnExportarIdentificador.Click
        If Me.txtIdentificador.Text <> "" Then

            Me.GridExport.DataSource = Nothing
            Me.GridExport.DataSource = objInvF.tblInvFisicoIdentificador(Me.txtIdentificador.Text)

            Dim path As String = Application.StartupPath + "\EXPORTS\InvFisicoIdentificador.xlsx"
            Me.GridExport.ExportToXlsx(path)
            Process.Start(path)
            Me.GridExport.DataSource = Nothing
            Me.GridExport.Refresh()
            Me.txtIdentificador.select()
        Else
            MsgBox("Escriba el identificador a Exportar")
        End If
    End Sub

    Private Sub btnImprimirIdentificador_Click(sender As Object, e As EventArgs) Handles btnImprimirIdentificador.Click
        If Me.txtIdentificador.Text <> "" Then

            'mando abrir el reporte
            objInvF.rptInvFisicoIdentificador(Me.txtIdentificador.Text)

        Else
            MsgBox("Escriba el identificador a Imprimir")
        End If
    End Sub




End Class

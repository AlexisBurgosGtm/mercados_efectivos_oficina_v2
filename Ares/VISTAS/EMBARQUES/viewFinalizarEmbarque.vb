Imports System.Data.SqlClient
Imports DevExpress.XtraBars.Docking2010.Customization

Public Class viewFinalizarEmbarque
    Sub New(ByVal _codembarque As String)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        CodEmbarque = _codembarque

    End Sub

    Dim CodEmbarque As String

    Dim objEmbarques As New classEmbarques

    Dim objBancos As New classBancos

    Private Sub viewFinalizarEmbarque_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Call getDatosEmbarque()



        Call CargarGridEntradas()
        Call CargarGridSalidas()

        Call getDataContadoCredito()

        Call CalcularDiferenca()


    End Sub

    Private Sub getDataContadoCredito()
        Dim objCxc As New ClassCxc()

        Dim tblcon As DataTable = objCxc.tblEmbarqueContadoCredito(CodEmbarque, "CON")
        Me.dgvContado2.DataSource = Nothing
        Me.dgvContado2.DataSource = tblcon
        Me.dgvContado2.Refresh()



        Dim tblcre As DataTable = objCxc.tblEmbarqueContadoCredito(CodEmbarque, "CRE")
        Me.dgvCredito.DataSource = Nothing
        Me.dgvCredito.DataSource = tblcre
        Me.dgvCredito.Refresh()





        Dim totalcon As Double = 0
        For Each row As DataRow In tblcon.Rows
            totalcon = totalcon + Double.Parse(row("TOTALPRECIO"))
        Next
        Me.lbTotalContado.Text = FormatNumber(totalcon, 2)


        Dim totalcre As Double = 0, totalabonoinicial As Double = 0
        For Each row As DataRow In tblcre.Rows
            totalcre = totalcre + Double.Parse(row("SALDO"))
            totalabonoinicial = totalabonoinicial + Double.Parse(row("ABONO"))
        Next

        Me.lbTotalAbonosIniciales.Text = FormatNumber(totalabonoinicial, 2)
        Me.lbTotalCredito.Text = FormatNumber(totalcre, 2)
        'total en liquidación
        Me.lbTotalCreditos.Text = FormatNumber(totalcre, 2)


        Call obtenerTotalReportado()

    End Sub

    Private Sub getDatosEmbarque()
        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("SELECT  EMBARQUES.FECHA, EMBARQUES.DESCRIPCION, REPARTIDORES.DESREP
                            FROM EMBARQUES LEFT OUTER JOIN
                            REPARTIDORES ON EMBARQUES.CODREP = REPARTIDORES.CODREP AND EMBARQUES.EMPNIT = REPARTIDORES.EMPNIT
                            WHERE (EMBARQUES.EMPNIT = @E) AND (EMBARQUES.CODEMBARQUE = @C)", cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@C", CodEmbarque)
                Dim dr As SqlDataReader = cmd.ExecuteReader
                dr.Read()
                If dr.HasRows = True Then
                    Me.txtFechaCreado.DateTime = Date.Parse(dr(0))
                    Me.lbDescripcion.Text = dr(1).ToString
                End If

            Catch ex As Exception


            End Try
        End Using
    End Sub


    Private Sub CalcularDiferenca()
        Exit Sub
        Dim liquidar As Double = Double.Parse(Me.lbLiquidar.Text)

        Try
            If Me.txtDineroReportado.Text <> "" Then
                Dim reportado As Double = Double.Parse(Me.txtDineroReportado.Text)
                Dim r As Double = reportado - liquidar
                Me.lbDiferenciaLiquidar.Text = FormatNumber(r, 2)

            Else
                Me.txtDineroReportado.Text = "0"
                Me.lbDiferenciaLiquidar.Text = "0"
            End If
        Catch ex As Exception
            Me.txtDineroReportado.Text = "0"
            Me.lbDiferenciaLiquidar.Text = "0"
        End Try
    End Sub



    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click

        If Confirmacion("¿Está seguro que desea FINALIZAR este Embarque?", Me.ParentForm) = True Then

            If Me.txtDineroReportado.Text <> "" Then
                If Double.Parse(Me.txtDineroReportado.Text) <> 0 Then
                Else
                    MsgBox("No puede finalizar un embarque sin indicar el dinero reportado")
                    Exit Sub
                End If

                If Me.txtObs.Text <> "" Then
                Else
                    Me.txtObs.Text = "SN"
                End If

                If objEmbarques.finalizarEmbarque(Me.lbCodembarque.Text, Me.txtFecha.DateTime, Double.Parse(Me.lbTotalVentas.Text), Double.Parse(Me.lbTotalDevoluciones.Text), Double.Parse(Me.lbLiquidar.Text), Double.Parse(Me.txtDineroReportado.Text), Integer.Parse(Me.lbPedidos.Text), Double.Parse(Me.lbTotalCreditos.Text), EliminarSaltosLinea(Me.txtObs.Text, ".")) = True Then
                    MsgBox("Embarque Finalizado Exitosamente!!")

                    objEmbarques.rptEmbarqueFinalizado(Me.lbCodembarque.Text)


                    Me.btnAceptarTrue.PerformClick()
                Else
                    MsgBox("No se pudo finalizar el embarque. Error: " + objEmbarques.DesError)
                End If

            Else
                MsgBox("Indique el monto reportado")
            End If

        End If

    End Sub


    Private Sub btnAgregarIngreso_Click(sender As Object, e As EventArgs) Handles btnAgregarIngreso.Click
        If FlyoutDialog.Show(Me.ParentForm, New viewNuevoDeposito(CodEmbarque, "ENTRADA")) = DialogResult.OK Then
            Call CargarGridEntradas()
        End If
    End Sub

    Private Sub btnAgregarGasto_Click(sender As Object, e As EventArgs) Handles btnAgregarGasto.Click
        If FlyoutDialog.Show(Me.ParentForm, New viewNuevoDeposito(CodEmbarque, "SALIDA")) = DialogResult.OK Then
            Call CargarGridSalidas()
        End If
    End Sub

    Private Sub CargarGridEntradas()

        Dim tbl As DataTable = objBancos.getTblEntradasEmbarque(GlobalEmpNit, CodEmbarque)


        Me.dgvEntradas.DataSource = Nothing
        Me.dgvEntradas.DataSource = tbl
        Me.dgvEntradas.Refresh()

        Dim total As Double = 0
        For Each row As DataRow In tbl.Rows
            total = total + Double.Parse(row("IMPORTE"))
        Next

        Me.lbTotalEntradas.Text = FormatNumber(total, 2)
        Call obtenerTotalReportado()
    End Sub


    Private Sub CargarGridSalidas()

        Dim tbl As DataTable = objBancos.getTblSalidasEmbarque(GlobalEmpNit, CodEmbarque)


        Me.dgvSalidas.DataSource = Nothing
        Me.dgvSalidas.DataSource = tbl
        Me.dgvSalidas.Refresh()

        Dim total As Double = 0
        For Each row As DataRow In tbl.Rows
            total = total + Double.Parse(row("IMPORTE"))
        Next

        Me.lbTotalGastos.Text = FormatNumber(total, 2)
        Call obtenerTotalReportado()
    End Sub

    Private Function obtenerTotalReportado() As Boolean

        Dim ventas As Double = objEmbarques.getVentasPicking(CodEmbarque)
        Dim devoluciones As Double = objEmbarques.getDevolucionesPicking(CodEmbarque)
        Dim credito As Double = Double.Parse(Me.lbTotalCreditos.Text)
        Dim abonosiniciales As Double = Double.Parse(Me.lbTotalAbonosIniciales.Text)

        Dim liquidar As Double = ventas - devoluciones - credito
        Dim pedidos As Double = objEmbarques.getPedidosPicking(CodEmbarque)


        Me.lbCodembarque.Text = CodEmbarque
        Me.lbPedidos.Text = pedidos.ToString


        Me.lbTotalVentas.Text = FormatNumber(ventas, 2)
        Me.lbTotalDevoluciones.Text = FormatNumber(devoluciones, 2)


        Me.lbDiferencia.Text = FormatNumber(liquidar, 2)
        Me.lbLiquidar.Text = FormatNumber(liquidar, 2)

        Me.txtFecha.DateTime = Today.Date

        Me.txtDineroReportado.Text = liquidar.ToString


        Dim entradas As Double = Double.Parse(Me.lbTotalEntradas.Text)
        Dim gastos As Double = Double.Parse(Me.lbTotalGastos.Text)
        Dim creditos As Double = Double.Parse(Me.lbTotalCredito.Text)


        Dim reportado As Double = entradas + gastos '+ abonosiniciales '+ creditos

        Dim aliquidar As Double = Double.Parse(Me.lbDiferencia.Text)

        Me.lbReportadoBanco.Text = FormatNumber(reportado, 2)
        Me.txtDineroReportado.Text = FormatNumber(reportado, 2)

        Dim diferencia As Double = reportado - aliquidar

        Me.lbDiferenciaLiquidar.Text = FormatNumber(diferencia, 2)

        If diferencia = 0 Then
            Me.lbDiferenciaLiquidar.ForeColor = Color.Blue
        Else
            If diferencia > 0 Then
                Me.lbDiferenciaLiquidar.ForeColor = Color.Green
            Else
                Me.lbDiferenciaLiquidar.ForeColor = Color.Red
            End If
        End If


        Return True

    End Function




    Private Sub dgvEntradas_DoubleClick(sender As Object, e As EventArgs) Handles dgvEntradas.DoubleClick

        If getConfirmacion("¿Está seguro que desea ELIMINAR este movimiento?") = True Then
        Else
            Exit Sub
        End If

        Dim id As Integer = 0
        Dim nomcuenta As String = ""
        Dim nodocumento As String = ""
        Dim importe As Double = 0
        Try
            id = CType(Me.dgvEntradas.Item(0, Me.dgvEntradas.CurrentRow.Index).Value, Integer)
            nomcuenta = Me.dgvEntradas.Item(1, Me.dgvEntradas.CurrentRow.Index).Value.ToString
            nodocumento = Me.dgvEntradas.Item(2, Me.dgvEntradas.CurrentRow.Index).Value.ToString
            importe = CType(Me.dgvEntradas.Item(3, Me.dgvEntradas.CurrentRow.Index).Value, Double)
            'MsgBox(id.ToString + " " + nomcuenta + " " + nodocumento + " " + importe.ToString)
            If objBancos.delete_movimientoCuenta(id) = True Then
                Call CargarGridEntradas()
            Else
                MsgBox("No se puede eliminar este movimiento")
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub dgvEntradas_KeyDown(sender As Object, e As KeyEventArgs) Handles dgvEntradas.KeyDown
        If e.KeyCode = Keys.Enter Then
            If getConfirmacion("¿Está seguro que desea ELIMINAR este movimiento?") = True Then
            Else
                Exit Sub
            End If

            Dim id As Integer = 0
            Dim nomcuenta As String = ""
            Dim nodocumento As String = ""
            Dim importe As Double = 0
            Try
                id = CType(Me.dgvEntradas.Item(0, Me.dgvEntradas.CurrentRow.Index).Value, Integer)
                nomcuenta = Me.dgvEntradas.Item(1, Me.dgvEntradas.CurrentRow.Index).Value.ToString
                nodocumento = Me.dgvEntradas.Item(2, Me.dgvEntradas.CurrentRow.Index).Value.ToString
                importe = CType(Me.dgvEntradas.Item(3, Me.dgvEntradas.CurrentRow.Index).Value, Double)
                'MsgBox(id.ToString + " " + nomcuenta + " " + nodocumento + " " + importe.ToString)
                If objBancos.delete_movimientoCuenta(id) = True Then
                    Call CargarGridEntradas()
                Else
                    MsgBox("No se puede eliminar este movimiento")
                End If
            Catch ex As Exception

            End Try
        End If
        If e.KeyCode = Keys.I Then
            Dim id As Integer = 0
            id = CType(Me.dgvEntradas.Item(0, Me.dgvEntradas.CurrentRow.Index).Value, Integer)
            objBancos.rptBoletaMovimiento(id)
        End If

    End Sub

    Private Sub dgvSalidas_DoubleClick(sender As Object, e As EventArgs) Handles dgvSalidas.DoubleClick

        If getConfirmacion("¿Está seguro que desea ELIMINAR este movimiento?") = True Then
        Else
            Exit Sub
        End If

        Dim id As Integer = 0
        Dim nomcuenta As String = ""
        Dim nodocumento As String = ""
        Dim importe As Double = 0
        Try
            id = CType(Me.dgvSalidas.Item(0, Me.dgvSalidas.CurrentRow.Index).Value, Integer)
            nomcuenta = Me.dgvSalidas.Item(1, Me.dgvSalidas.CurrentRow.Index).Value.ToString
            nodocumento = Me.dgvSalidas.Item(2, Me.dgvSalidas.CurrentRow.Index).Value.ToString
            importe = CType(Me.dgvSalidas.Item(3, Me.dgvSalidas.CurrentRow.Index).Value, Double)
            'MsgBox(id.ToString + " " + nomcuenta + " " + nodocumento + " " + importe.ToString)

            If objBancos.delete_movimientoCuenta(id) = True Then
                Call CargarGridSalidas()
            Else
                MsgBox("No se puede eliminar este movimiento")
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub dgvSalidas_KeyDown(sender As Object, e As KeyEventArgs) Handles dgvSalidas.KeyDown
        If e.KeyCode = Keys.Enter Then
            If getConfirmacion("¿Está seguro que desea ELIMINAR este movimiento?") = True Then
            Else
                Exit Sub
            End If

            Dim id As Integer = 0
            Dim nomcuenta As String = ""
            Dim nodocumento As String = ""
            Dim importe As Double = 0
            Try
                id = CType(Me.dgvSalidas.Item(0, Me.dgvSalidas.CurrentRow.Index).Value, Integer)
                nomcuenta = Me.dgvSalidas.Item(1, Me.dgvSalidas.CurrentRow.Index).Value.ToString
                nodocumento = Me.dgvSalidas.Item(2, Me.dgvSalidas.CurrentRow.Index).Value.ToString
                importe = CType(Me.dgvSalidas.Item(3, Me.dgvSalidas.CurrentRow.Index).Value, Double)
                'MsgBox(id.ToString + " " + nomcuenta + " " + nodocumento + " " + importe.ToString)
                If objBancos.delete_movimientoCuenta(id) = True Then
                    Call CargarGridSalidas()
                Else
                    MsgBox("No se puede eliminar este movimiento")
                End If
            Catch ex As Exception

            End Try
        End If
        If e.KeyCode = Keys.I Then
            Dim id As Integer = 0
            id = CType(Me.dgvSalidas.Item(0, Me.dgvSalidas.CurrentRow.Index).Value, Integer)
            objBancos.rptBoletaMovimiento(id)
        End If

    End Sub






    Private Sub dgvCredito_KeyDown(sender As Object, e As KeyEventArgs) Handles dgvCredito.KeyDown
        If e.KeyCode = Keys.Enter Then

            If getConfirmacion("¿Está seguro que desea convertir esa FACTURA A CONTADO?") = True Then
            Else
                Exit Sub
            End If

            Dim coddoc As String = ""
            Dim correlativo As Double = 0
            Dim importe As Double = 0

            Try
                coddoc = Me.dgvCredito.Item(0, Me.dgvCredito.CurrentRow.Index).Value.ToString
                correlativo = CType(Me.dgvCredito.Item(1, Me.dgvCredito.CurrentRow.Index).Value, Double)
                importe = CType(Me.dgvCredito.Item(3, Me.dgvCredito.CurrentRow.Index).Value, Double)
                Dim objcxc As New ClassCxc
                If objcxc.setCoddocContado(coddoc, correlativo, importe) = True Then
                    Call getDataContadoCredito()
                Else
                    MsgBox("No se pudo pasar este documento a CONTADO")
                End If

            Catch ex As Exception
                MsgBox("No se pudo asignar este documento")
            End Try

        End If
    End Sub

    Private Sub dgvCredito_DoubleClick(sender As Object, e As EventArgs) Handles dgvCredito.DoubleClick
        If getConfirmacion("¿Está seguro que desea convertir esa FACTURA A CONTADO?") = True Then
        Else
            Exit Sub
        End If

        Dim coddoc As String = ""
        Dim correlativo As Double = 0
        Dim importe As Double = 0

        Try
            coddoc = Me.dgvCredito.Item(0, Me.dgvCredito.CurrentRow.Index).Value.ToString
            correlativo = CType(Me.dgvCredito.Item(1, Me.dgvCredito.CurrentRow.Index).Value, Double)
            importe = CType(Me.dgvCredito.Item(3, Me.dgvCredito.CurrentRow.Index).Value, Double)
            Dim objcxc As New ClassCxc
            If objcxc.setCoddocContado(coddoc, correlativo, importe) = True Then
                Call getDataContadoCredito()
            Else
                MsgBox("No se pudo pasar este documento a CONTADO")
            End If

        Catch ex As Exception
            MsgBox("No se pudo asignar este documento")
        End Try
    End Sub

    Private Sub btnAgregarCredito_Click(sender As Object, e As EventArgs) Handles btnAgregarCredito.Click
        Me.FlyotPanelContado.ShowPopup()
    End Sub

    Private Sub btnAtrasContado_Click(sender As Object, e As EventArgs) Handles btnAtrasContado.Click
        Me.FlyotPanelContado.HidePopup()
    End Sub

    Dim drwcontado As DataRow
    Private Sub GridViewContado_focusedRowChanged(sender As Object, e As DevExpress.XtraGrid.Views.Base.focusedRowChangedEventArgs) Handles GridViewContado.focusedRowChanged
        drwcontado = Nothing
        Try
            drwcontado = Me.GridViewContado.GetfocusedDataRow
        Catch ex As Exception

        End Try

    End Sub

    Private Sub GridViewContado_KeyDown(sender As Object, e As KeyEventArgs) Handles GridViewContado.KeyDown
        If e.KeyCode = Keys.Enter Then
            If drwcontado IsNot Nothing Then


                If getConfirmacion("¿Está seguro que desea convertir esa FACTURA A CRÉDITO?") = True Then
                Else
                    Exit Sub
                End If

                'obtiene el abono de un inputbox
                Dim abono As Double = 0

                Dim ab As String = InputBox("Escriba el monto abonado (si lo hay)", "", "0")
                If IsNumeric(ab) Then
                    abono = Double.Parse(ab)
                Else
                    abono = 0
                End If

                'If Double.Parse(ab) >= 0 Then
                'abono = Double.Parse(ab)
                'Else
                'abono = 0
                'End If


                Dim coddoc As String = ""
                Dim correlativo As Double = 0
                Dim importe As Double = 0

                Try
                    coddoc = drwcontado.Item(0).ToString 'Me.dgvContado.Item(0, Me.dgvContado.CurrentRow.Index).Value.ToString
                    correlativo = Double.Parse(drwcontado.Item(1))  'CType(Me.dgvContado.Item(1, Me.dgvContado.CurrentRow.Index).Value, Double)
                    importe = Double.Parse(drwcontado.Item(3))  'CType(Me.dgvContado.Item(3, Me.dgvContado.CurrentRow.Index).Value, Double)

                    Dim objcxc As New ClassCxc
                    If objcxc.setCoddocCredito(coddoc, correlativo, importe, abono) = True Then
                        Call getDataContadoCredito()
                    Else
                        MsgBox("No se pudo pasar este documento a CRÉDITO")
                    End If

                Catch ex As Exception
                    MsgBox("No se pudo asignar este documento")
                End Try


            Else
                MsgBox("Seleccione un documento válido")

            End If


        End If
    End Sub

    Private Sub GridViewContado_DoubleClick(sender As Object, e As EventArgs) Handles GridViewContado.DoubleClick

        If drwcontado IsNot Nothing Then


            If getConfirmacion("¿Está seguro que desea convertir esa FACTURA A CRÉDITO?") = True Then
            Else
                Exit Sub
            End If

            'obtiene el abono de un inputbox
            Dim abono As Double = 0

            Dim ab As String = InputBox("Escriba el monto abonado (si lo hay)", "", "0")
            If IsNumeric(ab) Then
                abono = Double.Parse(ab)
            Else
                abono = 0
            End If

            'If Double.Parse(ab) >= 0 Then
            'abono = Double.Parse(ab)
            'Else
            'abono = 0
            'End If


            Dim coddoc As String = ""
                Dim correlativo As Double = 0
                Dim importe As Double = 0

                Try
                    coddoc = drwcontado.Item(0).ToString 'Me.dgvContado.Item(0, Me.dgvContado.CurrentRow.Index).Value.ToString
                    correlativo = Double.Parse(drwcontado.Item(1))  'CType(Me.dgvContado.Item(1, Me.dgvContado.CurrentRow.Index).Value, Double)
                    importe = Double.Parse(drwcontado.Item(3))  'CType(Me.dgvContado.Item(3, Me.dgvContado.CurrentRow.Index).Value, Double)


                    Dim objcxc As New ClassCxc
                    If objcxc.setCoddocCredito(coddoc, correlativo, importe, abono) = True Then
                        Call getDataContadoCredito()
                    Else
                        MsgBox("No se pudo pasar este documento a CRÉDITO")
                    End If

                Catch ex As Exception
                    MsgBox("No se pudo asignar este documento")
                End Try


            Else
                MsgBox("Seleccione un documento válido")

        End If


    End Sub


End Class

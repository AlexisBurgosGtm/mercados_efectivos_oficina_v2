

Imports System.Data.SqlClient
Imports System.Threading.Tasks
Imports DevExpress.XtraBars.Docking2010.Customization
Imports DevExpress.XtraGrid.Views.Tile
Imports DevExpress.XtraGrid.Views.Tile.ViewInfo

Public Class view_facturacion

    Private Sub view_facturacion_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'pongo los datetimepicker con la fecha del día
        Me.txtVentasFecha.DateTime = Today.Date
        Me.txtFechaVencimiento.DateTime = Me.txtVentasFecha.DateTime

        'cargo el nombre GENERAL en codembarque en ventas
        Me.txtVentasCodEmbarque.Text = "GENERAL"
        SelectedForm = "VENTAS"


        '----------------------------------------
        '------- CARGA EL TIPO PRECIO -----------

        Dim tblPrecios As New DataTable
        With tblPrecios.Columns
            .Add("TIPO", GetType(String))
            .Add("NOMBRE", GetType(String))
        End With
        With tblPrecios.Rows
            .Add(New Object() {"PUBLICO", "PRECIO C"})
            .Add(New Object() {"MAYOREO C", "PRECIO B"})
            .Add(New Object() {"MAYOREO B", "PRECIO A"})
            .Add(New Object() {"MAYOREO A", "MAYORISTA"})
        End With
        With Me.lbVentasTipoPrecio
            .DataSource = tblPrecios
            .ValueMember = "TIPO"
            .DisplayMember = "NOMBRE"
        End With

        '------- CARGA EL TIPO PRECIO -----------
        '----------------------------------------



        Call getCajas()
        Call CargarComboboxVendedores()
        Call getComboTipoProd()
        'OCUPA EL PRIMER INDEX DE TIPO PROD
        Me.cmbVentasTipoProd.SelectedIndex = 0

        Call fcn_ControladoresTemporales("VENTAS")

        Call fcn_CargarCorrelativoVentas()


        Call fcn_CargarGridTempVentas()
        Call fcn_CargarTotalVenta(GlobalCoddoc, Double.Parse(Me.txtVentasCorrelativo.Text))

        Call CargarDGVListaProductos(1)

        If Me.cmbVentasCaja.SelectedIndex >= 0 Then
            Me.cmbVentasCaja.SelectedValue = GlobalSelectedCodCaja
        Else

            MsgBox("Importante, esta venta no se registrará en ninguna caja, primero debe abrir una caja para poder operar")
            Call NAVEGAR("CORTECAJA")
        End If

        Me.txtFechaVencimiento.Visible = False
        Me.lbVentasTipoPrecio.SelectedValue = "PUBLICO"

        'carga los selectores de mes y año en la lista de documentos
        Dim objT As New ClassTipoDocumentos(GlobalEmpNit)
        With Me.cmbMesFac
            .DataSource = objT.tblMeses
            .DisplayMember = "DESMES"
            .ValueMember = "CODMES"
            .SelectedValue = Today.Month
        End With
        With Me.cmbAnioFac
            .DataSource = objT.tblAnio
            .ValueMember = "CODIGO"
            .DisplayMember = "CODIGO"
            .SelectedValue = Today.Year
        End With





    End Sub



    Private Sub fcn_ActualizarCorrelativo()
        'Call AbrirConexionSql()
        Using cn As New SqlConnection(strSqlConectionString)
            If cn.State <> ConnectionState.Open Then
                cn.Open()
            End If

            Dim SQL As String
            SQL = "UPDATE TIPODOCUMENTOS SET CORRELATIVO=" & (Double.Parse(Me.txtVentasCorrelativo.Text) + 1) & " WHERE EMPNIT='" & GlobalEmpNit & "' AND CODDOC='" & Me.cmbVentasCoddoc.SelectedValue.ToString & "'"

            Dim cmd As New SqlCommand(SQL, cn)
            cmd.ExecuteNonQuery()
            cmd.Dispose()

        End Using

        'cn.Close()
    End Sub


    Private Sub btnVentasPse_Click(sender As Object, e As EventArgs) Handles btnVentasPse.Click
        If FlyoutDialog.Show(Me.ParentForm, New viewItemSinExistencia(Double.Parse(Me.txtVentasCorrelativo.Text))) = DialogResult.OK Then
            Call fcn_CargarGridTempVentas()
            Call DobleCargarTotalFactura()
        End If
    End Sub


    Private Sub btnVentasBuscarEmbarque_Click(sender As Object, e As EventArgs) Handles btnVentasBuscarEmbarque.Click

        If FlyoutDialog.Show(Me.ParentForm, New view_Embarques_lista) = DialogResult.OK Then
            Me.txtVentasCodEmbarque.Text = GlobalSelectedCodEmbarque
        End If

    End Sub

    Private Sub cmbVentasCoddoc_KeyDown(sender As Object, e As KeyEventArgs) Handles cmbVentasCoddoc.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.txtVentasNitClie.select()
        End If
    End Sub

    Private Sub DobleCargarTotalFactura()

        Call fcn_CargarTotalVenta(GlobalCoddoc, Double.Parse(Me.txtVentasCorrelativo.Text))

    End Sub

    Private Sub fcn_CargarTotalVenta(ByVal CODDOC As String, ByVal CORRELATIVO As Double)

        'Call AbrirConexionSql()
        Using cn As New SqlConnection(strSqlConectionString)
            If cn.State <> ConnectionState.Open Then
                cn.Open()
            End If

            'variables para almacenar los totales
            Dim stCosto, stVenta As String
            stCosto = "0.00"
            stVenta = "0.00"
            Dim stExento As Double = 0

            Try

                Dim SQL As String
                SQL = "SELECT SUM(TEMP_VENTAS.TOTALPRECIO) AS TOTAL, 
                        SUM(TEMP_VENTAS.TOTALCOSTO) AS COSTOT, 
                        SUM(TEMP_VENTAS.EXENTO) AS TOTALEXENTO
                            FROM TEMP_VENTAS
                            WHERE (TEMP_VENTAS.EMPNIT = '" & GlobalEmpNit & "') 
                            AND (TEMP_VENTAS.CODDOC = '" & Me.cmbVentasCoddoc.SelectedValue.ToString & "')
                            "

                Dim cmd As New SqlCommand(SQL, cn)
                Dim dr As SqlDataReader
                dr = cmd.ExecuteReader
                dr.Read()
                Try
                    If dr.HasRows Then
                        stCosto = FormatNumber(dr(1), 2).ToString
                        stVenta = FormatNumber(dr(0), 2).ToString
                        stExento = Double.Parse(dr(2))
                    End If
                Catch ex As Exception
                    stCosto = "0.00"
                    stVenta = "0.00"
                    stExento = 0
                End Try


                dr.Close()
                cmd.Dispose()


            Catch ex As Exception
                MsgBox(ex.ToString)
                Call Form1.Mensaje("No se pudo cargar el total del documento")

            End Try

            Me.LbTotalVenta.Text = stVenta
            Me.LbTotalCosto.Text = stCosto
            Me.lbVentasTotalExento.Text = stExento


            'bloquea o desbloquea la fecha del documento según sea el caso
            If Double.Parse(Me.LbTotalVenta.Text) > 0 Then
                Me.txtVentasFecha.Enabled = False
                Me.cmbVentasCoddoc.Enabled = False
            Else
                Me.txtVentasFecha.Enabled = True
                Me.cmbVentasCoddoc.Enabled = True
            End If


        End Using
    End Sub


    Private Sub getCajas()
        Dim objC As New classCorteCaja
        With Me.cmbVentasCaja
            .DataSource = Nothing
            .DataSource = objC.getCajas(1)
            .ValueMember = "CODCAJA"
            .DisplayMember = "DESCAJA"
        End With

    End Sub

    Private Sub CargarComboboxVendedores()


        Dim ObjEmpleados As New ClassEmpleados
        Dim tblVend As New DataTable

        'blVend = ObjEmpleados.tblListaEmpleados(GlobalEmpNit)
        tblVend = ObjEmpleados.tblListaEmpleadosTipo(GlobalEmpNit, 3)

        'VENDEDORES EN VENTAS
        With Me.cmbVentasVendedor
            .DataSource = tblVend
            .DisplayMember = "NOMEMP"
            .ValueMember = "CODEMP"
        End With



    End Sub

    Private Sub getComboTipoProd()
        Dim obPr As New ClassProductos

        Try

            With Me.cmbVentasTipoProd
                .DataSource = obPr.tblTipoProd("VENTAS")
                .ValueMember = "TIPO"
                .DisplayMember = "DESC"
                .SelectedValue = GlobalTipoProd
            End With

            Me.cmbVentasTipoProd.AutoCompleteMode = AutoCompleteMode.SuggestAppend
            Me.cmbVentasTipoProd.AutoCompleteSource = AutoCompleteSource.ListItems

        Catch ex As Exception
            'MsgBox("Error al cargar tipo producto. Error: " + ex.ToString)
        End Try


    End Sub

    Public Sub fcn_CargarCorrelativoVentas()
        'Call AbrirConexionSql()
        Using cn As New SqlConnection(strSqlConectionString)
            If cn.State <> ConnectionState.Open Then
                cn.Open()
            End If

            Dim SQL As String
            Select Case SelectedForm
                Case "VENTAS"
                    SQL = "SELECT CORRELATIVO FROM TIPODOCUMENTOS WHERE EMPNIT='" & GlobalEmpNit & "' AND CODDOC='" & GlobalCoddoc & "'"
                Case "ENVIOS"
                    SQL = "SELECT CORRELATIVO FROM TIPODOCUMENTOS WHERE EMPNIT='" & GlobalEmpNit & "' AND CODDOC='" & GlobalCoddocENVIOS & "'"
                Case "COTIZACIONES"
                    SQL = "SELECT CORRELATIVO FROM TIPODOCUMENTOS WHERE EMPNIT='" & GlobalEmpNit & "' AND CODDOC='" & GlobalCoddocCOTIZ & "'"
            End Select
            Dim cmd As New SqlCommand(SQL, cn)
            Dim dr As SqlDataReader
            dr = cmd.ExecuteReader
            dr.Read()

            Try
                If dr.HasRows Then
                    Select Case SelectedForm
                        Case "VENTAS"
                            Me.txtVentasCorrelativo.Text = dr(0).ToString
                        Case "ENVIOS"
                            Me.txtVentasCorrelativo.Text = dr(0).ToString
                        Case "COTIZACIONES"
                            Me.txtVentasCorrelativo.Text = dr(0).ToString
                    End Select
                End If
            Catch ex As Exception
                Select Case SelectedForm
                    Case "VENTAS"
                        Me.txtVentasCorrelativo.Text = 0
                    Case "ENVIOS"
                        Me.txtVentasCorrelativo.Text = 0
                    Case "COTIZACIONES"
                        Me.txtVentasCorrelativo.Text = 0

                End Select
            End Try
            dr.Close()
            cmd.Dispose()
        End Using
        'cn.Close()

    End Sub



    Private Sub cmbVentasCoddoc_Leave(sender As Object, e As EventArgs) Handles cmbVentasCoddoc.Leave
        Select Case SelectedForm
            Case "VENTAS"
                GlobalCoddoc = Me.cmbVentasCoddoc.SelectedValue.ToString
                GoTo Cargar
            Case "ENVIOS"
                GlobalCoddocENVIOS = Me.cmbVentasCoddoc.SelectedValue.ToString
                GoTo Cargar
            Case "COTIZACIONES"
                GlobalCoddocCOTIZ = Me.cmbVentasCoddoc.SelectedValue.ToString
                GoTo Cargar
            Case "COMPRAS"

        End Select

        Exit Sub

Cargar:
        Call fcn_CargarCorrelativoVentas()

        Call fcn_CargarGridTempVentas()

    End Sub

    'VACIA TODOS LOS ITEMS DE LA FACTURA
    Private Sub btnVentasVaciarDoc_Click(sender As Object, e As EventArgs) Handles btnVentasVaciarDoc.Click
        If Confirmacion("¿Está seguro que desea Vaciar TODOS los productos de este Documento?", Me.ParentForm) = True Then
            Dim objVentas As New classVentas(GlobalEmpNit, GlobalCoddoc, Double.Parse(Me.txtVentasCorrelativo.Text))
            If objVentas.VaciarDocumentoTemp() = True Then
                Call CargarDGVListaProductos(1)
                Call fcn_CargarGridTempVentas()
                Call fcn_CargarTotalVenta(GlobalCoddoc, Double.Parse(Me.txtVentasCorrelativo.Text))

                Me.txtVentasCodProd.select()
            Else
                Call Aviso("No se vació el documento", "Motivo: " & GlobalDesError, Me.ParentForm)
            End If

        End If
    End Sub

    Private Async Sub CargarDGVListaProductos(ByVal NoFiltro As Integer) 'carga el dgv tanto en ventas como en movimientos inventario

        Dim strErrores As String = ""
        Try
            Dim tbl As New DataTable()
            tbl.Columns.Add("CODPROD", GetType(String))
            tbl.Columns.Add("CODPROD2", GetType(String))
            tbl.Columns.Add("DESPROD", GetType(String))
            tbl.Columns.Add("DESPROD2", GetType(String))
            tbl.Columns.Add("DESPROD3", GetType(String))
            tbl.Columns.Add("UXC", GetType(Integer))
            tbl.Columns.Add("CODMEDIDA", GetType(String))
            tbl.Columns.Add("EQUIVALE", GetType(Integer))
            tbl.Columns.Add("COSTO", GetType(Double))
            tbl.Columns.Add("PRECIO", GetType(Double))
            tbl.Columns.Add("CODMARCA", GetType(Integer))
            tbl.Columns.Add("DESMARCA", GetType(String))
            tbl.Columns.Add("CODCLAUNO", GetType(Integer))
            tbl.Columns.Add("DESCLAUNO", GetType(String))
            tbl.Columns.Add("CODCLADOS", GetType(Integer))
            tbl.Columns.Add("DESCLADOS", GetType(String))
            tbl.Columns.Add("EXISTENCIA", GetType(Double))
            tbl.Columns.Add("PRECIOQ", GetType(String))
            tbl.Columns.Add("NF", GetType(Integer))
            tbl.Columns.Add("EXENTO", GetType(Integer))

            'DETERMINA EL TIPO DE PRECIO SEGÚN CLIENTE
            Dim tipoprecio As String
            Select Case Me.lbVentasTipoPrecio.SelectedValue.ToString
                Case "PUBLICO"
                    tipoprecio = "PRECIOS.PRECIO"
                Case "MAYOREO A"
                    tipoprecio = "PRECIOS.MAYOREOA"
                Case "MAYOREO B"
                    tipoprecio = "PRECIOS.MAYOREOB"
                Case "MAYOREO C"
                    tipoprecio = "PRECIOS.MAYOREOC"
                Case Else
                    tipoprecio = "PRECIOS.PRECIO"

            End Select


            Dim Filtro As String
            Filtro = Me.txtVentasFiltro.Text


            Dim sql As String

            Dim selectfrom As String
            selectfrom = "SELECT 
                                PRODUCTOS.CODPROD, PRODUCTOS.CODPROD2, PRODUCTOS.DESPROD, PRODUCTOS.DESPROD2, PRODUCTOS.DESPROD3, PRODUCTOS.UXC, 
                                PRECIOS.CODMEDIDA, PRECIOS.EQUIVALE, PRECIOS.COSTO, " + tipoprecio + ", 
                                PRODUCTOS.CODMARCA, MARCAS.DESMARCA, PRODUCTOS.CODCLAUNO, CLASIFICACIONUNO.DESCLAUNO, PRODUCTOS.CODCLADOS, CLASIFICACIONDOS.DESCLADOS, 
                                CASE WHEN PRODUCTOS.TIPOPROD='S'THEN 0 ELSE INVSALDO.SALDO END AS SALDO, 
                                PRODUCTOS.NF, PRODUCTOS.EXENTO
                            FROM
                                INVSALDO RIGHT OUTER JOIN PRECIOS RIGHT OUTER JOIN MARCAS RIGHT OUTER JOIN CLASIFICACIONDOS RIGHT OUTER JOIN
                                PRODUCTOS ON CLASIFICACIONDOS.EMPNIT = PRODUCTOS.EMPNIT AND CLASIFICACIONDOS.CODCLADOS = PRODUCTOS.CODCLADOS LEFT OUTER JOIN
                                CLASIFICACIONUNO ON PRODUCTOS.EMPNIT = CLASIFICACIONUNO.EMPNIT AND PRODUCTOS.CODCLAUNO = CLASIFICACIONUNO.CODCLAUNO ON MARCAS.EMPNIT = PRODUCTOS.EMPNIT AND 
                                MARCAS.CODMARCA = PRODUCTOS.CODMARCA ON PRECIOS.CODPROD = PRODUCTOS.CODPROD AND PRECIOS.EMPNIT = PRODUCTOS.EMPNIT ON INVSALDO.EMPNIT = PRODUCTOS.EMPNIT AND 
                                INVSALDO.CODPROD = PRODUCTOS.CODPROD
                            WHERE "


            Select Case NoFiltro
                Case 0 'todos
                    sql = selectfrom & "(INVSALDO.ANIO = @ANIO) AND (INVSALDO.MES = @MES) AND (PRODUCTOS.EMPNIT = @EMPNIT) AND (PRODUCTOS.HABILITADO = 'SI') AND (PRODUCTOS.TIPOPROD=@TP) ORDER BY PRODUCTOS.DESPROD"
                Case 1 'todos
                    sql = selectfrom & "(INVSALDO.ANIO = @ANIO) AND (INVSALDO.MES = @MES) AND (PRODUCTOS.EMPNIT = @EMPNIT) AND (PRODUCTOS.HABILITADO = 'SI') AND (PRODUCTOS.TIPOPROD=@TP) ORDER BY PRODUCTOS.DESPROD"

                Case 2 'por descripcion
                    sql = selectfrom & "(PRODUCTOS.DESPROD LIKE @FILTRO) AND (PRODUCTOS.EMPNIT = @EMPNIT) AND (INVSALDO.ANIO = @ANIO) AND (INVSALDO.MES = @MES) AND (PRODUCTOS.HABILITADO = 'SI') AND (PRODUCTOS.TIPOPROD=@TP) ORDER BY PRODUCTOS.DESPROD"

                Case 3 'por componente
                    sql = selectfrom & "(PRODUCTOS.DESPROD2 LIKE @FILTRO) AND (PRODUCTOS.EMPNIT = @EMPNIT) AND (INVSALDO.ANIO = @ANIO) AND (INVSALDO.MES = @MES) AND (PRODUCTOS.HABILITADO = 'SI') AND (PRODUCTOS.TIPOPROD=@TP) ORDER BY PRODUCTOS.DESPROD"

                Case 4 'por uso
                    sql = selectfrom & "(PRODUCTOS.DESPROD3 LIKE @FILTRO) AND (PRODUCTOS.EMPNIT = @EMPNIT) AND (INVSALDO.ANIO = @ANIO) AND (INVSALDO.MES = @MES) AND (PRODUCTOS.HABILITADO = 'SI') AND (PRODUCTOS.TIPOPROD=@TP) ORDER BY PRODUCTOS.DESPROD"

                Case 5 'por marca
                    sql = selectfrom & "(MARCAS.DESMARCA LIKE @FILTRO) AND (PRODUCTOS.EMPNIT = @EMPNIT) AND (INVSALDO.ANIO = @ANIO) AND (INVSALDO.MES = @MES) AND (PRODUCTOS.HABILITADO='SI') AND (PRODUCTOS.TIPOPROD=@TP) ORDER BY PRODUCTOS.DESPROD"
            End Select



            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand(sql, cn)
                cmd.Parameters.AddWithValue("@EMPNIT", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@ANIO", GlobalAnioProceso) 'Integer.Parse(Me.cmdAnioProceso.Text))
                cmd.Parameters.AddWithValue("@MES", GlobalMesProceso) 'Integer.Parse(Me.cmdMesProceso.SelectedValue))
                cmd.Parameters.AddWithValue("@TP", Me.cmbVentasTipoProd.SelectedValue.ToString)

                If NoFiltro > 1 Then
                    cmd.Parameters.AddWithValue("@FILTRO", "%" & Filtro & "%")
                End If

                Dim dr As SqlDataReader
                dr = cmd.ExecuteReader

                Do While dr.Read
                    Try
                        tbl.Rows.Add(New Object() {
                                dr(0).ToString,'CODPROD -
                                dr(1).ToString,'CODPROD2 -
                                dr(2).ToString,'DESPROD - 
                                dr(3).ToString,'DESPROD2 -
                                dr(4).ToString,'DESPROD3 -
                                Integer.Parse(dr(5).ToString),'UXC -
                                dr(6).ToString,'CODMEDIDA -
                                Integer.Parse(dr(7).ToString),'EQUIVALE - 
                                FormatNumber(Double.Parse(dr(8).ToString), 2),'COSTO -
                                FormatNumber(Double.Parse(dr(9).ToString), 2),'PRECIO -
                                Integer.Parse(dr(10).ToString),'CODMARCA -
                                dr(11).ToString,'DESMARCA -
                                Integer.Parse(dr(12).ToString),'CODCLAUNO -
                                dr(13).ToString,'DESCLAUNO -
                                Integer.Parse(dr(14).ToString),'CODCLADOS -
                                dr(15).ToString,'DESCLADOS -
                                Double.Parse(dr(16).ToString),'SALDO -
                                FormatCurrency(dr(9)).ToString(),
                                Integer.Parse(dr(17)),  'NF
                                Integer.Parse(dr(18))  'EXENTO
                          })
                    Catch ex As Exception
                        'Mensaje("El producto: " & dr(0).ToString & " " & Strings.UCase(dr(2).ToString) & " no ha sido guardado correctamente, vé al catálogo de productos y corrígelo")
                        strErrores = strErrores & " // " & "El producto: " & dr(0).ToString & " " & Strings.UCase(dr(2).ToString) & " no ha sido guardado correctamente"
                    End Try
                Loop

                cn.Close()

                If strErrores.Length = 0 Then
                Else
                    'Form1.Mensaje("Pueden haber productos mal guardados o sin precio, por favor verifica el archivo ErrorLog.exe")
                End If
            End Using


            Me.DGVVentaListaProductos.DataSource = tbl

            If Me.cmbVentasTipoProd.SelectedValue.ToString = "S" Then
            Else
                Call MostrarPintarColorExistencias()
                ' PARA MOSTRAR LOS PRODUCTOS QUE NO SE FACTURAN
                For Each Row As DataGridViewRow In Me.DGVVentaListaProductos.Rows
                    Select Case Integer.Parse(Row.Cells("NF").Value)
                        Case 0 'blanco normal

                        Case 1 ' amarillo
                            Row.DefaultCellStyle.BackColor = Color.Yellow
                        Case 2 'verde
                            Row.DefaultCellStyle.BackColor = Color.GreenYellow
                        Case 3 'azul
                            Row.DefaultCellStyle.BackColor = Color.CadetBlue
                        Case 4 'cafes
                            Row.DefaultCellStyle.BackColor = Color.SaddleBrown
                        Case 5 'morado
                            Row.DefaultCellStyle.BackColor = Color.MediumPurple
                        Case Else

                    End Select
                    'If Integer.Parse(Row.Cells("NF").Value) = 1 Then
                    'Row.DefaultCellStyle.BackColor = Color.Yellow
                    'End If
                Next
            End If

            Me.DGVVentaListaProductos.select()

        Catch ex As Exception
            GlobalDesError = ex.ToString
            'MsgBox(ex.ToString)
            'Form1.Mensaje("Tengo problemas para cargar la lista de productos")
        End Try



    End Sub

    ' VERIFICA EL NIVEL DE USUARIO PARA MOSTRAR LAS EXISTENCIAS / VENTAS,COTIZ,PEDIDOS
    Private Sub MostrarPintarColorExistencias()

        Me.DGVVentaListaProductos.Columns.Item(5).Visible = True
        For Each Row As DataGridViewRow In Me.DGVVentaListaProductos.Rows
            If Double.Parse(Row.Cells("EXISTENCIA").Value) <= 0 Then
                Row.DefaultCellStyle.BackColor = Color.LightSalmon
            End If
        Next

    End Sub



    Private Sub fcn_CargarGridTempVentas()

        Dim tbl As New DataTable()
        tbl.Columns.Add("ID", GetType(Integer))
        tbl.Columns.Add("CODPROD", GetType(String))
        tbl.Columns.Add("DESPROD", GetType(String))
        tbl.Columns.Add("CODMEDIDA", GetType(String))
        tbl.Columns.Add("CANTIDAD", GetType(Double))
        tbl.Columns.Add("PRECIO", GetType(Double))
        tbl.Columns.Add("StPRECIO", GetType(String))
        tbl.Columns.Add("TOTALPRECIO", GetType(Double))
        tbl.Columns.Add("StTOTALPRECIO", GetType(String))
        tbl.Columns.Add("TOTALUNIDADES", GetType(Double))
        tbl.Columns.Add("StCOSTO", GetType(String))
        tbl.Columns.Add("StTOTALCOSTO", GetType(String))
        tbl.Columns.Add("TOTALUNIDADESBONIF", GetType(Double))
        tbl.Columns.Add("ValTotalCosto", GetType(Double))
        tbl.Columns.Add("ValTotalPrecio", GetType(Double))


        SelectedForm = "VENTAS"

        Using cn As New SqlConnection(strSqlConectionString)
            If cn.State <> ConnectionState.Open Then
                cn.Open()
            End If

            'SE SELECCIONA SI CARGARÁ LA VENTA O LA COMPRA
            Dim SQL As String

            SQL = "SELECT TEMP_VENTAS.ID, TEMP_VENTAS.CODPROD, 
                    TEMP_VENTAS.DESPROD, TEMP_VENTAS.CODMEDIDA, 
                    TEMP_VENTAS.CANTIDAD, TEMP_VENTAS.PRECIO, 
                    TEMP_VENTAS.TOTALPRECIO, TEMP_VENTAS.TOTALUNIDADES, 
                    TEMP_VENTAS.COSTO, TEMP_VENTAS.TOTALCOSTO, 
                    TEMP_VENTAS.TOTALBONIF
                            FROM TEMP_VENTAS  
                            WHERE (TEMP_VENTAS.EMPNIT = '" & GlobalEmpNit & "') 
                                AND (TEMP_VENTAS.CODDOC = '" & Me.cmbVentasCoddoc.SelectedValue.ToString & "') 
                            ORDER BY TEMP_VENTAS.ID DESC"

            Dim cmd As New SqlCommand(SQL, cn)

            Dim dr As SqlDataReader
            dr = cmd.ExecuteReader
            Do While dr.Read
                tbl.Rows.Add(New Object() {
                             Integer.Parse(dr(0).ToString),
                             dr(1).ToString,
                             dr(2).ToString,
                             dr(3).ToString,
                             Double.Parse(dr(4).ToString),
                             Double.Parse(dr(5).ToString),
                             FormatCurrency(dr(5)).ToString,
                             Double.Parse(dr(6).ToString),
                             FormatCurrency(dr(6)).ToString,
                             Double.Parse(dr(7).ToString),
                             FormatCurrency(dr(8)).ToString,
                             FormatCurrency(dr(9)).ToString,
                             Double.Parse(dr(10).ToString),
                             Double.Parse(dr(8)),
                            Double.Parse(dr(9))
                             })
            Loop
            dr.Close()
            cmd.Dispose()
        End Using


        Me.GridVentasTempProductos.DataSource = tbl

        TryCast(Me.TileViewTempProductos.TileTemplate(0), TileViewItemElement).Column = Me.TileViewTempProductos.Columns("CODPROD")
        TryCast(Me.TileViewTempProductos.TileTemplate(1), TileViewItemElement).Column = Me.TileViewTempProductos.Columns("DESPROD")
        TryCast(Me.TileViewTempProductos.TileTemplate(6), TileViewItemElement).Column = Me.TileViewTempProductos.Columns("CODMEDIDA")
        TryCast(Me.TileViewTempProductos.TileTemplate(3), TileViewItemElement).Column = Me.TileViewTempProductos.Columns("CANTIDAD")
        TryCast(Me.TileViewTempProductos.TileTemplate(7), TileViewItemElement).Column = Me.TileViewTempProductos.Columns("StPRECIO")
        TryCast(Me.TileViewTempProductos.TileTemplate(2), TileViewItemElement).Column = Me.TileViewTempProductos.Columns("StTOTALPRECIO")

    End Sub


    Private Sub cmdVentasFiltroDescripcion_Click(sender As Object, e As EventArgs) Handles cmdVentasFiltroDescripcion.Click
        If Me.txtVentasFiltro.Text <> "" Then
            Call CargarDGVListaProductos(2)
        End If
    End Sub

    Private Sub cmdVentasFiltroDescripcion2_Click(sender As Object, e As EventArgs) Handles cmdVentasFiltroDescripcion2.Click
        If Me.txtVentasFiltro.Text <> "" Then
            Call CargarDGVListaProductos(3)
        End If
    End Sub

    Private Sub cmdVentasDescripcion3_Click(sender As Object, e As EventArgs) Handles cmdVentasFiltroDescripcion3.Click
        If Me.txtVentasFiltro.Text <> "" Then
            Call CargarDGVListaProductos(4)
        End If
    End Sub

    Private Sub cmdVentasFiltroMarca_Click(sender As Object, e As EventArgs) Handles cmdVentasFiltroMarca.Click
        If Me.txtVentasFiltro.Text <> "" Then
            Call CargarDGVListaProductos(5)
        End If
    End Sub

    Private Sub TileViewTempProductos_DoubleClick(sender As Object, e As EventArgs) Handles TileViewTempProductos.DoubleClick
        Dim mouseArgs As MouseEventArgs = TryCast(e, MouseEventArgs)
        Dim hitInfo As TileViewHitInfo = TileViewTempProductos.CalcHitInfo(mouseArgs.Location)

        SelectedForm = "VENTAS"

        If hitInfo.InItem Then
            SelectedCode = Integer.Parse(TileViewTempProductos.GetRowCellValue(hitInfo.RowHandle, "ID").ToString)

            If FlyoutDialog.Show(Me.ParentForm, New viewEditSalesItem(GlobalEmpNit, SelectedCode, Me.cmbVentasCoddoc.SelectedValue.ToString, Double.Parse(Me.txtVentasCorrelativo.Text))) = DialogResult.OK Then

                Me.txtVentasCodProd.Text = ""
                Me.txtVentasCodProd.select()

                Call fcn_CargarGridTempVentas()

                'recarga el total del documento
                Call DobleCargarTotalFactura()

                Me.txtVentasCodProd.select()

            End If

        End If
    End Sub

    Private Sub TileViewTempProductos_focusedRowChanged(sender As Object, e As DevExpress.XtraGrid.Views.Base.focusedRowChangedEventArgs) Handles TileViewTempProductos.focusedRowChanged

        Try
            Dim codigo As String = TileViewTempProductos.GetRowCellValue(e.FocusedRowHandle, "CODPROD").ToString
            Me.txtSelectedExistencia.Text = getExistenciaProd(codigo).ToString
        Catch ex As Exception
            Me.txtSelectedExistencia.Text = "--"
        End Try

    End Sub

    Private Sub txtSelectedExistencia_TextChanged(sender As Object, e As EventArgs) Handles txtSelectedExistencia.TextChanged
        Try
            If Double.Parse(Me.txtSelectedExistencia.Text) <= 0 Then
                Me.txtSelectedExistencia.BackColor = Color.Yellow
            Else
                Me.txtSelectedExistencia.BackColor = Color.White
            End If
        Catch ex As Exception

        End Try
    End Sub



    Dim PedidoTomado As Boolean = False

    Private Sub cmdVentasCobrar_Click(sender As Object, e As EventArgs) Handles cmdVentasCobrar.Click

        SelectedForm = "VENTAS"


        Call fcn_CargarGridTempVentas()

        Call DobleCargarTotalFactura()

        If Me.txtVentasCodCliente.Text <> "" Then

            If Double.Parse(Me.LbTotalVenta.Text) > 0 Then

                'asigna el monto de ventas a la variable global
                VentasTotalVenta = Double.Parse(Me.LbTotalVenta.Text)

                'asigna el codigo de cajas
                VentasCodCaja = CType(Me.cmbVentasCaja.SelectedValue, Integer)

                If Me.txtVentasCodEmbarque.Text <> "" Then
                    GlobalSelectedCodEmbarque = Me.txtVentasCodEmbarque.Text
                Else
                    GlobalSelectedCodEmbarque = "GENERAL"
                    Me.txtVentasCodEmbarque.Text = "GENERAL"
                End If


                'verifica que se haya tomado de un pedido
                If PedidoTomado = False Then
                    If Me.cmbVentasVendedor.SelectedValue > 0 Then

                        If getConfirmacion("¿Está seguro que desea Guardar esta nueva Factura?") = True Then
                        Else
                            Exit Sub
                        End If

                        GlobalCodVend = Integer.Parse(Me.cmbVentasVendedor.SelectedValue)

                        VentasDirEntrega = "SN"
                        VentasObs = "SN"

                        If Me.switchConCre.IsOn = True Then
                            VentasConCre = "CRE"

                        Else
                            VentasConCre = "CON"
                        End If

                        VentasFechaVencimiento = Me.txtFechaVencimiento.DateTime
                        VentasDiasCredito = 0

                        PagoCliente = 0
                        PagoClienteTarjeta = 0
                        PagoRecargoTarjeta = 0

                        Dim totalpagar, totalpagado As Double
                        totalpagar = Double.Parse(Me.LbTotalVenta.Text)
                        totalpagado = 0

                        GlobalCoddocFinal = Me.cmbVentasCoddoc.SelectedValue.ToString
                        GlobalFechaFinal = Me.txtVentasFecha.DateTime
                        GlobalCorrelativoFinal = Double.Parse(Me.txtVentasCorrelativo.Text)


                        Call GuardarVenta()





                    Else
                        Call Aviso("Importante", "Seleccione un vendedor de la lista", Me.ParentForm)
                        Exit Sub
                    End If
                Else
                    Dim control As New UserControlCobrar
                    FlyoutDialog.Show(Me.ParentForm, control)
                End If
            End If
        Else
            Me.txtVentasNitClie.Text = ""
            Call Aviso("Importante", "Seleccione un Cliente o escriba el NIT del mismo", Me.ParentForm)
        End If
    End Sub







    Private Function GuardarVenta() As Boolean
        Dim result As Boolean

        'RECARGA EL CORRELATIVO DEL DOCUMENTO POR CUALQUIER COSA XD
        'CAMBIA EL CODDOC GLOBAL POR EL SELECCIONADO EN EL COMBOBOX
        GlobalCoddoc = GlobalCoddocFinal
        Call fcn_CargarCorrelativoVentas()


        'ESPERA A VER SI HAY VENDEDOR SELECCIONADO
        If Me.cmbVentasVendedor.SelectedIndex >= 0 Then

            Dim stConCre As String
            If VentasConCre = "CON" Then
                stConCre = "CONTADO"
            Else
                stConCre = "CREDITO"
            End If

            If verify_no_docto(Me.cmbVentasCoddoc.SelectedValue.ToString, Double.Parse(Me.txtVentasCorrelativo.Text)) = True Then
                MsgBox("Este número de documento ya existe, por favor verifique")
                Exit Function
            End If

            If SelectedForm = "LISTADOS" Then
                Call Form1.EnviarNotificacionesEmail(0, "Ares te informa: Modificación de Documento", "Se modificó el documento No. " & SelectedCoddoc & " " & Me.txtVentasCorrelativo.Text & " por un valor de " & FormatCurrency(Me.LbTotalVenta.Text) & " usando el usuario " & GlobalNomUsuario)
            End If


            'GUARDA EL REGISTRO EN LA TABLA DE DOCUMENTOS

            If fcn_InsertDocumentos() = True Then

                Do Until fcn_InsertDocproductos() = True
                    Call Form1.Mensaje("Reintentando guardar el detalle de productos...")
                Loop

                'ELIMINA LOS DATOS DE LA TABLA TEMP_VENTAS
                fcnDeleteTempVentas(GlobalEmpNit, GlobalNomUsuario)

                'si es crédito, crea el saldo del cliente
                If VentasConCre = "CRE" Then
                    Dim ObjCxc As New ClassCxc
                    ObjCxc.AumentarSaldoCliente(GlobalEmpNit, Me.txtVentasNitClie.Text, Double.Parse(Me.LbTotalVenta.Text))
                End If

                GoTo FINDELGUARDADO

            Else
                MsgBox(GlobalDesError)
                Return False
                MsgBox("Lo siento, deber verificar tu conexión al servidor, pues no me ha dejado guardar tu documento, inténtalo de nuevo")
                Exit Function
            End If


FINDELGUARDADO:


            Call Form1.Mensaje("Venta registrada exitosamente")

            Me.LbTotalCosto.Text = "0"
            Me.LbTotalVenta.Text = "0.00"
            Me.GridVentasTempProductos.DataSource = Nothing

            Me.txtVentasNitClie.Text = "CF"
            Me.txtVentasNombre.Text = "Consumidor Final"

            'abrir reporte

            Dim fechaventa As Date, correlativoventa As Double
                    fechaventa = Me.txtVentasFecha.DateTime
                    correlativoventa = Double.Parse(Me.txtVentasCorrelativo.Text)

                    Me.cmbVentasCoddoc.SelectedValue = GlobalCoddoc
                    Call fcn_ActualizarCorrelativo()
                    Call fcn_CargarCorrelativoVentas()

            Me.lbVentasTipoPrecio.SelectedValue = "PUBLICO"

            Call CargarDGVListaProductos(1)

                    Me.txtVentasCodProd.select()

                    'si el switch está activado entonces integer = 2 para que lo lanze a pantalla
                    'si no, integer = 1 para que lo mande a impresora directo
                    'SI EL INTEGER VIENE EN CERO NO HAGO NADA
                    'si globalinteger viene en 1, significa que el switch de impresiòn està activado
                    'y compara si en config lo manda a pantalla o lo manda  impresora
                    If GlobalInteger = 1 Then
                        If Form1.SwitchConfigFormatoCorte.IsOn = True Then
                            GlobalInteger = 2
                        Else
                            GlobalInteger = 1
                        End If
                    End If


                    If AbrirReporte_Ticket(fechaventa, GlobalCoddoc, correlativoventa, GlobalInteger) = True Then

                    End If


                    Me.txtVentasFecha.DateTime = Today.Date

                    result = True

        Else

            result = False

            Call Aviso("Importante", "Selecciona un vendedor para continuar", Me.ParentForm)
        End If

        If result = True Then 'VERIFICA SI LA VENTA YA SE EFECTUÓ
            If SelectedForm = "VENTAS" Then
                If GlobalBool = True Then 'implica que viene de la ventana de pedidos pre-venta y lo regresa allá
                    Call NAVEGAR("SYNC2")
                End If
            End If
        End If

        Return result

    End Function


    ''' <summary>
    ''' Elimina un item de la tabla temporal de documentos
    ''' </summary>
    ''' <param name="idItem"></param>
    ''' <returns></returns>
    Private Function fcn_eliminar_item_documento(ByVal idItem As Integer) As Boolean
        Dim result As Boolean

        Using cn As New SqlConnection(strSqlConectionString)
            If cn.State <> ConnectionState.Open Then
                cn.Open()
            End If


            Try
                'elimina el registro de la tabla temporal
                Dim SQL As String
                SQL = "DELETE FROM TEMP_VENTAS WHERE ID=" & idItem

                Dim cmd As New SqlCommand(SQL, cn)
                cmd.ExecuteNonQuery()
                cmd.Dispose()

                result = True

            Catch ex As Exception
                result = False
            End Try

            cn.Close()
        End Using

        Return result

    End Function



    Private Function fcn_InsertDocumentos() As Boolean

        Dim result As Boolean

        Using cn As New SqlConnection(strSqlConectionString)
            If cn.State <> ConnectionState.Open Then
                cn.Open()
            End If


            Try
                Dim qry1 As String = "INSERT INTO DOCUMENTOS 
                (EMPNIT,ANIO,MES,DIA,FECHA,HORA,MINUTO,	CODDOC,CORRELATIVO,CODCLIENTE,DOC_NIT,DOC_NOMCLIE,DOC_DIRCLIE,TOTALCOSTO,TOTALPRECIO,CODEMBARQUE,STATUS,CONCRE,USUARIO,CORTE,SERIEFAC,NOFAC,CODVEN,PAGO,VUELTO,MARCA,OBS, DOC_ABONO, DOC_SALDO,TOTALTARJETA, RECARGOTARJETA,CODREP,TOTALEXENTO,DIRENTREGA,VENCIMIENTO,DIASCREDITO,CODCAJA,TOTALIVA,TOTALSINIVA,VALORENTREGA,TIPO_NIT) 
				    VALUES
				(@EMPNIT,@ANIO,@MES,@DIA,@FECHA,@HORA,@MINUTO,@CODDOC,@CORRELATIVO,@CODCLIENTE,@NIT,@NOMBRE,@DIRECCION,@TOTALCOSTO,@TOTALPRECIO,@CODEMBARQUE,'O',@CONCRE,@USUARIO,'NO',@SERIEFAC,@NOFAC,@CODVEN,@PAGO,(@PAGO-@TOTALPRECIO),'NO',@OBS,@ABONO,@SALDO,@PAGOTARJETA,@RECARGOTARJETA,@CODREP,@TOTALEXENTO,@DIRENTREGA,@FECHAVENCE,@DIASCREDITO,@CODCAJA,@TOTALIVA,@TOTALSINIVA,@VALORENTREGA,@TIPONIT)"

                Dim cmd As New SqlCommand(qry1, cn)

                cmd.Parameters.AddWithValue("@EMPNIT", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@ANIO", Me.txtVentasFecha.DateTime.Year)
                cmd.Parameters.AddWithValue("@MES", Me.txtVentasFecha.DateTime.Month)
                cmd.Parameters.AddWithValue("@DIA", Me.txtVentasFecha.DateTime.Day)
                cmd.Parameters.AddWithValue("@FECHA", Me.txtVentasFecha.DateTime)
                cmd.Parameters.AddWithValue("@HORA", Now.Hour)
                cmd.Parameters.AddWithValue("@MINUTO", Now.Minute)
                cmd.Parameters.AddWithValue("@CORRELATIVO", Double.Parse(Me.txtVentasCorrelativo.Text))
                cmd.Parameters.AddWithValue("@CODCLIENTE", Integer.Parse(Me.txtVentasCodCliente.Text))
                Dim nt As String = ""
                nt = Me.txtVentasCodCliente.Text
                cmd.Parameters.AddWithValue("@NIT", nt) 'Me.txtVentasNitClie.Text)
                If nt.Length >= 13 Then
                    cmd.Parameters.AddWithValue("@TIPONIT", "DPI")
                Else
                    cmd.Parameters.AddWithValue("@TIPONIT", "DPI")
                End If
                cmd.Parameters.AddWithValue("@NOMBRE", Me.txtVentasNombre.Text)
                cmd.Parameters.AddWithValue("@DIRECCION", VentasDirEntrega)
                cmd.Parameters.AddWithValue("@TOTALCOSTO", Double.Parse(Me.LbTotalCosto.Text))
                cmd.Parameters.AddWithValue("@TOTALPRECIO", Double.Parse(Me.LbTotalVenta.Text))
                cmd.Parameters.AddWithValue("@TOTALEXENTO", Double.Parse(Me.lbVentasTotalExento.Text))
                cmd.Parameters.AddWithValue("@CODEMBARQUE", GlobalSelectedCodEmbarque)
                cmd.Parameters.AddWithValue("@USUARIO", GlobalNomUsuario)
                cmd.Parameters.AddWithValue("@NOFAC", Me.txtVentasCorrelativo.Text)
                cmd.Parameters.AddWithValue("@CODVEN", GlobalCodVend) ' Integer.Parse(Me.cmbVentasVendedor.SelectedValue.ToString))
                cmd.Parameters.AddWithValue("@OBS", VentasObs)
                cmd.Parameters.AddWithValue("@DIRENTREGA", VentasDirEntrega)
                'DATOS DEL VENCIMIENTO DEL DOCUMENTO
                cmd.Parameters.AddWithValue("@FECHAVENCE", VentasFechaVencimiento)
                cmd.Parameters.AddWithValue("@DIASCREDITO", VentasDiasCredito)
                'IVA
                cmd.Parameters.AddWithValue("@TOTALIVA", Double.Parse(Me.LbTotalVenta.Text) * GlobalConfigIVA)
                cmd.Parameters.AddWithValue("@TOTALSINIVA", Double.Parse(Me.LbTotalVenta.Text) - (Double.Parse(Me.LbTotalVenta.Text) * GlobalConfigIVA))
                'PARAMETRO FEL SOBRE COSTO
                cmd.Parameters.AddWithValue("@VALORENTREGA", GlobalConfigPorcentajeFEL)
                cmd.Parameters.AddWithValue("@CODCAJA", VentasCodCaja)
                cmd.Parameters.AddWithValue("@CODDOC", GlobalCoddoc)
                cmd.Parameters.AddWithValue("@SERIEFAC", GlobalCoddoc)
                cmd.Parameters.AddWithValue("@PAGO", PagoCliente)
                cmd.Parameters.AddWithValue("@PAGOTARJETA", PagoClienteTarjeta)
                cmd.Parameters.AddWithValue("@RECARGOTARJETA", PagoRecargoTarjeta)
                cmd.Parameters.AddWithValue("@CONCRE", VentasConCre)

                Dim Saldo, Abono As Double
                If VentasConCre = "CON" Then
                    Saldo = 0
                    Abono = Double.Parse(Me.LbTotalVenta.Text)
                Else
                    Abono = 0
                    Saldo = Double.Parse(Me.LbTotalVenta.Text)
                End If

                cmd.Parameters.AddWithValue("@SALDO", Saldo)
                cmd.Parameters.AddWithValue("@ABONO", Abono)
                cmd.Parameters.AddWithValue("@CODREP", DBNull.Value)

                cmd.ExecuteNonQuery()
                result = True

            Catch ex As Exception
                GlobalDesError = ex.ToString

                result = False
            End Try

        End Using

        Return result

    End Function

    Private Function fcn_InsertDocproductos() As Boolean

        Dim result As Boolean

        Using cn As New SqlConnection(strSqlConectionString)
            If cn.State <> 1 Then
                cn.Open()
            End If


            Try
                Dim qry As String = "INSERT INTO DOCPRODUCTOS 
                (EMPNIT,ANIO,MES,DIA,CODDOC,CORRELATIVO,CODPROD,DESPROD,CODMEDIDA,CANTIDAD,EQUIVALE,TOTALUNIDADES,COSTO,PRECIO,TOTALCOSTO,TOTALPRECIO,ENTREGADOS_TOTALUNIDADES,
				    ENTREGADOS_TOTALCOSTO,ENTREGADOS_TOTALPRECIO,COSTOANTERIOR,COSTOPROMEDIO,CANTIDADBONIF,TOTALBONIF,NOSERIE,EXENTO,OBS,LASTUPDATE,TIPOPRECIO) 
	            SELECT EMPNIT,@ANIO AS ANIO, @MES AS MES,@DIA AS DIA, @CODDOC AS CODDOC,@CORRELATIVO AS CORRELATIVO, CODPROD,DESPROD,CODMEDIDA,CANTIDAD,EQUIVALE,
				    TOTALUNIDADES,COSTO,PRECIO,TOTALCOSTO,TOTALPRECIO,TOTALUNIDADES,TOTALCOSTO,TOTALPRECIO AS ENTREGADOS_TOTALPRECIO,COSTO,COSTO,BONIF,
                    TOTALBONIF,NOSERIE,EXENTO,OBS,@LU AS LASTUPDATE, TIPOPROD AS TIPOPRECIO 
	            FROM TEMP_VENTAS WHERE EMPNIT=@EMPNIT AND USUARIO=@USUARIO AND CODDOC=@CODDOCI"
                Dim cmd As New SqlCommand(qry, cn)
                cmd.Parameters.AddWithValue("@EMPNIT", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@ANIO", Me.txtVentasFecha.DateTime.Year)
                cmd.Parameters.AddWithValue("@MES", Me.txtVentasFecha.DateTime.Month)
                cmd.Parameters.AddWithValue("@DIA", Me.txtVentasFecha.DateTime.Day)
                cmd.Parameters.AddWithValue("@FECHA", Me.txtVentasFecha.DateTime)
                cmd.Parameters.AddWithValue("@HORA", Now.Hour)
                cmd.Parameters.AddWithValue("@MINUTO", Now.Minute)
                cmd.Parameters.AddWithValue("@LU", Today.Date)

                Select Case SelectedForm
                    Case "VENTAS"
                        cmd.Parameters.AddWithValue("@CODDOC", GlobalCoddoc)
                        cmd.Parameters.AddWithValue("@CODDOCI", Me.cmbVentasCoddoc.SelectedValue.ToString)
                        cmd.Parameters.AddWithValue("@SERIEFAC", GlobalCoddoc)
                        cmd.Parameters.AddWithValue("@PAGO", PagoCliente)
                        cmd.Parameters.AddWithValue("@CONCRE", VentasConCre)
                        Dim Saldo, Abono As Double
                        If VentasConCre = "CON" Then
                            Saldo = 0
                            Abono = Double.Parse(Me.LbTotalVenta.Text)
                        Else
                            Abono = 0
                            Saldo = Double.Parse(Me.LbTotalVenta.Text)
                        End If

                        cmd.Parameters.AddWithValue("@SALDO", Saldo)
                        cmd.Parameters.AddWithValue("@ABONO", Abono)
                    Case "LISTADOS"
                        cmd.Parameters.AddWithValue("@CODDOC", SelectedCoddoc)
                        cmd.Parameters.AddWithValue("@CODDOCI", SelectedCoddoc)
                        cmd.Parameters.AddWithValue("@SERIEFAC", SelectedCoddoc)
                        cmd.Parameters.AddWithValue("@PAGO", Double.Parse(Me.LbTotalVenta.Text))
                        cmd.Parameters.AddWithValue("@CONCRE", "CON")

                        Dim Saldo, Abono As Double
                        Saldo = 0
                        Abono = Double.Parse(Me.LbTotalVenta.Text)

                        cmd.Parameters.AddWithValue("@SALDO", Saldo)
                        cmd.Parameters.AddWithValue("@ABONO", Abono)
                    Case "ENVIOS"
                        cmd.Parameters.AddWithValue("@CODDOC", GlobalCoddocENVIOS)
                        cmd.Parameters.AddWithValue("@CODDOCI", GlobalCoddocENVIOS)
                        cmd.Parameters.AddWithValue("@SERIEFAC", GlobalCoddocENVIOS)
                        cmd.Parameters.AddWithValue("@PAGO", 0)
                        cmd.Parameters.AddWithValue("@CONCRE", "CON")

                        Dim Saldo, Abono As Double
                        Saldo = 0
                        Abono = Double.Parse(Me.LbTotalVenta.Text)

                        cmd.Parameters.AddWithValue("@SALDO", Saldo)
                        cmd.Parameters.AddWithValue("@ABONO", Abono)
                    Case "COTIZACIONES"
                        cmd.Parameters.AddWithValue("@CODDOC", GlobalCoddocCOTIZ)
                        cmd.Parameters.AddWithValue("@CODDOCI", GlobalCoddocCOTIZ)
                        cmd.Parameters.AddWithValue("@SERIEFAC", GlobalCoddocCOTIZ)
                        cmd.Parameters.AddWithValue("@PAGO", Double.Parse(Me.LbTotalVenta.Text))
                        cmd.Parameters.AddWithValue("@CONCRE", "CON")

                        Dim Saldo, Abono As Double
                        Saldo = 0
                        Abono = Double.Parse(Me.LbTotalVenta.Text)

                        cmd.Parameters.AddWithValue("@SALDO", Saldo)
                        cmd.Parameters.AddWithValue("@ABONO", Abono)
                End Select
                cmd.Parameters.AddWithValue("@CORRELATIVO", Double.Parse(Me.txtVentasCorrelativo.Text))
                cmd.Parameters.AddWithValue("@CODCLIENTE", Integer.Parse(Me.txtVentasCodCliente.Text))
                cmd.Parameters.AddWithValue("@NIT", Me.txtVentasNitClie.Text)
                cmd.Parameters.AddWithValue("@NOMBRE", Me.txtVentasNombre.Text)
                cmd.Parameters.AddWithValue("@DIRECCION", "CIUDAD")
                cmd.Parameters.AddWithValue("@TOTALCOSTO", Double.Parse(Me.LbTotalCosto.Text))
                cmd.Parameters.AddWithValue("@TOTALPRECIO", Double.Parse(Me.LbTotalVenta.Text))
                cmd.Parameters.AddWithValue("@CODEMBARQUE", "GENERAL")
                cmd.Parameters.AddWithValue("@USUARIO", GlobalNomUsuario)
                cmd.Parameters.AddWithValue("@NOFAC", Me.txtVentasCorrelativo.Text)
                cmd.Parameters.AddWithValue("@CODVEN", Integer.Parse(Me.cmbVentasVendedor.SelectedValue.ToString))
                cmd.Parameters.AddWithValue("@OBS", "SN")
                cmd.ExecuteNonQuery()

                result = True


            Catch ex As Exception
                MsgBox(ex.ToString)
                result = False
            End Try


        End Using

        Return result

    End Function

    Private Function fcnDeleteTempVentas(ByVal empnit As String, ByVal usuario As String) As Boolean
        Dim result As Boolean

        Dim sql As String = ""
        sql = "DELETE FROM TEMP_VENTAS  
                WHERE (EMPNIT = @EMPNIT) AND (CODDOC = @CODDOC)"

        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cm As New SqlCommand(sql, cn)
                cm.Parameters.AddWithValue("@EMPNIT", empnit)
                cm.Parameters.AddWithValue("@CODDOC", Me.cmbVentasCoddoc.SelectedValue.ToString)
                cm.ExecuteNonQuery()
                result = True
            Catch ex As Exception
                result = False
            End Try
        End Using

        Return result

    End Function


    'rutina que verifica si ha tomado los datos de un pedido y cambia a corte=si
    Private Sub PedidoCorteSi(ByVal Coddoc As String, ByVal Correlativo As Double)
        Using cn As New SqlConnection(strSqlConectionString)
            If cn.State <> ConnectionState.Open Then
                cn.Open()
            End If

            Try
                Dim cmd As New SqlCommand("UPDATE DOCUMENTOS SET CORTE='SI' WHERE EMPNIT='" & GlobalEmpNit & "' AND CODDOC='" & Coddoc & "' AND CORRELATIVO=" & Correlativo, cn)
                cmd.ExecuteNonQuery()
                cmd.Dispose()
                PedidoTomado = False

            Catch ex As Exception

            End Try
        End Using

    End Sub


    Private Sub cmbVentasVendedor_KeyDown(sender As Object, e As KeyEventArgs) Handles cmbVentasVendedor.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.txtVentasNitClie.select()
            'Me.txtVentasCodProd.select()
        End If
    End Sub

    Private Sub txtVentasNitClie_KeyDown(sender As Object, e As KeyEventArgs) Handles txtVentasNitClie.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.txtVentasNombre.select()
        End If
    End Sub

    Private Sub txtVentasNitClie_Leave(sender As Object, e As EventArgs) Handles txtVentasNitClie.Leave
        If Me.txtVentasNitClie.Text <> "" Then

            Call ObtenerDatosCliente(Me.txtVentasNitClie.Text)

            'obtiene el valor boolean de la rutina anterior y decide si abre la ventana para crear un nuevo cliente
            If ClienteNuevo = True Then
                If ClienteNuevoCargado = False Then
                    Dim control As New UserControlClienteNuevo
                    If FlyoutDialog.Show(Me.ParentForm, control) = DialogResult.OK Then
                        Call CargarDGVListaProductos(0)
                    End If

                Else
                    Call CargarDGVListaProductos(0)
                End If
            Else
                Call CargarDGVListaProductos(0)
            End If



        End If
    End Sub

    Private Sub txtVentasNombre_Enter(sender As Object, e As EventArgs) Handles txtVentasNombre.Enter
        ClienteNuevoCargado = False 'esto es por si el usuario usa Escape para cancelar el ingreso del cliente nuevo
    End Sub

    Dim ClienteNuevo As Boolean = False

    Public Sub ObtenerDatosCliente(ByVal NitClie As String)

        Using cn As New SqlConnection(strSqlConectionString)
            If cn.State <> ConnectionState.Open Then
                cn.Open()
            End If

            Dim cmd As New SqlCommand("SELECT NombreCliente, DirCliente, CodCliente, HABILITADO,CATEGORIA 
            FROM CLIENTES 
            WHERE EMPNIT='" & GlobalEmpNit & "' AND NIT='" & NitClie & "'
            OR EMPNIT='" & GlobalEmpNit & "' AND CODCLIE='" & NitClie & "'", cn)

            Dim dr As SqlDataReader = cmd.ExecuteReader
            dr.Read()

            Try
                If dr(3).ToString = "NO" Then
                    Call Aviso("IMPOSIBLE", "Este cliente está deshabilitado, por lo tanto, no puedes cargarle ventas", Me.ParentForm)
                    dr.Close()
                    cmd.Dispose()
                    cn.Close()
                    ClienteNuevo = False
                    Exit Sub
                End If

                Me.txtVentasNombre.Text = dr(0).ToString
                Me.txtVentasCodCliente.Text = dr(2).ToString
                Select Case dr(4).ToString
                    Case "P"
                        Me.lbVentasTipoPrecio.SelectedValue = "PUBLICO"
                    Case "A"
                        Me.lbVentasTipoPrecio.SelectedValue = "MAYOREO A"
                    Case "B"
                        Me.lbVentasTipoPrecio.SelectedValue = "MAYOREO B"
                    Case "C"
                        Me.lbVentasTipoPrecio.SelectedValue = "MAYOREO C"
                End Select

                ClienteNuevo = False

            Catch ex As Exception

                ClienteNuevo = True
                Me.txtVentasNombre.Text = ""
                Me.txtVentasCodCliente.Text = ""

            End Try


        End Using


    End Sub

    Private Sub txtVentasNombre_KeyDown(sender As Object, e As KeyEventArgs) Handles txtVentasNombre.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.txtVentasCodProd.select()
        End If
    End Sub

    Private Sub lbVentasTipoPrecio_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lbVentasTipoPrecio.SelectedIndexChanged
        CargarDGVListaProductos(0)
    End Sub

    Private Sub lbVentasTipoPrecio_TextChanged(sender As Object, e As EventArgs)
        CargarDGVListaProductos(0)
    End Sub


    Private Function fcn_ControladoresTemporales(ByVal form As String) As Boolean
        Dim objTipoDocumentos As New ClassTipoDocumentos(GlobalEmpNit)
        Dim result As Boolean

        Select Case form
            Case "VENTAS"
                With Me.cmbVentasCoddoc
                    .DataSource = objTipoDocumentos.tblCoddoc("FAC")
                    .DisplayMember = "CODDOC"
                    .ValueMember = "CODDOC"
                End With
                Try
                    Me.cmbVentasCoddoc.SelectedValue = GlobalCoddoc
                Catch ex As Exception

                End Try


                result = True

            Case "ENVIOS"
                With Me.cmbVentasCoddoc
                    .DataSource = objTipoDocumentos.tblCoddoc("ENV")
                    .DisplayMember = "CODDOC"
                    .ValueMember = "CODDOC"
                End With
                Try
                    Me.cmbVentasCoddoc.SelectedValue = GlobalCoddocENVIOS
                Catch ex As Exception

                End Try


                result = True


            Case "COTIZACIONES"
                With Me.cmbVentasCoddoc
                    .DataSource = objTipoDocumentos.tblCoddoc("COT")
                    .DisplayMember = "CODDOC"
                    .ValueMember = "CODDOC"
                End With
                Try
                    Me.cmbVentasCoddoc.SelectedValue = GlobalCoddocCOTIZ
                Catch ex As Exception

                End Try


                result = True

        End Select

        Return result

    End Function



    Dim objProducto As New ClassProductos

    Private Function fcn_get_datos_producto(ByVal CodProducto As String) As Boolean 'OBTIENE LOS DATOS DEL CÓDIGO DE PRODUCTO SELECCIONADO

        Dim result As Boolean

        Using cn As New SqlConnection(strSqlConectionString)
            If cn.State <> ConnectionState.Open Then
                cn.Open()
            End If

            Dim tipoprecio As String
            Select Case Me.lbVentasTipoPrecio.SelectedValue.ToString
                Case "PUBLICO"
                    tipoprecio = "PRECIOS.PRECIO"
                Case "MAYOREO A"
                    tipoprecio = "PRECIOS.MAYOREOA"
                Case "MAYOREO B"
                    tipoprecio = "PRECIOS.MAYOREOB"
                Case "MAYOREO C"
                    tipoprecio = "PRECIOS.MAYOREOC"
                Case Else
                    tipoprecio = "PRECIOS.PRECIO"
            End Select


            Dim cmd As New SqlCommand("SELECT PRECIOS.CODPROD, PRODUCTOS.DESPROD, PRECIOS.CODMEDIDA, PRECIOS.EQUIVALE, PRECIOS.COSTO, " & tipoprecio & ", INVSALDO.SALDO, PRODUCTOS.EXENTO
                                    FROM PRECIOS LEFT OUTER JOIN PRODUCTOS ON PRECIOS.CODPROD = PRODUCTOS.CODPROD AND PRECIOS.EMPNIT = PRODUCTOS.EMPNIT LEFT OUTER JOIN
                                    INVSALDO ON PRECIOS.CODPROD = INVSALDO.CODPROD AND PRECIOS.EMPNIT = INVSALDO.EMPNIT
                                    WHERE (INVSALDO.ANIO = @ANIO) AND (INVSALDO.MES = @MES) AND (PRECIOS.EMPNIT = @EMPNIT) AND (PRECIOS.CODPROD = @CODPROD OR PRODUCTOS.CODPROD2=@CODPROD) AND (PRODUCTOS.HABILITADO = 'SI')", cn)

            cmd.Parameters.AddWithValue("@EMPNIT", GlobalEmpNit)
            cmd.Parameters.AddWithValue("@CODPROD", CodProducto)
            cmd.Parameters.AddWithValue("@ANIO", 0)
            cmd.Parameters.AddWithValue("@MES", 0)
            Dim dr As SqlDataReader
            dr = cmd.ExecuteReader
            dr.Read()
            Try
                If dr.HasRows = True Then
                    Try
                        VentasCorrelativo = Double.Parse(Me.txtVentasCorrelativo.Text)
                        VentasAnio = 0
                        VentasMes = 0
                        VentasCodProducto = dr(0).ToString
                        VentasDesProducto = dr(1).ToString
                        VentasCodMedida = dr(2).ToString
                        VentasEquivale = Integer.Parse(dr(3).ToString)
                        VentasCostoProducto = Double.Parse(dr(4).ToString)
                        VentasPrecioProducto = Double.Parse(dr(5).ToString)
                        VentasExistencia = Double.Parse(dr(6).ToString)
                        VentasExento = Double.Parse(dr(7))
                    Catch ex As Exception
                        MsgBox("Datos productos error: " + ex.ToString)
                    End Try

                    result = True

                End If

            Catch ex As Exception
                MsgBox("Datos produtos 2 error: " + ex.ToString)
                result = False
            End Try

            dr.Close()
            cmd.Dispose()
            cn.Close()
        End Using

        Return result

    End Function


    Private Sub txtVentasCodProd_KeyDown(sender As Object, e As KeyEventArgs) Handles txtVentasCodProd.KeyDown

        If e.KeyCode = Keys.Enter Then

            VentasNoSerie = "SN"

            If Me.txtVentasCodProd.Text <> "" Then

                If objProducto.ProductoHabilitado(GlobalEmpNit, Me.txtVentasCodProd.Text) = False Then
                    MsgBox("Producto deshabilitado")
                    Exit Sub
                End If


                If fcn_get_datos_producto(Me.txtVentasCodProd.Text) = True Then
                End If

                'ABRE EL FLYOUTDIALOG CON EL USER CONTROL PARA LA CANTIDAD SELECCIONADA
                If FlyoutDialog.Show(Me.ParentForm, New UserControl_VentaCantidad(False)) = DialogResult.OK Then

                    Call fcn_CargarGridTempVentas()
                    Call fcn_CargarTotalVenta(GlobalCoddoc, Double.Parse(Me.txtVentasCorrelativo.Text))
                    Me.txtVentasFiltro.Text = ""
                    Me.txtVentasCodProd.select()
                End If


            Else
                Me.txtVentasFiltro.select()
            End If
        End If
    End Sub





    'BUSQUEDA DEL CLIENTE
    Private Sub cmdVentasBuscarCliente_Click(sender As Object, e As EventArgs) Handles cmdVentasBuscarCliente.Click

        SelectedForm = "VENTAS"

        If FlyoutDialog.Show(Me.ParentForm, New viewClientesLista(GlobalEmpNit, SelectedForm)) = DialogResult.OK Then
            Me.txtVentasCodCliente.Text = SelectedCode
            Me.txtVentasNitClie.Text = SelectedNitCliente
            Me.txtVentasNombre.Text = SelectedNomCliente
            Me.lbVentasTipoPrecio.SelectedValue = SelectedTipoPrecioCliente



        End If

    End Sub

    Private Sub cmbVentasTipoProd_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbVentasTipoProd.SelectedIndexChanged
        Call CargarDGVListaProductos(1)
    End Sub

    Private Sub txtVentasFiltro_KeyDown(sender As Object, e As KeyEventArgs) Handles txtVentasFiltro.KeyDown
        If e.KeyCode = Keys.Enter Then
            If Me.txtVentasFiltro.Text <> "" Then
                Call CargarDGVListaProductos(2)
                'Me.cmdVentasFiltroDescripcion.select()
            Else
                Call CargarDGVListaProductos(1)
            End If
        End If
    End Sub

    Private Sub DGVVentaListaProductos_KeyDown(sender As Object, e As KeyEventArgs) Handles DGVVentaListaProductos.KeyDown
        If e.KeyCode = Keys.Enter Then
            '  Try
            VentasNoSerie = "SN"
            VentasCorrelativo = Double.Parse(Me.txtVentasCorrelativo.Text)
            VentasCodProducto = Me.DGVVentaListaProductos.Item(0, Me.DGVVentaListaProductos.CurrentRow.Index).Value.ToString
            VentasDesProducto = Me.DGVVentaListaProductos.Item(1, Me.DGVVentaListaProductos.CurrentRow.Index).Value.ToString
            VentasCodMedida = Me.DGVVentaListaProductos.Item(3, Me.DGVVentaListaProductos.CurrentRow.Index).Value.ToString

            VentasExistencia = Double.Parse(Me.DGVVentaListaProductos.Item(5, Me.DGVVentaListaProductos.CurrentRow.Index).Value.ToString)
            VentasCostoProducto = Double.Parse(Me.DGVVentaListaProductos.Item(8, Me.DGVVentaListaProductos.CurrentRow.Index).Value.ToString)
            VentasEquivale = Integer.Parse(Me.DGVVentaListaProductos.Item(9, Me.DGVVentaListaProductos.CurrentRow.Index).Value.ToString)
            VentasPrecioProducto = Double.Parse(Me.DGVVentaListaProductos.Item(10, Me.DGVVentaListaProductos.CurrentRow.Index).Value.ToString)
            VentasExento = Integer.Parse(Me.DGVVentaListaProductos.Item(12, Me.DGVVentaListaProductos.CurrentRow.Index).Value.ToString)

            VentasAnio = Me.txtVentasFecha.DateTime.Year
            VentasMes = Me.txtVentasFecha.DateTime.Month

            Call EmergenteFac(Me.ParentForm)
            '  Catch ex As Exception
            ' End Try
        End If
        If e.KeyCode = Keys.Add Then
            Dim busqueda As String
            busqueda = Me.DGVVentaListaProductos.Item(1, Me.DGVVentaListaProductos.CurrentRow.Index).Value.ToString
            busqueda = Strings.Replace(busqueda, " ", "+", 1, -1, CompareMethod.Text)
            Process.Start("https://www.google.com.gt/search?q=" & busqueda & "&tbm=isch&tbo=u&source=univ&sa=X&ved=0ahUKEwif8t3umsbVAhVI4yYKHXTIA3MQ7AkIMg&biw=1024&bih=652#imgrc=_")
        End If

        If e.KeyCode = Keys.P Then
            VentasCodProducto = Me.DGVVentaListaProductos.Item(0, Me.DGVVentaListaProductos.CurrentRow.Index).Value.ToString
            VentasDesProducto = Me.DGVVentaListaProductos.Item(1, Me.DGVVentaListaProductos.CurrentRow.Index).Value.ToString

            'FlyoutDialog.Show(Me, New viewProductosPreciosCompetencia(GlobalEmpNit, VentasCodProducto, VentasDesProducto))

        End If
        If e.KeyCode = Keys.Multiply Then
            VentasCodProducto = Me.DGVVentaListaProductos.Item(0, Me.DGVVentaListaProductos.CurrentRow.Index).Value.ToString
            FlyoutDialog.Show(Me.ParentForm, New viewProductInfo(GlobalEmpNit, VentasCodProducto))
        End If

        'consulta inventario en otras empresas
        If e.KeyCode = Keys.I Then
            VentasCodProducto = Me.DGVVentaListaProductos.Item(0, Me.DGVVentaListaProductos.CurrentRow.Index).Value.ToString
            FlyoutDialog.Show(Me.ParentForm, New viewInventarioOnline(GlobalEmpNit, VentasCodProducto))
        End If

    End Sub

    Private Sub DGVVentaListaProductos_DoubleClick(sender As Object, e As EventArgs) Handles DGVVentaListaProductos.DoubleClick
        Try
            VentasNoSerie = "SN"
            VentasCorrelativo = Double.Parse(Me.txtVentasCorrelativo.Text)
            VentasCodProducto = Me.DGVVentaListaProductos.Item(0, Me.DGVVentaListaProductos.CurrentRow.Index).Value.ToString
            VentasDesProducto = Me.DGVVentaListaProductos.Item(1, Me.DGVVentaListaProductos.CurrentRow.Index).Value.ToString
            VentasCodMedida = Me.DGVVentaListaProductos.Item(3, Me.DGVVentaListaProductos.CurrentRow.Index).Value.ToString
            VentasExistencia = Double.Parse(Me.DGVVentaListaProductos.Item(5, Me.DGVVentaListaProductos.CurrentRow.Index).Value.ToString)
            VentasCostoProducto = Double.Parse(Me.DGVVentaListaProductos.Item(8, Me.DGVVentaListaProductos.CurrentRow.Index).Value.ToString)
            VentasExento = Integer.Parse(Me.DGVVentaListaProductos.Item(12, Me.DGVVentaListaProductos.CurrentRow.Index).Value.ToString)

            VentasEquivale = Integer.Parse(Me.DGVVentaListaProductos.Item(9, Me.DGVVentaListaProductos.CurrentRow.Index).Value.ToString)
            VentasPrecioProducto = Double.Parse(Me.DGVVentaListaProductos.Item(10, Me.DGVVentaListaProductos.CurrentRow.Index).Value.ToString)
            VentasAnio = Me.txtVentasFecha.DateTime.Year
            VentasMes = Me.txtVentasFecha.DateTime.Month
            Call EmergenteFac(Me.ParentForm)
        Catch ex As Exception

        End Try
    End Sub

    Public Sub EmergenteFac(ByVal Owner As Form)

        SelectedForm = "VENTAS"

        Dim control As New UserControl_VentaCantidad(GlobalModoPOS, Me.lbVentasTipoPrecio.SelectedValue.ToString)



        If FlyoutDialog.Show(Owner, control) = DialogResult.OK Then

            'esto es temporal hasta averiguar por qué no carga el total factura
            Call DobleCargarTotalFactura()


            Call fcn_CargarGridTempVentas()

            Call fcn_CargarTotalVenta(GlobalCoddoc, Double.Parse(Me.txtVentasCorrelativo.Text))
            Me.txtVentasFiltro.Text = ""
            Me.txtVentasCodProd.select()
        End If

        Me.txtVentasCodProd.select()

    End Sub

    Private Sub cmbVentasCoddoc_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbVentasCoddoc.SelectedIndexChanged
        Call fcn_CargarGridTempVentas()
    End Sub

    Private Sub switchConCre_Toggled(sender As Object, e As EventArgs) Handles switchConCre.Toggled
        If Me.switchConCre.IsOn = True Then
            Me.txtFechaVencimiento.Visible = True
        Else
            Me.txtFechaVencimiento.Visible = False
        End If
    End Sub

    Private Sub cmdVentasTomarDatos_Click(sender As Object, e As EventArgs) Handles cmdVentasTomarDatos.Click

        Me.FlyoutPanelFacturas.ShowPopup()

        Call CargarListaDocumentos()

    End Sub



    Private Sub cmbMesFac_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbMesFac.SelectedIndexChanged
        Try
            Call CargarListaDocumentos()

        Catch ex As Exception

        End Try
    End Sub

    Private Sub cmbAnioFac_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbAnioFac.SelectedIndexChanged
        Try
            Call CargarListaDocumentos()

        Catch ex As Exception

        End Try

    End Sub


    Private Sub CargarListaDocumentos()

        Dim tbl As New DSDOCUMENTOS.tblListaFacturasDataTable

        Dim mes As Integer = CType(Me.cmbMesFac.SelectedValue, Integer)
        Dim anio As Integer = CType(Me.cmbAnioFac.Text, Integer)

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("SELECT DOCUMENTOS.CODDOC, DOCUMENTOS.CORRELATIVO, 
                                        DOCUMENTOS.DOC_NIT AS NIT, DOCUMENTOS.DOC_NOMCLIE AS NOMCLIE, 
                                        DOCUMENTOS.DOC_DIRCLIE AS DIRCLIE, DOCUMENTOS.TOTALPRECIO, 
                                        DOCUMENTOS.FECHA, DOCUMENTOS.CODCLIENTE
                                            FROM DOCUMENTOS LEFT OUTER JOIN
                                                TIPODOCUMENTOS ON DOCUMENTOS.EMPNIT = TIPODOCUMENTOS.EMPNIT AND DOCUMENTOS.CODDOC = TIPODOCUMENTOS.CODDOC
                                            WHERE (DOCUMENTOS.EMPNIT = @E) AND (DOCUMENTOS.MES = @M) 
                                                AND (DOCUMENTOS.ANIO = @A) 
                                                AND (TIPODOCUMENTOS.TIPODOC = 'FAC')", cn)

                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@M", mes)
                cmd.Parameters.AddWithValue("@A", anio)
                Dim da As New SqlDataAdapter
                da.SelectCommand = cmd
                da.Fill(tbl)

            End Using
        Catch ex As Exception
            tbl = Nothing
        End Try


        Me.GridControlListaFacturas.DataSource = Nothing
        Me.GridControlListaFacturas.DataSource = tbl


    End Sub


    Dim drw As DataRow
    Private Sub GridViewListaFacturas_focusedRowChanged(sender As Object, e As DevExpress.XtraGrid.Views.Base.focusedRowChangedEventArgs) Handles GridViewListaFacturas.focusedRowChanged
        drw = Nothing
        Try
            drw = Me.GridViewListaFacturas.GetfocusedDataRow
        Catch ex As Exception

        End Try
    End Sub

    Private Sub GridViewListaFacturas_DoubleClick(sender As Object, e As EventArgs) Handles GridViewListaFacturas.DoubleClick

        If Confirmacion("¿Está seguro que desea COPIAR esta factura?", Me.ParentForm) = True Then

            Call ClonarFactura()


        End If

    End Sub

    Private Sub GridViewListaFacturas_KeyDown(sender As Object, e As KeyEventArgs) Handles GridViewListaFacturas.KeyDown

        If e.KeyCode = Keys.Enter Then
            If Confirmacion("¿Está seguro que desea COPIAR esta factura?", Me.ParentForm) = True Then

                Call ClonarFactura()

            End If
        End If

    End Sub

    Private Sub ClonarFactura()

        Dim coddoc As String = Me.cmbVentasCoddoc.SelectedValue.ToString
        Dim sel_coddoc As String = drw.Item(0).ToString
        Dim sel_correlativo As Double = Double.Parse(drw.Item(1))

        Dim codclie As String = drw.Item(7).ToString
        Dim nitclie As String = drw.Item(2).ToString
        Dim nomclie As String = drw.Item(3).ToString
        Dim dirclie As String = drw.Item(4).ToString


        Dim objDoc As New ClassDocumentos
        Dim correlativo As Double = objDoc.get_correlativo_documento(coddoc)

        objDoc.clone_document(coddoc, correlativo, sel_coddoc, sel_correlativo)

        'Call fcn_CargarCorrelativoVentas()
        Call fcn_CargarGridTempVentas()
        Call fcn_CargarTotalVenta(GlobalCoddoc, Double.Parse(Me.txtVentasCorrelativo.Text))

        Me.txtVentasCodCliente.Text = codclie
        Me.txtVentasNitClie.Text = nitclie
        Me.txtVentasNombre.Text = nomclie


        Me.FlyoutPanelFacturas.HidePopup()


    End Sub





End Class

Imports System.Data.SqlClient
Imports System.Threading.Tasks
Imports DevExpress.XtraBars.Docking2010.Customization
Imports DevExpress.XtraGrid.Views.Tile
Imports DevExpress.XtraGrid.Views.Tile.ViewInfo

Public Class viewEditMovInv
    Sub New(ByVal _tipomov As String, ByVal _coddoc As String, ByVal _correlativo As Double)
        ' This call is required by the designer.
        InitializeComponent()
        ' Add any initialization after the InitializeComponent() call.
        tipomov = _tipomov
        coddoc = _coddoc
        correlativo = _correlativo

        GlobalSelected_Coddoc = _coddoc
        GlobalSelected_Correlativo = _correlativo

    End Sub

    Dim coddoc As String
    Dim correlativo As Double
    Dim tipomov As String = ""
    Dim tipoEntSal As String = ""


    Private Sub viewEditMovInv_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        If tipomov = "SALINV" Then
            Me.LbTitulo.Text = "EDICIÓN DE SALIDA DE INVENTARIO"
            tipoEntSal = "SAL"
        End If

        If tipomov = "INGINV" Then
            Me.LbTitulo.Text = "EDICIÓN DE ENTRADA DE INVENTARIO"
            tipoEntSal = "ENT"
        End If

        Me.cmbSerieMovInv.Text = coddoc
        Me.txtMovInvCorrelativo.Text = correlativo.ToString

        Call getDataPedido()

        GlobalSelected_FechaDocumento = Me.txtMovInvFecha.DateTime

        Call CargarDGVListaProductos(0)

    End Sub

    Private Sub txtMovInvCodProd_KeyDown(sender As Object, e As KeyEventArgs) Handles txtMovInvCodProd.KeyDown

        If e.KeyCode = Keys.Enter Then

            If Me.txtMovInvCodProd.Text <> "" Then

                If objProducto.ProductoHabilitado(GlobalEmpNit, Me.txtMovInvCodProd.Text) = False Then
                    MsgBox("Producto deshabilitado")
                    Exit Sub
                End If


            Else
                Me.txtMovInvFiltro.select()
            End If
        End If

    End Sub


#Region " ** RUTINAS ** "


    Private Sub TileViewTempMovInv_DoubleClick(sender As Object, e As EventArgs) Handles TileViewTempMovInv.DoubleClick
        Dim mouseArgs As MouseEventArgs = TryCast(e, MouseEventArgs)
        Dim hitInfo As TileViewHitInfo = TileViewTempMovInv.CalcHitInfo(mouseArgs.Location)

        If hitInfo.InItem Then
            SelectedCode = Integer.Parse(TileViewTempMovInv.GetRowCellValue(hitInfo.RowHandle, "ID").ToString)
            If Confirmacion("¿Está seguro que desea eliminar este item de la lista?", Me.ParentForm) = True Then
                Call ObtenerDatosInventario(TileViewTempMovInv.GetRowCellValue(hitInfo.RowHandle, "CODPROD").ToString, Integer.Parse(Form1.cmdAnioProceso.Text), Integer.Parse(Form1.cmdMesProceso.SelectedValue))
                Select Case tipomov
                    Case "INGINV"
                        Call RegresarInventarioComprado(TileViewTempMovInv.GetRowCellValue(hitInfo.RowHandle, "CODPROD").ToString, Integer.Parse(Form1.cmdAnioProceso.Text), Integer.Parse(Form1.cmdMesProceso.SelectedValue), Double.Parse(TileViewTempMovInv.GetRowCellValue(hitInfo.RowHandle, "TOTALUNIDADES").ToString))
                    Case "SALINV"
                        Call RegresarInventario(TileViewTempMovInv.GetRowCellValue(hitInfo.RowHandle, "CODPROD").ToString, Integer.Parse(Form1.cmdAnioProceso.Text), Integer.Parse(Form1.cmdMesProceso.SelectedValue), Double.Parse(TileViewTempMovInv.GetRowCellValue(hitInfo.RowHandle, "TOTALUNIDADES").ToString))

                    Case "TRASENT"
                        Call RegresarInventarioComprado(TileViewTempMovInv.GetRowCellValue(hitInfo.RowHandle, "CODPROD").ToString, Integer.Parse(Form1.cmdAnioProceso.Text), Integer.Parse(Form1.cmdMesProceso.SelectedValue), Double.Parse(TileViewTempMovInv.GetRowCellValue(hitInfo.RowHandle, "TOTALUNIDADES").ToString))
                    Case "TRASSAL"
                        Call RegresarInventario(TileViewTempMovInv.GetRowCellValue(hitInfo.RowHandle, "CODPROD").ToString, Integer.Parse(Form1.cmdAnioProceso.Text), Integer.Parse(Form1.cmdMesProceso.SelectedValue), Double.Parse(TileViewTempMovInv.GetRowCellValue(hitInfo.RowHandle, "TOTALUNIDADES").ToString))
                End Select

                Call AbrirConexionSql()
                Dim cmd As New SqlCommand("DELETE FROM DOCPRODUCTOS WHERE ID=" & SelectedCode, cn)
                cmd.ExecuteNonQuery()
                cmd.Dispose()
                cn.Close()

                Call CargarDGVListaProductos(1)
                Call CargarGridTemporal()
                Me.txtMovInvCodProd.select()

            End If

        End If
    End Sub

    Dim objProducto As New ClassProductos

    Private Sub txtMovInvFiltro_KeyDown(sender As Object, e As KeyEventArgs) Handles txtMovInvFiltro.KeyDown
        If e.KeyCode = Keys.Enter Then
            Call CargarDGVListaProductos(2)
        End If
    End Sub

    Private Sub cmdMovInvFiltroDescripcion_Click(sender As Object, e As EventArgs) Handles cmdMovInvFiltroDescripcion.Click
        If Me.txtMovInvFiltro.Text <> "" Then
            Call CargarDGVListaProductos(2)
        End If
    End Sub

    Private Sub DGVMovInvListado_KeyDown(sender As Object, e As KeyEventArgs) Handles DGVMovInvListado.KeyDown
        If e.KeyCode = Keys.Enter Then
            Try
                VentasCorrelativo = Double.Parse(Me.txtMovInvCorrelativo.Text)
                VentasCodProducto = Me.DGVMovInvListado.Item(1, Me.DGVMovInvListado.CurrentRow.Index).Value.ToString
                VentasDesProducto = Me.DGVMovInvListado.Item(3, Me.DGVMovInvListado.CurrentRow.Index).Value.ToString
                VentasCodMedida = Me.DGVMovInvListado.Item(7, Me.DGVMovInvListado.CurrentRow.Index).Value.ToString
                VentasEquivale = Integer.Parse(Me.DGVMovInvListado.Item(8, Me.DGVMovInvListado.CurrentRow.Index).Value.ToString)
                VentasCostoProducto = Double.Parse(Me.DGVMovInvListado.Item(9, Me.DGVMovInvListado.CurrentRow.Index).Value.ToString)
                VentasPrecioProducto = Double.Parse(Me.DGVMovInvListado.Item(10, Me.DGVMovInvListado.CurrentRow.Index).Value.ToString)
                VentasExistencia = Double.Parse(Me.DGVMovInvListado.Item(17, Me.DGVMovInvListado.CurrentRow.Index).Value.ToString)
                VentasAnio = Me.txtMovInvFecha.DateTime.Year
                VentasMes = Me.txtMovInvFecha.DateTime.Month
                Call EmergenteFac(Me.ParentForm)
            Catch ex As Exception
                MsgBox(ex.ToString)
            End Try
        End If
    End Sub

    Private Sub DGVMovInvListado_DoubleClick(sender As Object, e As EventArgs) Handles DGVMovInvListado.DoubleClick
        Try
            VentasCorrelativo = Double.Parse(Me.txtMovInvCorrelativo.Text)
            VentasCodProducto = Me.DGVMovInvListado.Item(1, Me.DGVMovInvListado.CurrentRow.Index).Value.ToString
            VentasDesProducto = Me.DGVMovInvListado.Item(3, Me.DGVMovInvListado.CurrentRow.Index).Value.ToString
            VentasCodMedida = Me.DGVMovInvListado.Item(7, Me.DGVMovInvListado.CurrentRow.Index).Value.ToString
            VentasEquivale = Integer.Parse(Me.DGVMovInvListado.Item(8, Me.DGVMovInvListado.CurrentRow.Index).Value.ToString)
            VentasCostoProducto = Double.Parse(Me.DGVMovInvListado.Item(9, Me.DGVMovInvListado.CurrentRow.Index).Value.ToString)
            VentasPrecioProducto = Double.Parse(Me.DGVMovInvListado.Item(10, Me.DGVMovInvListado.CurrentRow.Index).Value.ToString)
            VentasExistencia = Double.Parse(Me.DGVMovInvListado.Item(17, Me.DGVMovInvListado.CurrentRow.Index).Value.ToString)
            VentasAnio = Me.txtMovInvFecha.DateTime.Year
            VentasMes = Me.txtMovInvFecha.DateTime.Month
            Call EmergenteFac(Me.ParentForm)
        Catch ex As Exception
            MsgBox(ex.ToString)
        End Try
    End Sub


    Private Sub EmergenteFac(ByVal Owner As Form)

        Dim control As New viewMovInvCantidad(GlobalModoPOS, tipomov, tipoEntSal)

        If FlyoutDialog.Show(Owner, control) = DialogResult.OK Then
            Call CargarGridTemporal()
            Me.txtMovInvFiltro.Text = ""
            Me.txtMovInvCodProd.select()
        Else
            Call CargarGridTemporal()
            Me.txtMovInvFiltro.Text = ""
            Me.txtMovInvCodProd.select()
        End If


    End Sub

    Private Function getDataPedido() As Boolean

        Dim r As Boolean

        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                'OBTENGO LOS ENCABEZADOS DEL DOCUMENTO
                Dim cmd As New SqlCommand("SELECT 
                        FECHA, CODCLIENTE, DOC_NIT, 
                        DOC_NOMCLIE, DOC_DIRCLIE, CODEMBARQUE,
                        CONCRE, CODVEN, OBS, 
                        CODCAJA, DIRENTREGA, LAT, 
                        LONG, VENCIMIENTO, DIASCREDITO 
                        FROM DOCUMENTOS WHERE EMPNIT=@E AND CODDOC=@D AND CORRELATIVO=@N", cn)

                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@D", coddoc)
                cmd.Parameters.AddWithValue("@N", correlativo)


                Dim dr As SqlDataReader = cmd.ExecuteReader
                dr.Read()
                If dr.HasRows Then
                    Me.txtMovInvFecha.DateTime = Date.Parse(dr(0))
                    Me.txtMovInvObs.Text = dr(8).ToString
                Else
                    MsgBox("No se cargó el documento")
                End If

                'OBTIENE EL DETALLE DE PRODUCTOS DEL DOCUMENTO
                Call CargarGridTemporal()


                r = True

            Catch ex As Exception
                r = False
                MsgBox(ex.ToString)
            End Try
        End Using


        Return r

    End Function




    'CARGA EL GRID TEMPORAL, TAMBIÉN ACTUALIZA EL ENCABEZADO DEL DOCUMENTO
    Private Sub CargarGridTemporal()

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

        Dim varTotalCosto As Double = 0
        Dim varTotalPrecio As Double = 0

        Using cn As New SqlConnection(strSqlConectionString)
            If cn.State <> ConnectionState.Open Then
                cn.Open()
            End If

            'SE SELECCIONA SI CARGARÁ LA VENTA O LA COMPRA
            Dim SQL As String

            SQL = "SELECT ID,CODPROD,DESPROD,
                        CODMEDIDA,CANTIDAD,PRECIO,
                        TOTALPRECIO,TOTALUNIDADES,COSTO,
                        TOTALCOSTO,TOTALBONIF 
                    FROM DOCPRODUCTOS WHERE EMPNIT='" & GlobalEmpNit & "' 
                            AND CODDOC='" & coddoc & "' 
                            AND CORRELATIVO=" & correlativo.ToString & " 
                            ORDER BY ID DESC"


            Dim cmd As New SqlCommand(SQL, cn)

            Dim dr As SqlDataReader
            dr = cmd.ExecuteReader
            Do While dr.Read
                varTotalCosto = varTotalCosto + Double.Parse(dr(9))
                varTotalPrecio = varTotalPrecio + Double.Parse(dr(6))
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
            'cn.Close()
        End Using

        Me.LbMovInvTotalCosto.Text = varTotalCosto.ToString
        Me.LbMovInvTotalPrecio.Text = varTotalPrecio.ToString

        Me.GridTempMovInv.DataSource = tbl

        TryCast(Me.TileViewTempMovInv.TileTemplate(0), TileViewItemElement).Column = Me.TileViewTempMovInv.Columns("CODPROD")
        TryCast(Me.TileViewTempMovInv.TileTemplate(1), TileViewItemElement).Column = Me.TileViewTempMovInv.Columns("DESPROD")
        TryCast(Me.TileViewTempMovInv.TileTemplate(6), TileViewItemElement).Column = Me.TileViewTempMovInv.Columns("CODMEDIDA")
        TryCast(Me.TileViewTempMovInv.TileTemplate(3), TileViewItemElement).Column = Me.TileViewTempMovInv.Columns("CANTIDAD")
        TryCast(Me.TileViewTempMovInv.TileTemplate(7), TileViewItemElement).Column = Me.TileViewTempMovInv.Columns("StCOSTO")
        TryCast(Me.TileViewTempMovInv.TileTemplate(2), TileViewItemElement).Column = Me.TileViewTempMovInv.Columns("StTOTALCOSTO")

        If fcn_updateDocumento() = True Then
            Form1.Mensaje("Total Actualizado")
        Else
            Form1.Mensaje("Error al actualizar")
        End If

    End Sub


    'FUNCIÓN PARA ACTUALIZAR EL ENCABEZADO DEL DOCUMENTO
    Function fcn_updateDocumento() As Boolean

        Dim r As Boolean

        If Me.txtMovInvObs.Text <> "" Then
        Else
            Me.txtMovInvObs.Text = "SN"
        End If

        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If


                'NOTA. NO SE PUEDE EDITAR EL CONTADO O CREDITO, SOLO SIRVE PARA SABER A QUE COLUMNA SUMARLE
                Dim sql As String = "UPDATE DOCUMENTOS SET
                    TOTALCOSTO=@TOTALCOSTO,
                    TOTALPRECIO=@TOTALPRECIO,
                    TOTALEXENTO=@TOTALEXENTO,
                    DOC_ABONO=@DOC_ABONO,
                    TOTALIVA=@TOTALIVA,
                    TOTALSINIVA=@TOTALSINIVA,
                    OBS=@OBS
                WHERE EMPNIT=@E AND CODDOC=@D AND CORRELATIVO=@N"

                Dim cmd As New SqlCommand(sql, cn)
                'parametros del where
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@D", GlobalSelected_Coddoc)
                cmd.Parameters.AddWithValue("@N", GlobalSelected_Correlativo)
                'valores a actualizar
                cmd.Parameters.AddWithValue("@TOTALCOSTO", Double.Parse(Me.LbMovInvTotalCosto.Text))
                cmd.Parameters.AddWithValue("@TOTALPRECIO", Double.Parse(Me.LbMovInvTotalPrecio.Text))
                cmd.Parameters.AddWithValue("@TOTALEXENTO", 0)
                cmd.Parameters.AddWithValue("@DOC_ABONO", Double.Parse(Me.LbMovInvTotalPrecio.Text))
                cmd.Parameters.AddWithValue("@TOTALIVA", Double.Parse(Me.LbMovInvTotalPrecio.Text) * GlobalConfigIVA)
                cmd.Parameters.AddWithValue("@TOTALSINIVA", Double.Parse(Me.LbMovInvTotalPrecio.Text) - (Double.Parse(Me.LbMovInvTotalPrecio.Text) * GlobalConfigIVA))
                cmd.Parameters.AddWithValue("@OBS", Me.txtMovInvObs.Text)
                Dim i As Integer = cmd.ExecuteNonQuery
                If i > 0 Then
                    r = True
                Else
                    r = False
                End If

            Catch ex As Exception
                GlobalDesError = ex.ToString
                r = False
            End Try
        End Using

        Return r

    End Function


    Public Async Sub CargarDGVListaProductos(ByVal NoFiltro As Integer) 'carga el dgv tanto en ventas como en movimientos inventario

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


            Dim Filtro As String = ""
            Filtro = Me.txtMovInvFiltro.Text


            Dim sql As String

            Dim selectfrom As String
            selectfrom = "SELECT 
                                PRODUCTOS.CODPROD, PRODUCTOS.CODPROD2, PRODUCTOS.DESPROD, PRODUCTOS.DESPROD2, PRODUCTOS.DESPROD3, PRODUCTOS.UXC, 
                                PRECIOS.CODMEDIDA, PRECIOS.EQUIVALE, PRECIOS.COSTO, PRECIOS.PRECIO, 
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
                cmd.Parameters.AddWithValue("@TP", "P")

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

            End Using


            Select Case SelectedForm

                Case "LISTADOS"
                    Me.DGVMovInvListado.DataSource = tbl
                    Me.DGVMovInvListado.select()
                    For Each Row As DataGridViewRow In Me.DGVMovInvListado.Rows
                        If Double.Parse(Row.Cells("DGVMOVINVEXISTENCIA").Value) <= 0 Then
                            Row.DefaultCellStyle.BackColor = Color.LightSalmon
                        End If
                    Next
                    Call MostrarPintarColorExistenciasInv()

                Case "INGINV"
                    Me.DGVMovInvListado.DataSource = tbl
                    Me.DGVMovInvListado.select()
                    For Each Row As DataGridViewRow In Me.DGVMovInvListado.Rows
                        If Double.Parse(Row.Cells("DGVMOVINVEXISTENCIA").Value) <= 0 Then
                            Row.DefaultCellStyle.BackColor = Color.LightSalmon
                        End If
                    Next
                    Call MostrarPintarColorExistenciasInv()

                Case "SALINV"
                    Me.DGVMovInvListado.DataSource = tbl
                    Me.DGVMovInvListado.select()
                    For Each Row As DataGridViewRow In Me.DGVMovInvListado.Rows
                        If Double.Parse(Row.Cells("DGVMOVINVEXISTENCIA").Value) <= 0 Then
                            Row.DefaultCellStyle.BackColor = Color.LightSalmon
                        End If
                    Next
                    Call MostrarPintarColorExistenciasInv()

                Case "TRASSAL"
                    Me.DGVMovInvListado.DataSource = tbl
                    Me.DGVMovInvListado.select()
                    For Each Row As DataGridViewRow In Me.DGVMovInvListado.Rows
                        If Double.Parse(Row.Cells("DGVMOVINVEXISTENCIA").Value) <= 0 Then
                            Row.DefaultCellStyle.BackColor = Color.LightSalmon
                        End If
                    Next
                    Call MostrarPintarColorExistenciasInv()

                Case "TRASENT"
                    Me.DGVMovInvListado.DataSource = tbl
                    Me.DGVMovInvListado.select()
                    For Each Row As DataGridViewRow In Me.DGVMovInvListado.Rows
                        If Double.Parse(Row.Cells("DGVMOVINVEXISTENCIA").Value) <= 0 Then
                            Row.DefaultCellStyle.BackColor = Color.LightSalmon
                        End If
                    Next
                    Call MostrarPintarColorExistenciasInv()

                Case "TRASSALSUC"
                    Me.DGVMovInvListado.DataSource = tbl
                    Me.DGVMovInvListado.select()
                    For Each Row As DataGridViewRow In Me.DGVMovInvListado.Rows
                        If Double.Parse(Row.Cells("DGVMOVINVEXISTENCIA").Value) <= 0 Then
                            Row.DefaultCellStyle.BackColor = Color.LightSalmon
                        End If
                    Next
                    Call MostrarPintarColorExistenciasInv()

                Case "TRASENTSUC"
                    Me.DGVMovInvListado.DataSource = tbl
                    Me.DGVMovInvListado.select()
                    For Each Row As DataGridViewRow In Me.DGVMovInvListado.Rows
                        If Double.Parse(Row.Cells("DGVMOVINVEXISTENCIA").Value) <= 0 Then
                            Row.DefaultCellStyle.BackColor = Color.LightSalmon
                        End If
                    Next
                    Call MostrarPintarColorExistenciasInv()


            End Select

            'Me.DGVVentaListaProductos.select()

        Catch ex As Exception
            GlobalDesError = ex.ToString
            'MsgBox(ex.ToString)
            'Form1.Mensaje("Tengo problemas para cargar la lista de productos")
        End Try


    End Sub

    ' VERIFICA EL NIVEL DE USUARIO PARA MOSTRAR LAS EXISTENCIAS / MOV INVENTARIOS
    Private Sub MostrarPintarColorExistenciasInv()
        If NivelUsuario = 1 Then
            Me.DGVMovInvListado.Columns.Item(4).Visible = True
            For Each Row As DataGridViewRow In Me.DGVMovInvListado.Rows
                If Double.Parse(Row.Cells("Existencia").Value) <= 0 Then
                    Row.DefaultCellStyle.BackColor = Color.LightSalmon
                End If
            Next
        End If
        If NivelUsuario = 2 Then
            If Form1.SwitchPermisoSup18.IsOn = True Then
                Me.DGVMovInvListado.Columns.Item(4).Visible = False
            Else
                For Each Row As DataGridViewRow In Me.DGVMovInvListado.Rows
                    If Double.Parse(Row.Cells("Existencia").Value) <= 0 Then
                        Row.DefaultCellStyle.BackColor = Color.LightSalmon
                    End If
                Next
            End If
        End If
        If NivelUsuario = 3 Then
            If Form1.SwitchPermisoOp18.IsOn = True Then
                Me.DGVMovInvListado.Columns.Item(4).Visible = False
            Else
                For Each Row As DataGridViewRow In Me.DGVMovInvListado.Rows
                    If Double.Parse(Row.Cells("Existencia").Value) <= 0 Then
                        Row.DefaultCellStyle.BackColor = Color.LightSalmon
                    End If
                Next
            End If
        End If
        If NivelUsuario = 4 Then
            If Form1.SwitchPermisoN418.IsOn = True Then
                Me.DGVMovInvListado.Columns.Item(4).Visible = False
            Else
                For Each Row As DataGridViewRow In Me.DGVMovInvListado.Rows
                    If Double.Parse(Row.Cells("Existencia").Value) <= 0 Then
                        Row.DefaultCellStyle.BackColor = Color.LightSalmon
                    End If
                Next
            End If
        End If
        If NivelUsuario = 5 Then
            If Form1.SwitchPermisoN518.IsOn = True Then
                Me.DGVMovInvListado.Columns.Item(4).Visible = False
            Else
                For Each Row As DataGridViewRow In Me.DGVMovInvListado.Rows
                    If Double.Parse(Row.Cells("Existencia").Value) <= 0 Then
                        Row.DefaultCellStyle.BackColor = Color.LightSalmon
                    End If
                Next
            End If
        End If
        If NivelUsuario = 6 Then
            If Form1.SwitchPermisoN618.IsOn = True Then
                Me.DGVMovInvListado.Columns.Item(4).Visible = False
            Else
                For Each Row As DataGridViewRow In Me.DGVMovInvListado.Rows
                    If Double.Parse(Row.Cells("Existencia").Value) <= 0 Then
                        Row.DefaultCellStyle.BackColor = Color.LightSalmon
                    End If
                Next
            End If
        End If

    End Sub

    Private Sub cmdMovInvGuardar_Click(sender As Object, e As EventArgs) Handles cmdMovInvGuardar.Click
        If fcn_updateDocumento() = True Then
            Form1.Mensaje("Cambios guardados exitosamente!!")
            Me.btnCerrar.PerformClick()
        Else
            Form1.Mensaje("No se pudo guardar")
            Me.btnCerrar.PerformClick()
        End If
    End Sub



#End Region



End Class

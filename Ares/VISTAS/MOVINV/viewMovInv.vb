Imports System.Data.SqlClient
Imports DevExpress.XtraBars.Docking2010.Customization
Imports DevExpress.XtraGrid.Views.Tile
Imports DevExpress.XtraGrid.Views.Tile.ViewInfo

Public Class viewMovInv
    Sub New(ByVal _tipomov As String)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        SelectedTipoMov = _tipomov
    End Sub

    Dim SelectedTipoMov As String
    Dim objProducto As New ClassProductos
    Dim objTipoDocumentos As New ClassTipoDocumentos(GlobalEmpNit)
    Dim EntSal As String

    Private Sub viewMovInv_Load(sender As Object, e As EventArgs) Handles MyBase.Load


        Select Case SelectedTipoMov
            Case "INGINV"
                Me.txtMovInvTipo.Text = "Entrada de Inventario"
                EntSal = "ENT"
                Call CargarComboDoc("ENT")

                Try
                    Me.cmbSerieMovInv.SelectedValue = GlobalCoddocInginv
                Catch ex As Exception

                End Try
                'verifica si el selector está vacío y selecciona el primer index
                If Me.cmbSerieMovInv.Text <> "" Then
                Else
                    Me.cmbSerieMovInv.SelectedIndex = 0
                End If

            Case "SALINV"
                Me.txtMovInvTipo.Text = "Salida de Inventario"
                EntSal = "SAL"
                Call CargarComboDoc("SAL")
                Try
                    Me.cmbSerieMovInv.SelectedValue = GlobalCoddocSalinv
                Catch ex As Exception

                End Try
                'verifica si el selector está vacío y selecciona el primer index
                If Me.cmbSerieMovInv.Text <> "" Then
                Else
                    Me.cmbSerieMovInv.SelectedIndex = 0
                End If


            Case "TRASENTSUC"
                Me.txtMovInvTipo.Text = "Traslado Entrada Sucursal"
                EntSal = "ENT"
                Call CargarComboDoc("TES")
                Try
                    Me.cmbSerieMovInv.SelectedValue = GlobalCoddocTrasEntradaSucursal
                Catch ex As Exception

                End Try

            Case "TRASSALSUC"
                Me.txtMovInvTipo.Text = "Traslado Salida Sucursal"
                EntSal = "SAL"
                Call CargarComboDoc("TSS")
                Try
                    Me.cmbSerieMovInv.SelectedValue = GlobalCoddocTrasSalSucursal
                Catch ex As Exception

                End Try

            Case "TRASENT"
                Me.txtMovInvTipo.Text = "Traslado Entrada Bodega"
                EntSal = "ENT"
                Call CargarComboDoc("TIN")
                Try
                    Me.cmbSerieMovInv.SelectedValue = GlobalCoddocTrasEntradaBodega
                Catch ex As Exception

                End Try


            Case "TRASSAL"
                Me.txtMovInvTipo.Text = "Traslado Salida Bodega"
                EntSal = "SAL"
                Call CargarComboDoc("TSL")
                Try
                    Me.cmbSerieMovInv.SelectedValue = GlobalCoddocTrasSalBodega
                Catch ex As Exception

                End Try
        End Select


        Try
            Me.txtMovInvCorrelativo.Text = objTipoDocumentos.GetCorrelativoDoc(Me.cmbSerieMovInv.Text).ToString
        Catch ex As Exception

        End Try

        Me.txtMovInvFecha.DateTime = Today.Date

        If NivelUsuario > 1 Then
            Me.txtMovInvFecha.Enabled = False
        End If

        Call CargarCorrelativoMovinv()


        Call CargarDGVListaProductos(1)

        Call CargarGridTempMovInv()

    End Sub

    Private Sub CargarComboDoc(ByVal tipo As String)
        With Me.cmbSerieMovInv
            .DataSource = objTipoDocumentos.tblCoddoc(tipo)
            .DisplayMember = "CODDOC"
            .ValueMember = "CODDOC"
        End With
    End Sub

    Private Sub txtMovInvFecha_KeyDown(sender As Object, e As KeyEventArgs) Handles txtMovInvFecha.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.txtMovInvCodProd.select()
        End If
    End Sub

    Private Sub TileViewTempMovInv_DoubleClick(sender As Object, e As EventArgs) Handles TileViewTempMovInv.DoubleClick

        Dim mouseArgs As MouseEventArgs = TryCast(e, MouseEventArgs)
        Dim hitInfo As TileViewHitInfo = TileViewTempMovInv.CalcHitInfo(mouseArgs.Location)

        If hitInfo.InItem Then
            SelectedCode = Integer.Parse(TileViewTempMovInv.GetRowCellValue(hitInfo.RowHandle, "ID").ToString)
            If Confirmacion("¿Está seguro que desea eliminar este item de la lista?", Me.ParentForm) = True Then

                'Call ObtenerDatosInventario(TileViewTempMovInv.GetRowCellValue(hitInfo.RowHandle, "CODPROD").ToString, 0, 0)
                'If EntSal = "ENT" Then
                'Call RegresarInventarioComprado(TileViewTempMovInv.GetRowCellValue(hitInfo.RowHandle, "CODPROD").ToString, 0, 0, Double.Parse(TileViewTempMovInv.GetRowCellValue(hitInfo.RowHandle, "TOTALUNIDADES").ToString))
                'End If
                'If EntSal = "SAL" Then
                'Call RegresarInventario(TileViewTempMovInv.GetRowCellValue(hitInfo.RowHandle, "CODPROD").ToString, 0, 0, Double.Parse(TileViewTempMovInv.GetRowCellValue(hitInfo.RowHandle, "TOTALUNIDADES").ToString))
                'End If


                Try
                    'ELIMINA EL DATO DE TEMP_VENTAS
                    Using cn_temp As New SqlConnection(strSqlConectionString)
                        If cn_temp.State <> ConnectionState.Open Then
                            cn_temp.Open()
                        End If

                        Dim cmd As New SqlCommand("DELETE FROM TEMP_VENTAS WHERE ID=" & SelectedCode, cn_temp)
                        cmd.ExecuteNonQuery()

                    End Using
                Catch ex As Exception
                    MsgBox("No pude eliminar el item. Error: " + ex.ToString)
                End Try



                'Call CargarDGVListaProductos(1)
                Call CargarGridTempMovInv()
                Me.txtMovInvCodProd.select()

            End If

        End If
    End Sub

    Private Sub txtMovInvCodProd_KeyDown(sender As Object, e As KeyEventArgs) Handles txtMovInvCodProd.KeyDown

        If e.KeyCode = Keys.Enter Then

            If Me.txtMovInvCodProd.Text <> "" Then

                If objProducto.ProductoHabilitado(GlobalEmpNit, Me.txtMovInvCodProd.Text) = False Then
                    MsgBox("Producto deshabilitado")
                    Exit Sub
                End If

                If DatosProducto(Me.txtMovInvCodProd.Text) = True Then

                    'ABRE EL FLYOUTDIALOG CON EL USER CONTROL PARA LA CANTIDAD SELECCIONADA
                    Dim control As New viewMovInvCantidad(Form1.SwitchConfigModoPOS.IsOn, Me.cmbSerieMovInv.Text, EntSal)
                    If FlyoutDialog.Show(Me.ParentForm, control) = DialogResult.OK Then

                        Call CargarGridTempMovInv()
                        Me.txtMovInvCodProd.Text = ""
                        Me.txtMovInvCodProd.select()


                    End If

                Else
                    Call Form1.Mensaje("Código de producto no existe o se encuentra deshabilitado")
                End If
            Else
                Me.txtMovInvFiltro.select()
            End If
        End If

    End Sub

    Private Function DatosProducto(ByVal CodProducto As String) As Boolean 'OBTIENE LOS DATOS DEL CÓDIGO DE PRODUCTO SELECCIONADO

        Dim result As Boolean

        Using cn As New SqlConnection(strSqlConectionString)
            If cn.State <> ConnectionState.Open Then
                cn.Open()
            End If

            Dim tipoprecio As String

            tipoprecio = "PRECIOS.PRECIO"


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
                        VentasCorrelativo = Double.Parse(Me.txtMovInvCorrelativo.Text)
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

    Private Sub cmdMovInvFiltroDescripcion2_Click(sender As Object, e As EventArgs) Handles cmdMovInvFiltroDescripcion2.Click
        If Me.txtMovInvFiltro.Text <> "" Then
            Call CargarDGVListaProductos(3)
        End If
    End Sub

    Private Sub cmdMovInvFiltroDescripcion3_Click(sender As Object, e As EventArgs) Handles cmdMovInvFiltroDescripcion3.Click
        If Me.txtMovInvFiltro.Text <> "" Then
            Call CargarDGVListaProductos(4)
        End If
    End Sub

    Private Sub cmdMovInvFiltroMarca_Click(sender As Object, e As EventArgs) Handles cmdMovInvFiltroMarca.Click
        If Me.txtMovInvFiltro.Text <> "" Then
            Call CargarDGVListaProductos(5)
        End If
    End Sub

    Private Sub DGVMovInvListado_KeyDown(sender As Object, e As KeyEventArgs) Handles DGVMovInvListado.KeyDown
        If e.KeyCode = Keys.Enter Then
            Try
                VentasCorrelativo = Double.Parse(Me.txtMovInvCorrelativo.Text)
                VentasCodProducto = Me.DGVMovInvListado.Item(0, Me.DGVMovInvListado.CurrentRow.Index).Value.ToString
                VentasDesProducto = Me.DGVMovInvListado.Item(2, Me.DGVMovInvListado.CurrentRow.Index).Value.ToString
                VentasCodMedida = Me.DGVMovInvListado.Item(6, Me.DGVMovInvListado.CurrentRow.Index).Value.ToString
                VentasEquivale = Integer.Parse(Me.DGVMovInvListado.Item(7, Me.DGVMovInvListado.CurrentRow.Index).Value.ToString)
                VentasCostoProducto = Double.Parse(Me.DGVMovInvListado.Item(8, Me.DGVMovInvListado.CurrentRow.Index).Value.ToString)
                VentasPrecioProducto = Double.Parse(Me.DGVMovInvListado.Item(9, Me.DGVMovInvListado.CurrentRow.Index).Value.ToString)
                VentasExistencia = Double.Parse(Me.DGVMovInvListado.Item(16, Me.DGVMovInvListado.CurrentRow.Index).Value.ToString)
                VentasAnio = Me.txtMovInvFecha.DateTime.Year
                VentasMes = Me.txtMovInvFecha.DateTime.Month
                Call EmergenteFac(Me.ParentForm)
            Catch ex As Exception
            End Try
        End If

        If e.KeyCode = Keys.I Then
            VentasCodProducto = Me.DGVMovInvListado.Item(0, Me.DGVMovInvListado.CurrentRow.Index).Value.ToString
            FlyoutDialog.Show(Me.ParentForm, New viewInventarioOnline(GlobalEmpNit, VentasCodProducto))
        End If

    End Sub

    Private Sub DGVMovInvListado_DoubleClick(sender As Object, e As EventArgs) Handles DGVMovInvListado.DoubleClick
        Try
            VentasCorrelativo = Double.Parse(Me.txtMovInvCorrelativo.Text)
            VentasCodProducto = Me.DGVMovInvListado.Item(0, Me.DGVMovInvListado.CurrentRow.Index).Value.ToString
            VentasDesProducto = Me.DGVMovInvListado.Item(2, Me.DGVMovInvListado.CurrentRow.Index).Value.ToString
            VentasCodMedida = Me.DGVMovInvListado.Item(6, Me.DGVMovInvListado.CurrentRow.Index).Value.ToString
            VentasEquivale = Integer.Parse(Me.DGVMovInvListado.Item(7, Me.DGVMovInvListado.CurrentRow.Index).Value.ToString)
            VentasCostoProducto = Double.Parse(Me.DGVMovInvListado.Item(8, Me.DGVMovInvListado.CurrentRow.Index).Value.ToString)
            VentasPrecioProducto = Double.Parse(Me.DGVMovInvListado.Item(9, Me.DGVMovInvListado.CurrentRow.Index).Value.ToString)
            VentasExistencia = Double.Parse(Me.DGVMovInvListado.Item(16, Me.DGVMovInvListado.CurrentRow.Index).Value.ToString)
            VentasAnio = Me.txtMovInvFecha.DateTime.Year
            VentasMes = Me.txtMovInvFecha.DateTime.Month
            Call EmergenteFac(Me.ParentForm)
        Catch ex As Exception

        End Try
    End Sub

    Public Sub EmergenteFac(ByVal Owner As Form)

        SelectedForm = SelectedTipoMov


        Dim control As New viewMovInvCantidad(GlobalModoPOS, Me.cmbSerieMovInv.Text, entsal)
        If FlyoutDialog.Show(Owner, control) = DialogResult.OK Then

            Call CargarGridTempMovInv()

            Me.txtMovInvFiltro.Text = ""
            Me.txtMovInvCodProd.select()


        End If

    End Sub



    'BOTON DE IMPRESIÓN PREVIA
    Private Sub btnMovInvImprimirPreview_Click(sender As Object, e As EventArgs) Handles btnMovInvImprimirPreview.Click

        Dim objInventarios As New classInventario(GlobalEmpNit, GlobalAnioProceso, GlobalMesProceso)

        If objInventarios.rpt_temp_movinv(Me.cmbSerieMovInv.Text, Double.Parse(Me.txtMovInvCorrelativo.Text), Me.txtMovInvFecha.DateTime) = True Then

        End If


    End Sub



    'elimina el movimiento temporal de inventario
    Private Function deleteTempMovinv() As Boolean

        Dim r As Boolean

        Using cn_temp As New SqlConnection(strSqlConectionString)
            If cn_temp.State <> ConnectionState.Open Then
                cn_temp.Open()
            End If

            Try
                Dim sql As String
                sql = "DELETE FROM TEMP_VENTAS WHERE EMPNIT=@EMPNIT And CODDOC=@CODDOC; "

                Dim cmd As New SqlCommand(sql, cn_temp)
                cmd.Parameters.AddWithValue("@EMPNIT", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@CODDOC", Me.cmbSerieMovInv.Text)
                cmd.ExecuteNonQuery()
                cmd.Dispose()

                r = True

            Catch ex As Exception
                GlobalDesError = ex.ToString
                r = False
            End Try

        End Using

        Return r

    End Function

    Private Function BACKUP_deleteTempMovinv() As Boolean

        Dim r As Boolean

        Using cn As New SqlConnection(strSqlConectionString)
            If cn.State <> ConnectionState.Open Then
                cn.Open()
            End If

            Try
                Dim sql As String
                sql = "DELETE FROM TEMP_VENTAS WHERE EMPNIT=@EMPNIT And CODDOC=@CODDOC; "

                Dim cmd As New SqlCommand(sql, cn)
                cmd.Parameters.AddWithValue("@EMPNIT", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@CODDOC", Me.cmbSerieMovInv.Text)
                'cmd.Parameters.AddWithValue("@USUARIO", GlobalNomUsuario)
                'cmd.Parameters.AddWithValue("@CORRELATIVO", Double.Parse(Me.txtMovInvCorrelativo.Text))
                cmd.ExecuteNonQuery()
                cmd.Dispose()

                r = True

            Catch ex As Exception
                GlobalDesError = ex.ToString
                r = False
            End Try

        End Using

        Return r

    End Function


    Public Sub CargarDGVListaProductos(ByVal NoFiltro As Integer) 'carga el dgv tanto en ventas como en movimientos inventario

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
            tipoprecio = "PRECIOS.PRECIO"


            Dim Filtro As String
            Filtro = Me.txtMovInvFiltro.Text


            Dim sql As String

            Dim selectfrom As String
            selectfrom = "Select top 1500  
                                PRODUCTOS.CODPROD, PRODUCTOS.CODPROD2, PRODUCTOS.DESPROD, PRODUCTOS.DESPROD2, PRODUCTOS.DESPROD3, PRODUCTOS.UXC, 
                                PRECIOS.CODMEDIDA, PRECIOS.EQUIVALE, PRECIOS.COSTO, " + tipoprecio + ", 
                                PRODUCTOS.CODMARCA, MARCAS.DESMARCA, PRODUCTOS.CODCLAUNO, CLASIFICACIONUNO.DESCLAUNO, PRODUCTOS.CODCLADOS, CLASIFICACIONDOS.DESCLADOS, 
                                CASE WHEN PRODUCTOS.TIPOPROD='S'THEN 0 ELSE (INVSALDO.SALDO/PRECIOS.EQUIVALE) END AS SALDO, 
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
                    sql = selectfrom & "(PRODUCTOS.DESPROD3 LIKE @FILTRO) AND (PRODUCTOS.EMPNIT = @EMPNIT) AND (INVSALDO.ANIO = @ANIO) AND (INVSALDO.MES = @MES) AND (PRODUCTOS.HABILITADO = 'SI') AND (PRODUCTOS.TIPOPROD=@T) ORDER BY PRODUCTOS.DESPROD"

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
                                FormatCurrency(dr(9)).ToString(), 'Q PRECIO
                                Integer.Parse(dr(17)),  'NF
                                Integer.Parse(dr(18))  'EXENTO
                          })
                    Catch ex As Exception
                        'Form1.Mensaje("El producto: " & dr(0).ToString & " " & Strings.UCase(dr(2).ToString) & " no ha sido guardado correctamente, vé al catálogo de productos y corrígelo")
                        strErrores = strErrores & " // " & "El producto: " & dr(0).ToString & " " & Strings.UCase(dr(2).ToString) & " no ha sido guardado correctamente"
                    End Try
                Loop

                cn.Close()

                If strErrores.Length = 0 Then
                Else
                    'Form1.Mensaje("Pueden haber productos mal guardados o sin precio, por favor verifica el archivo ErrorLog.exe")
                End If
            End Using


            Me.DGVMovInvListado.DataSource = Nothing
            Me.DGVMovInvListado.DataSource = tbl
            Me.DGVMovInvListado.select()


            For Each Row As DataGridViewRow In Me.DGVMovInvListado.Rows
                If Double.Parse(Row.Cells("EXISTENCIA").Value) <= 0 Then
                    Row.DefaultCellStyle.BackColor = Color.LightSalmon
                End If
            Next

            Call MostrarPintarColorExistenciasInv()


        Catch ex As Exception
            GlobalDesError = ex.ToString
            MsgBox(ex.ToString)
            'Form1.Mensaje("Tengo problemas para cargar la lista de productos")
        End Try


    End Sub

    ' VERIFICA EL NIVEL DE USUARIO PARA MOSTRAR LAS EXISTENCIAS / MOV INVENTARIOS
    Private Sub MostrarPintarColorExistenciasInv()
        If NivelUsuario = 1 Then
            Me.DGVMovInvListado.Columns.Item(16).Visible = True
            For Each Row As DataGridViewRow In Me.DGVMovInvListado.Rows
                If Double.Parse(Row.Cells("EXISTENCIA").Value) <= 0 Then
                    Row.DefaultCellStyle.BackColor = Color.LightSalmon
                End If
            Next
        End If
        If NivelUsuario = 2 Then
            If Form1.SwitchPermisoSup18.IsOn = True Then
                Me.DGVMovInvListado.Columns.Item(16).Visible = False
            Else
                For Each Row As DataGridViewRow In Me.DGVMovInvListado.Rows
                    If Double.Parse(Row.Cells("EXISTENCIA").Value) <= 0 Then
                        Row.DefaultCellStyle.BackColor = Color.LightSalmon
                    End If
                Next
            End If
        End If
        If NivelUsuario = 3 Then
            If Form1.SwitchPermisoOp18.IsOn = True Then
                Me.DGVMovInvListado.Columns.Item(16).Visible = False
            Else
                For Each Row As DataGridViewRow In Me.DGVMovInvListado.Rows
                    If Double.Parse(Row.Cells("EXISTENCIA").Value) <= 0 Then
                        Row.DefaultCellStyle.BackColor = Color.LightSalmon
                    End If
                Next
            End If
        End If
        If NivelUsuario = 4 Then
            If Form1.SwitchPermisoN418.IsOn = True Then
                Me.DGVMovInvListado.Columns.Item(16).Visible = False
            Else
                For Each Row As DataGridViewRow In Me.DGVMovInvListado.Rows
                    If Double.Parse(Row.Cells("EXISTENCIA").Value) <= 0 Then
                        Row.DefaultCellStyle.BackColor = Color.LightSalmon
                    End If
                Next
            End If
        End If
        If NivelUsuario = 5 Then
            If Form1.SwitchPermisoN518.IsOn = True Then
                Me.DGVMovInvListado.Columns.Item(16).Visible = False
            Else
                For Each Row As DataGridViewRow In Me.DGVMovInvListado.Rows
                    If Double.Parse(Row.Cells("EXISTENCIA").Value) <= 0 Then
                        Row.DefaultCellStyle.BackColor = Color.LightSalmon
                    End If
                Next
            End If
        End If
        If NivelUsuario = 6 Then
            If Form1.SwitchPermisoN618.IsOn = True Then
                Me.DGVMovInvListado.Columns.Item(16).Visible = False
            Else
                For Each Row As DataGridViewRow In Me.DGVMovInvListado.Rows
                    If Double.Parse(Row.Cells("Existencia").Value) <= 0 Then
                        Row.DefaultCellStyle.BackColor = Color.LightSalmon
                    End If
                Next
            End If
        End If

    End Sub


    Public Sub CargarGridTempMovInv()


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
        tbl.Columns.Add("DESCUENTO", GetType(String))
        tbl.Columns.Add("PAGAR", GetType(String))

        Dim varTotalCosto As Double = 0
        Dim varTotalPrecio As Double = 0
        Dim varTotalExento As Double = 0
        Dim varTotalIva As Double = 0
        Dim varTotalDescuento As Double = 0

        Using cn_temp As New SqlConnection(strSqlConectionString)
            If cn_temp.State <> ConnectionState.Open Then
                cn_temp.Open()
            End If

            'SE SELECCIONA SI CARGARÁ LA VENTA O LA COMPRA
            Dim SQL As String

            SQL = "SELECT ID,CODPROD,DESPROD,CODMEDIDA,CANTIDAD,PRECIO,TOTALPRECIO,TOTALUNIDADES,COSTO,TOTALCOSTO,TOTALBONIF, ISNULL(EXENTO,0) AS EXENTO, 
                    ISNULL(PRECIOSINIVA,0) AS PRECIOSINIVA, ISNULL(DESCUENTO,0) AS DESCUENTO 
                    FROM TEMP_VENTAS WHERE EMPNIT=@E AND CODDOC=@D 
                    ORDER BY ID DESC"


            Dim cmd As New SqlCommand(SQL, cn_temp)
            cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
            cmd.Parameters.AddWithValue("@D", Me.cmbSerieMovInv.Text)

            Dim dr As SqlDataReader
            dr = cmd.ExecuteReader
            Do While dr.Read
                tbl.Rows.Add(New Object() {
                             Integer.Parse(dr(0).ToString), 'ID
                             dr(1).ToString, 'CODPROD
                             dr(2).ToString, 'DESPROD
                             dr(3).ToString, 'CODMEDIDA
                             Double.Parse(dr(4).ToString), 'CANTIDAD
                             Double.Parse(dr(5).ToString), 'PRECIO
                             FormatCurrency(dr(5)).ToString,
                             Double.Parse(dr(6).ToString),'TOTALPRECIO
                             FormatCurrency(dr(6)).ToString,
                             Double.Parse(dr(7).ToString), 'TOTAL UNIDADES
                             FormatCurrency(dr(8)).ToString, 'COSTO
                             FormatCurrency(dr(9)).ToString, 'TOTALCOSTO
                             Double.Parse(dr(10).ToString), 'TOTALBONIF
                             Double.Parse(dr(8)), 'COSTO
                            Double.Parse(dr(9)), 'TOTALCOSTO
                            FormatCurrency(dr(13), 2).ToString, ' DESCUENTO
                            FormatCurrency(Double.Parse(dr(6)) - Double.Parse(dr(13)), 2).ToString 'PAGAR
                             })
                varTotalPrecio = varTotalPrecio + Double.Parse(dr(6))
                varTotalCosto = varTotalCosto + Double.Parse(dr(9))
                varTotalExento = varTotalExento + Double.Parse(dr(11))
                varTotalIva = varTotalIva + Double.Parse(dr(12))
                varTotalDescuento = varTotalDescuento + Double.Parse(dr(13))
            Loop
            dr.Close()
            cmd.Dispose()
            'cn.Close()
        End Using


        Me.GridTempMovInv.DataSource = tbl

        TryCast(Me.TileViewTempMovInv.TileTemplate(0), TileViewItemElement).Column = Me.TileViewTempMovInv.Columns("CODPROD")
        TryCast(Me.TileViewTempMovInv.TileTemplate(1), TileViewItemElement).Column = Me.TileViewTempMovInv.Columns("DESPROD")
        TryCast(Me.TileViewTempMovInv.TileTemplate(6), TileViewItemElement).Column = Me.TileViewTempMovInv.Columns("CODMEDIDA")
        TryCast(Me.TileViewTempMovInv.TileTemplate(3), TileViewItemElement).Column = Me.TileViewTempMovInv.Columns("CANTIDAD")
        TryCast(Me.TileViewTempMovInv.TileTemplate(7), TileViewItemElement).Column = Me.TileViewTempMovInv.Columns("StCOSTO")
        TryCast(Me.TileViewTempMovInv.TileTemplate(2), TileViewItemElement).Column = Me.TileViewTempMovInv.Columns("StTOTALCOSTO")

        Me.LbMovInvTotalCosto.Text = varTotalCosto
        Me.LbMovInvTotalPrecio.Text = varTotalPrecio

    End Sub



    Public Sub BACKUP_CargarGridTempMovInv()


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
        tbl.Columns.Add("DESCUENTO", GetType(String))
        tbl.Columns.Add("PAGAR", GetType(String))

        Dim varTotalCosto As Double = 0
        Dim varTotalPrecio As Double = 0
        Dim varTotalExento As Double = 0
        Dim varTotalIva As Double = 0
        Dim varTotalDescuento As Double = 0

        Using cn As New SqlConnection(strSqlConectionString)
            If cn.State <> ConnectionState.Open Then
                cn.Open()
            End If

            'SE SELECCIONA SI CARGARÁ LA VENTA O LA COMPRA
            Dim SQL As String

            SQL = "SELECT ID,CODPROD,DESPROD,CODMEDIDA,CANTIDAD,PRECIO,TOTALPRECIO,TOTALUNIDADES,COSTO,TOTALCOSTO,TOTALBONIF, ISNULL(EXENTO,0) AS EXENTO, 
                    ISNULL(PRECIOSINIVA,0) AS PRECIOSINIVA, ISNULL(DESCUENTO,0) AS DESCUENTO 
                    FROM TEMP_VENTAS WHERE EMPNIT=@E AND CODDOC=@D 
                    ORDER BY ID DESC"


            Dim cmd As New SqlCommand(SQL, cn)
            cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
            cmd.Parameters.AddWithValue("@D", Me.cmbSerieMovInv.Text)
            'cmd.Parameters.AddWithValue("@U", GlobalNomUsuario)


            Dim dr As SqlDataReader
            dr = cmd.ExecuteReader
            Do While dr.Read
                tbl.Rows.Add(New Object() {
                             Integer.Parse(dr(0).ToString), 'ID
                             dr(1).ToString, 'CODPROD
                             dr(2).ToString, 'DESPROD
                             dr(3).ToString, 'CODMEDIDA
                             Double.Parse(dr(4).ToString), 'CANTIDAD
                             Double.Parse(dr(5).ToString), 'PRECIO
                             FormatCurrency(dr(5)).ToString,
                             Double.Parse(dr(6).ToString),'TOTALPRECIO
                             FormatCurrency(dr(6)).ToString,
                             Double.Parse(dr(7).ToString), 'TOTAL UNIDADES
                             FormatCurrency(dr(8)).ToString, 'COSTO
                             FormatCurrency(dr(9)).ToString, 'TOTALCOSTO
                             Double.Parse(dr(10).ToString), 'TOTALBONIF
                             Double.Parse(dr(8)), 'COSTO
                            Double.Parse(dr(9)), 'TOTALCOSTO
                            FormatCurrency(dr(13), 2).ToString, ' DESCUENTO
                            FormatCurrency(Double.Parse(dr(6)) - Double.Parse(dr(13)), 2).ToString 'PAGAR
                             })
                varTotalPrecio = varTotalPrecio + Double.Parse(dr(6))
                varTotalCosto = varTotalCosto + Double.Parse(dr(9))
                varTotalExento = varTotalExento + Double.Parse(dr(11))
                varTotalIva = varTotalIva + Double.Parse(dr(12))
                varTotalDescuento = varTotalDescuento + Double.Parse(dr(13))
            Loop
            dr.Close()
            cmd.Dispose()
            'cn.Close()
        End Using


        Me.GridTempMovInv.DataSource = tbl

        TryCast(Me.TileViewTempMovInv.TileTemplate(0), TileViewItemElement).Column = Me.TileViewTempMovInv.Columns("CODPROD")
        TryCast(Me.TileViewTempMovInv.TileTemplate(1), TileViewItemElement).Column = Me.TileViewTempMovInv.Columns("DESPROD")
        TryCast(Me.TileViewTempMovInv.TileTemplate(6), TileViewItemElement).Column = Me.TileViewTempMovInv.Columns("CODMEDIDA")
        TryCast(Me.TileViewTempMovInv.TileTemplate(3), TileViewItemElement).Column = Me.TileViewTempMovInv.Columns("CANTIDAD")
        TryCast(Me.TileViewTempMovInv.TileTemplate(7), TileViewItemElement).Column = Me.TileViewTempMovInv.Columns("StCOSTO")
        TryCast(Me.TileViewTempMovInv.TileTemplate(2), TileViewItemElement).Column = Me.TileViewTempMovInv.Columns("StTOTALCOSTO")

        Me.LbMovInvTotalCosto.Text = varTotalCosto
        Me.LbMovInvTotalPrecio.Text = varTotalPrecio

    End Sub


    Private Sub cmbSerieMovInv_Leave(sender As Object, e As EventArgs) Handles cmbSerieMovInv.Leave
        Try
            Me.GridTempMovInv.DataSource = Nothing

            Call CargarCorrelativoMovinv()

            Call CargarDGVListaProductos(1)

            Call CargarGridTempMovInv()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub CargarCorrelativoMovinv()
        Try
            Me.txtMovInvCorrelativo.Text = objTipoDocumentos.GetCorrelativoDoc(Me.cmbSerieMovInv.Text).ToString
        Catch ex As Exception

        End Try
    End Sub

    Private Sub cmdMovInvGuardar_Click(sender As Object, e As EventArgs) Handles cmdMovInvGuardar.Click
        If Confirmacion("¿Está seguro que desea Guardar este movimiento?", Me.ParentForm) = True Then

            SelectedForm = SelectedTipoMov
            Call GuardarMovInv()

        End If
    End Sub



    Private Function GuardarMovInv() As Boolean

        If Me.cmbSerieMovInv.Text <> "" Then
        Else
            MsgBox("Seleccione una serie de movimiento válida")
            Exit Function
        End If

        SelectedForm = SelectedTipoMov

        Dim selectedCorrel As Double = Double.Parse(Me.txtMovInvCorrelativo.Text)

        Dim result As Boolean

        Call CargarCorrelativoMovinv()

        If Me.txtMovInvObs.Text <> "" Then
        Else
            Me.txtMovInvObs.Text = "SN"
        End If


        If insertMovinvDocumentos() = True Then


            selectedCorrel = Double.Parse(Me.txtMovInvCorrelativo.Text)

            'actualiza el correlativo y lo actualiza
            Me.txtMovInvCorrelativo.Text = objTipoDocumentos.UpdateCorrelativoDoc(Me.cmbSerieMovInv.Text, Double.Parse(Me.txtMovInvCorrelativo.Text)).ToString

            'elimina temp_ventas
            If deleteTempMovinv() = True Then
            Else
                MsgBox("No se pudo eliminar los datos temporales. Error: " + GlobalDesError)
            End If

            Dim objStock As New classStock
            If EntSal = "ENT" Then
                objStock.entrar_stock_documento(Me.cmbSerieMovInv.Text, selectedCorrel)
            Else
                objStock.sacar_stock_documento(Me.cmbSerieMovInv.Text, selectedCorrel)
            End If


        Else
            MsgBox("No se pudo guardar el documento. Error: " + GlobalDesError)
        End If


FINALIZAR:

        If SelectedForm = "INGINV" Then Call Form1.EnviarNotificacionesEmail(6, "Ares te informa: Ingreso de Inventario", "Se realizó el Ingreso No. " & Me.txtMovInvCorrelativo.Text & " realizado por el usuario " & GlobalNomUsuario)
        If SelectedForm = "SALINV" Then Call Form1.EnviarNotificacionesEmail(7, "Ares te informa: Salida de Inventario", "Se ingresó la salida No. " & Me.txtMovInvCorrelativo.Text & " realizado por el usuario " & GlobalNomUsuario)
        If SelectedForm = "TRASSAL" Then Call Form1.EnviarNotificacionesEmail(7, "Ares te informa: Traslado de salida de BODEGA", "Se ingresó el traslado No. " & Me.txtMovInvCorrelativo.Text & " realizado por el usuario " & GlobalNomUsuario)
        If SelectedForm = "TRASENT" Then Call Form1.EnviarNotificacionesEmail(7, "Ares te informa: Traslado de ingreso de BODEGA", "Se ingresó la entrada por traslado No. " & Me.txtMovInvCorrelativo.Text & " realizado por el usuario " & GlobalNomUsuario)
        If SelectedForm = "TRASSALSUC" Then Call Form1.EnviarNotificacionesEmail(7, "Ares te informa: Traslado de salida de SUCURSAL", "Se ingresó el traslado No. " & Me.txtMovInvCorrelativo.Text & " realizado por el usuario " & GlobalNomUsuario)
        If SelectedForm = "TRASENTSUC" Then Call Form1.EnviarNotificacionesEmail(7, "Ares te informa: Traslado de ingreso de SUCURSAL", "Se ingresó la entrada por traslado No. " & Me.txtMovInvCorrelativo.Text & " realizado por el usuario " & GlobalNomUsuario)

        'abre el reporte antes de recargar todo

        Call AbrirReporte_MovInv(Me.txtMovInvFecha.DateTime, Me.cmbSerieMovInv.Text, selectedCorrel)


        Me.GridTempMovInv.DataSource = Nothing

        Call CargarCorrelativoMovinv()

        Call CargarDGVListaProductos(1)

        Me.txtMovInvFiltro.Text = ""
        Me.LbMovInvTotalCosto.Text = "0.00"
        Me.LbMovInvTotalPrecio.Text = "0.00"
        Me.txtMovInvObs.Text = ""

        Call Form1.Mensaje("Movimiento registrado con éxito")

        Return result

    End Function

    'inserta el movimiento de inventario
    Private Function insertMovinvDocumentos() As Boolean
        Dim r As Boolean

        Using cn As New SqlConnection(strSqlConectionString)
            If cn.State <> ConnectionState.Open Then
                cn.Open()
            End If

            Try
                Dim sql As String
                sql = "INSERT INTO DOCUMENTOS (EMPNIT,ANIO,MES,DIA,FECHA,HORA,MINUTO,
							CODDOC,CORRELATIVO,CODCLIENTE,DOC_NIT,
							DOC_NOMCLIE,DOC_DIRCLIE,TOTALCOSTO,TOTALPRECIO,
							CODEMBARQUE,STATUS,CONCRE,USUARIO,CORTE,SERIEFAC,
							NOFAC,CODVEN,PAGO,VUELTO,MARCA,OBS, DOC_ABONO, DOC_SALDO
							) 
							VALUES
							(
							@EMPNIT,@ANIO,@MES,@DIA,@FECHA,@HORA,@MINUTO,@CODDOC,
							@CORRELATIVO,@CODCLIENTE,@NIT,@NOMBRE,@DIRECCION,
							@TOTALCOSTO,@TOTALPRECIO,@CODEMBARQUE,'O',@CONCRE,
							@USUARIO,'NO',@SERIEFAC,@NOFAC,@CODVEN,@PAGO,
							(@PAGO-@TOTALPRECIO),'NO',@OBS,@ABONO,@SALDO
							);"

                Dim cmd As New SqlCommand(sql, cn)
                cmd.Parameters.AddWithValue("@EMPNIT", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@ANIO", Me.txtMovInvFecha.DateTime.Year)
                cmd.Parameters.AddWithValue("@MES", Me.txtMovInvFecha.DateTime.Month)
                cmd.Parameters.AddWithValue("@DIA", Me.txtMovInvFecha.DateTime.Day)
                cmd.Parameters.AddWithValue("@FECHA", Me.txtMovInvFecha.DateTime)
                cmd.Parameters.AddWithValue("@HORA", Now.Hour)
                cmd.Parameters.AddWithValue("@MINUTO", Now.Minute)
                cmd.Parameters.AddWithValue("@CODDOC", Me.cmbSerieMovInv.Text.ToString)
                cmd.Parameters.AddWithValue("@CORRELATIVO", Double.Parse(Me.txtMovInvCorrelativo.Text))
                cmd.Parameters.AddWithValue("@CODCLIENTE", 0)
                cmd.Parameters.AddWithValue("@NIT", "CF")
                cmd.Parameters.AddWithValue("@NOMBRE", "BODEGA")
                cmd.Parameters.AddWithValue("@DIRECCION", "CIUDAD")
                cmd.Parameters.AddWithValue("@TOTALCOSTO", Double.Parse(Me.LbMovInvTotalCosto.Text))
                cmd.Parameters.AddWithValue("@TOTALPRECIO", Double.Parse(Me.LbMovInvTotalPrecio.Text))
                cmd.Parameters.AddWithValue("@PAGO", 0)
                cmd.Parameters.AddWithValue("@CODEMBARQUE", "GENERAL")
                cmd.Parameters.AddWithValue("@CONCRE", "CON") 'VentasConCre)
                cmd.Parameters.AddWithValue("@USUARIO", GlobalNomUsuario)
                cmd.Parameters.AddWithValue("@SERIEFAC", Me.cmbSerieMovInv.Text.ToString)
                cmd.Parameters.AddWithValue("@NOFAC", Me.txtMovInvCorrelativo.Text)
                cmd.Parameters.AddWithValue("@CODVEN", 1)
                cmd.Parameters.AddWithValue("@OBS", Me.txtMovInvObs.Text)
                cmd.Parameters.AddWithValue("@SALDO", 0)
                cmd.Parameters.AddWithValue("@ABONO", Double.Parse(Me.LbMovInvTotalPrecio.Text))
                Dim i As Integer = cmd.ExecuteNonQuery()

                If i > 0 Then


                    Dim sqlDocprod As String
                    sqlDocprod = getStrDocproductos(Me.cmbSerieMovInv.Text.ToString)



                    Dim cmdd As New SqlCommand(sqlDocprod, cn)
                    cmdd.Parameters.AddWithValue("@EMPNIT", GlobalEmpNit)
                    cmdd.Parameters.AddWithValue("@ANIO", Me.txtMovInvFecha.DateTime.Year)
                    cmdd.Parameters.AddWithValue("@MES", Me.txtMovInvFecha.DateTime.Month)
                    cmdd.Parameters.AddWithValue("@DIA", Me.txtMovInvFecha.DateTime.Day)
                    cmdd.Parameters.AddWithValue("@LU", Today.Date)
                    cmdd.Parameters.AddWithValue("@CODDOC", Me.cmbSerieMovInv.Text.ToString)
                    cmdd.Parameters.AddWithValue("@CORRELATIVO", Double.Parse(Me.txtMovInvCorrelativo.Text))
                    cmdd.CommandTimeout = 20
                    Dim ip As Integer = cmdd.ExecuteNonQuery()
                    If ip > 0 Then
                        r = True
                    Else
                        r = False
                    End If


                Else
                    r = False
                End If


            Catch ex As Exception
                GlobalDesError = ex.ToString
                MsgBox("Error al guardar el movimiento de inventario. Error: " + ex.ToString)
                r = False
            End Try

        End Using

        Return r

    End Function


    Private Function getStrDocproductos(ByVal coddoc As String) As String
        Dim strdocprod As String = ""
        Try
            Using cn_temp As New SqlConnection(strSqlConectionString)
                If cn_temp.State <> ConnectionState.Open Then
                    cn_temp.Open()
                End If

                Dim cmd As New SqlCommand("SELECT CODPROD, DESPROD, CODMEDIDA,EQUIVALE, CANTIDAD, TOTALUNIDADES,COSTO,PRECIO,TOTALCOSTO,TOTALPRECIO,BONIF,TOTALBONIF,
                                            NOSERIE,DESCUENTO,EXENTO,OBS,TIPOPROD FROM TEMP_VENTAS WHERE EMPNIT=@E AND CODDOC=@D", cn_temp)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@D", coddoc)
                Dim dr As SqlDataReader = cmd.ExecuteReader
                Do While dr.Read
                    strdocprod = strdocprod + "INSERT INTO DOCPRODUCTOS (EMPNIT,ANIO,MES,DIA,CODDOC,CORRELATIVO,CODPROD,DESPROD,CODMEDIDA,CANTIDAD,EQUIVALE,TOTALUNIDADES,
                                COSTO,PRECIO,TOTALCOSTO,TOTALPRECIO,ENTREGADOS_TOTALUNIDADES,ENTREGADOS_TOTALCOSTO,ENTREGADOS_TOTALPRECIO,
                                COSTOANTERIOR,COSTOPROMEDIO,CANTIDADBONIF,TOTALBONIF,LASTUPDATE) 
                            VALUES (@EMPNIT,@ANIO, @MES, @DIA, @CODDOC, @CORRELATIVO, '" + dr("CODPROD").ToString + "','" + (dr("DESPROD").ToString) + "',
                                '" + dr("CODMEDIDA").ToString + "'," + dr("CANTIDAD").ToString + "," + dr("EQUIVALE").ToString + ",
                            " + dr("TOTALUNIDADES").ToString + "," + dr("COSTO").ToString + "," + dr("PRECIO").ToString + "," + dr("TOTALCOSTO").ToString + ",
                                " + dr("TOTALPRECIO").ToString + "," + dr("TOTALUNIDADES").ToString + "," + dr("TOTALCOSTO").ToString + ",
                            " + dr("TOTALPRECIO").ToString + ",
                                " + dr("COSTO").ToString + "," + dr("COSTO").ToString + "," + dr("BONIF").ToString + ",
                            " + dr("TOTALBONIF").ToString + ",@LU);"
                Loop


            End Using

        Catch ex As Exception
            strdocprod = "SN"
        End Try

        Return strdocprod

    End Function


    Private Function BACKUP_insertMovinvDocumentos() As Boolean
        Dim r As Boolean

        Using cn As New SqlConnection(strSqlConectionString)
            If cn.State <> ConnectionState.Open Then
                cn.Open()
            End If

            Try
                Dim sql As String
                sql = "INSERT INTO DOCUMENTOS (EMPNIT,ANIO,MES,DIA,FECHA,HORA,MINUTO,
							CODDOC,CORRELATIVO,CODCLIENTE,DOC_NIT,
							DOC_NOMCLIE,DOC_DIRCLIE,TOTALCOSTO,TOTALPRECIO,
							CODEMBARQUE,STATUS,CONCRE,USUARIO,CORTE,SERIEFAC,
							NOFAC,CODVEN,PAGO,VUELTO,MARCA,OBS, DOC_ABONO, DOC_SALDO
							) 
							VALUES
							(
							@EMPNIT,@ANIO,@MES,@DIA,@FECHA,@HORA,@MINUTO,@CODDOC,
							@CORRELATIVO,@CODCLIENTE,@NIT,@NOMBRE,@DIRECCION,
							@TOTALCOSTO,@TOTALPRECIO,@CODEMBARQUE,'O',@CONCRE,
							@USUARIO,'NO',@SERIEFAC,@NOFAC,@CODVEN,@PAGO,
							(@PAGO-@TOTALPRECIO),'NO',@OBS,@ABONO,@SALDO
							);"

                Dim cmd As New SqlCommand(sql, cn)
                cmd.Parameters.AddWithValue("@EMPNIT", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@ANIO", Me.txtMovInvFecha.DateTime.Year)
                cmd.Parameters.AddWithValue("@MES", Me.txtMovInvFecha.DateTime.Month)
                cmd.Parameters.AddWithValue("@DIA", Me.txtMovInvFecha.DateTime.Day)
                cmd.Parameters.AddWithValue("@FECHA", Me.txtMovInvFecha.DateTime)
                cmd.Parameters.AddWithValue("@HORA", Now.Hour)
                cmd.Parameters.AddWithValue("@MINUTO", Now.Minute)
                cmd.Parameters.AddWithValue("@CODDOC", Me.cmbSerieMovInv.Text.ToString)
                cmd.Parameters.AddWithValue("@CORRELATIVO", Double.Parse(Me.txtMovInvCorrelativo.Text))
                cmd.Parameters.AddWithValue("@CODCLIENTE", 0)
                cmd.Parameters.AddWithValue("@NIT", "CF")
                cmd.Parameters.AddWithValue("@NOMBRE", "BODEGA")
                cmd.Parameters.AddWithValue("@DIRECCION", "CIUDAD")
                cmd.Parameters.AddWithValue("@TOTALCOSTO", Double.Parse(Me.LbMovInvTotalCosto.Text))
                cmd.Parameters.AddWithValue("@TOTALPRECIO", Double.Parse(Me.LbMovInvTotalPrecio.Text))
                cmd.Parameters.AddWithValue("@PAGO", 0)
                cmd.Parameters.AddWithValue("@CODEMBARQUE", "GENERAL")
                cmd.Parameters.AddWithValue("@CONCRE", "CON") 'VentasConCre)
                cmd.Parameters.AddWithValue("@USUARIO", GlobalNomUsuario)
                cmd.Parameters.AddWithValue("@SERIEFAC", Me.cmbSerieMovInv.Text.ToString)
                cmd.Parameters.AddWithValue("@NOFAC", Me.txtMovInvCorrelativo.Text)
                cmd.Parameters.AddWithValue("@CODVEN", 1)
                cmd.Parameters.AddWithValue("@OBS", Me.txtMovInvObs.Text)
                cmd.Parameters.AddWithValue("@SALDO", 0)
                cmd.Parameters.AddWithValue("@ABONO", Double.Parse(Me.LbMovInvTotalPrecio.Text))
                Dim i As Integer = cmd.ExecuteNonQuery()

                If i > 0 Then

                    Dim sqlDocprod As String
                    sqlDocprod = "INSERT INTO DOCPRODUCTOS (EMPNIT,ANIO,MES,DIA,CODDOC,CORRELATIVO,CODPROD,DESPROD,CODMEDIDA,CANTIDAD,EQUIVALE,TOTALUNIDADES,
                                COSTO,PRECIO,TOTALCOSTO,TOTALPRECIO,ENTREGADOS_TOTALUNIDADES,ENTREGADOS_TOTALCOSTO,ENTREGADOS_TOTALPRECIO,
                                COSTOANTERIOR,COSTOPROMEDIO,CANTIDADBONIF,TOTALBONIF,LASTUPDATE) 
                            SELECT EMPNIT,@ANIO AS ANIO, @MES AS MES,@DIA AS DIA, CODDOC, @CORRELATIVO AS CORRELATIVO, CODPROD,DESPROD,
                                CODMEDIDA,CANTIDAD,EQUIVALE,TOTALUNIDADES,COSTO,PRECIO,TOTALCOSTO,TOTALPRECIO,TOTALUNIDADES,TOTALCOSTO,TOTALPRECIO,
                                COSTO,COSTO,BONIF,TOTALBONIF,@LU AS LASTUPDATE
                                FROM TEMP_VENTAS 
                            WHERE EMPNIT=@EMPNIT AND CODDOC=@CODDOC ; "

                    Dim cmdd As New SqlCommand(sqlDocprod, cn)
                    cmdd.Parameters.AddWithValue("@EMPNIT", GlobalEmpNit)
                    cmdd.Parameters.AddWithValue("@ANIO", Me.txtMovInvFecha.DateTime.Year)
                    cmdd.Parameters.AddWithValue("@MES", Me.txtMovInvFecha.DateTime.Month)
                    cmdd.Parameters.AddWithValue("@DIA", Me.txtMovInvFecha.DateTime.Day)
                    cmdd.Parameters.AddWithValue("@LU", Today.Date)
                    cmdd.Parameters.AddWithValue("@CODDOC", Me.cmbSerieMovInv.Text.ToString)
                    cmdd.Parameters.AddWithValue("@CORRELATIVO", Double.Parse(Me.txtMovInvCorrelativo.Text))
                    cmdd.CommandTimeout = 20
                    Dim ip As Integer = cmdd.ExecuteNonQuery()
                    If ip > 0 Then
                        r = True
                    Else
                        r = False
                    End If

                Else
                    r = False
                End If


            Catch ex As Exception
                GlobalDesError = ex.ToString
                MsgBox("Error al guardar el movimiento de inventario. Error: " + ex.ToString)
                r = False
            End Try

        End Using

        Return r

    End Function



End Class

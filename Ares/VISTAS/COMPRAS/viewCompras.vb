Imports System.Data.SqlClient
Imports System.Threading.Tasks
Imports DevExpress.XtraBars.Docking2010.Customization
Imports DevExpress.XtraGrid.Views.Tile
Imports DevExpress.XtraGrid.Views.Tile.ViewInfo

Public Class viewCompras


    Dim objProducto As New ClassProductos
    Dim objTipodocumentos As New ClassTipoDocumentos(GlobalEmpNit)
    Dim objConection As New classConection(cn)

    Private Sub viewCompras_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.txtComprasFecha.DateTime = Today.Date

        Call CargarComboboxes()


        'BLOQUEA LA FECHA SI NO ES ADMINISTRADOR
        If NivelUsuario > 1 Then
            Me.txtComprasFecha.Enabled = False
        End If

        Call CargarGridTempLocal()

        Call CargarDGVListaProductosCompras(1)

        Call CargarComboProveedores()


    End Sub

    Private Sub CargarComboProveedores()
        Dim tbl As New DataTable
        With tbl.Columns
            .Add("CODPROV", GetType(Integer))
            .Add("DESPROV", GetType(String))
        End With

        With tbl.Rows
            .Add(New Object() {0, "Todos los proveedores"})
        End With

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("SELECT CODPROV, EMPRESA FROM PROVEEDORES WHERE EMPNIT=@E ORDER BY EMPRESA", cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                Dim dr As SqlDataReader = cmd.ExecuteReader
                Do While dr.Read
                    tbl.Rows.Add(New Object() {CType(dr(0), Integer), dr(1).ToString})
                Loop

            End Using

        Catch ex As Exception

        End Try

        With Me.cmbTipoProveedor
            .DataSource = tbl
            .ValueMember = "CODPROV"
            .DisplayMember = "DESPROV"
            .SelectedIndex = 0
        End With

    End Sub

#Region " ** INICIALIZADORES ** "

    Dim ComprasTotalCosto, ComprasTotalPrecio As Double


    Private Sub CargarComboboxes()


        With Me.cmbCoddoc
            .DataSource = objTipodocumentos.tblCoddoc("COM")
            .DisplayMember = "CODDOC"
            .ValueMember = "CODDOC"
            .SelectedValue = GlobalCoddocCOMPRA
        End With
        'CARGA EL CORRELATIVO
        Me.txtComprasCorrelativo.Text = objTipodocumentos.GetCorrelativoDoc(Me.cmbCoddoc.SelectedValue.ToString).ToString

        'CARGA COMBOS EMPLEADOS
        Dim ObjEmpleados As New ClassEmpleados
        Dim tblVend As New DataTable

        tblVend = ObjEmpleados.tblListaEmpleadosTipo(GlobalEmpNit, 3)
        Try
            'VENDEDORES EN COMPRAS
            With Me.cmbComprasVendedor
                .DataSource = tblVend
                .DisplayMember = "NOMEMP"
                .ValueMember = "CODEMP"
                .SelectedIndex = 0
            End With
        Catch ex As Exception

        End Try

        'CARGA EL COMBO DE CONTADO Y CREDITO
        Dim tb As New DataTable
        With tb.Columns
            .Add("COD", GetType(String))
            .Add("DES", GetType(String))
        End With

        With tb.Rows
            .Add(New Object() {"CON", "CONTADO"})
            .Add(New Object() {"CRE", "CREDITO"})
        End With

        With Me.cmbComprasConCre
            .DataSource = tb
            .ValueMember = "COD"
            .DisplayMember = "DES"
        End With


    End Sub


    Public Async Sub CargarDGVListaProductosCompras(ByVal NoFiltro As Integer)


        Dim codprov As Integer = 0
        codprov = CType(Me.cmbTipoProveedor.SelectedValue, Integer)

        If codprov = 0 Then
            If Me.txtComprasFiltro.Text.Length > 0 Then
                NoFiltro = 2
            Else
                NoFiltro = 1
            End If
        Else
            If Me.txtComprasFiltro.Text.Length > 0 Then
                NoFiltro = 2
            Else
                NoFiltro = 0
            End If
        End If


        Dim strerrores As String = ""
        Dim objF As New classFunciones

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


        Dim sql As String = ""

        Select Case NoFiltro

            Case 0 'proveedor

                sql = "SELECT  PRODUCTOS.CODPROD, PRODUCTOS.CODPROD2, PRODUCTOS.DESPROD, PRODUCTOS.DESPROD2, PRODUCTOS.DESPROD3, PRODUCTOS.UXC, PRECIOS.CODMEDIDA, PRECIOS.EQUIVALE, PRECIOS.COSTO, 
                         PRECIOS.PRECIO, PRODUCTOS.CODMARCA, MARCAS.DESMARCA, PRODUCTOS.CODCLAUNO, CLASIFICACIONUNO.DESCLAUNO, PRODUCTOS.CODCLADOS, CLASIFICACIONDOS.DESCLADOS, 
                         PRODUCTOS.EXISTENCIA / PRECIOS.EQUIVALE AS SALDO, PRODUCTOS.EMPNIT
                    FROM            PRECIOS RIGHT OUTER JOIN
                         MARCAS RIGHT OUTER JOIN
                         CLASIFICACIONDOS RIGHT OUTER JOIN
                         PRODUCTOS ON CLASIFICACIONDOS.EMPNIT = PRODUCTOS.EMPNIT AND CLASIFICACIONDOS.CODCLADOS = PRODUCTOS.CODCLADOS LEFT OUTER JOIN
                         CLASIFICACIONUNO ON PRODUCTOS.EMPNIT = CLASIFICACIONUNO.EMPNIT AND PRODUCTOS.CODCLAUNO = CLASIFICACIONUNO.CODCLAUNO ON MARCAS.EMPNIT = PRODUCTOS.EMPNIT AND 
                         MARCAS.CODMARCA = PRODUCTOS.CODMARCA ON PRECIOS.CODPROD = PRODUCTOS.CODPROD AND PRECIOS.EMPNIT = PRODUCTOS.EMPNIT
                    WHERE        (PRODUCTOS.EMPNIT = @EMPNIT) AND (PRODUCTOS.HABILITADO = 'SI') AND (PRODUCTOS.TIPOPROD = @TP) AND PRODUCTOS.CODCLADOS=" + codprov.ToString + "
                    ORDER BY PRODUCTOS.DESPROD"

            Case 1 'todos
                'sql = "ComprasCargarListaProductos"
                sql = "SELECT  PRODUCTOS.CODPROD, PRODUCTOS.CODPROD2, PRODUCTOS.DESPROD, PRODUCTOS.DESPROD2, PRODUCTOS.DESPROD3, PRODUCTOS.UXC, PRECIOS.CODMEDIDA, PRECIOS.EQUIVALE, PRECIOS.COSTO, 
                         PRECIOS.PRECIO, PRODUCTOS.CODMARCA, MARCAS.DESMARCA, PRODUCTOS.CODCLAUNO, CLASIFICACIONUNO.DESCLAUNO, PRODUCTOS.CODCLADOS, CLASIFICACIONDOS.DESCLADOS, 
                         PRODUCTOS.EXISTENCIA / PRECIOS.EQUIVALE AS SALDO, PRODUCTOS.EMPNIT
                    FROM            PRECIOS RIGHT OUTER JOIN
                         MARCAS RIGHT OUTER JOIN
                         CLASIFICACIONDOS RIGHT OUTER JOIN
                         PRODUCTOS ON CLASIFICACIONDOS.EMPNIT = PRODUCTOS.EMPNIT AND CLASIFICACIONDOS.CODCLADOS = PRODUCTOS.CODCLADOS LEFT OUTER JOIN
                         CLASIFICACIONUNO ON PRODUCTOS.EMPNIT = CLASIFICACIONUNO.EMPNIT AND PRODUCTOS.CODCLAUNO = CLASIFICACIONUNO.CODCLAUNO ON MARCAS.EMPNIT = PRODUCTOS.EMPNIT AND 
                         MARCAS.CODMARCA = PRODUCTOS.CODMARCA ON PRECIOS.CODPROD = PRODUCTOS.CODPROD AND PRECIOS.EMPNIT = PRODUCTOS.EMPNIT
                    WHERE        (PRODUCTOS.EMPNIT = @EMPNIT) AND (PRODUCTOS.HABILITADO = 'SI') AND (PRODUCTOS.TIPOPROD = @TP)
                    ORDER BY PRODUCTOS.DESPROD"
            Case 2 'por descripcion
                'sql = "ComprasCargarListaProductosDescripcion"
                sql = "SELECT        PRODUCTOS.CODPROD, PRODUCTOS.CODPROD2, PRODUCTOS.DESPROD, PRODUCTOS.DESPROD2, PRODUCTOS.DESPROD3, PRODUCTOS.UXC, PRECIOS.CODMEDIDA, PRECIOS.EQUIVALE, PRECIOS.COSTO, 
                         PRECIOS.PRECIO, PRODUCTOS.CODMARCA, MARCAS.DESMARCA, PRODUCTOS.CODCLAUNO, CLASIFICACIONUNO.DESCLAUNO, PRODUCTOS.CODCLADOS, CLASIFICACIONDOS.DESCLADOS, 
                         PRODUCTOS.EXISTENCIA / PRECIOS.EQUIVALE AS SALDO
                    FROM            PRECIOS RIGHT OUTER JOIN
                         MARCAS RIGHT OUTER JOIN
                         CLASIFICACIONDOS RIGHT OUTER JOIN
                         PRODUCTOS ON CLASIFICACIONDOS.EMPNIT = PRODUCTOS.EMPNIT AND CLASIFICACIONDOS.CODCLADOS = PRODUCTOS.CODCLADOS LEFT OUTER JOIN
                         CLASIFICACIONUNO ON PRODUCTOS.EMPNIT = CLASIFICACIONUNO.EMPNIT AND PRODUCTOS.CODCLAUNO = CLASIFICACIONUNO.CODCLAUNO ON MARCAS.EMPNIT = PRODUCTOS.EMPNIT AND 
                         MARCAS.CODMARCA = PRODUCTOS.CODMARCA ON PRECIOS.CODPROD = PRODUCTOS.CODPROD AND PRECIOS.EMPNIT = PRODUCTOS.EMPNIT
                    WHERE        (PRODUCTOS.DESPROD LIKE @FILTRO) AND (PRODUCTOS.EMPNIT = @EMPNIT) AND (PRODUCTOS.HABILITADO = 'SI') AND (PRODUCTOS.TIPOPROD = @TP)
                    ORDER BY PRODUCTOS.DESPROD"

            Case 3 'por componente
                'sql = "ComprasCargarListaProductosDescripcion2"
                sql = "SELECT        PRODUCTOS.CODPROD, PRODUCTOS.CODPROD2, PRODUCTOS.DESPROD, PRODUCTOS.DESPROD2, PRODUCTOS.DESPROD3, PRODUCTOS.UXC, PRECIOS.CODMEDIDA, PRECIOS.EQUIVALE, PRECIOS.COSTO, 
                         PRECIOS.PRECIO, PRODUCTOS.CODMARCA, MARCAS.DESMARCA, PRODUCTOS.CODCLAUNO, CLASIFICACIONUNO.DESCLAUNO, PRODUCTOS.CODCLADOS, CLASIFICACIONDOS.DESCLADOS, 
                         PRODUCTOS.EXISTENCIA / PRECIOS.EQUIVALE AS SALDO
                        FROM            PRECIOS RIGHT OUTER JOIN
                         MARCAS RIGHT OUTER JOIN
                         CLASIFICACIONDOS RIGHT OUTER JOIN
                         PRODUCTOS ON CLASIFICACIONDOS.EMPNIT = PRODUCTOS.EMPNIT AND CLASIFICACIONDOS.CODCLADOS = PRODUCTOS.CODCLADOS LEFT OUTER JOIN
                         CLASIFICACIONUNO ON PRODUCTOS.EMPNIT = CLASIFICACIONUNO.EMPNIT AND PRODUCTOS.CODCLAUNO = CLASIFICACIONUNO.CODCLAUNO ON MARCAS.EMPNIT = PRODUCTOS.EMPNIT AND 
                         MARCAS.CODMARCA = PRODUCTOS.CODMARCA ON PRECIOS.CODPROD = PRODUCTOS.CODPROD AND PRECIOS.EMPNIT = PRODUCTOS.EMPNIT
                    WHERE        (PRODUCTOS.DESPROD2 LIKE @FILTRO) AND (PRODUCTOS.EMPNIT = @EMPNIT) AND (PRODUCTOS.HABILITADO = 'SI') AND (PRODUCTOS.TIPOPROD = @TP)
                    ORDER BY PRODUCTOS.DESPROD"
            Case 4 'por uso
                'sql = "ComprasCargarListaProductosDescripcion3"
                sql = "SELECT        PRODUCTOS.CODPROD, PRODUCTOS.CODPROD2, PRODUCTOS.DESPROD, PRODUCTOS.DESPROD2, PRODUCTOS.DESPROD3, PRODUCTOS.UXC, PRECIOS.CODMEDIDA, PRECIOS.EQUIVALE, PRECIOS.COSTO, 
                         PRECIOS.PRECIO, PRODUCTOS.CODMARCA, MARCAS.DESMARCA, PRODUCTOS.CODCLAUNO, CLASIFICACIONUNO.DESCLAUNO, PRODUCTOS.CODCLADOS, CLASIFICACIONDOS.DESCLADOS, 
                         PRODUCTOS.EXISTENCIA / PRECIOS.EQUIVALE AS SALDO
                    FROM            PRECIOS RIGHT OUTER JOIN
                         MARCAS RIGHT OUTER JOIN
                         CLASIFICACIONDOS RIGHT OUTER JOIN
                         PRODUCTOS ON CLASIFICACIONDOS.EMPNIT = PRODUCTOS.EMPNIT AND CLASIFICACIONDOS.CODCLADOS = PRODUCTOS.CODCLADOS LEFT OUTER JOIN
                         CLASIFICACIONUNO ON PRODUCTOS.EMPNIT = CLASIFICACIONUNO.EMPNIT AND PRODUCTOS.CODCLAUNO = CLASIFICACIONUNO.CODCLAUNO ON MARCAS.EMPNIT = PRODUCTOS.EMPNIT AND 
                         MARCAS.CODMARCA = PRODUCTOS.CODMARCA ON PRECIOS.CODPROD = PRODUCTOS.CODPROD AND PRECIOS.EMPNIT = PRODUCTOS.EMPNIT
                    WHERE        (PRODUCTOS.DESPROD3 LIKE @FILTRO) AND (PRODUCTOS.EMPNIT = @EMPNIT) AND (PRODUCTOS.HABILITADO = 'SI') AND (PRODUCTOS.TIPOPROD = @TP)
                    ORDER BY PRODUCTOS.DESPROD"
            Case 5 'por marca
                'sql = "ComprasCargarListaProductosMarca"
                sql = "SELECT        PRODUCTOS.CODPROD, PRODUCTOS.CODPROD2, PRODUCTOS.DESPROD, PRODUCTOS.DESPROD2, PRODUCTOS.DESPROD3, PRODUCTOS.UXC, PRECIOS.CODMEDIDA, PRECIOS.EQUIVALE, PRECIOS.COSTO, 
                         PRECIOS.PRECIO, PRODUCTOS.CODMARCA, MARCAS.DESMARCA, PRODUCTOS.CODCLAUNO, CLASIFICACIONUNO.DESCLAUNO, PRODUCTOS.CODCLADOS, CLASIFICACIONDOS.DESCLADOS, 
                         PRODUCTOS.EXISTENCIA / PRECIOS.EQUIVALE AS SALDO
                    FROM            PRECIOS RIGHT OUTER JOIN
                         MARCAS RIGHT OUTER JOIN
                         CLASIFICACIONDOS RIGHT OUTER JOIN
                         PRODUCTOS ON CLASIFICACIONDOS.EMPNIT = PRODUCTOS.EMPNIT AND CLASIFICACIONDOS.CODCLADOS = PRODUCTOS.CODCLADOS LEFT OUTER JOIN
                         CLASIFICACIONUNO ON PRODUCTOS.EMPNIT = CLASIFICACIONUNO.EMPNIT AND PRODUCTOS.CODCLAUNO = CLASIFICACIONUNO.CODCLAUNO ON MARCAS.EMPNIT = PRODUCTOS.EMPNIT AND 
                         MARCAS.CODMARCA = PRODUCTOS.CODMARCA ON PRECIOS.CODPROD = PRODUCTOS.CODPROD AND PRECIOS.EMPNIT = PRODUCTOS.EMPNIT
                    WHERE        (MARCAS.DESMARCA LIKE @FILTRO) AND (PRODUCTOS.EMPNIT = @EMPNIT) AND (PRODUCTOS.HABILITADO = 'SI') AND (PRODUCTOS.TIPOPROD = @TP)
                    ORDER BY PRODUCTOS.DESPROD"

        End Select


        Using cn As New SqlConnection(strSqlConectionString)
            If cn.State <> ConnectionState.Open Then
                cn.Open()
            End If

            Dim cmd As New SqlCommand(sql, cn)
            'cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@EMPNIT", GlobalEmpNit)
            cmd.Parameters.AddWithValue("@TP", "P")

            If NoFiltro > 1 Then
                cmd.Parameters.AddWithValue("@FILTRO", "%" & Me.txtComprasFiltro.Text & "%")
            End If

            Dim dr As SqlDataReader
            dr = cmd.ExecuteReader

            Do While dr.Read
                Try
                    tbl.Rows.Add(New Object() {
                             dr(0).ToString,
                             dr(1).ToString,
                             dr(2).ToString,
                             dr(3).ToString,
                             dr(4).ToString,
                             dr(5),
                             dr(6),
                             dr(7),
                             FormatNumber(Double.Parse(dr(8).ToString), 2),
                             FormatNumber(Double.Parse(dr(9).ToString), 2),
                             dr(10), dr(11).ToString,
                             dr(12), dr(13).ToString,
                             dr(14), dr(15).ToString,
                             Double.Parse(dr(16).ToString),
                             FormatCurrency(dr(8)).ToString
                             })
                Catch ex As Exception
                    strerrores = strerrores & " // " & "El producto: " & dr(0).ToString & " " & Strings.UCase(dr(2).ToString) & " no ha sido guardado correctamente"
                End Try
            Loop

            dr.Close()
            'cn.Close()

            Me.DGV_ListadoProductosCompras.DataSource = tbl


            'BLOQUEA LA COLUMNA DE EXISTENCIAS SEGUN SEA EL PERMISO QUE TENGAN
            Call MostrarPintarColorExistenciasCompras()

            'MANEJO DE ERRORES EN PRODUCTOS
            If strerrores.Length = 0 Then
            Else
                'Mensaje("Pueden haber productos mal guardados o sin precio, por favor verifica el archivo ErrorLog.exe")
            End If
        End Using


    End Sub


    Public Async Sub CargarDGVListaProductosCompras_xx(ByVal NoFiltro As Integer)

        Dim strerrores As String = ""
        Dim objF As New classFunciones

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


        Dim sql As String = ""

        Select Case NoFiltro
            Case 1 'todos
                'sql = "ComprasCargarListaProductos"
                sql = "SELECT  PRODUCTOS.CODPROD, PRODUCTOS.CODPROD2, PRODUCTOS.DESPROD, PRODUCTOS.DESPROD2, PRODUCTOS.DESPROD3, PRODUCTOS.UXC, PRECIOS.CODMEDIDA, PRECIOS.EQUIVALE, PRECIOS.COSTO, 
                         PRECIOS.PRECIO, PRODUCTOS.CODMARCA, MARCAS.DESMARCA, PRODUCTOS.CODCLAUNO, CLASIFICACIONUNO.DESCLAUNO, PRODUCTOS.CODCLADOS, CLASIFICACIONDOS.DESCLADOS, 
                         PRODUCTOS.EXISTENCIA / PRECIOS.EQUIVALE AS SALDO, PRODUCTOS.EMPNIT
                    FROM            PRECIOS RIGHT OUTER JOIN
                         MARCAS RIGHT OUTER JOIN
                         CLASIFICACIONDOS RIGHT OUTER JOIN
                         PRODUCTOS ON CLASIFICACIONDOS.EMPNIT = PRODUCTOS.EMPNIT AND CLASIFICACIONDOS.CODCLADOS = PRODUCTOS.CODCLADOS LEFT OUTER JOIN
                         CLASIFICACIONUNO ON PRODUCTOS.EMPNIT = CLASIFICACIONUNO.EMPNIT AND PRODUCTOS.CODCLAUNO = CLASIFICACIONUNO.CODCLAUNO ON MARCAS.EMPNIT = PRODUCTOS.EMPNIT AND 
                         MARCAS.CODMARCA = PRODUCTOS.CODMARCA ON PRECIOS.CODPROD = PRODUCTOS.CODPROD AND PRECIOS.EMPNIT = PRODUCTOS.EMPNIT
                    WHERE        (PRODUCTOS.EMPNIT = @EMPNIT) AND (PRODUCTOS.HABILITADO = 'SI') AND (PRODUCTOS.TIPOPROD = @TP)
                    ORDER BY PRODUCTOS.DESPROD"
            Case 2 'por descripcion
                'sql = "ComprasCargarListaProductosDescripcion"
                sql = "SELECT        PRODUCTOS.CODPROD, PRODUCTOS.CODPROD2, PRODUCTOS.DESPROD, PRODUCTOS.DESPROD2, PRODUCTOS.DESPROD3, PRODUCTOS.UXC, PRECIOS.CODMEDIDA, PRECIOS.EQUIVALE, PRECIOS.COSTO, 
                         PRECIOS.PRECIO, PRODUCTOS.CODMARCA, MARCAS.DESMARCA, PRODUCTOS.CODCLAUNO, CLASIFICACIONUNO.DESCLAUNO, PRODUCTOS.CODCLADOS, CLASIFICACIONDOS.DESCLADOS, 
                         PRODUCTOS.EXISTENCIA / PRECIOS.EQUIVALE AS SALDO
                    FROM            PRECIOS RIGHT OUTER JOIN
                         MARCAS RIGHT OUTER JOIN
                         CLASIFICACIONDOS RIGHT OUTER JOIN
                         PRODUCTOS ON CLASIFICACIONDOS.EMPNIT = PRODUCTOS.EMPNIT AND CLASIFICACIONDOS.CODCLADOS = PRODUCTOS.CODCLADOS LEFT OUTER JOIN
                         CLASIFICACIONUNO ON PRODUCTOS.EMPNIT = CLASIFICACIONUNO.EMPNIT AND PRODUCTOS.CODCLAUNO = CLASIFICACIONUNO.CODCLAUNO ON MARCAS.EMPNIT = PRODUCTOS.EMPNIT AND 
                         MARCAS.CODMARCA = PRODUCTOS.CODMARCA ON PRECIOS.CODPROD = PRODUCTOS.CODPROD AND PRECIOS.EMPNIT = PRODUCTOS.EMPNIT
                    WHERE        (PRODUCTOS.DESPROD LIKE @FILTRO) AND (PRODUCTOS.EMPNIT = @EMPNIT) AND (PRODUCTOS.HABILITADO = 'SI') AND (PRODUCTOS.TIPOPROD = @TP)
                    ORDER BY PRODUCTOS.DESPROD"

            Case 3 'por componente
                'sql = "ComprasCargarListaProductosDescripcion2"
                sql = "SELECT        PRODUCTOS.CODPROD, PRODUCTOS.CODPROD2, PRODUCTOS.DESPROD, PRODUCTOS.DESPROD2, PRODUCTOS.DESPROD3, PRODUCTOS.UXC, PRECIOS.CODMEDIDA, PRECIOS.EQUIVALE, PRECIOS.COSTO, 
                         PRECIOS.PRECIO, PRODUCTOS.CODMARCA, MARCAS.DESMARCA, PRODUCTOS.CODCLAUNO, CLASIFICACIONUNO.DESCLAUNO, PRODUCTOS.CODCLADOS, CLASIFICACIONDOS.DESCLADOS, 
                         PRODUCTOS.EXISTENCIA / PRECIOS.EQUIVALE AS SALDO
                        FROM            PRECIOS RIGHT OUTER JOIN
                         MARCAS RIGHT OUTER JOIN
                         CLASIFICACIONDOS RIGHT OUTER JOIN
                         PRODUCTOS ON CLASIFICACIONDOS.EMPNIT = PRODUCTOS.EMPNIT AND CLASIFICACIONDOS.CODCLADOS = PRODUCTOS.CODCLADOS LEFT OUTER JOIN
                         CLASIFICACIONUNO ON PRODUCTOS.EMPNIT = CLASIFICACIONUNO.EMPNIT AND PRODUCTOS.CODCLAUNO = CLASIFICACIONUNO.CODCLAUNO ON MARCAS.EMPNIT = PRODUCTOS.EMPNIT AND 
                         MARCAS.CODMARCA = PRODUCTOS.CODMARCA ON PRECIOS.CODPROD = PRODUCTOS.CODPROD AND PRECIOS.EMPNIT = PRODUCTOS.EMPNIT
                    WHERE        (PRODUCTOS.DESPROD2 LIKE @FILTRO) AND (PRODUCTOS.EMPNIT = @EMPNIT) AND (PRODUCTOS.HABILITADO = 'SI') AND (PRODUCTOS.TIPOPROD = @TP)
                    ORDER BY PRODUCTOS.DESPROD"
            Case 4 'por uso
                'sql = "ComprasCargarListaProductosDescripcion3"
                sql = "SELECT        PRODUCTOS.CODPROD, PRODUCTOS.CODPROD2, PRODUCTOS.DESPROD, PRODUCTOS.DESPROD2, PRODUCTOS.DESPROD3, PRODUCTOS.UXC, PRECIOS.CODMEDIDA, PRECIOS.EQUIVALE, PRECIOS.COSTO, 
                         PRECIOS.PRECIO, PRODUCTOS.CODMARCA, MARCAS.DESMARCA, PRODUCTOS.CODCLAUNO, CLASIFICACIONUNO.DESCLAUNO, PRODUCTOS.CODCLADOS, CLASIFICACIONDOS.DESCLADOS, 
                         PRODUCTOS.EXISTENCIA / PRECIOS.EQUIVALE AS SALDO
                    FROM            PRECIOS RIGHT OUTER JOIN
                         MARCAS RIGHT OUTER JOIN
                         CLASIFICACIONDOS RIGHT OUTER JOIN
                         PRODUCTOS ON CLASIFICACIONDOS.EMPNIT = PRODUCTOS.EMPNIT AND CLASIFICACIONDOS.CODCLADOS = PRODUCTOS.CODCLADOS LEFT OUTER JOIN
                         CLASIFICACIONUNO ON PRODUCTOS.EMPNIT = CLASIFICACIONUNO.EMPNIT AND PRODUCTOS.CODCLAUNO = CLASIFICACIONUNO.CODCLAUNO ON MARCAS.EMPNIT = PRODUCTOS.EMPNIT AND 
                         MARCAS.CODMARCA = PRODUCTOS.CODMARCA ON PRECIOS.CODPROD = PRODUCTOS.CODPROD AND PRECIOS.EMPNIT = PRODUCTOS.EMPNIT
                    WHERE        (PRODUCTOS.DESPROD3 LIKE @FILTRO) AND (PRODUCTOS.EMPNIT = @EMPNIT) AND (PRODUCTOS.HABILITADO = 'SI') AND (PRODUCTOS.TIPOPROD = @TP)
                    ORDER BY PRODUCTOS.DESPROD"
            Case 5 'por marca
                'sql = "ComprasCargarListaProductosMarca"
                sql = "SELECT        PRODUCTOS.CODPROD, PRODUCTOS.CODPROD2, PRODUCTOS.DESPROD, PRODUCTOS.DESPROD2, PRODUCTOS.DESPROD3, PRODUCTOS.UXC, PRECIOS.CODMEDIDA, PRECIOS.EQUIVALE, PRECIOS.COSTO, 
                         PRECIOS.PRECIO, PRODUCTOS.CODMARCA, MARCAS.DESMARCA, PRODUCTOS.CODCLAUNO, CLASIFICACIONUNO.DESCLAUNO, PRODUCTOS.CODCLADOS, CLASIFICACIONDOS.DESCLADOS, 
                         PRODUCTOS.EXISTENCIA / PRECIOS.EQUIVALE AS SALDO
                    FROM            PRECIOS RIGHT OUTER JOIN
                         MARCAS RIGHT OUTER JOIN
                         CLASIFICACIONDOS RIGHT OUTER JOIN
                         PRODUCTOS ON CLASIFICACIONDOS.EMPNIT = PRODUCTOS.EMPNIT AND CLASIFICACIONDOS.CODCLADOS = PRODUCTOS.CODCLADOS LEFT OUTER JOIN
                         CLASIFICACIONUNO ON PRODUCTOS.EMPNIT = CLASIFICACIONUNO.EMPNIT AND PRODUCTOS.CODCLAUNO = CLASIFICACIONUNO.CODCLAUNO ON MARCAS.EMPNIT = PRODUCTOS.EMPNIT AND 
                         MARCAS.CODMARCA = PRODUCTOS.CODMARCA ON PRECIOS.CODPROD = PRODUCTOS.CODPROD AND PRECIOS.EMPNIT = PRODUCTOS.EMPNIT
                    WHERE        (MARCAS.DESMARCA LIKE @FILTRO) AND (PRODUCTOS.EMPNIT = @EMPNIT) AND (PRODUCTOS.HABILITADO = 'SI') AND (PRODUCTOS.TIPOPROD = @TP)
                    ORDER BY PRODUCTOS.DESPROD"

        End Select



        Using cn As New SqlConnection(strSqlConectionString)
            If cn.State <> ConnectionState.Open Then
                cn.Open()
            End If

            Dim cmd As New SqlCommand(sql, cn)
            'cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@EMPNIT", GlobalEmpNit)
            cmd.Parameters.AddWithValue("@TP", "P")

            If NoFiltro > 1 Then
                cmd.Parameters.AddWithValue("@FILTRO", "%" & Me.txtComprasFiltro.Text & "%")
            End If

            Dim dr As SqlDataReader
            dr = cmd.ExecuteReader

            Do While dr.Read
                Try
                    tbl.Rows.Add(New Object() {
                             dr(0).ToString,
                             dr(1).ToString,
                             dr(2).ToString,
                             dr(3).ToString,
                             dr(4).ToString,
                             dr(5),
                             dr(6),
                             dr(7),
                             FormatNumber(Double.Parse(dr(8).ToString), 2),
                             FormatNumber(Double.Parse(dr(9).ToString), 2),
                             dr(10), dr(11).ToString,
                             dr(12), dr(13).ToString,
                             dr(14), dr(15).ToString,
                             Double.Parse(dr(16).ToString),
                             FormatCurrency(dr(8)).ToString
                             })
                Catch ex As Exception
                    strerrores = strerrores & " // " & "El producto: " & dr(0).ToString & " " & Strings.UCase(dr(2).ToString) & " no ha sido guardado correctamente"
                End Try
            Loop

            dr.Close()
            'cn.Close()

            Me.DGV_ListadoProductosCompras.DataSource = tbl


            'BLOQUEA LA COLUMNA DE EXISTENCIAS SEGUN SEA EL PERMISO QUE TENGAN
            Call MostrarPintarColorExistenciasCompras()

            'MANEJO DE ERRORES EN PRODUCTOS
            If strerrores.Length = 0 Then
            Else
                'Mensaje("Pueden haber productos mal guardados o sin precio, por favor verifica el archivo ErrorLog.exe")
            End If
        End Using


    End Sub


    Public Async Sub CargarDGVListaProductosCompras_NORMAL(ByVal NoFiltro As Integer)


        Dim strerrores As String = ""
        Dim objF As New classFunciones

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


        Dim sql As String = ""

        Select Case NoFiltro
            Case 1 'todos
                'sql = "ComprasCargarListaProductos"
                sql = "SELECT PRODUCTOS.CODPROD, PRODUCTOS.CODPROD2, PRODUCTOS.DESPROD, PRODUCTOS.DESPROD2, PRODUCTOS.DESPROD3, PRODUCTOS.UXC, PRECIOS.CODMEDIDA, 
                        PRECIOS.EQUIVALE, 
                         PRECIOS.COSTO, PRECIOS.PRECIO, PRODUCTOS.CODMARCA, MARCAS.DESMARCA, PRODUCTOS.CODCLAUNO, CLASIFICACIONUNO.DESCLAUNO, PRODUCTOS.CODCLADOS, 
                            CLASIFICACIONDOS.DESCLADOS, 
                         (INVSALDO.SALDO/PRECIOS.EQUIVALE) AS SALDO, PRODUCTOS.EMPNIT
                    FROM PRECIOS RIGHT OUTER JOIN
                         INVSALDO RIGHT OUTER JOIN
                         MARCAS RIGHT OUTER JOIN
                         CLASIFICACIONDOS RIGHT OUTER JOIN
                         PRODUCTOS ON CLASIFICACIONDOS.EMPNIT = PRODUCTOS.EMPNIT AND CLASIFICACIONDOS.CODCLADOS = PRODUCTOS.CODCLADOS LEFT OUTER JOIN
                         CLASIFICACIONUNO ON PRODUCTOS.EMPNIT = CLASIFICACIONUNO.EMPNIT AND PRODUCTOS.CODCLAUNO = CLASIFICACIONUNO.CODCLAUNO ON MARCAS.EMPNIT = PRODUCTOS.EMPNIT AND 
                         MARCAS.CODMARCA = PRODUCTOS.CODMARCA ON INVSALDO.EMPNIT = PRODUCTOS.EMPNIT AND INVSALDO.CODPROD = PRODUCTOS.CODPROD ON PRECIOS.CODPROD = PRODUCTOS.CODPROD AND 
                         PRECIOS.EMPNIT = PRODUCTOS.EMPNIT
                    WHERE (INVSALDO.ANIO = @ANIO) AND (INVSALDO.MES = @MES) AND (PRODUCTOS.EMPNIT = @EMPNIT) AND (PRODUCTOS.HABILITADO = 'SI') AND (PRODUCTOS.TIPOPROD=@TP)
                    ORDER BY PRODUCTOS.DESPROD"
            Case 2 'por descripcion
                'sql = "ComprasCargarListaProductosDescripcion"
                sql = "SELECT PRODUCTOS.CODPROD, PRODUCTOS.CODPROD2, PRODUCTOS.DESPROD, PRODUCTOS.DESPROD2, PRODUCTOS.DESPROD3, PRODUCTOS.UXC, PRECIOS.CODMEDIDA, PRECIOS.EQUIVALE, 
                         PRECIOS.COSTO, PRECIOS.PRECIO, PRODUCTOS.CODMARCA, MARCAS.DESMARCA, PRODUCTOS.CODCLAUNO, CLASIFICACIONUNO.DESCLAUNO, PRODUCTOS.CODCLADOS, CLASIFICACIONDOS.DESCLADOS, 
                         (INVSALDO.SALDO/PRECIOS.EQUIVALE) AS SALDO
                        FROM PRECIOS RIGHT OUTER JOIN
                         INVSALDO RIGHT OUTER JOIN
                         MARCAS RIGHT OUTER JOIN
                         CLASIFICACIONDOS RIGHT OUTER JOIN
                         PRODUCTOS ON CLASIFICACIONDOS.EMPNIT = PRODUCTOS.EMPNIT AND CLASIFICACIONDOS.CODCLADOS = PRODUCTOS.CODCLADOS LEFT OUTER JOIN
                         CLASIFICACIONUNO ON PRODUCTOS.EMPNIT = CLASIFICACIONUNO.EMPNIT AND PRODUCTOS.CODCLAUNO = CLASIFICACIONUNO.CODCLAUNO ON MARCAS.EMPNIT = PRODUCTOS.EMPNIT AND 
                         MARCAS.CODMARCA = PRODUCTOS.CODMARCA ON INVSALDO.EMPNIT = PRODUCTOS.EMPNIT AND INVSALDO.CODPROD = PRODUCTOS.CODPROD ON PRECIOS.CODPROD = PRODUCTOS.CODPROD AND 
                         PRECIOS.EMPNIT = PRODUCTOS.EMPNIT
                    WHERE (PRODUCTOS.DESPROD LIKE @FILTRO) AND (PRODUCTOS.EMPNIT = @EMPNIT) AND (INVSALDO.ANIO = @ANIO) AND (INVSALDO.MES = @MES) AND (PRODUCTOS.HABILITADO = 'SI') AND (PRODUCTOS.TIPOPROD=@TP)
                    ORDER BY PRODUCTOS.DESPROD"
            Case 3 'por componente
                'sql = "ComprasCargarListaProductosDescripcion2"
                sql = "SELECT PRODUCTOS.CODPROD, PRODUCTOS.CODPROD2, PRODUCTOS.DESPROD, PRODUCTOS.DESPROD2, PRODUCTOS.DESPROD3, PRODUCTOS.UXC, PRECIOS.CODMEDIDA, PRECIOS.EQUIVALE, 
                         PRECIOS.COSTO, PRECIOS.PRECIO, PRODUCTOS.CODMARCA, MARCAS.DESMARCA, PRODUCTOS.CODCLAUNO, CLASIFICACIONUNO.DESCLAUNO, PRODUCTOS.CODCLADOS, CLASIFICACIONDOS.DESCLADOS, 
                         (INVSALDO.SALDO/PRECIOS.EQUIVALE) AS SALDO
                    FROM  PRECIOS RIGHT OUTER JOIN
                         INVSALDO RIGHT OUTER JOIN
                         CLASIFICACIONDOS RIGHT OUTER JOIN
                         MARCAS RIGHT OUTER JOIN
                         PRODUCTOS ON MARCAS.EMPNIT = PRODUCTOS.EMPNIT AND MARCAS.CODMARCA = PRODUCTOS.CODMARCA LEFT OUTER JOIN
                         CLASIFICACIONUNO ON PRODUCTOS.EMPNIT = CLASIFICACIONUNO.EMPNIT AND PRODUCTOS.CODCLAUNO = CLASIFICACIONUNO.CODCLAUNO ON CLASIFICACIONDOS.EMPNIT = PRODUCTOS.EMPNIT AND 
                         CLASIFICACIONDOS.CODCLADOS = PRODUCTOS.CODCLADOS ON INVSALDO.EMPNIT = PRODUCTOS.EMPNIT AND INVSALDO.CODPROD = PRODUCTOS.CODPROD ON 
                         PRECIOS.CODPROD = PRODUCTOS.CODPROD AND PRECIOS.EMPNIT = PRODUCTOS.EMPNIT
                    WHERE (PRODUCTOS.DESPROD2 LIKE @FILTRO) AND (PRODUCTOS.EMPNIT = @EMPNIT) AND (INVSALDO.ANIO = @ANIO) AND (INVSALDO.MES = @MES) AND (PRODUCTOS.HABILITADO = 'SI') AND (PRODUCTOS.TIPOPROD=@TP)
                    ORDER BY PRODUCTOS.DESPROD"
            Case 4 'por uso
                'sql = "ComprasCargarListaProductosDescripcion3"
                sql = "SELECT PRODUCTOS.CODPROD, PRODUCTOS.CODPROD2, PRODUCTOS.DESPROD, PRODUCTOS.DESPROD2, PRODUCTOS.DESPROD3, PRODUCTOS.UXC, PRECIOS.CODMEDIDA, PRECIOS.EQUIVALE, 
                         PRECIOS.COSTO, PRECIOS.PRECIO, PRODUCTOS.CODMARCA, MARCAS.DESMARCA, PRODUCTOS.CODCLAUNO, CLASIFICACIONUNO.DESCLAUNO, PRODUCTOS.CODCLADOS, CLASIFICACIONDOS.DESCLADOS, 
                         (INVSALDO.SALDO/PRECIOS.EQUIVALE) AS SALDO
                        FROM PRECIOS RIGHT OUTER JOIN
                         INVSALDO RIGHT OUTER JOIN
                         MARCAS RIGHT OUTER JOIN
                         CLASIFICACIONDOS RIGHT OUTER JOIN
                         PRODUCTOS ON CLASIFICACIONDOS.EMPNIT = PRODUCTOS.EMPNIT AND CLASIFICACIONDOS.CODCLADOS = PRODUCTOS.CODCLADOS LEFT OUTER JOIN
                         CLASIFICACIONUNO ON PRODUCTOS.EMPNIT = CLASIFICACIONUNO.EMPNIT AND PRODUCTOS.CODCLAUNO = CLASIFICACIONUNO.CODCLAUNO ON MARCAS.EMPNIT = PRODUCTOS.EMPNIT AND 
                         MARCAS.CODMARCA = PRODUCTOS.CODMARCA ON INVSALDO.EMPNIT = PRODUCTOS.EMPNIT AND INVSALDO.CODPROD = PRODUCTOS.CODPROD ON PRECIOS.CODPROD = PRODUCTOS.CODPROD AND 
                         PRECIOS.EMPNIT = PRODUCTOS.EMPNIT
                    WHERE (PRODUCTOS.DESPROD3 LIKE @FILTRO) AND (PRODUCTOS.EMPNIT = @EMPNIT) AND (INVSALDO.ANIO = @ANIO) AND (INVSALDO.MES = @MES) AND (PRODUCTOS.HABILITADO = 'SI') AND (PRODUCTOS.TIPOPROD=@TP)
                    ORDER BY PRODUCTOS.DESPROD"
            Case 5 'por marca
                'sql = "ComprasCargarListaProductosMarca"
                sql = "SELECT PRODUCTOS.CODPROD, PRODUCTOS.CODPROD2, PRODUCTOS.DESPROD, PRODUCTOS.DESPROD2, PRODUCTOS.DESPROD3, PRODUCTOS.UXC, PRECIOS.CODMEDIDA, PRECIOS.EQUIVALE, 
                         PRECIOS.COSTO, PRECIOS.PRECIO, PRODUCTOS.CODMARCA, MARCAS.DESMARCA, PRODUCTOS.CODCLAUNO, CLASIFICACIONUNO.DESCLAUNO, PRODUCTOS.CODCLADOS, CLASIFICACIONDOS.DESCLADOS, 
                         (INVSALDO.SALDO/PRECIOS.EQUIVALE) AS SALDO
                    FROM PRECIOS RIGHT OUTER JOIN
                         INVSALDO RIGHT OUTER JOIN
                         MARCAS RIGHT OUTER JOIN
                         CLASIFICACIONDOS RIGHT OUTER JOIN
                         PRODUCTOS ON CLASIFICACIONDOS.EMPNIT = PRODUCTOS.EMPNIT AND CLASIFICACIONDOS.CODCLADOS = PRODUCTOS.CODCLADOS LEFT OUTER JOIN
                         CLASIFICACIONUNO ON PRODUCTOS.EMPNIT = CLASIFICACIONUNO.EMPNIT AND PRODUCTOS.CODCLAUNO = CLASIFICACIONUNO.CODCLAUNO ON MARCAS.EMPNIT = PRODUCTOS.EMPNIT AND 
                         MARCAS.CODMARCA = PRODUCTOS.CODMARCA ON INVSALDO.EMPNIT = PRODUCTOS.EMPNIT AND INVSALDO.CODPROD = PRODUCTOS.CODPROD ON PRECIOS.CODPROD = PRODUCTOS.CODPROD AND 
                         PRECIOS.EMPNIT = PRODUCTOS.EMPNIT
                    WHERE (MARCAS.DESMARCA LIKE @FILTRO) AND (PRECIOS.EMPNIT = @EMPNIT) AND (INVSALDO.ANIO = @ANIO) AND (INVSALDO.MES = @MES) AND (PRECIOS.HABILITADO='SI') AND (PRODUCTOS.TIPOPROD=@TP)
                    ORDER BY PRODUCTOS.DESPROD"

        End Select



        Using cn As New SqlConnection(strSqlConectionString)
            If cn.State <> ConnectionState.Open Then
                cn.Open()
            End If

            Dim cmd As New SqlCommand(sql, cn)
            'cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@EMPNIT", GlobalEmpNit)
            cmd.Parameters.AddWithValue("@ANIO", GlobalAnioProceso) 'Integer.Parse(Me.cmdAnioProceso.Text))
            cmd.Parameters.AddWithValue("@MES", GlobalMesProceso) 'Integer.Parse(Me.cmdMesProceso.SelectedValue))
            cmd.Parameters.AddWithValue("@TP", "P")

            If NoFiltro > 1 Then
                cmd.Parameters.AddWithValue("@FILTRO", "%" & Me.txtComprasFiltro.Text & "%")
            End If

            Dim dr As SqlDataReader
            dr = cmd.ExecuteReader

            Do While dr.Read
                Try
                    tbl.Rows.Add(New Object() {
                             dr(0).ToString,
                             dr(1).ToString,
                             dr(2).ToString,
                             dr(3).ToString,
                             dr(4).ToString,
                             dr(5),
                             dr(6),
                             dr(7),
                             FormatNumber(Double.Parse(dr(8).ToString), 2),
                             FormatNumber(Double.Parse(dr(9).ToString), 2),
                             dr(10), dr(11).ToString,
                             dr(12), dr(13).ToString,
                             dr(14), dr(15).ToString,
                             Double.Parse(dr(16).ToString),
                             FormatCurrency(dr(8)).ToString
                             })
                Catch ex As Exception
                    strerrores = strerrores & " // " & "El producto: " & dr(0).ToString & " " & Strings.UCase(dr(2).ToString) & " no ha sido guardado correctamente"
                End Try
            Loop

            dr.Close()
            'cn.Close()

            Me.DGV_ListadoProductosCompras.DataSource = tbl


            'BLOQUEA LA COLUMNA DE EXISTENCIAS SEGUN SEA EL PERMISO QUE TENGAN
            Call MostrarPintarColorExistenciasCompras()

            'MANEJO DE ERRORES EN PRODUCTOS
            If strerrores.Length = 0 Then
            Else
                'Mensaje("Pueden haber productos mal guardados o sin precio, por favor verifica el archivo ErrorLog.exe")
            End If
        End Using


    End Sub




    ' VERIFICA EL NIVEL DE USUARIO PARA MOSTRAR LAS EXISTENCIAS
    Private Sub MostrarPintarColorExistenciasCompras()
        If NivelUsuario = 1 Then
            Me.DGV_ListadoProductosCompras.Columns.Item(5).Visible = True
            For Each Row As DataGridViewRow In Me.DGV_ListadoProductosCompras.Rows
                If Double.Parse(Row.Cells("EXISTENCIA").Value) <= 0 Then
                    Row.DefaultCellStyle.BackColor = Color.LightSalmon
                End If
            Next
        End If
        If NivelUsuario = 2 Then
            If Form1.SwitchPermisoSup18.IsOn = True Then
                Me.DGV_ListadoProductosCompras.Columns.Item(5).Visible = False
            Else
                For Each Row As DataGridViewRow In Me.DGV_ListadoProductosCompras.Rows
                    If Double.Parse(Row.Cells("EXISTENCIA").Value) <= 0 Then
                        Row.DefaultCellStyle.BackColor = Color.LightSalmon
                    End If
                Next
            End If
        End If
        If NivelUsuario = 3 Then
            If Form1.SwitchPermisoOp18.IsOn = True Then
                Me.DGV_ListadoProductosCompras.Columns.Item(5).Visible = False
            Else
                For Each Row As DataGridViewRow In Me.DGV_ListadoProductosCompras.Rows
                    If Double.Parse(Row.Cells("EXISTENCIA").Value) <= 0 Then
                        Row.DefaultCellStyle.BackColor = Color.LightSalmon
                    End If
                Next
            End If
        End If
        If NivelUsuario = 4 Then
            If Form1.SwitchPermisoN418.IsOn = True Then
                Me.DGV_ListadoProductosCompras.Columns.Item(5).Visible = False
            Else
                For Each Row As DataGridViewRow In Me.DGV_ListadoProductosCompras.Rows
                    If Double.Parse(Row.Cells("EXISTENCIA").Value) <= 0 Then
                        Row.DefaultCellStyle.BackColor = Color.LightSalmon
                    End If
                Next
            End If
        End If
        If NivelUsuario = 5 Then
            If Form1.SwitchPermisoN518.IsOn = True Then
                Me.DGV_ListadoProductosCompras.Columns.Item(5).Visible = False
            Else
                For Each Row As DataGridViewRow In Me.DGV_ListadoProductosCompras.Rows
                    If Double.Parse(Row.Cells("EXISTENCIA").Value) <= 0 Then
                        Row.DefaultCellStyle.BackColor = Color.LightSalmon
                    End If
                Next
            End If
        End If
        If NivelUsuario = 6 Then
            If Form1.SwitchPermisoN618.IsOn = True Then
                Me.DGV_ListadoProductosCompras.Columns.Item(5).Visible = False
            Else
                For Each Row As DataGridViewRow In Me.DGV_ListadoProductosCompras.Rows
                    If Double.Parse(Row.Cells("EXISTENCIA").Value) <= 0 Then
                        Row.DefaultCellStyle.BackColor = Color.LightSalmon
                    End If
                Next
            End If
        End If

    End Sub


    Public Sub CargarGridTempLocal()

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
        Dim varTotalItems As Integer = 0

        Using cn_temp As New SqlConnection(strSqlConectionString)
            If cn_temp.State <> ConnectionState.Open Then
                cn_temp.Open()
            End If

            'SE SELECCIONA SI CARGARÁ LA VENTA O LA COMPRA
            Dim SQL As String
            SQL = "SELECT ID,CODPROD,DESPROD,CODMEDIDA,CANTIDAD,PRECIO,TOTALPRECIO,TOTALUNIDADES,COSTO,TOTALCOSTO,TOTALBONIF, 
                    ISNULL(EXENTO,0) AS EXENTO, ISNULL(PRECIOSINIVA,0) AS PRECIOSINIVA, ISNULL(DESCUENTO,0) AS DESCUENTO 
                    FROM TEMP_VENTAS 
                    WHERE EMPNIT=@E AND CODDOC=@D AND CORRELATIVO=@N ORDER BY ID DESC"

            Dim cmd As New SqlCommand(SQL, cn_temp)
            cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
            cmd.Parameters.AddWithValue("@D", Me.cmbCoddoc.SelectedValue.ToString)
            cmd.Parameters.AddWithValue("@N", Double.Parse(Me.txtComprasCorrelativo.Text))

            Dim dr As SqlDataReader
            dr = cmd.ExecuteReader
            Do While dr.Read
                varTotalItems = varTotalItems + 1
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

        ComprasTotalCosto = varTotalCosto
        ComprasTotalPrecio = varTotalPrecio

        Me.lbTotalCompra.Text = ComprasTotalCosto.ToString
        Me.lbTotalItems.Text = varTotalItems.ToString

        Me.GridTempProductosCompras.DataSource = tbl

        TryCast(Me.TileViewTempProductosCompras.TileTemplate(0), TileViewItemElement).Column = Me.TileViewTempProductosCompras.Columns("CODPROD")
        TryCast(Me.TileViewTempProductosCompras.TileTemplate(1), TileViewItemElement).Column = Me.TileViewTempProductosCompras.Columns("DESPROD")
        TryCast(Me.TileViewTempProductosCompras.TileTemplate(6), TileViewItemElement).Column = Me.TileViewTempProductosCompras.Columns("CODMEDIDA")
        TryCast(Me.TileViewTempProductosCompras.TileTemplate(3), TileViewItemElement).Column = Me.TileViewTempProductosCompras.Columns("CANTIDAD")
        TryCast(Me.TileViewTempProductosCompras.TileTemplate(7), TileViewItemElement).Column = Me.TileViewTempProductosCompras.Columns("StCOSTO")
        TryCast(Me.TileViewTempProductosCompras.TileTemplate(2), TileViewItemElement).Column = Me.TileViewTempProductosCompras.Columns("StTOTALCOSTO")


    End Sub

    Public Sub CargarGridTempLocal_NORMAL()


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
            SQL = "SELECT ID,CODPROD,DESPROD,CODMEDIDA,CANTIDAD,PRECIO,TOTALPRECIO,TOTALUNIDADES,COSTO,TOTALCOSTO,TOTALBONIF, 
                    ISNULL(EXENTO,0) AS EXENTO, ISNULL(PRECIOSINIVA,0) AS PRECIOSINIVA, ISNULL(DESCUENTO,0) AS DESCUENTO 
                    FROM TEMP_VENTAS 
                    WHERE EMPNIT=@E AND CODDOC=@D AND CORRELATIVO=@N ORDER BY ID DESC"

            Dim cmd As New SqlCommand(SQL, cn)
            cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
            cmd.Parameters.AddWithValue("@D", Me.cmbCoddoc.SelectedValue.ToString)
            cmd.Parameters.AddWithValue("@N", Double.Parse(Me.txtComprasCorrelativo.Text))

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

        ComprasTotalCosto = varTotalCosto
        ComprasTotalPrecio = varTotalPrecio

        Me.lbTotalCompra.Text = ComprasTotalCosto.ToString


        Me.GridTempProductosCompras.DataSource = tbl

        TryCast(Me.TileViewTempProductosCompras.TileTemplate(0), TileViewItemElement).Column = Me.TileViewTempProductosCompras.Columns("CODPROD")
        TryCast(Me.TileViewTempProductosCompras.TileTemplate(1), TileViewItemElement).Column = Me.TileViewTempProductosCompras.Columns("DESPROD")
        TryCast(Me.TileViewTempProductosCompras.TileTemplate(6), TileViewItemElement).Column = Me.TileViewTempProductosCompras.Columns("CODMEDIDA")
        TryCast(Me.TileViewTempProductosCompras.TileTemplate(3), TileViewItemElement).Column = Me.TileViewTempProductosCompras.Columns("CANTIDAD")
        TryCast(Me.TileViewTempProductosCompras.TileTemplate(7), TileViewItemElement).Column = Me.TileViewTempProductosCompras.Columns("StCOSTO")
        TryCast(Me.TileViewTempProductosCompras.TileTemplate(2), TileViewItemElement).Column = Me.TileViewTempProductosCompras.Columns("StTOTALCOSTO")


    End Sub



#End Region


#Region "** BOTONES **"


    Private Sub btnComprasTomarDatos_Click(sender As Object, e As EventArgs) Handles btnComprasTomarDatos.Click


        'If FlyoutDialog.Show(Me.ParentForm, New viewVentasPedidosFacturar("COMPRAS")) = DialogResult.OK Then

        'Call CargarPedido(PedidoSeleccionadoCoddoc, PedidoSeleccionadoCorrelativo)

        'Call CargarGridTempLocal()

        'End If

    End Sub

    Private Sub CargarPedido(ByVal Coddoc As String, ByVal Correlativo As Double)
        Try
            'ELIMINA LA TABLA TEMP
            Using cn_temp As New SqlConnection(strSqlConectionString)
                If cn_temp.State <> ConnectionState.Open Then
                    cn_temp.Open()
                End If

                Call AbrirConexionSql()
                Dim SQL As String = ""
                SQL = "DELETE FROM TEMP_VENTAS WHERE EMPNIT='" & GlobalEmpNit & "' AND CODDOC='" & Me.cmbCoddoc.SelectedValue.ToString & "' "
                Dim cmd0 As New SqlCommand(SQL, cn_temp)
                cmd0.ExecuteNonQuery()
                cmd0.Dispose()

            End Using


            'CARGA EL ENCABEZADO DEL DOCUMENTO
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If


                Dim cmd1 As New SqlCommand("SELECT DOCUMENTOS.DOC_NIT, 
                                            DOCUMENTOS.DOC_NOMCLIE, 
                                            DOCUMENTOS.CODVEN, 
                                            VENDEDORES.NOMVEN, 
                                            DOCUMENTOS.DIRENTREGA, 
                                            DOCUMENTOS.OBS,
                                            DOCUMENTOS.CODCLIENTE,
                                            DOCUMENTOS.DOC_DIRCLIE
                            FROM DOCUMENTOS LEFT OUTER JOIN VENDEDORES ON DOCUMENTOS.EMPNIT = VENDEDORES.EMPNIT AND DOCUMENTOS.CODVEN = VENDEDORES.CODVEN
                            WHERE (DOCUMENTOS.EMPNIT = @EMPNIT) 
                                AND (DOCUMENTOS.CODDOC = @CODDOC) 
                                AND (DOCUMENTOS.CORRELATIVO = @CORRELATIVO) 
                              ", cn)

                cmd1.Parameters.AddWithValue("@EMPNIT", GlobalEmpNit)
                cmd1.Parameters.AddWithValue("@CODDOC", Coddoc)
                cmd1.Parameters.AddWithValue("@CORRELATIVO", Correlativo)
                Dim dr1 As SqlDataReader = cmd1.ExecuteReader
                dr1.Read()
                Try
                    If dr1.HasRows Then
                        Me.cmbComprasProveedor.Text = Integer.Parse(dr1(6))
                        Me.txtComprasNitProveedor.Text = dr1(0).ToString
                        Me.txtComprasNombreProveedor.Text = dr1(1).ToString
                        VentasDirEntrega = dr1(4).ToString
                        VentasObs = dr1(5).ToString
                    End If
                Catch ex As Exception
                    Call Form1.Mensaje("No se pudieron cargar los datos del encabezado del pedido. Error: " & ex.ToString)
                End Try
                dr1.Close()
                cmd1.Dispose()

            End Using



            'CARGA EL DETALLE DEL PEDIDO A LA TABLA VENTAS TEMP
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim comm As New SqlCommand("SELECT 
                                        DOCPRODUCTOS.EMPNIT, 
			                            DOCPRODUCTOS.CODDOC, 
			                            DOCPRODUCTOS.CORRELATIVO, 
			                            DOCPRODUCTOS.CODPROD, 
			                            DOCPRODUCTOS.DESPROD, 
			                            DOCPRODUCTOS.CODMEDIDA, 
			                            DOCPRODUCTOS.CANTIDAD, 
                                        DOCPRODUCTOS.EQUIVALE, 
			                            DOCPRODUCTOS.TOTALUNIDADES, 
			                            DOCPRODUCTOS.COSTO, 
			                            DOCPRODUCTOS.PRECIO, 
			                            DOCPRODUCTOS.TOTALCOSTO, 
			                            DOCPRODUCTOS.TOTALPRECIO, 
			                            DOCPRODUCTOS.ANIO, 
                                        DOCPRODUCTOS.MES, 
			                            ISNULL(PRODUCTOS.EXENTO,0) AS EXENTO,
                                        ISNULL(PRODUCTOS.TIPOPROD,'P') AS TIPOPROD,
                                        ISNULL(DOCPRODUCTOS.DESCUENTO,0) AS DESCUENTO
                                            FROM  DOCPRODUCTOS LEFT OUTER JOIN
                                                     PRODUCTOS ON DOCPRODUCTOS.CODPROD = PRODUCTOS.CODPROD AND DOCPRODUCTOS.EMPNIT = PRODUCTOS.EMPNIT
                                            WHERE (DOCPRODUCTOS.EMPNIT = @EMPNIT) AND (DOCPRODUCTOS.CODDOC = @CODDOC) AND (DOCPRODUCTOS.CORRELATIVO = @CORRELATIVO) ", cn)

                comm.Parameters.AddWithValue("@EMPNIT", GlobalEmpNit)
                comm.Parameters.AddWithValue("@CODDOC", Coddoc)
                comm.Parameters.AddWithValue("@CORRELATIVO", Correlativo)
                Dim dr As SqlDataReader = comm.ExecuteReader
                Do While dr.Read
                    Using cn_temp As New SqlConnection(strSqlConectionString)
                        If cn_temp.State <> ConnectionState.Open Then
                            cn_temp.Open()
                        End If


                        Dim cmd As New SqlCommand("INSERT INTO Temp_Ventas 
                    (EMPNIT,CODDOC,CORRELATIVO,CODPROD,DESPROD,CODMEDIDA,EQUIVALE,CANTIDAD,BONIF,TOTALUNIDADES,COSTO,PRECIO,TOTALCOSTO,TOTALPRECIO,TOTALBONIF,USUARIO,NOSERIE,EXENTO,OBS,PRECIOSINIVA,TOTALPRECIOSINIVA,DESCUENTO) 
                VALUES (@EMPNIT,@CODDOC,@CORRELATIVO,@CODPROD,@DESPROD,@CODMEDIDA,@EQUIVALE,@CANTIDAD,@BONIF,@TOTALUNIDADES,@COSTO,@PRECIO,@TOTALCOSTO,@TOTALPRECIO,@TOTALBONIF,@USUARIO,@NOSERIE,@EXENTO,@OBS,@PRECIOSINIVA,@TOTALPRECIOSINIVA,@DESCUENTO)", cn_temp)
                        cmd.Parameters.AddWithValue("@EMPNIT", GlobalEmpNit)
                        cmd.Parameters.AddWithValue("@CODDOC", Me.cmbCoddoc.SelectedValue.ToString)
                        cmd.Parameters.AddWithValue("@CORRELATIVO", Double.Parse(Me.txtComprasCorrelativo.Text))
                        cmd.Parameters.AddWithValue("@OBS", "SN")
                        cmd.Parameters.AddWithValue("@PRECIOSINIVA", 0) 'TOTAL IVA
                        cmd.Parameters.AddWithValue("@TOTALPRECIOSINIVA", Double.Parse(dr(12))) 'TOTAL PRECIO SIN IVA
                        If Integer.Parse(dr(15)) = 0 Then
                            cmd.Parameters.AddWithValue("@EXENTO", 0)
                        Else
                            cmd.Parameters.AddWithValue("@EXENTO", Double.Parse(dr(12)))
                        End If
                        cmd.Parameters.AddWithValue("@PRECIO", Double.Parse(dr(10)))
                        cmd.Parameters.AddWithValue("@COSTO", Double.Parse(dr(9)))
                        cmd.Parameters.AddWithValue("@TOTALPRECIO", Double.Parse(dr(12)))
                        cmd.Parameters.AddWithValue("@TOTALCOSTO", Double.Parse(dr(11)))
                        cmd.Parameters.AddWithValue("@BONIF", 0)
                        cmd.Parameters.AddWithValue("@CODPROD", dr(3).ToString)
                        cmd.Parameters.AddWithValue("@DESPROD", dr(4).ToString)
                        cmd.Parameters.AddWithValue("@CODMEDIDA", dr(5).ToString)
                        cmd.Parameters.AddWithValue("@EQUIVALE", Integer.Parse(dr(7)))
                        cmd.Parameters.AddWithValue("@CANTIDAD", Double.Parse(dr(6)))
                        cmd.Parameters.AddWithValue("@TOTALUNIDADES", Double.Parse(dr(8)))
                        cmd.Parameters.AddWithValue("@TOTALBONIF", 0)
                        cmd.Parameters.AddWithValue("@NOSERIE", "SN")
                        cmd.Parameters.AddWithValue("@USUARIO", GlobalNomUsuario)
                        cmd.Parameters.AddWithValue("@DESCUENTO", Double.Parse(dr(17)))

                        If cmd.ExecuteNonQuery() > 0 Then

                        End If
                        cmd.Dispose()


                    End Using

                Loop
                dr.Close()
                comm.Dispose()

            End Using




        Catch ex As Exception
            MsgBox(ex.ToString)
            Call Form1.Mensaje("No se pudieron cargar los productos. Error: " & Err.ToString)
        End Try

    End Sub


    Private Sub BACKUP_CargarPedido(ByVal Coddoc As String, ByVal Correlativo As Double)
        Try
            Call AbrirConexionSql()
            Dim SQL As String = ""
            SQL = "DELETE FROM TEMP_VENTAS WHERE EMPNIT='" & GlobalEmpNit & "' AND CODDOC='" & Me.cmbCoddoc.SelectedValue.ToString & "' AND CORRELATIVO=" & Me.txtComprasCorrelativo.Text

            Dim cmd0 As New SqlCommand(SQL, cn)
            cmd0.ExecuteNonQuery()
            cmd0.Dispose()

            Dim cmd1 As New SqlCommand("SELECT DOCUMENTOS.DOC_NIT, 
                                            DOCUMENTOS.DOC_NOMCLIE, 
                                            DOCUMENTOS.CODVEN, 
                                            VENDEDORES.NOMVEN, 
                                            DOCUMENTOS.DIRENTREGA, 
                                            DOCUMENTOS.OBS,
                                            DOCUMENTOS.CODCLIENTE,
                                            DOCUMENTOS.DOC_DIRCLIE
                            FROM DOCUMENTOS LEFT OUTER JOIN VENDEDORES ON DOCUMENTOS.EMPNIT = VENDEDORES.EMPNIT AND DOCUMENTOS.CODVEN = VENDEDORES.CODVEN
                            WHERE (DOCUMENTOS.EMPNIT = @EMPNIT) 
                                AND (DOCUMENTOS.CODDOC = @CODDOC) 
                                AND (DOCUMENTOS.CORRELATIVO = @CORRELATIVO) 
                                AND (DOCUMENTOS.ANIO = @ANIO) 
                                AND (DOCUMENTOS.MES = @MES)", cn)

            cmd1.Parameters.AddWithValue("@EMPNIT", GlobalEmpNit)
            cmd1.Parameters.AddWithValue("@CODDOC", Coddoc)
            cmd1.Parameters.AddWithValue("@CORRELATIVO", Correlativo)
            Dim dr1 As SqlDataReader = cmd1.ExecuteReader
            dr1.Read()
            Try
                If dr1.HasRows Then
                    Me.cmbComprasProveedor.Text = Integer.Parse(dr1(6))
                    Me.txtComprasNitProveedor.Text = dr1(0).ToString
                    Me.txtComprasNombreProveedor.Text = dr1(1).ToString
                    VentasDirEntrega = dr1(4).ToString
                    VentasObs = dr1(5).ToString
                End If
            Catch ex As Exception
                Call Form1.Mensaje("No se pudieron cargar los datos del encabezado del pedido. Error: " & ex.ToString)
            End Try
            dr1.Close()
            cmd1.Dispose()

            'CARGA EL DETALLE DEL PEDIDO A LA TABLA VENTAS TEMP
            Dim comm As New SqlCommand("SELECT 
                                        DOCPRODUCTOS.EMPNIT, 
			                            DOCPRODUCTOS.CODDOC, 
			                            DOCPRODUCTOS.CORRELATIVO, 
			                            DOCPRODUCTOS.CODPROD, 
			                            DOCPRODUCTOS.DESPROD, 
			                            DOCPRODUCTOS.CODMEDIDA, 
			                            DOCPRODUCTOS.CANTIDAD, 
                                        DOCPRODUCTOS.EQUIVALE, 
			                            DOCPRODUCTOS.TOTALUNIDADES, 
			                            DOCPRODUCTOS.COSTO, 
			                            DOCPRODUCTOS.PRECIO, 
			                            DOCPRODUCTOS.TOTALCOSTO, 
			                            DOCPRODUCTOS.TOTALPRECIO, 
			                            DOCPRODUCTOS.ANIO, 
                                        DOCPRODUCTOS.MES, 
			                            ISNULL(PRODUCTOS.EXENTO,0) AS EXENTO,
                                        ISNULL(PRODUCTOS.TIPOPROD,'P') AS TIPOPROD,
                                        ISNULL(DOCPRODUCTOS.DESCUENTO,0) AS DESCUENTO
                                            FROM  DOCPRODUCTOS LEFT OUTER JOIN
                                                     PRODUCTOS ON DOCPRODUCTOS.CODPROD = PRODUCTOS.CODPROD AND DOCPRODUCTOS.EMPNIT = PRODUCTOS.EMPNIT
                                            WHERE (DOCPRODUCTOS.EMPNIT = @EMPNIT) AND (DOCPRODUCTOS.CODDOC = @CODDOC) AND (DOCPRODUCTOS.CORRELATIVO = @CORRELATIVO) ", cn)

            comm.Parameters.AddWithValue("@EMPNIT", GlobalEmpNit)
            comm.Parameters.AddWithValue("@CODDOC", Coddoc)
            comm.Parameters.AddWithValue("@CORRELATIVO", Correlativo)
            Dim dr As SqlDataReader = comm.ExecuteReader
            Do While dr.Read
                Dim cmd As New SqlCommand("INSERT INTO Temp_Ventas 
                    (EMPNIT,CODDOC,CORRELATIVO,CODPROD,DESPROD,CODMEDIDA,EQUIVALE,CANTIDAD,BONIF,TOTALUNIDADES,COSTO,PRECIO,TOTALCOSTO,TOTALPRECIO,TOTALBONIF,USUARIO,NOSERIE,EXENTO,OBS,PRECIOSINIVA,TOTALPRECIOSINIVA,DESCUENTO) 
                VALUES (@EMPNIT,@CODDOC,@CORRELATIVO,@CODPROD,@DESPROD,@CODMEDIDA,@EQUIVALE,@CANTIDAD,@BONIF,@TOTALUNIDADES,@COSTO,@PRECIO,@TOTALCOSTO,@TOTALPRECIO,@TOTALBONIF,@USUARIO,@NOSERIE,@EXENTO,@OBS,@PRECIOSINIVA,@TOTALPRECIOSINIVA,@DESCUENTO)", cn)
                cmd.Parameters.AddWithValue("@EMPNIT", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@CODDOC", Me.cmbCoddoc.SelectedValue.ToString)
                cmd.Parameters.AddWithValue("@CORRELATIVO", Double.Parse(Me.txtComprasCorrelativo.Text))
                cmd.Parameters.AddWithValue("@OBS", "SN")
                cmd.Parameters.AddWithValue("@PRECIOSINIVA", 0) 'TOTAL IVA
                cmd.Parameters.AddWithValue("@TOTALPRECIOSINIVA", Double.Parse(dr(12))) 'TOTAL PRECIO SIN IVA
                If Integer.Parse(dr(15)) = 0 Then
                    cmd.Parameters.AddWithValue("@EXENTO", 0)
                Else
                    cmd.Parameters.AddWithValue("@EXENTO", Double.Parse(dr(12)))
                End If
                cmd.Parameters.AddWithValue("@PRECIO", Double.Parse(dr(10)))
                cmd.Parameters.AddWithValue("@COSTO", Double.Parse(dr(9)))
                cmd.Parameters.AddWithValue("@TOTALPRECIO", Double.Parse(dr(12)))
                cmd.Parameters.AddWithValue("@TOTALCOSTO", Double.Parse(dr(11)))
                cmd.Parameters.AddWithValue("@BONIF", 0)
                cmd.Parameters.AddWithValue("@CODPROD", dr(3).ToString)
                cmd.Parameters.AddWithValue("@DESPROD", dr(4).ToString)
                cmd.Parameters.AddWithValue("@CODMEDIDA", dr(5).ToString)
                cmd.Parameters.AddWithValue("@EQUIVALE", Integer.Parse(dr(7)))
                cmd.Parameters.AddWithValue("@CANTIDAD", Double.Parse(dr(6)))
                cmd.Parameters.AddWithValue("@TOTALUNIDADES", Double.Parse(dr(8)))
                cmd.Parameters.AddWithValue("@TOTALBONIF", 0)
                cmd.Parameters.AddWithValue("@NOSERIE", "SN")
                cmd.Parameters.AddWithValue("@USUARIO", GlobalNomUsuario)
                cmd.Parameters.AddWithValue("@DESCUENTO", Double.Parse(dr(17)))

                If cmd.ExecuteNonQuery() > 0 Then

                    Dim objinv As New classInventario(GlobalEmpNit, GlobalAnioProceso, GlobalMesProceso)
                    objinv.fcn_InsertarEntradaProducto(dr(3).ToString, Double.Parse(dr(8)))
                End If
                cmd.Dispose()

            Loop
            dr.Close()
            comm.Dispose()
            cn.Close()

        Catch ex As Exception
            MsgBox(ex.ToString)
            Call Form1.Mensaje("No se pudieron cargar los productos. Error: " & Err.ToString)
        End Try

    End Sub




    Private Sub btnComprasEditarPrecios_Click(sender As Object, e As EventArgs) 
        'If FlyoutDialog.Show(Me.ParentForm, New viewComprasEditarPrecios(GlobalEmpNit, Me.cmbCoddoc.SelectedValue.ToString, CType(Me.txtComprasCorrelativo.Text, Double))) = DialogResult.OK Then

        'End If
    End Sub

    Private Sub txtComprasSerieFac_KeyDown(sender As Object, e As KeyEventArgs)
        If e.KeyCode = Keys.Enter Then
            Me.txtComprasNoFac.select()
        End If
    End Sub

    Private Sub txtComprasNoFac_KeyDown(sender As Object, e As KeyEventArgs)
        If e.KeyCode = Keys.Enter Then
            Me.txtComprasCodProducto.select()
        End If
    End Sub

    Private Sub txtComprasNitProveedor_KeyDown(sender As Object, e As KeyEventArgs) Handles txtComprasNitProveedor.KeyDown

        If e.KeyCode = Keys.Enter Then
            If Me.txtComprasNitProveedor.Text <> "" Then
                Call ObtenerProveedorCompra(Me.txtComprasNitProveedor.Text)
                Me.txtComprasSerieFac.select()
            Else
                Me.txtComprasSerieFac.select()
            End If

        End If

        If e.KeyCode = Keys.F5 Then
            Me.cmdComprasGuardar.PerformClick()
        End If

    End Sub

    Private Sub cnbComprasConCre_KeyDown(sender As Object, e As KeyEventArgs) Handles cmbComprasConCre.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.cmbComprasVendedor.select()
        End If
    End Sub

    Private Sub cmbComprasConCre_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbComprasConCre.SelectedIndexChanged
        Try
            If Me.cmbComprasConCre.SelectedValue.ToString = "CRE" Then
                Me.txtComprasFechaVence.DateTime = Me.txtComprasFecha.DateTime.AddDays(Integer.Parse(Me.cmbComprasDiasCredito.Text))
                Me.txtComprasFechaVence.Enabled = True
            Else
                Me.txtComprasFechaVence.DateTime = Me.txtComprasFecha.DateTime
                Me.txtComprasFechaVence.Enabled = False
                Me.cmbComprasDiasCredito.Text = "0"
            End If

        Catch ex As Exception

        End Try
    End Sub

    Private Sub cmbComprasDiasCredito_TextChanged(sender As Object, e As EventArgs) Handles cmbComprasDiasCredito.TextChanged
        If Me.cmbComprasDiasCredito.Text <> "" Then
            Try
                Me.txtComprasFechaVence.DateTime = Me.txtComprasFecha.DateTime.AddDays(Integer.Parse(Me.cmbComprasDiasCredito.Text))
            Catch ex As Exception

            End Try
        End If
    End Sub

    Private Sub cmbComprasVendedor_KeyDown(sender As Object, e As KeyEventArgs) Handles cmbComprasVendedor.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.txtComprasSerieFac.select()
        End If
    End Sub

    Private Sub ObtenerProveedorCompra(ByVal NitProveedor As String)

        Using cn As New SqlConnection(strSqlConectionString)
            If cn.State <> ConnectionState.Open Then
                cn.Open()
            End If

            Dim cmd As New SqlCommand("SELECT CODPROV,EMPRESA FROM PROVEEDORES WHERE EMPNIT=@EMPNIT AND NIT=@NIT", cn)
            cmd.Parameters.AddWithValue("@EMPNIT", GlobalEmpNit)
            cmd.Parameters.AddWithValue("@NIT", NitProveedor)
            Dim dr As SqlDataReader = cmd.ExecuteReader
            dr.Read()
            Try
                If dr.HasRows Then
                    Me.txtComprasNombreProveedor.Text = dr(1).ToString
                    Me.cmbComprasProveedor.Text = dr(0).ToString
                End If
            Catch ex As Exception

            End Try
            dr.Close()
            cmd.Dispose()
            cn.Close()

        End Using


    End Sub


    Private Sub cmdComprasBuscarProveedor_Click(sender As Object, e As EventArgs) Handles cmdComprasBuscarProveedor.Click

        If FlyoutDialog.Show(Me.ParentForm, New viewProveedores) = DialogResult.OK Then
            Me.cmbComprasProveedor.Text = SelectedCode.ToString
            Me.txtComprasNitProveedor.Text = SelectedNitProveedor
            Me.txtComprasNombreProveedor.Text = SelectedNomProveedor
        End If

    End Sub




    Private Sub txtComprasCodProducto_KeyDown(sender As Object, e As KeyEventArgs) Handles txtComprasCodProducto.KeyDown
        SelectedForm = "COMPRAS"

        If e.KeyCode = Keys.Enter Then
            If Me.txtComprasCodProducto.Text <> "" Then

                If objProducto.ProductoHabilitado(GlobalEmpNit, Me.txtComprasCodProducto.Text) = False Then
                    MsgBox("Producto deshabilitado")
                    Exit Sub
                End If

                If DatosProducto(Me.txtComprasCodProducto.Text) = True Then

                    GlobalCoddocCOMPRA = Me.cmbCoddoc.SelectedValue.ToString
                    VentasCorrelativo = Double.Parse(Me.txtComprasCorrelativo.Text)

                    Dim control As New UserControl_VentaCantidadCompras(Form1.SwitchConfigModoPOS.IsOn)

                    If FlyoutDialog.Show(Me.ParentForm, control) = DialogResult.OK Then
                        Call CargarGridTempLocal()


                        Me.txtComprasFiltro.Text = ""
                        Me.txtComprasCodProducto.Text = ""
                        Me.txtComprasCodProducto.select()
                    End If



                Else
                    Call Form1.Mensaje("Código de producto no existe o se encuentra deshabilitado")
                End If
            Else
                Me.txtComprasFiltro.select()
            End If
        End If

        If e.KeyCode = Keys.F5 Then
            Me.cmdComprasGuardar.PerformClick()
        End If

    End Sub



    Private Function Datosproducto(ByVal Codproducto As String) As Boolean



        Dim result As Boolean

        Using cn As New SqlConnection(strSqlConectionString)
            If cn.State <> ConnectionState.Open Then
                cn.Open()
            End If

            Dim tipoprecio As String
            Select Case "PUBLICO"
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
            cmd.Parameters.AddWithValue("@CODPROD", Codproducto)
            cmd.Parameters.AddWithValue("@ANIO", 0)
            cmd.Parameters.AddWithValue("@MES", 0)
            Dim dr As SqlDataReader
            dr = cmd.ExecuteReader
            dr.Read()
            Try
                If dr.HasRows = True Then
                    Try
                        VentasCorrelativo = Double.Parse(Me.txtComprasCorrelativo.Text)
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

    Private Sub TileViewTempProductosCompras_DoubleClick(sender As Object, e As EventArgs) Handles TileViewTempProductosCompras.DoubleClick
        Dim mouseArgs As MouseEventArgs = TryCast(e, MouseEventArgs)
        Dim hitInfo As TileViewHitInfo = TileViewTempProductosCompras.CalcHitInfo(mouseArgs.Location)

        SelectedForm = "COMPRAS"

        If hitInfo.InItem Then
            SelectedCode = Integer.Parse(TileViewTempProductosCompras.GetRowCellValue(hitInfo.RowHandle, "ID").ToString)
            If Confirmacion("¿Está seguro que desea eliminar este item de la lista?", Me.ParentForm) = True Then


                'Call ObtenerDatosInventario(TileViewTempProductosCompras.GetRowCellValue(hitInfo.RowHandle, "CODPROD").ToString, GlobalAnioProceso, GlobalMesProceso)

                'Dim totalunidades, totalunidadesbonif As Double
                'totalunidades = Double.Parse(TileViewTempProductosCompras.GetRowCellValue(hitInfo.RowHandle, "TOTALUNIDADES").ToString)
                'totalunidadesbonif = Double.Parse(TileViewTempProductosCompras.GetRowCellValue(hitInfo.RowHandle, "TOTALUNIDADESBONIF").ToString)
                ' Call RegresarInventarioComprado(TileViewTempProductosCompras.GetRowCellValue(hitInfo.RowHandle, "CODPROD").ToString, GlobalAnioProceso, GlobalMesProceso, (totalunidades + totalunidadesbonif))

                'Call AbrirConexionSql()
                'Dim cmd As New SqlCommand("DELETE FROM TEMP_VENTAS WHERE ID=" & SelectedCode, cn)
                'cmd.ExecuteNonQuery()
                'cmd.Dispose()
                'cn.Close()

                Try
                    Using cn_temp As New SqlConnection(strSqlConectionString)
                        If cn_temp.State <> ConnectionState.Open Then
                            cn_temp.Open()
                        End If

                        Dim cmd As New SqlCommand("DELETE FROM TEMP_VENTAS WHERE ID=" & SelectedCode, cn_temp)
                        cmd.ExecuteNonQuery()

                    End Using
                Catch ex As Exception

                End Try


                Call CargarGridTempLocal()
                Me.txtComprasCodProducto.select()
            End If

        End If
    End Sub


    Private Sub DGV_ListadoProductosCompras_KeyDown(sender As Object, e As KeyEventArgs) Handles DGV_ListadoProductosCompras.KeyDown
        If e.KeyCode = Keys.Enter Then
            Try
                SelectedForm = "COMPRAS"
                GlobalCoddocCOMPRA = Me.cmbCoddoc.SelectedValue.ToString

                VentasCorrelativo = Double.Parse(Me.txtComprasCorrelativo.Text)
                VentasCodProducto = Me.DGV_ListadoProductosCompras.Item(0, Me.DGV_ListadoProductosCompras.CurrentRow.Index).Value.ToString
                VentasDesProducto = Me.DGV_ListadoProductosCompras.Item(1, Me.DGV_ListadoProductosCompras.CurrentRow.Index).Value.ToString
                VentasCodMedida = Me.DGV_ListadoProductosCompras.Item(2, Me.DGV_ListadoProductosCompras.CurrentRow.Index).Value.ToString
                VentasEquivale = Integer.Parse(Me.DGV_ListadoProductosCompras.Item(10, Me.DGV_ListadoProductosCompras.CurrentRow.Index).Value.ToString)
                VentasCostoProducto = Double.Parse(Me.DGV_ListadoProductosCompras.Item(9, Me.DGV_ListadoProductosCompras.CurrentRow.Index).Value.ToString)
                VentasPrecioProducto = Double.Parse(Me.DGV_ListadoProductosCompras.Item(4, Me.DGV_ListadoProductosCompras.CurrentRow.Index).Value.ToString)
                VentasExistencia = Double.Parse(Me.DGV_ListadoProductosCompras.Item(5, Me.DGV_ListadoProductosCompras.CurrentRow.Index).Value.ToString)
                VentasAnio = 0 ' Integer.Parse(Me.cmdAnioProceso.Text)
                VentasMes = 0 ' Integer.Parse(Me.cmdMesProceso.SelectedValue)

                'ABRE EL FLYOUTDIALOG CON EL USER CONTROL PARA LA CANTIDAD SELECCIONADA
                Dim control As New UserControl_VentaCantidadCompras(Form1.SwitchConfigModoPOS.IsOn)
                If FlyoutDialog.Show(Me.ParentForm, control) = DialogResult.OK Then
                    Call CargarGridTempLocal()


                    Me.txtComprasFiltro.Text = ""
                    Me.txtComprasCodProducto.select()
                End If

            Catch ex As Exception
            End Try
        End If

        If e.KeyCode = Keys.Add Then
            Dim busqueda As String
            busqueda = Me.DGV_ListadoProductosCompras.Item(1, Me.DGV_ListadoProductosCompras.CurrentRow.Index).Value.ToString
            busqueda = Strings.Replace(busqueda, " ", "+", 1, -1, CompareMethod.Text)
            Process.Start("https://www.google.com.gt/search?q=" & busqueda & "&tbm=isch&tbo=u&source=univ&sa=X&ved=0ahUKEwif8t3umsbVAhVI4yYKHXTIA3MQ7AkIMg&biw=1024&bih=652#imgrc=_")
        End If

        If e.KeyCode = Keys.F5 Then
            Me.cmdComprasGuardar.PerformClick()
        End If


    End Sub

    Private Sub DGV_ListadoProductosCompras_DoubleClick(sender As Object, e As EventArgs) Handles DGV_ListadoProductosCompras.DoubleClick
        Try
            SelectedForm = "COMPRAS"
            GlobalCoddocCOMPRA = Me.cmbCoddoc.SelectedValue.ToString

            VentasCorrelativo = Double.Parse(Me.txtComprasCorrelativo.Text)
            VentasCodProducto = Me.DGV_ListadoProductosCompras.Item(0, Me.DGV_ListadoProductosCompras.CurrentRow.Index).Value.ToString
            VentasDesProducto = Me.DGV_ListadoProductosCompras.Item(1, Me.DGV_ListadoProductosCompras.CurrentRow.Index).Value.ToString
            VentasCodMedida = Me.DGV_ListadoProductosCompras.Item(2, Me.DGV_ListadoProductosCompras.CurrentRow.Index).Value.ToString
            VentasEquivale = Integer.Parse(Me.DGV_ListadoProductosCompras.Item(10, Me.DGV_ListadoProductosCompras.CurrentRow.Index).Value.ToString)
            VentasCostoProducto = Double.Parse(Me.DGV_ListadoProductosCompras.Item(9, Me.DGV_ListadoProductosCompras.CurrentRow.Index).Value.ToString)
            VentasPrecioProducto = Double.Parse(Me.DGV_ListadoProductosCompras.Item(4, Me.DGV_ListadoProductosCompras.CurrentRow.Index).Value.ToString)
            VentasExistencia = Integer.Parse(Me.DGV_ListadoProductosCompras.Item(5, Me.DGV_ListadoProductosCompras.CurrentRow.Index).Value.ToString)
            VentasAnio = 0 ' Integer.Parse(Me.cmdAnioProceso.Text)
            VentasMes = 0 ' Integer.Parse(Me.cmdMesProceso.SelectedValue)

            'ABRE EL FLYOUTDIALOG CON EL USER CONTROL PARA LA CANTIDAD SELECCIONADA
            Dim control As New UserControl_VentaCantidadCompras(Form1.SwitchConfigModoPOS.IsOn)
            If FlyoutDialog.Show(Me.ParentForm, control) = DialogResult.OK Then
                Call CargarGridTempLocal()

                Me.txtComprasFiltro.Text = ""
                Me.txtComprasCodProducto.select()
            End If

        Catch ex As Exception
        End Try
    End Sub

    Private Sub cmdComprasFiltroDescripcion_Click(sender As Object, e As EventArgs) Handles cmdComprasFiltroDescripcion.Click
        If Me.txtComprasFiltro.Text <> "" Then
            Call CargarDGVListaProductosCompras(2)
        End If
    End Sub

    Private Sub cmdComprasFiltroDescripcion2_Click(sender As Object, e As EventArgs) Handles cmdComprasFiltroDescripcion2.Click
        If Me.txtComprasFiltro.Text <> "" Then
            Call CargarDGVListaProductosCompras(3)
        End If
    End Sub

    Private Sub cmdComprasFiltroDescripcion3_Click(sender As Object, e As EventArgs) Handles cmdComprasFiltroDescripcion3.Click
        If Me.txtComprasFiltro.Text <> "" Then
            Call CargarDGVListaProductosCompras(4)
        End If
    End Sub
    Private Sub cmdComprasFiltroMarca_Click(sender As Object, e As EventArgs) Handles cmdComprasFiltroMarca.Click
        If Me.txtComprasFiltro.Text <> "" Then
            Call CargarDGVListaProductosCompras(5)
        End If
    End Sub

    Private Sub cmbCoddoc_Leave(sender As Object, e As EventArgs) Handles cmbCoddoc.Leave
        If Me.cmbCoddoc.SelectedValue.ToString <> "" Then
            'CARGA EL CORRELATIVO
            Me.txtComprasCorrelativo.Text = objTipodocumentos.GetCorrelativoDoc(Me.cmbCoddoc.SelectedValue.ToString).ToString
            Call CargarGridTempLocal()
        End If
    End Sub



    Private Sub txtComprasFiltro_KeyDown(sender As Object, e As KeyEventArgs) Handles txtComprasFiltro.KeyDown
        If e.KeyCode = Keys.Enter Then
            If Me.txtComprasFiltro.Text <> "" Then
                Call CargarDGVListaProductosCompras(2)
                Me.DGV_ListadoProductosCompras.select()
            Else
                Call CargarDGVListaProductosCompras(1)
                Me.DGV_ListadoProductosCompras.select()
            End If

        End If

        If e.KeyCode = Keys.F5 Then
            Me.cmdComprasGuardar.PerformClick()
        End If

    End Sub



#End Region




    Private Sub cmdComprasGuardar_Click(sender As Object, e As EventArgs) Handles cmdComprasGuardar.Click

        If Double.Parse(Me.lbTotalCompra.Text) > 0 Then
            If Confirmacion("¿Está seguro que desea Guardar este Compra?", Me.ParentForm) = True Then

                'rellena los datos de la serie de la fact
                If Me.txtComprasSerieFac.Text <> "" Then
                Else
                    Me.txtComprasSerieFac.Text = Me.cmbCoddoc.SelectedValue.ToString
                End If

                If Me.txtComprasNoFac.Text <> "" Then
                Else
                    Me.txtComprasNoFac.Text = Me.txtComprasCorrelativo.Text
                End If


                If Me.cmbComprasProveedor.Text <> "" Then


                    If Me.cmbComprasVendedor.SelectedIndex >= 0 Then
                        GlobalCodVend = CType(Me.cmbComprasVendedor.SelectedValue, Integer)

                        If fcn_GuardarCompra() = True Then



                        Else
                            MsgBox("La compra no se pudo guardar. Intenta guardarla de nuevo. Error: " & GlobalDesError)
                        End If

                    Else
                        Call Form1.Mensaje("Seleccione un vendedor de la lista")
                    End If


                Else
                    Call Aviso("Importante", "Seleccione un Proveedor", Me.ParentForm)
                    Me.XtraTabControl.SelectedTabPage = XtraTabPageProveedor
                End If



            End If
        Else
            Call Aviso("Importante", "No se puede guardar una compra sin productos agregados", Me.ParentForm)
            Me.XtraTabControl.SelectedTabPage = XtraTabPageAgregar
        End If

    End Sub

    Public Function fcn_GuardarCompra() As Boolean

        VentasFechaVencimiento = Me.txtComprasFechaVence.DateTime
        If Me.cmbComprasDiasCredito.Text <> "" Then
            Try
                Integer.Parse(Me.cmbComprasDiasCredito.Text)
                VentasDiasCredito = Integer.Parse(Me.cmbComprasDiasCredito.Text)
            Catch ex As Exception
                VentasDiasCredito = 0
            End Try
        End If




        Dim result As Boolean

        'recarga el correlativo de ventas
        Me.txtComprasCorrelativo.Text = objTipodocumentos.GetCorrelativoDoc(Me.cmbCoddoc.SelectedValue.ToString)

        'ventana de carga
        Call getLoader()

        Call Form1.EnviarNotificacionesEmail(2, "ARES te informa: Ingreso de " & SelectedForm, "Se ingresó la compra No. " & Me.cmbCoddoc.SelectedValue.ToString & " " & Me.txtComprasCorrelativo.Text & " del proveedor " & Me.txtComprasNombreProveedor.Text & " por un valor de " & FormatCurrency(Me.lbTotalCompra.Text) & " usando el usuario" & GlobalNomUsuario)


        '*** DETERMINA SI ES CONTADO O CREDITO
        If Me.cmbComprasConCre.SelectedIndex >= 0 Then
        Else
            Me.cmbComprasConCre.SelectedIndex = 0
        End If

        '** PROCESO PARA ACTUALIZAR LOS COSTOS

        Dim CostoMedida As Double = 0
        Dim PrecioMedida As Double = 0

        'MANEJA LAS OBSERVACIONES   
        If Me.txtComprasObs.Text <> "" Then
        Else
            Me.txtComprasObs.Text = "SN"
        End If

        'CORREGIR
        Using cn_temp As New SqlConnection(strSqlConectionString)
            If cn_temp.State <> ConnectionState.Open Then
                cn_temp.Open()
            End If

            'Este dr selecciona los datos de la tabla temporal 
            'y los inserta en la temporal de costos antes de actualizarlos
            Dim qry As String = ""
            qry = "Select CODPROD, COSTO, PRECIO, EQUIVALE FROM TEMP_VENTAS WHERE EMPNIT='" & GlobalEmpNit & "' AND CODDOC='" & Me.cmbCoddoc.SelectedValue.ToString & "' "


            Dim cmd2 As New SqlCommand(qry, cn_temp)
            Dim DR2 As SqlDataReader
            DR2 = cmd2.ExecuteReader

            Do While DR2.Read
                'obtiene el costo unitario
                Dim equivale As Integer = Integer.Parse(DR2(3))
                If equivale = 0 Then equivale = 1
                CostoMedida = Double.Parse(DR2(1)) / equivale
                PrecioMedida = Double.Parse(DR2(2)) / equivale

                'crea la tabla de costos / quitar en ORDEN COMPRA
                'inserta un registro por cada precio del producto en la tabla de costos temp
                If InsertarTempCosto(DR2(0).ToString, CostoMedida, PrecioMedida) = True Then
                End If

            Loop

            DR2.Close()
            cmd2.Dispose()
        End Using

        '---------------------------------------------------------------
        ' LEE LOS DATOS EN LA BASE DE DATOS TEMP
        '---------------------------------------------------------------



        Dim sqldocprod As String = ""

        Try
            Using cn_temp As New SqlConnection(strSqlConectionString)
                If cn_temp.State <> ConnectionState.Open Then
                    cn_temp.Open()
                End If



                Dim qrytemp As String = "
                     SELECT 
                        EMPNIT,
                        @ANIO AS ANIO, 
                        @MES AS MES,
                        @DIA AS DIA, 
                        @CODDOC AS CODDOC,
                        @CORRELATIVO AS CORRELATIVO, 
                        CODPROD,
                        DESPROD,
                        CODMEDIDA,
                        CANTIDAD,
                        EQUIVALE,
				        TOTALUNIDADES,
                        COSTO,
                        PRECIO,
                        TOTALCOSTO,
                        TOTALPRECIO,
                        TOTALUNIDADES,
                        TOTALCOSTO,
                        TOTALPRECIO,
                        COSTO,
                        COSTO,
                        BONIF,
                        TOTALBONIF,
                        NOSERIE,
                        ISNULL(EXENTO,0) AS EXENTO,
                        ISNULL(OBS,'') AS OBS, 
                        ISNULL(PRECIOSINIVA,0) AS TOTALIVA, 
                        ISNULL(TOTALPRECIOSINIVA,0) AS TOTALSINIVA, 
                        ISNULL(DESCUENTO,0) AS DESCUENTO, 
                        @LU AS LASTUPDATE,
                        ISNULL(BONIF,0) AS BONIF,
                        ISNULL(TOTALBONIF,0) AS TOTALBONIF
	            FROM TEMP_VENTAS WHERE EMPNIT=@EMPNIT AND CODDOC=@CODDOCI"

                Dim cmdprod As New SqlCommand(qrytemp, cn_temp)
                cmdprod.Parameters.AddWithValue("@EMPNIT", GlobalEmpNit)
                cmdprod.Parameters.AddWithValue("@ANIO", Me.txtComprasFecha.DateTime.Year)
                cmdprod.Parameters.AddWithValue("@MES", Me.txtComprasFecha.DateTime.Month)
                cmdprod.Parameters.AddWithValue("@DIA", Me.txtComprasFecha.DateTime.Day)
                cmdprod.Parameters.AddWithValue("@FECHA", Me.txtComprasFecha.DateTime)
                cmdprod.Parameters.AddWithValue("@LU", Today.Date)
                cmdprod.Parameters.AddWithValue("@HORA", Now.Hour)
                cmdprod.Parameters.AddWithValue("@MINUTO", Now.Minute)
                cmdprod.Parameters.AddWithValue("@CODDOC", Me.cmbCoddoc.SelectedValue.ToString)
                cmdprod.Parameters.AddWithValue("@CODDOCI", Me.cmbCoddoc.SelectedValue.ToString)
                cmdprod.Parameters.AddWithValue("@CORRELATIVO", Double.Parse(Me.txtComprasCorrelativo.Text))

                Dim drtemp As SqlDataReader = cmdprod.ExecuteReader
                Do While drtemp.Read
                    sqldocprod = sqldocprod + "INSERT INTO DOCPRODUCTOS 
                                                (EMPNIT,
                                                ANIO,
                                                MES,
                                                DIA,
                                                CODDOC,
                                                CORRELATIVO,
                                                CODPROD,
                                                DESPROD,
                                                CODMEDIDA,
                                                CANTIDAD,
                                                EQUIVALE,
                                                TOTALUNIDADES,
                                                COSTO,
                                                PRECIO,
                                                TOTALCOSTO,
                                                TOTALPRECIO,
                                                ENTREGADOS_TOTALUNIDADES,
				                                ENTREGADOS_TOTALCOSTO,
                                                ENTREGADOS_TOTALPRECIO,
                                                COSTOANTERIOR,
                                                COSTOPROMEDIO,
                                                CANTIDADBONIF,
                                                TOTALBONIF,
                                                NOSERIE,
                                                EXENTO,
                                                OBS, 
                                                TOTALIVA,
                                                TOTALSINIVA,
                                                DESCUENTO,
                                                LASTUPDATE) 
                                        VALUES
                        (
                            '" + drtemp(0).ToString + "', 
                            " + drtemp(1).ToString + ",
                            " + drtemp(2).ToString + ",
                            " + drtemp(3).ToString + ",
                            '" + drtemp(4).ToString + "',
                            " + drtemp(5).ToString + ",
                            '" + drtemp(6).ToString + "',
                            '" + cleanDesprodString(drtemp(7).ToString) + "',
                            '" + drtemp(8).ToString + "',
                            " + drtemp(9).ToString + ",
                            " + drtemp(10).ToString + ",
                            " + drtemp(11).ToString + ",
                            " + drtemp(12).ToString + ",
                            " + drtemp(13).ToString + ",
                            " + drtemp(14).ToString + ",
                            " + drtemp(15).ToString + ",
                           " + drtemp(16).ToString + ",
				            " + drtemp(17).ToString + ",
                            " + drtemp(18).ToString + ",
                            " + drtemp(19).ToString + ",
                            " + drtemp(20).ToString + ",
                            " + drtemp(30).ToString + ",
                            " + drtemp(31).ToString + ",
                            '" + drtemp(23).ToString + "',
                             " + drtemp(24).ToString + ",
                            '" + drtemp(25).ToString + "', 
                            " + drtemp(26).ToString + ",
                            " + drtemp(27).ToString + ",
                            " + drtemp(28).ToString + ",
                            @LU); 
	                        "

                Loop
            End Using


        Catch ex As Exception

            MsgBox("Error al cargar detalle: " + ex.ToString)
        End Try


        If sqldocprod.Length > 0 Then
            ' MsgBox(sqldocprod)
        Else
            MsgBox("No hay datos para guardar el detalle")
            Exit Function
        End If

        '---------------------------------------------------------------
        'INSERTA LOS DATOS EN LAS TABLAS DE DOCUMENTOS Y DOCPRODUCTOS
        '---------------------------------------------------------------
        Using cn As New SqlConnection(strSqlConectionString)
            If cn.State <> ConnectionState.Open Then
                cn.Open()
            End If

            Dim qry As String = "INSERT INTO DOCUMENTOS (EMPNIT,ANIO,MES,DIA,FECHA,HORA,MINUTO,
							CODDOC,CORRELATIVO,CODCLIENTE,DOC_NIT,
							DOC_NOMCLIE,DOC_DIRCLIE,TOTALCOSTO,TOTALPRECIO,
							CODEMBARQUE,STATUS,CONCRE,USUARIO,CORTE,SERIEFAC,
							NOFAC,CODVEN,PAGO,VUELTO,MARCA,OBS, DOC_ABONO, DOC_SALDO,VENCIMIENTO,DIASCREDITO
							) 
							VALUES
							(
							@EMPNIT,@ANIO,@MES,@DIA,@FECHA,@HORA,@MINUTO,@CODDOC,
							@CORRELATIVO,@CODCLIENTE,@NIT,@NOMBRE,@DIRECCION,
							@TOTALCOSTO,@TOTALPRECIO,@CODEMBARQUE,'O',@CONCRE,
							@USUARIO,'NO',@SERIEFAC,@NOFAC,@CODVEN,@PAGO,
							(@PAGO-@TOTALPRECIO),'NO',@OBS,@ABONO,@SALDO,@VENCIMIENTO,@DIASCREDITO
							);
	                        "



            '---------------------------------------------
            'ahora lo guardo con el procedure de compras
            Dim cmd As New SqlCommand(qry + sqldocprod, cn) '"INSERT_Ventas"

            cmd.Parameters.AddWithValue("@EMPNIT", GlobalEmpNit)
            cmd.Parameters.AddWithValue("@ANIO", Me.txtComprasFecha.DateTime.Year)
            cmd.Parameters.AddWithValue("@MES", Me.txtComprasFecha.DateTime.Month)
            cmd.Parameters.AddWithValue("@DIA", Me.txtComprasFecha.DateTime.Day)
            cmd.Parameters.AddWithValue("@FECHA", Me.txtComprasFecha.DateTime)
            cmd.Parameters.AddWithValue("@LU", Today.Date)
            cmd.Parameters.AddWithValue("@HORA", Now.Hour)
            cmd.Parameters.AddWithValue("@MINUTO", Now.Minute)
            cmd.Parameters.AddWithValue("@CODDOC", Me.cmbCoddoc.SelectedValue.ToString)
            cmd.Parameters.AddWithValue("@CORRELATIVO", Double.Parse(Me.txtComprasCorrelativo.Text))
            cmd.Parameters.AddWithValue("@CODCLIENTE", Integer.Parse(Me.cmbComprasProveedor.Text))
            cmd.Parameters.AddWithValue("@NIT", Me.txtComprasNitProveedor.Text)
            cmd.Parameters.AddWithValue("@NOMBRE", Me.txtComprasNombreProveedor.Text)
            cmd.Parameters.AddWithValue("@DIRECCION", "CIUDAD")
            cmd.Parameters.AddWithValue("@TOTALCOSTO", Double.Parse(Me.lbTotalCompra.Text))
            cmd.Parameters.AddWithValue("@TOTALPRECIO", Double.Parse(Me.lbTotalCompra.Text))
            cmd.Parameters.AddWithValue("@PAGO", Double.Parse(Me.lbTotalCompra.Text))
            cmd.Parameters.AddWithValue("@CODEMBARQUE", "GENERAL")
            cmd.Parameters.AddWithValue("@CONCRE", Me.cmbComprasConCre.SelectedValue.ToString) 'VentasConCre)
            cmd.Parameters.AddWithValue("@USUARIO", GlobalNomUsuario)
            cmd.Parameters.AddWithValue("@SERIEFAC", Me.txtComprasSerieFac.Text)
            cmd.Parameters.AddWithValue("@NOFAC", Me.txtComprasNoFac.Text)
            cmd.Parameters.AddWithValue("@CODVEN", CType(Me.cmbComprasVendedor.SelectedValue, Integer))
            cmd.Parameters.AddWithValue("@OBS", Me.txtComprasObs.Text)
            cmd.Parameters.AddWithValue("@VENCIMIENTO", Me.txtComprasFechaVence.DateTime)
            cmd.Parameters.AddWithValue("@DIASCREDITO", CType(Me.cmbComprasDiasCredito.Text, Integer))

            If Me.cmbComprasConCre.SelectedValue.ToString = "CRE" Then
                cmd.Parameters.AddWithValue("@SALDO", Double.Parse(Me.lbTotalCompra.Text))
                cmd.Parameters.AddWithValue("@ABONO", 0)
            Else
                cmd.Parameters.AddWithValue("@SALDO", 0)
                cmd.Parameters.AddWithValue("@ABONO", Double.Parse(Me.lbTotalCompra.Text))
            End If

            'cmd.ExecuteNonQuery()

            Try
                Dim i As Integer = cmd.ExecuteNonQuery()
                If i > 0 Then
                    result = True
                Else
                    result = False
                End If


            Catch ex As Exception
                GlobalDesError = ex.ToString
                result = False

            End Try


            If result = True Then
                cmd.Dispose()
                GoTo FINALIZAR
            Else
                Call closeLoader()

                Return result
                Exit Function
            End If
        End Using

        'cn.Close()

FINALIZAR:

        'ELIMINA TEMP VENTAS
        Call Delete_temp_Compra(Me.cmbCoddoc.SelectedValue.ToString)

        'AGREGA EL STOCK AL INVENTARIO
        Dim objStock As New classStock
        objStock.entrar_stock_documento(Me.cmbCoddoc.SelectedValue.ToString, Double.Parse(Me.txtComprasCorrelativo.Text))


        Call Form1.Mensaje("COMPRA registrada con éxito")

        Me.lbTotalCompra.Text = "0.00"

        Call closeLoader()

        'carga las variables para el reporte de compras
        Dim rptFecha As Date, rptCorrelativo As Double
        rptFecha = Me.txtComprasFecha.DateTime
        rptCorrelativo = Double.Parse(Me.txtComprasCorrelativo.Text)


        Me.GridTempProductosCompras.DataSource = Nothing
        Call CargarDGVListaProductosCompras(1)

        'actualiza el correlativo de la compra
        Me.txtComprasCorrelativo.Text = objTipodocumentos.UpdateCorrelativoDoc(Me.cmbCoddoc.SelectedValue.ToString, Double.Parse(Me.txtComprasCorrelativo.Text)).ToString



        Me.txtComprasFiltro.Text = ""
        Me.txtComprasSerieFac.Text = ""
        Me.txtComprasNoFac.Text = ""
        Me.cmbComprasProveedor.Text = ""
        Me.txtComprasNitProveedor.Text = ""
        Me.txtComprasNombreProveedor.Text = ""
        Me.txtComprasObs.Text = "SN"
        Me.txtComprasCodProducto.select()

        'abre el reporte de compra al final

        If AbrirReporteCompra(rptFecha, Me.cmbCoddoc.SelectedValue.ToString, rptCorrelativo, "COMPRAS") = True Then
        Else
            MsgBox("La compra se guardó, pero no se generó el formato. Motivo: " & GlobalDesError)
        End If

        'ORDEN DE COMPRA
        'If AbrirReporteCompra(rptFecha, GlobalCoddocORDENCOMPRA, rptCorrelativo, "ORDENCOMPRA") = True Then
        'Else
        ' MsgBox("La ORDEN DE COMPRA se guardó, pero no se generó el formato. Motivo: " & GlobalDesError)
        'End If


        Return result


    End Function


    Function cleanDesprodString(ByVal texto As String) As String

        Return texto

    End Function

    Private Sub Delete_temp_Compra(ByVal coddoc As String)
        Try
            Using cn_temp As New SqlConnection(strSqlConectionString)
                If cn_temp.State <> ConnectionState.Open Then
                    cn_temp.Open()
                End If

                Dim cmd As New SqlCommand("DELETE FROM TEMP_VENTAS WHERE CODDOC=@D AND EMPNIT=@E", cn_temp)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@D", coddoc)
                cmd.ExecuteNonQuery()

            End Using
        Catch ex As Exception

        End Try
    End Sub


    Public Function fcn_GuardarCompra_NORMAL() As Boolean

        VentasFechaVencimiento = Me.txtComprasFechaVence.DateTime
        If Me.cmbComprasDiasCredito.Text <> "" Then
            Try
                Integer.Parse(Me.cmbComprasDiasCredito.Text)
                VentasDiasCredito = Integer.Parse(Me.cmbComprasDiasCredito.Text)
            Catch ex As Exception
                VentasDiasCredito = 0
            End Try
        End If




        Dim result As Boolean

        'recarga el correlativo de ventas
        Me.txtComprasCorrelativo.Text = objTipodocumentos.GetCorrelativoDoc(Me.cmbCoddoc.SelectedValue.ToString)

        'ventana de carga
        Call getLoader()

        Call Form1.EnviarNotificacionesEmail(2, "ARES te informa: Ingreso de " & SelectedForm, "Se ingresó la compra No. " & Me.cmbCoddoc.SelectedValue.ToString & " " & Me.txtComprasCorrelativo.Text & " del proveedor " & Me.txtComprasNombreProveedor.Text & " por un valor de " & FormatCurrency(Me.lbTotalCompra.Text) & " usando el usuario" & GlobalNomUsuario)


        '*** DETERMINA SI ES CONTADO O CREDITO
        If Me.cmbComprasConCre.SelectedIndex >= 0 Then
        Else
            Me.cmbComprasConCre.SelectedIndex = 0
        End If

        '** PROCESO PARA ACTUALIZAR LOS COSTOS

        Dim CostoMedida As Double = 0
        Dim PrecioMedida As Double = 0

        'MANEJA LAS OBSERVACIONES   
        If Me.txtComprasObs.Text <> "" Then
        Else
            Me.txtComprasObs.Text = "SN"
        End If

        Using cn As New SqlConnection(strSqlConectionString)
            If cn.State <> ConnectionState.Open Then
                cn.Open()
            End If

            'Este dr selecciona los datos de la tabla temporal 
            'y los inserta en la temporal de costos antes de actualizarlos
            Dim qry As String = ""
            qry = "Select CODPROD, COSTO, PRECIO, EQUIVALE FROM TEMP_VENTAS WHERE EMPNIT='" & GlobalEmpNit & "' AND CODDOC='" & Me.cmbCoddoc.SelectedValue.ToString & "' AND CORRELATIVO=" & Double.Parse(Me.txtComprasCorrelativo.Text)


            Dim cmd2 As New SqlCommand(qry, cn)
            Dim DR2 As SqlDataReader
            DR2 = cmd2.ExecuteReader

            Do While DR2.Read
                'obtiene el costo unitario
                Dim equivale As Integer = Integer.Parse(DR2(3))
                If equivale = 0 Then equivale = 1
                CostoMedida = Double.Parse(DR2(1)) / equivale
                PrecioMedida = Double.Parse(DR2(2)) / equivale

                'crea la tabla de costos / quitar en ORDEN COMPRA
                'inserta un registro por cada precio del producto en la tabla de costos temp
                If InsertarTempCosto(DR2(0).ToString, CostoMedida, PrecioMedida) = True Then
                End If

            Loop

            DR2.Close()
            cmd2.Dispose()
        End Using

        '---------------------------------------------------------------
        ' LEE LOS DATOS EN LA BASE DE DATOS TEMP
        '---------------------------------------------------------------





        '---------------------------------------------------------------
        'INSERTA LOS DATOS EN LAS TABLAS DE DOCUMENTOS Y DOCPRODUCTOS
        '---------------------------------------------------------------
        Using cn As New SqlConnection(strSqlConectionString)
            If cn.State <> ConnectionState.Open Then
                cn.Open()
            End If

            Dim qry As String = "INSERT INTO DOCUMENTOS (EMPNIT,ANIO,MES,DIA,FECHA,HORA,MINUTO,
							CODDOC,CORRELATIVO,CODCLIENTE,DOC_NIT,
							DOC_NOMCLIE,DOC_DIRCLIE,TOTALCOSTO,TOTALPRECIO,
							CODEMBARQUE,STATUS,CONCRE,USUARIO,CORTE,SERIEFAC,
							NOFAC,CODVEN,PAGO,VUELTO,MARCA,OBS, DOC_ABONO, DOC_SALDO,VENCIMIENTO,DIASCREDITO
							) 
							VALUES
							(
							@EMPNIT,@ANIO,@MES,@DIA,@FECHA,@HORA,@MINUTO,@CODDOC,
							@CORRELATIVO,@CODCLIENTE,@NIT,@NOMBRE,@DIRECCION,
							@TOTALCOSTO,@TOTALPRECIO,@CODEMBARQUE,'O',@CONCRE,
							@USUARIO,'NO',@SERIEFAC,@NOFAC,@CODVEN,@PAGO,
							(@PAGO-@TOTALPRECIO),'NO',@OBS,@ABONO,@SALDO,@VENCIMIENTO,@DIASCREDITO
							);
	                        INSERT INTO DOCPRODUCTOS 
                            (EMPNIT,ANIO,MES,DIA,CODDOC,CORRELATIVO,CODPROD,DESPROD,CODMEDIDA,CANTIDAD,EQUIVALE,TOTALUNIDADES,COSTO,PRECIO,TOTALCOSTO,TOTALPRECIO,ENTREGADOS_TOTALUNIDADES,ENTREGADOS_TOTALCOSTO,ENTREGADOS_TOTALPRECIO,COSTOANTERIOR,COSTOPROMEDIO,CANTIDADBONIF,TOTALBONIF,OBS,LASTUPDATE) 
                            SELECT EMPNIT,@ANIO AS ANIO, @MES AS MES,@DIA AS DIA, CODDOC, CORRELATIVO, CODPROD,DESPROD,CODMEDIDA,CANTIDAD,EQUIVALE,TOTALUNIDADES,COSTO,PRECIO,TOTALCOSTO,TOTALPRECIO,TOTALUNIDADES,TOTALCOSTO,TOTALPRECIO,COSTO,COSTO,BONIF,TOTALBONIF,OBS,@LU AS LASTUPDATE FROM TEMP_VENTAS
                            WHERE EMPNIT=@EMPNIT AND CODDOC=@CODDOC AND CORRELATIVO=@CORRELATIVO;
	                        DELETE FROM TEMP_VENTAS WHERE EMPNIT=@EMPNIT AND CODDOC=@CODDOC AND CORRELATIVO=@CORRELATIVO"

            '---------------------------------------------
            'ahora lo guardo con el procedure de compras
            Dim cmd As New SqlCommand(qry, cn) '"INSERT_Ventas"

            'cmd.CommandType = CommandType.StoredProcedure

            cmd.Parameters.AddWithValue("@EMPNIT", GlobalEmpNit)
            cmd.Parameters.AddWithValue("@ANIO", Me.txtComprasFecha.DateTime.Year)
            cmd.Parameters.AddWithValue("@MES", Me.txtComprasFecha.DateTime.Month)
            cmd.Parameters.AddWithValue("@DIA", Me.txtComprasFecha.DateTime.Day)
            cmd.Parameters.AddWithValue("@FECHA", Me.txtComprasFecha.DateTime)
            cmd.Parameters.AddWithValue("@LU", Today.Date)
            cmd.Parameters.AddWithValue("@HORA", Now.Hour)
            cmd.Parameters.AddWithValue("@MINUTO", Now.Minute)
            cmd.Parameters.AddWithValue("@CODDOC", Me.cmbCoddoc.SelectedValue.ToString)
            cmd.Parameters.AddWithValue("@CORRELATIVO", Double.Parse(Me.txtComprasCorrelativo.Text))
            cmd.Parameters.AddWithValue("@CODCLIENTE", Integer.Parse(Me.cmbComprasProveedor.Text))
            cmd.Parameters.AddWithValue("@NIT", Me.txtComprasNitProveedor.Text)
            cmd.Parameters.AddWithValue("@NOMBRE", Me.txtComprasNombreProveedor.Text)
            cmd.Parameters.AddWithValue("@DIRECCION", "CIUDAD")
            cmd.Parameters.AddWithValue("@TOTALCOSTO", Double.Parse(Me.lbTotalCompra.Text))
            cmd.Parameters.AddWithValue("@TOTALPRECIO", Double.Parse(Me.lbTotalCompra.Text))
            cmd.Parameters.AddWithValue("@PAGO", Double.Parse(Me.lbTotalCompra.Text))
            cmd.Parameters.AddWithValue("@CODEMBARQUE", "GENERAL")
            cmd.Parameters.AddWithValue("@CONCRE", Me.cmbComprasConCre.SelectedValue.ToString) 'VentasConCre)
            cmd.Parameters.AddWithValue("@USUARIO", GlobalNomUsuario)
            cmd.Parameters.AddWithValue("@SERIEFAC", Me.txtComprasSerieFac.Text)
            cmd.Parameters.AddWithValue("@NOFAC", Me.txtComprasNoFac.Text)
            cmd.Parameters.AddWithValue("@CODVEN", CType(Me.cmbComprasVendedor.SelectedValue, Integer))
            cmd.Parameters.AddWithValue("@OBS", Me.txtComprasObs.Text)
            cmd.Parameters.AddWithValue("@VENCIMIENTO", Me.txtComprasFechaVence.DateTime)
            cmd.Parameters.AddWithValue("@DIASCREDITO", CType(Me.cmbComprasDiasCredito.Text, Integer))

            If Me.cmbComprasConCre.SelectedValue.ToString = "CRE" Then
                cmd.Parameters.AddWithValue("@SALDO", Double.Parse(Me.lbTotalCompra.Text))
                cmd.Parameters.AddWithValue("@ABONO", 0)
            Else
                cmd.Parameters.AddWithValue("@SALDO", 0)
                cmd.Parameters.AddWithValue("@ABONO", Double.Parse(Me.lbTotalCompra.Text))
            End If

            'cmd.ExecuteNonQuery()

            Try
                Dim i As Integer = cmd.ExecuteNonQuery()
                If i > 0 Then
                    result = True
                Else
                    result = False
                End If


            Catch ex As Exception

                result = False

            End Try


            If result = True Then
                cmd.Dispose()
                GoTo FINALIZAR
            Else
                Call closeLoader()

                Return result
                Exit Function
            End If
        End Using

        'cn.Close()

FINALIZAR:
        'AGREGA EL STOCK AL INVENTARIO
        Dim objStock As New classStock
        objStock.entrar_stock_documento(Me.cmbCoddoc.Text, Double.Parse(Me.txtComprasCorrelativo.Text))


        Call Form1.Mensaje("COMPRA registrada con éxito")

        Me.lbTotalCompra.Text = "0.00"

        Call closeLoader()

        'carga las variables para el reporte de compras
        Dim rptFecha As Date, rptCorrelativo As Double
        rptFecha = Me.txtComprasFecha.DateTime
        rptCorrelativo = Double.Parse(Me.txtComprasCorrelativo.Text)


        Me.GridTempProductosCompras.DataSource = Nothing

        'actualiza el correlativo de la compra
        Me.txtComprasCorrelativo.Text = objTipodocumentos.UpdateCorrelativoDoc(Me.cmbCoddoc.SelectedValue.ToString, Double.Parse(Me.txtComprasCorrelativo.Text)).ToString



        Me.txtComprasFiltro.Text = ""
        Me.txtComprasSerieFac.Text = ""
        Me.txtComprasNoFac.Text = ""
        Me.cmbComprasProveedor.Text = ""
        Me.txtComprasNitProveedor.Text = ""
        Me.txtComprasNombreProveedor.Text = ""
        Me.txtComprasObs.Text = "SN"
        Me.txtComprasCodProducto.select()

        'abre el reporte de compra al final

        If AbrirReporteCompra(rptFecha, Me.cmbCoddoc.SelectedValue.ToString, rptCorrelativo, "COMPRAS") = True Then
        Else
            MsgBox("La compra se guardó, pero no se generó el formato. Motivo: " & GlobalDesError)
        End If

        'ORDEN DE COMPRA
        'If AbrirReporteCompra(rptFecha, GlobalCoddocORDENCOMPRA, rptCorrelativo, "ORDENCOMPRA") = True Then
        'Else
        ' MsgBox("La ORDEN DE COMPRA se guardó, pero no se generó el formato. Motivo: " & GlobalDesError)
        'End If


        Return result


    End Function


    'RUTINA QUE ACTUALIZA LOS COSTOS POR CADA PRECIO DEL PRODUCTO

    Private Function InsertarTempCosto(ByVal codprod As String, ByVal costo As Double, ByVal Precio As Double) As Boolean

        Dim result As Boolean



        Using cn As New SqlConnection(strSqlConectionString)
            If cn.State <> ConnectionState.Open Then
                cn.Open()
            End If

            'SELECCIONA LOS PRECIOS DEL PRODUCTO SELECCIONADO

            Try
                Dim qry As String = "SELECT EMPNIT, CODPROD, CODMEDIDA, EQUIVALE, COSTO, PRECIO FROM PRECIOS WHERE EMPNIT='" & GlobalEmpNit & "' AND CODPROD='" & codprod & "'"
                Dim cmd0 As New SqlCommand(qry, cn)

                Dim dr7 As SqlDataReader = cmd0.ExecuteReader
                Do While dr7.Read
                    If fcn_UpdateCostosProducto(GlobalEmpNit, codprod, dr7(2).ToString, Math.Round((Integer.Parse(dr7(3)) * costo), 4), Math.Round(Integer.Parse(dr7(3)) * (Precio - costo), 2)) = True Then
                    End If
                Loop
                'dr7.Close()
                'cmd0.Dispose()

                '-------------nuevo --------------------------
                'actualiza el costo unitario de la tabla productos

                Dim cmdUP As New SqlCommand("UPDATE PRODUCTOS SET COSTO=@COSTO WHERE EMPNIT=@EMPNIT AND CODPROD=@CODPROD", cn)
                cmdUP.Parameters.AddWithValue("@EMPNIT", GlobalEmpNit)
                cmdUP.Parameters.AddWithValue("@CODPROD", codprod)
                cmdUP.Parameters.AddWithValue("@COSTO", costo)
                cmdUP.ExecuteNonQuery()
                'cmdUP.Dispose()

                result = True

            Catch ex As Exception
                GlobalDesError = ex.ToString
                result = False
            End Try
        End Using



        Return result
    End Function



    Private Function fcn_UpdateCostosProducto(ByVal empnit As String, ByVal codprod As String, ByVal codmedida As String, ByVal costo As Double, ByVal utilidad As Double) As Boolean
        'MsgBox(codprod + " - " + codmedida + " " + costo.ToString)

        Dim result As Boolean

        Try

            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If



                Dim cmd1 As New SqlCommand("UPDATE PRECIOS SET COSTO=@COSTO, UTILIDAD=@UTILIDAD, PORCUTILIDAD=@PORCUTILIDAD WHERE EMPNIT=@EMPNIT AND CODPROD=@CODPROD AND CODMEDIDA=@CODMEDIDA", cn)
                cmd1.Parameters.AddWithValue("@EMPNIT", GlobalEmpNit)
                cmd1.Parameters.AddWithValue("@CODPROD", codprod)
                cmd1.Parameters.AddWithValue("@CODMEDIDA", codmedida)
                cmd1.Parameters.AddWithValue("@COSTO", costo)
                cmd1.Parameters.AddWithValue("@UTILIDAD", utilidad)
                cmd1.Parameters.AddWithValue("@PORCUTILIDAD", 0)
                cmd1.ExecuteNonQuery()
                result = True

            End Using
            'result = objConection.EjecutarComandoSql(cmd1)

        Catch ex As Exception
            GlobalDesError = "Error al actualizar costos de producto. " & ex.ToString
            MsgBox(GlobalDesError)
            result = False
        End Try

        Return result

    End Function



    Private Sub btnListado_Click(sender As Object, e As EventArgs) Handles btnListado.Click
        Me.FlyoutPanelListado.ShowPopup()
        Call CargarListadoFacturas(Me.cmbCoddoc.Text)
    End Sub

    Private Sub CargarListadoFacturas(ByVal coddoc As String)

        Selected_Fecha_fac = Me.txtComprasFecha.DateTime

        Dim tbl As New DataTable 'DSDOCUMENTOS.tblListaFacturasDataTable

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If
                Dim cmd As New SqlCommand("SELECT CODDOC, CORRELATIVO, DOC_NOMCLIE AS NOMCLIE, TOTALPRECIO AS IMPORTE, STATUS AS ST, FEL_UUDI AS UUDI
                        FROM DOCUMENTOS WHERE EMPNIT=@E AND CODDOC=@D AND FECHA=@F", cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@D", coddoc)
                cmd.Parameters.AddWithValue("@F", Me.txtComprasFecha.DateTime)
                Dim da As New SqlDataAdapter
                da.SelectCommand = cmd
                da.Fill(tbl)


            End Using

        Catch ex As Exception
            tbl = Nothing
        End Try


        Me.GridListado.DataSource = Nothing
        Me.GridListado.DataSource = tbl
        Me.GridListado.Refresh()

    End Sub


    Dim drwlistado As DataRow

    Dim Selected_Coddoc_fac As String
    Dim Selected_Correlativo_fac As Double
    Dim Selected_Fecha_fac As Date
    Dim Selected_St_fac As String
    Dim Selected_uudi_fac As String


    Private Sub GridViewListado_focusedRowChanged(sender As Object, e As DevExpress.XtraGrid.Views.Base.focusedRowChangedEventArgs) Handles GridViewListado.focusedRowChanged
        drwlistado = Nothing

        Try
            drwlistado = Me.GridViewListado.GetfocusedDataRow

            Selected_Coddoc_fac = drwlistado.Item(0).ToString
            Selected_Correlativo_fac = Double.Parse(drwlistado.Item(1))
            Selected_St_fac = drwlistado.Item(4).ToString
            Selected_uudi_fac = drwlistado.Item(5).ToString
        Catch ex As Exception
            Selected_Coddoc_fac = "SN"
        End Try
    End Sub



    Private Sub cmbTipoProveedor_Leave(sender As Object, e As EventArgs) Handles cmbTipoProveedor.Leave

        Call CargarDGVListaProductosCompras(0)

    End Sub

    Private Sub cmbTipoProveedor_KeyDown(sender As Object, e As KeyEventArgs) Handles cmbTipoProveedor.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.txtComprasFiltro.select()
        End If
    End Sub

    Private Sub GridViewListado_DoubleClick(sender As Object, e As EventArgs) Handles GridViewListado.DoubleClick

        If Selected_Coddoc_fac = "SN" Then
            Exit Sub
        End If

        If AbrirReporteCompra(Selected_Fecha_fac, Selected_Coddoc_fac, Selected_Correlativo_fac, "COMPRAS") = True Then
        Else
            MsgBox("La compra se guardó, pero no se generó el formato. Motivo: " & GlobalDesError)
        End If


    End Sub

End Class

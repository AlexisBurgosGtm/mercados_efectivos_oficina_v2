Imports System.Data.SqlClient
Imports System.Threading.Tasks
Imports DevExpress
Imports DevExpress.XtraBars.Docking2010.Customization
Imports DevExpress.XtraGrid.Views.Tile
Imports DevExpress.XtraGrid.Views.Tile.ViewInfo
Imports DevExpress.XtraSplashScreen


Public Class ViewDocumentos

    Private Sub ViewDocumentos_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Call CargarMesProceso()
        Call CargarTipoDocumentos()


        Me.cmbMesDocumento.SelectedValue = Today.Date.Month
        Me.cmbAnioDocumento.Text = Today.Date.Year.ToString


        Call CargarGrid()



    End Sub


#Region " ** VARIABLES ** "
    Dim GlobalTipoDoc As String

    Dim SelectedStatusDoc As String
    Dim SelectedMarcado As String
    Dim SelectedDocImporte As Double
    Dim SelectedDocConCre As String
    Dim SelectedNitCliente As String
    Dim SelectedNomCliente As String
    Dim SelectedUUDI As String
    Dim SelectedCodEmbarque As String

    Dim SelectedCodVendedor As Integer

    Dim SelectedCodcliente As Integer

    Dim drw As DataRow

#End Region


#Region " ** CARGAS DE DATOS ** "

    'EVENTO QUE OCURRE AL SELECCIONAR UN DOCUMENTO
    Private Sub CargarDatos(ByVal dr As DataRow)
        SelectedCode = CType(dr.Item(14), Integer)
        SelectedFecha = Date.Parse(dr.Item(3))
        SelectedCoddoc = dr.Item(1).ToString
        SelectedCorrelativo = CType(dr.Item(2), Double)
        SelectedStatusDoc = dr.Item(13).ToString
        SelectedNitCliente = dr.Item(4).ToString
        SelectedDocImporte = CType(dr.Item(9), Double)
        SelectedDocConCre = dr.Item(12).ToString
        SelectedCodcliente = CType(dr.Item(15), Integer)
        SelectedUUDI = dr.Item(16).ToString
        SelectedCodEmbarque = dr.Item(7).ToString
        SelectedNomCliente = dr.Item(5).ToString
        Try
            SelectedMarcado = dr.Item(7).ToString

            If SelectedMarcado = "SI" Then
                Me.BarButRadMenListadosObsMarca.Enabled = True
            Else
                Me.BarButRadMenListadosObsMarca.Enabled = False
            End If

        Catch ex As Exception

        End Try

    End Sub



    Private Sub CargarGrid()
        Me.GridListados.DataSource = Nothing
        Me.GridListados.DataSource = tblDocumentos(Me.cmbTipoDocumento.SelectedValue.ToString)
        Me.GridListados.Refresh()
    End Sub

    Private Sub CargarTipoDocumentos()

        Dim objtTipoDoc As New ClassTipoDocumentos(GlobalEmpNit)
        With Me.cmbTipoDocumento
            .DataSource = objtTipoDoc.tblTipos()
            .ValueMember = "TIPO"
            .DisplayMember = "DESCRIPCION"
        End With

    End Sub

    Public Sub CargarMesProceso()
        Dim tblmeses As New DataTable
        With tblmeses.Columns
            .Add("CODMES", GetType(Integer))
            .Add("DESMES", GetType(String))
        End With

        With tblmeses.Rows
            .Add(New Object() {1, "ENERO"})
            .Add(New Object() {2, "FEBRERO"})
            .Add(New Object() {3, "MARZO"})
            .Add(New Object() {4, "ABRIL"})
            .Add(New Object() {5, "MAYO"})
            .Add(New Object() {6, "JUNIO"})
            .Add(New Object() {7, "JULIO"})
            .Add(New Object() {8, "AGOSTO"})
            .Add(New Object() {9, "SEPTIEMBRE"})
            .Add(New Object() {10, "OCTUBRE"})
            .Add(New Object() {11, "NOVIEMBRE"})
            .Add(New Object() {12, "DICIEMBRE"})
        End With

        With Me.cmbMesDocumento
            .DataSource = tblmeses
            .DisplayMember = "DESMES"
            .ValueMember = "CODMES"
        End With

        Exit Sub



    End Sub 'CARGA EL MES Y AÑO DE PROCESO

    Private Function tblDocumentos(ByVal tipodoc As String) As DataTable
        Dim tbl As New DSDOCUMENTOS.tblDocumentosDataTable

        Dim sql As String

        Select Case tipodoc
            Case "COR"
                sql = "SELECT EMPNIT, 'CORTE' AS CODDOC,CORRELATIVO, FECHA, 'SN' AS NIT, 'SN' AS NOMCLIENTE, 
                        'SN' AS DIRCLIENTE, 'SN' AS MARCA, TOTALCOSTO, TOTALVENTA AS TOTALPRECIO, 
                        TOTALTARJETA, HORA, MINUTO, 'CON' AS CONCRE, 'O' AS ST, ID, 0 AS CODCLIENTE,
                        'SN' AS DOCREF, CODCAJA
                        FROM CORTES
                        WHERE (ANIO = @ANIO) AND (MES = @MES) AND (EMPNIT = @EMPNIT) AND ('COR' = @TIPODOC)"

            Case "ORT"
                sql = "SELECT DOCUMENTOS_ORDENTRABAJO.EMPNIT, DOCUMENTOS_ORDENTRABAJO.CODDOC, DOCUMENTOS_ORDENTRABAJO.CORRELATIVO, DOCUMENTOS_ORDENTRABAJO.FECHA, CLIENTES.NIT, CLIENTES.NOMBRECLIENTE AS NOMCLIENTE, 
                            CLIENTES.DIRCLIENTE, DOCUMENTOS_ORDENTRABAJO.ORDEN AS MARCA, 0 AS TOTALCOSTO, DOCUMENTOS_ORDENTRABAJO.IMPORTE AS TOTALPRECIO, 0 AS TOTALTARJETA,CONCAT(DOCUMENTOS_ORDENTRABAJO.HORA,':',DOCUMENTOS_ORDENTRABAJO.MINUTO) AS HORAMINUTO, 
                            'CON' AS CONCRE, DOCUMENTOS_ORDENTRABAJO.ST, DOCUMENTOS_ORDENTRABAJO.ID, DOCUMENTOS_ORDENTRABAJO.CODCLIENTE,'SN' AS DOCREF, CODCAJA
                            FROM DOCUMENTOS_ORDENTRABAJO LEFT OUTER JOIN
                            CLIENTES ON DOCUMENTOS_ORDENTRABAJO.EMPNIT = CLIENTES.EMPNIT AND DOCUMENTOS_ORDENTRABAJO.CODCLIENTE = CLIENTES.CODCLIENTE
                            WHERE (DOCUMENTOS_ORDENTRABAJO.EMPNIT = @EMPNIT) AND (DOCUMENTOS_ORDENTRABAJO.ANIO = @ANIO) AND (DOCUMENTOS_ORDENTRABAJO.MES = @MES) ORDER BY DOCUMENTOS_ORDENTRABAJO.ID"

            Case "FAC"
                sql = "SELECT        DOCUMENTOS.EMPNIT, DOCUMENTOS.CODDOC, DOCUMENTOS.CORRELATIVO, DOCUMENTOS.FECHA, 
DOCUMENTOS.DOC_NIT AS NIT, CONCAT(CLIENTES.NEGOCIO,'-',DOCUMENTOS.DOC_NOMCLIE) AS NOMCLIENTE, 
                         DOCUMENTOS.DOC_DIRCLIE AS DIRCLIENTE, DOCUMENTOS.CODEMBARQUE AS MARCA, 
                        DOCUMENTOS.TOTALCOSTO, 
                        DOCUMENTOS.TOTALPRECIO, DOCUMENTOS.TOTALTARJETA, 
                        CONCAT(DOCUMENTOS.HORA, ':', DOCUMENTOS.MINUTO) AS HORAMINUTO, 
                        DOCUMENTOS.CONCRE, 
                        DOCUMENTOS.STATUS AS ST, 
                        DOCUMENTOS.ID, 
                        DOCUMENTOS.CODCLIENTE, 
                        DOCUMENTOS.FEL_UUDI AS DOCREF, 
                        DOCUMENTOS.CODCAJA
FROM            DOCUMENTOS LEFT OUTER JOIN
                         CLIENTES ON DOCUMENTOS.EMPNIT = CLIENTES.EMPNIT AND DOCUMENTOS.CODCLIENTE = CLIENTES.CODCLIENTE LEFT OUTER JOIN
                         TIPODOCUMENTOS ON DOCUMENTOS.CODDOC = TIPODOCUMENTOS.CODDOC AND DOCUMENTOS.EMPNIT = TIPODOCUMENTOS.EMPNIT
WHERE        (DOCUMENTOS.ANIO = @ANIO) AND (DOCUMENTOS.MES = @MES) AND (TIPODOCUMENTOS.TIPODOC = @TIPODOC) AND (DOCUMENTOS.EMPNIT = @EMPNIT)"

            Case "DEV"
                sql = "SELECT DOCUMENTOS.EMPNIT, 
                            DOCUMENTOS.CODDOC, 
                            DOCUMENTOS.CORRELATIVO, 
                            DOCUMENTOS.FECHA, 
                            DOCUMENTOS.DOC_NIT AS NIT, 
                            DOCUMENTOS.DOC_NOMCLIE AS NOMCLIENTE, 
                            DOCUMENTOS.DOC_DIRCLIE AS DIRCLIENTE, 
                            DOCUMENTOS.CODEMBARQUE AS MARCA, 
                            DOCUMENTOS.TOTALCOSTO, 
                            DOCUMENTOS.TOTALPRECIO, 
                            DOCUMENTOS.TOTALTARJETA, 
                            CONCAT(DOCUMENTOS.HORA,':',DOCUMENTOS.MINUTO) AS HORAMINUTO, 
                            DOCUMENTOS.CONCRE,
                            DOCUMENTOS.STATUS AS ST, 
                            DOCUMENTOS.ID, 
                            DOCUMENTOS.CODCLIENTE,
                            DOCUMENTOS.FEL_UUDI AS DOCREF, 
                            CODCAJA
                            FROM DOCUMENTOS LEFT OUTER JOIN TIPODOCUMENTOS ON DOCUMENTOS.CODDOC = TIPODOCUMENTOS.CODDOC AND DOCUMENTOS.EMPNIT = TIPODOCUMENTOS.EMPNIT
                            WHERE (DOCUMENTOS.ANIO = @ANIO) AND (DOCUMENTOS.MES = @MES) AND (TIPODOCUMENTOS.TIPODOC = @TIPODOC) AND (DOCUMENTOS.EMPNIT = @EMPNIT)"

            Case "DPE"
                sql = "SELECT        DOCUMENTOS_BANCO.EMPNIT, DOCUMENTOS_BANCO.CODDOC, DOCUMENTOS_BANCO.CORRELATIVO, DOCUMENTOS_BANCO.FECHA, BANCOS.DESBANCO AS NIT, 
                         DOCUMENTOS_BANCO.ENCARGADO AS NOMCLIENTE, DOCUMENTOS_BANCO.DESCRIPCION AS DIRCLIENTE, DOCUMENTOS_BANCO.CODEMBARQUE AS MARCA, 0 AS TOTALCOSTO, 
                         DOCUMENTOS_BANCO.IMPORTE AS TOTALPRECIO, 0 AS TOTALTARJETA, 0 AS HORAMINUTO, DOCUMENTOS_BANCO.TIPO AS CONCRE, 'O' AS ST, DOCUMENTOS_BANCO.ID, 0 AS CODCLIENTE, 
                         CUENTAS.NOCUENTA AS DOCREF, DOCUMENTOS_BANCO.CODCUENTA
                        FROM            TIPODOCUMENTOS RIGHT OUTER JOIN
                                                 DOCUMENTOS_BANCO ON TIPODOCUMENTOS.CODDOC = DOCUMENTOS_BANCO.CODDOC AND TIPODOCUMENTOS.EMPNIT = DOCUMENTOS_BANCO.EMPNIT LEFT OUTER JOIN
                                                 BANCOS RIGHT OUTER JOIN
                                                 CUENTAS ON BANCOS.CODBANCO = CUENTAS.CODBANCO ON DOCUMENTOS_BANCO.CODCUENTA = CUENTAS.CODCUENTA AND DOCUMENTOS_BANCO.EMPNIT = CUENTAS.EMPNIT
                        WHERE        (DOCUMENTOS_BANCO.ANIO = @ANIO) AND (DOCUMENTOS_BANCO.MES = @MES) AND (DOCUMENTOS_BANCO.EMPNIT = @EMPNIT) AND (TIPODOCUMENTOS.TIPODOC = 'DPE') AND (DOCUMENTOS_BANCO.TIPO='E')"

            Case "DPS"
                sql = "SELECT        DOCUMENTOS_BANCO.EMPNIT, DOCUMENTOS_BANCO.CODDOC, DOCUMENTOS_BANCO.CORRELATIVO, DOCUMENTOS_BANCO.FECHA, BANCOS.DESBANCO AS NIT, 
                         DOCUMENTOS_BANCO.ENCARGADO AS NOMCLIENTE, DOCUMENTOS_BANCO.DESCRIPCION AS DIRCLIENTE, DOCUMENTOS_BANCO.CODEMBARQUE AS MARCA, 0 AS TOTALCOSTO, 
                         DOCUMENTOS_BANCO.IMPORTE AS TOTALPRECIO, 0 AS TOTALTARJETA, 0 AS HORAMINUTO, DOCUMENTOS_BANCO.TIPO AS CONCRE, 'O' AS ST, DOCUMENTOS_BANCO.ID, 0 AS CODCLIENTE, 
                         CUENTAS.NOCUENTA AS DOCREF, DOCUMENTOS_BANCO.CODCUENTA
                        FROM            TIPODOCUMENTOS RIGHT OUTER JOIN
                                                 DOCUMENTOS_BANCO ON TIPODOCUMENTOS.CODDOC = DOCUMENTOS_BANCO.CODDOC AND TIPODOCUMENTOS.EMPNIT = DOCUMENTOS_BANCO.EMPNIT LEFT OUTER JOIN
                                                 BANCOS RIGHT OUTER JOIN
                                                 CUENTAS ON BANCOS.CODBANCO = CUENTAS.CODBANCO ON DOCUMENTOS_BANCO.CODCUENTA = CUENTAS.CODCUENTA AND DOCUMENTOS_BANCO.EMPNIT = CUENTAS.EMPNIT
                        WHERE        (DOCUMENTOS_BANCO.ANIO = @ANIO) AND (DOCUMENTOS_BANCO.MES = @MES) AND (DOCUMENTOS_BANCO.EMPNIT = @EMPNIT) AND (TIPODOCUMENTOS.TIPODOC = 'DPS') AND (DOCUMENTOS_BANCO.TIPO='S')"

            Case "INF"
                sql = "SELECT DOCUMENTOS.EMPNIT, DOCUMENTOS.CODDOC, DOCUMENTOS.CORRELATIVO, DOCUMENTOS.FECHA, DOCUMENTOS.DOC_NIT AS NIT, DOCUMENTOS.DOC_NOMCLIE AS NOMCLIENTE, 
                                            DOCUMENTOS.DOC_DIRCLIE AS DIRCLIENTE, DOCUMENTOS.MARCA AS MARCA, DOCUMENTOS.TOTALCOSTO, DOCUMENTOS.TOTALPRECIO, DOCUMENTOS.TOTALTARJETA, CONCAT(DOCUMENTOS.HORA,':',DOCUMENTOS.MINUTO) AS HORAMINUTO, DOCUMENTOS.CONCRE, DOCUMENTOS.STATUS AS ST, DOCUMENTOS.ID, DOCUMENTOS.CODCLIENTE,
                                            DOCUMENTOS.CODEMBARQUE AS DOCREF, CODCAJA
                                            FROM DOCUMENTOS LEFT OUTER JOIN TIPODOCUMENTOS ON DOCUMENTOS.CODDOC = TIPODOCUMENTOS.CODDOC AND DOCUMENTOS.EMPNIT = TIPODOCUMENTOS.EMPNIT
                                            WHERE (DOCUMENTOS.ANIO = @ANIO) AND (DOCUMENTOS.MES = @MES) AND (TIPODOCUMENTOS.TIPODOC = @TIPODOC) AND (DOCUMENTOS.EMPNIT = @EMPNIT)"
            Case Else
                sql = "SELECT DOCUMENTOS.EMPNIT, DOCUMENTOS.CODDOC, DOCUMENTOS.CORRELATIVO, DOCUMENTOS.FECHA, DOCUMENTOS.DOC_NIT AS NIT, DOCUMENTOS.DOC_NOMCLIE AS NOMCLIENTE, 
                                            DOCUMENTOS.DOC_DIRCLIE AS DIRCLIENTE, DOCUMENTOS.MARCA AS MARCA, DOCUMENTOS.TOTALCOSTO, DOCUMENTOS.TOTALPRECIO, DOCUMENTOS.TOTALTARJETA, CONCAT(DOCUMENTOS.HORA,':',DOCUMENTOS.MINUTO) AS HORAMINUTO, DOCUMENTOS.CONCRE, DOCUMENTOS.STATUS AS ST, DOCUMENTOS.ID, DOCUMENTOS.CODCLIENTE,
                                            CONCAT(DOCUMENTOS.SERIEFAC,'-',DOCUMENTOS.NOFAC) AS DOCREF, CODCAJA
                                            FROM DOCUMENTOS LEFT OUTER JOIN TIPODOCUMENTOS ON DOCUMENTOS.CODDOC = TIPODOCUMENTOS.CODDOC AND DOCUMENTOS.EMPNIT = TIPODOCUMENTOS.EMPNIT
                                            WHERE (DOCUMENTOS.ANIO = @ANIO) AND (DOCUMENTOS.MES = @MES) AND (TIPODOCUMENTOS.TIPODOC = @TIPODOC) AND (DOCUMENTOS.EMPNIT = @EMPNIT)"
        End Select

        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand(sql, cn)
                cmd.Parameters.AddWithValue("@EMPNIT", GlobalEmpNit)
                If tipodoc <> "ORT" Then
                    cmd.Parameters.AddWithValue("@TIPODOC", Me.cmbTipoDocumento.SelectedValue.ToString)
                End If
                cmd.Parameters.AddWithValue("@ANIO", CType(Me.cmbAnioDocumento.Text, Integer))
                cmd.Parameters.AddWithValue("@MES", CType(Me.cmbMesDocumento.SelectedValue, Integer))
                Dim da As New SqlDataAdapter
                da.SelectCommand = cmd
                da.Fill(tbl)

            Catch ex As Exception

                tbl = Nothing
            End Try
        End Using

        Return tbl

    End Function

    Private Function tblDocumentosExport(ByVal tipodoc As String) As DataTable
        Dim tbl As New DataTable

        Dim sql As String

        Select Case tipodoc
            Case "TIN"
                sql = "SELECT EMPRESAS.EMPNOMBRE AS ORIGEN, DOCUMENTOS.FECHA, DOCUMENTOS.HORA, DOCUMENTOS.MINUTO, DOCUMENTOS.CODDOC, DOCUMENTOS.CORRELATIVO, DOCUMENTOS.CODEMBARQUE AS NITDESTINO, 
                         DOCUMENTOS.DIRENTREGA AS DESTINO, DOCUMENTOS.TOTALCOSTO, DOCUMENTOS.TOTALPRECIO, DOCUMENTOS.OBS, DOCUMENTOS.USUARIO
                FROM    DOCUMENTOS LEFT OUTER JOIN
                         EMPRESAS ON DOCUMENTOS.EMPNIT = EMPRESAS.EMPNIT LEFT OUTER JOIN
                         TIPODOCUMENTOS ON DOCUMENTOS.EMPNIT = TIPODOCUMENTOS.EMPNIT AND DOCUMENTOS.CODDOC = TIPODOCUMENTOS.CODDOC
                WHERE  (DOCUMENTOS.EMPNIT = @EMPNIT) AND (DOCUMENTOS.ANIO = @ANIO) AND (DOCUMENTOS.MES = @MES) AND (TIPODOCUMENTOS.TIPODOC = @TIPODOC)"
            Case "TSL"
                sql = "SELECT EMPRESAS.EMPNOMBRE AS ORIGEN, DOCUMENTOS.FECHA, DOCUMENTOS.HORA, DOCUMENTOS.MINUTO, DOCUMENTOS.CODDOC, DOCUMENTOS.CORRELATIVO, DOCUMENTOS.CODEMBARQUE AS NITDESTINO, 
                         DOCUMENTOS.DIRENTREGA AS DESTINO, DOCUMENTOS.TOTALCOSTO, DOCUMENTOS.TOTALPRECIO, DOCUMENTOS.OBS, DOCUMENTOS.USUARIO
                FROM    DOCUMENTOS LEFT OUTER JOIN
                         EMPRESAS ON DOCUMENTOS.EMPNIT = EMPRESAS.EMPNIT LEFT OUTER JOIN
                         TIPODOCUMENTOS ON DOCUMENTOS.EMPNIT = TIPODOCUMENTOS.EMPNIT AND DOCUMENTOS.CODDOC = TIPODOCUMENTOS.CODDOC
                WHERE  (DOCUMENTOS.EMPNIT = @EMPNIT) AND (DOCUMENTOS.ANIO = @ANIO) AND (DOCUMENTOS.MES = @MES) AND (TIPODOCUMENTOS.TIPODOC = @TIPODOC)"
            Case "TES"
                sql = "SELECT EMPRESAS.EMPNOMBRE AS ORIGEN, DOCUMENTOS.FECHA, DOCUMENTOS.HORA, DOCUMENTOS.MINUTO, DOCUMENTOS.CODDOC, DOCUMENTOS.CORRELATIVO, DOCUMENTOS.CODEMBARQUE AS NITDESTINO, 
                         DOCUMENTOS.DIRENTREGA AS DESTINO, DOCUMENTOS.TOTALCOSTO, DOCUMENTOS.TOTALPRECIO, DOCUMENTOS.OBS, DOCUMENTOS.USUARIO
                FROM    DOCUMENTOS LEFT OUTER JOIN
                         EMPRESAS ON DOCUMENTOS.EMPNIT = EMPRESAS.EMPNIT LEFT OUTER JOIN
                         TIPODOCUMENTOS ON DOCUMENTOS.EMPNIT = TIPODOCUMENTOS.EMPNIT AND DOCUMENTOS.CODDOC = TIPODOCUMENTOS.CODDOC
                WHERE  (DOCUMENTOS.EMPNIT = @EMPNIT) AND (DOCUMENTOS.ANIO = @ANIO) AND (DOCUMENTOS.MES = @MES) AND (TIPODOCUMENTOS.TIPODOC = @TIPODOC)"
            Case "TSS"
                sql = "SELECT EMPRESAS.EMPNOMBRE AS ORIGEN, DOCUMENTOS.FECHA, DOCUMENTOS.HORA, DOCUMENTOS.MINUTO, DOCUMENTOS.CODDOC, DOCUMENTOS.CORRELATIVO, DOCUMENTOS.CODEMBARQUE AS NITDESTINO, 
                         DOCUMENTOS.DIRENTREGA AS DESTINO, DOCUMENTOS.TOTALCOSTO, DOCUMENTOS.TOTALPRECIO, DOCUMENTOS.OBS, DOCUMENTOS.USUARIO
                FROM    DOCUMENTOS LEFT OUTER JOIN
                         EMPRESAS ON DOCUMENTOS.EMPNIT = EMPRESAS.EMPNIT LEFT OUTER JOIN
                         TIPODOCUMENTOS ON DOCUMENTOS.EMPNIT = TIPODOCUMENTOS.EMPNIT AND DOCUMENTOS.CODDOC = TIPODOCUMENTOS.CODDOC
                WHERE  (DOCUMENTOS.EMPNIT = @EMPNIT) AND (DOCUMENTOS.ANIO = @ANIO) AND (DOCUMENTOS.MES = @MES) AND (TIPODOCUMENTOS.TIPODOC = @TIPODOC)"
            Case "COR"
                sql = "SELECT EMPNIT, 'CORTE' AS CODDOC,CORRELATIVO, FECHA, HORA, MINUTO, USUARIO, TOTALCOSTO, TOTALVENTA, TOTALREPORTADO AS EFECTIVOREPORTADO, TOTALTARJETA, REPORTADOTARJETA, ISNULL(TOTALGASTOS,0) AS TOTALGASTOS, ISNULL(FALTANTE,0) AS FALTANTE, ISNULL(SOBRANTE,0) AS SOBRANTE, OBS
                        FROM CORTES
                        WHERE (ANIO = @ANIO) AND (MES = @MES) AND (EMPNIT = @EMPNIT) AND ('COR' = @TIPODOC)"

            Case "ORT"
                sql = "SELECT DOCUMENTOS_ORDENTRABAJO.EMPNIT, DOCUMENTOS_ORDENTRABAJO.CODDOC, DOCUMENTOS_ORDENTRABAJO.CORRELATIVO, DOCUMENTOS_ORDENTRABAJO.FECHA, CLIENTES.NIT, CLIENTES.NOMBRECLIENTE AS NOMCLIENTE, 
                            CLIENTES.DIRCLIENTE, DOCUMENTOS_ORDENTRABAJO.ORDEN AS MARCA, 0 AS TOTALCOSTO, DOCUMENTOS_ORDENTRABAJO.IMPORTE AS TOTALPRECIO, 0 AS TOTALTARJETA,CONCAT(DOCUMENTOS_ORDENTRABAJO.HORA,':',DOCUMENTOS_ORDENTRABAJO.MINUTO) AS HORAMINUTO, 
                            'CON' AS CONCRE, DOCUMENTOS_ORDENTRABAJO.ST, DOCUMENTOS_ORDENTRABAJO.ID, DOCUMENTOS_ORDENTRABAJO.CODCLIENTE,'SN' AS DOCREF
                            FROM DOCUMENTOS_ORDENTRABAJO LEFT OUTER JOIN
                            CLIENTES ON DOCUMENTOS_ORDENTRABAJO.EMPNIT = CLIENTES.EMPNIT AND DOCUMENTOS_ORDENTRABAJO.CODCLIENTE = CLIENTES.CODCLIENTE
                            WHERE (DOCUMENTOS_ORDENTRABAJO.EMPNIT = @EMPNIT) AND (DOCUMENTOS_ORDENTRABAJO.ANIO = @ANIO) AND (DOCUMENTOS_ORDENTRABAJO.MES = @MES) ORDER BY DOCUMENTOS_ORDENTRABAJO.ID"

            Case Else
                sql = "SELECT DOCUMENTOS.ID, DOCUMENTOS.CODDOC, DOCUMENTOS.CORRELATIVO, DOCUMENTOS.FECHA, DOCUMENTOS.DOC_NIT AS NIT, DOCUMENTOS.DOC_NOMCLIE AS CLIENTE, DOCUMENTOS.STATUS, 
                         DOCUMENTOS.CONCRE AS CONTADOCREDITO, DOCUMENTOS.VENCIMIENTO, DOCUMENTOS.TOTALPRECIO AS TOTALVENTA, DOCUMENTOS.TOTALTARJETA, 
                         DOCUMENTOS.TOTALPRECIO + ISNULL(DOCUMENTOS.RECARGOTARJETA, 0) AS IMPORTE, DOCUMENTOS.DOC_SALDO AS SALDODOCUMENTO, DOCUMENTOS.DOC_ABONO AS ABONOSDOCUMENTO, 
                         DOCUMENTOS.TOTALEXENTO, DOCUMENTOS.USUARIO, DOCUMENTOS.HORA, DOCUMENTOS.MINUTO, DOCUMENTOS.NOCORTE, DOCUMENTOS.CODEMBARQUE AS EMBARQUE_ENVIADOA
                        FROM DOCUMENTOS LEFT OUTER JOIN
                         TIPODOCUMENTOS ON DOCUMENTOS.EMPNIT = TIPODOCUMENTOS.EMPNIT AND DOCUMENTOS.CODDOC = TIPODOCUMENTOS.CODDOC
                        WHERE (DOCUMENTOS.EMPNIT = @EMPNIT) AND (DOCUMENTOS.ANIO = @ANIO) AND (DOCUMENTOS.MES = @MES) AND (TIPODOCUMENTOS.TIPODOC = @TIPODOC)
                        ORDER BY DOCUMENTOS.FECHA, DOCUMENTOS.CORRELATIVO"
        End Select

        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand(sql, cn)
                cmd.Parameters.AddWithValue("@EMPNIT", GlobalEmpNit)
                If tipodoc <> "ORT" Then
                    cmd.Parameters.AddWithValue("@TIPODOC", Me.cmbTipoDocumento.SelectedValue.ToString)
                End If
                cmd.Parameters.AddWithValue("@ANIO", CType(Me.cmbAnioDocumento.Text, Integer))
                cmd.Parameters.AddWithValue("@MES", CType(Me.cmbMesDocumento.SelectedValue, Integer))
                Dim da As New SqlDataAdapter
                da.SelectCommand = cmd
                da.Fill(tbl)

            Catch ex As Exception

                tbl = Nothing
            End Try
        End Using

        Return tbl

    End Function

    Private Sub CargarListadoCortes(ByVal TipoDoc As String)
        GlobalTipoDoc = TipoDoc
        Me.GridListados.DataSource = Nothing

        Dim tbl As New DataTable()
        tbl.Columns.Add("ID", GetType(Integer))
        tbl.Columns.Add("CODDOC", GetType(String))
        tbl.Columns.Add("CORRELATIVO", GetType(Double))
        tbl.Columns.Add("FECHA", GetType(Date))
        tbl.Columns.Add("TOTALPRECIO", GetType(String))
        tbl.Columns.Add("DOC_NIT", GetType(String))
        tbl.Columns.Add("DOC_NOMCLIE", GetType(String))
        tbl.Columns.Add("DOCUMENTO", GetType(String))
        tbl.Columns.Add("STATUS", GetType(String))
        tbl.Columns.Add("USUARIO", GetType(String))
        tbl.Columns.Add("HORAMINUTO", GetType(String))
        tbl.Columns.Add("MARCA", GetType(String))
        tbl.Columns.Add("CONCRE", GetType(String))


        Call AbrirConexionSql()
        Dim cmd As New SqlCommand("CARGAR_LISTADO_CORTES", cn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@EMPNIT", GlobalEmpNit)
        cmd.Parameters.AddWithValue("@ANIO", Integer.Parse(Me.cmbAnioDocumento.Text))
        cmd.Parameters.AddWithValue("@MES", Integer.Parse(Me.cmbMesDocumento.SelectedValue))
        Dim dr As SqlDataReader
        dr = cmd.ExecuteReader
        Do While dr.Read
            tbl.Rows.Add(New Object() {
                         Integer.Parse(dr(0)),'ID
                        "CORTE NO. ",'CODDOC
                         Double.Parse(dr(1)),'CORRELATIVO
                         Date.Parse(dr(2)),'FECHA
                         FormatCurrency(dr(3)).ToString,'TOTALPRECIO
                         "SN",'DOC_NIT
                         "SN",'DOC_NOMCLIE
                         "CORTE NO. " & " - " & dr(1).ToString,'DOCUMENTO
                         "I",'STATUS
                         dr(4).ToString,'USUARIO
                         dr(5).ToString & ":" & dr(6).ToString & " horas",'hora en que ingresó 
                         0,
                         0
                         })
        Loop
        dr.Close()
        cmd.Dispose()
        cn.Close()

        Me.GridListados.DataSource = tbl

    End Sub

    Private Sub CargarListadoOrdenesTrabajo()

        Me.GridListados.DataSource = Nothing

        Dim tbl As New DSDOCUMENTOS.tblDocumentosDataTable


        Call AbrirConexionSql()
        Dim sql As String = "SELECT DOCUMENTOS_ORDENTRABAJO.EMPNIT, DOCUMENTOS_ORDENTRABAJO.CODDOC, DOCUMENTOS_ORDENTRABAJO.CORRELATIVO, DOCUMENTOS_ORDENTRABAJO.FECHA, CLIENTES.NIT, CLIENTES.NOMBRECLIENTE AS NOMCLIENTE, 
                            CLIENTES.DIRCLIENTE, DOCUMENTOS_ORDENTRABAJO.ORDEN AS MARCA, 0 AS TOTALCOSTO, DOCUMENTOS_ORDENTRABAJO.IMPORTE AS TOTALPRECIO, 0 AS TOTALTARJETA,CONCAT(DOCUMENTOS_ORDENTRABAJO.HORA,':',DOCUMENTOS_ORDENTRABAJO.MINUTO) AS HORAMINUTO, 
                            'CON' AS CONCRE, DOCUMENTOS_ORDENTRABAJO.ST, DOCUMENTOS_ORDENTRABAJO.ID, DOCUMENTOS_ORDENTRABAJO.CODCLIENTE
                            FROM DOCUMENTOS_ORDENTRABAJO LEFT OUTER JOIN
                            CLIENTES ON DOCUMENTOS_ORDENTRABAJO.EMPNIT = CLIENTES.EMPNIT AND DOCUMENTOS_ORDENTRABAJO.CODCLIENTE = CLIENTES.CODCLIENTE
                            WHERE (DOCUMENTOS_ORDENTRABAJO.EMPNIT = @EMPNIT) AND (DOCUMENTOS_ORDENTRABAJO.ANIO = @ANIO) AND (DOCUMENTOS_ORDENTRABAJO.MES = @MES) ORDER BY DOCUMENTOS_ORDENTRABAJO.ID"

        Dim cmd As New SqlCommand(sql, cn)

        cmd.Parameters.AddWithValue("@EMPNIT", GlobalEmpNit)
        cmd.Parameters.AddWithValue("@ANIO", CType(Me.cmbAnioDocumento.Text, Integer))
        cmd.Parameters.AddWithValue("@MES", CType(Me.cmbMesDocumento.SelectedValue, Integer))
        Dim da As New SqlDataAdapter
        da.SelectCommand = cmd
        da.Fill(tbl)

        cmd.Dispose()
        cn.Close()

        Me.GridListados.DataSource = tbl


    End Sub

    Private Sub CargarListadoDocumento(ByVal TipoDoc As String)
        GlobalTipoDoc = TipoDoc
        Me.GridListados.DataSource = Nothing

        If TipoDoc = "COT" Then
            Me.BarButRadMenListadosEliminar.Enabled = True
        Else
            Me.BarButRadMenListadosEliminar.Enabled = False
        End If

        Dim tbl As New DataTable()
        tbl.Columns.Add("ID", GetType(Integer))
        tbl.Columns.Add("CODDOC", GetType(String))
        tbl.Columns.Add("CORRELATIVO", GetType(Double))
        tbl.Columns.Add("FECHA", GetType(Date))
        tbl.Columns.Add("TOTALPRECIO", GetType(String))
        tbl.Columns.Add("DOC_NIT", GetType(String))
        tbl.Columns.Add("DOC_NOMCLIE", GetType(String))
        tbl.Columns.Add("DOCUMENTO", GetType(String))
        tbl.Columns.Add("STATUS", GetType(String))
        tbl.Columns.Add("USUARIO", GetType(String))
        tbl.Columns.Add("HORAMINUTO", GetType(String))
        tbl.Columns.Add("MARCA", GetType(String))
        tbl.Columns.Add("CONCRE", GetType(String))


        Call AbrirConexionSql()
        Dim sql As String = "SELECT DOCUMENTOS.ID, DOCUMENTOS.CODDOC, DOCUMENTOS.CORRELATIVO, DOCUMENTOS.FECHA, (DOCUMENTOS.TOTALPRECIO + ISNULL(DOCUMENTOS.RECARGOTARJETA,0)) AS TOTALPRECIO, DOCUMENTOS.DOC_NIT, DOCUMENTOS.DOC_NOMCLIE, DOCUMENTOS.STATUS, DOCUMENTOS.USUARIO,DOCUMENTOS.HORA, DOCUMENTOS.MINUTO,DOCUMENTOS.MARCA, DOCUMENTOS.CONCRE
                                FROM DOCUMENTOS LEFT OUTER JOIN TIPODOCUMENTOS ON DOCUMENTOS.EMPNIT = TIPODOCUMENTOS.EMPNIT AND DOCUMENTOS.CODDOC = TIPODOCUMENTOS.CODDOC
                                WHERE (DOCUMENTOS.EMPNIT = @EMPNIT) AND (DOCUMENTOS.ANIO = @ANIO) AND (DOCUMENTOS.MES = @MES) AND (TIPODOCUMENTOS.TIPODOC = @TIPODOC)
                                ORDER BY DOCUMENTOS.fecha, DOCUMENTOS.CORRELATIVO"
        Dim cmd As New SqlCommand(sql, cn)
        'cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@EMPNIT", GlobalEmpNit)
        cmd.Parameters.AddWithValue("@ANIO", Integer.Parse(Me.cmbAnioDocumento.Text))
        cmd.Parameters.AddWithValue("@MES", Integer.Parse(Me.cmbMesDocumento.SelectedValue))
        cmd.Parameters.AddWithValue("@TIPODOC", TipoDoc)
        Dim dr As SqlDataReader
        dr = cmd.ExecuteReader
        Do While dr.Read
            tbl.Rows.Add(New Object() {
                         Integer.Parse(dr(0)),'ID
                         dr(1).ToString,'CODDOC
                         Double.Parse(dr(2)),'CORRELATIVO
                         Date.Parse(dr(3)),'FECHA
                         FormatCurrency(dr(4)).ToString,'TOTALPRECIO
                         dr(5).ToString,'DOC_NIT
                         dr(6).ToString,'DOC_NOMCLIE
                         dr(1).ToString & " - " & dr(2).ToString,'DOCUMENTO
                         dr(7).ToString,'STATUS
                         dr(8).ToString,
                         dr(9).ToString & ":" & dr(10).ToString & " horas",'hora en que ingresó 
                         dr(11).ToString, 'marca
                         dr(12).ToString 'CON CRE
                         })
        Loop
        dr.Close()
        cmd.Dispose()
        cn.Close()

        Me.GridListados.DataSource = tbl


    End Sub


#End Region



#Region " ** RADIAL MENU ** "

    '***********************************************
    '*********** CAMBIAR FECHA *********************
    Private Async Sub BarButtonItemCambiarFecha_ItemClick(sender As Object, e As XtraBars.ItemClickEventArgs) Handles BarButtonItemCambiarFecha.ItemClick

        If SelectedUUDI.Length > 5 Then 'si tiene más de 5 caracteres, es porque ya tiene certificacion

            Call Aviso("AVISO", "Este documento ya fue Certificado", Me.ParentForm)
            Exit Sub
        End If


        If Confirmacion("¿Está seguro desea Cambiar la Fecha de este Documento?", Me.ParentForm) = True Then
            If FlyoutDialog.Show(Me.ParentForm, New ViewClave(Form1.txtConfigClaveVerificaExistencia.Text)) = DialogResult.OK Then
                'continua con el proceso
            Else
                Exit Sub
            End If

        Else
            Exit Sub
        End If

        If FlyoutDialog.Show(Me.ParentForm, New viewCambiarFecha(SelectedCoddoc, SelectedCorrelativo, SelectedFecha)) = DialogResult.OK Then


            Call CargarGrid()
        End If


    End Sub


    '**** BOTON COPIAR DOCUMENTO ****
    Private Sub btnMenuCopiarDocumento_ItemClick(sender As Object, e As XtraBars.ItemClickEventArgs) Handles btnMenuCopiarDocumento.ItemClick

        MsgBox("Esta función fué movida a la venta de Facturación")
        Exit Sub

        If Confirmacion("¿Está seguro que desea Clonar este documento? Debe saber lo que hace para usar esta opción", Me.ParentForm) = True Then


            'CARGA EL CORRELATIVO
            SelectedForm = "VENTAS"
            'Call CargarCorrelativoVentas()
            SelectedForm = "LISTADOS"



            'CLONA EL DOCUMENTO Y LO CARGA EN TEMP_VENTAS
            Dim objDoc As New ClassDocumentos
            Dim correlativo As Double = objDoc.get_correlativo_documento(GlobalCoddoc)
            objDoc.clone_document(GlobalCoddoc, correlativo, SelectedCoddoc, SelectedCorrelativo)


            'SE VA PARA VENTAS
            Call NAVEGAR("VENTAS")



            'RECARGA EL GRID TEMP VENTAS
            'Call CargarGridTempVentas()
            'recarga el total del documento
            'Call CargarTotalVenta(Form1.cmbVentasCoddoc.SelectedValue.ToString, Double.Parse(Form1.txtVentasCorrelativo.Text))

            'ASIGNA EL CODEMBARQUE A LA NUEVA FACTURA


        End If


    End Sub


    '***************************************
    '** BOTON IMPRIMIR *********************
    '***************************************
    Private Sub BarButRadMenListadosImprimir_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButRadMenListadosImprimir.ItemClick
        Dim ObjReports As New ClassReports

        Select Case GlobalTipoDoc
            Case "DPE"
                Dim objBanco As New classBancos
                objBanco.rptBoletaMovimiento(SelectedCode)

            Case "DPS"
                Dim objBanco As New classBancos
                objBanco.rptBoletaMovimiento(SelectedCode)

            Case "FAC"
                If AbrirReporte_Ticket(SelectedFecha, SelectedCoddoc, SelectedCorrelativo, 2) = True Then
                Else
                    MsgBox("No se pudo cargar el documento. Error :" & GlobalDesError)
                End If
            Case "DEV"
                If rptDevolucionVenta(SelectedCoddoc, SelectedCorrelativo) = True Then
                Else
                    MsgBox("No se pudo cargar el formato. Error: " & GlobalDesError)
                End If
            Case "COT"
                Call AbrirReporte_Cotizacion(SelectedFecha, SelectedCoddoc, SelectedCorrelativo, 2)
            Case "COM"
                Call AbrirReporteCompra(SelectedFecha, SelectedCoddoc, SelectedCorrelativo, "COMPRAS")
            Case "OCM"
                Call AbrirReporteCompra(SelectedFecha, SelectedCoddoc, SelectedCorrelativo, "ORDENCOMPRA")
            Case "ENV"
                If rptEnviosTicket(SelectedFecha, SelectedCoddoc, SelectedCorrelativo, 2) = True Then
                Else
                    MsgBox("No se pudo cargar el documento. Error :" & GlobalDesError)
                End If
            Case "COR"
                Try
                    Call AbrirReporteCuadre(SelectedFecha, SelectedCorrelativo)
                Catch ex As Exception
                    MsgBox(ex.ToString)
                End Try

                Call Report_DocumentosCorte(GlobalEmpNit, SelectedCorrelativo)
                Call Report_ProductosCorte(GlobalEmpNit, SelectedCorrelativo)

            Case "GAS"
                Call AbrirReporte_ValeGasto(SelectedFecha, SelectedCorrelativo)
            Case "ENT"
                Call AbrirReporte_MovInv(SelectedFecha, SelectedCoddoc, SelectedCorrelativo)
            Case "SAL"
                Call AbrirReporte_MovInv(SelectedFecha, SelectedCoddoc, SelectedCorrelativo)

            Case "TIN"
                Call AbrirReporte_MovInv(SelectedFecha, SelectedCoddoc, SelectedCorrelativo)
            Case "TSL"
                Call AbrirReporte_MovInv(SelectedFecha, SelectedCoddoc, SelectedCorrelativo)

            Case "TES"
                Call AbrirReporte_MovInv(SelectedFecha, SelectedCoddoc, SelectedCorrelativo)
            Case "TSS"
                Call AbrirReporte_MovInv(SelectedFecha, SelectedCoddoc, SelectedCorrelativo)

            Case "INF"
                Dim oInvF As New classInvFisico(GlobalEmpNit, CType(Me.cmbAnioDocumento.SelectedValue, Integer), CType(Me.cmbMesDocumento.SelectedValue, Integer))
                oInvF.rptInvFisico(SelectedCoddoc, SelectedCorrelativo)

            Case "RCC"
                ObjReports.rptReciboCliente(GlobalEmpNit, SelectedFecha, SelectedCoddoc, SelectedCorrelativo)

            Case "RCP"
                ObjReports.rptReciboProveedor(GlobalEmpNit, SelectedCoddoc, SelectedCorrelativo)

            Case "ORT"
                Dim objOrtrab As New classOrdenTrabajo(GlobalEmpNit)
                objOrtrab.rptOrdenTrabajo(SelectedCoddoc, SelectedCorrelativo)
            Case "ORP"
                'Dim objOrtrab As New classOrdenTrabajo(GlobalEmpNit)
                'objOrtrab.rptOrdenTrabajo(SelectedCoddoc, SelectedCorrelativo)
                MsgBox("DOCUMENTO EN PROCESO")
        End Select

    End Sub


    '***************************************
    '** BOTON EXPORTAR ***********************
    '***************************************
    Private Sub BatButRadMenExportar_ItemClick(sender As Object, e As XtraBars.ItemClickEventArgs) Handles BatButRadMenExportar.ItemClick
        If Confirmacion("¿Está seguro que desea Exportar este documento?", Me.ParentForm) = True Then

            Dim sql As String = ""
            Select Case GlobalTipoDoc

                Case "INF"
                    sql = "SELECT DOCUMENTOS.CODDOC, DOCUMENTOS.CORRELATIVO, DOCUMENTOS.FECHA, EMPLEADOS.NOMEMPLEADO AS EMPLEADO, DOCPRODUCTOS.CODPROD AS CODIGO, DOCPRODUCTOS.DESPROD AS PRODUCTO, 
                         (DOCPRODUCTOS.TOTALBONIF + (DOCPRODUCTOS.TOTALUNIDADES *-1)) AS SISTEMA, DOCPRODUCTOS.TOTALUNIDADES AS AJUSTE, DOCPRODUCTOS.TOTALCOSTO AS COSTOAJUSTE, DOCPRODUCTOS.TOTALBONIF AS CONTEO, DOCPRODUCTOS.TOTALPRECIO AS COSTOCONT, 
                         DOCPRODUCTOS.OBS AS OBSERVACIONES
                        FROM DOCUMENTOS LEFT OUTER JOIN
                         EMPLEADOS ON DOCUMENTOS.CODVEN = EMPLEADOS.CODTIPOEMPLEADO AND DOCUMENTOS.EMPNIT = EMPLEADOS.EMPNIT LEFT OUTER JOIN
                         DOCPRODUCTOS ON DOCUMENTOS.MES = DOCPRODUCTOS.MES AND DOCUMENTOS.ANIO = DOCPRODUCTOS.ANIO AND DOCUMENTOS.CORRELATIVO = DOCPRODUCTOS.CORRELATIVO AND 
                         DOCUMENTOS.CODDOC = DOCPRODUCTOS.CODDOC AND DOCUMENTOS.EMPNIT = DOCPRODUCTOS.EMPNIT LEFT OUTER JOIN
                         TIPODOCUMENTOS ON DOCUMENTOS.CODDOC = TIPODOCUMENTOS.CODDOC AND DOCUMENTOS.EMPNIT = TIPODOCUMENTOS.EMPNIT
                        WHERE (DOCUMENTOS.EMPNIT = @E) AND (DOCUMENTOS.CODDOC = @D) AND (DOCUMENTOS.CORRELATIVO = @N) AND (TIPODOCUMENTOS.TIPODOC = 'INF')"
                Case Else
                    MsgBox("Opción no disponible para este documento")
            End Select

            Using cn As New SqlConnection(strSqlConectionString)
                Try
                    Dim tbl As New DataTable

                    If cn.State <> ConnectionState.Open Then
                        cn.Open()
                    End If

                    Dim cmd As New SqlCommand(sql, cn)
                    cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                    cmd.Parameters.AddWithValue("@D", SelectedCoddoc)
                    cmd.Parameters.AddWithValue("@N", SelectedCorrelativo)
                    Dim da As New SqlDataAdapter
                    da.SelectCommand = cmd
                    da.Fill(tbl)

                    Dim archivo As String = Application.StartupPath + "\EXPORTS\" + "Documento-" + SelectedCoddoc + "-" + SelectedCorrelativo.ToString + ".xlsx"
                    Me.GridExports.Refresh()
                    Me.GridExports.DataSource = Nothing
                    Me.GridExports.DataSource = tbl
                    Me.GridExports.ExportToXlsx(archivo)
                    Process.Start(archivo)

                Catch ex As Exception
                    MsgBox("Error al exportar. " & ex.ToString)
                End Try
            End Using
        End If
    End Sub

    '***************************************
    '** BOTON ANULAR ***********************
    '***************************************
    Private Async Sub BarButRadMenListadosAnular_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButRadMenListadosAnular.ItemClick

        'CONFIRMA SI SE ANULARÁ EL DOCUMENTO
        If Confirmacion("¿Está seguro que desea Anular este Documento?", Me.ParentForm) = True Then
            If FlyoutDialog.Show(Me.ParentForm, New ViewClave(Form1.txtConfigClaveVerificaExistencia.Text)) = DialogResult.OK Then
                'continua con el proceso
            Else
                Exit Sub
            End If

        Else
            Exit Sub
        End If

        'variables a usar
        Dim objDoc As New ClassDocumentos()
        Dim aniodoc As Integer = CType(Me.cmbAnioDocumento.Text, Integer)
        Dim mesdoc As Integer = CType(Me.cmbMesDocumento.SelectedValue, Integer)


        Select Case GlobalTipoDoc
            Case "FAC"
                If SelectedStatusDoc = "D" Then
                    MsgBox("Esta factura ya tiene una devolución/nota de crédito, por lo tanto, no se puede anular, elimine la nota de crédito primero")
                    Exit Sub
                End If

                If objDoc.anular_factura(SelectedCoddoc, SelectedCorrelativo, aniodoc, mesdoc, SelectedUUDI, SelectedStatusDoc) = True Then


                    Call CargarGrid()
                End If
                Exit Sub
            Case "COM"
                If objDoc.anular_varios(SelectedCoddoc, SelectedCorrelativo, SelectedStatusDoc) = True Then
                    Call CargarGrid()
                End If
                Exit Sub
            Case "OCM"
                If objDoc.anular_varios(SelectedCoddoc, SelectedCorrelativo, SelectedStatusDoc) = True Then
                    Call CargarGrid()
                End If
                Exit Sub
            Case "ENV"
                If objDoc.anular_varios(SelectedCoddoc, SelectedCorrelativo, SelectedStatusDoc) = True Then
                    Call CargarGrid()
                End If
                Exit Sub
            Case "DEV"
                If objDoc.anular_devolucion(SelectedCoddoc, SelectedCorrelativo, aniodoc, mesdoc, SelectedUUDI, SelectedStatusDoc) = True Then
                    Call CargarGrid()
                End If
                Exit Sub

            Case "COR"
                MsgBox("Este tipo de documento no se puede Anular")

            Case "GAS"
                MsgBox("Esta opción estará disponible muy pronto")

            Case "ENT"
                MsgBox("Esta opción estará disponible muy pronto")

            Case "SAL"
                MsgBox("Esta opción estará disponible muy pronto")

            Case "COT"
                MsgBox("Este tipo de documento no se puede Anular")
            Case "RCC"
                MsgBox("Este tipo de documento no se puede Anular")
            Case "ORT"
                MsgBox("Esta opción No está disponible para este tipo de Documento")
            Case Else
                MsgBox("Este tipo de documento no se puede Anular")
        End Select

        Exit Sub


        Exit Sub
        'CODIGO VIEJO DE ANULACIÓN DE FACTURAS
        Call AbrirConexionSql()
        Dim ST As String
        If SelectedStatusDoc = "A" Then
            ST = "O"
        Else
            ST = "A"
        End If

        Dim cmd As New SqlCommand("UPDATE DOCUMENTOS SET STATUS='" & ST & "' WHERE EMPNIT='" & GlobalEmpNit & "' AND ID=" & SelectedCode, cn)
        cmd.ExecuteNonQuery()
        cmd.Dispose()
        cn.Close()



        Dim ClassDoc As New ClassDocumentos
        If ST = "A" Then
            If ClassDoc.DevolverInvFac(GlobalEmpNit, SelectedCoddoc, SelectedCorrelativo, Integer.Parse(Me.cmbAnioDocumento.Text), Integer.Parse(Me.cmbMesDocumento.SelectedValue)) = False Then
                MsgBox(GlobalDesError)
            End If
        Else
            If ClassDoc.SacarInvFac(GlobalEmpNit, SelectedCoddoc, SelectedCorrelativo, Integer.Parse(Me.cmbAnioDocumento.Text), Integer.Parse(Me.cmbMesDocumento.SelectedValue)) = False Then
                MsgBox(GlobalDesError)
            End If
        End If

        Call CargarGrid()


    End Sub


    '** BOTON MARCAR ***********************
    Private Sub BarButRadMenListadosMarcar_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButRadMenListadosMarcar.ItemClick

        If SelectedMarcado = "SI" Then
            If Confirmacion("¿Está seguro que desea des-marcar este documento?", Me.ParentForm) = True Then
                Call AbrirConexionSql()
                Dim cmd As New SqlCommand("UPDATE DOCUMENTOS SET MARCA='NO', OBSMARCA='' WHERE EMPNIT='" & GlobalEmpNit & "' AND ID=" & SelectedCode, cn)
                cmd.ExecuteNonQuery()
                cmd.Dispose()
                cn.Close()
                'Call CargarListadoDocumento(GlobalTipoDoc)

                Me.GridListados.DataSource = Nothing
                Me.GridListados.DataSource = tblDocumentos(Me.cmbTipoDocumento.SelectedValue.ToString)


            End If
        Else
            If FlyoutDialog.Show(Me.ParentForm, New ViewMarcarDoc(GlobalEmpNit, SelectedCoddoc, SelectedCorrelativo, "NO")) = DialogResult.OK Then

                'Call CargarListadoDocumento(GlobalTipoDoc)

                Me.GridListados.DataSource = Nothing
                Me.GridListados.DataSource = tblDocumentos(Me.cmbTipoDocumento.SelectedValue.ToString)

            End If
        End If

    End Sub

    '** BOTON OBS MARCA ***********************
    Private Sub BarButRadMenListadosObsMarca_ItemClick(sender As Object, e As XtraBars.ItemClickEventArgs) Handles BarButRadMenListadosObsMarca.ItemClick
        If SelectedMarcado = "SI" Then
            FlyoutDialog.Show(Me.ParentForm, New ViewMarcarDoc(GlobalEmpNit, SelectedCoddoc, SelectedCorrelativo, "SI"))

        End If
    End Sub

    '***************************************
    '** BOTON EDITAR ***********************
    '***************************************
    Private Async Sub BarButRadMenListadosEditar_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButRadMenListadosEditar.ItemClick

        SelectedForm = "LISTADOS"

        If Confirmacion("¿Está seguro que desea Editar este Documento?, cualquier cambio que le haga afectará el inventario", Me.ParentForm) = True Then
            If FlyoutDialog.Show(Me.ParentForm, New ViewClave(Form1.txtConfigClaveVerificaExistencia.Text)) = DialogResult.OK Then
                Select Case GlobalTipoDoc
                    Case "FAC"
                        If FlyoutDialog.Show(Me.ParentForm, New viewVentasEditar(SelectedCoddoc, SelectedCorrelativo)) = DialogResult.OK Then
                            Call CargarGrid()
                        Else
                            Call CargarGrid()
                        End If
                    Case "COM"
                        If FlyoutDialog.Show(Me.ParentForm, New viewComprasEditar(SelectedCoddoc, SelectedCorrelativo)) = DialogResult.OK Then
                            Call CargarGrid()
                        Else
                            Call CargarGrid()
                        End If
                    Case "INF"
                        If FlyoutDialog.Show(Me.ParentForm, New view_editar_invfisico(SelectedCoddoc, SelectedCorrelativo)) = DialogResult.OK Then
                            Call CargarGrid()
                        Else
                            Call CargarGrid()
                        End If


                    Case "OCM"
                        MsgBox("Función en construcción, pronto podrás usarla")
                    Case "COR"
                        MsgBox("Función en construcción, pronto podrás usarla")
                    Case "GAS"
                        MsgBox("Función en construcción, pronto podrás usarla")
                    Case "ENT"

                        If FlyoutDialog.Show(Me.ParentForm, New viewEditMovInv("INGINV", SelectedCoddoc, SelectedCorrelativo)) = DialogResult.OK Then
                            Call CargarGrid()
                        Else
                            Call CargarGrid()
                        End If
                    Case "SAL"
                        If FlyoutDialog.Show(Me.ParentForm, New viewEditMovInv("SALINV", SelectedCoddoc, SelectedCorrelativo)) = DialogResult.OK Then
                            Call CargarGrid()
                        Else
                            Call CargarGrid()
                        End If


                    Case Else
                        MsgBox("Función en construcción, pronto podrás usarla")
                End Select

            End If

        End If

    End Sub

    '** BOTON ELIMINAR DOCUMENTO ***********************
    Private Async Sub BarButRadMenListadosEliminar_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButRadMenListadosEliminar.ItemClick
        If Confirmacion("¿Está seguro que desea eliminar este Documento?", Me.ParentForm) = True Then
            If FlyoutDialog.Show(Me.ParentForm, New ViewClave(Form1.txtConfigClaveVerificaExistencia.Text)) = DialogResult.OK Then


                Dim obs As String = InputBox("Escriba el motivo de la eliminación y quién autoriza:", "Escriba el motivo de la eliminación y quién autoriza:")


                Select Case GlobalTipoDoc
                    Case "FAC"
                        If SelectedUUDI.Length > 5 Then
                            MsgBox("No se puede ELIMINAR una factura certificada")
                            Exit Sub
                        End If

                        If SelectedDocConCre = "CRE" Then
                            GoTo ELIMINARFACTURACREDITO
                        Else
                            GoTo ELIMINARDOCUMENTO
                        End If

                    Case "ENV"
                        GoTo ELIMINARDOCUMENTO
                    Case "COM"
                        GoTo ELIMINARDOCUMENTO
                    Case "OCM"
                        GoTo ELIMINARDOCUMENTO
                    Case "ENT"
                        GoTo ELIMINARDOCUMENTO
                    Case "SAL"
                        GoTo ELIMINARDOCUMENTO

                    Case "TIN"
                        GoTo ELIMINARDOCUMENTO
                    Case "TSL"
                        GoTo ELIMINARDOCUMENTO

                    Case "TES"
                        GoTo ELIMINARDOCUMENTO
                    Case "TSS"
                        GoTo ELIMINARDOCUMENTO

                    Case "COR"
                        GoTo ELIMINARCORTE
                    Case "RCC"
                        GoTo ELIMINARRECIBO
                    Case "RCP"
                        GoTo ELIMINARRECIBOPROVEEDOR

                    Case "ORT"
                        GoTo ELIMINARORDENTRABAJO

                    Case "ORP"
                        GoTo ELIMINARDOCUMENTO

                    Case "INF"
                        GoTo ELIMINARDOCUMENTO
                    Case "DEV"
                        GoTo ELIMINARDOCUMENTO
                    Case "DPE"
                        MsgBox("Este documento no puede ser eliminado desde esta sección")
                        Exit Sub
                    Case "DPS"
                        MsgBox("Este documento no puede ser eliminado desde esta sección")
                        Exit Sub
                End Select


ELIMINARDOCUMENTO:
                Call AbrirConexionSql()
                'OBTIENE LOS DATOS DE LA TABLA DOCPRODUCTO PARA REGRESARLOS O SACARLOS DE INVENTARIO
                Dim cmd2 As New SqlCommand("SELECT CODPROD, TOTALUNIDADES, TOTALBONIF
                                    FROM DOCPRODUCTOS
                                    WHERE (EMPNIT = @EMPNIT) AND (CODDOC = @CODDOC) AND (CORRELATIVO = @CORRELATIVO)", cn)

                cmd2.Parameters.AddWithValue("@EMPNIT", GlobalEmpNit)
                cmd2.Parameters.AddWithValue("@CODDOC", SelectedCoddoc)
                cmd2.Parameters.AddWithValue("@CORRELATIVO", SelectedCorrelativo)
                Dim dr As SqlDataReader = cmd2.ExecuteReader
                'con el datareader selecciono si es entrada o salida de inventario para hacer lo contrario por la cantidad de unidades que tenga
                Do While dr.Read
                    Select Case GlobalTipoDoc
                        Case "FAC"
                            Call ObtenerDatosInventario(dr(0).ToString, Integer.Parse(Me.cmbAnioDocumento.Text), Integer.Parse(Me.cmbMesDocumento.SelectedValue))
                            Call EntradaInventario(dr(0).ToString, Integer.Parse(Me.cmbAnioDocumento.Text), Integer.Parse(Me.cmbMesDocumento.SelectedValue), (Integer.Parse(dr(1)) + Integer.Parse(dr(2))))
                        Case "DEV"
                            Call ObtenerDatosInventario(dr(0).ToString, Integer.Parse(Me.cmbAnioDocumento.Text), Integer.Parse(Me.cmbMesDocumento.SelectedValue))
                            Call SalidaInventario(dr(0).ToString, Integer.Parse(Me.cmbAnioDocumento.Text), Integer.Parse(Me.cmbMesDocumento.SelectedValue), (Integer.Parse(dr(1)) + Integer.Parse(dr(2))))
                        Case "ENV"
                            Call ObtenerDatosInventario(dr(0).ToString, Integer.Parse(Me.cmbAnioDocumento.Text), Integer.Parse(Me.cmbMesDocumento.SelectedValue))
                            Call EntradaInventario(dr(0).ToString, Integer.Parse(Me.cmbAnioDocumento.Text), Integer.Parse(Me.cmbMesDocumento.SelectedValue), (Integer.Parse(dr(1)) + Integer.Parse(dr(2))))
                        Case "COM"
                            Call ObtenerDatosInventario(dr(0).ToString, Integer.Parse(Me.cmbAnioDocumento.Text), Integer.Parse(Me.cmbMesDocumento.SelectedValue))
                            Call SalidaInventario(dr(0).ToString, Integer.Parse(Me.cmbAnioDocumento.Text), Integer.Parse(Me.cmbMesDocumento.SelectedValue), (Integer.Parse(dr(1)) + Integer.Parse(dr(2))))
                        Case "OCM"
                            'NO SE DESCUENTA STOCK PORQUE NO ES NECESARIO
                        Case "ENT"
                            Call ObtenerDatosInventario(dr(0).ToString, Integer.Parse(Me.cmbAnioDocumento.Text), Integer.Parse(Me.cmbMesDocumento.SelectedValue))
                            Call SalidaInventario(dr(0).ToString, Integer.Parse(Me.cmbAnioDocumento.Text), Integer.Parse(Me.cmbMesDocumento.SelectedValue), (Integer.Parse(dr(1)) + Integer.Parse(dr(2))))
                        Case "SAL"
                            Call ObtenerDatosInventario(dr(0).ToString, Integer.Parse(Me.cmbAnioDocumento.Text), Integer.Parse(Me.cmbMesDocumento.SelectedValue))
                            Call EntradaInventario(dr(0).ToString, Integer.Parse(Me.cmbAnioDocumento.Text), Integer.Parse(Me.cmbMesDocumento.SelectedValue), (Integer.Parse(dr(1)) + Integer.Parse(dr(2))))
                        Case "TIN"
                            Call ObtenerDatosInventario(dr(0).ToString, Integer.Parse(Me.cmbAnioDocumento.Text), Integer.Parse(Me.cmbMesDocumento.SelectedValue))
                            Call SalidaInventario(dr(0).ToString, Integer.Parse(Me.cmbAnioDocumento.Text), Integer.Parse(Me.cmbMesDocumento.SelectedValue), (Integer.Parse(dr(1)) + Integer.Parse(dr(2))))
                        Case "TSL"
                            Call ObtenerDatosInventario(dr(0).ToString, Integer.Parse(Me.cmbAnioDocumento.Text), Integer.Parse(Me.cmbMesDocumento.SelectedValue))
                            Call EntradaInventario(dr(0).ToString, Integer.Parse(Me.cmbAnioDocumento.Text), Integer.Parse(Me.cmbMesDocumento.SelectedValue), (Integer.Parse(dr(1)) + Integer.Parse(dr(2))))
                        Case "TES"
                            Call ObtenerDatosInventario(dr(0).ToString, Integer.Parse(Me.cmbAnioDocumento.Text), Integer.Parse(Me.cmbMesDocumento.SelectedValue))
                            Call SalidaInventario(dr(0).ToString, Integer.Parse(Me.cmbAnioDocumento.Text), Integer.Parse(Me.cmbMesDocumento.SelectedValue), (Integer.Parse(dr(1)) + Integer.Parse(dr(2))))
                        Case "TSS"
                            Call ObtenerDatosInventario(dr(0).ToString, Integer.Parse(Me.cmbAnioDocumento.Text), Integer.Parse(Me.cmbMesDocumento.SelectedValue))
                            Call EntradaInventario(dr(0).ToString, Integer.Parse(Me.cmbAnioDocumento.Text), Integer.Parse(Me.cmbMesDocumento.SelectedValue), (Integer.Parse(dr(1)) + Integer.Parse(dr(2))))
                        Case "ORP"
                            Dim unidadestot As Integer = Integer.Parse(dr(1))
                            If unidadestot > 0 Then
                                Call SalidaInventario(dr(0).ToString, Integer.Parse(Me.cmbAnioDocumento.Text), Integer.Parse(Me.cmbMesDocumento.SelectedValue), unidadestot)
                            Else
                                unidadestot = unidadestot * -1
                                Call EntradaInventario(dr(0).ToString, Integer.Parse(Me.cmbAnioDocumento.Text), Integer.Parse(Me.cmbMesDocumento.SelectedValue), unidadestot)
                            End If

                        Case "INF"
                            Call ObtenerDatosInventario(dr(0).ToString, Integer.Parse(Me.cmbAnioDocumento.Text), Integer.Parse(Me.cmbMesDocumento.SelectedValue))
                            Dim unidadestot As Integer = Integer.Parse(dr(1))
                            If unidadestot > 0 Then
                                Call SalidaInventario(dr(0).ToString, Integer.Parse(Me.cmbAnioDocumento.Text), Integer.Parse(Me.cmbMesDocumento.SelectedValue), unidadestot)
                            Else
                                unidadestot = unidadestot * -1
                                Call EntradaInventario(dr(0).ToString, Integer.Parse(Me.cmbAnioDocumento.Text), Integer.Parse(Me.cmbMesDocumento.SelectedValue), unidadestot)
                            End If

                    End Select
                Loop
                dr.Close()
                cmd2.Dispose()

                If GlobalTipoDoc = "DEV" Then
                    'SI EL TIPO ES UNA DEVOLUCIÓN DEVUELVO EL STATUS A SU DOCUMENTO ORIGINAL
                    Dim objDev As New classDevoluciones
                    If objDev.setStatusFacturaEliminarDev(SelectedCoddoc, SelectedCorrelativo) = True Then
                    End If
                End If

                'LUEGO, ELIMINO EL REGISTRO DE LA TABLA DE DOCUMENTOS Y DOCPRODUCTOS


                Dim cmd As New SqlCommand("UPDATE DOCUMENTOS SET EMPNIT='ELIMINADO', OBS=@EMPNIT, OBSMARCA=@OBSMARCA, DIRENTREGA=@OBS  
                                            WHERE EMPNIT=@EMPNIT AND CODDOC=@CODDOC AND CORRELATIVO=@CORRELATIVO;
                                        UPDATE DOCPRODUCTOS SET EMPNIT='ELIMINADO', OBS=@EMPNIT  
                                            WHERE EMPNIT=@EMPNIT AND CODDOC=@CODDOC AND CORRELATIVO=@CORRELATIVO;", cn)

                cmd.Parameters.AddWithValue("@EMPNIT", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@CODDOC", SelectedCoddoc)
                cmd.Parameters.AddWithValue("@OBS", obs)
                cmd.Parameters.AddWithValue("@CORRELATIVO", SelectedCorrelativo)
                cmd.Parameters.AddWithValue("@OBSMARCA", "UsuarioE:" + GlobalNomUsuario + "; HoraE:" + getStrHora() + "; FechaE:" + Today.Date.ToShortDateString)

                cmd.ExecuteNonQuery()




                'Call CargarListadoDocumento(GlobalTipoDoc)
                Call CargarGrid()


                Call Form1.EnviarNotificacionesEmail(0, "Ares te Informa: Eliminación de Documento", "El usuario " & GlobalNomUsuario & " Ha eliminado el documento " & SelectedCoddoc & "-" & SelectedCorrelativo)
                Exit Sub

ELIMINARCORTE:
                Call AbrirConexionSql()
                'elimina el registro en la tabla de cortes
                Dim cmdCor As New SqlCommand("DELETE FROM CORTES WHERE CORRELATIVO=" & SelectedCorrelativo & " AND EMPNIT='" & GlobalEmpNit & "'", cn)
                cmdCor.ExecuteNonQuery()
                cmdCor.Dispose()
                'actualiza todas las facturas con el numero de corte asociado
                Dim cmdUpCor As New SqlCommand("UPDATE DOCUMENTOS SET CORTE='NO', NOCORTE=0 WHERE NOCORTE=" & SelectedCorrelativo & " AND EMPNIT='" & GlobalEmpNit & "'", cn)
                cmdUpCor.ExecuteNonQuery()
                cmdUpCor.Dispose()



                'Call CargarListadoDocumento("COR")
                Call CargarGrid()

                Call Form1.EnviarNotificacionesEmail(0, "Ares te Informa: Eliminación de Corte de Caja", "El usuario " & GlobalNomUsuario & " Ha eliminado el documento " & SelectedCoddoc & "-" & SelectedCorrelativo)
                Exit Sub

ELIMINARRECIBO:
                Dim objcxc As New ClassCxc
                objcxc.EliminarRecibo(GlobalEmpNit, SelectedNitCliente, SelectedCoddoc, SelectedCorrelativo, SelectedFecha, SelectedDocImporte)




                Call Form1.EnviarNotificacionesEmail(0, "Ares te Informa: Eliminación de Documento (RECIBO PAGO CLIENTE)", "El usuario " & GlobalNomUsuario & " Ha eliminado el documento " & SelectedCoddoc & "-" & SelectedCorrelativo)
                Call CargarGrid()
                Exit Sub

ELIMINARRECIBOPROVEEDOR:
                Dim objcxp As New classCxp
                objcxp.EliminarRecibo(GlobalEmpNit, SelectedCodcliente, SelectedCoddoc, SelectedCorrelativo, SelectedDocImporte)



                Call Form1.EnviarNotificacionesEmail(0, "Ares te Informa: Eliminación de Documento (RECIBO PAGO A PROVEEDOR)", "El usuario " & GlobalNomUsuario & " Ha eliminado el documento " & SelectedCoddoc & "-" & SelectedCorrelativo)
                Call CargarGrid()
                Exit Sub

ELIMINARORDENTRABAJO:
                Dim objOrt As New classOrdenTrabajo(GlobalEmpNit)
                objOrt.DeleteOrdenTrabajo(SelectedCoddoc, SelectedCorrelativo)



                Call CargarGrid()
                Exit Sub

ELIMINARFACTURACREDITO:
                Call AbrirConexionSql()
                'OBTIENE LOS DATOS DE LA TABLA DOCPRODUCTO PARA REGRESARLOS O SACARLOS DE INVENTARIO
                Dim cmd7 As New SqlCommand("ELIMINAR_DOCUMENTO_EXISTENCIA", cn)
                cmd7.CommandType = CommandType.StoredProcedure
                cmd7.Parameters.AddWithValue("@EMPNIT", GlobalEmpNit)
                cmd7.Parameters.AddWithValue("@CODDOC", SelectedCoddoc)
                cmd7.Parameters.AddWithValue("@CORRELATIVO", SelectedCorrelativo)
                Dim dr7 As SqlDataReader = cmd7.ExecuteReader
                'con el datareader selecciono si es entrada o salida de inventario para hacer lo contrario por la cantidad de unidades que tenga
                Do While dr7.Read
                    Call ObtenerDatosInventario(dr7(0).ToString, Integer.Parse(Me.cmbAnioDocumento.Text), Integer.Parse(Me.cmbMesDocumento.SelectedValue))
                    Call EntradaInventario(dr7(0).ToString, Integer.Parse(Me.cmbAnioDocumento.Text), Integer.Parse(Me.cmbMesDocumento.SelectedValue), (Integer.Parse(dr7(1)) + Integer.Parse(dr7(2))))
                Loop
                dr7.Close()
                cmd7.Dispose()

                'DIMINUYE EL SALDO DEL CLIENTE
                Dim objcxc2 As New ClassCxc
                objcxc2.DisminuirSaldoCliente(GlobalEmpNit, SelectedNitCliente, SelectedDocImporte)

                'LUEGO, ELIMINO EL REGISTRO DE LA TABLA DE DOCUMENTOS Y DOCPRODUCTOS

                Dim cmd8 As New SqlCommand("UPDATE DOCUMENTOS SET EMPNIT='ELIMINADO', OBS=@EMPNIT, OBSMARCA=@OBSMARCA, DIRENTREGA=@OBS  
                                            WHERE EMPNIT=@EMPNIT AND CODDOC=@CODDOC AND CORRELATIVO=@CORRELATIVO;
                                        UPDATE DOCPRODUCTOS SET EMPNIT='ELIMINADO', OBS=@EMPNIT  WHERE EMPNIT=@EMPNIT AND CODDOC=@CODDOC AND CORRELATIVO=@CORRELATIVO;", cn)

                cmd8.Parameters.AddWithValue("@EMPNIT", GlobalEmpNit)
                cmd8.Parameters.AddWithValue("@CODDOC", SelectedCoddoc)
                cmd8.Parameters.AddWithValue("@OBS", obs)
                cmd8.Parameters.AddWithValue("@CORRELATIVO", SelectedCorrelativo)
                cmd8.Parameters.AddWithValue("@OBSMARCA", "UsuarioE:" + GlobalNomUsuario + "; HoraE:" + getStrHora() + "; FechaE:" + Today.Date.ToShortDateString)

                cmd8.ExecuteNonQuery()



                'Call CargarListadoDocumento(GlobalTipoDoc)
                Call CargarGrid()



                Call Form1.EnviarNotificacionesEmail(0, "Ares te Informa: Eliminación de Documento", "El usuario " & GlobalNomUsuario & " Ha eliminado el documento " & SelectedCoddoc & "-" & SelectedCorrelativo)
                Exit Sub

            End If
        End If


    End Sub

    '** BOTON ENVIAR COTIZACION POR EMAIL ***********************
    Private Sub BarButRadMenListadosEmail_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButRadMenListadosEmail.ItemClick

        MsgBox("BLOQUEADO POR GMAIL")

    End Sub

    '** BOTON CAMBIAR CAJA ***********************
    Private Sub batButRadMenCambiarCaja_ItemClick(sender As Object, e As XtraBars.ItemClickEventArgs) Handles batButRadMenCambiarCaja.ItemClick
        'selectedcoddoc
        'selectedcorrelativo
        If FlyoutDialog.Show(Me.ParentForm, New viewDocumentosEditCaja(SelectedCoddoc, SelectedCorrelativo)) = DialogResult.OK Then
            Call CargarGrid()

        End If

    End Sub

    '** BOTON CERTIFICAR *************
    Private Sub btnMenuCertificar_ItemClick(sender As Object, e As XtraBars.ItemClickEventArgs) Handles btnMenuCertificar.ItemClick

        'MsgBox("No disponible de momento.. ")
        'Exit Sub

        If SelectedUUDI.Length > 5 Then 'si tiene más de 5 caracteres, es porque ya tiene certificacion

            Call Aviso("AVISO", "Este documento ya fue Certificado", Me.ParentForm)
            Exit Sub
        End If

        If SelectedDocImporte >= 2500 Then
            Call Aviso("AVISO", "Error al certificar: " + SelectedCoddoc + " " + SelectedCorrelativo.ToString + ". No se puede Certificar una factura mayor a 2,499.99 usando el nit CF - Consumidor Final", Me.ParentForm)
            'Form1.Mensaje("Error al certificar: " + SelectedCoddoc + " " + SelectedCorrelativo.ToString + ". No se puede Certificar una factura mayor a 2,499.99 usando el nit CF - Consumidor Final")
            Exit Sub
        End If

        If Confirmacion("¿Está seguro que desea certificar en la SAT este documento?", Me.ParentForm) = True Then

            Dim TIPOFEL As String = ""
            If Me.switchFELNormal.IsOn = True Then
                TIPOFEL = "FELNORMAL"
            Else
                TIPOFEL = "FELCOSTO"
            End If

            Dim objFel As New classFEL
            Dim fel As New classFEL

            Dim f As String = DateTime.Now.ToShortDateString()


            Select Case Me.cmbTipoDocumento.SelectedValue.ToString

                Case "FAC"
                    MsgBox("Pendiente de Implementar")
                    Exit Sub

                    If SelectedDocConCre = "CON" Then
                        'If fel.facturaIVA_Normal(f, SelectedCoddoc, SelectedCorrelativo, SelectedNitCliente, SelectedNomCliente, "", "CIUDAD", "GUATEMALA", "GUATEMALA") = True Then
                        If fel.facturaIVA_Normal(f, SelectedCoddoc, SelectedCorrelativo, "CF", "CONSUMIDOR FINAL", "", "CIUDAD", "GUATEMALA", "GUATEMALA") = True Then

                            'actualiza los datos FEL del documento
                            GlobalSelectedFEL_UUDI = Strings.Replace(GlobalSelectedFEL_UUDI, " uuid:", "")
                            GlobalSelectedFEL_SERIE = Strings.Replace(GlobalSelectedFEL_SERIE, " serie:", "")
                            GlobalSelectedFEL_NUMERO = Strings.Replace(GlobalSelectedFEL_NUMERO, " numero:", "")

                            GlobalSelectedFEL_FECHA = Strings.Replace(GlobalSelectedFEL_FECHA, Chr(34), "") 'reemplaza las comillas dobles
                            GlobalSelectedFEL_FECHA = Strings.Replace(GlobalSelectedFEL_FECHA, "fecha:", "")

                            'actualiza el documento interno con los datos de FEL
                            If fel.updateDocumentoFEL(GlobalEmpNit, SelectedCoddoc, SelectedCorrelativo, GlobalSelectedFEL_UUDI, GlobalSelectedFEL_SERIE, GlobalSelectedFEL_NUMERO, GlobalSelectedFEL_FECHA, SelectedNitCliente, TIPOFEL) = True Then
                                Call Form1.Mensaje("Serie FEL asignada a la factura del sistema")
                            Else
                                Call Form1.Mensaje("No se logró actualizar el correlativo en el documento local")
                            End If

                            'abre la página con la factura
                            Process.Start(GlobalInfileUrl + GlobalSelectedFEL_UUDI)

                            Call CargarGrid()
                        Else
                            MsgBox("Error al certificar: " + GlobalDesError)

                        End If
                    End If
                    If SelectedDocConCre = "CRE" Then
                        Dim fvence As Date = Date.Now.AddMonths(2)

                        'Dim fel As New classFEL
                        If fel.facturaIVA_Cambiaria(f, SelectedCoddoc, SelectedCorrelativo, SelectedNitCliente, SelectedNomCliente, "", "CIUDAD", "GUATEMALA", "GUATEMALA", fvence, 3) = True Then

                            'actualiza los datos FEL del documento
                            GlobalSelectedFEL_UUDI = Strings.Replace(GlobalSelectedFEL_UUDI, " uuid:", "")
                            GlobalSelectedFEL_SERIE = Strings.Replace(GlobalSelectedFEL_SERIE, " serie:", "")
                            GlobalSelectedFEL_NUMERO = Strings.Replace(GlobalSelectedFEL_NUMERO, " numero:", "")

                            GlobalSelectedFEL_FECHA = Strings.Replace(GlobalSelectedFEL_FECHA, Chr(34), "") 'reemplaza las comillas dobles
                            GlobalSelectedFEL_FECHA = Strings.Replace(GlobalSelectedFEL_FECHA, "fecha:", "")



                            'actualiza el documento interno con los datos de FEL
                            If fel.updateDocumentoFEL(GlobalEmpNit, SelectedCoddoc, SelectedCorrelativo, GlobalSelectedFEL_UUDI, GlobalSelectedFEL_SERIE, GlobalSelectedFEL_NUMERO, GlobalSelectedFEL_FECHA, SelectedNitCliente, TIPOFEL) = True Then
                                Call Form1.Mensaje("Serie FEL asignada a la factura del sistema")
                            Else
                                Call Form1.Mensaje("No se logró actualizar el correlativo en el documento local")
                            End If

                            'abre la página con la factura
                            Process.Start(GlobalInfileUrl + GlobalSelectedFEL_UUDI)
                        Else
                            MsgBox("Error al certificar: " + GlobalDesError)

                        End If
                    End If

                Case "DEV"


                    If fel.notacreditoIVA(f, SelectedCoddoc, SelectedCorrelativo, SelectedNitCliente, SelectedNomCliente, "", "CIUDAD", "GUATEMALA", "GUATEMALA", "DEVOLUCION") = True Then

                        'actualiza los datos FEL del documento
                        GlobalSelectedFEL_UUDI = Strings.Replace(GlobalSelectedFEL_UUDI, " uuid:", "")
                        GlobalSelectedFEL_SERIE = Strings.Replace(GlobalSelectedFEL_SERIE, " serie:", "")
                        GlobalSelectedFEL_NUMERO = Strings.Replace(GlobalSelectedFEL_NUMERO, " numero:", "")

                        GlobalSelectedFEL_FECHA = Strings.Replace(GlobalSelectedFEL_FECHA, Chr(34), "") 'reemplaza las comillas dobles
                        GlobalSelectedFEL_FECHA = Strings.Replace(GlobalSelectedFEL_FECHA, "fecha:", "")

                        'abre la página con la factura
                        Process.Start(GlobalInfileUrl + GlobalSelectedFEL_UUDI)

                        'actualiza el documento interno con los datos de FEL
                        If fel.updateDocumentoFEL(GlobalEmpNit, SelectedCoddoc, SelectedCorrelativo, GlobalSelectedFEL_UUDI, GlobalSelectedFEL_SERIE, GlobalSelectedFEL_NUMERO, GlobalSelectedFEL_FECHA, SelectedNitCliente, TIPOFEL) = True Then
                            Call Form1.Mensaje("Serie FEL asignada a la factura del sistema")
                        Else
                            Call Form1.Mensaje("No se logró actualizar el correlativo en el documento local")
                        End If

                        'abre el reporte imprimible FEL
                        'fel.rptFacturaFEL(docto, correl, GlobalInteger)
                    Else
                        MsgBox("Error al certificar: " + GlobalDesError)
                    End If



                Case Else
                    MsgBox("ESTE DOCUMENTO NO ES ELECTRÓNICO")
            End Select


        End If
    End Sub

    '***** BOTON CAMBIAR CLIENTE ****
    Private Sub BarButtonItemCambiarCliente_ItemClick(sender As Object, e As XtraBars.ItemClickEventArgs) Handles BarButtonItemCambiarCliente.ItemClick

        If SelectedUUDI.Length > 5 Then 'si tiene más de 5 caracteres, es porque ya tiene certificacion

            Call Aviso("AVISO", "Este documento ya fue Certificado", Me.ParentForm)
            Exit Sub
        End If

        If FlyoutDialog.Show(Me.ParentForm, New viewClientesLista(GlobalEmpNit, "LISTADOS")) = DialogResult.OK Then

            If CambiarClienteDocumento(SelectedCode, GlobalSelectedNitCliente, GlobalSelectedNomCliente, GlobalSelectedDirCliente) = True Then
                MsgBox("Cliente cambiado exitosamente !!")
                Call CargarGrid()
            Else
                MsgBox("No se pudo cambiar el cliente del documento. Error: " + GlobalDesError)
            End If
        End If

    End Sub

    Private Function CambiarClienteDocumento(ByVal codclie As Integer, ByVal nitclie As String, ByVal nomclie As String, ByVal dirclie As String) As Boolean

        Dim r As Boolean



        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("UPDATE DOCUMENTOS SET 
                                                CODCLIENTE=@CODCLIE, 
                                                DOC_NIT=@NIT, 
                                                DOC_NOMCLIE=@NOMCLIE, 
                                                DOC_DIRCLIE=@DIRCLIE
                                           WHERE EMPNIT=@E 
                                              AND CODDOC=@D 
                                              AND CORRELATIVO=@N", cn)


                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@D", SelectedCoddoc)
                cmd.Parameters.AddWithValue("@N", SelectedCorrelativo)
                cmd.Parameters.AddWithValue("@CODCLIE", SelectedCode)
                cmd.Parameters.AddWithValue("@NIT", GlobalSelectedNitCliente)
                cmd.Parameters.AddWithValue("@NOMCLIE", GlobalSelectedNomCliente)
                cmd.Parameters.AddWithValue("@DIRCLIE", GlobalSelectedDirCliente)

                Dim i As Integer = cmd.ExecuteNonQuery
                If i > 0 Then
                    r = True
                Else
                    r = False
                End If


            End Using
        Catch ex As Exception
            GlobalDesError = ex.ToString
            r = False
        End Try

        Return r

    End Function




    ' **** CAMBIAR VENDEDOR ******
    Private Sub BarButtonItem_cambiar_vendedor_ItemClick(sender As Object, e As XtraBars.ItemClickEventArgs) Handles BarButtonItem_cambiar_vendedor.ItemClick

        Select Case GlobalTipoDoc
            Case "FAC"
                If FlyoutDialog.Show(Me.ParentForm, New view_cambiar_vendedor(SelectedCoddoc, SelectedCorrelativo)) = DialogResult.OK Then
                    Call CargarGrid()
                End If
            Case "FEF"
                If FlyoutDialog.Show(Me.ParentForm, New view_cambiar_vendedor(SelectedCoddoc, SelectedCorrelativo)) = DialogResult.OK Then
                    Call CargarGrid()
                End If
            Case "FEC"
                If FlyoutDialog.Show(Me.ParentForm, New view_cambiar_vendedor(SelectedCoddoc, SelectedCorrelativo)) = DialogResult.OK Then
                    Call CargarGrid()
                End If
            Case "DEV"
                If FlyoutDialog.Show(Me.ParentForm, New view_cambiar_vendedor(SelectedCoddoc, SelectedCorrelativo)) = DialogResult.OK Then
                    Call CargarGrid()
                End If
            Case "FNC"
                If FlyoutDialog.Show(Me.ParentForm, New view_cambiar_vendedor(SelectedCoddoc, SelectedCorrelativo)) = DialogResult.OK Then
                    Call CargarGrid()
                End If
            Case Else
                MsgBox("No se puede cambiar vendedor a este documento")

        End Select




    End Sub

    ' **** CAMBIAR VENDEDOR ******





#End Region


#Region " ** EVENTOS DE LOS CONTROLES ** "

    Private Sub cmbTipoDocumento_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbTipoDocumento.SelectedIndexChanged
        Try
            GlobalTipoDoc = Me.cmbTipoDocumento.SelectedValue.ToString

            Me.GridListados.DataSource = Nothing
            Me.GridListados.DataSource = tblDocumentos(Me.cmbTipoDocumento.SelectedValue.ToString)

        Catch ex As Exception

        End Try

    End Sub

    Private Sub GridViewListados_focusedRowChanged(sender As Object, e As XtraGrid.Views.Base.focusedRowChangedEventArgs) Handles GridViewListados.focusedRowChanged
        Try

            drw = Nothing
            drw = Me.GridViewListados.GetfocusedDataRow

            Call CargarDatos(drw)

        Catch ex As Exception

        End Try
    End Sub

    Private Sub GridViewListados_DoubleClick(sender As Object, e As EventArgs) Handles GridViewListados.DoubleClick

        Me.RadialMenuListados.ShowPopup(MousePosition)

    End Sub

    Private Sub GridViewListados_KeyDown(sender As Object, e As KeyEventArgs) Handles GridViewListados.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.RadialMenuListados.ShowPopup(MousePosition)
        End If
    End Sub

    Private Sub cmbMesDocumento_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbMesDocumento.SelectedIndexChanged
        Try
            GlobalTipoDoc = Me.cmbTipoDocumento.SelectedValue.ToString

            Me.GridListados.DataSource = Nothing
            Me.GridListados.DataSource = tblDocumentos(Me.cmbTipoDocumento.SelectedValue.ToString)

        Catch ex As Exception

        End Try
    End Sub

    Private Sub cmbAnioDocumento_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbAnioDocumento.SelectedIndexChanged
        Try
            GlobalTipoDoc = Me.cmbTipoDocumento.SelectedValue.ToString

            Me.GridListados.DataSource = Nothing
            Me.GridListados.DataSource = tblDocumentos(Me.cmbTipoDocumento.SelectedValue.ToString)

        Catch ex As Exception

        End Try
    End Sub

    Private Sub btnExportarExcel_Click(sender As Object, e As EventArgs) Handles btnExportarExcel.Click

        Try
            Me.GridExports.Refresh()
            Me.GridExports.DataSource = Nothing
            Me.GridExports.DataSource = tblDocumentosExport(Me.cmbTipoDocumento.SelectedValue.ToString)
            Me.GridExports.ExportToXlsx(Application.StartupPath + "/EXPORTS/" + Me.cmbTipoDocumento.Text.ToString + ".xlsx")
            Me.GridExports.DataSource = Nothing

            Process.Start(Application.StartupPath + "/EXPORTS/" + Me.cmbTipoDocumento.Text.ToString + ".xlsx")

        Catch ex As Exception
            MsgBox("Error al exportar datos. Error: " + ex.ToString)
        End Try

    End Sub

    Private Sub BarButtonItemVerOnline_ItemClick(sender As Object, e As XtraBars.ItemClickEventArgs) Handles BarButtonItemVerOnline.ItemClick
        If SelectedUUDI = "" Then
        Else
            Process.Start(GlobalInfileUrl + SelectedUUDI)
        End If

    End Sub

    Private Sub btnRecargar_Click(sender As Object, e As EventArgs) Handles btnRecargar.Click
        Try
            GlobalTipoDoc = Me.cmbTipoDocumento.SelectedValue.ToString

            Me.GridListados.DataSource = Nothing
            Me.GridListados.DataSource = tblDocumentos(Me.cmbTipoDocumento.SelectedValue.ToString)

        Catch ex As Exception

        End Try
    End Sub








#End Region







End Class

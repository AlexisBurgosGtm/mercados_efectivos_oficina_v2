
Imports System.Data.SqlClient
Imports DevExpress.XtraReports.UI

Public Class classBancos

    Sub New()

        Try
            getTblBancos()
        Catch ex As Exception

        End Try
    End Sub

    Private Function getTblBancos() As Boolean
        Dim r As Boolean

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("CREATE TABLE [dbo].[BANCOS](
	                                        [CODBANCO] [int] IDENTITY(1,1) NOT NULL,
	                                        [DESBANCO] [varchar](150) NULL
                                        ) ON [PRIMARY];
                                        CREATE TABLE [dbo].[DOCUMENTOS_BANCO](
	                                        [ID] [int] IDENTITY(1,1) NOT NULL,
	                                        [EMPNIT] [varchar](50) NULL,
	                                        [ANIO] [smallint] NULL,
	                                        [MES] [smallint] NULL,
	                                        [DIA] [smallint] NULL,
	                                        [FECHA] [date] NULL,
	                                        [CODDOC] [varchar](50) NULL,
	                                        [CORRELATIVO] [numeric](18, 0) NULL,
	                                        [TIPO] [varchar](1) NULL,
	                                        [CODCUENTA] [int] NULL,
	                                        [NODOCUMENTO] [varchar](150) NULL,
	                                        [ENCARGADO] [varchar](250) NULL,
	                                        [DESCRIPCION] [varchar](250) NULL,
	                                        [OBS] [varchar](255) NULL,
	                                        [CODEMBARQUE] [varchar](50) NULL,
                                            [IMPORTE] [float] NULL,
                                            [CATEGORIA] [varchar](250) NULL
                                        ) ON [PRIMARY];
                                        CREATE TABLE [dbo].[CUENTAS](
	                                        [CODCUENTA] [int] IDENTITY(1,1) NOT NULL,
                                            [EMPNIT] [varchar](50) NULL,
	                                        [CODBANCO] [int] NULL,
	                                        [NOCUENTA] [varchar](250) NULL,
                                            [REF_CODDOC] [varchar](50) NULL,
	                                        [REF_CORRELATIVO] [numeric](18, 0) NULL                                           
                                        ) ON [PRIMARY]", cn)
                cmd.ExecuteNonQuery()
                r = True

            End Using
        Catch ex As Exception
            r = False
        End Try


        Return r
    End Function


    Public Function getTblNomBancos() As DataTable
        Dim tbl As New DataTable

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("SELECT CODBANCO, DESBANCO FROM BANCOS", cn)

                Dim da As New SqlDataAdapter
                da.SelectCommand = cmd
                da.Fill(tbl)

            End Using
        Catch ex As Exception
            tbl = Nothing
        End Try

        Return tbl
    End Function



#Region " ** CUENTAS ** "

    Public Function verify_nocuenta_movimientos(ByVal codcuenta As String) As Boolean


        Dim r As Boolean
        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("SELECT TOP 1 ID FROM DOCUMENTOS_BANCO WHERE EMPNIT=@E AND CODCUENTA=@CODCUENTA", cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@CODCUENTA", codcuenta)

                Dim dr As SqlDataReader = cmd.ExecuteReader
                dr.Read()
                If dr.HasRows Then
                    r = True
                Else
                    r = False
                End If

            End Using
        Catch ex As Exception
            MsgBox("No se pudo comprobar el número de CUENTA. Error: " + ex.ToString)
            r = False
        End Try

        Return r

    End Function


    Public Function verify_nocuenta(ByVal nocuenta As String) As Boolean
        Dim r As Boolean
        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("SELECT NOCUENTA FROM CUENTAS WHERE EMPNIT=@E AND NOCUENTA=@NOCUENTA", cn)

                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@NOCUENTA", nocuenta)

                Dim dr As SqlDataReader = cmd.ExecuteReader
                dr.Read()
                If dr.HasRows Then
                    r = True
                Else
                    r = False
                End If

            End Using
        Catch ex As Exception
            MsgBox("No se pudo comprobar el número de CUENTA. Error: " + ex.ToString)
            r = False
        End Try

        Return r

    End Function

    Public Function getTblCuentas() As DataTable
        Dim tbl As New DataTable

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("SELECT CUENTAS.CODCUENTA, 
                                                BANCOS.DESBANCO, 
                                                CUENTAS.NOCUENTA, 
                                                CONCAT(BANCOS.DESBANCO, ' (', CUENTAS.NOCUENTA,')') AS NOMCUENTA
                                                FROM CUENTAS LEFT OUTER JOIN
                                            BANCOS ON CUENTAS.CODBANCO = BANCOS.CODBANCO
                                            WHERE CUENTAS.EMPNIT=@E", cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                Dim da As New SqlDataAdapter
                da.SelectCommand = cmd
                da.Fill(tbl)

            End Using
        Catch ex As Exception
            tbl = Nothing
        End Try

        Return tbl
    End Function

    Public Function insert_NuevaCuenta(ByVal codbanco As Integer, ByVal nocuenta As String) As Boolean
        Dim r As Boolean
        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("INSERT INTO CUENTAS (EMPNIT,CODBANCO,NOCUENTA) VALUES (@E,@CODBANCO,@NOCUENTA)", cn)

                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@CODBANCO", codbanco)
                cmd.Parameters.AddWithValue("@NOCUENTA", nocuenta)

                Dim i As Integer = cmd.ExecuteNonQuery
                If i > 0 Then
                    r = True
                Else
                    r = False
                End If

            End Using
        Catch ex As Exception
            MsgBox(ex.ToString)
            r = False
        End Try

        Return r

    End Function

    Public Function delete_Cuenta(ByVal codcuenta As Integer) As Boolean



        Dim r As Boolean

        If verify_nocuenta_movimientos(codcuenta) = True Then
            MsgBox("Esta cuenta tiene movimientos, no se puede eliminar")
            r = False
            GoTo finalizar
        End If


        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("DELETE FROM CUENTAS WHERE CODCUENTA=@CODCUENTA", cn)
                cmd.Parameters.AddWithValue("@CODCUENTA", codcuenta)

                Dim i As Integer = cmd.ExecuteNonQuery
                If i > 0 Then
                    r = True
                Else
                    r = False
                End If

            End Using
        Catch ex As Exception
            MsgBox(ex.ToString)
            r = False
        End Try


finalizar:

        Return r

    End Function

#End Region



    Public Function verify_nodocumento(ByVal codcuenta As Integer, ByVal nodocumento As String) As Boolean
        Dim r As Boolean
        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("SELECT NODOCUMENTO FROM DOCUMENTOS_BANCO WHERE EMPNIT=@E AND CODCUENTA=@CODCUENTA AND NODOCUMENTO=@NODOCUMENTO", cn)

                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@CODCUENTA", codcuenta)
                cmd.Parameters.AddWithValue("@NODOCUMENTO", nodocumento)
                Dim dr As SqlDataReader = cmd.ExecuteReader
                dr.Read()
                If dr.HasRows Then
                    r = True
                Else
                    r = False
                End If

            End Using
        Catch ex As Exception
            MsgBox("No se pudo comprobar el número de documento. Error: " + ex.ToString)
            r = False
        End Try

        Return r

    End Function

    Public Function insert_EntradaCuenta(ByVal fecha As Date, ByVal coddoc As String, ByVal correlativo As Double, ByVal codcuenta As Integer, ByVal nodocumento As String,
                                         ByVal responsable As String, ByVal descripcion As String, ByVal obs As String,
                                         ByVal codembarque As String, ByVal importe As Double, ByVal categoria As String) As Boolean
        Dim r As Boolean
        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("INSERT INTO DOCUMENTOS_BANCO 
                (EMPNIT,ANIO,MES,DIA,FECHA,CODDOC,CORRELATIVO,TIPO,CODCUENTA,NODOCUMENTO,ENCARGADO,DESCRIPCION,OBS,CODEMBARQUE,IMPORTE,CATEGORIA) VALUES
                (@E,@A,@M,@D,@FECHA,@CODDOC,@N,'E',@CODCUENTA,@NODOCUMENTO,@ENCARGADO,@DESCRIPCION,@OBS,@CODEMBARQUE,@IMPORTE,@CATEGORIA)", cn)

                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@A", fecha.Year)
                cmd.Parameters.AddWithValue("@M", fecha.Month)
                cmd.Parameters.AddWithValue("@D", fecha.Day)
                cmd.Parameters.AddWithValue("@FECHA", fecha)
                cmd.Parameters.AddWithValue("@CODDOC", coddoc)
                cmd.Parameters.AddWithValue("@N", correlativo)
                cmd.Parameters.AddWithValue("@CODCUENTA", codcuenta)
                cmd.Parameters.AddWithValue("@NODOCUMENTO", nodocumento)
                cmd.Parameters.AddWithValue("@ENCARGADO", responsable)
                cmd.Parameters.AddWithValue("@DESCRIPCION", descripcion)
                cmd.Parameters.AddWithValue("@OBS", obs)
                cmd.Parameters.AddWithValue("@CODEMBARQUE", codembarque)
                cmd.Parameters.AddWithValue("@CATEGORIA", categoria)

                cmd.Parameters.AddWithValue("@IMPORTE", importe)

                Dim i As Integer = cmd.ExecuteNonQuery
                If i > 0 Then
                    r = True
                Else
                    r = False
                End If

            End Using
        Catch ex As Exception
            MsgBox(ex.ToString)
            r = False
        End Try

        Return r

    End Function

    Public Function insert_SalidaCuenta(ByVal fecha As Date, ByVal coddoc As String, ByVal correlativo As Double, ByVal codcuenta As Integer, ByVal nodocumento As String,
                                         ByVal responsable As String, ByVal descripcion As String, ByVal obs As String,
                                        ByVal codembarque As String, ByVal importe As Double, ByVal categoria As String) As Boolean
        Dim r As Boolean
        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("INSERT INTO DOCUMENTOS_BANCO 
                (EMPNIT,ANIO,MES,DIA,FECHA,CODDOC,CORRELATIVO,TIPO,CODCUENTA,NODOCUMENTO,ENCARGADO,DESCRIPCION,OBS,CODEMBARQUE,IMPORTE,CATEGORIA) VALUES
                (@E,@A,@M,@D,@FECHA,@CODDOC,@N,'S',@CODCUENTA,@NODOCUMENTO,@ENCARGADO,@DESCRIPCION,@OBS,@CODEMBARQUE,@IMPORTE,@CATEGORIA)", cn)

                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@A", fecha.Year)
                cmd.Parameters.AddWithValue("@M", fecha.Month)
                cmd.Parameters.AddWithValue("@D", fecha.Day)
                cmd.Parameters.AddWithValue("@FECHA", fecha)
                cmd.Parameters.AddWithValue("@CODDOC", coddoc)
                cmd.Parameters.AddWithValue("@N", correlativo)
                cmd.Parameters.AddWithValue("@CODCUENTA", codcuenta)
                cmd.Parameters.AddWithValue("@NODOCUMENTO", nodocumento)
                cmd.Parameters.AddWithValue("@ENCARGADO", responsable)
                cmd.Parameters.AddWithValue("@DESCRIPCION", descripcion)
                cmd.Parameters.AddWithValue("@OBS", obs)
                cmd.Parameters.AddWithValue("@CODEMBARQUE", codembarque)
                cmd.Parameters.AddWithValue("@CATEGORIA", categoria)
                cmd.Parameters.AddWithValue("@IMPORTE", (importe * -1))

                Dim i As Integer = cmd.ExecuteNonQuery
                If i > 0 Then
                    r = True
                Else
                    r = False
                End If

            End Using
        Catch ex As Exception
            MsgBox(ex.ToString)
            r = False
        End Try

        Return r

    End Function

    Public Function insert_CxcEntradaCuenta(ByVal fecha As Date, ByVal coddoc As String, ByVal correlativo As Double, ByVal codcuenta As Integer, ByVal nodocumento As String,
                                         ByVal responsable As String, ByVal descripcion As String, ByVal obs As String,
                                         ByVal codembarque As String, ByVal importe As Double, ByVal categoria As String, ByVal ref_coddoc As String, ByVal ref_correlativo As Double) As Boolean
        Dim r As Boolean
        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("INSERT INTO DOCUMENTOS_BANCO 
                (EMPNIT,ANIO,MES,DIA,FECHA,CODDOC,CORRELATIVO,TIPO,CODCUENTA,NODOCUMENTO,ENCARGADO,DESCRIPCION,OBS,CODEMBARQUE,IMPORTE,CATEGORIA, REF_CODDOC, REF_CORRELATIVO) VALUES
                (@E,@A,@M,@D,@FECHA,@CODDOC,@N,'E',@CODCUENTA,@NODOCUMENTO,@ENCARGADO,@DESCRIPCION,@OBS,@CODEMBARQUE,@IMPORTE,@CATEGORIA,@RD, @RN)", cn)

                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@A", fecha.Year)
                cmd.Parameters.AddWithValue("@M", fecha.Month)
                cmd.Parameters.AddWithValue("@D", fecha.Day)
                cmd.Parameters.AddWithValue("@FECHA", fecha)
                cmd.Parameters.AddWithValue("@CODDOC", coddoc)
                cmd.Parameters.AddWithValue("@N", correlativo)
                cmd.Parameters.AddWithValue("@CODCUENTA", codcuenta)
                cmd.Parameters.AddWithValue("@NODOCUMENTO", nodocumento)
                cmd.Parameters.AddWithValue("@ENCARGADO", responsable)
                cmd.Parameters.AddWithValue("@DESCRIPCION", descripcion)
                cmd.Parameters.AddWithValue("@OBS", obs)
                cmd.Parameters.AddWithValue("@CODEMBARQUE", codembarque)
                cmd.Parameters.AddWithValue("@CATEGORIA", categoria)
                cmd.Parameters.AddWithValue("@RD", ref_coddoc)
                cmd.Parameters.AddWithValue("@RN", ref_correlativo)
                cmd.Parameters.AddWithValue("@IMPORTE", importe)

                Dim i As Integer = cmd.ExecuteNonQuery
                If i > 0 Then
                    r = True
                Else
                    r = False
                End If

            End Using
        Catch ex As Exception
            MsgBox(ex.ToString)
            r = False
        End Try

        Return r

    End Function


    Public Function delete_movimientoCuenta(ByVal id As Integer) As Boolean

        Dim r As Boolean

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("DELETE FROM DOCUMENTOS_BANCO WHERE ID=@ID", cn)
                cmd.Parameters.AddWithValue("@ID", id)

                Dim i As Integer = cmd.ExecuteNonQuery
                If i > 0 Then
                    r = True
                Else
                    r = False
                End If

            End Using
        Catch ex As Exception
            MsgBox(ex.ToString)
            r = False
        End Try


        Return r

    End Function


    Public Function getTblCreditosEmbarque(ByVal empnit As String, ByVal codembarque As String) As DataTable
        Dim tbl As New DataTable

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("SELECT CODDOC, CORRELATIVO, DOC_SALDO AS SALDO
                                            FROM DOCUMENTOS
                                            WHERE (EMPNIT = @E) AND (CONCRE = 'CRE') AND (CODEMBARQUE = @C)", cn)
                cmd.Parameters.AddWithValue("@E", empnit)
                cmd.Parameters.AddWithValue("@C", codembarque)

                Dim da As New SqlDataAdapter
                da.SelectCommand = cmd
                da.Fill(tbl)

            End Using
        Catch ex As Exception
            tbl = Nothing
        End Try

        Return tbl
    End Function



    Public Function getTblEntradasEmbarque(ByVal empnit As String, ByVal codembarque As String) As DataTable
        Dim tbl As New DataTable

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("SELECT DOCUMENTOS_BANCO.ID, 
                        CONCAT(BANCOS.DESBANCO, CUENTAS.NOCUENTA) AS NOMCUENTA, 
                        DOCUMENTOS_BANCO.NODOCUMENTO, 
                        DOCUMENTOS_BANCO.IMPORTE
                            FROM BANCOS RIGHT OUTER JOIN CUENTAS ON BANCOS.CODBANCO = CUENTAS.CODBANCO RIGHT OUTER JOIN
                             DOCUMENTOS_BANCO ON CUENTAS.CODCUENTA = DOCUMENTOS_BANCO.CODCUENTA AND CUENTAS.EMPNIT = DOCUMENTOS_BANCO.EMPNIT
                            WHERE        (DOCUMENTOS_BANCO.CODEMBARQUE = @C) AND (DOCUMENTOS_BANCO.EMPNIT = @E) AND DOCUMENTOS_BANCO.TIPO='E'", cn)
                cmd.Parameters.AddWithValue("@E", empnit)
                cmd.Parameters.AddWithValue("@C", codembarque)

                Dim da As New SqlDataAdapter
                da.SelectCommand = cmd
                da.Fill(tbl)

            End Using
        Catch ex As Exception
            tbl = Nothing
        End Try

        Return tbl
    End Function


    Public Function getTblSalidasEmbarque(ByVal empnit As String, ByVal codembarque As String) As DataTable
        Dim tbl As New DataTable

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("SELECT DOCUMENTOS_BANCO.ID, 
                                CONCAT(BANCOS.DESBANCO, CUENTAS.NOCUENTA) AS NOMCUENTA, 
                                DOCUMENTOS_BANCO.NODOCUMENTO, 
                                (DOCUMENTOS_BANCO.IMPORTE * -1) AS IMPORTE
                            FROM BANCOS RIGHT OUTER JOIN CUENTAS ON BANCOS.CODBANCO = CUENTAS.CODBANCO RIGHT OUTER JOIN
                             DOCUMENTOS_BANCO ON CUENTAS.CODCUENTA = DOCUMENTOS_BANCO.CODCUENTA AND CUENTAS.EMPNIT = DOCUMENTOS_BANCO.EMPNIT
                            WHERE        (DOCUMENTOS_BANCO.CODEMBARQUE = @C) AND (DOCUMENTOS_BANCO.EMPNIT = @E) AND DOCUMENTOS_BANCO.TIPO='S'", cn)
                cmd.Parameters.AddWithValue("@E", empnit)
                cmd.Parameters.AddWithValue("@C", codembarque)

                Dim da As New SqlDataAdapter
                da.SelectCommand = cmd
                da.Fill(tbl)

            End Using
        Catch ex As Exception
            tbl = Nothing
        End Try

        Return tbl
    End Function


    Public Function getTblListaMovimientosCuentaEmbarque(ByVal empnit As String, ByVal codembarque As String, ByVal tipo As String) As DataTable
        Dim tbl As New DataTable

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("SELECT  
                                DOCUMENTOS_BANCO.ID, 
                                CONCAT(BANCOS.DESBANCO, CUENTAS.NOCUENTA)  AS NOMCUENTA, 
                                BANCOS.DESBANCO, 
                                CUENTAS.NOCUENTA, 
                                DOCUMENTOS_BANCO.NODOCUMENTO, 
                                DOCUMENTOS_BANCO.ENCARGADO, 
                                DOCUMENTOS_BANCO.DESCRIPCION, 
                                DOCUMENTOS_BANCO.OBS, 
                                DOCUMENTOS_BANCO.CODDOC, 
                                DOCUMENTOS_BANCO.CORRELATIVO, 
                                DOCUMENTOS_BANCO.IMPORTE, 
                                DOCUMENTOS_BANCO.CODEMBARQUE,
                                DOCUMENTOS_BANCO.FECHA
                    FROM BANCOS RIGHT OUTER JOIN
                         CUENTAS ON BANCOS.CODBANCO = CUENTAS.CODBANCO RIGHT OUTER JOIN
                         DOCUMENTOS_BANCO ON CUENTAS.CODCUENTA = DOCUMENTOS_BANCO.CODCUENTA AND CUENTAS.EMPNIT = DOCUMENTOS_BANCO.EMPNIT
                    WHERE (DOCUMENTOS_BANCO.CODEMBARQUE = @C) 
                        AND (DOCUMENTOS_BANCO.EMPNIT = @E) 
                        AND (DOCUMENTOS_BANCO.TIPO = @TIPO)", cn)
                cmd.Parameters.AddWithValue("@E", empnit)
                cmd.Parameters.AddWithValue("@C", codembarque)
                cmd.Parameters.AddWithValue("@TIPO", tipo)

                Dim da As New SqlDataAdapter
                da.SelectCommand = cmd
                da.Fill(tbl)

            End Using
        Catch ex As Exception
            tbl = Nothing
        End Try

        Return tbl
    End Function


    Public Function getTblListaMovimientosMes(ByVal empnit As String, ByVal mes As Integer, ByVal anio As Integer) As DataTable
        Dim tbl As New DataTable

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("SELECT DOCUMENTOS_BANCO.ID, DOCUMENTOS_BANCO.FECHA, DOCUMENTOS_BANCO.CODDOC, DOCUMENTOS_BANCO.CORRELATIVO, DOCUMENTOS_BANCO.TIPO, DOCUMENTOS_BANCO.CODCUENTA, 
                         BANCOS.DESBANCO, CUENTAS.NOCUENTA, DOCUMENTOS_BANCO.NODOCUMENTO, DOCUMENTOS_BANCO.ENCARGADO, DOCUMENTOS_BANCO.DESCRIPCION, DOCUMENTOS_BANCO.OBS, 
                         DOCUMENTOS_BANCO.CODEMBARQUE, 
                         DOCUMENTOS_BANCO.IMPORTE, 
                         ISNULL(DOCUMENTOS_BANCO.CATEGORIA,'SN') AS CATEGORIA,
                         ISNULL(DOCUMENTOS_BANCO.REF_CODDOC,'N') AS REF_CODDOC,
                         ISNULL(DOCUMENTOS_BANCO.REF_CORRELATIVO,0) AS REF_CORRELATIVO
                    FROM DOCUMENTOS_BANCO LEFT OUTER JOIN
                         CUENTAS ON DOCUMENTOS_BANCO.CODCUENTA = CUENTAS.CODCUENTA AND DOCUMENTOS_BANCO.EMPNIT = CUENTAS.EMPNIT LEFT OUTER JOIN
                         BANCOS ON CUENTAS.CODBANCO = BANCOS.CODBANCO
                    WHERE (DOCUMENTOS_BANCO.EMPNIT = @E) 
                        AND (DOCUMENTOS_BANCO.ANIO=@A) AND (DOCUMENTOS_BANCO.MES=@M)", cn)
                cmd.Parameters.AddWithValue("@E", empnit)
                cmd.Parameters.AddWithValue("@A", anio)
                cmd.Parameters.AddWithValue("@M", mes)

                Dim da As New SqlDataAdapter
                da.SelectCommand = cmd
                da.Fill(tbl)

            End Using
        Catch ex As Exception
            tbl = Nothing
        End Try

        Return tbl
    End Function


    Public Sub rptBoletaMovimiento(ByVal id As Integer)

        Call getLoader()

        Dim tbl As New DataTable

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("SELECT DOCUMENTOS_BANCO.ID, DOCUMENTOS_BANCO.FECHA, DOCUMENTOS_BANCO.CODDOC, DOCUMENTOS_BANCO.CORRELATIVO, DOCUMENTOS_BANCO.TIPO, DOCUMENTOS_BANCO.CODCUENTA, 
                         BANCOS.DESBANCO, CUENTAS.NOCUENTA, DOCUMENTOS_BANCO.NODOCUMENTO, DOCUMENTOS_BANCO.ENCARGADO, DOCUMENTOS_BANCO.DESCRIPCION, DOCUMENTOS_BANCO.OBS, 
                         DOCUMENTOS_BANCO.CODEMBARQUE, DOCUMENTOS_BANCO.IMPORTE
                    FROM DOCUMENTOS_BANCO LEFT OUTER JOIN
                         CUENTAS ON DOCUMENTOS_BANCO.CODCUENTA = CUENTAS.CODCUENTA AND DOCUMENTOS_BANCO.EMPNIT = CUENTAS.EMPNIT LEFT OUTER JOIN
                         BANCOS ON CUENTAS.CODBANCO = BANCOS.CODBANCO
                    WHERE (DOCUMENTOS_BANCO.ID = @ID)", cn)
                cmd.Parameters.AddWithValue("@ID", id)
                Dim da As New SqlDataAdapter
                da.SelectCommand = cmd
                da.Fill(tbl)

            End Using
        Catch ex As Exception
            tbl = Nothing
        End Try


        Dim Adapter As New SqlDataAdapter
        Dim report As New rptBoletaMovimientoBanco

        Try
            'INTENTA ABRIR UN FORMATO LLAMADO FACTURA, SI NO EXISTE, LO CREA EN BASE AL TEMPLATE INTERNO
            report.LoadLayout(Application.StartupPath + "\REPORTS\BOLETA_CUENTA.repx")
        Catch exs As Exception
            'GUARDA EL TEMPLATE CON EL NOMBRE FACTURA
            report.SaveLayout(Application.StartupPath + "\REPORTS\BOLETA_CUENTA.repx")
            'INTENTA ABRIR UN FORMATO
            report.LoadLayout(Application.StartupPath + "\REPORTS\BOLETA_CUENTA.repx")
        End Try

        report.DataSource = tbl
        report.DataAdapter = Adapter
        report.DataMember = "tblBoletaMovimiento"

        Dim tool As ReportPrintTool = New ReportPrintTool(report)
        report.CreateDocument()

        Call closeLoader()

        report.ShowPreview


    End Sub


    Public Sub rptBoletaMovimiento2(ByVal codcuenta As Integer, ByVal nodocumento As String)

        Call getLoader()

        Dim tbl As New DataTable

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("SELECT DOCUMENTOS_BANCO.ID, DOCUMENTOS_BANCO.FECHA, DOCUMENTOS_BANCO.CODDOC, DOCUMENTOS_BANCO.CORRELATIVO, DOCUMENTOS_BANCO.TIPO, DOCUMENTOS_BANCO.CODCUENTA, 
                         BANCOS.DESBANCO, CUENTAS.NOCUENTA, DOCUMENTOS_BANCO.NODOCUMENTO, DOCUMENTOS_BANCO.ENCARGADO, DOCUMENTOS_BANCO.DESCRIPCION, DOCUMENTOS_BANCO.OBS, 
                         DOCUMENTOS_BANCO.CODEMBARQUE, DOCUMENTOS_BANCO.IMPORTE
                    FROM DOCUMENTOS_BANCO LEFT OUTER JOIN
                         CUENTAS ON DOCUMENTOS_BANCO.CODCUENTA = CUENTAS.CODCUENTA AND DOCUMENTOS_BANCO.EMPNIT = CUENTAS.EMPNIT LEFT OUTER JOIN
                         BANCOS ON CUENTAS.CODBANCO = BANCOS.CODBANCO
                    WHERE (DOCUMENTOS_BANCO.EMPNIT=@E) AND (DOCUMENTOS_BANCO.CODCUENTA=@CODCUENTA) AND (DOCUMENTOS_BANCO.NODOCUMENTO=@NODOCUMENTO)
                    ", cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@CODCUENTA", codcuenta)
                cmd.Parameters.AddWithValue("@NODOCUMENTO", nodocumento)

                Dim da As New SqlDataAdapter
                da.SelectCommand = cmd
                da.Fill(tbl)

            End Using
        Catch ex As Exception
            tbl = Nothing
        End Try


        Dim Adapter As New SqlDataAdapter
        Dim report As New rptBoletaMovimientoBanco

        Try
            'INTENTA ABRIR UN FORMATO LLAMADO FACTURA, SI NO EXISTE, LO CREA EN BASE AL TEMPLATE INTERNO
            report.LoadLayout(Application.StartupPath + "\REPORTS\BOLETA_CUENTA.repx")
        Catch exs As Exception
            'GUARDA EL TEMPLATE CON EL NOMBRE FACTURA
            report.SaveLayout(Application.StartupPath + "\REPORTS\BOLETA_CUENTA.repx")
            'INTENTA ABRIR UN FORMATO
            report.LoadLayout(Application.StartupPath + "\REPORTS\BOLETA_CUENTA.repx")
        End Try

        report.DataSource = tbl
        report.DataAdapter = Adapter
        report.DataMember = "tblBoletaMovimiento"

        Dim tool As ReportPrintTool = New ReportPrintTool(report)
        report.CreateDocument()

        Call closeLoader()

        report.ShowPreview


    End Sub




    Public Sub rptHistorialCuenta(ByVal codcuenta As Integer)

        Call getLoader()

        Dim tbl As New DSBancos.tblHistorialCuentaDataTable

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("SELECT  
                                DOCUMENTOS_BANCO.ID, 
                                CONCAT(BANCOS.DESBANCO, CUENTAS.NOCUENTA)  AS NOMCUENTA, 
                                BANCOS.DESBANCO, 
                                CUENTAS.NOCUENTA, 
                                DOCUMENTOS_BANCO.NODOCUMENTO, 
                                DOCUMENTOS_BANCO.ENCARGADO, 
                                DOCUMENTOS_BANCO.DESCRIPCION, 
                                DOCUMENTOS_BANCO.OBS, 
                                DOCUMENTOS_BANCO.CODDOC, 
                                DOCUMENTOS_BANCO.CORRELATIVO, 
                                DOCUMENTOS_BANCO.IMPORTE, 
                                DOCUMENTOS_BANCO.CODEMBARQUE,
                                DOCUMENTOS_BANCO.FECHA
                    FROM BANCOS RIGHT OUTER JOIN
                         CUENTAS ON BANCOS.CODBANCO = CUENTAS.CODBANCO RIGHT OUTER JOIN
                         DOCUMENTOS_BANCO ON CUENTAS.CODCUENTA = DOCUMENTOS_BANCO.CODCUENTA AND CUENTAS.EMPNIT = DOCUMENTOS_BANCO.EMPNIT
                    WHERE (DOCUMENTOS_BANCO.CODCUENTA = @C) 
                        AND (DOCUMENTOS_BANCO.EMPNIT = @E)", cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@C", codcuenta)
                Dim da As New SqlDataAdapter
                da.SelectCommand = cmd
                da.Fill(tbl)

            End Using
        Catch ex As Exception
            tbl = Nothing
        End Try


        Dim Adapter As New SqlDataAdapter
        Dim report As New rptHistorialCuenta

        Try
            'INTENTA ABRIR UN FORMATO LLAMADO FACTURA, SI NO EXISTE, LO CREA EN BASE AL TEMPLATE INTERNO
            report.LoadLayout(Application.StartupPath + "\REPORTS\HISTORIAL_CUENTA.repx")
        Catch exs As Exception
            'GUARDA EL TEMPLATE CON EL NOMBRE FACTURA
            report.SaveLayout(Application.StartupPath + "\REPORTS\HISTORIAL_CUENTA.repx")
            'INTENTA ABRIR UN FORMATO
            report.LoadLayout(Application.StartupPath + "\REPORTS\HISTORIAL_CUENTA.repx")
        End Try

        report.DataSource = tbl
        report.DataAdapter = Adapter
        report.DataMember = "tblBoletaMovimiento"

        Dim tool As ReportPrintTool = New ReportPrintTool(report)
        report.CreateDocument()

        Call closeLoader()

        report.ShowPreview


    End Sub



    Public Sub rptHistorialCategoria(ByVal mes As Integer, ByVal anio As Integer)

        Call getLoader()

        Dim tbl As New DSBancos.tblRptCategoriasDataTable

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("SELECT        CONCAT(BANCOS.DESBANCO, '-', CUENTAS.NOCUENTA) AS NOMCUENTA, ISNULL(DOCUMENTOS_BANCO.CATEGORIA,'SN') AS CATEGORIA, DOCUMENTOS_BANCO.FECHA, SUM(DOCUMENTOS_BANCO.IMPORTE) AS IMPORTE, DOCUMENTOS_BANCO.TIPO
                            FROM            DOCUMENTOS_BANCO LEFT OUTER JOIN
                                CUENTAS ON DOCUMENTOS_BANCO.CODCUENTA = CUENTAS.CODCUENTA AND DOCUMENTOS_BANCO.EMPNIT = CUENTAS.EMPNIT LEFT OUTER JOIN
                                BANCOS ON CUENTAS.CODBANCO = BANCOS.CODBANCO
                            WHERE        (DOCUMENTOS_BANCO.EMPNIT = @E) AND (DOCUMENTOS_BANCO.ANIO = @A) AND (DOCUMENTOS_BANCO.MES = @M)
                            GROUP BY BANCOS.DESBANCO, CUENTAS.NOCUENTA, DOCUMENTOS_BANCO.CATEGORIA, DOCUMENTOS_BANCO.FECHA, DOCUMENTOS_BANCO.TIPO
                            ORDER BY DOCUMENTOS_BANCO.FECHA, DOCUMENTOS_BANCO.CATEGORIA", cn)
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


        Dim Adapter As New SqlDataAdapter
        Dim report As New rptCategoriasMes

        Try
            'INTENTA ABRIR UN FORMATO LLAMADO FACTURA, SI NO EXISTE, LO CREA EN BASE AL TEMPLATE INTERNO
            report.LoadLayout(Application.StartupPath + "\REPORTS\BANCOS_CATEGORIAS_MES.repx")
        Catch exs As Exception
            'GUARDA EL TEMPLATE CON EL NOMBRE FACTURA
            report.SaveLayout(Application.StartupPath + "\REPORTS\BANCOS_CATEGORIAS_MES.repx")
            'INTENTA ABRIR UN FORMATO
            report.LoadLayout(Application.StartupPath + "\REPORTS\BANCOS_CATEGORIAS_MES.repx")
        End Try

        report.DataSource = tbl
        report.DataAdapter = Adapter
        report.DataMember = "tblRptCategorias"

        Dim tool As ReportPrintTool = New ReportPrintTool(report)
        report.CreateDocument()

        Call closeLoader()

        report.ShowPreview


    End Sub


    Public Sub rptHistorialCategoriaCuenta(ByVal codcuenta As Integer, ByVal mes As Integer, ByVal anio As Integer)

        Call getLoader()

        Dim tbl As New DSBancos.tblRptCategoriasDataTable

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("SELECT  CONCAT(BANCOS.DESBANCO, '-', CUENTAS.NOCUENTA) AS NOMCUENTA, ISNULL(DOCUMENTOS_BANCO.CATEGORIA,'SN') AS CATEGORIA, DOCUMENTOS_BANCO.FECHA, SUM(DOCUMENTOS_BANCO.IMPORTE) AS IMPORTE, DOCUMENTOS_BANCO.TIPO
                            FROM            DOCUMENTOS_BANCO LEFT OUTER JOIN
                                CUENTAS ON DOCUMENTOS_BANCO.CODCUENTA = CUENTAS.CODCUENTA AND DOCUMENTOS_BANCO.EMPNIT = CUENTAS.EMPNIT LEFT OUTER JOIN
                                BANCOS ON CUENTAS.CODBANCO = BANCOS.CODBANCO
                            WHERE        (DOCUMENTOS_BANCO.EMPNIT = @E) AND (DOCUMENTOS_BANCO.CODCUENTA=@C) AND (DOCUMENTOS_BANCO.ANIO = @A) AND (DOCUMENTOS_BANCO.MES = @M)
                            GROUP BY BANCOS.DESBANCO, CUENTAS.NOCUENTA, DOCUMENTOS_BANCO.CATEGORIA, DOCUMENTOS_BANCO.FECHA, DOCUMENTOS_BANCO.TIPO
                            ORDER BY DOCUMENTOS_BANCO.FECHA, DOCUMENTOS_BANCO.CATEGORIA", cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@M", mes)
                cmd.Parameters.AddWithValue("@A", anio)
                cmd.Parameters.AddWithValue("@C", codcuenta)

                Dim da As New SqlDataAdapter
                da.SelectCommand = cmd
                da.Fill(tbl)

            End Using
        Catch ex As Exception
            tbl = Nothing

        End Try


        Dim Adapter As New SqlDataAdapter
        Dim report As New rptCategoriasMes

        Try
            'INTENTA ABRIR UN FORMATO LLAMADO FACTURA, SI NO EXISTE, LO CREA EN BASE AL TEMPLATE INTERNO
            report.LoadLayout(Application.StartupPath + "\REPORTS\BANCOS_CATEGORIAS_MES.repx")
        Catch exs As Exception
            'GUARDA EL TEMPLATE CON EL NOMBRE FACTURA
            report.SaveLayout(Application.StartupPath + "\REPORTS\BANCOS_CATEGORIAS_MES.repx")
            'INTENTA ABRIR UN FORMATO
            report.LoadLayout(Application.StartupPath + "\REPORTS\BANCOS_CATEGORIAS_MES.repx")
        End Try

        report.DataSource = tbl
        report.DataAdapter = Adapter
        report.DataMember = "tblRptCategorias"

        Dim tool As ReportPrintTool = New ReportPrintTool(report)
        report.CreateDocument()

        Call closeLoader()

        report.ShowPreview


    End Sub



End Class

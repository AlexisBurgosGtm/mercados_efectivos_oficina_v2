Imports System.Data.SqlClient
Imports DevExpress.XtraReports.UI
Imports DevExpress.XtraSplashScreen

Public Class classEmbarques

    Sub New()

    End Sub

    Public Property DesError As String




    Public Function verify_picking_two(ByVal codembarque As String) As String

        Dim str As String = ""
        Dim totaldocumentos As Double = 0
        Dim totalproductos As Double = 0
        Dim diferencia As Double = 0

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                'CONSIGUE EL TOTALPRECIO DE LA TABLA DOCUMENTOS
                Dim cmd As New SqlCommand("SELECT SUM(TOTALPRECIO) AS TOTALPRECIO FROM DOCUMENTOS WHERE STATUS<>'A' AND EMPNIT=@E AND CODEMBARQUE=@C", cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@C", codembarque)
                Dim dr As SqlDataReader = cmd.ExecuteReader
                dr.Read()
                If dr.HasRows = True Then
                    totaldocumentos = CType(dr(0), Double)
                Else
                    totaldocumentos = 0
                End If


                'CARGA EL TOTAL DE LA TABLA DOCPRODUCTOS
                Dim cmdprod As New SqlCommand("SELECT SUM(ISNULL(DOCPRODUCTOS.TOTALPRECIO,0)) AS TOTALPRECIO
                                                    FROM DOCUMENTOS LEFT OUTER JOIN
                                                     TIPODOCUMENTOS ON DOCUMENTOS.CODDOC = TIPODOCUMENTOS.CODDOC AND DOCUMENTOS.EMPNIT = TIPODOCUMENTOS.EMPNIT LEFT OUTER JOIN
                                                     DOCPRODUCTOS ON DOCUMENTOS.CORRELATIVO = DOCPRODUCTOS.CORRELATIVO AND DOCUMENTOS.CODDOC = DOCPRODUCTOS.CODDOC AND DOCUMENTOS.EMPNIT = DOCPRODUCTOS.EMPNIT
                                                WHERE (DOCUMENTOS.EMPNIT = @E) AND (DOCUMENTOS.STATUS <> 'A') AND (DOCUMENTOS.CODEMBARQUE = @C) AND (TIPODOCUMENTOS.TIPODOC = 'FAC')", cn)
                cmdprod.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmdprod.Parameters.AddWithValue("@C", codembarque)
                Dim drprod As SqlDataReader = cmdprod.ExecuteReader
                drprod.Read()
                If drprod.HasRows Then
                    totalproductos = CType(drprod(0), Double)
                Else
                    totalproductos = 0
                End If


                diferencia = Double.Parse(FormatNumber(totaldocumentos, 2)) - Double.Parse(FormatNumber(totalproductos, 2))

                'MsgBox(totaldocumentos.ToString + " " + totalproductos.ToString + " " + diferencia.ToString)

                If diferencia > 0 Then
                    str = "Posiblemente hay una factura que no tiene productos. Dif: " + diferencia.ToString
                Else
                    If diferencia = 0 Then
                        str = "---"
                    Else
                        str = "Hay una diferencia. Diferencia: " + diferencia.ToString

                    End If
                End If

            End Using
        Catch ex As Exception
            str = ex.ToString
        End Try

        Return str

    End Function



    Public Function getErroresEmbarque(ByVal codembarque As String) As String

        Dim str As String = ""

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If


                Dim cmd As New SqlCommand("SELECT CODDOC, CORRELATIVO, TOTALPRECIO FROM DOCUMENTOS WHERE STATUS<>'A' AND EMPNIT=@E AND CODEMBARQUE=@C", cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@C", codembarque)
                Dim dr As SqlDataReader = cmd.ExecuteReader
                Do While dr.Read
                    Dim totalfactura As Double = CType(dr(2), Double)
                    Dim coddoc As String = dr(0).ToString
                    Dim correlativo As Double = CType(dr(1), Double)

                    Dim cmdprod As New SqlCommand("SELECT SUM(ISNULL(DOCPRODUCTOS.TOTALPRECIO,0)) AS TOTALPRECIO
                                                    FROM DOCUMENTOS LEFT OUTER JOIN
                                                     TIPODOCUMENTOS ON DOCUMENTOS.CODDOC = TIPODOCUMENTOS.CODDOC AND DOCUMENTOS.EMPNIT = TIPODOCUMENTOS.EMPNIT LEFT OUTER JOIN
                                                     DOCPRODUCTOS ON DOCUMENTOS.CORRELATIVO = DOCPRODUCTOS.CORRELATIVO AND DOCUMENTOS.CODDOC = DOCPRODUCTOS.CODDOC AND DOCUMENTOS.EMPNIT = DOCPRODUCTOS.EMPNIT
                                                WHERE (DOCUMENTOS.EMPNIT = @E) AND (DOCUMENTOS.CODDOC=@D) AND (DOCUMENTOS.CORRELATIVO=@N) 
                                                        AND (DOCUMENTOS.STATUS <> 'A') AND (DOCUMENTOS.CODEMBARQUE = @C) AND (TIPODOCUMENTOS.TIPODOC = 'FAC')", cn)
                    cmdprod.Parameters.AddWithValue("@E", GlobalEmpNit)
                    cmdprod.Parameters.AddWithValue("@C", codembarque)
                    cmdprod.Parameters.AddWithValue("@D", coddoc)
                    cmdprod.Parameters.AddWithValue("@N", correlativo)
                    Dim drprod As SqlDataReader = cmdprod.ExecuteReader

                    Dim totalventa As Double = 0

                    drprod.Read()
                    If drprod.HasRows Then
                        totalventa = CType(drprod(0), Double)
                    Else
                        totalventa = 0
                    End If


                    Dim diferencia As Double = totalventa - totalfactura

                    If totalventa <> totalfactura Then
                        str = str + "* Factura: " + coddoc + " - " + correlativo.ToString + " -Dif(" + diferencia.ToString + ")" + vbCrLf
                    End If

                Loop


            End Using
        Catch ex As Exception
            str = ex.ToString
        End Try

        Return str

    End Function


    Public Function rptEmbarqueCreditos(ByVal codembarque As String) As Boolean
        Dim r As Boolean
        Dim tbl As New DSRptEmbarque.tblCreditosEmbarqueDataTable



        Using cn As New SqlConnection(strSqlConectionString)
            Try

                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If


                Dim sql As String
                sql = "
                        SELECT EMPLEADOS.NOMEMPLEADO, DOCUMENTOS.FECHA, DOCUMENTOS.CODDOC, DOCUMENTOS.CORRELATIVO, DOCUMENTOS.DOC_NOMCLIE AS NOMCLIE, DOCUMENTOS.DOC_DIRCLIE AS DIRCLIE, 
                                    DOCUMENTOS.TOTALPRECIO AS IMPORTE, DOCUMENTOS.DOC_SALDO AS SALDO, DOCUMENTOS.DOC_ABONO AS ABONOS, 
                                    DOCUMENTOS.DOC_ABONOINICIAL AS ABONOINICIAL, DOCUMENTOS.CODEMBARQUE
                        FROM  DOCUMENTOS LEFT OUTER JOIN EMPLEADOS ON DOCUMENTOS.CODVEN = EMPLEADOS.CODEMPLEADO AND DOCUMENTOS.EMPNIT = EMPLEADOS.EMPNIT
                        WHERE (DOCUMENTOS.EMPNIT=@E) AND (DOCUMENTOS.STATUS <> 'A') AND (DOCUMENTOS.CODEMBARQUE = @C) AND (DOCUMENTOS.CONCRE='CRE')
                "

                Dim cmd As New SqlCommand(sql, cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@C", codembarque)

                Dim da As New SqlDataAdapter
                da.SelectCommand = cmd
                da.Fill(tbl)

                Dim objRpt As New ClassReports
                objRpt.getReport(tbl, New rptPickingCreditos, False, "EMBARQUE_CREDITOS")

                r = True
            Catch ex As Exception
                MsgBox("ERROR: " & ex.ToString)
                r = False
            End Try
        End Using

        Return r

    End Function


    Public Function tblRptCambios(ByVal finicial As Date, ByVal ffinal As Date) As DataTable

        Dim tbl As New DataTable
        Using cnh As New SqlConnection(strSqlConectionString)
            Try


                If cnh.State <> ConnectionState.Open Then
                    cnh.Open()
                End If


                Dim qry As String = ""
                qry = "SELECT DOCUMENTOS.CODDOC, DOCUMENTOS.CORRELATIVO, DOCUMENTOS.FECHA, DOCUMENTOS.DOC_NOMCLIE AS NOMCLIE, DOCUMENTOS.DOC_DIRCLIE AS DIRCLIE, DOCUMENTOS.CODEMBARQUE, 
                         DOCPRODUCTOS.CODPROD, DOCPRODUCTOS.DESPROD, DOCPRODUCTOS.CODMEDIDA, DOCPRODUCTOS.CANTIDAD, DOCPRODUCTOS.TOTALUNIDADES, DOCPRODUCTOS.PRECIO, 
                         DOCPRODUCTOS.TOTALPRECIO
                    FROM DOCUMENTOS LEFT OUTER JOIN
                         TIPODOCUMENTOS ON DOCUMENTOS.CODDOC = TIPODOCUMENTOS.CODDOC AND DOCUMENTOS.EMPNIT = TIPODOCUMENTOS.EMPNIT LEFT OUTER JOIN
                         DOCPRODUCTOS ON DOCUMENTOS.CORRELATIVO = DOCPRODUCTOS.CORRELATIVO AND DOCUMENTOS.CODDOC = DOCPRODUCTOS.CODDOC AND 
                         DOCUMENTOS.EMPNIT = DOCPRODUCTOS.EMPNIT
                    WHERE (DOCUMENTOS.EMPNIT = @E) AND (DOCUMENTOS.STATUS <> 'A') AND (DOCPRODUCTOS.TIPOPRECIO = 'K') AND (TIPODOCUMENTOS.TIPODOC = 'FAC') AND 
                         (DOCUMENTOS.FECHA BETWEEN @FI AND @FF)"

                Dim cmd As New SqlCommand(qry, cnh)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@FI", finicial)
                cmd.Parameters.AddWithValue("@FF", ffinal)
                Dim da As New SqlDataAdapter
                da.SelectCommand = cmd
                da.Fill(tbl)

            Catch ex As Exception
                MsgBox(ex.ToString)
                tbl = Nothing
            End Try
        End Using

        Return tbl

    End Function



    Public Function tblObs(ByVal codembarque As String) As DataTable
        Dim tbl As New DataTable

        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("SELECT EMPLEADOS.NOMEMPLEADO AS VENDEDOR, DOCUMENTOS.CODDOC, DOCUMENTOS.CORRELATIVO, DOCUMENTOS.DOC_NOMCLIE AS CLIENTE, DOCUMENTOS.TOTALPRECIO AS IMPORTE, 
                         DOCUMENTOS.OBS AS OBSERVACIONES
                        FROM DOCUMENTOS LEFT OUTER JOIN
                                                 EMPLEADOS ON DOCUMENTOS.CODVEN = EMPLEADOS.CODEMPLEADO AND DOCUMENTOS.EMPNIT = EMPLEADOS.EMPNIT LEFT OUTER JOIN
                                                 TIPODOCUMENTOS ON DOCUMENTOS.CODDOC = TIPODOCUMENTOS.CODDOC AND DOCUMENTOS.EMPNIT = TIPODOCUMENTOS.EMPNIT
                        WHERE (DOCUMENTOS.EMPNIT = @E) AND (DOCUMENTOS.CODEMBARQUE IN(" + codembarque + ")) AND (TIPODOCUMENTOS.TIPODOC = 'FAC') AND (DOCUMENTOS.STATUS <> 'A')", cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                'cmd.Parameters.AddWithValue("@C", codembarque)
                Dim da As New SqlDataAdapter
                da.SelectCommand = cmd
                da.Fill(tbl)

            Catch ex As Exception
                GlobalDesError = ex.ToString

            End Try
        End Using

        Return tbl

    End Function




    Public Function tblTipoPrecio(ByVal codembarque As String) As DataTable
        Dim tbl As New DataTable

        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("SELECT 
                        EMPLEADOS.NOMEMPLEADO AS VENDEDOR, 
                        DOCUMENTOS.CODDOC, 
                        DOCUMENTOS.CORRELATIVO, 
                        DOCUMENTOS.FECHA, 
                        DOCPRODUCTOS.CODPROD, 
                        DOCPRODUCTOS.DESPROD, 
                        DOCPRODUCTOS.CODMEDIDA, 
                        DOCPRODUCTOS.CANTIDAD, 
                        DOCPRODUCTOS.PRECIO, 
                        DOCPRODUCTOS.TOTALPRECIO, 
                        DOCPRODUCTOS.TIPOPRECIO, 
                        TIPODOCUMENTOS.TIPODOC, 
                        DOCUMENTOS.OBS AS OBSERVACIONES,
                        CASE WHEN DOCPRODUCTOS.TIPOPRECIO='A' THEN 'MAYORISTA'
                            WHEN DOCPRODUCTOS.TIPOPRECIO='B' THEN 'PRECIO A'
                            WHEN DOCPRODUCTOS.TIPOPRECIO='C' THEN 'PRECIO B' END AS TIPO
                    FROM            DOCUMENTOS LEFT OUTER JOIN
                         DOCPRODUCTOS ON DOCUMENTOS.MES = DOCPRODUCTOS.MES AND DOCUMENTOS.ANIO = DOCPRODUCTOS.ANIO AND DOCUMENTOS.CORRELATIVO = DOCPRODUCTOS.CORRELATIVO AND 
                         DOCUMENTOS.CODDOC = DOCPRODUCTOS.CODDOC AND DOCUMENTOS.EMPNIT = DOCPRODUCTOS.EMPNIT LEFT OUTER JOIN
                         EMPLEADOS ON DOCUMENTOS.CODVEN = EMPLEADOS.CODEMPLEADO AND DOCUMENTOS.EMPNIT = EMPLEADOS.EMPNIT LEFT OUTER JOIN
                         TIPODOCUMENTOS ON DOCUMENTOS.CODDOC = TIPODOCUMENTOS.CODDOC AND DOCUMENTOS.EMPNIT = TIPODOCUMENTOS.EMPNIT
                    WHERE        (DOCUMENTOS.EMPNIT = @E) AND (DOCUMENTOS.CODEMBARQUE IN(" + codembarque + ")) AND (TIPODOCUMENTOS.TIPODOC = 'FAC') AND (DOCPRODUCTOS.TIPOPRECIO<>'P')", cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                'cmd.Parameters.AddWithValue("@C", codembarque)
                Dim da As New SqlDataAdapter
                da.SelectCommand = cmd
                da.Fill(tbl)

            Catch ex As Exception
                GlobalDesError = ex.ToString
                MsgBox("Error al cargar grid: " + ex.ToString)
            End Try
        End Using

        Return tbl

    End Function




    'INSERTA UNA RUTA DE REPARTO    
    Public Function insertRutaReparto(ByVal empnit As String, ByVal desruta As String) As Boolean

        Dim r As Boolean

        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("INSERT INTO RUTAS_REPARTO (EMPNIT, DESRUTAREPARTO) VALUES (@E,@D)", cn)
                With cmd
                    .Parameters.AddWithValue("@E", empnit)
                    .Parameters.AddWithValue("@D", desruta)
                End With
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

    'INSERTA UNA RUTA DE REPARTO    
    Public Function deleteRutaReparto(ByVal empnit As String, ByVal codruta As Integer) As Boolean

        Dim r As Boolean

        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("DELETE FROM RUTAS_REPARTO WHERE EMPNIT=@E AND CODRUTAREPARTO=@C", cn)
                With cmd
                    .Parameters.AddWithValue("@E", empnit)
                    .Parameters.AddWithValue("@C", codruta)
                End With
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


    'OBTIENE LA TABLA DE RUTAS DE REPARTO
    Public Function tblRutasReparto(ByVal empnit As String) As DataTable

        Dim tbl As New DSGeneral.tblRutasRepartoDataTable


        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("SELECT CODRUTAREPARTO, DESRUTAREPARTO FROM RUTAS_REPARTO WHERE EMPNIT=@E ORDER BY DESRUTAREPARTO", cn)
                cmd.Parameters.AddWithValue("@E", empnit)
                Dim da As New SqlDataAdapter
                da.SelectCommand = cmd
                da.Fill(tbl)

            Catch ex As Exception
                tbl = Nothing
            End Try

        End Using

        Return tbl

    End Function


#Region " ** REPORTES DE EMBARQUES ** "

    Public Function tblRptPedidosVendedor(ByVal fechaInicial As Date, ByVal fechaFinal As Date) As DataTable

        Dim tbl As New DataTable

        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("SELECT EMPLEADOS.NOMEMPLEADO AS NOMVEN, COUNT(DOCUMENTOS.CODDOC) AS PEDIDOS
                        FROM            DOCUMENTOS LEFT OUTER JOIN
                         EMPLEADOS ON DOCUMENTOS.CODVEN = EMPLEADOS.CODEMPLEADO AND DOCUMENTOS.EMPNIT = EMPLEADOS.EMPNIT LEFT OUTER JOIN
                         TIPODOCUMENTOS ON DOCUMENTOS.CODDOC = TIPODOCUMENTOS.CODDOC AND DOCUMENTOS.EMPNIT = TIPODOCUMENTOS.EMPNIT
                        WHERE        (TIPODOCUMENTOS.TIPODOC = 'FAC') AND (DOCUMENTOS.STATUS <> 'A') AND (DOCUMENTOS.FECHA BETWEEN @FI AND @FF)
                        GROUP BY EMPLEADOS.NOMEMPLEADO, DOCUMENTOS.EMPNIT
                        HAVING        (DOCUMENTOS.EMPNIT = @E)", cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@FI", fechaInicial)
                cmd.Parameters.AddWithValue("@FF", fechaFinal)
                Dim da As New SqlDataAdapter
                da.SelectCommand = cmd
                da.Fill(tbl)
            Catch ex As Exception
                tbl = Nothing
            End Try
        End Using

        Return tbl

    End Function

#End Region


    Public Function getDevolucionesPicking(ByVal codembarque As String) As Double
        Dim result As Double = 0

        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("SELECT SUM(DOCUMENTOS.TOTALPRECIO) AS TOTALDEV
                                        FROM DOCUMENTOS LEFT OUTER JOIN
                                        TIPODOCUMENTOS ON DOCUMENTOS.CODDOC = TIPODOCUMENTOS.CODDOC AND DOCUMENTOS.EMPNIT = TIPODOCUMENTOS.EMPNIT
                                        WHERE (DOCUMENTOS.STATUS <> 'A') AND (DOCUMENTOS.EMPNIT = @E) AND (DOCUMENTOS.CODEMBARQUE = @C) AND (TIPODOCUMENTOS.TIPODOC='DEV')", cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@C", codembarque)
                Dim dr As SqlDataReader = cmd.ExecuteReader
                dr.Read()
                If dr.HasRows = True Then
                    result = CType(dr(0), Double)
                Else
                    result = 0
                End If

            Catch ex As Exception
                DesError = ex.ToString
                result = 0
            End Try
        End Using

        Return result

    End Function


    Public Function getPedidosPicking(ByVal codembarque As String) As Double
        Dim result As Double = 0

        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("SELECT COUNT(DOCUMENTOS.CODDOC) AS PEDIDOS
                                        FROM DOCUMENTOS LEFT OUTER JOIN
                                        TIPODOCUMENTOS ON DOCUMENTOS.CODDOC = TIPODOCUMENTOS.CODDOC AND DOCUMENTOS.EMPNIT = TIPODOCUMENTOS.EMPNIT
                                        WHERE (DOCUMENTOS.STATUS <> 'A') AND (DOCUMENTOS.EMPNIT = @E) AND (DOCUMENTOS.CODEMBARQUE = @C) AND (TIPODOCUMENTOS.TIPODOC='FAC')", cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@C", codembarque)
                Dim dr As SqlDataReader = cmd.ExecuteReader
                dr.Read()
                If dr.HasRows = True Then
                    result = CType(dr(0), Double)
                Else
                    result = 0
                End If

            Catch ex As Exception
                DesError = ex.ToString
                result = 0
            End Try
        End Using

        Return result

    End Function


    Public Function getVentasPicking(ByVal codembarque As String) As Double
        Dim result As Double = 0

        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("SELECT SUM(DOCUMENTOS.TOTALPRECIO) AS TOTALDEV
                                        FROM DOCUMENTOS LEFT OUTER JOIN
                                        TIPODOCUMENTOS ON DOCUMENTOS.CODDOC = TIPODOCUMENTOS.CODDOC AND DOCUMENTOS.EMPNIT = TIPODOCUMENTOS.EMPNIT
                                        WHERE (DOCUMENTOS.STATUS <> 'A') AND (DOCUMENTOS.EMPNIT = @E) AND (DOCUMENTOS.CODEMBARQUE = @C) AND (TIPODOCUMENTOS.TIPODOC='FAC')", cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@C", codembarque)
                Dim dr As SqlDataReader = cmd.ExecuteReader
                dr.Read()
                If dr.HasRows = True Then
                    result = CType(dr(0), Double)
                Else
                    result = 0
                End If

            Catch ex As Exception
                DesError = ex.ToString
                result = 0
            End Try
        End Using

        Return result

    End Function


    Public Function putVendedor(ByVal coddoc As String, ByVal inicial As Double, ByVal final As Double, ByVal codven As Integer, ByVal finicial As Date, ByVal ffinal As Date) As Boolean

        Dim r As Boolean

        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                'Dim cmd As New SqlCommand("UPDATE DOCUMENTOS SET CODVEN=@C WHERE EMPNIT=@E AND CODDOC=@D AND CORRELATIVO BETWEEN @I AND @F", cn)
                Dim cmd As New SqlCommand("UPDATE DOCUMENTOS 
                                        SET CODVEN=@C 
                                            WHERE 
                                                EMPNIT=@E AND 
                                                CODDOC=@D AND 
                                                CORRELATIVO BETWEEN @I AND @F AND
                                                FECHA BETWEEN @FI AND @FF", cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@C", codven)
                cmd.Parameters.AddWithValue("@D", coddoc)
                cmd.Parameters.AddWithValue("@I", inicial)
                cmd.Parameters.AddWithValue("@F", final)
                cmd.Parameters.AddWithValue("@FI", finicial)
                cmd.Parameters.AddWithValue("@FF", ffinal)
                cmd.ExecuteNonQuery()
                r = True

                Call Form1.EnviarNotificacionesEmail(0, "ARES te informa: Vendedor Asignado a facturas", "El usuario " & GlobalNomUsuario & String.Format(" ha asignado las facturas del {0} al {1} con el vendedor {2}", inicial.ToString, final.ToString, codven.ToString))

            Catch ex As Exception
                DesError = ex.ToString
                r = False
            End Try
        End Using

        Return r

    End Function


    Public Function putEmbarque(ByVal coddoc As String, ByVal inicial As Double, ByVal final As Double, ByVal codembarque As String, ByVal finicial As Date, ByVal ffinal As Date) As Boolean
        Dim r As Boolean

        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                'Dim cmd As New SqlCommand("UPDATE DOCUMENTOS SET CODEMBARQUE=@C WHERE EMPNIT=@E AND CODDOC=@D AND CORRELATIVO BETWEEN @I AND @F", cn)
                Dim cmd As New SqlCommand("UPDATE DOCUMENTOS 
                                        SET CODEMBARQUE=@C 
                                        WHERE 
                                            EMPNIT=@E AND 
                                            CODDOC=@D AND 
                                            CORRELATIVO BETWEEN @I AND @F AND
                                            FECHA  BETWEEN @FI AND @FF ", cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@C", codembarque)
                cmd.Parameters.AddWithValue("@D", coddoc)
                cmd.Parameters.AddWithValue("@I", inicial)
                cmd.Parameters.AddWithValue("@F", final)
                cmd.Parameters.AddWithValue("@FI", finicial)
                cmd.Parameters.AddWithValue("@FF", ffinal)
                cmd.ExecuteNonQuery()
                r = True

                Call Form1.EnviarNotificacionesEmail(0, "ARES te informa: Picking Asignado a facturas", "El usuario " & GlobalNomUsuario & String.Format(" ha asignado las facturas del {0} al {1} con el embarque {2}", inicial.ToString, final.ToString, codembarque.ToString))

            Catch ex As Exception
                DesError = ex.ToString
                r = False
            End Try
        End Using

        Return r

    End Function

    Public Function tblListaFacturas(ByVal coddoc As String, ByVal finicial As Date, ByVal ffinal As Date) As DataTable

        Dim tbl As New DataTable


        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim SQLOLD As String = "SELECT DOCUMENTOS.FECHA, DOCUMENTOS.CODDOC, DOCUMENTOS.CORRELATIVO, DOCUMENTOS.DOC_NIT AS NIT, DOCUMENTOS.DOC_NOMCLIE AS CLIENTE, DOCUMENTOS.DOC_DIRCLIE AS DIRECCION, 
                         DOCUMENTOS.TOTALPRECIO AS IMPORTE, DOCUMENTOS.CODVEN, EMPLEADOS.NOMEMPLEADO AS VENDEDOR, DOCUMENTOS.CODEMBARQUE AS EMBARQUE, DOCUMENTOS.STATUS AS ST
                        FROM DOCUMENTOS LEFT OUTER JOIN
                         EMPLEADOS ON DOCUMENTOS.EMPNIT = EMPLEADOS.EMPNIT AND DOCUMENTOS.CODVEN = EMPLEADOS.CODEMPLEADO
                        WHERE (DOCUMENTOS.EMPNIT = @E) AND (DOCUMENTOS.CODDOC = @D) AND (DOCUMENTOS.FECHA BETWEEN @FI AND @FF)"

                Dim sql As String = "SELECT        DOCUMENTOS.FECHA, DOCUMENTOS.CODDOC, DOCUMENTOS.CORRELATIVO, 
            DOCUMENTOS.DOC_NIT AS NIT, DOCUMENTOS.DOC_NOMCLIE AS CLIENTE,CONCAT(MUNICIPIOS.DESMUNICIPIO,'-',DOCUMENTOS.DOC_DIRCLIE) AS DIRECCION, 
                         DOCUMENTOS.TOTALPRECIO AS IMPORTE, DOCUMENTOS.CODVEN, EMPLEADOS.NOMEMPLEADO AS VENDEDOR, DOCUMENTOS.CODEMBARQUE AS EMBARQUE, DOCUMENTOS.STATUS AS ST
FROM            DOCUMENTOS LEFT OUTER JOIN
                         CLIENTES ON DOCUMENTOS.EMPNIT = CLIENTES.EMPNIT AND DOCUMENTOS.CODCLIENTE = CLIENTES.CODCLIENTE LEFT OUTER JOIN
                         MUNICIPIOS ON CLIENTES.CODMUNICIPIO = MUNICIPIOS.CODMUNICIPIO LEFT OUTER JOIN
                         EMPLEADOS ON DOCUMENTOS.EMPNIT = EMPLEADOS.EMPNIT AND DOCUMENTOS.CODVEN = EMPLEADOS.CODEMPLEADO
WHERE        (DOCUMENTOS.EMPNIT = @E) AND (DOCUMENTOS.CODDOC = @D) AND (DOCUMENTOS.FECHA BETWEEN @FI AND @FF)"

                Dim cmd As New SqlCommand(sql, cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@D", coddoc)
                cmd.Parameters.AddWithValue("@FI", finicial)
                cmd.Parameters.AddWithValue("@FF", ffinal)

                Dim da As New SqlDataAdapter
                da.SelectCommand = cmd
                da.Fill(tbl)


            Catch ex As Exception
                DesError = ex.ToString
                MsgBox(ex.ToString)
                tbl = Nothing
            End Try

        End Using

        Return tbl

    End Function


    Public Function tblListaFacturasFEL(ByVal finicial As Date, ByVal ffinal As Date, ByVal filtro As String) As DataTable

        Dim tbl As New DataTable
        Dim sqlfiltro As String = ""
        If filtro = "T" Then
            sqlfiltro = ""
        Else
            sqlfiltro = " And (DOCUMENTOS.STATUS='" + filtro + "')"
        End If


        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If




                Dim sql2 As String = "
                SELECT DOCUMENTOS.FECHA, 
			            DOCUMENTOS.CODDOC, 
                        DOCUMENTOS.CORRELATIVO, 
			            ISNULL(CLIENTES.NIT, 'CF') AS NIT, 
			            ISNULL(CLIENTES.NOMBRECLIENTE,ISNULL(CLIENTES.NEGOCIO,'CONSUMIDOR FINAL')) AS CLIENTE,  
			            CONCAT(DOCUMENTOS.DOC_DIRCLIE, ',',MUNICIPIOS.DESMUNICIPIO) AS DIRECCION, 
			            DOCUMENTOS.TOTALPRECIO AS IMPORTE, 
			            DOCUMENTOS.CODVEN, 
			            EMPLEADOS.NOMEMPLEADO AS VENDEDOR, DOCUMENTOS.CODEMBARQUE AS EMBARQUE, 
                        DOCUMENTOS.STATUS AS ST, 
                        DOCUMENTOS.FEL_UUDI, 
                        DOCUMENTOS.FEL_FECHA, 
                        DOCUMENTOS.FEL_SERIE, 
                        DOCUMENTOS.FEL_NUMERO,
                        DOCUMENTOS.CONCRE,
                        DOCUMENTOS.OBS AS OBSERVACIONES
                    FROM DOCUMENTOS LEFT OUTER JOIN
                         TIPODOCUMENTOS ON DOCUMENTOS.CODDOC = TIPODOCUMENTOS.CODDOC AND DOCUMENTOS.EMPNIT = TIPODOCUMENTOS.EMPNIT LEFT OUTER JOIN
                         CLIENTES ON DOCUMENTOS.EMPNIT = CLIENTES.EMPNIT AND DOCUMENTOS.CODCLIENTE = CLIENTES.CODCLIENTE LEFT OUTER JOIN
                         MUNICIPIOS ON CLIENTES.CODMUNICIPIO = MUNICIPIOS.CODMUNICIPIO LEFT OUTER JOIN
                         EMPLEADOS ON DOCUMENTOS.EMPNIT = EMPLEADOS.EMPNIT AND DOCUMENTOS.CODVEN = EMPLEADOS.CODEMPLEADO
                    WHERE (DOCUMENTOS.EMPNIT = @E) 
                        AND (DOCUMENTOS.FECHA BETWEEN @FI AND @FF) 
                        AND (TIPODOCUMENTOS.TIPODOC = 'FAC')" + sqlfiltro

                Dim sql As String = "
                SELECT DOCUMENTOS.FECHA, 
			            DOCUMENTOS.CODDOC, 
                        DOCUMENTOS.CORRELATIVO, 
			            ISNULL(CLIENTES.NIT, 'CF') AS NIT, 
			            ISNULL(CLIENTES.NOMBRECLIENTE,ISNULL(CLIENTES.NEGOCIO,'CONSUMIDOR FINAL')) AS CLIENTE,  
			            CONCAT(CLIENTES.DIRCLIENTE, ',',MUNICIPIOS.DESMUNICIPIO) AS DIRECCION, 
			            DOCUMENTOS.TOTALPRECIO AS IMPORTE, 
			            DOCUMENTOS.CODVEN, 
			            EMPLEADOS.NOMEMPLEADO AS VENDEDOR, 
                        DOCUMENTOS.CODEMBARQUE AS EMBARQUE, 
                        DOCUMENTOS.STATUS AS ST, 
                        DOCUMENTOS.FEL_UUDI, 
                        DOCUMENTOS.FEL_FECHA, 
                        DOCUMENTOS.FEL_SERIE, 
                        DOCUMENTOS.FEL_NUMERO,
                        DOCUMENTOS.CONCRE,
                        DOCUMENTOS.OBS AS OBSERVACIONES
                    FROM DOCUMENTOS LEFT OUTER JOIN
                         TIPODOCUMENTOS ON DOCUMENTOS.CODDOC = TIPODOCUMENTOS.CODDOC AND DOCUMENTOS.EMPNIT = TIPODOCUMENTOS.EMPNIT LEFT OUTER JOIN
                         CLIENTES ON DOCUMENTOS.EMPNIT = CLIENTES.EMPNIT AND DOCUMENTOS.CODCLIENTE = CLIENTES.CODCLIENTE LEFT OUTER JOIN
                         MUNICIPIOS ON CLIENTES.CODMUNICIPIO = MUNICIPIOS.CODMUNICIPIO LEFT OUTER JOIN
                         EMPLEADOS ON DOCUMENTOS.EMPNIT = EMPLEADOS.EMPNIT AND DOCUMENTOS.CODVEN = EMPLEADOS.CODEMPLEADO
                    WHERE (DOCUMENTOS.EMPNIT = @E) 
                        AND (DOCUMENTOS.FECHA BETWEEN @FI AND @FF) 
                        AND (TIPODOCUMENTOS.TIPODOC = 'FAC')" + sqlfiltro

                Dim cmd As New SqlCommand(sql, cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@FI", finicial)
                cmd.Parameters.AddWithValue("@FF", ffinal)

                Dim da As New SqlDataAdapter
                da.SelectCommand = cmd
                da.Fill(tbl)


            Catch ex As Exception
                DesError = ex.ToString
                MsgBox(ex.ToString)
                tbl = Nothing
            End Try

        End Using

        Return tbl

    End Function

    Public Function getConteoFEL(ByVal finicial As Date, ByVal ffinal As Date) As DataTable

        Dim tbl As New DataTable


        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If


                Dim sql As String = "SELECT DOCUMENTOS.FECHA,
                            DOCUMENTOS.CODDOC, 
                            DOCUMENTOS.CORRELATIVO, 
                            ISNULL(CLIENTES.NIT,'CF') AS NIT, 
                            DOCUMENTOS.DOC_NOMCLIE AS CLIENTE, 
                            CONCAT(DOCUMENTOS.DOC_DIRCLIE, ',', MUNICIPIOS.DESMUNICIPIO) AS DIRECCION, 
                            DOCUMENTOS.TOTALPRECIO AS IMPORTE, 
                            DOCUMENTOS.CODVEN, 
                            EMPLEADOS.NOMEMPLEADO AS VENDEDOR, 
                            DOCUMENTOS.CODEMBARQUE AS EMBARQUE, 
                            DOCUMENTOS.STATUS AS ST, 
                            DOCUMENTOS.FEL_UUDI, 
                            DOCUMENTOS.FEL_FECHA, 
                            DOCUMENTOS.FEL_SERIE, 
                            DOCUMENTOS.FEL_NUMERO
                    FROM DOCUMENTOS LEFT OUTER JOIN
                         TIPODOCUMENTOS ON DOCUMENTOS.CODDOC = TIPODOCUMENTOS.CODDOC AND DOCUMENTOS.EMPNIT = TIPODOCUMENTOS.EMPNIT LEFT OUTER JOIN
                         CLIENTES ON DOCUMENTOS.EMPNIT = CLIENTES.EMPNIT AND DOCUMENTOS.CODCLIENTE = CLIENTES.CODCLIENTE LEFT OUTER JOIN
                         MUNICIPIOS ON CLIENTES.CODMUNICIPIO = MUNICIPIOS.CODMUNICIPIO LEFT OUTER JOIN
                         EMPLEADOS ON DOCUMENTOS.EMPNIT = EMPLEADOS.EMPNIT AND DOCUMENTOS.CODVEN = EMPLEADOS.CODEMPLEADO
                    WHERE (DOCUMENTOS.EMPNIT = @E) AND (DOCUMENTOS.FECHA BETWEEN @FI AND @FF) AND (TIPODOCUMENTOS.TIPODOC = 'FAC')"

                Dim cmd As New SqlCommand(sql, cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@FI", finicial)
                cmd.Parameters.AddWithValue("@FF", ffinal)

                Dim da As New SqlDataAdapter
                da.SelectCommand = cmd
                da.Fill(tbl)


            Catch ex As Exception
                DesError = ex.ToString
                MsgBox(ex.ToString)
                tbl = Nothing
            End Try

        End Using

        Return tbl

    End Function



    Public Function verifyEmbarque(ByVal codigo As String) As Boolean
        Dim r As Boolean

        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If


                Dim cmd As New SqlCommand("SELECT CODEMBARQUE FROM EMBARQUES WHERE EMPNIT=@E AND CODEMBARQUE=@C", cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@C", codigo)
                Dim dr As SqlDataReader = cmd.ExecuteReader
                dr.Read()
                If dr.HasRows = True Then
                    r = True
                Else
                    r = False
                End If


            Catch ex As Exception

                DesError = ex.ToString
                r = False

            End Try

        End Using

        Return r
    End Function

    Public Function insertEmbarque(ByVal codigo As String, ByVal descripcion As String, ByVal codrep As Integer, ByVal fecha As Date, ByVal auxiliar As String) As Boolean
        Dim r As Boolean

        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If


                Dim cmd As New SqlCommand("INSERT INTO EMBARQUES (EMPNIT,CODEMBARQUE, DESCRIPCION, CODREP, FECHA, FINALIZADO, ANIO, MES, USUARIOCREADO, AUX_REPARTIDOR) 
                                VALUES (@E,@COD,@DES,@R,@F,'NO',@A, @M, @USUARIO, @AUX)", cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@COD", codigo)
                cmd.Parameters.AddWithValue("@DES", descripcion)
                cmd.Parameters.AddWithValue("@R", codrep)
                cmd.Parameters.AddWithValue("@F", fecha)
                cmd.Parameters.AddWithValue("@A", fecha.Year)
                cmd.Parameters.AddWithValue("@M", fecha.Month)
                cmd.Parameters.AddWithValue("@AUX", auxiliar)
                cmd.Parameters.AddWithValue("@USUARIO", GlobalNomUsuario)
                cmd.ExecuteNonQuery()

                r = True

            Catch ex As Exception

                DesError = ex.ToString
                r = False

            End Try

        End Using

        Return r

    End Function

    Public Function editEmbarque(ByVal codigo As String, ByVal descripcion As String, ByVal codrep As Integer, ByVal fecha As Date, ByVal auxiliar As String) As Boolean

        Dim r As Boolean

        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If


                Dim cmd As New SqlCommand("UPDATE EMBARQUES SET 
                                                DESCRIPCION=@DES, CODREP=@R, 
                                                FECHA=@F, AUX_REPARTIDOR=@AUX 
                                            WHERE EMPNIT=@E AND CODEMBARQUE=@COD", cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@COD", codigo)
                cmd.Parameters.AddWithValue("@DES", descripcion)
                cmd.Parameters.AddWithValue("@R", codrep)
                cmd.Parameters.AddWithValue("@AUX", auxiliar)
                cmd.Parameters.AddWithValue("@F", fecha)
                cmd.ExecuteNonQuery()

                r = True

            Catch ex As Exception

                DesError = ex.ToString
                r = False

            End Try

        End Using

        Return r

    End Function



    Public Function finalizarEmbarque(ByVal codigo As String, ByVal fecha As Date,
                                       ByVal ventas As Double, ByVal devoluciones As Double,
                                      ByVal liquidar As Double, ByVal reportado As Double,
                                      ByVal totalpedidos As Integer, ByVal creditos As Double,
                                      ByVal obs As String) As Boolean
        Dim r As Boolean

        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("UPDATE EMBARQUES SET 
            FINALIZADO = 'SI', FECHAFINALIZADO=@FECHAF, TOTALVENTA=@VENTAS, 
            TOTALDEVOLUCIONES=@DEVOLUCIONES, 
            TOTALGASTOS=@GASTOS, ALIQUIDAR=@LIQUIDAR, 
            TOTALREPORTADO=@REPORTADO, DIFERENCIA=@DIFERENCIA, USUARIOFINALIZADO=@USUARIOF,
            CANTIDADDOCUMENTOS=@PEDIDOS, TOTALCREDITO=@CREDITO,
            OBS=@OBS
            WHERE EMPNIT=@E AND CODEMBARQUE=@COD", cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@COD", codigo)

                cmd.Parameters.AddWithValue("@FECHAF", fecha)
                cmd.Parameters.AddWithValue("@VENTAS", ventas)
                cmd.Parameters.AddWithValue("@DEVOLUCIONES", devoluciones)
                cmd.Parameters.AddWithValue("@GASTOS", 0)
                cmd.Parameters.AddWithValue("@LIQUIDAR", liquidar)
                cmd.Parameters.AddWithValue("@REPORTADO", reportado)
                cmd.Parameters.AddWithValue("@DIFERENCIA", reportado - liquidar)
                cmd.Parameters.AddWithValue("@USUARIOF", GlobalNomUsuario)
                cmd.Parameters.AddWithValue("@PEDIDOS", totalpedidos)
                cmd.Parameters.AddWithValue("@CREDITO", creditos)
                cmd.Parameters.AddWithValue("@OBS", obs)


                cmd.ExecuteNonQuery()

                r = True

            Catch ex As Exception
                GlobalDesError = ex.ToString
                DesError = ex.ToString
                r = False

            End Try

        End Using

        Return r

    End Function

    Public Function habilitarEmbarque(ByVal codigo As String) As Boolean
        Dim r As Boolean

        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("UPDATE EMBARQUES SET FINALIZADO='NO' WHERE EMPNIT=@E AND CODEMBARQUE=@COD", cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@COD", codigo)

                cmd.ExecuteNonQuery()

                r = True

            Catch ex As Exception
                GlobalDesError = ex.ToString
                DesError = ex.ToString
                r = False

            End Try

        End Using

        Return r

    End Function

    Public Function verify_movimientos_embarques(ByVal codigo As String) As Boolean
        Dim r As Boolean

        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("SELECT CODEMBARQUE 
                                            FROM DOCUMENTOS 
                                        WHERE EMPNIT=@E AND CODEMBARQUE=@COD AND STATUS<>'A';", cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@COD", codigo)
                Dim dr As SqlDataReader = cmd.ExecuteReader
                dr.Read()
                If dr.HasRows = True Then
                    r = True
                Else
                    r = False
                End If

            Catch ex As Exception
                GlobalDesError = ex.ToString
                DesError = ex.ToString
                r = False
            End Try

        End Using

        Return r

    End Function


    Public Function eliminarEmbarque(ByVal codigo As String) As Boolean
        Dim r As Boolean

        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("DELETE FROM EMBARQUES WHERE EMPNIT=@E AND CODEMBARQUE=@COD", cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@COD", codigo)



                cmd.ExecuteNonQuery()

                r = True

            Catch ex As Exception
                GlobalDesError = ex.ToString
                DesError = ex.ToString
                r = False



            End Try

        End Using

        Return r

    End Function


    Public Function tblEmbarquesFechas(ByVal finicial As Date, ByVal ffinal As Date) As DataTable
        Dim tbl As New DataTable
        With tbl.Columns
            .Add("CODEMBARQUE", GetType(String))
            .Add("DESCRIPCION", GetType(String))
            .Add("CODDES", GetType(String))
        End With

        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("SELECT CODEMBARQUE, DESCRIPCION FROM EMBARQUES
                                        WHERE (EMPNIT = @E) AND (FINALIZADO = 'NO') AND (FECHA BETWEEN @FI AND @FF)", cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@FI", finicial)
                cmd.Parameters.AddWithValue("@FF", ffinal)
                Dim strTodos As String = ""
                Dim dr As SqlDataReader = cmd.ExecuteReader
                Do While dr.Read
                    tbl.Rows.Add(New Object() {
                               dr(0).ToString, dr(1).ToString, dr(0).ToString
                     })
                    strTodos = strTodos + "'" + dr(0).ToString + "',"
                Loop

                strTodos = strTodos.TrimEnd(CChar(","))


                tbl.Rows.Add(New Object() {strTodos, "TODOS LOS PICKING", "TODOS LOS PICKING"})
                tbl.Rows.Add(New Object() {"", "SIN EMBARQUE", "SIN EMBARQUE"})

                'Dim da As New SqlDataAdapter
                'da.SelectCommand = cmd
                'da.Fill(tbl)


            Catch ex As Exception
                DesError = ex.ToString
                tbl = Nothing
                MsgBox(ex.ToString)
            End Try

        End Using

        Return tbl

    End Function

    Public Function tblEmbarquesPendientes(ByVal mes As Integer, ByVal anio As Integer) As DataTable

        Dim tbl As New DataSet1.tblEmbarquesDataTable

        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("SELECT 
                                            EMBARQUES.CODEMBARQUE, 
                                            EMBARQUES.DESCRIPCION, 
                                            EMBARQUES.CODREP AS CODREPARTIDOR, 
                                            REPARTIDORES.DESREP AS NOMEMPLEADO, 
                                            EMBARQUES.FECHA, 
                                            CONCAT(EMBARQUES.CODEMBARQUE, '-',EMBARQUES.DESCRIPCION) AS DESEMBARQUE, 
                                            AUX_REPARTIDOR
                                        FROM EMBARQUES LEFT OUTER JOIN REPARTIDORES ON EMBARQUES.CODREP = REPARTIDORES.CODREP AND EMBARQUES.EMPNIT = REPARTIDORES.EMPNIT
                                        WHERE (EMBARQUES.EMPNIT = @E) AND (EMBARQUES.FINALIZADO = 'NO') AND (EMBARQUES.MES=@M) AND (EMBARQUES.ANIO=@A)
                                        ORDER BY EMBARQUES.CODEMBARQUE", cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@M", mes)
                cmd.Parameters.AddWithValue("@A", anio)
                Dim da As New SqlDataAdapter
                da.SelectCommand = cmd
                da.Fill(tbl)


            Catch ex As Exception
                DesError = ex.ToString
                tbl = Nothing
            End Try

        End Using

        Return tbl
    End Function


    Public Function tblEmbarquesPendientesTodos() As DataTable

        Dim tbl As New DataSet1.tblEmbarquesDataTable

        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("SELECT EMBARQUES.CODEMBARQUE, EMBARQUES.DESCRIPCION, EMBARQUES.CODREP AS CODREPARTIDOR, REPARTIDORES.DESREP AS NOMEMPLEADO, EMBARQUES.FECHA, CONCAT(EMBARQUES.CODEMBARQUE, '-',EMBARQUES.DESCRIPCION) AS DESEMBARQUE, EMBARQUES.FECHA, ISNULL(EMBARQUES.TOTALVENTA,0) AS TOTALVENTA
                                        FROM EMBARQUES LEFT OUTER JOIN REPARTIDORES ON EMBARQUES.CODREP = REPARTIDORES.CODREP AND EMBARQUES.EMPNIT = REPARTIDORES.EMPNIT
                                        WHERE (EMBARQUES.EMPNIT = @E) AND (EMBARQUES.FINALIZADO = 'NO')
                                        ORDER BY EMBARQUES.FECHA", cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)

                Dim da As New SqlDataAdapter
                da.SelectCommand = cmd
                da.Fill(tbl)


            Catch ex As Exception
                DesError = ex.ToString
                tbl = Nothing
            End Try

        End Using

        Return tbl
    End Function



    Public Function tblEmbarquesFinalizados(ByVal mes As Integer, ByVal anio As Integer) As DataTable
        'Dim tbl As New DataSet1.tblEmbarquesDataTable
        Dim tbl As New DataTable
        With tbl.Columns
            .Add("CODEMBARQUE", GetType(String))
            .Add("DESCRIPCION", GetType(String))
            .Add("CODREPARTIDOR", GetType(Integer))
            .Add("NOMEMPLEADO", GetType(String))
            .Add("FECHA", GetType(Date))
            .Add("DESEMBARQUE", GetType(String))
            .Add("TOTALVENTA", GetType(String))
            .Add("AUX_REPARTIDOR", GetType(String))
        End With

        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("SELECT EMBARQUES.CODEMBARQUE, 
                                        EMBARQUES.DESCRIPCION, 
                                        EMBARQUES.CODREP AS CODREPARTIDOR, 
                                        REPARTIDORES.DESREP AS NOMEMPLEADO, 
                                        EMBARQUES.FECHA, 
                                        CONCAT(EMBARQUES.CODEMBARQUE, '-',EMBARQUES.DESCRIPCION) AS DESEMBARQUE, 
                                        ISNULL(EMBARQUES.TOTALVENTA,0) AS TOTALVENTA, AUX_REPARTIDOR
                                        FROM EMBARQUES LEFT OUTER JOIN REPARTIDORES ON EMBARQUES.CODREP = REPARTIDORES.CODREP AND EMBARQUES.EMPNIT = REPARTIDORES.EMPNIT
                                        WHERE (EMBARQUES.EMPNIT = @E) AND (EMBARQUES.FINALIZADO = 'SI') AND (EMBARQUES.MES=@M) AND (EMBARQUES.ANIO=@A)", cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@M", mes)
                cmd.Parameters.AddWithValue("@A", anio)
                'Dim da As New SqlDataAdapter
                'da.SelectCommand = cmd
                'da.Fill(tbl)
                Dim dr As SqlDataReader = cmd.ExecuteReader
                Do While dr.Read
                    tbl.Rows.Add(New Object() {
                          dr(0),'codembarque
                               dr(1),'descripcion
                               dr(2),'codrepartidor
                               dr(3),'nomempleado
                               dr(4), 'fecha
                               dr(5), 'desembarque
                               FormatCurrency(FormatNumber(dr(6), 2)), 'totalventa,
                               dr(7) 'AUX REPARTIDOR
                    })
                Loop

            Catch ex As Exception
                DesError = ex.ToString
                MsgBox(ex.ToString)
                tbl = Nothing
            End Try

        End Using

        Return tbl
    End Function


    Public Function rptEmbarqueFinalizado(ByVal codembarque As String) As Boolean
        Dim r As Boolean
        Dim tbl As New DataSet1.tblRptEmbarqueFinalizadoDataTable

        Dim pedidos As Double
        pedidos = getTotalesPicking(codembarque, "CONTEO")


        Using cn As New SqlConnection(strSqlConectionString)
            Try


                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                'CARGA DE TOTAL DOCUMENTOS


                'CARGA DE DATOS DEL PICKING
                Dim sql As String


                sql = "SELECT EMBARQUES.CODEMBARQUE, EMBARQUES.FECHA, EMBARQUES.DESCRIPCION, REPARTIDORES.DESREP AS REPARTIDOR, EMBARQUES.TOTALVENTA, EMBARQUES.CANTIDADDOCUMENTOS, 
                         EMBARQUES.TOTALREPORTADO, EMBARQUES.DIFERENCIA, 
                        EMBARQUES.FECHAFINALIZADO, EMBARQUES.TOTALDEVOLUCIONES, 
                        EMBARQUES.TOTALGASTOS, EMBARQUES.ALIQUIDAR, 
                        EMBARQUES.TOTALCREDITO, 
                        (ISNULL(EMBARQUES.TOTALVENTA,0) - ISNULL(EMBARQUES.TOTALDEVOLUCIONES,0)) AS VENTAS_DEV,
                        ISNULL(EMBARQUES.OBS,'SN') AS OBS
                        FROM EMBARQUES LEFT OUTER JOIN
                         REPARTIDORES ON EMBARQUES.EMPNIT = REPARTIDORES.EMPNIT AND EMBARQUES.CODREP = REPARTIDORES.CODREP
                        WHERE (EMBARQUES.FINALIZADO = 'SI') AND (EMBARQUES.EMPNIT = @E) AND (EMBARQUES.CODEMBARQUE = @C)"

                Dim cmd As New SqlCommand(sql, cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@C", codembarque)

                Dim dr As SqlDataReader = cmd.ExecuteReader
                Do While dr.Read
                    tbl.Rows.Add(New Object() {
                        dr(0), 'CODEMBARQUE
                        dr(1), 'FECHA
                        dr(2), 'DESCRIPCION
                        dr(3), 'REPARTIDOR
                        dr(4), 'TOTALVENTA
                        dr(5), 'CANTIDADDOCUMENTOS
                        dr(6), 'TOTALREPORTADO
                        dr(7), 'DIFERENCIA
                        dr(8), 'FECHAFINALIZADO
                        dr(9), 'TOTALDEVOLUCIONES
                        dr(10), 'TOTALGASTOS
                        dr(11), 'ALIQUIDAR
                        dr(12), 'TOTALCREDITOS
                        dr(13),  'VENTAS-DEVOLUCIONES
                        dr(14)  'OBS
                    })
                Loop


                r = True
            Catch ex As Exception
                tbl = Nothing
                r = False

            End Try
        End Using


        Call getLoader()

        Dim report As New XtraReport
        Dim Adapter As New SqlDataAdapter
        report = New rptPickingFinalizado

        'Try
        'report.LoadLayout(Application.StartupPath + "\Reports\EMBARQUE_FINALIZADO.repx")
        'Catch ex As Exception
        'report.SaveLayout(Application.StartupPath + "\Reports\EMBARQUE_FINALIZADO.repx")
        'report.LoadLayout(Application.StartupPath + "\Reports\EMBARQUE_FINALIZADO.repx")
        'End Try

        report.DataSource = tbl
        report.DataAdapter = Adapter
        report.DataMember = "tblRptEmbarqueFinalizado"

        Dim tool As ReportPrintTool = New ReportPrintTool(report)

        report.CreateDocument()

        Call closeLoader()


        report.ShowPreview

        Return r

    End Function


    Public Function tblDocumentosProducto(ByVal codembarque As String, ByVal codprod As String) As DataTable

        Dim tbl As New DataSet1.tblDocsProductoDataTable


        Using cn As New SqlConnection(strSqlConectionString)
            Try


                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                'CARGA DE TOTAL DOCUMENTOS


                'CARGA DE DATOS DEL PICKING
                Dim sql As String


                sql = "SELECT  DOCUMENTOS.CODDOC, DOCUMENTOS.CORRELATIVO, DOCPRODUCTOS.TOTALUNIDADES AS UNIDADES
                        FROM            DOCUMENTOS LEFT OUTER JOIN
                         TIPODOCUMENTOS ON DOCUMENTOS.CODDOC = TIPODOCUMENTOS.CODDOC AND DOCUMENTOS.EMPNIT = TIPODOCUMENTOS.EMPNIT LEFT OUTER JOIN
                         DOCPRODUCTOS ON DOCUMENTOS.CORRELATIVO = DOCPRODUCTOS.CORRELATIVO AND DOCUMENTOS.CODDOC = DOCPRODUCTOS.CODDOC AND DOCUMENTOS.MES = DOCPRODUCTOS.MES AND 
                         DOCUMENTOS.ANIO = DOCPRODUCTOS.ANIO AND DOCUMENTOS.EMPNIT = DOCPRODUCTOS.EMPNIT
                        WHERE        (DOCUMENTOS.EMPNIT = @E) 
                    AND (DOCUMENTOS.CODEMBARQUE IN(" + codembarque + ")) 
                    AND (DOCUMENTOS.STATUS <> 'A') AND (DOCPRODUCTOS.CODPROD = @P) AND (TIPODOCUMENTOS.TIPODOC = 'FAC')"

                Dim cmd As New SqlCommand(sql, cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                'cmd.Parameters.AddWithValue("@C", codembarque)
                cmd.Parameters.AddWithValue("@P", codprod)
                Dim da As New SqlDataAdapter
                da.SelectCommand = cmd
                da.Fill(tbl)

            Catch ex As Exception
                tbl = Nothing
                MsgBox(ex.ToString)
            End Try
        End Using

        Return tbl

    End Function



    'OBTIENE LOS PRODUCTOS + LA EXISTENCIA DE UN EMBARQUE ESPECÍFICO
    Public Function tblEmbarqueProductos(ByVal codembarque As String) As DataTable

        Dim tbl As New DSReports.tblRptPickingDataTable

        Dim pedidos As Double
        pedidos = getTotalesPicking(codembarque, "CONTEO")


        Using cn As New SqlConnection(strSqlConectionString)
            Try


                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                'CARGA DE TOTAL DOCUMENTOS


                'CARGA DE DATOS DEL PICKING
                Dim sql As String
                Dim sqlold As String = ""
                sqlold = "SELECT  DOCPRODUCTOS.CODPROD, 
                                DOCPRODUCTOS.DESPROD, 
                                SUM(DOCPRODUCTOS.TOTALUNIDADES) AS TOTALUNIDADES, 
                                SUM(DOCPRODUCTOS.TOTALCOSTO) AS TOTALCOSTO, 
                                SUM(DOCPRODUCTOS.TOTALPRECIO) AS TOTALPRECIO, 
                                DOCUMENTOS.CODEMBARQUE, 
                                INVSALDO.SALDO AS UXC, 
                                REPARTIDORES.DESREP AS REPARTIDOR, 
                                EMBARQUES.DESCRIPCION AS DESEMBARQUE
                        FROM  DOCPRODUCTOS LEFT OUTER JOIN
                         PRODUCTOS LEFT OUTER JOIN
                         INVSALDO ON PRODUCTOS.CODPROD = INVSALDO.CODPROD AND PRODUCTOS.EMPNIT = INVSALDO.EMPNIT ON DOCPRODUCTOS.CODPROD = PRODUCTOS.CODPROD AND 
                         DOCPRODUCTOS.EMPNIT = PRODUCTOS.EMPNIT RIGHT OUTER JOIN
                         DOCUMENTOS LEFT OUTER JOIN
                         REPARTIDORES RIGHT OUTER JOIN
                         EMBARQUES ON REPARTIDORES.CODREP = EMBARQUES.CODREP AND REPARTIDORES.EMPNIT = EMBARQUES.EMPNIT ON DOCUMENTOS.EMPNIT = EMBARQUES.EMPNIT AND 
                         DOCUMENTOS.CODEMBARQUE = EMBARQUES.CODEMBARQUE ON DOCPRODUCTOS.CORRELATIVO = DOCUMENTOS.CORRELATIVO AND DOCPRODUCTOS.CODDOC = DOCUMENTOS.CODDOC AND 
                         DOCPRODUCTOS.MES = DOCUMENTOS.MES AND DOCPRODUCTOS.ANIO = DOCUMENTOS.ANIO AND DOCPRODUCTOS.EMPNIT = DOCUMENTOS.EMPNIT LEFT OUTER JOIN
                         TIPODOCUMENTOS ON DOCUMENTOS.CODDOC = TIPODOCUMENTOS.CODDOC AND DOCUMENTOS.EMPNIT = TIPODOCUMENTOS.EMPNIT
GROUP BY DOCPRODUCTOS.CODPROD, DOCPRODUCTOS.DESPROD, DOCUMENTOS.CODEMBARQUE, DOCUMENTOS.EMPNIT, TIPODOCUMENTOS.TIPODOC, REPARTIDORES.DESREP, DOCUMENTOS.STATUS, 
                         EMBARQUES.DESCRIPCION, INVSALDO.SALDO
HAVING        (DOCUMENTOS.EMPNIT = @E) AND (DOCUMENTOS.CODEMBARQUE IN(" & codembarque & ")) AND (TIPODOCUMENTOS.TIPODOC = 'FAC') AND (DOCUMENTOS.STATUS <> 'A')
ORDER BY DOCPRODUCTOS.CODPROD"

                sql = "SELECT        DOCPRODUCTOS.CODPROD, DOCPRODUCTOS.DESPROD, SUM(DOCPRODUCTOS.TOTALUNIDADES) AS TOTALUNIDADES, SUM(DOCPRODUCTOS.TOTALCOSTO) AS TOTALCOSTO, SUM(DOCPRODUCTOS.TOTALPRECIO) 
                         AS TOTALPRECIO, 'TODOS' AS CODEMBARQUE, INVSALDO.SALDO AS UXC, 'TODOS' AS REPARTIDOR, 'TODOS' AS DESEMBARQUE
                FROM   DOCPRODUCTOS LEFT OUTER JOIN
                         PRODUCTOS LEFT OUTER JOIN
                         INVSALDO ON PRODUCTOS.CODPROD = INVSALDO.CODPROD AND PRODUCTOS.EMPNIT = INVSALDO.EMPNIT ON DOCPRODUCTOS.CODPROD = PRODUCTOS.CODPROD AND 
                         DOCPRODUCTOS.EMPNIT = PRODUCTOS.EMPNIT RIGHT OUTER JOIN
                         DOCUMENTOS LEFT OUTER JOIN
                         REPARTIDORES RIGHT OUTER JOIN
                         EMBARQUES ON REPARTIDORES.CODREP = EMBARQUES.CODREP AND REPARTIDORES.EMPNIT = EMBARQUES.EMPNIT ON DOCUMENTOS.EMPNIT = EMBARQUES.EMPNIT AND 
                         DOCUMENTOS.CODEMBARQUE = EMBARQUES.CODEMBARQUE ON DOCPRODUCTOS.CORRELATIVO = DOCUMENTOS.CORRELATIVO AND DOCPRODUCTOS.CODDOC = DOCUMENTOS.CODDOC AND 
                         DOCPRODUCTOS.MES = DOCUMENTOS.MES AND DOCPRODUCTOS.ANIO = DOCUMENTOS.ANIO AND DOCPRODUCTOS.EMPNIT = DOCUMENTOS.EMPNIT LEFT OUTER JOIN
                         TIPODOCUMENTOS ON DOCUMENTOS.CODDOC = TIPODOCUMENTOS.CODDOC AND DOCUMENTOS.EMPNIT = TIPODOCUMENTOS.EMPNIT
                WHERE        (DOCUMENTOS.CODEMBARQUE  IN(" & codembarque & "))
                GROUP BY DOCPRODUCTOS.CODPROD, DOCPRODUCTOS.DESPROD, DOCUMENTOS.EMPNIT, TIPODOCUMENTOS.TIPODOC, DOCUMENTOS.STATUS, INVSALDO.SALDO, INVSALDO.ANIO, INVSALDO.MES
                HAVING        (DOCUMENTOS.EMPNIT = @E) AND (TIPODOCUMENTOS.TIPODOC = 'FAC') AND (DOCUMENTOS.STATUS <> 'A') AND (INVSALDO.ANIO = 0) AND (INVSALDO.MES = 0)
                ORDER BY DOCPRODUCTOS.CODPROD"

                Dim cmd As New SqlCommand(sql, cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                'cmd.Parameters.AddWithValue("@C", codembarque)

                Dim dr As SqlDataReader = cmd.ExecuteReader
                Do While dr.Read
                    Dim uxc As Double = Double.Parse(dr(6)) 'existencia
                    Dim totalunidades As Double = Double.Parse(dr(2))
                    Dim caj As Double = totalunidades / uxc ' fardos totales con decimales // divide total unidades entre cajas
                    Dim cajas As Double = Math.Truncate(caj) 'obtiene el entero de la division anterior para tener los fardos
                    Dim unidades As Double = caj - cajas 'quito las cajas para obtener las unidades restantes

                    Dim falt As Double = uxc 'si la existencias son negativas.. lo que falta es lo negativo
                    Dim faltan As Double = 0
                    If falt < 0 Then
                        faltan = falt
                    End If
                    tbl.Rows.Add(New Object() {
                        dr(0), 'CODPROD
                        dr(1), 'DESPROD
                        dr(2), 'TOTALUNIDADES - UNIDADES VENDIDAS
                        dr(3), 'TOTALCOSTO
                        dr(4), 'TOTALPRECIO
                        dr(5), 'CODEMBARQUE
                        dr(6), 'UXC -  EXISTENCIA
                        cajas, 'CAJAS
                        faltan, ' un, UNIDADES - DIFERENCIA (EXISTENCIA MENOS VENDIDO
                        dr(7), 'DES-EMBARQUE
                        dr(8), 'REPARTIDOR
                        pedidos 'TOTAL PEDIDOS / DOCUMENTOS
                    })
                Loop


            Catch ex As Exception
                tbl = Nothing
                MsgBox(ex.ToString)
            End Try
        End Using

        Return tbl

    End Function

    'REPORTE DE EMBARQUES PRODUCTOS
    Public Function rptEmbarqueProductosVendedor(ByVal codembarque As String, ByVal codven As Integer) As Boolean
        Dim r As Boolean
        Dim tbl As New DSReports.tblRptPickingDataTable


        Dim pedidos As Double
        pedidos = getTotalesPickingVendedor(codembarque, "CONTEO", codven)


        Using cn As New SqlConnection(strSqlConectionString)
            Try


                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                'CARGA DE TOTAL DOCUMENTOS


                'CARGA DE DATOS DEL PICKING
                Dim sql As String


                sql = "SELECT  DOCPRODUCTOS.CODPROD, 
                                DOCPRODUCTOS.DESPROD, 
                                SUM(DOCPRODUCTOS.TOTALUNIDADES) AS TOTALUNIDADES, 
                                SUM(DOCPRODUCTOS.TOTALCOSTO) AS TOTALCOSTO, 
                                SUM(DOCPRODUCTOS.TOTALPRECIO) AS TOTALPRECIO, 
                                DOCUMENTOS.CODEMBARQUE, 
                                PRODUCTOS.UXC, 
                                REPARTIDORES.DESREP AS REPARTIDOR, 
                                EMBARQUES.DESCRIPCION AS DESEMBARQUE
                    FROM  DOCUMENTOS LEFT OUTER JOIN
                         REPARTIDORES RIGHT OUTER JOIN
                         EMBARQUES ON REPARTIDORES.CODREP = EMBARQUES.CODREP AND REPARTIDORES.EMPNIT = EMBARQUES.EMPNIT ON DOCUMENTOS.EMPNIT = EMBARQUES.EMPNIT AND 
                         DOCUMENTOS.CODEMBARQUE = EMBARQUES.CODEMBARQUE LEFT OUTER JOIN
                         PRODUCTOS RIGHT OUTER JOIN
                         DOCPRODUCTOS ON PRODUCTOS.CODPROD = DOCPRODUCTOS.CODPROD AND PRODUCTOS.EMPNIT = DOCPRODUCTOS.EMPNIT ON DOCUMENTOS.CORRELATIVO = DOCPRODUCTOS.CORRELATIVO AND 
                         DOCUMENTOS.CODDOC = DOCPRODUCTOS.CODDOC AND DOCUMENTOS.MES = DOCPRODUCTOS.MES AND DOCUMENTOS.ANIO = DOCPRODUCTOS.ANIO AND 
                         DOCUMENTOS.EMPNIT = DOCPRODUCTOS.EMPNIT LEFT OUTER JOIN
                         TIPODOCUMENTOS ON DOCUMENTOS.CODDOC = TIPODOCUMENTOS.CODDOC AND DOCUMENTOS.EMPNIT = TIPODOCUMENTOS.EMPNIT
GROUP BY DOCUMENTOS.CODVEN, DOCPRODUCTOS.CODPROD, DOCPRODUCTOS.DESPROD, DOCUMENTOS.CODEMBARQUE, DOCUMENTOS.EMPNIT, PRODUCTOS.UXC, TIPODOCUMENTOS.TIPODOC, REPARTIDORES.DESREP, DOCUMENTOS.STATUS, 
                         EMBARQUES.DESCRIPCION
HAVING        (DOCUMENTOS.EMPNIT = @E) AND (DOCUMENTOS.CODEMBARQUE = @C) AND (TIPODOCUMENTOS.TIPODOC = 'FAC') AND (DOCUMENTOS.STATUS <> 'A') AND (DOCUMENTOS.CODVEN=@V)
ORDER BY DOCPRODUCTOS.CODPROD"

                Dim cmd As New SqlCommand(sql, cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@C", codembarque)
                cmd.Parameters.AddWithValue("@V", codven)

                Dim dr As SqlDataReader = cmd.ExecuteReader
                Do While dr.Read
                    Dim uxc As Double = Double.Parse(dr(6))
                    Dim totalunidades As Double = Double.Parse(dr(2))
                    Dim caj As Double = totalunidades / uxc ' fardos totales con decimales // divide total unidades entre cajas
                    Dim cajas As Double = Math.Truncate(caj) 'obtiene el entero de la division anterior para tener los fardos
                    Dim unidades As Double = caj - cajas 'quito las cajas para obtener las unidades restantes
                    Dim u As Double = unidades * uxc
                    Dim un As Double = Math.Round(u)   ' Math.Ceiling(u) 'redondea hacia arriba 'CInt(Math.Ceiling(unidades * Double.Parse(dr(6))))

                    tbl.Rows.Add(New Object() {
                        dr(0), 'CODPROD
                        dr(1), 'DESPROD
                        dr(2), 'TOTALUNIDADES
                        dr(3), 'TOTALCOSTO
                        dr(4), 'TOTALPRECIO
                        dr(5), 'CODEMBARQUE
                        dr(6), 'UXC
                        cajas, 'CAJAS
                        un, 'UNIDADES
                        dr(7), 'DES-EMBARQUE
                        dr(8), 'REPARTIDOR
                        pedidos 'TOTAL PEDIDOS / DOCUMENTOS
                    })
                Loop


                r = True
            Catch ex As Exception
                tbl = Nothing
                r = False
                MsgBox(ex.ToString)
            End Try
        End Using


        SplashScreenManager.ShowForm(Form1, GeneralWaitForm.GetType, True, True, ParentFormState.Locked)
        Dim report As New XtraReport
        Dim Adapter As New SqlDataAdapter
        report = New rptPicking

        Try
            report.LoadLayout(Application.StartupPath + "\Reports\EMBARQUE_PRODUCTOS.repx")
        Catch ex As Exception
            report.SaveLayout(Application.StartupPath + "\Reports\EMBARQUE_PRODUCTOS.repx")
            report.LoadLayout(Application.StartupPath + "\Reports\EMBARQUE_PRODUCTOS.repx")
        End Try

        report.DataSource = tbl
        report.DataAdapter = Adapter
        report.DataMember = "tblRptPicking"

        Dim tool As ReportPrintTool = New ReportPrintTool(report)

        report.CreateDocument()

        SplashScreenManager.CloseForm()

        report.ShowPreview

        Return r

    End Function


    'REPORTE DE EMBARQUES PRODUCTOS
    Public Function rptEmbarqueProductos(ByVal codembarque As String) As Boolean
        Dim r As Boolean
        Dim tbl As New DSReports.tblRptPickingDataTable

        Dim pedidos As Double
        pedidos = getTotalesPicking(codembarque, "CONTEO")


        Using cn As New SqlConnection(strSqlConectionString)
            Try


                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                'CARGA DE TOTAL DOCUMENTOS


                'CARGA DE DATOS DEL PICKING
                Dim sql As String


                sql = "SELECT  DOCPRODUCTOS.CODPROD, 
                                DOCPRODUCTOS.DESPROD, 
                                SUM(DOCPRODUCTOS.TOTALUNIDADES) AS TOTALUNIDADES, 
                                SUM(DOCPRODUCTOS.TOTALCOSTO) AS TOTALCOSTO, 
                                SUM(DOCPRODUCTOS.TOTALPRECIO) AS TOTALPRECIO, 
                                DOCUMENTOS.CODEMBARQUE, 
                                PRODUCTOS.UXC, 
                                REPARTIDORES.DESREP AS REPARTIDOR, 
                                EMBARQUES.DESCRIPCION AS DESEMBARQUE,
                                EMBARQUES.AUX_REPARTIDOR
                    FROM  DOCUMENTOS LEFT OUTER JOIN
                         REPARTIDORES RIGHT OUTER JOIN
                         EMBARQUES ON REPARTIDORES.CODREP = EMBARQUES.CODREP AND REPARTIDORES.EMPNIT = EMBARQUES.EMPNIT ON DOCUMENTOS.EMPNIT = EMBARQUES.EMPNIT AND 
                         DOCUMENTOS.CODEMBARQUE = EMBARQUES.CODEMBARQUE LEFT OUTER JOIN
                         PRODUCTOS RIGHT OUTER JOIN
                         DOCPRODUCTOS ON PRODUCTOS.CODPROD = DOCPRODUCTOS.CODPROD AND PRODUCTOS.EMPNIT = DOCPRODUCTOS.EMPNIT ON DOCUMENTOS.CORRELATIVO = DOCPRODUCTOS.CORRELATIVO AND 
                         DOCUMENTOS.CODDOC = DOCPRODUCTOS.CODDOC AND DOCUMENTOS.MES = DOCPRODUCTOS.MES AND DOCUMENTOS.ANIO = DOCPRODUCTOS.ANIO AND 
                         DOCUMENTOS.EMPNIT = DOCPRODUCTOS.EMPNIT LEFT OUTER JOIN
                         TIPODOCUMENTOS ON DOCUMENTOS.CODDOC = TIPODOCUMENTOS.CODDOC AND DOCUMENTOS.EMPNIT = TIPODOCUMENTOS.EMPNIT
                    GROUP BY DOCPRODUCTOS.CODPROD, DOCPRODUCTOS.DESPROD, DOCUMENTOS.CODEMBARQUE, DOCUMENTOS.EMPNIT, 
                        PRODUCTOS.UXC, TIPODOCUMENTOS.TIPODOC, REPARTIDORES.DESREP, DOCUMENTOS.STATUS, EMBARQUES.AUX_REPARTIDOR,
                         EMBARQUES.DESCRIPCION
                HAVING  (DOCUMENTOS.EMPNIT = @E) AND (DOCUMENTOS.CODEMBARQUE = @C) AND (TIPODOCUMENTOS.TIPODOC = 'FAC') AND (DOCUMENTOS.STATUS <> 'A')
ORDER BY DOCPRODUCTOS.CODPROD"

                Dim cmd As New SqlCommand(sql, cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@C", codembarque)

                Dim dr As SqlDataReader = cmd.ExecuteReader
                Do While dr.Read
                    Dim uxc As Double = Double.Parse(dr(6))
                    Dim totalunidades As Double = Double.Parse(dr(2))
                    Dim caj As Double = totalunidades / uxc ' fardos totales con decimales // divide total unidades entre cajas
                    Dim cajas As Double = Math.Truncate(caj) 'obtiene el entero de la division anterior para tener los fardos
                    Dim unidades As Double = caj - cajas 'quito las cajas para obtener las unidades restantes
                    Dim u As Double = unidades * uxc
                    Dim un As Double = Math.Round(u)   ' Math.Ceiling(u) 'redondea hacia arriba 'CInt(Math.Ceiling(unidades * Double.Parse(dr(6))))

                    tbl.Rows.Add(New Object() {
                        dr(0), 'CODPROD
                        dr(1), 'DESPROD
                        dr(2), 'TOTALUNIDADES
                        dr(3), 'TOTALCOSTO
                        dr(4), 'TOTALPRECIO
                        dr(5), 'CODEMBARQUE
                        dr(6), 'UXC
                        cajas, 'CAJAS
                        un, 'UNIDADES
                        dr(7), 'DES-EMBARQUE
                        dr(8), 'REPARTIDOR
                        pedidos, 'TOTAL PEDIDOS / DOCUMENTOS
                        dr("AUX_REPARTIDOR").ToString  '
                    })
                Loop


                r = True
            Catch ex As Exception
                tbl = Nothing
                r = False
                MsgBox(ex.ToString)
            End Try
        End Using


        SplashScreenManager.ShowForm(Form1, GeneralWaitForm.GetType, True, True, ParentFormState.Locked)
        Dim report As New XtraReport
        Dim Adapter As New SqlDataAdapter
        report = New rptPicking

        Try
            report.LoadLayout(Application.StartupPath + "\Reports\EMBARQUE_PRODUCTOS.repx")
        Catch ex As Exception
            report.SaveLayout(Application.StartupPath + "\Reports\EMBARQUE_PRODUCTOS.repx")
            report.LoadLayout(Application.StartupPath + "\Reports\EMBARQUE_PRODUCTOS.repx")
        End Try

        report.DataSource = tbl
        report.DataAdapter = Adapter
        report.DataMember = "tblRptPicking"

        Dim tool As ReportPrintTool = New ReportPrintTool(report)

        report.CreateDocument()

        SplashScreenManager.CloseForm()

        report.ShowPreview

        Return r

    End Function


    'REPORTE DE EMBARQUES PRODUCTOS
    Public Function rptEmbarqueProductosDevoluciones(ByVal codembarque As String) As Boolean
        Dim r As Boolean
        Dim tbl As New DSReports.tblRptPickingDataTable

        Dim pedidos As Double
        pedidos = getTotalesPickingDevoluciones(codembarque, "CONTEO")


        Using cn As New SqlConnection(strSqlConectionString)
            Try


                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                'CARGA DE TOTAL DOCUMENTOS


                'CARGA DE DATOS DEL PICKING
                Dim sql As String


                sql = "SELECT  DOCPRODUCTOS.CODPROD, 
                                DOCPRODUCTOS.DESPROD, 
                                SUM(DOCPRODUCTOS.TOTALUNIDADES) AS TOTALUNIDADES, 
                                SUM(DOCPRODUCTOS.TOTALCOSTO) AS TOTALCOSTO, 
                                SUM(DOCPRODUCTOS.TOTALPRECIO) AS TOTALPRECIO, 
                                DOCUMENTOS.CODEMBARQUE, 
                                PRODUCTOS.UXC, 
                                REPARTIDORES.DESREP AS REPARTIDOR, 
                                EMBARQUES.DESCRIPCION AS DESEMBARQUE
                    FROM  DOCUMENTOS LEFT OUTER JOIN
                         REPARTIDORES RIGHT OUTER JOIN
                         EMBARQUES ON REPARTIDORES.CODREP = EMBARQUES.CODREP AND REPARTIDORES.EMPNIT = EMBARQUES.EMPNIT ON DOCUMENTOS.EMPNIT = EMBARQUES.EMPNIT AND 
                         DOCUMENTOS.CODEMBARQUE = EMBARQUES.CODEMBARQUE LEFT OUTER JOIN
                         PRODUCTOS RIGHT OUTER JOIN
                         DOCPRODUCTOS ON PRODUCTOS.CODPROD = DOCPRODUCTOS.CODPROD AND PRODUCTOS.EMPNIT = DOCPRODUCTOS.EMPNIT ON DOCUMENTOS.CORRELATIVO = DOCPRODUCTOS.CORRELATIVO AND 
                         DOCUMENTOS.CODDOC = DOCPRODUCTOS.CODDOC AND DOCUMENTOS.MES = DOCPRODUCTOS.MES AND DOCUMENTOS.ANIO = DOCPRODUCTOS.ANIO AND 
                         DOCUMENTOS.EMPNIT = DOCPRODUCTOS.EMPNIT LEFT OUTER JOIN
                         TIPODOCUMENTOS ON DOCUMENTOS.CODDOC = TIPODOCUMENTOS.CODDOC AND DOCUMENTOS.EMPNIT = TIPODOCUMENTOS.EMPNIT
GROUP BY DOCPRODUCTOS.CODPROD, DOCPRODUCTOS.DESPROD, DOCUMENTOS.CODEMBARQUE, DOCUMENTOS.EMPNIT, PRODUCTOS.UXC, TIPODOCUMENTOS.TIPODOC, REPARTIDORES.DESREP, DOCUMENTOS.STATUS, 
                         EMBARQUES.DESCRIPCION
HAVING        (DOCUMENTOS.EMPNIT = @E) AND (DOCUMENTOS.CODEMBARQUE = @C) AND (TIPODOCUMENTOS.TIPODOC = 'DEV') AND (DOCUMENTOS.STATUS <> 'A')
ORDER BY DOCPRODUCTOS.CODPROD"

                Dim cmd As New SqlCommand(sql, cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@C", codembarque)

                Dim dr As SqlDataReader = cmd.ExecuteReader
                Do While dr.Read
                    Dim uxc As Double = Double.Parse(dr(6))
                    Dim totalunidades As Double = Double.Parse(dr(2))
                    Dim caj As Double = totalunidades / uxc ' fardos totales con decimales // divide total unidades entre cajas
                    Dim cajas As Double = Math.Truncate(caj) 'obtiene el entero de la division anterior para tener los fardos
                    Dim unidades As Double = caj - cajas 'quito las cajas para obtener las unidades restantes
                    Dim u As Double = unidades * uxc
                    Dim un As Double = Math.Round(u)   ' Math.Ceiling(u) 'redondea hacia arriba 'CInt(Math.Ceiling(unidades * Double.Parse(dr(6))))

                    tbl.Rows.Add(New Object() {
                        dr(0), 'CODPROD
                        dr(1), 'DESPROD
                        dr(2), 'TOTALUNIDADES
                        dr(3), 'TOTALCOSTO
                        dr(4), 'TOTALPRECIO
                        dr(5), 'CODEMBARQUE
                        dr(6), 'UXC
                        cajas, 'CAJAS
                        un, 'UNIDADES
                        dr(7), 'DES-EMBARQUE
                        dr(8), 'REPARTIDOR
                        pedidos 'TOTAL PEDIDOS / DOCUMENTOS
                    })
                Loop


                r = True
            Catch ex As Exception
                tbl = Nothing
                r = False
                MsgBox(ex.ToString)
            End Try
        End Using


        SplashScreenManager.ShowForm(Form1, GeneralWaitForm.GetType, True, True, ParentFormState.Locked)
        Dim report As New XtraReport
        Dim Adapter As New SqlDataAdapter
        report = New rptPickingDevoluciones

        Try
            report.LoadLayout(Application.StartupPath + "\Reports\EMBARQUE_PRODUCTOS_DEV.repx")
        Catch ex As Exception
            report.SaveLayout(Application.StartupPath + "\Reports\EMBARQUE_PRODUCTOS_DEV.repx")
            report.LoadLayout(Application.StartupPath + "\Reports\EMBARQUE_PRODUCTOS_DEV.repx")
        End Try

        report.DataSource = tbl
        report.DataAdapter = Adapter
        report.DataMember = "tblRptPicking"

        Dim tool As ReportPrintTool = New ReportPrintTool(report)

        report.CreateDocument()

        SplashScreenManager.CloseForm()

        report.ShowPreview

        Return r

    End Function


    ''' <summary>
    ''' Retorna el total o el conteo de un picking (PARAM: CONTEO=TOTAL DOCS, SUMA=TOTAL VENTA 
    ''' </summary>
    ''' <param name="codembarque"></param>
    ''' <param name="Resultado"></param>
    ''' <returns></returns>
    Public Function getTotalesPicking(ByVal codembarque As String, ByVal Resultado As String) As Double

        Dim conteo, suma As Double

        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cm As New SqlCommand("SELECT        COUNT(DOCUMENTOS.CODDOC) AS TOTALDOCUMENTOS, SUM(DOCUMENTOS.TOTALPRECIO) AS TOTALVENTA
                    FROM  DOCUMENTOS LEFT OUTER JOIN
                         TIPODOCUMENTOS ON DOCUMENTOS.CODDOC = TIPODOCUMENTOS.CODDOC AND DOCUMENTOS.EMPNIT = TIPODOCUMENTOS.EMPNIT
                    WHERE (DOCUMENTOS.EMPNIT = @E) AND (TIPODOCUMENTOS.TIPODOC = 'FAC') AND (DOCUMENTOS.STATUS <> 'A') AND (DOCUMENTOS.CODEMBARQUE = @C)", cn)
                cm.Parameters.AddWithValue("@E", GlobalEmpNit)
                cm.Parameters.AddWithValue("@C", codembarque)
                Dim d As SqlDataReader = cm.ExecuteReader
                d.Read()
                If d.HasRows = True Then
                    conteo = Double.Parse(d(0))
                    suma = Double.Parse(d(1))
                Else
                    conteo = 0
                    suma = 0
                End If
            Catch ex As Exception
                conteo = 0
                suma = 0

            End Try

        End Using

        If Resultado = "CONTEO" Then
            Return conteo
        End If
        If Resultado = "SUMA" Then
            Return suma
        End If

    End Function

    Public Function getTotalesPickingVendedor(ByVal codembarque As String, ByVal Resultado As String, ByVal CodVen As Integer) As Double

        Dim conteo, suma As Double

        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cm As New SqlCommand("SELECT COUNT(DOCUMENTOS.CODDOC) AS TOTALDOCUMENTOS, SUM(DOCUMENTOS.TOTALPRECIO) AS TOTALVENTA
                    FROM  DOCUMENTOS LEFT OUTER JOIN
                         TIPODOCUMENTOS ON DOCUMENTOS.CODDOC = TIPODOCUMENTOS.CODDOC AND DOCUMENTOS.EMPNIT = TIPODOCUMENTOS.EMPNIT
                    WHERE (DOCUMENTOS.EMPNIT = @E) AND (TIPODOCUMENTOS.TIPODOC = 'FAC') 
                    AND (DOCUMENTOS.STATUS <> 'A') 
                    AND (DOCUMENTOS.CODEMBARQUE = @C)
                    AND (DOCUMENTOS.CODVEN = @V)", cn)
                cm.Parameters.AddWithValue("@E", GlobalEmpNit)
                cm.Parameters.AddWithValue("@C", codembarque)
                cm.Parameters.AddWithValue("@V", CodVen)

                Dim d As SqlDataReader = cm.ExecuteReader
                d.Read()
                If d.HasRows = True Then
                    conteo = Double.Parse(d(0))
                    suma = Double.Parse(d(1))
                Else
                    conteo = 0
                    suma = 0
                End If
            Catch ex As Exception
                conteo = 0
                suma = 0

            End Try

        End Using

        If Resultado = "CONTEO" Then
            Return conteo
        End If
        If Resultado = "SUMA" Then
            Return suma
        End If

    End Function



    Public Function getTotalesPickingDevoluciones(ByVal codembarque As String, ByVal Resultado As String) As Double

        Dim conteo, suma As Double

        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cm As New SqlCommand("SELECT COUNT(DOCUMENTOS.CODDOC) AS TOTALDOCUMENTOS, SUM(DOCUMENTOS.TOTALPRECIO) AS TOTALVENTA
                    FROM  DOCUMENTOS LEFT OUTER JOIN
                         TIPODOCUMENTOS ON DOCUMENTOS.CODDOC = TIPODOCUMENTOS.CODDOC AND DOCUMENTOS.EMPNIT = TIPODOCUMENTOS.EMPNIT
                    WHERE (DOCUMENTOS.EMPNIT = @E) AND (TIPODOCUMENTOS.TIPODOC = 'DEV') AND (DOCUMENTOS.STATUS <> 'A') AND (DOCUMENTOS.CODEMBARQUE = @C)", cn)
                cm.Parameters.AddWithValue("@E", GlobalEmpNit)
                cm.Parameters.AddWithValue("@C", codembarque)
                Dim d As SqlDataReader = cm.ExecuteReader
                d.Read()
                If d.HasRows = True Then
                    conteo = Double.Parse(d(0))
                    suma = Double.Parse(d(1))
                Else
                    conteo = 0
                    suma = 0
                End If
            Catch ex As Exception
                conteo = 0
                suma = 0

            End Try

        End Using

        If Resultado = "CONTEO" Then
            Return conteo
        End If
        If Resultado = "SUMA" Then
            Return suma
        End If

    End Function



    Public Function rptEmbarqueDocumentos(ByVal codembarque As String) As Boolean
        Dim r As Boolean
        Dim tbl As New DataSet1.tblEmbarqueDocumentosDataTable

        Dim pedidos As Double
        pedidos = getTotalesPicking(codembarque, "CONTEO")

        Using cnh As New SqlConnection(strSqlConectionString)
            Try

                If cnh.State <> ConnectionState.Open Then
                    cnh.Open()
                End If


                Dim sql As String
                sql = "SELECT 
                        EMBARQUES.FECHA, 
                        DOCUMENTOS.CODDOC, 
                        DOCUMENTOS.CORRELATIVO, 
                        DOCUMENTOS.DOC_NIT AS NIT, 
                        CONCAT(CLIENTES.NEGOCIO, ' - ', DOCUMENTOS.DOC_NOMCLIE) AS NOMCLIENTE, 
                        DOCUMENTOS.DOC_DIRCLIE AS DIRCLIENTE, 
                        CLIENTES.EMAILCLIENTE AS EMAIL, 
                        DOCUMENTOS.TOTALCOSTO, 
                        DOCUMENTOS.TOTALPRECIO AS TOTALVENTA, 
                        DOCUMENTOS.OBS, 
                        DOCUMENTOS.CODEMBARQUE, 
                        @PEDIDOS AS CONTEO, 
                        EMBARQUES.DESCRIPCION AS DESEMBARQUE, 
                        EMPLEADOS.NOMEMPLEADO AS NOMVEN
                            FROM  EMBARQUES RIGHT OUTER JOIN
                         CLIENTES RIGHT OUTER JOIN
                         EMPLEADOS RIGHT OUTER JOIN
                         DOCUMENTOS ON EMPLEADOS.CODEMPLEADO = DOCUMENTOS.CODVEN AND EMPLEADOS.EMPNIT = DOCUMENTOS.EMPNIT ON CLIENTES.CODCLIENTE = DOCUMENTOS.CODCLIENTE AND 
                         CLIENTES.EMPNIT = DOCUMENTOS.EMPNIT ON EMBARQUES.CODEMBARQUE = DOCUMENTOS.CODEMBARQUE AND EMBARQUES.EMPNIT = DOCUMENTOS.EMPNIT LEFT OUTER JOIN
                         TIPODOCUMENTOS ON DOCUMENTOS.CODDOC = TIPODOCUMENTOS.CODDOC AND DOCUMENTOS.EMPNIT = TIPODOCUMENTOS.EMPNIT
                        WHERE (TIPODOCUMENTOS.TIPODOC = 'FAC') AND (DOCUMENTOS.EMPNIT = @E) AND (DOCUMENTOS.STATUS <> 'A')
                        GROUP BY EMBARQUES.FECHA, DOCUMENTOS.CODDOC, DOCUMENTOS.CORRELATIVO, DOCUMENTOS.DOC_NIT, DOCUMENTOS.DOC_NOMCLIE, CLIENTES.EMAILCLIENTE, DOCUMENTOS.TOTALCOSTO, DOCUMENTOS.TOTALPRECIO, CLIENTES.NEGOCIO,
                         DOCUMENTOS.OBS, DOCUMENTOS.CODEMBARQUE, EMBARQUES.DESCRIPCION, DOCUMENTOS.DOC_DIRCLIE, EMPLEADOS.NOMEMPLEADO
                        HAVING (DOCUMENTOS.CODEMBARQUE = @C)"

                Dim cmd As New SqlCommand(sql, cnh)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@C", codembarque)
                cmd.Parameters.AddWithValue("@PEDIDOS", pedidos)
                Dim da As New SqlDataAdapter
                da.SelectCommand = cmd
                da.Fill(tbl)

                Dim objRpt As New ClassReports
                objRpt.getReport(tbl, New rptPickingDocumentos, False, "EMBARQUE_DOCUMENTOS")

                r = True
            Catch ex As Exception
                MsgBox("ERROR: " & ex.ToString)
                r = False
            End Try
        End Using

        Return r

    End Function


    Public Function rptEmbarqueBoletas(ByVal codembarque As String, ByVal formato As String) As Boolean
        Dim r As Boolean
        Dim tbl As New DataSet1.tblEmbarquesBoletasDataTable

        Using cnh As New SqlConnection(strSqlConectionString)
            Try


                If cnh.State <> ConnectionState.Open Then
                    cnh.Open()
                End If


                Dim qry As String = ""
                qry = "SELECT        DOCUMENTOS.FECHA, DOCUMENTOS.CODDOC, DOCUMENTOS.CORRELATIVO, CLIENTES.NIT, DOCUMENTOS.DOC_NOMCLIE AS NOMCLIENTE, 
                         CASE WHEN DOCUMENTOS.DOC_DIRCLIE = 'CIUDAD' THEN CLIENTES.DIRCLIENTE ELSE DOCUMENTOS.DOC_DIRCLIE END AS DIRCLIENTE, ISNULL(CLIENTES.EMAILCLIENTE, 'SN') AS EMAIL, 
                         DOCUMENTOS.TOTALPRECIO AS TOTALVENTA, ISNULL(DOCUMENTOS.OBS, 'SN') AS OBS, DOCUMENTOS.CODEMBARQUE, ISNULL(CLIENTES.LATITUDCLIENTE, '0') AS LAT, ISNULL(CLIENTES.LONGITUDCLIENTE, '0') 
                         AS LONG, ISNULL(REPARTIDORES.DESREP, 'SN') AS DESREP, ISNULL(EMPLEADOS.NOMEMPLEADO, 'SN') AS NOMVEN, DOCPRODUCTOS.CODPROD, ISNULL(DOCPRODUCTOS.DESPROD, 'SN') AS DESPROD, 
                         DOCPRODUCTOS.CODMEDIDA, DOCPRODUCTOS.CANTIDAD, DOCPRODUCTOS.PRECIO, DOCPRODUCTOS.TOTALPRECIO, PRODUCTOS.UXC, DOCPRODUCTOS.TOTALUNIDADES, ISNULL(CLIENTES.CODCLIENTE, '0') 
                         AS CODCLIENTE, ISNULL(CLIENTES.PROVINCIA, 'SN') AS REFERENCIA, ISNULL(CLIENTES.NEGOCIO, 'SN') AS NEGOCIO, EMPLEADOS.TELEFONOS AS TELVENDEDOR, ISNULL(DOCUMENTOS.TIPOPAGO, 'CONTADO') 
                         AS TIPOPAGO, ISNULL(CLIENTES.TELEFONOCLIENTE, 'SN') AS TELCLIE
FROM            REPARTIDORES RIGHT OUTER JOIN
                         EMBARQUES ON REPARTIDORES.CODREP = EMBARQUES.CODREP AND REPARTIDORES.EMPNIT = EMBARQUES.EMPNIT RIGHT OUTER JOIN
                         CLIENTES RIGHT OUTER JOIN
                         DOCUMENTOS ON CLIENTES.CODCLIENTE = DOCUMENTOS.CODCLIENTE AND CLIENTES.EMPNIT = DOCUMENTOS.EMPNIT LEFT OUTER JOIN
                         EMPLEADOS ON DOCUMENTOS.EMPNIT = EMPLEADOS.EMPNIT AND DOCUMENTOS.CODVEN = EMPLEADOS.CODEMPLEADO ON EMBARQUES.CODEMBARQUE = DOCUMENTOS.CODEMBARQUE AND 
                         EMBARQUES.EMPNIT = DOCUMENTOS.EMPNIT LEFT OUTER JOIN
                         PRODUCTOS RIGHT OUTER JOIN
                         DOCPRODUCTOS ON PRODUCTOS.CODPROD = DOCPRODUCTOS.CODPROD AND PRODUCTOS.EMPNIT = DOCPRODUCTOS.EMPNIT ON DOCUMENTOS.CORRELATIVO = DOCPRODUCTOS.CORRELATIVO AND 
                         DOCUMENTOS.CODDOC = DOCPRODUCTOS.CODDOC AND DOCUMENTOS.MES = DOCPRODUCTOS.MES AND DOCUMENTOS.EMPNIT = DOCPRODUCTOS.EMPNIT AND 
                         DOCUMENTOS.ANIO = DOCPRODUCTOS.ANIO LEFT OUTER JOIN
                         TIPODOCUMENTOS ON DOCUMENTOS.CODDOC = TIPODOCUMENTOS.CODDOC AND DOCUMENTOS.EMPNIT = TIPODOCUMENTOS.EMPNIT
WHERE        (TIPODOCUMENTOS.TIPODOC = 'FAC') AND (DOCUMENTOS.EMPNIT = @E) AND (DOCUMENTOS.CODEMBARQUE = @C) AND (DOCUMENTOS.STATUS <> 'A')
ORDER BY DOCUMENTOS.CORRELATIVO"

                Dim cmd As New SqlCommand(qry, cnh)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@C", codembarque)

                Dim dr As SqlDataReader = cmd.ExecuteReader
                Do While dr.Read
                    Dim cajas As Integer = CInt(Fix(Double.Parse(dr(21)) / Double.Parse(dr(20))))
                    Dim unidades As Integer = CInt(((Double.Parse(dr(21)) / Double.Parse(dr(20))) - cajas) * Integer.Parse(dr(20)))
                    tbl.Rows.Add(New Object() {
                                dr(0),'fecha
                                dr(1),'coddoc
                                dr(2),'correlativo
                                dr(3),'nit
                                dr(4),'nomcliente
                                dr(5),'dircliente
                                dr(6),'email
                                dr(7),'totalventa
                                dr(8),'obs
                                dr(9),'codembarque
                                dr(10),'lat
                                dr(11),'long
                                dr(12),'desrep
                                dr(13),'nomven
                                dr(14),'codprod
                                dr(15),'desprod
                                dr(16),'codmedida
                                dr(17),'cantidad
                                dr(18),'precio
                                dr(19), 'totalprecio     
                                dr(20), 'uxc
                                dr(21), 'total unidades     
                                cajas,'Embarque cajas
                                unidades, 'Embarque unidades
                                dr(23), 'REFERENCIA
                                dr(24), 'NEGOCIO
                    Integer.Parse(dr(22)), 'CODCLIENTE            
                                dr(25), 'TEL VENDEDOR
                                dr(26),  'TIPO PAGO (CONTADO O CREDITO)
                                dr(27)   'TELEFONO CLIENTE
                    })
                Loop

                'Dim da As New SqlDataAdapter
                'da.SelectCommand = cmd
                'da.Fill(tbl)

                Dim objRpt As New ClassReports
                Select Case formato
                    Case "BOLETA"
                        objRpt.getReport(tbl, New rptPickingBoletas, False, "EMBARQUE_BOLETAS")
                    Case "TICKET"
                        objRpt.getReport(tbl, New rptPickingTicket, False, "EMBARQUE_TICKET")
                    Case Else
                        objRpt.getReport(tbl, New rptPickingBoletas, False, "EMBARQUE_BOLETAS")
                End Select


                r = True
            Catch ex As Exception
                MsgBox(ex.ToString)
                r = False
            End Try
        End Using

        Return r

    End Function

    Public Function rptEmbarqueBoletasSinCertificar(ByVal codembarque As String, ByVal formato As String) As Boolean
        Dim r As Boolean
        Dim tbl As New DataSet1.tblEmbarquesBoletasDataTable

        Using cnh As New SqlConnection(strSqlConectionString)
            Try


                If cnh.State <> ConnectionState.Open Then
                    cnh.Open()
                End If


                Dim qry As String = ""
                qry = "SELECT        DOCUMENTOS.FECHA, DOCUMENTOS.CODDOC, DOCUMENTOS.CORRELATIVO, CLIENTES.NIT, DOCUMENTOS.DOC_NOMCLIE AS NOMCLIENTE, 
                         CASE WHEN DOCUMENTOS.DOC_DIRCLIE = 'CIUDAD' THEN CLIENTES.DIRCLIENTE ELSE DOCUMENTOS.DOC_DIRCLIE END AS DIRCLIENTE, ISNULL(CLIENTES.EMAILCLIENTE, 'SN') AS EMAIL, 
                         DOCUMENTOS.TOTALPRECIO AS TOTALVENTA, ISNULL(DOCUMENTOS.OBS, 'SN') AS OBS, DOCUMENTOS.CODEMBARQUE, ISNULL(CLIENTES.LATITUDCLIENTE, '0') AS LAT, ISNULL(CLIENTES.LONGITUDCLIENTE, '0') 
                         AS LONG, ISNULL(REPARTIDORES.DESREP, 'SN') AS DESREP, ISNULL(EMPLEADOS.NOMEMPLEADO, 'SN') AS NOMVEN, DOCPRODUCTOS.CODPROD, ISNULL(DOCPRODUCTOS.DESPROD, 'SN') AS DESPROD, 
                         DOCPRODUCTOS.CODMEDIDA, DOCPRODUCTOS.CANTIDAD, DOCPRODUCTOS.PRECIO, DOCPRODUCTOS.TOTALPRECIO, PRODUCTOS.UXC, DOCPRODUCTOS.TOTALUNIDADES, ISNULL(CLIENTES.CODCLIENTE, '0') 
                         AS CODCLIENTE, ISNULL(CLIENTES.PROVINCIA, 'SN') AS REFERENCIA, ISNULL(CLIENTES.NEGOCIO, 'SN') AS NEGOCIO, EMPLEADOS.TELEFONOS AS TELVENDEDOR, ISNULL(DOCUMENTOS.TIPOPAGO, 'CONTADO') 
                         AS TIPOPAGO, ISNULL(CLIENTES.TELEFONOCLIENTE, 'SN') AS TELCLIE
FROM            REPARTIDORES RIGHT OUTER JOIN
                         EMBARQUES ON REPARTIDORES.CODREP = EMBARQUES.CODREP AND REPARTIDORES.EMPNIT = EMBARQUES.EMPNIT RIGHT OUTER JOIN
                         CLIENTES RIGHT OUTER JOIN
                         DOCUMENTOS ON CLIENTES.CODCLIENTE = DOCUMENTOS.CODCLIENTE AND CLIENTES.EMPNIT = DOCUMENTOS.EMPNIT LEFT OUTER JOIN
                         EMPLEADOS ON DOCUMENTOS.EMPNIT = EMPLEADOS.EMPNIT AND DOCUMENTOS.CODVEN = EMPLEADOS.CODEMPLEADO ON EMBARQUES.CODEMBARQUE = DOCUMENTOS.CODEMBARQUE AND 
                         EMBARQUES.EMPNIT = DOCUMENTOS.EMPNIT LEFT OUTER JOIN
                         PRODUCTOS RIGHT OUTER JOIN
                         DOCPRODUCTOS ON PRODUCTOS.CODPROD = DOCPRODUCTOS.CODPROD AND PRODUCTOS.EMPNIT = DOCPRODUCTOS.EMPNIT ON DOCUMENTOS.CORRELATIVO = DOCPRODUCTOS.CORRELATIVO AND 
                         DOCUMENTOS.CODDOC = DOCPRODUCTOS.CODDOC AND DOCUMENTOS.MES = DOCPRODUCTOS.MES AND DOCUMENTOS.EMPNIT = DOCPRODUCTOS.EMPNIT AND 
                         DOCUMENTOS.ANIO = DOCPRODUCTOS.ANIO LEFT OUTER JOIN
                         TIPODOCUMENTOS ON DOCUMENTOS.CODDOC = TIPODOCUMENTOS.CODDOC AND DOCUMENTOS.EMPNIT = TIPODOCUMENTOS.EMPNIT
WHERE        (TIPODOCUMENTOS.TIPODOC = 'FAC') AND (DOCUMENTOS.EMPNIT = @E) 
            AND (DOCUMENTOS.CODEMBARQUE = @C) AND (DOCUMENTOS.STATUS <> 'A') AND (ISNULL(DOCUMENTOS.FEL_UUDI,'SN')='SN')
            ORDER BY DOCUMENTOS.CORRELATIVO"

                Dim cmd As New SqlCommand(qry, cnh)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@C", codembarque)

                Dim dr As SqlDataReader = cmd.ExecuteReader
                Do While dr.Read
                    Dim cajas As Integer = CInt(Fix(Double.Parse(dr(21)) / Double.Parse(dr(20))))
                    Dim unidades As Integer = CInt(((Double.Parse(dr(21)) / Double.Parse(dr(20))) - cajas) * Integer.Parse(dr(20)))
                    tbl.Rows.Add(New Object() {
                                dr(0),'fecha
                                dr(1),'coddoc
                                dr(2),'correlativo
                                dr(3),'nit
                                dr(4),'nomcliente
                                dr(5),'dircliente
                                dr(6),'email
                                dr(7),'totalventa
                                dr(8),'obs
                                dr(9),'codembarque
                                dr(10),'lat
                                dr(11),'long
                                dr(12),'desrep
                                dr(13),'nomven
                                dr(14),'codprod
                                dr(15),'desprod
                                dr(16),'codmedida
                                dr(17),'cantidad
                                dr(18),'precio
                                dr(19), 'totalprecio     
                                dr(20), 'uxc
                                dr(21), 'total unidades     
                                cajas,'Embarque cajas
                                unidades, 'Embarque unidades
                                dr(23), 'REFERENCIA
                                dr(24), 'NEGOCIO
                    Integer.Parse(dr(22)), 'CODCLIENTE            
                                dr(25), 'TEL VENDEDOR
                                dr(26),  'TIPO PAGO (CONTADO O CREDITO)
                                dr(27)   'TELEFONO CLIENTE
                    })
                Loop

                'Dim da As New SqlDataAdapter
                'da.SelectCommand = cmd
                'da.Fill(tbl)

                Dim objRpt As New ClassReports
                Select Case formato
                    Case "BOLETA"
                        objRpt.getReport(tbl, New rptPickingBoletas, False, "EMBARQUE_BOLETAS")
                    Case "TICKET"
                        objRpt.getReport(tbl, New rptPickingTicket, False, "EMBARQUE_TICKET")
                    Case Else
                        objRpt.getReport(tbl, New rptPickingBoletas, False, "EMBARQUE_BOLETAS")
                End Select


                r = True
            Catch ex As Exception
                MsgBox(ex.ToString)
                r = False
            End Try
        End Using

        Return r

    End Function


    Public Function rptEmbarqueBoletasFEL(ByVal codembarque As String) As Boolean
        Dim r As Boolean
        Dim tbl As New DataSet1.tblEmbarquesBoletasDataTable

        Using cnh As New SqlConnection(strSqlConectionString)
            Try


                If cnh.State <> ConnectionState.Open Then
                    cnh.Open()
                End If


                Dim qry As String = ""
                qry = "SELECT DOCUMENTOS.FECHA, DOCUMENTOS.CODDOC, DOCUMENTOS.CORRELATIVO, CLIENTES.NIT, 
                        ISNULL(CLIENTES.NOMBRECLIENTE, CLIENTES.NEGOCIO) AS NOMCLIENTE, 
                         CASE WHEN DOCUMENTOS.DOC_DIRCLIE = 'CIUDAD' THEN CLIENTES.DIRCLIENTE ELSE DOCUMENTOS.DOC_DIRCLIE END AS DIRCLIENTE, 
                        ISNULL(CLIENTES.EMAILCLIENTE, 'SN') AS EMAIL, 
                         DOCUMENTOS.TOTALPRECIO AS TOTALVENTA, 
                        ISNULL(DOCUMENTOS.OBS, 'SN') AS OBS, 
                        DOCUMENTOS.CODEMBARQUE, 
                        ISNULL(CLIENTES.LATITUDCLIENTE, '0') AS LAT, 
                        ISNULL(CLIENTES.LONGITUDCLIENTE, '0') AS LONG, 
                        ISNULL(REPARTIDORES.DESREP, 'SN') AS DESREP, 
                        ISNULL(EMPLEADOS.NOMEMPLEADO, 'SN') AS NOMVEN, 
                        DOCPRODUCTOS.CODPROD, 
                        ISNULL(DOCPRODUCTOS.DESPROD, 'SN') AS DESPROD, 
                         DOCPRODUCTOS.CODMEDIDA, 
                        DOCPRODUCTOS.CANTIDAD,
                        CASE WHEN DOCUMENTOS.OBSMARCA='FELCOSTO' THEN (DOCPRODUCTOS.COSTO * DOCUMENTOS.VALORENTREGA) ELSE DOCPRODUCTOS.PRECIO END AS PRECIO,  
                        CASE WHEN DOCUMENTOS.OBSMARCA='FELCOSTO' THEN (DOCPRODUCTOS.TOTALCOSTO * DOCUMENTOS.VALORENTREGA) ELSE DOCPRODUCTOS.TOTALPRECIO END AS TOTALPRECIO,
                        PRODUCTOS.UXC, DOCPRODUCTOS.TOTALUNIDADES, ISNULL(CLIENTES.CODCLIENTE, '0') 
                         AS CODCLIENTE, 
                        CONCAT(ISNULL(CLIENTES.NEGOCIO, 'SN'), ISNULL(CLIENTES.PROVINCIA, 'SN')) AS REFERENCIA, ISNULL(CLIENTES.NEGOCIO, 'SN') AS NEGOCIO, EMPLEADOS.TELEFONOS AS TELVENDEDOR, ISNULL(DOCUMENTOS.TIPOPAGO, 'CONTADO') 
                         AS TIPOPAGO, 
                        ISNULL(CLIENTES.TELEFONOCLIENTE, 'SN') AS TELCLIE,
                        DOCUMENTOS.FEL_UUDI,
                        DOCUMENTOS.FEL_FECHA,
                        DOCUMENTOS.FEL_SERIE,
                        DOCUMENTOS.FEL_NUMERO
                FROM            REPARTIDORES RIGHT OUTER JOIN
                         EMBARQUES ON REPARTIDORES.CODREP = EMBARQUES.CODREP AND REPARTIDORES.EMPNIT = EMBARQUES.EMPNIT RIGHT OUTER JOIN
                         CLIENTES RIGHT OUTER JOIN
                         DOCUMENTOS ON CLIENTES.CODCLIENTE = DOCUMENTOS.CODCLIENTE AND CLIENTES.EMPNIT = DOCUMENTOS.EMPNIT LEFT OUTER JOIN
                         EMPLEADOS ON DOCUMENTOS.EMPNIT = EMPLEADOS.EMPNIT AND DOCUMENTOS.CODVEN = EMPLEADOS.CODEMPLEADO ON EMBARQUES.CODEMBARQUE = DOCUMENTOS.CODEMBARQUE AND 
                         EMBARQUES.EMPNIT = DOCUMENTOS.EMPNIT LEFT OUTER JOIN
                         PRODUCTOS RIGHT OUTER JOIN
                         DOCPRODUCTOS ON PRODUCTOS.CODPROD = DOCPRODUCTOS.CODPROD AND PRODUCTOS.EMPNIT = DOCPRODUCTOS.EMPNIT ON DOCUMENTOS.CORRELATIVO = DOCPRODUCTOS.CORRELATIVO AND 
                         DOCUMENTOS.CODDOC = DOCPRODUCTOS.CODDOC AND DOCUMENTOS.MES = DOCPRODUCTOS.MES AND DOCUMENTOS.EMPNIT = DOCPRODUCTOS.EMPNIT AND 
                         DOCUMENTOS.ANIO = DOCPRODUCTOS.ANIO LEFT OUTER JOIN
                         TIPODOCUMENTOS ON DOCUMENTOS.CODDOC = TIPODOCUMENTOS.CODDOC AND DOCUMENTOS.EMPNIT = TIPODOCUMENTOS.EMPNIT
                WHERE    (TIPODOCUMENTOS.TIPODOC = 'FAC') 
                        AND (DOCUMENTOS.EMPNIT = @E) 
                        AND (DOCUMENTOS.CODEMBARQUE = @C) 
                        AND (DOCUMENTOS.STATUS <> 'A')
                        AND (DOCUMENTOS.FEL_UUDI<>'')
                ORDER BY DOCUMENTOS.CORRELATIVO"

                Dim cmd As New SqlCommand(qry, cnh)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@C", codembarque)

                Dim dr As SqlDataReader = cmd.ExecuteReader
                Do While dr.Read
                    Dim cajas As Integer = CInt(Fix(Double.Parse(dr(21)) / Double.Parse(dr(20))))
                    Dim unidades As Integer = CInt(((Double.Parse(dr(21)) / Double.Parse(dr(20))) - cajas) * Integer.Parse(dr(20)))
                    tbl.Rows.Add(New Object() {
                                dr(0),'fecha
                                dr(1),'coddoc
                                dr(2),'correlativo
                                dr(3),'nit
                                dr(4),'nomcliente
                                dr(5),'dircliente
                                dr(6),'email
                                dr(7),'totalventa
                                dr(8),'obs
                                dr(9),'codembarque
                                dr(10),'lat
                                dr(11),'long
                                dr(12),'desrep
                                dr(13),'nomven
                                dr(14),'codprod
                                dr(15),'desprod
                                dr(16),'codmedida
                                dr(17),'cantidad
                                dr(18),'precio
                                dr(19), 'totalprecio     
                                dr(20), 'uxc
                                dr(21), 'total unidades     
                                cajas,'Embarque cajas
                                unidades, 'Embarque unidades
                                dr(23), 'REFERENCIA
                                dr(24), 'NEGOCIO
                    Integer.Parse(dr(22)), 'CODCLIENTE            
                                dr(25), 'TEL VENDEDOR
                                dr(26),  'TIPO PAGO (CONTADO O CREDITO)
                                dr(27),   'TELEFONO CLIENTE
                                dr(28), 'FEL UUDI
                                dr(29), 'FEL FECHA
                                dr(30), 'FEL SERIE
                                dr(31)  'FEL NUMERO
                    })
                Loop

                Dim objRpt As New ClassReports
                objRpt.getReportFEL(tbl, New rptPickingBoletas, False, "EMBARQUES_TICKET_FEL")

                r = True
            Catch ex As Exception
                MsgBox(ex.ToString)
                r = False
            End Try
        End Using

        Return r

    End Function


    Public Function rptEmbarqueBoletasFEL_MEDIACARTA(ByVal codembarque As String) As Boolean
        Dim r As Boolean
        Dim tbl As New DataSet1.tblEmbarquesBoletasDataTable

        Using cnh As New SqlConnection(strSqlConectionString)
            Try


                If cnh.State <> ConnectionState.Open Then
                    cnh.Open()
                End If


                Dim qry As String = ""
                qry = "SELECT DOCUMENTOS.FECHA, 
                        DOCUMENTOS.CODDOC, 
                        DOCUMENTOS.CORRELATIVO, 
                        CLIENTES.NIT, 
                        ISNULL(CLIENTES.NOMBRECLIENTE, CLIENTES.NEGOCIO) AS NOMCLIENTE, 
                        CASE WHEN DOCUMENTOS.DOC_DIRCLIE = 'CIUDAD' THEN CLIENTES.DIRCLIENTE ELSE DOCUMENTOS.DOC_DIRCLIE END AS DIRCLIENTE, 
                        ISNULL(CLIENTES.EMAILCLIENTE, 'SN') AS EMAIL, 
                        DOCUMENTOS.TOTALPRECIO AS TOTALVENTA, 
                        ISNULL(DOCUMENTOS.OBS, 'SN') AS OBS, 
                        DOCUMENTOS.CODEMBARQUE, 
                        ISNULL(CLIENTES.LATITUDCLIENTE, '0') AS LAT, 
                        ISNULL(CLIENTES.LONGITUDCLIENTE, '0') AS LONG, 
                        ISNULL(REPARTIDORES.DESREP, 'SN') AS DESREP, 
                        ISNULL(EMPLEADOS.NOMEMPLEADO, 'SN') AS NOMVEN, 
                        DOCPRODUCTOS.CODPROD, 
                        ISNULL(DOCPRODUCTOS.DESPROD, 'SN') AS DESPROD, 
                         DOCPRODUCTOS.CODMEDIDA, 
                        DOCPRODUCTOS.CANTIDAD,
                          CASE WHEN DOCUMENTOS.OBSMARCA='FELCOSTO' THEN (DOCPRODUCTOS.COSTO * DOCUMENTOS.VALORENTREGA) ELSE DOCPRODUCTOS.PRECIO END AS PRECIO,  
                        CASE WHEN DOCUMENTOS.OBSMARCA='FELCOSTO' THEN (DOCPRODUCTOS.TOTALCOSTO * DOCUMENTOS.VALORENTREGA) ELSE DOCPRODUCTOS.TOTALPRECIO END AS TOTALPRECIO, 
                        PRODUCTOS.UXC, 
                        DOCPRODUCTOS.TOTALUNIDADES, 
                        ISNULL(CLIENTES.CODCLIENTE, '0') AS CODCLIENTE, 
                        CONCAT(ISNULL(CLIENTES.NEGOCIO, 'SN'), 
                        ISNULL(CLIENTES.PROVINCIA, 'SN')) AS REFERENCIA, 
                        ISNULL(CLIENTES.NEGOCIO, 'SN') AS NEGOCIO, 
                        EMPLEADOS.TELEFONOS AS TELVENDEDOR, 
                        ISNULL(DOCUMENTOS.TIPOPAGO, 'CONTADO') AS TIPOPAGO, 
                        ISNULL(CLIENTES.TELEFONOCLIENTE, 'SN') AS TELCLIE,
                        ISNULL(DOCUMENTOS.FEL_UUDI,'NO ES FACTURA CONTABLE') AS FEL_UUDI,
                        ISNULL(DOCUMENTOS.FEL_FECHA,DOCUMENTOS.FECHA) AS FEL_FECHA,
                        ISNULL(DOCUMENTOS.FEL_SERIE,DOCUMENTOS.CODDOC) AS FEL_SERIE,
                        ISNULL(DOCUMENTOS.FEL_NUMERO, DOCUMENTOS.CORRELATIVO) AS FEL_NUMERO
                    FROM REPARTIDORES RIGHT OUTER JOIN
                         EMBARQUES ON REPARTIDORES.CODREP = EMBARQUES.CODREP AND REPARTIDORES.EMPNIT = EMBARQUES.EMPNIT RIGHT OUTER JOIN
                         CLIENTES RIGHT OUTER JOIN
                         DOCUMENTOS ON CLIENTES.CODCLIENTE = DOCUMENTOS.CODCLIENTE AND CLIENTES.EMPNIT = DOCUMENTOS.EMPNIT LEFT OUTER JOIN
                         EMPLEADOS ON DOCUMENTOS.EMPNIT = EMPLEADOS.EMPNIT AND DOCUMENTOS.CODVEN = EMPLEADOS.CODEMPLEADO ON EMBARQUES.CODEMBARQUE = DOCUMENTOS.CODEMBARQUE AND 
                         EMBARQUES.EMPNIT = DOCUMENTOS.EMPNIT LEFT OUTER JOIN
                         PRODUCTOS RIGHT OUTER JOIN
                         DOCPRODUCTOS ON PRODUCTOS.CODPROD = DOCPRODUCTOS.CODPROD AND PRODUCTOS.EMPNIT = DOCPRODUCTOS.EMPNIT ON DOCUMENTOS.CORRELATIVO = DOCPRODUCTOS.CORRELATIVO AND 
                         DOCUMENTOS.CODDOC = DOCPRODUCTOS.CODDOC AND DOCUMENTOS.MES = DOCPRODUCTOS.MES AND DOCUMENTOS.EMPNIT = DOCPRODUCTOS.EMPNIT AND 
                         DOCUMENTOS.ANIO = DOCPRODUCTOS.ANIO LEFT OUTER JOIN
                         TIPODOCUMENTOS ON DOCUMENTOS.CODDOC = TIPODOCUMENTOS.CODDOC AND DOCUMENTOS.EMPNIT = TIPODOCUMENTOS.EMPNIT
                WHERE    (TIPODOCUMENTOS.TIPODOC = 'FAC') 
                        AND (DOCUMENTOS.EMPNIT = @E) 
                        AND (DOCUMENTOS.CODEMBARQUE = @C) 
                        AND (DOCUMENTOS.STATUS <> 'A')
                ORDER BY DOCUMENTOS.CORRELATIVO
                       "

                Dim cmd As New SqlCommand(qry, cnh)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@C", codembarque)

                Dim dr As SqlDataReader = cmd.ExecuteReader
                Do While dr.Read
                    Dim cajas As Integer = CInt(Fix(Double.Parse(dr(21)) / Double.Parse(dr(20))))
                    Dim unidades As Integer = CInt(((Double.Parse(dr(21)) / Double.Parse(dr(20))) - cajas) * Integer.Parse(dr(20)))
                    tbl.Rows.Add(New Object() {
                                dr(0),'fecha
                                dr(1),'coddoc
                                dr(2),'correlativo
                                dr(3),'nit
                                dr(4),'nomcliente
                                dr(5),'dircliente
                                dr(6),'email
                                dr(7),'totalventa
                                dr(8),'obs
                                dr(9),'codembarque
                                dr(10),'lat
                                dr(11),'long
                                dr(12),'desrep
                                dr(13),'nomven
                                dr(14),'codprod
                                dr(15),'desprod
                                dr(16),'codmedida
                                dr(17),'cantidad
                                dr(18),'precio
                                dr(19), 'totalprecio     
                                dr(20), 'uxc
                                dr(21), 'total unidades     
                                cajas,'Embarque cajas
                                unidades, 'Embarque unidades
                                dr(23), 'REFERENCIA
                                dr(24), 'NEGOCIO
                    Integer.Parse(dr(22)), 'CODCLIENTE            
                                dr(25), 'TEL VENDEDOR
                                dr(26),  'TIPO PAGO (CONTADO O CREDITO)
                                dr(27),   'TELEFONO CLIENTE
                                dr(28), 'FEL UUDI
                                dr(29), 'FEL FECHA
                                dr(30), 'FEL SERIE
                                dr(31)  'FEL NUMERO
                    })
                Loop

                Dim objRpt As New ClassReports
                objRpt.getReportFEL(tbl, New rptPickingBoletas, False, "EMBARQUES_MEDIACARTA_FEL")

                r = True
            Catch ex As Exception
                MsgBox(ex.ToString)
                r = False
            End Try
        End Using

        Return r

    End Function




    Public Function rptEmbarqueBoletasFEL_TICKET(ByVal codembarque As String) As Boolean
        Dim r As Boolean
        Dim tbl As New DataSet1.tblEmbarquesBoletasDataTable

        Using cnh As New SqlConnection(strSqlConectionString)
            Try


                If cnh.State <> ConnectionState.Open Then
                    cnh.Open()
                End If


                Dim qry As String = ""
                qry = "SELECT DOCUMENTOS.FECHA, 
                        DOCUMENTOS.CODDOC, 
                        DOCUMENTOS.CORRELATIVO, 
                        CLIENTES.NIT, 
                        ISNULL(CLIENTES.NOMBRECLIENTE, CLIENTES.NEGOCIO) AS NOMCLIENTE, 
                        CASE WHEN DOCUMENTOS.DOC_DIRCLIE = 'CIUDAD' THEN CLIENTES.DIRCLIENTE ELSE DOCUMENTOS.DOC_DIRCLIE END AS DIRCLIENTE, 
                        ISNULL(CLIENTES.EMAILCLIENTE, 'SN') AS EMAIL, 
                        DOCUMENTOS.TOTALPRECIO AS TOTALVENTA, 
                        ISNULL(DOCUMENTOS.OBS, 'SN') AS OBS, 
                        DOCUMENTOS.CODEMBARQUE, 
                        ISNULL(CLIENTES.LATITUDCLIENTE, '0') AS LAT, 
                        ISNULL(CLIENTES.LONGITUDCLIENTE, '0') AS LONG, 
                        ISNULL(REPARTIDORES.DESREP, 'SN') AS DESREP, 
                        ISNULL(EMPLEADOS.NOMEMPLEADO, 'SN') AS NOMVEN, 
                        DOCPRODUCTOS.CODPROD, 
                        ISNULL(DOCPRODUCTOS.DESPROD, 'SN') AS DESPROD, 
                         DOCPRODUCTOS.CODMEDIDA, 
                        DOCPRODUCTOS.CANTIDAD,
                          CASE WHEN DOCUMENTOS.OBSMARCA='FELCOSTO' THEN (DOCPRODUCTOS.COSTO * DOCUMENTOS.VALORENTREGA) ELSE DOCPRODUCTOS.PRECIO END AS PRECIO,  
                        CASE WHEN DOCUMENTOS.OBSMARCA='FELCOSTO' THEN (DOCPRODUCTOS.TOTALCOSTO * DOCUMENTOS.VALORENTREGA) ELSE DOCPRODUCTOS.TOTALPRECIO END AS TOTALPRECIO, 
                        PRODUCTOS.UXC, 
                        DOCPRODUCTOS.TOTALUNIDADES, 
                        ISNULL(CLIENTES.CODCLIENTE, '0') AS CODCLIENTE, 
                        CONCAT(ISNULL(CLIENTES.NEGOCIO, 'SN'), 
                        ISNULL(CLIENTES.PROVINCIA, 'SN')) AS REFERENCIA, 
                        ISNULL(CLIENTES.NEGOCIO, 'SN') AS NEGOCIO, 
                        EMPLEADOS.TELEFONOS AS TELVENDEDOR, 
                        ISNULL(DOCUMENTOS.TIPOPAGO, 'CONTADO') AS TIPOPAGO, 
                        ISNULL(CLIENTES.TELEFONOCLIENTE, 'SN') AS TELCLIE,
                        ISNULL(DOCUMENTOS.FEL_UUDI,'NO ES FACTURA CONTABLE') AS FEL_UUDI,
                        ISNULL(DOCUMENTOS.FEL_FECHA,DOCUMENTOS.FECHA) AS FEL_FECHA,
                        ISNULL(DOCUMENTOS.FEL_SERIE,DOCUMENTOS.CODDOC) AS FEL_SERIE,
                        ISNULL(DOCUMENTOS.FEL_NUMERO, DOCUMENTOS.CORRELATIVO) AS FEL_NUMERO
                    FROM REPARTIDORES RIGHT OUTER JOIN
                         EMBARQUES ON REPARTIDORES.CODREP = EMBARQUES.CODREP AND REPARTIDORES.EMPNIT = EMBARQUES.EMPNIT RIGHT OUTER JOIN
                         CLIENTES RIGHT OUTER JOIN
                         DOCUMENTOS ON CLIENTES.CODCLIENTE = DOCUMENTOS.CODCLIENTE AND CLIENTES.EMPNIT = DOCUMENTOS.EMPNIT LEFT OUTER JOIN
                         EMPLEADOS ON DOCUMENTOS.EMPNIT = EMPLEADOS.EMPNIT AND DOCUMENTOS.CODVEN = EMPLEADOS.CODEMPLEADO ON EMBARQUES.CODEMBARQUE = DOCUMENTOS.CODEMBARQUE AND 
                         EMBARQUES.EMPNIT = DOCUMENTOS.EMPNIT LEFT OUTER JOIN
                         PRODUCTOS RIGHT OUTER JOIN
                         DOCPRODUCTOS ON PRODUCTOS.CODPROD = DOCPRODUCTOS.CODPROD AND PRODUCTOS.EMPNIT = DOCPRODUCTOS.EMPNIT ON DOCUMENTOS.CORRELATIVO = DOCPRODUCTOS.CORRELATIVO AND 
                         DOCUMENTOS.CODDOC = DOCPRODUCTOS.CODDOC AND DOCUMENTOS.MES = DOCPRODUCTOS.MES AND DOCUMENTOS.EMPNIT = DOCPRODUCTOS.EMPNIT AND 
                         DOCUMENTOS.ANIO = DOCPRODUCTOS.ANIO LEFT OUTER JOIN
                         TIPODOCUMENTOS ON DOCUMENTOS.CODDOC = TIPODOCUMENTOS.CODDOC AND DOCUMENTOS.EMPNIT = TIPODOCUMENTOS.EMPNIT
                WHERE    (TIPODOCUMENTOS.TIPODOC = 'FAC') 
                        AND (DOCUMENTOS.EMPNIT = @E) 
                        AND (DOCUMENTOS.CODEMBARQUE = @C) 
                        AND (DOCUMENTOS.STATUS <> 'A')
                ORDER BY DOCUMENTOS.CORRELATIVO
                       "

                Dim cmd As New SqlCommand(qry, cnh)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@C", codembarque)

                Dim dr As SqlDataReader = cmd.ExecuteReader
                Do While dr.Read
                    Dim cajas As Integer = CInt(Fix(Double.Parse(dr(21)) / Double.Parse(dr(20))))
                    Dim unidades As Integer = CInt(((Double.Parse(dr(21)) / Double.Parse(dr(20))) - cajas) * Integer.Parse(dr(20)))
                    tbl.Rows.Add(New Object() {
                                dr(0),'fecha
                                dr(1),'coddoc
                                dr(2),'correlativo
                                dr(3),'nit
                                dr(4),'nomcliente
                                dr(5),'dircliente
                                dr(6),'email
                                dr(7),'totalventa
                                dr(8),'obs
                                dr(9),'codembarque
                                dr(10),'lat
                                dr(11),'long
                                dr(12),'desrep
                                dr(13),'nomven
                                dr(14),'codprod
                                dr(15),'desprod
                                dr(16),'codmedida
                                dr(17),'cantidad
                                dr(18),'precio
                                dr(19), 'totalprecio     
                                dr(20), 'uxc
                                dr(21), 'total unidades     
                                cajas,'Embarque cajas
                                unidades, 'Embarque unidades
                                dr(23), 'REFERENCIA
                                dr(24), 'NEGOCIO
                    Integer.Parse(dr(22)), 'CODCLIENTE            
                                dr(25), 'TEL VENDEDOR
                                dr(26),  'TIPO PAGO (CONTADO O CREDITO)
                                dr(27),   'TELEFONO CLIENTE
                                dr(28), 'FEL UUDI
                                dr(29), 'FEL FECHA
                                dr(30), 'FEL SERIE
                                dr(31)  'FEL NUMERO
                    })
                Loop

                Dim objRpt As New ClassReports
                objRpt.getReportFEL(tbl, New rptPickingBoletas, False, "EMBARQUES_TICKET_FEL")

                r = True
            Catch ex As Exception
                MsgBox(ex.ToString)
                r = False
            End Try
        End Using

        Return r

    End Function


    Public Function rpt_TICKET_FEL(ByVal CODDOC As String, ByVal CORRELATIVO As Double) As Boolean
        Dim r As Boolean
        Dim tbl As New DataSet1.tblEmbarquesBoletasDataTable

        Using cnh As New SqlConnection(strSqlConectionString)
            Try


                If cnh.State <> ConnectionState.Open Then
                    cnh.Open()
                End If


                Dim qry As String = ""
                qry = "SELECT DOCUMENTOS.FECHA, 
                        DOCUMENTOS.CODDOC, 
                        DOCUMENTOS.CORRELATIVO, 
                        CLIENTES.NIT, 
                        ISNULL(CLIENTES.NOMBRECLIENTE, CLIENTES.NEGOCIO) AS NOMCLIENTE, 
                        CASE WHEN DOCUMENTOS.DOC_DIRCLIE = 'CIUDAD' THEN CLIENTES.DIRCLIENTE ELSE DOCUMENTOS.DOC_DIRCLIE END AS DIRCLIENTE, 
                        ISNULL(CLIENTES.EMAILCLIENTE, 'SN') AS EMAIL, 
                        DOCUMENTOS.TOTALPRECIO AS TOTALVENTA, 
                        ISNULL(DOCUMENTOS.OBS, 'SN') AS OBS, 
                        DOCUMENTOS.CODEMBARQUE, 
                        ISNULL(CLIENTES.LATITUDCLIENTE, '0') AS LAT, 
                        ISNULL(CLIENTES.LONGITUDCLIENTE, '0') AS LONG, 
                        ISNULL(REPARTIDORES.DESREP, 'SN') AS DESREP, 
                        ISNULL(EMPLEADOS.NOMEMPLEADO, 'SN') AS NOMVEN, 
                        DOCPRODUCTOS.CODPROD, 
                        ISNULL(DOCPRODUCTOS.DESPROD, 'SN') AS DESPROD, 
                         DOCPRODUCTOS.CODMEDIDA, 
                        DOCPRODUCTOS.CANTIDAD,
                          CASE WHEN DOCUMENTOS.OBSMARCA='FELCOSTO' THEN (DOCPRODUCTOS.COSTO * DOCUMENTOS.VALORENTREGA) ELSE DOCPRODUCTOS.PRECIO END AS PRECIO,  
                        CASE WHEN DOCUMENTOS.OBSMARCA='FELCOSTO' THEN (DOCPRODUCTOS.TOTALCOSTO * DOCUMENTOS.VALORENTREGA) ELSE DOCPRODUCTOS.TOTALPRECIO END AS TOTALPRECIO, 
                        PRODUCTOS.UXC, 
                        DOCPRODUCTOS.TOTALUNIDADES, 
                        ISNULL(CLIENTES.CODCLIENTE, '0') AS CODCLIENTE, 
                        CONCAT(ISNULL(CLIENTES.NEGOCIO, 'SN'), 
                        ISNULL(CLIENTES.PROVINCIA, 'SN')) AS REFERENCIA, 
                        ISNULL(CLIENTES.NEGOCIO, 'SN') AS NEGOCIO, 
                        EMPLEADOS.TELEFONOS AS TELVENDEDOR, 
                        ISNULL(DOCUMENTOS.TIPOPAGO, 'CONTADO') AS TIPOPAGO, 
                        ISNULL(CLIENTES.TELEFONOCLIENTE, 'SN') AS TELCLIE,
                        ISNULL(DOCUMENTOS.FEL_UUDI,'NO ES FACTURA CONTABLE') AS FEL_UUDI,
                        ISNULL(DOCUMENTOS.FEL_FECHA,DOCUMENTOS.FECHA) AS FEL_FECHA,
                        ISNULL(DOCUMENTOS.FEL_SERIE,DOCUMENTOS.CODDOC) AS FEL_SERIE,
                        ISNULL(DOCUMENTOS.FEL_NUMERO, DOCUMENTOS.CORRELATIVO) AS FEL_NUMERO
                    FROM REPARTIDORES RIGHT OUTER JOIN
                         EMBARQUES ON REPARTIDORES.CODREP = EMBARQUES.CODREP AND REPARTIDORES.EMPNIT = EMBARQUES.EMPNIT RIGHT OUTER JOIN
                         CLIENTES RIGHT OUTER JOIN
                         DOCUMENTOS ON CLIENTES.CODCLIENTE = DOCUMENTOS.CODCLIENTE AND CLIENTES.EMPNIT = DOCUMENTOS.EMPNIT LEFT OUTER JOIN
                         EMPLEADOS ON DOCUMENTOS.EMPNIT = EMPLEADOS.EMPNIT AND DOCUMENTOS.CODVEN = EMPLEADOS.CODEMPLEADO ON EMBARQUES.CODEMBARQUE = DOCUMENTOS.CODEMBARQUE AND 
                         EMBARQUES.EMPNIT = DOCUMENTOS.EMPNIT LEFT OUTER JOIN
                         PRODUCTOS RIGHT OUTER JOIN
                         DOCPRODUCTOS ON PRODUCTOS.CODPROD = DOCPRODUCTOS.CODPROD AND PRODUCTOS.EMPNIT = DOCPRODUCTOS.EMPNIT ON DOCUMENTOS.CORRELATIVO = DOCPRODUCTOS.CORRELATIVO AND 
                         DOCUMENTOS.CODDOC = DOCPRODUCTOS.CODDOC AND DOCUMENTOS.MES = DOCPRODUCTOS.MES AND DOCUMENTOS.EMPNIT = DOCPRODUCTOS.EMPNIT AND 
                         DOCUMENTOS.ANIO = DOCPRODUCTOS.ANIO LEFT OUTER JOIN
                         TIPODOCUMENTOS ON DOCUMENTOS.CODDOC = TIPODOCUMENTOS.CODDOC AND DOCUMENTOS.EMPNIT = TIPODOCUMENTOS.EMPNIT
                WHERE    (TIPODOCUMENTOS.TIPODOC = 'FAC') 
                        AND (DOCUMENTOS.EMPNIT = @E) 
                        AND (DOCUMENTOS.CODDOC = @D)
                        AND (DOCUMENTOS.CORRELATIVO = @N)
                ORDER BY DOCUMENTOS.CORRELATIVO
                       "

                Dim cmd As New SqlCommand(qry, cnh)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@D", CODDOC)
                cmd.Parameters.AddWithValue("@N", CORRELATIVO)

                Dim dr As SqlDataReader = cmd.ExecuteReader
                Do While dr.Read
                    Dim cajas As Integer = CInt(Fix(Double.Parse(dr(21)) / Double.Parse(dr(20))))
                    Dim unidades As Integer = CInt(((Double.Parse(dr(21)) / Double.Parse(dr(20))) - cajas) * Integer.Parse(dr(20)))
                    tbl.Rows.Add(New Object() {
                                dr(0),'fecha
                                dr(1),'coddoc
                                dr(2),'correlativo
                                dr(3),'nit
                                dr(4),'nomcliente
                                dr(5),'dircliente
                                dr(6),'email
                                dr(7),'totalventa
                                dr(8),'obs
                                dr(9),'codembarque
                                dr(10),'lat
                                dr(11),'long
                                dr(12),'desrep
                                dr(13),'nomven
                                dr(14),'codprod
                                dr(15),'desprod
                                dr(16),'codmedida
                                dr(17),'cantidad
                                dr(18),'precio
                                dr(19), 'totalprecio     
                                dr(20), 'uxc
                                dr(21), 'total unidades     
                                cajas,'Embarque cajas
                                unidades, 'Embarque unidades
                                dr(23), 'REFERENCIA
                                dr(24), 'NEGOCIO
                    Integer.Parse(dr(22)), 'CODCLIENTE            
                                dr(25), 'TEL VENDEDOR
                                dr(26),  'TIPO PAGO (CONTADO O CREDITO)
                                dr(27),   'TELEFONO CLIENTE
                                dr(28), 'FEL UUDI
                                dr(29), 'FEL FECHA
                                dr(30), 'FEL SERIE
                                dr(31)  'FEL NUMERO
                    })
                Loop




                Dim f As New SaveFileDialog
                f.ShowDialog()
                Dim ruta_archivo As String = f.FileName
                ruta_archivo = ruta_archivo + ".pdf"

                Dim objRpt As New ClassReports
                objRpt.getExportPdfFEL(tbl, New rptPickingBoletas, ruta_archivo, "EMBARQUES_TICKET_FEL")


                r = True
            Catch ex As Exception
                MsgBox(ex.ToString)
                r = False
            End Try
        End Using

        Return r

    End Function



    Public Function rptEmbarqueBoletasCambios(ByVal finicial As Date, ByVal ffinal As Date) As Boolean
        Dim r As Boolean
        Dim tbl As New DataSet1.tblEmbarquesBoletasDataTable

        Using cnh As New SqlConnection(strSqlConectionString)
            Try


                If cnh.State <> ConnectionState.Open Then
                    cnh.Open()
                End If


                Dim qry As String = ""
                qry = "SELECT        DOCUMENTOS.FECHA, DOCUMENTOS.CODDOC, DOCUMENTOS.CORRELATIVO, CLIENTES.NIT, DOCUMENTOS.DOC_NOMCLIE AS NOMCLIENTE, 
                         CASE WHEN DOCUMENTOS.DOC_DIRCLIE = 'CIUDAD' THEN CLIENTES.DIRCLIENTE ELSE DOCUMENTOS.DOC_DIRCLIE END AS DIRCLIENTE, ISNULL(CLIENTES.EMAILCLIENTE, 'SN') AS EMAIL, 
                         DOCUMENTOS.TOTALPRECIO AS TOTALVENTA, ISNULL(DOCUMENTOS.OBS, 'SN') AS OBS, DOCUMENTOS.CODEMBARQUE, ISNULL(CLIENTES.LATITUDCLIENTE, '0') AS LAT, ISNULL(CLIENTES.LONGITUDCLIENTE, '0') 
                         AS LONG, ISNULL(REPARTIDORES.DESREP, 'SN') AS DESREP, ISNULL(EMPLEADOS.NOMEMPLEADO, 'SN') AS NOMVEN, DOCPRODUCTOS.CODPROD, ISNULL(DOCPRODUCTOS.DESPROD, 'SN') AS DESPROD, 
                         DOCPRODUCTOS.CODMEDIDA, DOCPRODUCTOS.CANTIDAD, DOCPRODUCTOS.PRECIO, DOCPRODUCTOS.TOTALPRECIO, PRODUCTOS.UXC, DOCPRODUCTOS.TOTALUNIDADES, ISNULL(CLIENTES.CODCLIENTE, '0') 
                         AS CODCLIENTE, ISNULL(CLIENTES.PROVINCIA, 'SN') AS REFERENCIA, ISNULL(CLIENTES.NEGOCIO, 'SN') AS NEGOCIO, EMPLEADOS.TELEFONOS AS TELVENDEDOR, ISNULL(DOCUMENTOS.TIPOPAGO, 'CONTADO') 
                         AS TIPOPAGO, ISNULL(CLIENTES.TELEFONOCLIENTE, 'SN') AS TELCLIE
                    FROM            REPARTIDORES RIGHT OUTER JOIN
                         EMBARQUES ON REPARTIDORES.CODREP = EMBARQUES.CODREP AND REPARTIDORES.EMPNIT = EMBARQUES.EMPNIT RIGHT OUTER JOIN
                         CLIENTES RIGHT OUTER JOIN
                         DOCUMENTOS ON CLIENTES.CODCLIENTE = DOCUMENTOS.CODCLIENTE AND CLIENTES.EMPNIT = DOCUMENTOS.EMPNIT LEFT OUTER JOIN
                         EMPLEADOS ON DOCUMENTOS.EMPNIT = EMPLEADOS.EMPNIT AND DOCUMENTOS.CODVEN = EMPLEADOS.CODEMPLEADO ON EMBARQUES.CODEMBARQUE = DOCUMENTOS.CODEMBARQUE AND 
                         EMBARQUES.EMPNIT = DOCUMENTOS.EMPNIT LEFT OUTER JOIN
                         PRODUCTOS RIGHT OUTER JOIN
                         DOCPRODUCTOS ON PRODUCTOS.CODPROD = DOCPRODUCTOS.CODPROD AND PRODUCTOS.EMPNIT = DOCPRODUCTOS.EMPNIT ON DOCUMENTOS.CORRELATIVO = DOCPRODUCTOS.CORRELATIVO AND 
                         DOCUMENTOS.CODDOC = DOCPRODUCTOS.CODDOC AND DOCUMENTOS.MES = DOCPRODUCTOS.MES AND DOCUMENTOS.EMPNIT = DOCPRODUCTOS.EMPNIT AND 
                         DOCUMENTOS.ANIO = DOCPRODUCTOS.ANIO LEFT OUTER JOIN
                         TIPODOCUMENTOS ON DOCUMENTOS.CODDOC = TIPODOCUMENTOS.CODDOC AND DOCUMENTOS.EMPNIT = TIPODOCUMENTOS.EMPNIT
                    WHERE  (TIPODOCUMENTOS.TIPODOC = 'FAC') AND (DOCUMENTOS.EMPNIT = @E) AND (DOCUMENTOS.STATUS <> 'A') AND (DOCUMENTOS.FECHA BETWEEN @FI AND @FF)"

                Dim cmd As New SqlCommand(qry, cnh)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@FI", finicial)
                cmd.Parameters.AddWithValue("@FF", ffinal)

                Dim dr As SqlDataReader = cmd.ExecuteReader
                Do While dr.Read
                    Dim cajas As Integer = CInt(Fix(Double.Parse(dr(21)) / Double.Parse(dr(20))))
                    Dim unidades As Integer = CInt(((Double.Parse(dr(21)) / Double.Parse(dr(20))) - cajas) * Integer.Parse(dr(20)))
                    tbl.Rows.Add(New Object() {
                                dr(0),'fecha
                                dr(1),'coddoc
                                dr(2),'correlativo
                                dr(3),'nit
                                dr(4),'nomcliente
                                dr(5),'dircliente
                                dr(6),'email
                                dr(7),'totalventa
                                dr(8),'obs
                                dr(9),'codembarque
                                dr(10),'lat
                                dr(11),'long
                                dr(12),'desrep
                                dr(13),'nomven
                                dr(14),'codprod
                                dr(15),'desprod
                                dr(16),'codmedida
                                dr(17),'cantidad
                                dr(18),'precio
                                dr(19), 'totalprecio     
                                dr(20), 'uxc
                                dr(21), 'total unidades     
                                cajas,'Embarque cajas
                                unidades, 'Embarque unidades
                                dr(23), 'REFERENCIA
                                dr(24), 'NEGOCIO
                    Integer.Parse(dr(22)), 'CODCLIENTE            
                                dr(25), 'TEL VENDEDOR
                                dr(26),  'TIPO PAGO (CONTADO O CREDITO)
                                dr(27)   'TELEFONO CLIENTE
                    })
                Loop

                'Dim da As New SqlDataAdapter
                'da.SelectCommand = cmd
                'da.Fill(tbl)

                Dim objRpt As New ClassReports
                objRpt.getReport(tbl, New rptPickingBoletas, False, "EMBARQUE_BOLETAS")

                r = True
            Catch ex As Exception
                MsgBox(ex.ToString)
                r = False
            End Try
        End Using

        Return r

    End Function




End Class

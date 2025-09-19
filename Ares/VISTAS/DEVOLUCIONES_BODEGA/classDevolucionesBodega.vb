
Imports System.Data.SqlClient

Public Class classDevolucionesBodega

    Sub New()

    End Sub

    Public Function get_tbl_embarques_devbodega() As DataTable

        Dim tbl As New DataTable


        Try

            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("SELECT CODEMBARQUE, DESCRIPCION
                FROM EMBARQUES 
                WHERE EMPNIT=@E
                AND FINALIZADO='NO';", cn)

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


    Public Function get_tbl_documentos_devbodega(ByVal _filtro As String) As DataTable

        Dim tbl As New DS_bodega.tblDocumentosBodegaDataTable

        Dim filtro As String = _filtro

        Try

            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("
                        SELECT DOCUMENTOS.CODDOC, DOCUMENTOS.CORRELATIVO, DOCUMENTOS.FECHA, DOCUMENTOS.DOC_NIT AS NIT, DOCUMENTOS.DOC_NOMCLIE AS CLIENTE, 
						    DOCUMENTOS.DOC_DIRCLIE AS DIRECCION, 
                            SUM((DOCPRODUCTOS.PRECIO / DOCPRODUCTOS.EQUIVALE) * ISNULL(DOCPRODUCTOS.TOTALUNIDADES_DEVUELTAS, 0)) AS IMPORTE, 
						    DOCUMENTOS.CODEMBARQUE AS EMBARQUE, 
						    EMPLEADOS.NOMEMPLEADO
                        FROM DOCUMENTOS LEFT OUTER JOIN
                            EMPLEADOS ON DOCUMENTOS.CODVEN = EMPLEADOS.CODEMPLEADO AND DOCUMENTOS.EMPNIT = EMPLEADOS.EMPNIT LEFT OUTER JOIN
                            DOCPRODUCTOS ON DOCUMENTOS.CORRELATIVO = DOCPRODUCTOS.CORRELATIVO AND DOCUMENTOS.CODDOC = DOCPRODUCTOS.CODDOC AND DOCUMENTOS.EMPNIT = DOCPRODUCTOS.EMPNIT LEFT OUTER JOIN
                            TIPODOCUMENTOS ON DOCUMENTOS.EMPNIT = TIPODOCUMENTOS.EMPNIT AND DOCUMENTOS.CODDOC = TIPODOCUMENTOS.CODDOC
                        WHERE (DOCUMENTOS.EMPNIT = @E) AND (DOCUMENTOS.STATUS <> 'A') AND (DOCUMENTOS.CODEMBARQUE = @C) AND (TIPODOCUMENTOS.TIPODOC IN ('FAC', 'FEF', 'FEC', 'FES', 'FPC', 'FCP')) AND 
                            (ISNULL(DOCPRODUCTOS.TOTALUNIDADES_DEVUELTAS, 0) <> 0)
                        GROUP BY DOCUMENTOS.CODDOC, DOCUMENTOS.CORRELATIVO, DOCUMENTOS.FECHA, DOCUMENTOS.DOC_NIT, DOCUMENTOS.DOC_NOMCLIE, DOCUMENTOS.DOC_DIRCLIE, DOCUMENTOS.CODEMBARQUE, 
                            EMPLEADOS.NOMEMPLEADO
                        ", cn)

                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@C", filtro)
                Dim da As New SqlDataAdapter
                da.SelectCommand = cmd
                da.Fill(tbl)

            End Using

        Catch ex As Exception
            tbl = Nothing
        End Try

        Return tbl


    End Function


    Public Function get_tbl_detalle_devolucion(ByVal coddoc As String, ByVal correlativo As Double) As DataTable

        Dim tbl As New DataTable


        Try

            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("
                SELECT 
                    CODPROD, 
                    DESPROD, 
                    TOTALUNIDADES AS UNVENDIDAS, 
                    TOTALUNIDADES_DEVUELTAS AS UNDEVUELTAS, 
                    (ISNULL(TOTALUNIDADES_DEVUELTAS,0)*(PRECIO/EQUIVALE)) AS IMPORTE,
                    (ISNULL(TOTALUNIDADES_DEVUELTAS,0)*(COSTO/EQUIVALE)) AS TOTALCOSTO
                FROM DOCPRODUCTOS 
                WHERE EMPNIT=@E AND CODDOC=@D 
                AND CORRELATIVO=@N AND ISNULL(TOTALUNIDADES_DEVUELTAS,0)<>0
                ", cn)

                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@D", coddoc)
                cmd.Parameters.AddWithValue("@N", correlativo)
                Dim da As New SqlDataAdapter
                da.SelectCommand = cmd
                da.Fill(tbl)

            End Using

        Catch ex As Exception
            tbl = Nothing
        End Try

        Return tbl


    End Function



    Public Function insert_devolucion_fac(ByVal coddoc_fac As String, ByVal correlativo_fac As Double,
                                          ByVal coddoc_dev As String, ByVal correlativo_dev As Double,
                                          ByVal fecha As Date, ByVal obs As String,
                                          ByVal totalcosto As Double, ByVal totalprecio As Double) As Boolean

        Dim r As Boolean


        Dim tbl_documentos As New DataTable
        Dim tbl_docproductos As New DataTable


        Try

            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd_productos As New SqlCommand("
                INSERT INTO DOCPRODUCTOS 
                    (EMPNIT,ANIO,MES,DIA
                    ,CODDOC,CORRELATIVO,CODPROD,DESPROD
                    ,CODMEDIDA,CANTIDAD,CANTIDADBONIF,EQUIVALE
                    ,TOTALUNIDADES,TOTALBONIF,COSTO,PRECIO
                    ,TOTALCOSTO,TOTALPRECIO,ENTREGADOS_TOTALUNIDADES,ENTREGADOS_TOTALCOSTO
                    ,ENTREGADOS_TOTALPRECIO,COSTOANTERIOR,COSTOPROMEDIO,CODBODEGAENTRADA
                    ,CODBODEGASALIDA,DESCUENTO,PORCDESCUENTO,NOSERIE
                    ,EXENTO,OBS,TOTALIVA,TOTALSINIVA
                    ,TIPOPROD,TIPOPRECIO,LASTUPDATE,TOTALUNIDADES_DEVUELTAS)
                SELECT EMPNIT,@A AS ANIO,@M AS MES,@D AS DIA
                    ,@CODDOC_DEV AS CODDOC,@CORRELATIVO_DEV AS CORRELATIVO,CODPROD,DESPROD
                    ,CODMEDIDA,(TOTALUNIDADES_DEVUELTAS/EQUIVALE) AS CANTIDAD,CANTIDADBONIF,EQUIVALE
                    ,TOTALUNIDADES_DEVUELTAS AS TOTALUNIDADES,TOTALBONIF,COSTO,PRECIO
                    ,(COSTO * (TOTALUNIDADES_DEVUELTAS/EQUIVALE)) AS TOTALCOSTO
                    ,(PRECIO * (TOTALUNIDADES_DEVUELTAS/EQUIVALE)) AS TOTALPRECIO
                    ,TOTALUNIDADES_DEVUELTAS AS ENTREGADOS_TOTALUNIDADES
                    ,(COSTO * (TOTALUNIDADES_DEVUELTAS/EQUIVALE)) AS ENTREGADOS_TOTALCOSTO
                    ,(PRECIO * (TOTALUNIDADES_DEVUELTAS/EQUIVALE)) AS ENTREGADOS_TOTALPRECIO
                    ,COSTOANTERIOR,COSTOPROMEDIO,CODBODEGAENTRADA
                    ,CODBODEGASALIDA,DESCUENTO,PORCDESCUENTO,NOSERIE
                    ,EXENTO,OBS,TOTALIVA,TOTALSINIVA
                    ,TIPOPROD,TIPOPRECIO,LASTUPDATE,0 AS TOTALUNIDADES_DEVUELTAS
                FROM DOCPRODUCTOS
                WHERE EMPNIT=@E 
                        AND CODDOC=@CODDOC_FAC 
                        AND CORRELATIVO=@CORRELATIVO_FAC
                        AND ISNULL(TOTALUNIDADES_DEVUELTAS,0)<>0
                ", cn)
                cmd_productos.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd_productos.Parameters.AddWithValue("@A", fecha.Year)
                cmd_productos.Parameters.AddWithValue("@M", fecha.Month)
                cmd_productos.Parameters.AddWithValue("@D", fecha.Day)
                cmd_productos.Parameters.AddWithValue("@CODDOC_DEV", coddoc_dev)
                cmd_productos.Parameters.AddWithValue("@CORRELATIVO_DEV", correlativo_dev)
                cmd_productos.Parameters.AddWithValue("@CODDOC_FAC", coddoc_fac)
                cmd_productos.Parameters.AddWithValue("@CORRELATIVO_FAC", correlativo_fac)
                Dim i As Integer = cmd_productos.ExecuteNonQuery()

                If i > 0 Then
                    r = True
                Else

                    r = False
                    Return r
                    Exit Function
                End If


                Dim cmd As New SqlCommand("
                    INSERT INTO DOCUMENTOS (
                        EMPNIT,ANIO,MES,DIA
                        ,FECHA,HORA,MINUTO,CODDOC
                        ,CORRELATIVO,CODCLIENTE,DOC_NIT,DOC_NOMCLIE
                        ,DOC_DIRCLIE,TOTALCOSTO,TOTALPRECIO,CODEMBARQUE
                        ,STATUS,USUARIO,CONCRE,CORTE
                        ,SERIEFAC,NOFAC,CODVEN,NOCORTE
                        ,PAGO,VUELTO,MARCA,OBS
                        ,DOC_SALDO,DOC_ABONO,OBSMARCA,TOTALDESCUENTO
                        ,CODCAJA,TOTALTARJETA,RECARGOTARJETA,CODREP
                        ,DIRENTREGA,NOGUIA,VALORENTREGA,TOTALEXENTO
                        ,LAT,LONG,TIPOPAGO,NODOCPAGO
                        ,VENCIMIENTO,DIASCREDITO,TOTALIVA,TOTALSINIVA
                        ,DOC_ABONOINICIAL,TIPO_NIT)
                    SELECT  
                        EMPNIT,@A AS ANIO,@M AS MES,@D AS DIA
                        ,@F AS FECHA,@H AS HORA,@MIN AS MINUTO,@CODDOC_DEV AS CODDOC
                        ,@CORRELATIVO_DEV AS CORRELATIVO,CODCLIENTE,DOC_NIT,DOC_NOMCLIE
                        ,DOC_DIRCLIE,@TOTALCOSTO AS TOTALCOSTO,@TOTALPRECIO AS TOTALPRECIO,CODEMBARQUE
                        ,'O' AS STATUS,USUARIO,'CON' AS CONCRE,'NO' AS CORTE
                        ,@CODDOC AS SERIEFAC,@CORRELATIVO AS NOFAC,CODVEN,NOCORTE
                        ,@TOTALPRECIO AS PAGO,0 AS VUELTO,MARCA,@OBS AS OBS
                        ,0 AS DOC_SALDO,@TOTALPRECIO AS DOC_ABONO,'GENERADO DESDE BODEGA' AS OBSMARCA,0 AS TOTALDESCUENTO
                        ,CODCAJA,0 AS TOTALTARJETA,0 AS RECARGOTARJETA,CODREP
                        ,DIRENTREGA,NOGUIA,VALORENTREGA,TOTALEXENTO
                        ,LAT,LONG,TIPOPAGO,NODOCPAGO
                        ,VENCIMIENTO,DIASCREDITO,0 AS TOTALIVA,0 AS TOTALSINIVA
                        ,0 AS DOC_ABONOINICIAL,TIPO_NIT
                    FROM DOCUMENTOS
                    WHERE EMPNIT=@E AND CODDOC=@CODDOC AND CORRELATIVO=@CORRELATIVO;
                ", cn)

                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@A", fecha.Year)
                cmd.Parameters.AddWithValue("@M", fecha.Month)
                cmd.Parameters.AddWithValue("@F", fecha)
                cmd.Parameters.AddWithValue("@D", fecha.Day)
                cmd.Parameters.AddWithValue("@H", Now.Hour)
                cmd.Parameters.AddWithValue("@MIN", Now.Minute)
                cmd.Parameters.AddWithValue("@CODDOC_DEV", coddoc_dev)
                cmd.Parameters.AddWithValue("@CORRELATIVO_DEV", correlativo_dev)
                cmd.Parameters.AddWithValue("@OBS", obs)
                cmd.Parameters.AddWithValue("@CODDOC", coddoc_fac)
                cmd.Parameters.AddWithValue("@CORRELATIVO", correlativo_fac)
                cmd.Parameters.AddWithValue("@TOTALCOSTO", totalcosto)
                cmd.Parameters.AddWithValue("@TOTALPRECIO", totalprecio)

                Dim idoc As Integer = cmd.ExecuteNonQuery

                Dim cmdupd As New SqlCommand("
                    UPDATE DOCUMENTOS SET STATUS='D' 
                        WHERE EMPNIT=@E AND CODDOC=@D AND CORRELATIVO=@N;
                    UPDATE DOCPRODUCTOS SET TOTALUNIDADES_DEVUELTAS=0 
                        WHERE EMPNIT=@E AND CODDOC=@D AND CORRELATIVO=@N;", cn)
                cmdupd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmdupd.Parameters.AddWithValue("@D", coddoc_fac)
                cmdupd.Parameters.AddWithValue("@N", correlativo_fac)
                cmdupd.ExecuteNonQuery()

                r = True

            End Using

        Catch ex As Exception
            GlobalDesError = ex.ToString
            r = False
        End Try


        Return r


    End Function



End Class

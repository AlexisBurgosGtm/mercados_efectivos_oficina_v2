
Imports System.Data.SqlClient

Public Class classConta

    Sub New(ByVal form As String)


        Select Case form
            Case "FORMATOS"
                Call createTableFormatos()
            Case "CUENTAS"
                Call createTableCuentas()
            Case "POLIZAS"
                Call createTablePolizas()
            Case "PARTIDA_FORMATOS"
                Call createTablePartidaFormato()
            Case "LDIARIO"


            Case "LMAYOR"


            Case "LBALANCE"


        End Select



    End Sub

#Region " ** POLIZAS ** "

    Public Function createTablePolizas() As Boolean

        Dim r As Boolean

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("CREATE TABLE [dbo].[CONTA_POLIZAS](
	                                        [ID] [int] IDENTITY(1,1) NOT NULL,
	                                        [EMPNIT] [varchar](50) NULL,
	                                        [FECHA] [date] NULL,
                                            [MES] [int] NULL,
                                            [ANIO] [int] NULL,
	                                        [NOPOLIZA] [float] NULL,
	                                        [DESPOLIZA] [varchar](255) NULL,
	                                        [FECHAFIN] [date] NULL,
                                            [ACTIVO] [varchar](2) NULL
                                        ) ON [PRIMARY]", cn)
                Dim i As Integer = cmd.ExecuteNonQuery

                If i <> 0 Then
                    r = True
                Else
                    r = False
                End If


            End Using
        Catch ex As Exception
            r = False
        End Try

        Return r

    End Function

    Public Function verify_nopoliza(ByVal empnit As String, ByVal nopoliza As Double, ByVal mes As Integer, ByVal anio As Integer) As Boolean

        Dim r As Boolean

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("SELECT NOPOLIZA FROM CONTA_POLIZAS
                                        WHERE EMPNIT=@E AND NOPOLIZA@NOPOLIZA AND MES=@M AND ANIO=@A", cn)
                cmd.Parameters.AddWithValue("@E", empnit)
                cmd.Parameters.AddWithValue("@NOPOLIZA", nopoliza)
                cmd.Parameters.AddWithValue("@M", mes)
                cmd.Parameters.AddWithValue("@A", anio)
                Dim dr As SqlDataReader = cmd.ExecuteReader
                dr.Read()
                r = dr.HasRows

            End Using
        Catch ex As Exception
            r = False
        End Try

        Return r

    End Function

    Public Function insert_poliza(ByVal empnit As String, ByVal fecha As Date, ByVal nopoliza As Double, ByVal despoliza As String, ByVal fechafin As Date) As Boolean

        Dim r As Boolean

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("INSERT INTO CONTA_POLIZAS 
	                                            (EMPNIT,FECHA,NOPOLIZA,DESPOLIZA,FECHAFIN,ACTIVO,MES,ANIO) 
	                                            VALUES 
                                                (@E,@FECHA,@NOPOLIZA,@DESPOLIZA,@FECHAFIN,'SI',@M,@A)", cn)
                cmd.Parameters.AddWithValue("@E", empnit)
                cmd.Parameters.AddWithValue("@M", fecha.Month)
                cmd.Parameters.AddWithValue("@A", fecha.Year)
                cmd.Parameters.AddWithValue("@FECHA", fecha)
                cmd.Parameters.AddWithValue("@NOPOLIZA", nopoliza)
                cmd.Parameters.AddWithValue("@DESPOLIZA", despoliza)
                cmd.Parameters.AddWithValue("@FECHAFIN", fechafin)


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

    Public Function edit_poliza(ByVal empnit As String, ByVal id As Integer, ByVal fecha As Date, ByVal nopoliza As Double, ByVal despoliza As String, ByVal fechafin As Date) As Boolean

        Dim r As Boolean

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("UPDATE CONTA_POLIZAS
                                                SET FECHA=@FECHA,
                                                     DESPOLIZA=@DESPOLIZA,
                                                        FECHAFIN=@FECHAFIN,
                                                        MES=@M,
                                                        ANIO=@A
	                                            WHERE EMPNIT=@E AND ID=@ID
	                                            ", cn)
                cmd.Parameters.AddWithValue("@E", empnit)
                cmd.Parameters.AddWithValue("@ID", id)
                cmd.Parameters.AddWithValue("@FECHA", fecha)
                cmd.Parameters.AddWithValue("@M", fecha.Month)
                cmd.Parameters.AddWithValue("@A", fecha.Year)
                cmd.Parameters.AddWithValue("@NOPOLIZA", nopoliza)
                cmd.Parameters.AddWithValue("@DESPOLIZA", despoliza)
                cmd.Parameters.AddWithValue("@FECHAFIN", fechafin)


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

    Public Function tbl_polizas(ByVal empnit As String, ByVal mes As Integer, ByVal anio As Integer) As DataTable

        Dim tbl As New DataTable

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("SELECT ID,FECHA, NOPOLIZA, DESPOLIZA,FECHAFIN, ACTIVO FROM CONTA_POLIZAS WHERE EMPNIT=@E AND MES=@M AND ANIO=@A", cn)
                cmd.Parameters.AddWithValue("@E", empnit)
                cmd.Parameters.AddWithValue("@M", mes)
                cmd.Parameters.AddWithValue("@A", anio)

                Dim da As New SqlDataAdapter
                da.SelectCommand = cmd
                da.Fill(tbl)

            End Using
        Catch ex As Exception

            MsgBox(ex.ToString)

            tbl = Nothing
        End Try

        Return tbl

    End Function

    Public Function delete_poliza(ByVal empnit As String, ByVal idpoliza As Integer) As Boolean

        Dim r As Boolean

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("DELETE FROM CONTA_POLIZAS WHERE EMPNIT=@E AND ID=@ID", cn)
                cmd.Parameters.AddWithValue("@E", empnit)
                cmd.Parameters.AddWithValue("@ID", idpoliza)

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

    Public Function activar_poliza(ByVal empnit As String, ByVal idpoliza As Integer) As Boolean

        Dim r As Boolean

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("UPDATE CONTA_POLIZAS SET ACTIVO='SI' WHERE EMPNIT=@E AND ID=@ID", cn)
                cmd.Parameters.AddWithValue("@E", empnit)
                cmd.Parameters.AddWithValue("@ID", idpoliza)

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

    Public Function desactivar_poliza(ByVal empnit As String, ByVal idpoliza As Integer) As Boolean

        Dim r As Boolean

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("UPDATE CONTA_POLIZAS SET ACTIVO='NO' WHERE EMPNIT=@E AND ID=@ID", cn)
                cmd.Parameters.AddWithValue("@E", empnit)
                cmd.Parameters.AddWithValue("@ID", idpoliza)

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


#End Region



#Region " ** CUENTAS ** "

    Public Function createTableCuentas() As Boolean

        Dim r As Boolean

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("CREATE TABLE [dbo].[CONTA_CUENTAS](
	                                        [ID] [int] IDENTITY(1,1) NOT NULL,
	                                        [EMPNIT] [varchar](50) NULL,
	                                        [CODCUENTA] [varchar](50) NULL,
	                                        [DESCRIPCION] [varchar](255) NULL,
	                                        [NIVEL] [int] NULL,
	                                        [DA] [varchar](1) NULL,
	                                        [PD] [varchar](1) NULL,
	                                        [ESTFIN] [varchar](20) NULL,
	                                        [TIPOEF] [varchar](2) NULL,
	                                        [ACTIVO] [varchar](2) NULL
                                        ) ON [PRIMARY]", cn)
                Dim i As Integer = cmd.ExecuteNonQuery

                If i <> 0 Then
                    r = True
                Else
                    r = False
                End If


            End Using
        Catch ex As Exception
            r = False
        End Try

        Return r

    End Function


    Public Function verify_cuenta(ByVal empnit As String, ByVal codcuenta As String) As Boolean

        Dim r As Boolean

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("SELECT ID, CODCUENTA FROM CONTA_CUENTAS WHERE EMPNIT=@E AND CODCUENTA=@CODCUENTA", cn)
                cmd.Parameters.AddWithValue("@E", empnit)
                cmd.Parameters.AddWithValue("@CODCUENTA", codcuenta)
                Dim dr As SqlDataReader = cmd.ExecuteReader
                dr.Read()
                r = dr.HasRows

            End Using
        Catch ex As Exception
            r = False
        End Try

        Return r

    End Function

    Public Function tbl_cuentas(ByVal empnit As String) As DataTable

        Dim tbl As New DataTable

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("SELECT ID, CODCUENTA, DESCRIPCION, NIVEL, DA, PD, ESTFIN, TIPOEF, ACTIVO FROM CONTA_CUENTAS WHERE EMPNIT=@E", cn)
                cmd.Parameters.AddWithValue("@E", empnit)
                Dim da As New SqlDataAdapter
                da.SelectCommand = cmd
                da.Fill(tbl)

            End Using
        Catch ex As Exception
            tbl = Nothing
        End Try

        Return tbl

    End Function

    Public Function insert_cuenta(ByVal empnit As String, ByVal codcuenta As String, ByVal descuenta As String,
                                   ByVal nivel As Integer, ByVal activo As String, ByVal da As String, ByVal pd As String,
                                  ByVal estfin As String, ByVal tipoef As String) As Boolean

        Dim r As Boolean

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("INSERT INTO CONTA_CUENTAS 
	                                            (EMPNIT,CODCUENTA,DESCRIPCION,NIVEL,ACTIVO,DA,PD,ESTFIN,TIPOEF) 
	                                            VALUES 
                                                (@E,@CODCUENTA,@DESCRIPCION,@NIVEL,@ACTIVO,@DA,@PD,@ESTFIN,@TIPOEF)", cn)
                cmd.Parameters.AddWithValue("@E", empnit)
                cmd.Parameters.AddWithValue("@CODCUENTA", codcuenta)
                cmd.Parameters.AddWithValue("@DESCRIPCION", descuenta)
                cmd.Parameters.AddWithValue("@NIVEL", nivel)
                cmd.Parameters.AddWithValue("@ACTIVO", activo)
                cmd.Parameters.AddWithValue("@DA", da)
                cmd.Parameters.AddWithValue("@PD", pd)
                cmd.Parameters.AddWithValue("@ESTFIN", estfin)
                cmd.Parameters.AddWithValue("@TIPOEF", tipoef)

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

    Public Function edit_cuenta(ByVal empnit As String, ByVal codcuenta As String, ByVal descuenta As String,
                                   ByVal nivel As Integer, ByVal da As String, ByVal pd As String,
                                  ByVal estfin As String, ByVal tipoef As String) As Boolean

        Dim r As Boolean

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("UPDATE CONTA_CUENTAS SET
	                                            DESCRIPCION=@DESCRIPCION,
                                                NIVEL=@NIVEL,
                                                DA=@DA,
                                                PD=@PD,
                                                ESTFIN=@ESTFIN,
                                                TIPOEF=@TIPOEF 
	                                            WHERE EMPNIT=@E AND CODCUENTA=@CODCUENTA", cn)
                cmd.Parameters.AddWithValue("@E", empnit)
                cmd.Parameters.AddWithValue("@CODCUENTA", codcuenta)
                cmd.Parameters.AddWithValue("@DESCRIPCION", descuenta)
                cmd.Parameters.AddWithValue("@NIVEL", nivel)
                cmd.Parameters.AddWithValue("@DA", da)
                cmd.Parameters.AddWithValue("@PD", pd)
                cmd.Parameters.AddWithValue("@ESTFIN", estfin)
                cmd.Parameters.AddWithValue("@TIPOEF", tipoef)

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

    Public Function activar_cuenta(ByVal empnit As String, ByVal codcuenta As String) As Boolean

        Dim r As Boolean

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("UPDATE CONTA_CUENTAS
                                            SET ACTIVO='SI'    
                                            WHERE EMPNIT=@E AND CODCUENTA=@CODCUENTA", cn)
                cmd.Parameters.AddWithValue("@E", empnit)
                cmd.Parameters.AddWithValue("@CODCUENTA", codcuenta)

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

    Public Function desactivar_cuenta(ByVal empnit As String, ByVal codcuenta As String) As Boolean

        Dim r As Boolean

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("UPDATE CONTA_CUENTAS
                                            SET ACTIVO='NO'    
                                            WHERE EMPNIT=@E AND CODCUENTA=@CODCUENTA", cn)
                cmd.Parameters.AddWithValue("@E", empnit)
                cmd.Parameters.AddWithValue("@CODCUENTA", codcuenta)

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

    Public Function tbl_debe_haber() As DataTable

        Dim tbl As New DataTable

        With tbl.Columns
            .Add("CODIGO", GetType(String))
            .Add("DESCRIPCION", GetType(String))
        End With

        With tbl.Rows
            .Add(New Object() {"IVA", "IVA"})
            .Add(New Object() {"SUBTOTAL", "SUBTOTAL"})
            .Add(New Object() {"TOTAL", "TOTAL"})
            .Add(New Object() {"DESCUENTO", "DESCUENTO"})
            .Add(New Object() {"LCREDITO", "LINEA DE CREDITO"})
            .Add(New Object() {"RETENCION", "RETENCION"})
            .Add(New Object() {"COSTO", "COSTO DE VENTA"})
        End With

        Return tbl

    End Function




    Public Function delete_cuenta(ByVal empnit As String, ByVal codcuenta As String) As Boolean

        Dim r As Boolean

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("DELETE FROM CONTA_CUENTAS WHERE EMPNIT=@E AND CODCUENTA=@CODCUENTA", cn)
                cmd.Parameters.AddWithValue("@E", empnit)
                cmd.Parameters.AddWithValue("@CODCUENTA", codcuenta)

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

#End Region



#Region " ** FORMATOS ** "

    Public Function createTableFormatos() As Boolean

        Dim r As Boolean

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("CREATE TABLE [dbo].[CONTA_FORMATOS](
	                                        [ID] [int] IDENTITY(1,1) NOT NULL,
	                                        [EMPNIT] [varchar](50) NULL,
	                                        [CODFORMATO] [varchar](50) NULL,
	                                        [DESFORMATO] [varchar](255) NULL
                                        ) ON [PRIMARY]", cn)
                Dim i As Integer = cmd.ExecuteNonQuery

                If i <> 0 Then
                    r = True
                Else
                    r = False
                End If


            End Using
        Catch ex As Exception
            r = False
        End Try

        Return r

    End Function

    Public Function verify_codformato(ByVal empnit As String, ByVal codformato As String) As Boolean

        Dim r As Boolean

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("SELECT ID, CODFORMATO FROM CONTA_FORMATOS WHERE EMPNIT=@E AND CODFORMATO=@CODFORMATO", cn)
                cmd.Parameters.AddWithValue("@E", empnit)
                cmd.Parameters.AddWithValue("@CODFORMATO", codformato)
                Dim dr As SqlDataReader = cmd.ExecuteReader
                dr.Read()
                r = dr.HasRows

            End Using
        Catch ex As Exception
            r = False
        End Try

        Return r

    End Function

    Public Function insert_formato(ByVal empnit As String, ByVal codformato As String, ByVal desformato As String) As Boolean

        Dim r As Boolean

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("INSERT INTO CONTA_FORMATOS(EMPNIT,CODFORMATO,DESFORMATO) VALUES (@E,@CODFORMATO,@DESFORMATO)", cn)
                cmd.Parameters.AddWithValue("@E", empnit)
                cmd.Parameters.AddWithValue("@CODFORMATO", codformato)
                cmd.Parameters.AddWithValue("@DESFORMATO", desformato)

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

    Public Function edit_formato(ByVal empnit As String, ByVal codformato As String, ByVal desformato As String) As Boolean

        Dim r As Boolean

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("UPDATE CONTA_FORMATOS SET DESFORMATO=@DESFORMATO WHERE EMPNIT=@E AND CODFORMATO=@CODFORMATO", cn)
                cmd.Parameters.AddWithValue("@E", empnit)
                cmd.Parameters.AddWithValue("@CODFORMATO", codformato)
                cmd.Parameters.AddWithValue("@DESFORMATO", desformato)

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


    Public Function delete_formato(ByVal empnit As String, ByVal codformato As String) As Boolean

        Dim r As Boolean

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("DELETE FROM CONTA_FORMATOS WHERE EMPNIT=@E AND CODFORMATO=@CODFORMATO", cn)
                cmd.Parameters.AddWithValue("@E", empnit)
                cmd.Parameters.AddWithValue("@CODFORMATO", codformato)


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

    Public Function tbl_formatos(ByVal empnit As String) As DataTable

        Dim tbl As New DataTable

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("SELECT ID, CODFORMATO, DESFORMATO FROM CONTA_FORMATOS WHERE EMPNIT=@E", cn)
                cmd.Parameters.AddWithValue("@E", empnit)
                Dim da As New SqlDataAdapter
                da.SelectCommand = cmd
                da.Fill(tbl)

            End Using
        Catch ex As Exception
            tbl = Nothing
        End Try

        Return tbl

    End Function


#End Region


#Region " ** PARTIDA DEL FORMATO ** "

    Public Function createTablePartidaFormato() As Boolean

        Dim r As Boolean

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("CREATE TABLE [dbo].[CONTA_FORMATOS_PARTIDAS](
	                                        [ID] [int] IDENTITY(1,1) NOT NULL,
	                                        [EMPNIT] [varchar](50) NULL,
	                                        [CODFORMATO] [varchar](50) NULL,
	                                        [CODCUENTA] [varchar](50) NULL,
	                                        [DEBE] [varchar](50) NULL,
	                                        [HABER] [varchar](50) NULL,
                                            [CENTRO_COSTO] [varchar](3) NULL
                                        ) ON [PRIMARY]", cn)
                Dim i As Integer = cmd.ExecuteNonQuery

                If i <> 0 Then
                    r = True
                Else
                    r = False
                End If


            End Using
        Catch ex As Exception
            r = False
        End Try

        Return r

    End Function


    Public Function insert_cuenta_formato(ByVal empnit As String, ByVal codformato As String, ByVal codcuenta As String, ByVal debe As String,
                                   ByVal haber As String, ByVal centrocosto As String) As Boolean

        Dim r As Boolean


        Dim valorDebe As String = ""
        Dim valorHaber As String = ""

        If debe = "DEBE" Then
            valorDebe = haber
            valorHaber = ""
        Else
            valorDebe = ""
            valorHaber = haber
        End If


        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("INSERT INTO CONTA_FORMATOS_PARTIDAS 
	                                            (EMPNIT,CODFORMATO,CODCUENTA,DEBE,HABER,CENTRO_COSTO) 
	                                            VALUES 
                                                (@E,@CODFORMATO,@CODCUENTA,@DEBE,@HABER,@CENTRO_COSTO)", cn)
                cmd.Parameters.AddWithValue("@E", empnit)
                cmd.Parameters.AddWithValue("@CODCUENTA", codcuenta)
                cmd.Parameters.AddWithValue("@CODFORMATO", codformato)
                cmd.Parameters.AddWithValue("@DEBE", valorDebe)
                cmd.Parameters.AddWithValue("@HABER", valorHaber)
                cmd.Parameters.AddWithValue("@CENTRO_COSTO", centrocosto)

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

    Public Function tbl_formato_partida(ByVal empnit As String, ByVal codformato As String) As DataTable

        Dim tbl As New DataTable

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("SELECT CONTA_FORMATOS_PARTIDAS.ID, CONTA_FORMATOS_PARTIDAS.EMPNIT, CONTA_FORMATOS_PARTIDAS.CODFORMATO, CONTA_FORMATOS_PARTIDAS.CODCUENTA, CONTA_CUENTAS.DESCRIPCION AS DESCUENTA, 
                                            CONTA_FORMATOS_PARTIDAS.DEBE, CONTA_FORMATOS_PARTIDAS.HABER, CONTA_FORMATOS_PARTIDAS.CENTRO_COSTO
                                        FROM CONTA_FORMATOS_PARTIDAS LEFT OUTER JOIN
                                            CONTA_CUENTAS ON CONTA_FORMATOS_PARTIDAS.CODCUENTA = CONTA_CUENTAS.CODCUENTA AND CONTA_FORMATOS_PARTIDAS.EMPNIT = CONTA_CUENTAS.EMPNIT
                                        WHERE (CONTA_FORMATOS_PARTIDAS.EMPNIT = @E) AND (CONTA_FORMATOS_PARTIDAS.CODFORMATO = @CODFORMATO)", cn)
                cmd.Parameters.AddWithValue("@E", empnit)
                cmd.Parameters.AddWithValue("@CODFORMATO", codformato)

                Dim da As New SqlDataAdapter
                da.SelectCommand = cmd
                da.Fill(tbl)

            End Using
        Catch ex As Exception
            tbl = Nothing
        End Try

        Return tbl

    End Function

    Public Function delete_cuenta_formato(ByVal empnit As String, ByVal idformatocuenta As Integer) As Boolean

        Dim r As Boolean

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("DELETE FROM CONTA_FORMATOS_PARTIDAS WHERE EMPNIT=@E AND ID=@ID", cn)
                cmd.Parameters.AddWithValue("@E", empnit)
                cmd.Parameters.AddWithValue("@ID", idformatocuenta)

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

    Public Function tbl_formatos_cuentas_formato(ByVal empnit As String, ByVal codformato As String) As DataTable

        Dim tbl As New DataTable

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("SELECT CONTA_FORMATOS_PARTIDAS.CODCUENTA, CONTA_CUENTAS.DESCRIPCION AS DESCUENTA, 
                                            CONTA_FORMATOS_PARTIDAS.DEBE, CONTA_FORMATOS_PARTIDAS.HABER, CONTA_FORMATOS_PARTIDAS.CENTRO_COSTO
                                        FROM CONTA_FORMATOS_PARTIDAS LEFT OUTER JOIN
                                            CONTA_CUENTAS ON CONTA_FORMATOS_PARTIDAS.CODCUENTA = CONTA_CUENTAS.CODCUENTA AND CONTA_FORMATOS_PARTIDAS.EMPNIT = CONTA_CUENTAS.EMPNIT
                                        WHERE (CONTA_FORMATOS_PARTIDAS.EMPNIT = @E) AND (CONTA_FORMATOS_PARTIDAS.CODFORMATO = @CODFORMATO)", cn)
                cmd.Parameters.AddWithValue("@E", empnit)
                cmd.Parameters.AddWithValue("@CODFORMATO", codformato)

                Dim da As New SqlDataAdapter
                da.SelectCommand = cmd
                da.Fill(tbl)

            End Using
        Catch ex As Exception
            MsgBox(ex.ToString)
            tbl = Nothing
        End Try

        Return tbl

    End Function


#End Region

End Class

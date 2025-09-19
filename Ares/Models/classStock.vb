
Imports System.Data.SqlClient

Public Class classStock


    Public Function entrar_stock_documento(ByVal coddoc As String, ByVal correlativo As Double) As Boolean
        Dim r As Boolean

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("SELECT CODPROD, (ISNULL(TOTALBONIF,0) + TOTALUNIDADES) AS TOTALUNIDADES 
                                                FROM DOCPRODUCTOS 
                                                WHERE EMPNIT=@E AND CODDOC=@D AND CORRELATIVO=@N", cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@D", coddoc)
                cmd.Parameters.AddWithValue("@N", correlativo)
                Dim dr As SqlDataReader = cmd.ExecuteReader
                Do While dr.Read
                    Dim existencia As Double = getStockProducto(dr(0).ToString)
                    Dim sumar As Double = Double.Parse(dr(1))
                    Dim nuevostock As Double = existencia + sumar
                    updateStockProducto(dr(0).ToString, nuevostock)
                Loop

                r = True

            End Using
        Catch ex As Exception

            r = False
        End Try

        Return r
    End Function

    Public Function sacar_stock_documento(ByVal coddoc As String, ByVal correlativo As Double) As Boolean
        Dim r As Boolean

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("SELECT CODPROD, TOTALUNIDADES 
                                                FROM DOCPRODUCTOS 
                                                WHERE EMPNIT=@E AND CODDOC=@D AND CORRELATIVO=@N", cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@D", coddoc)
                cmd.Parameters.AddWithValue("@N", correlativo)
                Dim dr As SqlDataReader = cmd.ExecuteReader
                Do While dr.Read
                    Dim existencia As Double = getStockProducto(dr(0).ToString)
                    Dim descontar As Double = Double.Parse(dr(1))
                    Dim nuevostock As Double = existencia - descontar
                    updateStockProducto(dr(0).ToString, nuevostock)
                Loop

                r = True

            End Using
        Catch ex As Exception

            r = False
        End Try

        Return r
    End Function


    Public Function getStockProducto(ByVal codprod As String) As Double
        Dim r As Double

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("SELECT EXISTENCIA FROM PRODUCTOS WHERE EMPNIT=@E AND CODPROD=@C", cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@C", codprod)
                Dim dr As SqlDataReader = cmd.ExecuteReader
                dr.Read()
                If dr.HasRows = True Then
                    r = Double.Parse(dr(0))
                Else
                    r = 0
                End If


            End Using
        Catch ex As Exception
            r = 0
        End Try

        Return r
    End Function


    Public Function updateStockProducto(ByVal codprod As String, ByVal nuevostock As Double) As Boolean
        Dim r As Boolean

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("UPDATE PRODUCTOS SET EXISTENCIA=@S WHERE EMPNIT=@E AND CODPROD=@C; 
                                            UPDATE INVSALDO SET SALDO=@S WHERE EMPNIT=@E AND CODPROD=@C AND MES=0 AND ANIO=0;", cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@C", codprod)
                cmd.Parameters.AddWithValue("@S", nuevostock)
                Dim i As Integer = cmd.ExecuteNonQuery
                If i > 0 Then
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




End Class

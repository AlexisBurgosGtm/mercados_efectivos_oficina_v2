
Imports System.Data.SqlClient

Public Class classCargaDatos

    Sub New()

        Call CreateTables()

    End Sub


    Private Function CreateTables()

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("
                                    CREATE TABLE [dbo].[CARGA_PRECIOS](
	                                    [ID] [int] IDENTITY(1,1) NOT NULL,
	                                    [EMPNIT] [varchar](50) NULL,
	                                    [CODPROD] [varchar](50) NULL,
	                                    [CODMEDIDA] [varchar](20) NULL,
	                                    [EQUIVALE] [int] NULL,
	                                    [COSTO] [float] NULL,
	                                    [PRECIO] [numeric](18, 2) NULL,
	                                    [MAYOREOA] [numeric](18, 2) NULL,
	                                    [MAYOREOB] [numeric](18, 2) NULL,
	                                    [MAYOREOC] [numeric](18, 2) NULL
                                     CONSTRAINT [PK_CARGA_PRECIOS] PRIMARY KEY CLUSTERED 
                                    (
	                                    [ID] ASC
                                    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
                                    ) ON [PRIMARY]
                    ", cn)
                Dim i As Integer = cmd.ExecuteNonQuery
                If i > 0 Then

                Else

                End If


            End Using
        Catch ex As Exception

        End Try

    End Function



    Public Function getTblPreciosCargados() As DataTable

        Dim tbl As New DataTable

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("SELECT ID, EMPNIT, CODPROD, CODMEDIDA, EQUIVALE, COSTO, PRECIO, MAYOREOA, MAYOREOB, MAYOREOC
                                            FROM CARGA_PRECIOS 
                                            WHERE EMPNIT=@E", cn)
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


    Public Function delete_carga_precios() As Boolean

        Dim r As Boolean

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("DELETE FROM CARGA_PRECIOS WHERE EMPNIT=@E ", cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)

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


    Public Function Select_Actualizacion_Precios() As Boolean

        Dim r As Boolean

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("SELECT CODPROD, CODMEDIDA, PRECIO, MAYOREOA, MAYOREOB, MAYOREOC FROM CARGA_PRECIOS WHERE EMPNIT=@E ", cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)

                Dim dr As SqlDataReader = cmd.ExecuteReader
                Do While dr.Read
                    update_row_precio(dr(0).ToString, dr(1).ToString, CType(dr(2), Double), CType(dr(3), Double), CType(dr(4), Double), CType(dr(5), Double))
                Loop

                r = True

            End Using
        Catch ex As Exception
            r = False
        End Try

        Return r

    End Function



    Public Function update_row_precio(ByVal codprod As String, ByVal codmedida As String, ByVal precio As Double, ByVal mayoreoa As Double, ByVal mayoreob As Double, ByVal mayoreoc As Double) As Boolean

        Dim r As Boolean

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("UPDATE PRECIOS
                                            SET PRECIO=@P, MAYOREOA=@MA, MAYOREOB=@MB, MAYOREOC=@MC
                                        WHERE EMPNIT=@E AND CODPROD=@CODPROD AND CODMEDIDA=@CODMEDIDA", cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@CODPROD", codprod)
                cmd.Parameters.AddWithValue("@CODMEDIDA", codmedida)
                cmd.Parameters.AddWithValue("@P", precio)
                cmd.Parameters.AddWithValue("@MA", mayoreoa)
                cmd.Parameters.AddWithValue("@MB", mayoreob)
                cmd.Parameters.AddWithValue("@MC", mayoreoc)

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


Imports System.Data.SqlClient

Public Class classRestaurante
    Sub New()

    End Sub

    Public Property DesError As String

    Public Function fcnEliminarPedido(ByVal empnit As String, ByVal idMesa As Integer) As Boolean
        Dim r As Boolean

        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("DELETE FROM TEMP_COMANDA WHERE EMPNIT = @E AND IDMESA = @M;
                                        UPDATE RESTAURANTE_MESAS SET OCUPADA='NO', CUENTA='NO' WHERE EMPNIT = @E AND ID = @M;", cn)
                cmd.Parameters.AddWithValue("@E", empnit)
                cmd.Parameters.AddWithValue("@M", idMesa)
                cmd.ExecuteNonQuery()

                r = True
            Catch ex As Exception
                DesError = ex.ToString
                r = False
            End Try

        End Using

        Return r

    End Function



    Public Function insertMesa(ByVal empnit As String, ByVal codigo As String, ByVal descripcion As String) As Boolean

        Dim r As Boolean

        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("INSERT INTO RESTAURANTE_MESAS (EMPNIT,CODMESA,DESMESA,OCUPADA,CUENTA) VALUES (@E,@C,@D,'NO','NO')", cn)
                cmd.Parameters.AddWithValue("@E", empnit)
                cmd.Parameters.AddWithValue("@C", codigo)
                cmd.Parameters.AddWithValue("@D", descripcion)
                Dim i As Integer = cmd.ExecuteNonQuery()
                If i > 0 Then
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

    Public Function updateMesa(ByVal id As Integer, ByVal codigo As String, ByVal descripcion As String) As Boolean

        Dim r As Boolean

        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("UPDATE RESTAURANTE_MESAS SET CODMESA=@C,DESMESA=@D WHERE ID=@ID", cn)
                cmd.Parameters.AddWithValue("@ID", id)
                cmd.Parameters.AddWithValue("@C", codigo)
                cmd.Parameters.AddWithValue("@D", descripcion)
                Dim i As Integer = cmd.ExecuteNonQuery()
                If i > 0 Then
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

    Public Function desocuparMesa(ByVal id As Integer) As Boolean

        Dim r As Boolean

        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("UPDATE RESTAURANTE_MESAS SET OCUPADA='NO',CUENTA='NO' WHERE ID=@ID", cn)
                cmd.Parameters.AddWithValue("@ID", id)
                Dim i As Integer = cmd.ExecuteNonQuery()
                If i > 0 Then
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

    Public Function deleteMesa(ByVal id As Integer) As Boolean

        Dim r As Boolean

        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("DELETE FROM RESTAURANTE_MESAS WHERE ID=@ID", cn)
                cmd.Parameters.AddWithValue("@ID", id)
                Dim i As Integer = cmd.ExecuteNonQuery()
                If i > 0 Then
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

End Class

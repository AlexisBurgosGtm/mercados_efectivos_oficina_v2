
Imports System.Data
Imports System.Data.SqlClient

Public Class classDevoluciones

    Public Function setStatusFacturaEliminarDev(ByVal coddoc As String, ByVal correlativo As Double) As Boolean

        Dim r As Boolean

        Using cn As New SqlConnection(strSqlConectionString)
            Try
                Dim i As Integer = 0

                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                'PRIMERO SELECCIONA EL DOCUMENTO AFECTADO POR LA DEVOLUCION
                Dim sql As String = "SELECT SERIEFAC, NOFAC 
                    FROM DOCUMENTOS 
                    WHERE EMPNIT='" & GlobalEmpNit & "' AND CODDOC='" & coddoc & "' AND CORRELATIVO=" & correlativo.ToString

                'MsgBox(sql)

                Dim cmdS As New SqlCommand(sql, cn)
                Dim dr As SqlDataReader = cmdS.ExecuteReader
                dr.Read()
                If dr.HasRows Then
                    'LUEGO ACTUALIZA SU STATUS
                    Dim cmu As New SqlCommand("UPDATE DOCUMENTOS SET STATUS='O' WHERE EMPNIT=@E AND CODDOC=@D AND CORRELATIVO=@N", cn)
                    cmu.Parameters.AddWithValue("@E", GlobalEmpNit)
                    cmu.Parameters.AddWithValue("@D", dr(0).ToString)
                    cmu.Parameters.AddWithValue("@N", Double.Parse(dr(1)))
                    i = cmu.ExecuteNonQuery

                End If
                dr.Close()


                If i > 0 Then
                    r = True
                Else
                    r = False
                End If


            Catch ex As Exception
                MsgBox(ex.ToString)
                r = False
            End Try

        End Using

        Return r

    End Function


End Class

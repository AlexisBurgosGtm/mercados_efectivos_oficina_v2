
Imports System.Data.SqlClient

Public Class classConfig
    Sub New()

    End Sub


    Public Property ConfigGmail As String
    Public Property ConfigGmailPass As String

    Public Property ConfigTwilioNumber As String
    Public Property ConfigTwilioId As String
    Public Property ConfigTwilioToken As String

    Public Function setEmmpnitBodegaCentral(ByVal empnitbod As String) As Boolean
        Dim r As Boolean

        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("UPDATE CONFIG SET PASS=@E WHERE ID=20", cn)
                cmd.Parameters.AddWithValue("@E", empnitbod)
                cmd.ExecuteNonQuery()

                GlobalBodegaCentralEmpnit = empnitbod

                r = True

            Catch ex As Exception
                GlobalDesError = ex.ToString
                r = False
            End Try
        End Using

        Return r
    End Function

    Public Function setClaveOperador(ByVal nuevaclave As String) As Boolean
        Dim r As Boolean

        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("UPDATE CONFIG SET PASS=@E WHERE ID=21", cn)
                cmd.Parameters.AddWithValue("@E", nuevaclave)
                cmd.ExecuteNonQuery()


                r = True

            Catch ex As Exception
                GlobalDesError = ex.ToString
                r = False
            End Try
        End Using

        Return r
    End Function



    Public Function LiberarUsuarios() As Boolean
        Dim r As Boolean

        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("UPDATE USUARIOS SET LOGGED=0", cn)
                cmd.ExecuteNonQuery()

                r = True

            Catch ex As Exception
                GlobalDesError = ex.ToString
                r = False
            End Try
        End Using


        Return r
    End Function


    Public Function OcuparUsuario(ByVal usuario As String) As Boolean
        Dim r As Boolean

        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("UPDATE USUARIOS SET LOGGED=1 where USUARIO=@U", cn)
                cmd.Parameters.AddWithValue("@U", usuario)
                cmd.ExecuteNonQuery()

                r = True
            Catch ex As Exception
                GlobalDesError = ex.ToString
                r = False
            End Try
        End Using

        Return r

    End Function

    Public Function LiberarUsuario(ByVal usuario As String) As Boolean
        Dim r As Boolean

        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("UPDATE USUARIOS SET LOGGED=0 where USUARIO=@U", cn)
                cmd.Parameters.AddWithValue("@U", usuario)
                cmd.ExecuteNonQuery()

                r = True
            Catch ex As Exception
                GlobalDesError = ex.ToString
                r = False
            End Try
        End Using

        Return r

    End Function

    Public Function VerificarUsuarioUso(ByVal usuario As String) As Integer
        Dim r As Integer = 0

        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                'Dim cmd As New SqlCommand("SELECT LOGGED FROM USUARIOS  where USUARIO=@U", cn)
                'cmd.Parameters.AddWithValue("@U", usuario)
                Dim cmd As New SqlCommand("SELECT CODTIPOEMPRESA FROM EMPRESAS WHERE EMPNIT=@E", cn)
                cmd.Parameters.AddWithValue("@E", usuario)
                Dim dr As SqlDataReader = cmd.ExecuteReader
                dr.Read()
                If dr.HasRows Then
                    r = Integer.Parse(dr(0))
                Else
                    r = 1
                End If

                dr.Close()
                cmd.Dispose()

            Catch ex As Exception
                GlobalDesError = ex.ToString
                r = 1
            End Try
        End Using

        If usuario = "soporte" Then r = 0

        Return r
    End Function
    ''' <summary>
    ''' Carga los valores de las propiedades publicas con los datos de credenciales
    ''' </summary>
    ''' <returns></returns>
    Public Function select_credenciales() As Boolean
        Dim result As Boolean

        Using cn As New SqlConnection(strSqlConectionString)
            If cn.State <> ConnectionState.Open Then
                cn.Open()
            End If

            Try
                Dim cmd As New SqlCommand("SELECT CONFIG, PASS FROM CONFIG WHERE ID=1", cn)
                Dim dr As SqlDataReader = cmd.ExecuteReader
                dr.Read()
                If dr.HasRows Then
                    ConfigGmail = dr(0).ToString
                    GmailEmisor = dr(0).ToString
                    ConfigGmailPass = dr(1).ToString
                    GmailEmisorPass = dr(1).ToString
                End If


                Dim cmdt As New SqlCommand("SELECT ID,NUMBER,TOKEN FROM TWILIO", cn)
                Dim drt As SqlDataReader = cmdt.ExecuteReader
                drt.Read()
                If drt.HasRows Then
                    ConfigTwilioId = drt(0).ToString
                    ConfigTwilioNumber = drt(1).ToString
                    ConfigTwilioToken = drt(2).ToString
                End If

                result = True

            Catch ex As Exception
                GlobalDesError = ex.ToString
                result = False
            End Try

            cn.Close()

        End Using

        Return result
    End Function



    ''' <summary>
    ''' Actualiza las credenciales de Gmail
    ''' </summary>
    ''' <param name="mail"></param>
    ''' <param name="pass"></param>
    ''' <returns>Boolean</returns>
    Public Function update_credenciales_gmail(ByVal mail As String, ByVal pass As String) As Boolean
        Dim result As Boolean

        Call AbrirConexionSql()

        Try
            Dim cmd As New SqlCommand("UPDATE CONFIG SET CONFIG=@EMAIL, PASS=@PASS WHERE ID=1", cn)
            cmd.Parameters.AddWithValue("@EMAIL", mail)
            cmd.Parameters.AddWithValue("@PASS", pass)
            cmd.ExecuteNonQuery()
            cmd.Dispose()

            result = True

        Catch ex As Exception
            GlobalDesError = ex.ToString
            result = False
        End Try

        cn.Close()

        Return result

    End Function




    ''' <summary>
    ''' Actualiza las credenciales Twilio
    ''' </summary>
    ''' <param name="number"></param>
    ''' <param name="id"></param>
    ''' <param name="token"></param>
    ''' <returns></returns>
    Public Function update_credenciales_twilio(ByVal number As String, ByVal id As String, ByVal token As String) As Boolean
        Dim result As Boolean

        Using cn As New SqlConnection(strSqlConectionString)
            If cn.State <> ConnectionState.Open Then
                cn.Open()
            End If

            Try
                Dim cmd As New SqlCommand("UPDATE TWILIO SET ID=@ID, TOKEN=@TOKEN, NUMBER=@NUMBER", cn)
                cmd.Parameters.AddWithValue("@NUMBER", number)
                cmd.Parameters.AddWithValue("@ID", id)
                cmd.Parameters.AddWithValue("@TOKEN", token)
                cmd.ExecuteNonQuery()
                cmd.Dispose()

                result = True

            Catch ex As Exception
                GlobalDesError = ex.ToString
                result = False
            End Try

            cn.Close()

        End Using

        Return result

    End Function



End Class

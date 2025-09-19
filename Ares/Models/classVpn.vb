Imports System.Data.SqlClient

Public Class classVpn

    Sub New()

    End Sub

    Dim str_con_host As String = "Data Source=sql5060.site4now.net;Initial Catalog=DB_A6478C_mercadosv2;User ID=DB_A6478C_mercadosv2_admin;Password=razors1805;MultipleActiveResultSets=True"

    Public Function get_tbl_vpn() As DataTable
        Dim r As DataTable

        Dim tbl As New DataTable
        With tbl.Columns
            .Add("CODSUCURSAL", GetType(String))
            .Add("NOMBRE", GetType(String))
        End With

        Try
            Using cnhost As New SqlConnection(str_con_host)
                If cnhost.State <> ConnectionState.Open Then
                    cnhost.Open()
                End If

                Dim cmd As New SqlCommand("SELECT CODSUCURSAL, NOMBRE FROM ME_SUCURSALES", cnhost)
                Dim da As New SqlDataAdapter
                da.SelectCommand = cmd
                da.Fill(tbl)

            End Using

        Catch ex As Exception
            MsgBox(ex.ToString)
            tbl = Nothing
        End Try


        r = tbl

        Return r

    End Function


    Public Function getTblVpn() As DataTable
        Dim r As DataTable

        Dim tbl As New DataTable
        With tbl.Columns
            .Add("SUCURSAL", GetType(String))
            .Add("TIPO", GetType(String))
            .Add("EMPNIT", GetType(String))
            .Add("SERVER", GetType(String))
            .Add("DB", GetType(String))
            .Add("USER", GetType(String))
            .Add("PASS", GetType(String))
        End With

        Try
            Using cnhost As New SqlConnection(str_con_host)
                If cnhost.State <> ConnectionState.Open Then
                    cnhost.Open()
                End If

                Dim cmd As New SqlCommand("SELECT CODSUCURSAL AS SUCURSAL,'SEDE' AS TIPO, 
                                        NOMBRE AS EMPNIT, HOST AS SERVER, DB, U AS USER, P AS PASS 
                                    FROM ME_SUCURSALES", cnhost)
                Dim da As New SqlDataAdapter
                da.SelectCommand = cmd
                da.Fill(tbl)

            End Using

        Catch ex As Exception
            tbl = Nothing
        End Try


        r = tbl

        Return r

    End Function


    Public Function get_conection_sucursal(ByVal codsucursal As String) As String
        Dim r As String


        Try
            Using cnhost As New SqlConnection(str_con_host)
                If cnhost.State <> ConnectionState.Open Then
                    cnhost.Open()
                End If

                Dim cmd As New SqlCommand("SELECT HOST, DB, U, P 
                                    FROM ME_SUCURSALES WHERE CODSUCURSAL=@S", cnhost)
                cmd.Parameters.AddWithValue("@S", codsucursal)
                Dim dr As SqlDataReader = cmd.ExecuteReader
                dr.Read()
                If dr.HasRows = True Then
                    r = "Data Source=" & dr(0).ToString & ";Initial Catalog=" & dr(1).ToString & ";User ID=" & dr(2).ToString & ";Password=" & dr(3).ToString & ";MultipleActiveResultSets=True"
                Else
                    r = ""
                End If

            End Using

        Catch ex As Exception
            r = ""
        End Try

        Return r

    End Function



End Class

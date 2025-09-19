
Imports System.Data.SqlClient

Public Class classServers


    Sub New()
        Call createTable()
    End Sub

    Public Function createTable() As Boolean
        Dim r As Boolean

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("CREATE TABLE [dbo].[SERVIDORES](
	                                        [ID] [int] IDENTITY(1,1) NOT NULL,
                                            [EMPNIT] [varchar](255) NULL,
                                            [SUCURSAL] [varchar](255) NULL,
	                                        [SERVER] [varchar](255) NULL,
	                                        [DB] [varchar](255) NULL,
	                                        [USUARIO] [varchar](255) NULL,
	                                        [CLAVE] [varchar](255) NULL
                                        ) ON [PRIMARY]", cn)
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

    Public Function insert_server(ByVal sucursal As String, ByVal server As String, ByVal db As String, ByVal usuario As String, ByVal pass As String) As Boolean
        Dim r As Boolean

        Try
            If cn.State <> ConnectionState.Open Then
                cn.Open()
            End If

            Dim cmd As New SqlCommand("INSERT INTO SERVIDORES (SERVER,DB,USUARIO,CLAVE,SUCURSAL) VALUES (@S,@D,@U,@P,@SUC)", cn)
            cmd.Parameters.AddWithValue("@S", server)
            cmd.Parameters.AddWithValue("@D", db)
            cmd.Parameters.AddWithValue("@U", usuario)
            cmd.Parameters.AddWithValue("@P", pass)
            cmd.Parameters.AddWithValue("@SUC", sucursal)

            Dim i As Integer = cmd.ExecuteNonQuery
            If i > 0 Then
                r = True
            Else
                r = False
            End If

        Catch ex As Exception
            r = False
        End Try

        Return r
    End Function


    Public Function edit_server(ByVal id As Integer, ByVal sucursal As String, ByVal server As String, ByVal db As String, ByVal usuario As String, ByVal pass As String) As Boolean
        Dim r As Boolean

        Try
            If cn.State <> ConnectionState.Open Then
                cn.Open()
            End If

            Dim cmd As New SqlCommand("UPDATE SERVIDORES SET SUCURSAL=@SUC,SERVER=@S,DB=@D,USUARIO=@U,CLAVE=@P WHERE ID=@ID", cn)
            cmd.Parameters.AddWithValue("@S", server)
            cmd.Parameters.AddWithValue("@D", db)
            cmd.Parameters.AddWithValue("@U", usuario)
            cmd.Parameters.AddWithValue("@P", pass)
            cmd.Parameters.AddWithValue("@ID", id)
            cmd.Parameters.AddWithValue("@SUC", sucursal)

            Dim i As Integer = cmd.ExecuteNonQuery
            If i > 0 Then
                r = True
            Else
                r = False
            End If

        Catch ex As Exception
            r = False
        End Try

        Return r
    End Function

    Public Function getTblServers() As DataTable
        Dim tbl As New DataTable

        Try
            If cn.State <> ConnectionState.Open Then
                cn.Open()
            End If

            Dim cmd As New SqlCommand("SELECT ID, SUCURSAL, EMPNIT, SERVER, DB, USUARIO, CLAVE FROM SERVIDORES", cn)
            Dim da As New SqlDataAdapter
            da.SelectCommand = cmd
            da.Fill(tbl)

        Catch ex As Exception
            tbl = Nothing
        End Try

        Return tbl


    End Function


    Public Function delete_server(ByVal id As Integer) As Boolean
        Dim r As Boolean

        Try
            If cn.State <> ConnectionState.Open Then
                cn.Open()
            End If

            Dim cmd As New SqlCommand("DELETE FROM SERVIDORES WHERE ID=@ID", cn)
            cmd.Parameters.AddWithValue("@ID", id)

            Dim i As Integer = cmd.ExecuteNonQuery
            If i > 0 Then
                r = True
            Else
                r = False
            End If

        Catch ex As Exception
            r = False
        End Try

        Return r

    End Function


    Public Function getTblInventarioOnline(ByVal codprod As String) As DataTable

        Dim tbl As New DataTable
        With tbl.Columns
            .Add("EMPRESA", GetType(String))
            .Add("CODPROD", GetType(String))
            .Add("DESPROD", GetType(String))
            .Add("ENTRADAS", GetType(Double))
            .Add("SALIDAS", GetType(Double))
            .Add("EXISTENCIA", GetType(Double))
        End With

        Try
            If cn.State <> ConnectionState.Open Then
                cn.Open()
            End If

            Dim cmd As New SqlCommand("SELECT ID, SUCURSAL, EMPNIT, SERVER, DB, USUARIO, CLAVE FROM SERVIDORES", cn)
            Dim dr As SqlDataReader = cmd.ExecuteReader
            Do While dr.Read
                Try
                    Using cnvpn As New SqlConnection(getConectionString(dr(3).ToString, dr(4).ToString, dr(5).ToString, dr(6).ToString))
                        If cnvpn.State <> ConnectionState.Open Then
                            cnvpn.Open()
                        End If

                        Dim cmdvpn As New SqlCommand("SELECT EMPRESAS.EMPNOMBRE AS EMPRESA, INVSALDO.CODPROD, PRODUCTOS.DESPROD, INVSALDO.ENTRADAS, INVSALDO.SALIDAS, INVSALDO.SALDO AS EXISTENCIA
                                            FROM INVSALDO LEFT OUTER JOIN
                                                 PRODUCTOS ON INVSALDO.CODPROD = PRODUCTOS.CODPROD AND INVSALDO.EMPNIT = PRODUCTOS.EMPNIT LEFT OUTER JOIN
                                                 EMPRESAS ON INVSALDO.EMPNIT = EMPRESAS.EMPNIT
                                            WHERE (INVSALDO.CODPROD = @CODPROD)", cnvpn)
                        cmdvpn.Parameters.AddWithValue("@CODPROD", codprod)
                        Dim drvpn As SqlDataReader = cmdvpn.ExecuteReader
                        dr.Read()
                        If dr.HasRows = True Then
                            tbl.Rows.Add(New Object() {
                                         drvpn(0).ToString, 'EMPRESA
                                         drvpn(1).ToString, 'CODPROD
                                         drvpn(2).ToString, 'DESPROD
                                         CType(drvpn(3), Double), 'ENTRADAS
                                         CType(drvpn(4), Double), 'SALIDAS
                                         CType(drvpn(5), Double) 'EXISTENCIA
                                         })
                        Else

                        End If
                        cnvpn.Close()
                    End Using
                Catch ex As Exception
                    MsgBox(ex.ToString)
                End Try
            Loop


        Catch ex As Exception
            tbl = Nothing
        End Try

        Return tbl


    End Function



    Public Function getConectionString(ByVal server As String, ByVal db As String, ByVal user As String, ByVal pass As String) As String
        Dim str As String = ""

        str = "Data Source=" & server & ";Initial Catalog=" & db & ";User ID=" & user & ";Password=" & pass & ";MultipleActiveResultSets=True"

        Return str

    End Function


    Public Function getTblInventarioProductoVpn(ByVal codprod As String) As DataTable

        Dim tbl As New DataTable
        With tbl.Columns
            .Add("EMPRESA", GetType(String))
            .Add("CODPROD", GetType(String))
            .Add("DESPROD", GetType(String))
            .Add("INICIAL", GetType(Double))
            .Add("ENTRADAS", GetType(Double))
            .Add("SALIDAS", GetType(Double))
            .Add("SALDO", GetType(Double))
            .Add("NOLOTE", GetType(String))
        End With

        Dim conteo As Integer = 0

        Try
            If cn.State <> ConnectionState.Open Then
                cn.Open()
            End If

            Dim cmd As New SqlCommand("SELECT ID, SUCURSAL, EMPNIT, SERVER, DB, USUARIO, CLAVE FROM SERVIDORES", cn)
            Dim dr As SqlDataReader = cmd.ExecuteReader
            Do While dr.Read
                conteo = conteo + 1
                Try
                    Using cnvpn As New SqlConnection(getConectionString(dr(3).ToString, dr(4).ToString, dr(5).ToString, dr(6).ToString))
                        If cnvpn.State <> ConnectionState.Open Then
                            cnvpn.Open()
                        End If
                        Dim cmdvpn As New SqlCommand("SELECT EMPRESAS.EMPNOMBRE AS EMPRESA, 
                                                            INVSALDO.CODPROD, 
                                                            PRODUCTOS.DESPROD, 
                                                            INVSALDO.ENTRADAS, 
                                                            INVSALDO.SALIDAS, 
                                                            INVSALDO.SALDO
                                                        FROM INVSALDO LEFT OUTER JOIN
                                                            PRODUCTOS ON INVSALDO.CODPROD = PRODUCTOS.CODPROD AND INVSALDO.EMPNIT = PRODUCTOS.EMPNIT LEFT OUTER JOIN
                                                            EMPRESAS ON INVSALDO.EMPNIT = EMPRESAS.EMPNIT
                                                        WHERE (INVSALDO.CODPROD = @CODPROD) AND (INVSALDO.ANIO=0) AND (INVSALDO.MES=0)", cnvpn)
                        cmdvpn.Parameters.AddWithValue("@CODPROD", codprod)
                        Dim drvpn As SqlDataReader = cmdvpn.ExecuteReader
                        drvpn.Read()
                        If drvpn.HasRows = True Then
                            tbl.Rows.Add(New Object() {
                                             dr(1).ToString, 'drvpn(0).ToString, 'EMPRESA
                                             drvpn(1).ToString, 'CODPROD
                                             drvpn(2).ToString, 'DESPROD
                                             0, 'INICIAL
                                             CType(drvpn(3), Double), 'ENTRADAS
                                             CType(drvpn(4), Double), 'SALIDAS
                                             CType(drvpn(5), Double), 'EXISTENCIA
                                             "" 'NOLOTE
                                         })
                        End If

                    End Using
                Catch ex As Exception
                    MsgBox("Error al conectar con sucursal " + dr(1).ToString + ". Error: " + ex.ToString)
                End Try
            Loop


        Catch ex As Exception

            tbl = Nothing
        End Try

        If conteo = 0 Then tbl = Nothing

        Return tbl


    End Function



End Class

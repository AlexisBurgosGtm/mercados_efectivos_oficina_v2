
Imports System.Data.SqlClient

Public Class view_update
    Private Sub view_update_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Call CargarGrid()

    End Sub


    Dim sqlstringhost As String = "Data Source=sql5052.site4now.net;Initial Catalog=db_a6478c_onnebsync;User ID=db_a6478c_onnebsync_admin;Password=razors1805;MultipleActiveResultSets=True"



    Private Sub CargarGrid()
        Dim tbl As New DataTable

        Try
            Using cn_host As New SqlConnection(sqlstringhost)
                If cn_host.State <> ConnectionState.Open Then
                    cn_host.Open()
                End If

                Dim cmd As New SqlCommand("SELECT QRY, FECHA, DB, VERSION FROM UPDATE_QUERIES", cn_host)
                Dim da As New SqlDataAdapter
                da.SelectCommand = cmd
                da.Fill(tbl)

            End Using
        Catch ex As Exception
            tbl = Nothing
        End Try

        Me.GridControl1.DataSource = Nothing
        Me.GridControl1.DataSource = tbl

    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If Confirmacion("¿Está seguro que desea actualizar a esta versión?", Me.ParentForm) = True Then
            If Me.cmbVersion.Text <> "" Then

                Try
                    Using cn_host As New SqlConnection(sqlstringhost)
                        If cn_host.State <> ConnectionState.Open Then
                            cn_host.Open()
                        End If

                        Dim cmd As New SqlCommand("SELECT ID,QRY, FECHA, VERSION, DB 
                                FROM UPDATE_QUERIES WHERE VERSION=@V AND DB='P';", cn_host)
                        cmd.Parameters.AddWithValue("@V", CType(Me.cmbVersion.Text, Integer))

                        Dim dr As SqlDataReader = cmd.ExecuteReader
                        Do While dr.Read
                            'db principal
                            Try
                                Using cn As New SqlConnection(strSqlConectionString)
                                    If cn.State <> ConnectionState.Open Then
                                        cn.Open()
                                    End If

                                    Dim cmdup As New SqlCommand(dr(1).ToString, cn)
                                    cmdup.ExecuteNonQuery()
                                    Call Form1.Mensaje("Ejecutado QRY: " + dr(0).ToString)
                                End Using
                            Catch ex As Exception
                                Call Form1.Mensaje("Error en qry: " + ex.ToString)
                            End Try

                        Loop

                        MsgBox("Actualización de la DB finalizada exitosamente!!")

                    End Using
                Catch ex As Exception
                    MsgBox("Error en el host. Error: " + ex.ToString)
                End Try


            Else
                MsgBox("Seleccione una versión")
            End If
        End If

    End Sub





End Class

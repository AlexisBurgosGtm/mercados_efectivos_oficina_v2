Imports System.Data.SqlClient
Imports System.Data
Public Class viewProgramador
    Private Sub SimpleButton1_Click(sender As Object, e As EventArgs) Handles SimpleButton1.Click
        Using cn As New sqlconnection(strSqlConectionString)
            Try


                If cn.State = ConnectionState.Open Then
                Else
                    cn.Open()
                End If

                Dim cmd As New SqlCommand(Me.txtQuery.Text, cn)
                Dim r As Integer = cmd.ExecuteNonQuery
                MsgBox("rows: " & r.ToString)
            Catch ex As Exception
                MsgBox(ex.ToString)
            End Try

        End Using
    End Sub

    Private Sub SimpleButton2_Click(sender As Object, e As EventArgs) Handles SimpleButton2.Click
        Using cn As New SqlConnection(strSqlConectionString)
            Try


                If cn.State = ConnectionState.Open Then
                Else
                    cn.Open()
                End If

                Dim cmd As New SqlCommand(Me.txtQuery.Text, cn)
                Dim tbl As New DataTable
                Dim da As New SqlDataAdapter
                da.SelectCommand = cmd
                da.Fill(tbl)
                Me.grid.DataSource = Nothing
                Me.grid.DataSource = tbl
                Me.grid.Refresh()

            Catch ex As Exception
                MsgBox(ex.ToString)
            End Try

        End Using
    End Sub



    Private Sub SimpleButton4_Click(sender As Object, e As EventArgs) Handles SimpleButton4.Click
        Me.txtQuery.Text = ""
        Me.txtQuery.select()
    End Sub



    Private Sub SimpleButton6_Click(sender As Object, e As EventArgs)


        Dim sql As String = ""
        sql = "ALTER TABLE EMPRESAS ADD REGIMEN VARCHAR(1) NULL;
               ALTER TABLE EMPRESAS ADD IMPUESTO FLOAT NULL;
               ALTER TABLE EMPRESAS ADD NOSUCURSAL VARCHAR(100) NULL;
               ALTER TABLE EMPRESAS ADD MONEDA VARCHAR(1) NULL;
               ALTER TABLE TEMP_VENTAS ADD COSTOUNITARIO FLOAT NULL;
               ALTER TABLE TEMP_VENTAS ADD PRECIOSINIVA FLOAT NULL;
               ALTER TABLE TEMP_VENTAS ADD TOTALPRECIOSINIVA FLOAT NULL;
               ALTER TABLE TEMP_VENTAS ADD TIPOPROD VARCHAR(1) NULL;
               ALTER TABLE DOCUMENTOS ADD TOTALIVA FLOAT NULL;               
               ALTER TABLE DOCUMENTOS ADD TOTALSINIVA FLOAT NULL;
               ALTER TABLE DOCPRODUCTOS ADD COSTOUNITARIO FLOAT NULL;
               ALTER TABLE DOCPRODUCTOS ADD PRECIOSINIVA FLOAT NULL;
               ALTER TABLE DOCPRODUCTOS ADD TOTALPRECIOSINIVA FLOAT NULL;
               ALTER TABLE DOCPRODUCTOS ADD TIPOPROD VARCHAR(1) NULL;       
               "


        Me.txtQuery.Text = sql

    End Sub

    Private Sub SimpleButton3_Click(sender As Object, e As EventArgs) Handles SimpleButton3.Click
        Me.txtQuery.Text = "USE ONNE;
                            ALTER DATABASE ONNE SET RECOVERY SIMPLE;
                            DBCC SHRINKDATABASE (ONNE,25); 
                            ALTER DATABASE ONNE SET RECOVERY FULL;"

    End Sub

    Private Sub viewProgramador_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Me.txtQuery.Select()

    End Sub


End Class

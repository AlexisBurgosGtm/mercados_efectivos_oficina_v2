
Imports System.Data.SqlClient

Public Class viewProductosEscalasPrecios
    Private Sub viewProductosEscalasPrecios_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Call CargarGrid()
    End Sub

    Private Sub CargarGrid()
        Dim tbl As New DataTable
        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("SELECT DESCRIPCION FROM DESCRIPCIONES WHERE EMPNIT=@E", cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                Dim da As New SqlDataAdapter
                da.SelectCommand = cmd
                da.Fill(tbl)


            Catch ex As Exception
                tbl = Nothing
            End Try
        End Using

        Me.GridListado.DataSource = Nothing
        Me.GridListado.DataSource = tbl

    End Sub


    Dim drw As DataRow
    Private Sub GridViewListado_focusedRowChanged(sender As Object, e As DevExpress.XtraGrid.Views.Base.focusedRowChangedEventArgs) Handles GridViewListado.focusedRowChanged
        drw = Nothing
        Try
            drw = Me.GridViewListado.GetfocusedDataRow
        Catch ex As Exception

        End Try
    End Sub


    Private Sub GridViewListado_DoubleClick(sender As Object, e As EventArgs) Handles GridViewListado.DoubleClick
        GlobalSelectedString = drw.Item(0).ToString
        Me.btnAceptarTrue.PerformClick()
    End Sub

    Private Sub GridViewListado_KeyDown(sender As Object, e As KeyEventArgs) Handles GridViewListado.KeyDown
        If e.KeyCode = Keys.Enter Then
            GlobalSelectedString = drw.Item(0).ToString
            Me.btnAceptarTrue.PerformClick()
        End If

        If e.KeyCode = Keys.Delete Then
            If deleteDescripcion(drw.Item(0).ToString) = True Then
                Call CargarGrid()
            End If
        End If

    End Sub

    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click
        If Me.txtDescripcion.Text <> "" Then

            If getConfirmacion("¿Está seguro que desea guardar esta descripción?") = True Then
                If insertDescripcion() = True Then
                    Call CargarGrid()
                End If
            End If

        Else
            MsgBox("Escriba una Descripción válida!!")
        End If

    End Sub

    Private Function insertDescripcion() As Boolean
        Dim r As Boolean

        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("INSERT INTO DESCRIPCIONES (EMPNIT, DESCRIPCION) VALUES (@E,@D)", cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@D", Me.txtDescripcion.Text)
                Dim i As Integer = cmd.ExecuteNonQuery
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

    Private Function deleteDescripcion(ByVal descripcion As String) As Boolean
        Dim r As Boolean

        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("DELETE FROM DESCRIPCIONES WHERE EMPNIT=@E AND DESCRIPCION=@D", cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@D", descripcion)
                Dim i As Integer = cmd.ExecuteNonQuery
                If i > 0 Then
                    r = True
                Else
                    r = False
                End If
            Catch ex As Exception
                r = False
            End Try

        End Using

        Return r

    End Function


End Class

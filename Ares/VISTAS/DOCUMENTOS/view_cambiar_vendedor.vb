Imports System.Data.SqlClient

Public Class view_cambiar_vendedor

    Sub New(ByVal _coddoc As String, ByVal _correlativo As Double)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

        coddoc = _coddoc
        correlativo = _correlativo

    End Sub

    Dim coddoc As String
    Dim correlativo As Double

    Private Sub view_cambiar_vendedor_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Dim objEmpleados As New ClassEmpleados()


        Dim codvenactual As Integer = get_vendedor(coddoc, correlativo)


        With Me.cmbVendedorActual
            .DataSource = objEmpleados.tblListaEmpleadosTipo(GlobalEmpNit, 3)
            .DisplayMember = "NOMEMP"
            .ValueMember = "CODEMP"
        End With

        Me.cmbVendedorActual.SelectedValue = codvenactual


        With Me.cmbVendedorNuevo
            .DataSource = objEmpleados.tblListaEmpleadosTipo(GlobalEmpNit, 3)
            .DisplayMember = "NOMEMP"
            .ValueMember = "CODEMP"
        End With

        Me.cmbVendedorNuevo.SelectedValue = codvenactual






    End Sub


    Private Function get_vendedor(ByVal coddoc As String, ByVal correlativo As Double) As Integer

        Dim codven As Integer

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("SELECT CODVEN FROM DOCUMENTOS WHERE EMPNIT=@E AND CODDOC=@D AND CORRELATIVO=@N", cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@D", coddoc)
                cmd.Parameters.AddWithValue("@N", correlativo)
                Dim dr As SqlDataReader = cmd.ExecuteReader
                Do While dr.Read
                    codven = CType(dr(0), Integer)
                Loop


            End Using
        Catch ex As Exception
            codven = 0
        End Try


        Return codven

    End Function



    Private Sub btnAceptar_Click(sender As Object, e As EventArgs) Handles btnAceptar.Click

        If getConfirmacion("¿Está seguro que desea CAMBIAR el vendedor de este Documento?") = True Then

            Dim codven As Integer = CType(Me.cmbVendedorNuevo.SelectedValue, Integer)

            If update_vendedor(coddoc, correlativo, codven) = True Then
                MsgBox("Vendedor cambiado exitosamente!!")
                Me.btnAceptarTrue.PerformClick()
            Else
                MsgBox("No se pudo cambiar el Vendedor")

            End If



        End If


    End Sub



    Private Function update_vendedor(ByVal coddoc As String, ByVal correlativo As Double, ByVal codven As Integer) As Boolean

        Dim r As Boolean

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("UPDATE DOCUMENTOS
                                            SET CODVEN=@V
                                        WHERE EMPNIT=@E 
                                            AND CODDOC=@D 
                                            AND CORRELATIVO=@N", cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@D", coddoc)
                cmd.Parameters.AddWithValue("@N", correlativo)
                cmd.Parameters.AddWithValue("@V", codven)
                Dim i As Integer = cmd.ExecuteNonQuery
                If i <> 0 Then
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

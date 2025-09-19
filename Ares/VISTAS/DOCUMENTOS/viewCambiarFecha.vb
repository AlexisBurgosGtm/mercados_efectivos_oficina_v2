
Imports System.Data.SqlClient

Public Class viewCambiarFecha

    Sub New(ByVal _coddoc As String, ByVal _correlativo As Double, ByVal _fechaactual As Date)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        coddoc = _coddoc
        correlativo = _correlativo
        fecha = _fechaactual
    End Sub

    Dim coddoc As String
    Dim correlativo As Double
    Dim fecha As Date

    Private Sub viewCambiarFecha_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.lbDocumento.Text = coddoc + " - " + correlativo.ToString

        Me.txtFechaActual.DateTime = fecha
        Me.txtFechaNueva.DateTime = fecha

        Me.txtFechaNueva.Select()

        'registrar movimiento en bitacora

    End Sub




    Private Sub btnAceptar_Click(sender As Object, e As EventArgs) Handles btnAceptar.Click
        If getConfirmacion("¿Está seguro que desea Cambiar la fecha de este documento?") = True Then

            If set_fechadocumento(Date.Parse(Me.txtFechaNueva.DateTime)) = True Then
                MsgBox("Fecha Cambiada Exitosamente!!")
                Me.btnAceptarTrue.PerformClick()
            End If

        End If
    End Sub

    Private Function set_fechadocumento(ByVal fechafinal As Date) As Boolean

        Dim r As Boolean

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("
                                UPDATE DOCUMENTOS SET ANIO=@ANIO, MES=@MES, DIA=@DIA, FECHA=@FF WHERE EMPNIT=@E AND CODDOC=@D AND CORRELATIVO=@N;
                                UPDATE DOCPRODUCTOS SET ANIO=@ANIO, MES=@MES, DIA=@DIA WHERE EMPNIT=@E AND CODDOC=@D AND CORRELATIVO=@N;", cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@D", coddoc)
                cmd.Parameters.AddWithValue("@N", correlativo)
                cmd.Parameters.AddWithValue("@FF", fechafinal)
                cmd.Parameters.AddWithValue("@ANIO", fechafinal.Year)
                cmd.Parameters.AddWithValue("@MES", fechafinal.Month)
                cmd.Parameters.AddWithValue("@DIA", fechafinal.Day)
                Dim i As Integer = cmd.ExecuteNonQuery

                If i > 0 Then
                    r = True
                Else
                    r = False
                End If


            End Using

        Catch ex As Exception
            MsgBox(ex.ToString)
            r = False
        End Try
        Return r

    End Function


End Class

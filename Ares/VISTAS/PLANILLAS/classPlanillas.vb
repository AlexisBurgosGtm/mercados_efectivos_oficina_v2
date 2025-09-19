
Imports System.Data.SqlClient

Public Class classPlanillas

    Sub New(ByVal _tabla As String)

        Try
            Call create_tables(_tabla)
        Catch ex As Exception

        End Try


    End Sub


    Public Function create_tables(ByVal tabla As String) As Boolean

        Dim r As Boolean

        Dim tbl_tipo_planillas As String = "CREATE TABLE [dbo].[PLANILLAS_TIPO](
	                                            [EMPNIT] [varchar](50) NULL,
	                                            [CODTIPO] [varchar](50) NULL,
	                                            [DESTIPO] [varchar](250) NULL,
	                                            [FRECUENCIA] [varchar](20) NULL,
	                                            [PRIMER_PAGO] [float] NULL,
	                                            [SEGUNDO_PAGO] [float] NULL,
	                                            [BONO] [float] NULL,
	                                            [SUELDOBASE] [float] NULL,
	                                            [TOTALMES] [float] NULL
                                            ) ON [PRIMARY];
                                            CREATE UNIQUE CLUSTERED INDEX [ClusteredIndex-tipoplanillas] ON [dbo].[PLANILLAS_TIPO]
                                            (
	                                            [EMPNIT] ASC,
	                                            [CODTIPO] ASC
                                            )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON);"

        Dim qry As String = ""
        Select Case tabla
            Case "TIPOS"
                qry = tbl_tipo_planillas
            Case "CALCULOS"

        End Select

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand(qry, cn)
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















End Class

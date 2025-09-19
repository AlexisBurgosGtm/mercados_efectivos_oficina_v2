Imports System.Data.SqlClient

Public Class rptEfectividadReparto


    Private Function tblGraficaResumen() As DataTable
        Dim tbl As New DSReports.tblEfectividadResumenDataTable

        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim sqlold = "SELECT REPARTIDORES.DESREP AS PILOTO, 
		            CASE WHEN SUM(EMBARQUES.TOTALREPORTADO) IS NULL THEN 0 ELSE (SUM(ISNULL(EMBARQUES.TOTALREPORTADO, 0)) / SUM(ISNULL(EMBARQUES.TOTALVENTA, 0))) END AS EFECTIVIDAD
                    FROM            EMBARQUES LEFT OUTER JOIN
                                             REPARTIDORES ON EMBARQUES.EMPNIT = REPARTIDORES.EMPNIT AND EMBARQUES.CODREP = REPARTIDORES.CODREP
                    WHERE (EMBARQUES.EMPNIT = @E) AND (EMBARQUES.FECHA BETWEEN @FI AND @FF)
                    GROUP BY REPARTIDORES.DESREP"

                '(SUM(ISNULL(EMBARQUES.TOTALVENTA,0))-SUM(ISNULL(EMBARQUES.TOTALDEVOLUCIONES,0)))

                Dim sql As String = "SELECT REPARTIDORES.DESREP AS PILOTO, 
		            CASE WHEN (SUM(ISNULL(EMBARQUES.TOTALVENTA,0))-SUM(ISNULL(EMBARQUES.TOTALDEVOLUCIONES,0))) IS NULL THEN 0 ELSE ((SUM(ISNULL(EMBARQUES.TOTALVENTA,0))-SUM(ISNULL(EMBARQUES.TOTALDEVOLUCIONES,0))) / SUM(ISNULL(EMBARQUES.TOTALVENTA, 0))) END AS EFECTIVIDAD
                    FROM            EMBARQUES LEFT OUTER JOIN
                                             REPARTIDORES ON EMBARQUES.EMPNIT = REPARTIDORES.EMPNIT AND EMBARQUES.CODREP = REPARTIDORES.CODREP
                    WHERE (EMBARQUES.EMPNIT = @E) AND (EMBARQUES.FECHA BETWEEN @FI AND @FF)
                    GROUP BY REPARTIDORES.DESREP"


                Dim cmd As New SqlCommand(sql, cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@FI", GlobalSelected_FechaInicial)
                cmd.Parameters.AddWithValue("@FF", GlobalSelected_FechaFinal)

                Dim dr As SqlDataReader = cmd.ExecuteReader
                Do While dr.Read
                    tbl.Rows.Add(New Object() {dr(0), Double.Parse(FormatNumber(dr(1) * 100, 2))})
                Loop


            Catch ex As Exception

                tbl = Nothing
            End Try


        End Using

        Return tbl
    End Function


    Private Function tblGraficaResumenSub() As DataTable
        Dim tbl As New DSReports.tblEfectividadResumenDataTable

        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("SELECT REPARTIDORES.DESREP AS PILOTO, 
		            CASE WHEN (SUM(ISNULL(EMBARQUES.TOTALVENTA,0))-SUM(ISNULL(EMBARQUES.TOTALDEVOLUCIONES,0))) IS NULL THEN 0 ELSE ((SUM(ISNULL(EMBARQUES.TOTALVENTA,0))-SUM(ISNULL(EMBARQUES.TOTALDEVOLUCIONES,0))) / SUM(ISNULL(EMBARQUES.TOTALVENTA, 0))) END AS EFECTIVIDAD,
                        SUM(ISNULL(EMBARQUES.TOTALVENTA, 0)) AS TOTALVENTA,
                        (SUM(ISNULL(EMBARQUES.TOTALVENTA,0))-SUM(ISNULL(EMBARQUES.TOTALDEVOLUCIONES,0))) AS ENTREGADO,
                        SUM(ISNULL(EMBARQUES.TOTALDEVOLUCIONES, 0)) AS DEVOLUCION
                        FROM            EMBARQUES LEFT OUTER JOIN
                                             REPARTIDORES ON EMBARQUES.EMPNIT = REPARTIDORES.EMPNIT AND EMBARQUES.CODREP = REPARTIDORES.CODREP
                    WHERE (EMBARQUES.EMPNIT = @E) AND (EMBARQUES.FECHA BETWEEN @FI AND @FF)
                    GROUP BY REPARTIDORES.DESREP", cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@FI", GlobalSelected_FechaInicial)
                cmd.Parameters.AddWithValue("@FF", GlobalSelected_FechaFinal)

                Dim dr As SqlDataReader = cmd.ExecuteReader
                Do While dr.Read
                    tbl.Rows.Add(New Object() {
                                 dr(0),
                                 Double.Parse(FormatNumber(dr(1), 2)),
                                 dr(2),
                                 dr(3),
                                 dr(4)
                              })
                Loop


            Catch ex As Exception

                tbl = Nothing
            End Try


        End Using

        Return tbl
    End Function



    Private Sub rptEfectividadReparto_BeforePrint(sender As Object, e As Printing.PrintEventArgs) Handles MyBase.BeforePrint
        paramPILOTO.Value = ""
        Try
            Me.XrChart1.DataSource = tblGraficaResumen()

        Catch ex As Exception
            MsgBox("ERROR EN LA CARGA: " + ex.ToString)
        End Try


    End Sub

    Private Sub GroupHeader1_BeforePrint(sender As Object, e As Printing.PrintEventArgs) Handles GroupHeader1.BeforePrint
        paramPILOTO.Value = GetCurrentColumnValue("PILOTO")
    End Sub

End Class
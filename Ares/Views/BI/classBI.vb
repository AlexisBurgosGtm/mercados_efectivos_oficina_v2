Imports System.Data.SqlClient

Public Class classBI
    Sub New()


    End Sub


    Public Function deleteCatalogoGeneralProductos() As Boolean
        Dim r As Boolean

        Using cnhbi As New SqlConnection(strHostBiConectionString)
            Try
                If cnhbi.State <> ConnectionState.Open Then
                    cnhbi.Open()
                End If

                Dim cmd As New SqlCommand("DELETE FROM BI_GENERALES_PRODUCTOS;
                                        DELETE FROM BI_GENERALES_MARCAS;", cnhbi)
                Dim i As Integer = cmd.ExecuteNonQuery
                r = True

            Catch ex As Exception
                r = False
            End Try
        End Using

        Return r
    End Function

    Public Function setCatalogoGeneralProductos(ByVal empnit As String) As Boolean
        Dim r As Boolean


        Dim tbl, tblmarcas As New DataTable

        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cnhbi As New SqlConnection(strHostBiConectionString)
                cnhbi.Open()


                Dim cmd As New SqlCommand("SELECT 0 AS ID,EMPNIT,CODPROD,CODPROD2,DESPROD,DESPROD2,
                                        DESPROD3,UXC,CODMEDIDACOMPRA,COSTO,CODMARCA,CODCLAUNO,
                                        CODCLADOS,CODCLATRES,HABILITADO,FOTO,VENCIMIENTO,SERIE,
                                       PORCDESCUENTO,INVMINIMO,INVMAXIMO,EXENTO,NF,TIPOPROD
                                          FROM PRODUCTOS WHERE EMPNIT=@E", cn)
                    cmd.Parameters.AddWithValue("@E", empnit)
                    Dim da As New SqlDataAdapter
                    da.SelectCommand = cmd
                    da.Fill(tbl)

                    Dim bcCopy As New SqlBulkCopy(strHostBiConectionString)
                    bcCopy.DestinationTableName = "BI_GENERALES_PRODUCTOS"
                    bcCopy.WriteToServer(tbl)


                Dim cmdm As New SqlCommand("SELECT CODMARCA, DESMARCA FROM MARCAS
                                        WHERE EMPNIT=@E", cn)
                cmdm.Parameters.AddWithValue("@E", empnit)
                Dim dam As New SqlDataAdapter
                dam.SelectCommand = cmdm
                dam.Fill(tblmarcas)

                Dim bcCopym As New SqlBulkCopy(strHostBiConectionString)
                bcCopym.DestinationTableName = "BI_GENERALES_MARCAS"
                bcCopym.WriteToServer(tblmarcas)


                r = True

            Catch ex As Exception
                tblmarcas = Nothing
                tbl = Nothing

                r = False

            End Try
        End Using



        cnhbi.Close()
        tbl = Nothing
        tblmarcas = Nothing

        Return r
    End Function










End Class

Imports System.Data.SqlClient
Imports DevExpress.XtraGrid.Views.Tile

Module FuncionesMain

#Region " ** FUNCION PARA EXPORTAR EXCEL DATAGRIDVIEW ** "
    'FUNCION PARA EXPORTAR A EXCEL UN DATAGRID
    Public Sub exportDgvToExcel(ByVal DataGridView1 As DataGridView, ByVal filePath As String)


        Dim sheetIndex As Integer
        Dim Ex As Object
        Dim Wb As Object
        Dim Ws As Object
        Ex = CreateObject("Excel.Application")
        Wb = Ex.workbooks.add

        ' Copy each DataTable as a new Sheet

        'On Error Resume Next
        Dim col, row As Integer
        ' Copy the DataTable to an object array
        Dim rawData(DataGridView1.Rows.Count, DataGridView1.Columns.Count - 1) As Object

        ' Copy the column names to the first row of the object array

        For col = 0 To DataGridView1.Columns.Count - 1
            rawData(0, col) = DataGridView1.Columns(col).HeaderText.ToUpper

        Next

        For col = 0 To DataGridView1.Columns.Count - 1
            For row = 0 To DataGridView1.Rows.Count - 1
                rawData(row + 1, col) = DataGridView1.Rows(row).Cells(col).Value

            Next
        Next
        ' Calculate the final column letter
        Dim finalColLetter As String = String.Empty
        finalColLetter = ExcelColName(DataGridView1.Columns.Count) 'Generate Excel Column Name (Column ID)


        sheetIndex += 1
        Ws = Wb.Worksheets(sheetIndex)
        'Ws.name = "Test10"
        Dim excelRange As String = String.Format("A1:{0}{1}", finalColLetter, DataGridView1.Rows.Count + 1)

        Ws.Range(excelRange, Type.Missing).Value2 = rawData
        Ws = Nothing


        Wb.SaveAs(filePath, Type.Missing, Type.Missing,
     Type.Missing, Type.Missing, Type.Missing, Type.Missing,
     Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing)
        Wb.Close(True, Type.Missing, Type.Missing)
        Wb = Nothing
        ' Release the Application object
        Ex.Quit()
        Ex = Nothing
        ' Collect the unreferenced objects
        GC.Collect()
        'MsgBox("Exported Successfully.", MsgBoxStyle.Information)

    End Sub

    Public Function ExcelColName(ByVal Col As Integer) As String
        If Col < 0 And Col > 256 Then
            'MsgBox("Invalid Argument", MsgBoxStyle.Critical)
            Return Nothing
            Exit Function
        End If
        Dim i As Int16
        Dim r As Int16
        Dim S As String
        If Col <= 26 Then
            S = Chr(Col + 64)
        Else
            r = Col Mod 26
            i = System.Math.Floor(Col / 26)
            If r = 0 Then
                r = 26
                i = i - 1
            End If
            S = Chr(i + 64) & Chr(r + 64)
        End If
        ExcelColName = S
    End Function
#End Region


    Dim objConection As New classConection(cn)


    Public Hablar As New Speech.Synthesis.SpeechSynthesizer


    Public Sub InsertarNotificacion(ByVal titulo As String, ByVal descripcion As String)
        Call AbrirConexionSql()
        Try
            Dim dia, mes, anio, hora, minuto As Integer
            dia = Today.Date.Day
            mes = Today.Date.Month
            anio = Today.Date.Year

            hora = Now.Hour
            minuto = Now.Minute


            Dim cmd As New SqlCommand("SP_NOTIF_HISTORIAL", cn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@EMPNIT", GlobalEmpNit)
            cmd.Parameters.AddWithValue("@ANIO", anio)
            cmd.Parameters.AddWithValue("@MES", mes)
            cmd.Parameters.AddWithValue("@DIA", dia)
            cmd.Parameters.AddWithValue("@HORA", hora)
            cmd.Parameters.AddWithValue("@MINUTO", minuto)
            cmd.Parameters.AddWithValue("@TITULO", titulo)
            cmd.Parameters.AddWithValue("@DESCRIPCION", descripcion)
            cmd.Parameters.AddWithValue("@USUARIO", GlobalNomUsuario)
            cmd.ExecuteNonQuery()

            cmd.Dispose()

        Catch ex As Exception

        End Try
    End Sub


End Module

Imports System.Data.SqlClient
Imports DevExpress.XtraSplashScreen



Public Class ViewReportes

    Private Sub sock()
        'Dim socket As New SocketIOClient.Client("http://192.168.0.100:7777")
        'socket.Connect()

        'socket.Emit("orden nueva", "hola mundo")

        'socket.On("orden nueva", Function(data) msg(data.MessageText))

    End Sub

    Private Function msg(ByVal datos As String) As Boolean
        Dim result As Boolean
        MsgBox("hola socket " & datos)
        Return result
    End Function


    Dim objReports As New ClassReports

    Private Sub ViewReportes_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Me.txtReportesFechaInicial.DateTime = Today.Date
        Me.txtReportesFechaFinal.DateTime = Today.Date



        Dim objProd As New ClassProductos
        With Me.cmbReporteProveedor
            .DataSource = objProd.tblMarcas
            .DisplayMember = "DESMARCA"
            .ValueMember = "CODMARCA"
        End With

    End Sub


    Private Sub cmdBiVentasDocumento_Click(sender As Object, e As EventArgs) Handles cmdBiVentasDocumento.Click
        Call AbrirReporte_VentasDocumento(Me.txtReportesFechaInicial.DateTime, Me.txtReportesFechaFinal.DateTime)
    End Sub

    Private Sub cmdBiVentasClaseDos_Click(sender As Object, e As EventArgs)
        If Me.txtReportesFechaInicial.DateTime.Year = Me.txtReportesFechaFinal.DateTime.Year Then
            If Me.txtReportesFechaInicial.DateTime.Month <= Me.txtReportesFechaFinal.DateTime.Month Then

                Call AbrirReporte_VentaClaseDos(Me.txtReportesFechaInicial.DateTime, Me.txtReportesFechaFinal.DateTime, 2)

            Else
                Call Aviso("Imposible", "No es posible seleccionar una fecha final menor a la fecha inicial", Me.ParentForm)
            End If
        Else
            Call Aviso("No Recomendado", "Para garantizar la eficiencia de los reportes, solo se pueden operar en el mismo año", Me.ParentForm)
        End If
    End Sub

    Private Sub cmdBiVentasVendedor_Click(sender As Object, e As EventArgs)
        If Me.txtReportesFechaInicial.DateTime.Year = Me.txtReportesFechaFinal.DateTime.Year Then
            If Me.txtReportesFechaInicial.DateTime.Month <= Me.txtReportesFechaFinal.DateTime.Month Then

                Call AbrirReporte_VentasVendedor(Me.txtReportesFechaInicial.DateTime, Me.txtReportesFechaFinal.DateTime, 2)

            Else
                Call Aviso("Imposible", "No es posible seleccionar una fecha final menor a la fecha inicial", Me.ParentForm)
            End If
        Else
            Call Aviso("No Recomendado", "Para garantizar la eficiencia de los reportes, solo se pueden operar en el mismo año", Me.ParentForm)
        End If
    End Sub

    Private Sub cmdBiComprasFechas_Click(sender As Object, e As EventArgs) Handles cmdBiComprasFechas.Click
        If Me.txtReportesFechaInicial.DateTime.Year = Me.txtReportesFechaFinal.DateTime.Year Then
            If Me.txtReportesFechaInicial.DateTime.Month <= Me.txtReportesFechaFinal.DateTime.Month Then

                Call AbrirReporte_ComprasFechas(Me.txtReportesFechaInicial.DateTime, Me.txtReportesFechaFinal.DateTime)

            Else
                Call Aviso("Imposible", "No es posible seleccionar una fecha final menor a la fecha inicial", Me.ParentForm)
            End If
        Else
            Call Aviso("No Recomendado", "Para garantizar la eficiencia de los reportes, solo se pueden operar en el mismo año", Me.ParentForm)
        End If

    End Sub

    Private Sub cmdBiVentasProducto_Click(sender As Object, e As EventArgs) Handles btnVentasProducto.Click
        If Me.txtReportesFechaInicial.DateTime.Year = Me.txtReportesFechaFinal.DateTime.Year Then
            If Me.txtReportesFechaInicial.DateTime.Month <= Me.txtReportesFechaFinal.DateTime.Month Then

                Call AbrirReporte_VentasProductos(Me.txtReportesFechaInicial.DateTime, Me.txtReportesFechaFinal.DateTime)

            Else
                Call Aviso("Imposible", "No es posible seleccionar una fecha final menor a la fecha inicial", Me.ParentForm)
            End If
        Else
            Call Aviso("No Recomendado", "Para garantizar la eficiencia de los reportes, solo se pueden operar en el mismo año", Me.ParentForm)
        End If

    End Sub

    Private Sub cmdBiVentasMarca_Click(sender As Object, e As EventArgs) Handles cmdBiVentasMarca.Click
        If Me.txtReportesFechaInicial.DateTime.Year = Me.txtReportesFechaFinal.DateTime.Year Then
            If Me.txtReportesFechaInicial.DateTime.Month <= Me.txtReportesFechaFinal.DateTime.Month Then

                Call AbrirReporte_VentasMarcas(Me.txtReportesFechaInicial.DateTime, Me.txtReportesFechaFinal.DateTime)

            Else
                Call Aviso("Imposible", "No es posible seleccionar una fecha final menor a la fecha inicial", Me.ParentForm)
            End If
        Else
            Call Aviso("No Recomendado", "Para garantizar la eficiencia de los reportes, solo se pueden operar en el mismo año", Me.ParentForm)
        End If


    End Sub



    Private Sub btnVentasVendedorCarta_Click(sender As Object, e As EventArgs)
        Dim objReportes As New ClassReports()
        If objReportes.rptVentasVendedor(GlobalEmpNit, Me.txtReportesFechaInicial.DateTime, Me.txtReportesFechaFinal.DateTime) = True Then
        Else
            MsgBox(GlobalDesError)
        End If

    End Sub

    Private Sub btnSync_ItemClick(sender As Object, e As DevExpress.XtraEditors.TileItemEventArgs)
        Dim objSync As New classSync

        SplashScreenManager.ShowForm(Me, GeneralWaitForm.GetType, True, True, ParentFormState.Locked)

        If objSync.JsonClientes(GlobalEmpNit, True) = True Then
            Call Form1.Mensaje("Clientes generados existosamente")
        End If

        If objSync.JSONProductos(GlobalAnioProceso, GlobalMesProceso, GlobalEmpNit, True) = True Then
            Call Form1.Mensaje("Productos generados existosamente")
        End If

        If objSync.JSONVentasMes(GlobalAnioProceso, GlobalMesProceso, GlobalEmpNit, True) = True Then
            Call Form1.Mensaje("Ventas generadas existosamente")
        End If

        If objSync.JSONVentasVendedor(GlobalAnioProceso, GlobalMesProceso, GlobalEmpNit, True) = True Then
            Call Form1.Mensaje("Ventas por vendedor generadas existosamente")
        End If

        SplashScreenManager.CloseForm()
    End Sub

    Private Sub btnRptVtaClientes_Click(sender As Object, e As EventArgs) Handles btnRptVtaClientes.Click
        Dim objReportes As New ClassReports()
        If objReportes.rptVentasClientes(GlobalEmpNit, Me.txtReportesFechaInicial.DateTime, Me.txtReportesFechaFinal.DateTime) = True Then
        Else
            MsgBox("Error al cargar reporte. " & GlobalDesError)
        End If

    End Sub

    Private Sub btnRptVentasRepartidor_Click(sender As Object, e As EventArgs) Handles btnRptVentasRepartidor.Click

        GlobalSelected_FechaInicial = Me.txtReportesFechaInicial.DateTime
        GlobalSelected_FechaFinal = Me.txtReportesFechaFinal.DateTime

        Dim objReportes As New ClassReports()
        objReportes.rptEfectividadReparto(GlobalEmpNit, Me.txtReportesFechaInicial.DateTime, Me.txtReportesFechaFinal.DateTime)

    End Sub

    Private Sub btnReporteGeneral_Click(sender As Object, e As EventArgs) Handles btnReporteGeneral.Click
        SplashScreenManager.ShowForm(Form1, GeneralWaitForm.GetType, True, True, ParentFormState.Locked)

        Dim objReportes As New ClassReports
        Dim path As String = get_path_to_export("xlsx") 'Application.StartupPath + "\EXPORTS\ReporteVentasGeneral.xlsx"

        Try
            Me.dgvExports.DataSource = Nothing
            Me.dgvExports.DataSource = objReportes.ReporteGeneral(GlobalEmpNit, Me.txtReportesFechaInicial.DateTime, Me.txtReportesFechaFinal.DateTime)

            Call exportToExcel(Me.dgvExports, path)

            SplashScreenManager.CloseForm()

            Process.Start(path)

        Catch ex As Exception
            SplashScreenManager.CloseForm()

            MsgBox("No se pudo Exportar. Error: " + ex.ToString)
        End Try


    End Sub

    Private Sub btnDocumentosExentos_Click(sender As Object, e As EventArgs)
        SplashScreenManager.ShowForm(Form1, GeneralWaitForm.GetType, True, True, ParentFormState.Locked)

        Try

            Dim objReportes As New ClassReports
            Me.GridReportes.DataSource = Nothing
            Me.GridReportes.DataSource = objReportes.tblRptExentos(GlobalEmpNit, Me.txtReportesFechaInicial.DateTime, Me.txtReportesFechaFinal.DateTime)
            Dim path As String = Application.StartupPath + "\EXPORTS\ReporteDeFacturacion.xlsx"
            Me.GridReportes.ExportToXlsx(path)
            Process.Start(path)

        Catch ex As Exception
            MsgBox("No se pudo generar el Reporte: " & GlobalDesError)
        End Try

        SplashScreenManager.CloseForm()
    End Sub

    Private Sub btnRptGastos_Click(sender As Object, e As EventArgs) Handles btnRptGastos.Click
        Dim objReportes As New ClassReports()
        If objReportes.rptGastosFechas(GlobalEmpNit, Me.txtReportesFechaInicial.DateTime, Me.txtReportesFechaFinal.DateTime) = True Then
        Else
            MsgBox("Error al cargar reporte. " & GlobalDesError)
        End If
    End Sub




    'FUNCION PARA EXPORTAR A EXCEL UN DATAGRID
    Private Sub exportToExcel(ByVal DataGridView1 As DataGridView, ByVal filePath As String)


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

    Private Sub btnRptRevisionDatos_Click(sender As Object, e As EventArgs) Handles btnRptRevisionDatos.Click
        SplashScreenManager.ShowForm(Form1, GeneralWaitForm.GetType, True, True, ParentFormState.Locked)

        Dim objReportes As New ClassReports

        Try
            Me.gridRevision.DataSource = Nothing
            Me.gridRevision.DataSource = objReportes.ReporteGeneralRevision(GlobalEmpNit, Me.txtReportesFechaInicial.DateTime, Me.txtReportesFechaFinal.DateTime)



            SplashScreenManager.CloseForm()



        Catch ex As Exception
            SplashScreenManager.CloseForm()

            MsgBox("No se pudo Generar datos. Error: " + ex.ToString)
        End Try
    End Sub

    Private Sub SimpleButton1_Click(sender As Object, e As EventArgs) Handles SimpleButton1.Click

        Dim path As String = Application.StartupPath + "\EXPORTS\DatosRevision.xlsx"
        Me.gridRevision.ExportToXlsx(path)
        Process.Start(path)

    End Sub

    Private Sub SimpleButton2_Click(sender As Object, e As EventArgs) Handles SimpleButton2.Click

        Dim rep As New ReportDesigner
        rep.Show()

        Exit Sub

        Try
            Process.Start(Application.StartupPath + "\ReportsDesign.exe")
        Catch ex As Exception
            MsgBox("El diseñador de reportes no está disponible, consulte a soporte técnico")
        End Try


    End Sub

    Private Sub btnReporteGeneralProveedor_Click(sender As Object, e As EventArgs) Handles btnReporteGeneralProveedor.Click
        SplashScreenManager.ShowForm(Form1, GeneralWaitForm.GetType, True, True, ParentFormState.Locked)

        Dim objReportes As New ClassReports
        Dim path As String = Application.StartupPath + "\EXPORTS\ReporteVentasGeneralProveedor" + Me.cmbReporteProveedor.Text + ".xlsx"

        Try
            Me.dgvExports.DataSource = Nothing
            Me.dgvExports.DataSource = objReportes.ReporteGeneral_proveedor(GlobalEmpNit, Me.txtReportesFechaInicial.DateTime, Me.txtReportesFechaFinal.DateTime, CType(Me.cmbReporteProveedor.SelectedValue, Integer))
            SplashScreenManager.CloseForm()

            Call exportToExcel(Me.dgvExports, path)
            Process.Start(path)

        Catch ex As Exception
            SplashScreenManager.CloseForm()
            MsgBox("No se pudo Exportar. Error: " + ex.ToString)
        End Try


    End Sub

    Private Sub btnInventarioProveedor_Click(sender As Object, e As EventArgs) Handles btnInventarioProveedor.Click
        If Me.cmbReporteProveedor.SelectedIndex >= 0 Then

            Me.GridExportInventario.DataSource = Nothing
            Me.GridExportInventario.DataSource = tblInventarioMarca2(CType(Me.cmbReporteProveedor.SelectedValue, Integer))

            Try
                Dim ruta As String = Application.StartupPath + "\EXPORTS\InventarioMarca" & Me.cmbReporteProveedor.Text & ".xlsx"

                Me.GridExportInventario.ExportToXlsx(ruta)
                Process.Start(ruta)

            Catch ex As Exception
                MsgBox("Ha ocurrido un error y no se pudo cargar el Listado. Error: " & ex.ToString)
            End Try

        Else
            Call Aviso("Importante", "Debe seleccionar una marca para ver su inventario", Me.ParentForm)
        End If

    End Sub
End Class

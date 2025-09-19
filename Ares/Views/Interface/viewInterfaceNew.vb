Imports DevExpress.XtraBars.Docking2010.Customization
Imports DevExpress.XtraSplashScreen
Imports System.Data.SqlClient


Public Class viewInterfaceNew


    Private Sub viewInterfaceNew_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Call CargarGridShorcut()


        If GlobalTipoEmpresa = "CENTRAL" Then
            Me.btnOnlinePlantilla.Visible = True
            Me.btnOnlineGetProductosPrecios.Visible = False
        Else
            Me.btnOnlinePlantilla.Visible = False
            Me.btnOnlineGetProductosPrecios.Visible = True
        End If


        Dim objTipoDoc As New ClassTipoDocumentos(GlobalEmpNit)
        With Me.cmbPMes
            .DataSource = objTipoDoc.tblMeses
            .ValueMember = "CODMES"
            .DisplayMember = "DESMES"
            .SelectedValue = Today.Month
        End With

        Me.cmbPAnio.Text = Today.Year.ToString




        Try
            Call CargarTotales()

            Call CargarChart()

            Call CargarCxc()
        Catch ex As Exception

        End Try



    End Sub

    Private Sub CargarTotales()

        Dim anio As Integer = CType(Me.cmbPAnio.Text, Integer)
        Dim mes As Integer = CType(Me.cmbPMes.SelectedValue, Integer)

        'obtiene el objetivo de la empresa entre otras cosas
        Dim objEmpresa As New ClassEmpresas
        Call objEmpresa.getDatosEmpresa(GlobalEmpNit)

        'MsgBox(GlobalObjetivoEmpresa.ToString + " " + GlobalPresupuestoEmpresa.ToString)

        Me.lbTotalDevoluciones.Text = "--.--"
        Me.lbTotalVentas.Text = "--.--"
        Me.lbTotalNeto.Text = "--.--"
        Me.lbObjetivo.Text = FormatNumber(GlobalObjetivoEmpresa, 2) '"--.--"
        Me.lbLogroObjetivo.Text = "--.-- %"



        Dim totaldevoluciones As Double = getTotalDevoluciones(mes, anio)
        Dim totalventa As Double = getTotalVentas(mes, anio)

        Dim totalneto As Double = totalventa - totaldevoluciones

        Me.lbTotalDevoluciones.Text = FormatNumber(totaldevoluciones, 2)
        Me.lbTotalVentas.Text = FormatNumber(totalventa, 2)

        Me.lbTotalNeto.Text = FormatNumber(totalneto, 2)

        Dim logro As Double = (totalneto / GlobalObjetivoEmpresa) * 100
        Me.lbLogroObjetivo.Text = (FormatNumber(logro, 2)).ToString + " %"

        Dim porcentajebarra As Double = Double.Parse((FormatNumber(logro, 2)))
        If porcentajebarra > 100 Then porcentajebarra = 100
        Me.ProgressBarObjetivo.Value = porcentajebarra

        Dim montodiario As Double = totalneto / Today.Day
        Dim proyeccionmes As Double = montodiario * 30

        Me.lbProyeccionDinero.Text = FormatNumber(proyeccionmes, 2)
        Dim logroproyeccion As Double = (proyeccionmes / GlobalObjetivoEmpresa) * 100
        Me.lbProyeccionPorc.Text = (FormatNumber(logroproyeccion, 2)).ToString + " %"

    End Sub

    Private Sub CargarChart()



        Dim anio As Integer = CType(Me.cmbPAnio.Text, Integer)
        Dim mes As Integer = CType(Me.cmbPMes.SelectedValue, Integer)


        'CARGA EL CHART DE VENTAS POR DIA
        Me.ChartControl1.DataSource = Nothing
        Me.ChartControl1.DataSource = tblVentasDia(mes, anio)
        Me.ChartControl1.RefreshData()


    End Sub

    'tabla ventas día
    Private Function tblVentasDia(ByVal mes As Integer, ByVal anio As Integer) As DataTable

        Dim tbl As New DSDASHBOARD.tblVentasDiaDataTable

        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("SELECT DOCUMENTOS.FECHA, SUM(DOCUMENTOS.TOTALCOSTO) AS COSTO, SUM(DOCUMENTOS.TOTALPRECIO) AS PRECIO, (SUM(DOCUMENTOS.TOTALPRECIO) - SUM(DOCUMENTOS.TOTALCOSTO)) AS UTILIDAD
                            FROM DOCUMENTOS LEFT OUTER JOIN
                            TIPODOCUMENTOS ON DOCUMENTOS.CODDOC = TIPODOCUMENTOS.CODDOC AND DOCUMENTOS.EMPNIT = TIPODOCUMENTOS.EMPNIT
                            WHERE (DOCUMENTOS.STATUS <> 'A') AND (TIPODOCUMENTOS.TIPODOC IN('FAC','FEF','FEC'))
                            GROUP BY DOCUMENTOS.FECHA, DOCUMENTOS.EMPNIT, DOCUMENTOS.ANIO, DOCUMENTOS.MES
                            HAVING (DOCUMENTOS.EMPNIT = @E) AND (DOCUMENTOS.ANIO = @A) AND (DOCUMENTOS.MES = @M)", cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@A", anio)
                cmd.Parameters.AddWithValue("@M", mes)
                Dim da As New SqlDataAdapter
                da.SelectCommand = cmd
                da.Fill(tbl)


            Catch ex As Exception
                tbl = Nothing
                GlobalDesError = ex.ToString
                MsgBox("GRAFICA VENTAS: " + GlobalDesError)
            End Try

        End Using


        Return tbl
    End Function


    'total ventas día
    Private Function getTotalVentas(ByVal mes As Integer, ByVal anio As Integer) As Double

        Dim r As Double

        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("SELECT SUM(DOCUMENTOS.TOTALPRECIO) AS TOTALPRECIO
                                            FROM  DOCUMENTOS LEFT OUTER JOIN
                                        TIPODOCUMENTOS ON DOCUMENTOS.CODDOC = TIPODOCUMENTOS.CODDOC AND DOCUMENTOS.EMPNIT = TIPODOCUMENTOS.EMPNIT
                                        WHERE (DOCUMENTOS.EMPNIT = @E) AND 
                                        (DOCUMENTOS.ANIO = @A) AND 
                                        (DOCUMENTOS.MES = @M) AND 
                                        (DOCUMENTOS.STATUS <> 'A') AND (TIPODOCUMENTOS.TIPODOC IN('FAC','FEF','FES','FEC'))", cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@A", anio)
                cmd.Parameters.AddWithValue("@M", mes)
                Dim dr As SqlDataReader = cmd.ExecuteReader
                dr.Read()
                If dr.HasRows = True Then
                    r = Double.Parse(dr(0))
                Else
                    r = 0
                End If

            Catch ex As Exception
                GlobalDesError = ex.ToString
                r = 0
            End Try

        End Using

        Return r

    End Function

    'total devoluciones día
    Private Function getTotalDevoluciones(ByVal mes As Integer, ByVal anio As Integer) As Double

        Dim r As Double

        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("SELECT SUM(DOCUMENTOS.TOTALPRECIO) AS TOTALPRECIO
                                            FROM  DOCUMENTOS LEFT OUTER JOIN
                                        TIPODOCUMENTOS ON DOCUMENTOS.CODDOC = TIPODOCUMENTOS.CODDOC AND DOCUMENTOS.EMPNIT = TIPODOCUMENTOS.EMPNIT
                                        WHERE (DOCUMENTOS.EMPNIT = @E) AND 
                                        (DOCUMENTOS.ANIO = @A) AND 
                                        (DOCUMENTOS.MES = @M) AND 
                                        (DOCUMENTOS.STATUS <> 'A') AND (TIPODOCUMENTOS.TIPODOC IN('DEV'))", cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@A", anio)
                cmd.Parameters.AddWithValue("@M", mes)
                Dim dr As SqlDataReader = cmd.ExecuteReader
                dr.Read()
                If dr.HasRows = True Then
                    r = Double.Parse(dr(0))
                Else
                    r = 0
                End If

            Catch ex As Exception
                GlobalDesError = ex.ToString
                r = 0
            End Try

        End Using

        Return r

    End Function




    Private Sub CargarGridShorcut()
        Dim tbl As New DSGeneral.tblShorcutsDataTable

        Using cn As New SqlClient.SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlClient.SqlCommand("SELECT NAVEGAR,DESCRIPCION FROM NAVEGAR WHERE ACTIVO='SI'", cn)

                Dim da As New SqlClient.SqlDataAdapter
                da.SelectCommand = cmd
                da.Fill(tbl)

            Catch ex As Exception
                tbl = Nothing
            End Try

            'Me.GridShorcuts.DataSource = Nothing
            'Me.GridShorcuts.DataSource = tbl

        End Using
    End Sub


    Private Sub TileNavPaneMain_ElementClick(sender As Object, e As DevExpress.XtraBars.Navigation.NavElementEventArgs) Handles TileNavPaneMain.ElementClick

        Dim tag As String
        Try
            tag = e.Element.Tag.ToString
        Catch ex As Exception
            tag = ""
        End Try


        Select Case tag


            Case "ONLINE"
                Me.FlyoutPanelOnline.ShowPopup()
            Case "PLANTILLAPRODUCTOS"
                Dim msn As String = "Aviso, esta opción subirá el catálogo de productos para que las otras sedes lo descarguen, evite hacerlo si no se encuentra en la sede central"

                fcn_HablarTexto(msn)

                MsgBox(msn)

                Call NAVEGAR("PLANTILLAPRODUCTOS")

            Case Else
                Call NAVEGAR(tag)

        End Select



    End Sub


    Private Sub btnOnlineDomicilio_Click(sender As Object, e As EventArgs)
        Call NAVEGAR("DOMICILIO")
    End Sub

    Private Sub btnOnlinePreventa_Click(sender As Object, e As EventArgs)
        Call NAVEGAR("SYNC2")
    End Sub

    Private Sub btnOnlineTBod_Click(sender As Object, e As EventArgs) Handles btnOnlineTBod.Click
        Call NAVEGAR("SYNC")
    End Sub

    Private Sub btnOnlineTSuc_Click(sender As Object, e As EventArgs) Handles btnOnlineTSuc.Click
        Call NAVEGAR("SYNC_2")
    End Sub

    Private Sub btnOnlineGetProductos_Click(sender As Object, e As EventArgs)
        Call NAVEGAR("SYNCPRODUCTOS")
    End Sub

    Private Sub btnOnlineGetProductosPrecios_Click(sender As Object, e As EventArgs) Handles btnOnlineGetProductosPrecios.Click
        Call NAVEGAR("SYNCPRECIOS")
    End Sub

    Private Sub btnOnlineGetInventarios_Click(sender As Object, e As EventArgs)
        Call NAVEGAR("INVENTARIO_ONLINE")
    End Sub

    Private Sub btnOnlineGetCortes_Click(sender As Object, e As EventArgs)
        Call NAVEGAR("CORTES_ONLINE")
    End Sub

    Private Sub btnOnlineVentas_Click(sender As Object, e As EventArgs)
        Call NAVEGAR("VENTAS_ONLINE")
    End Sub

    Private Sub btnOnlinePlantilla_Click(sender As Object, e As EventArgs) Handles btnOnlinePlantilla.Click
        Dim msn As String = "Aviso, esta opción subirá el catálogo de productos para que las otras sedes lo descarguen, evite hacerlo si no se encuentra en la sede central"

        fcn_HablarTexto(msn)

        MsgBox(msn)

        Call NAVEGAR("PLANTILLAPRODUCTOS")

    End Sub

    Private Sub btnOnlineVentasDomicilio_Click(sender As Object, e As EventArgs)
        Call NAVEGAR("VENTAS_DOMICILIO")
    End Sub

    Private Sub btnSyncDashboardVentas_Click(sender As Object, e As EventArgs)
        If Confirmacion("Está seguro que desea iniciar la sincronización?", Me.ParentForm) = True Then
            If Form1.BackgroundWorkerSync.IsBusy = False Then
                Form1.BackgroundWorkerSync.RunWorkerAsync()
            End If
        End If

    End Sub



    Private Sub btnOnlinePedidosVentas_Click(sender As Object, e As EventArgs) Handles btnOnlinePedidosVentas.Click
        Call NAVEGAR("ONLINE_PREVENTAS")
    End Sub

    Private Sub btnMenEmbarques_Click(sender As Object, e As EventArgs) Handles btnMenEmbarques.Click
        Call NAVEGAR("EMBARQUES")
    End Sub

    Private Sub btnOnlineGetCensoGeneral_Click(sender As Object, e As EventArgs) Handles btnOnlineGetCensoGeneral.Click
        If Confirmacion("¿Está seguro que desea descargar el Censo General?", Me.ParentForm) = True Then

            Dim objGen As New classGeneralHost(strSqlConectionString, strHostConectionString, strHostBiConectionString)

            SplashScreenManager.ShowForm(Me.ParentForm, GeneralWaitForm.GetType, True, True, ParentFormState.Locked)

            Me.GridControlExports.DataSource = Nothing
            Me.GridControlExports.DataSource = objGen.getCensoGeneral()
            Dim fech As String = Today.Day.ToString + "-" + Today.Month.ToString + "-" + Today.Year.ToString
            Dim path As String = Application.StartupPath + "\EXPORTS\CENSOGENERAL" + fech + ".XLS"

            SplashScreenManager.CloseForm()

            Me.GridControlExports.ExportToXlsx(path)
            Me.GridControlExports.DataSource = Nothing

            Process.Start(path)

        End If
    End Sub

    Private Sub btnOnlineCenso_Click(sender As Object, e As EventArgs) Handles btnOnlineCenso.Click
        If FlyoutDialog.Show(Me.ParentForm, New viewOnlineClientesCenso) = DialogResult.OK Then

        End If
    End Sub

    Private Sub WindowsUIButtonPanelSubida_ButtonClick(sender As Object, e As DevExpress.XtraBars.Docking2010.ButtonEventArgs) Handles WindowsUIButtonPanelSubida.ButtonClick

        Dim tag As String = e.Button.Properties.Tag.ToString()
        Select Case tag
            Case "DATAVENDEDOR"
                If Confirmacion("¿Está seguro que desea Subir los datos a Gerencia?", Me.ParentForm) = True Then
                    Dim objS As New express_sync.classSqlSvrSync(strSqlConectionString, strHostConectionString, Token)

                    getLoader()

                    If objS.delete_ventasnetas(GlobalEmpNit, Today.Year, Today.Month) = True Then
                        If objS.fcnSendVentas(Today.Year, Today.Month, GlobalEmpNit) = True Then
                            Form1.Mensaje("Datos subidos exitosamente!!")
                        Else
                            Call Form1.Mensaje("Error al sincronizar ventas" & objS.DesError.ToString)
                        End If

                    End If


                    closeLoader()


                End If
            Case "PRODUCTOS"
                If Confirmacion("¿Está seguro que desea subir su CATÁLOGO DE PRODUCTOS Y PRECIOS ?", Me.ParentForm) = True Then
                    Dim objGen As New classGeneralHost(strSqlConectionString, strHostConectionString, strHostBiConectionString)

                    SplashScreenManager.ShowForm(Me.ParentForm, GeneralWaitForm.GetType, True, True, ParentFormState.Locked)

                    'subiendo marcas
                    If objGen.delMarcas() = True Then
                        If objGen.postMarcas() = True Then
                            Form1.Mensaje("MARCAS subidas con éxito")
                        Else
                            Form1.Mensaje("No se subieron las marcas")
                        End If
                    End If

                    'subiendo productos
                    If objGen.delProductosLocal = True Then
                        If objGen.postProductosLocal() = True Then
                            Form1.Mensaje("PRODUCTOS subidos con éxito")
                        Else
                            Form1.Mensaje("No se subieron los PRODUCTOS")
                        End If
                    End If

                    'subiendo precios
                    If objGen.delPreciosLocal = True Then
                        If objGen.postPreciosLocal() = True Then
                            Form1.Mensaje("PRECIOS subidos con éxito")
                        Else
                            Form1.Mensaje("No se subieron los PRECIOS")
                        End If
                    End If

                    'REINDEXA LAS TABLAS PARA EVITAR PROBLEMAS
                    If objGen.reindexarTabla("ME_PRODUCTOS") Then
                    End If
                    If objGen.reindexarTabla("ME_PRECIOS") Then
                    End If

                    SplashScreenManager.CloseForm()

                End If



            Case "CLIENTES"
                If Confirmacion("¿Está seguro que desea subir su catálogo de clientes?", Me.ParentForm) = True Then
                    Dim objGen As New classGeneralHost(strSqlConectionString, strHostConectionString, strHostBiConectionString)

                    SplashScreenManager.ShowForm(Me.ParentForm, GeneralWaitForm.GetType, True, True, ParentFormState.Locked)

                    'subiendo clientes
                    If objGen.delClientes() = True Then
                        If objGen.postClientes() = True Then
                            If objGen.reindexarTabla("ME_CLIENTES") Then
                            End If
                            Form1.Mensaje("CLIENTES subidos con éxito")
                        Else
                            Form1.Mensaje("No se subieron las CLIENTES")
                        End If
                    End If

                    SplashScreenManager.CloseForm()

                End If


            Case "EMBARQUES"
                If Confirmacion("¿Está seguro que desea subir los EMBARQUES?", Me.ParentForm) = True Then
                    Dim objGen As New classGeneralHost(strSqlConectionString, strHostConectionString, strHostBiConectionString)

                    SplashScreenManager.ShowForm(Me.ParentForm, GeneralWaitForm.GetType, True, True, ParentFormState.Locked)

                    'subiendo los embarques
                    If objGen.delEmbarques() = True Then
                        If objGen.postEmbarques() = True Then
                            Form1.Mensaje("EMBARQUES subidos con éxito")
                        Else
                            Form1.Mensaje("No se subieron los EMBARQUES")
                        End If
                    End If

                    SplashScreenManager.CloseForm()

                End If

            Case "BI"
                If Confirmacion("¿Está seguro que desea subir la información de Bussiness Intelligence?", Me.ParentForm) = True Then
                    If FlyoutDialog.Show(Me.ParentForm, New viewGetAnioMes) = DialogResult.OK Then
                        Dim objGen As New classGeneralHost(strSqlConectionString, strHostConectionString, strHostBiConectionString)


                        getLoader()

                        If objGen.bi_cleanDataGeneral(GlobalSelectedMes, GlobalSelectedAnio) = True Then
                            Form1.Mensaje("Datos Limpiados con éxito.. ")

                            If objGen.bi_sendDataGeneral(GlobalSelectedMes, GlobalSelectedAnio) = True Then
                                Form1.Mensaje("Datos Enviados Exitosamente!!")
                            Else
                                Form1.Mensaje("No se pudieron subir los datos")
                            End If

                            If objGen.bi_cleanDatosEmpresa(GlobalSelectedMes, GlobalSelectedAnio) = True Then
                                If objGen.bi_updateDatosEmpresa(GlobalSelectedMes, GlobalSelectedAnio) = True Then
                                    Form1.Mensaje("Totales de Empresas actualizados correctamente!!")
                                End If
                            End If

                            If objGen.bi_cleanDataMunicipio() = True Then
                                If objGen.bi_sendDataMunicipios() = True Then
                                    Form1.Mensaje("Municipios actualizados correctamente!!")
                                End If
                            End If

                            If objGen.bi_cleanDataCompras(GlobalSelectedMes, GlobalSelectedAnio) = True Then
                                If objGen.bi_sendDataCompras(GlobalSelectedMes, GlobalSelectedAnio) = True Then
                                    Form1.Mensaje("Compras Enviados Exitosamente!!")
                                Else
                                    Form1.Mensaje("No se pudieron subir los datos de compras")
                                End If
                            End If


                        Else
                            Form1.Mensaje("No se pudo Limpiar los datos anteriores")
                        End If

                        closeLoader()
                    End If

                End If

        End Select

    End Sub



    Private Sub PictureBox3_Click(sender As Object, e As EventArgs)
        Dim view As String = InputBox("Escriba el view a navegar")
        Call NAVEGAR(view)

    End Sub

    Private Sub btnCargarDatos_Click(sender As Object, e As EventArgs) Handles btnCargarDatos.Click

        'Call CargarChart()
        Call CargarTotales()
        Call CargarCxc()

    End Sub

    Private Sub CargarCxc()
        Dim ocxc As New ClassCxc
        Dim anio As Integer = CType(Me.cmbPAnio.Text, Integer)
        Dim mes As Integer = CType(Me.cmbPMes.SelectedValue, Integer)

        Dim tbl As DataTable = ocxc.tblDocumentosCredito(mes, anio)

        Me.gridCreditos.DataSource = Nothing
        Me.gridCreditos.DataSource = tbl
        Me.gridCreditos.Refresh()

        Dim total As Double = 0
        For Each row As DataRow In tbl.Rows
            total = total + Double.Parse(row("SALDO"))
        Next

        Me.lbTotalCreditos.Text = FormatNumber(total, 2).ToString

    End Sub



    Dim drwfc As DataRow

    Private Sub GridViewCreditos_focusedRowChanged(sender As Object, e As DevExpress.XtraGrid.Views.Base.focusedRowChangedEventArgs) Handles GridViewCreditos.focusedRowChanged
        drwfc = Nothing
        Try
            drwfc = Me.GridViewCreditos.GetfocusedDataRow
            SelectedCoddoc = drwfc.Item(0).ToString
            SelectedCorrelativo = Double.Parse(drwfc.Item(1))
        Catch ex As Exception
            SelectedCorrelativo = 0
        End Try
    End Sub

    Private Sub GridViewCreditos_DoubleClick(sender As Object, e As EventArgs) Handles GridViewCreditos.DoubleClick

        If SelectedCorrelativo = 0 Then
            MsgBox("No se seleccionó ninguna factura")
            Exit Sub

        End If
        Try
            If rpt_factura(SelectedCoddoc, SelectedCorrelativo) = True Then
            Else
                MsgBox("No se pudo cargar el documento. Error :" & GlobalDesError)
            End If

        Catch ex As Exception
            MsgBox("No se pudo mostrar esta factura")
        End Try


    End Sub

    Private Sub GridViewCreditos_KeyDown(sender As Object, e As KeyEventArgs) Handles GridViewCreditos.KeyDown
        If e.KeyCode = Keys.P Then
            If SelectedCorrelativo = 0 Then
                MsgBox("No se seleccionó ninguna factura")
                Exit Sub

            End If
            Try
                If rpt_factura(SelectedCoddoc, SelectedCorrelativo) = True Then
                Else
                    MsgBox("No se pudo cargar el documento. Error :" & GlobalDesError)
                End If

            Catch ex As Exception
                MsgBox("No se pudo mostrar esta factura")
            End Try
        End If
    End Sub



    Private Sub TileControlMenu_ItemClick(sender As Object, e As DevExpress.XtraEditors.TileItemEventArgs)

        Dim tag As String = e.Item.Tag.ToString

        Call NAVEGAR(tag)

    End Sub



    Private Sub lbTotalCreditos_Click(sender As Object, e As EventArgs) Handles lbTotalCreditos.Click
        Me.FlyoutPanelCreditos.ShowPopup()
    End Sub





#Region " ** CONTABILIDAD ** "


    Private Sub btnActualizarInv_Click(sender As Object, e As EventArgs) Handles btnActualizarInv.Click
        If Confirmacion("Está seguro que desea Actualizar el Inventario, puede tardar unos minutos?", Me.ParentForm) = True Then

            Dim objInventarios As New classInventario(GlobalEmpNit, GlobalAnioProceso, GlobalMesProceso)
            'SplashScreenManager.ShowForm(Me.ParentForm, GeneralWaitForm.GetType, True, True, ParentFormState.Locked)

            getLoader()

            Dim result As String

            If objInventarios.fcn_actualizar_inventario() = True Then
                result = "Actualización completada exitosamente"
            Else
                result = "Algo salió mal. Error: " & GlobalDesError
            End If

            'SplashScreenManager.CloseForm()
            closeLoader()

            MsgBox(result.ToString)


        End If
    End Sub

    Private Sub btnMantenimientoDb_Click(sender As Object, e As EventArgs) Handles btnMantenimientoDb.Click
        If Confirmacion("¿Está seguro que desea darle Mantenimiento al sistema?", Me.ParentForm) = True Then
            Call doDbMantenaince()
        End If
    End Sub



    Private Sub btnActualizarCambiosClientes_Click(sender As Object, e As EventArgs) Handles btnActualizarCambiosClientes.Click

        MsgBox("en construccion")

    End Sub






#End Region


End Class

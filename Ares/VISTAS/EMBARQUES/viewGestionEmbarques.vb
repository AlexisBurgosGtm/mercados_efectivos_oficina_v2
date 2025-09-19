
Imports System.Data.SqlClient
Imports DevExpress.XtraBars.Docking2010.Customization
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraSplashScreen

Public Class viewGestionEmbarques

    Dim objEmbarques As New classEmbarques




    Private Sub viewGestionEmbarques_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        'TAB GESTION PEDIDOS
        Me.txtFechaInicial.DateTime = Today.Date
        Me.txtFechaFinal.DateTime = Today.Date

        Me.txtFRptInicial.DateTime = Today.Date
        Me.txtFRptFinal.DateTime = Today.Date

        'parametros de reportes
        Me.txtReportesFechaInicial.DateTime = Today.Date
        Me.txtReportesFechaFinal.DateTime = Today.Date

        Me.txtRepCambioFechaInicial.DateTime = Today.Date
        Me.txtRepCambioFechaFinal.DateTime = Today.Date


        Me.txtFELCantidadFactGeneral.Text = "0"
        Me.txtFELCantidadVendedor.Text = "0"

        Me.cmbFELFiltroLista.Text = "TODAS"

        Call CargarComboboxes()
        Call CargarComboEmbarques()


        'TAB RESUMENES
        Me.TimerCargarEmbarques.Start()

        'TAB FACTURAS FEL
        Me.txtFelFechaInicial.DateTime = Today.Date
        Me.txtFelFechaFinal.DateTime = Today.Date

        'PREDEFINE FEL NORMAL
        Me.switchFELNormal.IsOn = Form1.SwitchConfigClaveVendedor.IsOn

    End Sub



#Region " ** TAB GESTION PEDIDOS ** "

    Private Sub cmbCoddoc_KeyDown(sender As Object, e As KeyEventArgs) Handles cmbCoddoc.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.btnCargarGridFacturas.PerformClick()
        End If
    End Sub

    Private Sub txtFacInicial_KeyDown(sender As Object, e As KeyEventArgs) Handles txtFacInicial.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.txtFacFinal.Select()
        End If
    End Sub

    Private Sub txtFacFinal_KeyDown(sender As Object, e As KeyEventArgs) Handles txtFacFinal.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.cmbEmbarque.Select()
        End If
    End Sub

    Private Sub cmbEmbarque_KeyDown(sender As Object, e As KeyEventArgs) Handles cmbEmbarque.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.btnAsignarEmbarque.Select()
        End If
    End Sub

    Private Sub cmbVendedor_KeyDown(sender As Object, e As KeyEventArgs) Handles cmbVendedor.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.btnAsignarVendedor.Select()
        End If
    End Sub


    Private Sub CargarComboboxes()

        'COMBO CODDOC
        Dim objTipoDoc As New ClassTipoDocumentos(GlobalEmpNit)
        With Me.cmbCoddoc
            .DataSource = objTipoDoc.tblCoddoc("FAC")
            .ValueMember = "CODDOC"
            .DisplayMember = "CODDOC"
        End With

        'COMBO VENDEDORES
        Dim objEmpleados As New ClassEmpleados
        With Me.cmbVendedor
            .DataSource = objEmpleados.tblListaEmpleadosTipo(GlobalEmpNit, 3)
            .DisplayMember = "NOMEMP"
            .ValueMember = "CODEMP"
        End With

        'COMBO VENDEDORES FEL
        With Me.cmbFELVendedor
            .DataSource = objEmpleados.tblListaEmpleadosTipo(GlobalEmpNit, 3)
            .DisplayMember = "NOMEMP"
            .ValueMember = "CODEMP"
        End With


        'CARGAR COMBO MESES
        With Me.cmbEmbarquesMes
            .DataSource = objTipoDoc.tblMeses
            .DisplayMember = "DESMES"
            .ValueMember = "CODMES"
        End With

        'CARGA LAS MARCAS
        Dim objM As New ClassProductos()
        With Me.cmbReporteProveedor
            .DataSource = objM.tblMarcas
            .DisplayMember = "DESMARCA"
            .ValueMember = "CODMARCA"
        End With


        Me.cmbEmbarquesMes.SelectedValue = Today.Month
        Me.cmbEmbarquesAnio.Text = Today.Year.ToString

    End Sub

    Private Sub CargarComboEmbarques()
        'COMBO EMBARQUES
        Dim objEmbarques As New classEmbarques
        With Me.cmbEmbarque
            .DataSource = objEmbarques.tblEmbarquesFechas(Me.txtFechaInicial.DateTime, Me.txtFechaFinal.DateTime)
            .ValueMember = "CODEMBARQUE"
            .DisplayMember = "CODDES"
        End With

        With Me.cmbVerInvEmbarques
            .DataSource = objEmbarques.tblEmbarquesFechas(Me.txtFechaInicial.DateTime, Me.txtFechaFinal.DateTime)
            .ValueMember = "CODEMBARQUE"
            .DisplayMember = "CODDES"
        End With

    End Sub

    Private Sub btnCargarGridFacturas_Click(sender As Object, e As EventArgs) Handles btnCargarGridFacturas.Click
        Call CargarGridFacturas()
        Call CargarComboEmbarques()
    End Sub

    Private Sub CargarGridFacturas()

        Dim tbl As New DataTable

        Dim inicial As Date = Me.txtFechaInicial.DateTime
        Dim final As Date = Me.txtFechaFinal.DateTime
        Dim coddoc As String = Me.cmbCoddoc.SelectedValue.ToString

        'MsgBox(String.Format("coddoc: {0}, Inicial: {1}, Final: {2}", coddoc, inicial.ToString, inicial.ToString))

        Me.gridFacturas.DataSource = Nothing
        Me.gridFacturas.DataSource = objEmbarques.tblListaFacturas(coddoc, inicial, final)

    End Sub


    Private Sub btnAsignarEmbarque_Click(sender As Object, e As EventArgs) Handles btnAsignarEmbarque.Click

        If Me.cmbEmbarque.SelectedIndex >= 0 Then
        Else
            MsgBox("Selecione un Embarque de la lista")
            Exit Sub
        End If

        If Me.cmbEmbarque.SelectedValue.ToString = "" Then

        End If

        If Me.txtFacInicial.Text <> "" Then
            If Me.txtFacFinal.Text <> "" Then
                If Double.Parse(Me.txtFacInicial.Text) <= Double.Parse(Me.txtFacFinal.Text) Then
                    If Confirmacion("¿Está seguro que desea Asignar este Embarque?", Me.ParentForm) Then
                        Dim objEmbarques As New classEmbarques
                        If objEmbarques.putEmbarque(Me.cmbCoddoc.SelectedValue.ToString, Double.Parse(Me.txtFacInicial.Text), Double.Parse(Me.txtFacFinal.Text), Me.cmbEmbarque.SelectedValue.ToString,
                                                    Me.txtFechaInicial.DateTime, Me.txtFechaFinal.DateTime) = True Then
                            MsgBox("Embarque asignado exitosamente !!")
                            Call CargarGridFacturas()
                        Else
                            MsgBox("No se pudo asignar el Embarque. Error: " + objEmbarques.DesError.ToString)
                        End If


                    End If
                Else
                    MsgBox("No puedes asignar una factura inicial mayor a la final")
                End If
            Else
                MsgBox("Indica la Factura Final (Al)")
            End If
        Else
            MsgBox("Indica la Factura Inicial (Del)")
        End If
    End Sub

    Private Sub btnAsignarVendedor_Click(sender As Object, e As EventArgs) Handles btnAsignarVendedor.Click
        If Me.cmbVendedor.SelectedIndex >= 0 Then
        Else
            MsgBox("Selecione un Vendedor de la lista")
            Exit Sub
        End If

        If Me.txtFacInicial.Text <> "" Then
            If Me.txtFacFinal.Text <> "" Then
                If Double.Parse(Me.txtFacInicial.Text) <= Double.Parse(Me.txtFacFinal.Text) Then
                    If Confirmacion("¿Está seguro que desea Asignar este Vendedor a las facturas?", Me.ParentForm) Then
                        Dim objEmbarques As New classEmbarques
                        If objEmbarques.putVendedor(Me.cmbCoddoc.SelectedValue.ToString, Double.Parse(Me.txtFacInicial.Text),
                                                    Double.Parse(Me.txtFacFinal.Text), CType(Me.cmbVendedor.SelectedValue, Integer),
                                                    Me.txtFechaInicial.DateTime, Me.txtFechaFinal.DateTime) = True Then

                            MsgBox("Vendedor asignado exitosamente !!")

                            Call CargarGridFacturas()

                        Else
                            MsgBox("No se pudo asignar el Vendedor. Error: " + objEmbarques.DesError.ToString)
                        End If


                    End If
                Else
                    MsgBox("No puedes asignar una factura inicial mayor a la final")
                End If
            Else
                MsgBox("Indica la Factura Final (Al)")
            End If
        Else
            MsgBox("Indica la Factura Inicial (Del)")
        End If
    End Sub



#End Region


#Region " ** TAB EMBARQUES ** "

    Private Sub btnEmbarques_Click(sender As Object, e As EventArgs) Handles btnEmbarques.Click

        Dim dr As DataRow = Nothing

        If FlyoutDialog.Show(Me.ParentForm, New viewEmbarques(False, dr)) = DialogResult.OK Then
            Call CargarComboEmbarques()
            Call cargarGridEmbarques(Me.switchCompletosFinalizados.IsOn, CType(Me.cmbEmbarquesMes.SelectedValue, Integer), CType(Me.cmbEmbarquesAnio.Text, Integer))
        End If

    End Sub

    Private Sub switchCompletosFinalizados_Toggled(sender As Object, e As EventArgs) Handles switchCompletosFinalizados.Toggled
        Call cargarGridEmbarques(Me.switchCompletosFinalizados.IsOn, CType(Me.cmbEmbarquesMes.SelectedValue, Integer), CType(Me.cmbEmbarquesAnio.Text, Integer))
    End Sub

    Private Sub cargarGridEmbarques(ByVal finalizados As Boolean, ByVal mes As Integer, ByVal anio As Integer)

        Dim objEmb As New classEmbarques
        Me.GridEmbarques.DataSource = Nothing

        If finalizados = False Then
            Me.GridEmbarques.DataSource = objEmb.tblEmbarquesPendientes(CType(Me.cmbEmbarquesMes.SelectedValue, Integer), CType(Me.cmbEmbarquesAnio.Text, Integer))
        Else
            Me.GridEmbarques.DataSource = objEmb.tblEmbarquesFinalizados(CType(Me.cmbEmbarquesMes.SelectedValue, Integer), CType(Me.cmbEmbarquesAnio.Text, Integer))
        End If

    End Sub

    'el timer es para evitar errores por carga inmediata antes de crear los controles necesarios
    Private Sub TimerCargarEmbarques_Tick(sender As Object, e As EventArgs) Handles TimerCargarEmbarques.Tick

        Call cargarGridEmbarques(Me.switchCompletosFinalizados.IsOn, CType(Me.cmbEmbarquesMes.SelectedValue, Integer), CType(Me.cmbEmbarquesAnio.Text, Integer))
        Call CargarGridRutasReparto()

        Me.TimerCargarEmbarques.Stop()
    End Sub


    Private Sub btnEmbarquesCargarGridEmbarques_Click(sender As Object, e As EventArgs) Handles btnEmbarquesCargarGridEmbarques.Click
        Call cargarGridEmbarques(Me.switchCompletosFinalizados.IsOn, CType(Me.cmbEmbarquesMes.SelectedValue, Integer), CType(Me.cmbEmbarquesAnio.Text, Integer))
    End Sub

    Dim drw As DataRow

    Private Sub GridViewEmbarques_focusedRowChanged(sender As Object, e As DevExpress.XtraGrid.Views.Base.focusedRowChangedEventArgs) Handles GridViewEmbarques.focusedRowChanged
        drw = Nothing
        Try
            drw = Me.GridViewEmbarques.GetfocusedDataRow
        Catch ex As Exception

        End Try
    End Sub

    Private Sub GridViewEmbarques_DoubleClick(sender As Object, e As EventArgs) Handles GridViewEmbarques.DoubleClick
        Me.RadialMenuEmbarques.ShowPopup(MousePosition)
    End Sub

    Private Sub GridViewEmbarques_KeyDown(sender As Object, e As KeyEventArgs) Handles GridViewEmbarques.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.RadialMenuEmbarques.ShowPopup(MousePosition)
        End If
    End Sub

#End Region


#Region " ** RADIAL MENU ** "

    '********************************************
    '*******  RADIAL MENU EMBARQUES *************
    '********************************************
    Private Sub btnRadMenEmbarquesEditar_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnRadMenEmbarquesEditar.ItemClick

        If FlyoutDialog.Show(Me.ParentForm, New viewEmbarques(True, drw)) = DialogResult.OK Then
            Call CargarComboEmbarques()
            Call cargarGridEmbarques(Me.switchCompletosFinalizados.IsOn, CType(Me.cmbEmbarquesMes.SelectedValue, Integer), CType(Me.cmbEmbarquesAnio.Text, Integer))
        End If

    End Sub

    Private Sub btnRadMenEmbarquesFinalizar_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnRadMenEmbarquesFinalizar.ItemClick

        GlobalSelectedCodEmbarque = drw.Item(0).ToString

        If Me.switchCompletosFinalizados.IsOn = False Then
            If Confirmacion("¿Está seguro que desea Finalizar este Embarque?", Me.ParentForm) = True Then



                If FlyoutDialog.Show(Me.ParentForm, New viewFinalizarEmbarque(drw.Item(0).ToString)) = DialogResult.OK Then
                    Call cargarGridEmbarques(Me.switchCompletosFinalizados.IsOn, CType(Me.cmbEmbarquesMes.SelectedValue, Integer), CType(Me.cmbEmbarquesAnio.Text, Integer))
                End If


            End If
        Else
            objEmbarques.rptEmbarqueFinalizado(drw.Item(0).ToString)


        End If
    End Sub


    Private Sub btnRadMenEmbarquesEliminar_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnRadMenEmbarquesEliminar.ItemClick

        If objEmbarques.verify_movimientos_embarques(drw.Item(0).ToString) = True Then
            MsgBox("Este Embarque ya tiene movimientos, no se puede eliminar a menos que se cambie primero el embarque a los documentos asociados")
            Exit Sub
        End If



        If FlyoutDialog.Show(Me.ParentForm, New ViewClave(Form1.txtConfigClaveVerificaExistencia.Text)) = DialogResult.OK Then


            If Confirmacion("¿Está seguro que desea ELIMINAR este Embarque?", Me.ParentForm) = True Then



                If objEmbarques.eliminarEmbarque(drw.Item(0).ToString) = True Then
                    MsgBox("Embarque eliminado exitosamente!!")

                    Call Form1.EnviarNotificacionesEmail(0, "Ares te Informa: Eliminación de Embarque", "El usuario " & GlobalNomUsuario & " Ha eliminado el embarque " & drw.Item(0).ToString)


                    Call cargarGridEmbarques(Me.switchCompletosFinalizados.IsOn, CType(Me.cmbEmbarquesMes.SelectedValue, Integer), CType(Me.cmbEmbarquesAnio.Text, Integer))
                Else
                    MsgBox("No se pudo Eliminar el embarque. Error: " + objEmbarques.DesError)
                End If
            End If

        End If

    End Sub


    Private Sub btnRadMenEmbarquesHabilitar_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnRadMenEmbarquesHabilitar.ItemClick

        If Me.switchCompletosFinalizados.IsOn = False Then
            MsgBox("Esta opción solo funciona con Embarques Finalizados")
            Exit Sub
        End If

        If FlyoutDialog.Show(Me.ParentForm, New ViewClave(Form1.txtConfigClaveVerificaExistencia.Text)) = DialogResult.OK Then

            If Confirmacion("¿Está seguro que desea VOLVER A HABILITAR este Embarque?", Me.ParentForm) = True Then
                If objEmbarques.habilitarEmbarque(drw.Item(0).ToString) = True Then
                    MsgBox("Embarque HABILITADO exitosamente!!")

                    Call cargarGridEmbarques(Me.switchCompletosFinalizados.IsOn, CType(Me.cmbEmbarquesMes.SelectedValue, Integer), CType(Me.cmbEmbarquesAnio.Text, Integer))
                Else
                    MsgBox("No se pudo HABILITAR el embarque. Error: " + objEmbarques.DesError)
                End If
            End If

        End If
    End Sub

    Private Sub btnRadMenEmbarquesCreditos_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnRadMenEmbarquesCreditos.ItemClick

        objEmbarques.rptEmbarqueCreditos(drw.Item(0).ToString)


    End Sub





    '********************************************
    '********************************************
    '********************************************
#End Region

#Region " ** IMPRESION DE DOCUMENTOS ** "

    Dim strCodEmbarque As String = ""

    Private Sub btnPickingVendedor_Click(sender As Object, e As EventArgs) Handles btnPickingVendedor.Click

        strCodEmbarque = Me.cmbEmbarque.SelectedValue.ToString

        If Me.cmbVendedor.SelectedIndex >= 0 Then
        Else
            MsgBox("Seleccione un Vendedor de la lista")
            Exit Sub
        End If

        If Me.cmbEmbarque.SelectedIndex >= 0 Then
        Else
            MsgBox("Seleccione un Embarque de la lista")
            Exit Sub
        End If


        objEmbarques.rptEmbarqueProductosVendedor(strCodEmbarque, CType(Me.cmbVendedor.SelectedValue, Integer))

    End Sub

    Private Sub btnImprimirDocumentos_Click(sender As Object, e As EventArgs) Handles btnImprimirDocumentos.Click

        strCodEmbarque = Me.cmbEmbarque.SelectedValue.ToString
        Me.lbCodEmbarqueSeleccionado.Text = strCodEmbarque


        Me.lbMensajePicking.Text = (objEmbarques.verify_picking_two(strCodEmbarque))

        Me.FlyoutPanelImpresion.ShowPopup()



    End Sub

    Private Sub btnRadMenEmbarquesDocumentos_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnRadMenEmbarquesDocumentos.ItemClick

        strCodEmbarque = drw.Item(0).ToString
        Me.lbCodEmbarqueSeleccionado.Text = strCodEmbarque

        Me.lbMensajePicking.Text = (objEmbarques.verify_picking_two(strCodEmbarque))

        Me.FlyoutPanelImpresion.ShowPopup()

    End Sub

    Private Sub btnCerrarFlyoutImpresion_Click(sender As Object, e As EventArgs) Handles btnCerrarFlyoutImpresion.Click
        Me.FlyoutPanelImpresion.HidePopup()
    End Sub



    Private Sub btnImprimirPicking_Click(sender As Object, e As EventArgs) Handles btnImprimirPicking.Click
        objEmbarques.rptEmbarqueProductos(strCodEmbarque)
    End Sub

    Private Sub btnImprimirListaFacturas_Click(sender As Object, e As EventArgs) Handles btnImprimirListaFacturas.Click
        objEmbarques.rptEmbarqueDocumentos(strCodEmbarque)
    End Sub

    Private Sub btnImprimirBoletas_Click(sender As Object, e As EventArgs) Handles btnImprimirBoletas.Click
        objEmbarques.rptEmbarqueBoletas(strCodEmbarque, "BOLETA")
    End Sub

    Private Sub btnImprimirBoletasFel_Click(sender As Object, e As EventArgs) Handles btnImprimirBoletasFel.Click
        objEmbarques.rptEmbarqueBoletasFEL_MEDIACARTA(strCodEmbarque)
    End Sub

    Private Sub btnImprimirTickets_Click(sender As Object, e As EventArgs) Handles btnImprimirTickets.Click
        objEmbarques.rptEmbarqueBoletas(strCodEmbarque, "TICKET")
    End Sub

    Private Sub btnImprimirFEL_Click(sender As Object, e As EventArgs) Handles btnImprimirFEL.Click
        objEmbarques.rptEmbarqueBoletasFEL(strCodEmbarque)
    End Sub

    Private Sub btnImprimirFELTICKETS_Click(sender As Object, e As EventArgs) Handles btnImprimirFELTICKETS.Click
        objEmbarques.rptEmbarqueBoletasFEL_TICKET(strCodEmbarque)
    End Sub

    Private Sub btnImprimirSoloTickets_Click(sender As Object, e As EventArgs) Handles btnImprimirSoloTickets.Click
        objEmbarques.rptEmbarqueBoletasSinCertificar(strCodEmbarque, "TICKET")
    End Sub


#End Region


#Region " ** REPORTES DE EMBARQUES ** "

    Private Sub btnExportPedidosVendedor_Click(sender As Object, e As EventArgs) Handles btnExportPedidosVendedor.Click
        Try
            Me.btnRptPedidosVendedor.PerformClick()
            Dim strFile As String = get_path_to_export_name("ReporteVentasVendedor") 'get_path_to_export("xlsx") 'Application.StartupPath + "\EXPORTS\ReporteVentasVendedor.xlsx"
            Me.gridReportPedidosVendedor.ExportToXlsx(strFile)
            Process.Start(strFile)

        Catch ex As Exception
            MsgBox("No se pudo generar el archivo Excel. Error: " + ex.ToString)
        End Try
    End Sub

    Private Sub btnRptPedidosVendedor_Click(sender As Object, e As EventArgs) Handles btnRptPedidosVendedor.Click
        Try
            Me.gridReportPedidosVendedor.DataSource = Nothing
            Me.gridReportPedidosVendedor.DataSource = objEmbarques.tblRptPedidosVendedor(Date.Parse(Me.txtFRptInicial.DateTime), Date.Parse(Me.txtFRptFinal.DateTime))
            Me.gridReportPedidosVendedor.Refresh()

        Catch ex As Exception
            Me.gridReportPedidosVendedor.DataSource = Nothing

        End Try

    End Sub

#Region " ** RUTAS DE REPARTO ** "

    Private Sub btnCrearRutaReparto_Click(sender As Object, e As EventArgs) Handles btnCrearRutaReparto.Click
        If Me.txtDesRutaReparto.Text <> "" Then
            If objEmbarques.insertRutaReparto(GlobalEmpNit, Me.txtDesRutaReparto.Text) = True Then
                MsgBox("Ruta creada exitosamente !!")
                Call CargarGridRutasReparto()
            Else
                MsgBox("No se pudo crear la Ruta de Reparto. Error: " + GlobalDesError)
            End If
        Else
            MsgBox("Escriba el nombre de la Ruta de Reparto")
        End If
    End Sub

    Private Sub CargarGridRutasReparto()

        Me.gridRutasReparto.DataSource = Nothing
        Me.gridRutasReparto.DataSource = objEmbarques.tblRutasReparto(GlobalEmpNit)
        Me.gridRutasReparto.Refresh()

    End Sub

    Dim drwRutasReparto As DataRow
    Private Sub GridViewRutasReparto_focusedRowChanged(sender As Object, e As DevExpress.XtraGrid.Views.Base.focusedRowChangedEventArgs) Handles GridViewRutasReparto.focusedRowChanged

        drwRutasReparto = Nothing

        Try
            drwRutasReparto = Me.GridViewRutasReparto.GetfocusedDataRow

        Catch ex As Exception

        End Try

    End Sub


    Private Sub GridViewRutasReparto_DoubleClick(sender As Object, e As EventArgs) Handles GridViewRutasReparto.DoubleClick
        If Confirmacion("¿Está seguro que desea ELIMINAR esta Ruta de Reparto?", Me.ParentForm) = True Then

            If objEmbarques.deleteRutaReparto(GlobalEmpNit, CType(drwRutasReparto.Item(0), Integer)) = True Then
                Call CargarGridRutasReparto()
            Else
                MsgBox("No se pudo eliminar esta ruta. Error: " + GlobalDesError)
            End If


        End If
    End Sub



#End Region




#End Region


#Region " VERIFICACION DE INVENTARIOS "

    Private Sub btnVerifTipoPrecio_Click(sender As Object, e As EventArgs) Handles btnVerifTipoPrecio.Click
        Me.NavigationFrameComparar.SelectedPage = NavPage_TipoPrecio

        Call CargarGridTipoPrecio()

    End Sub


    Private Sub btnVerInvCargarPicking_Click(sender As Object, e As EventArgs) Handles btnVerInvCargarPicking.Click

        Me.NavigationFrameComparar.SelectedPage = NavPage_Existencia

        Me.GridControlVerInvProductos.DataSource = Nothing
        Dim embarque As String = ""

        If Me.cmbVerInvEmbarques.Text = "TODOS LOS PICKING" Then
            embarque = Me.cmbVerInvEmbarques.SelectedValue.ToString
        Else
            embarque = "'" + Me.cmbVerInvEmbarques.SelectedValue.ToString + "'"
        End If

        Me.GridControlVerInvProductos.DataSource = objEmbarques.tblEmbarqueProductos(embarque)

    End Sub

    Private Sub GridViewVerInvProductos_focusedRowChanged(sender As Object, e As DevExpress.XtraGrid.Views.Base.focusedRowChangedEventArgs) Handles GridViewVerInvProductos.focusedRowChanged
        Try
            Dim dw As DataRow
            dw = Me.GridViewVerInvProductos.GetfocusedDataRow
            Call CargarDocumentosProducto(Me.cmbVerInvEmbarques.SelectedValue.ToString, dw.Item(0).ToString)
        Catch ex As Exception
            Me.GridVerInvDocumentos.DataSource = Nothing
        End Try

    End Sub

    Private Sub GridViewVerInvProductos_DoubleClick(sender As Object, e As EventArgs) Handles GridViewVerInvProductos.DoubleClick

    End Sub

    Private Sub CargarDocumentosProducto(ByVal codembarque As String, ByVal codprod As String)
        Try

            Me.GridVerInvDocumentos.DataSource = Nothing

            Dim embarque As String = ""
            If Me.cmbVerInvEmbarques.Text = "TODOS LOS PICKING" Then
                embarque = Me.cmbVerInvEmbarques.SelectedValue.ToString
            Else
                embarque = "'" + Me.cmbVerInvEmbarques.SelectedValue.ToString + "'"
            End If
            Me.GridVerInvDocumentos.DataSource = objEmbarques.tblDocumentosProducto(embarque, codprod)


        Catch ex As Exception

        End Try
    End Sub

    Private Sub GridViewVerInvDocumentos_DoubleClick(sender As Object, e As EventArgs) Handles GridViewVerInvDocumentos.DoubleClick

        SelectedForm = "EMBARQUES"

        'lanza rutina para editar el documento
        If FlyoutDialog.Show(Me.ParentForm, New viewVentasEditar(drwdoc.Item(0).ToString, CType(drwdoc.Item(1), Double))) = DialogResult.OK Then
            Call CargarGrid()
        Else
            Call CargarGrid()
        End If

    End Sub

    Dim drwdoc As DataRow
    Private Sub GridViewVerInvDocumentos_focusedRowChanged(sender As Object, e As DevExpress.XtraGrid.Views.Base.focusedRowChangedEventArgs) Handles GridViewVerInvDocumentos.focusedRowChanged
        drwdoc = Nothing
        Try
            drwdoc = Me.GridViewVerInvDocumentos.GetfocusedDataRow
        Catch ex As Exception

        End Try
    End Sub


    'RUTINA PARA RECARGAR TODO LUEGO DE HABER EDITADO UN DOCUMENTO
    Private Sub CargarGrid()
        Me.btnVerInvCargarPicking.PerformClick()
        Me.btnCargarGridFacturas.PerformClick()
    End Sub

    Private Sub btnReporteGeneral_Click(sender As Object, e As EventArgs) Handles btnReporteGeneral.Click

        SplashScreenManager.ShowForm(Form1, GeneralWaitForm.GetType, True, True, ParentFormState.Locked)

        Dim objReportes As New ClassReports
        Dim path As String = get_path_to_export_name("ReporteVentasGeneral") 'get_path_to_export("xlsx")
        'Application.StartupPath + "\EXPORTS\ReporteVentasGeneral.xlsx"

        Try
            Me.dgvExports.DataSource = Nothing
            Me.dgvExports.DataSource = objReportes.ReporteGeneral(GlobalEmpNit, Me.txtReportesFechaInicial.DateTime, Me.txtReportesFechaFinal.DateTime)
            SplashScreenManager.CloseForm()

            Call exportToExcel(Me.dgvExports, path)
            Process.Start(path)

        Catch ex As Exception
            SplashScreenManager.CloseForm()
            MsgBox("No se pudo Exportar. Error: " + ex.ToString)
        End Try



    End Sub


    Private Sub btnReporteBajarRotacion_Click(sender As Object, e As EventArgs) Handles btnReporteBajarRotacion.Click


        Call getLoader()

        Dim objReportes As New ClassReports

        Dim path As String = get_path_to_export_name("Reporte_productos_rotacion") 'get_path_to_export("xlsx") 'Application.StartupPath + "\EXPORTS\Reporte_productos_rotacion.xlsx"


        Try
            Me.gridExportProductosBajaRotacion.DataSource = Nothing
            Me.gridExportProductosBajaRotacion.DataSource = objReportes.rpt_productos_baja_rotacion(GlobalEmpNit, Me.txtReportesFechaInicial.DateTime, Me.txtReportesFechaFinal.DateTime)

            Call closeLoader()

            Me.gridExportProductosBajaRotacion.ExportToXlsx(path)

            Process.Start(path)

        Catch ex As Exception
            Call closeLoader()

            MsgBox("No se pudo Exportar. Error: " + ex.ToString)
        End Try






    End Sub



    Private Sub cmdInventariosImprimirEXCEL_Click(sender As Object, e As EventArgs) Handles cmdInventariosImprimirEXCEL.Click

        Try
            SplashScreenManager.CloseForm()
        Catch ex As Exception

        End Try

        Me.gridExports.DataSource = Nothing

        Try
            Dim path As String = get_path_to_export_name("InventarioGeneral") 'get_path_to_export("xlsx") 'Application.StartupPath + "\EXPORTS\InventarioGeneral.xlsx" 

            Me.gridExports.DataSource = tblInventarioGeneral()
            Me.gridExports.ExportToXlsx(path) 'Application.StartupPath + "\EXPORTS\InventarioGeneral.xlsx")
            Process.Start(path) 'Application.StartupPath + "\EXPORTS\InventarioGeneral.xlsx")

        Catch ex As Exception

            MsgBox("Ha ocurrido un error y no se pudo cargar el Listado. Error: " & ex.ToString)
        End Try

    End Sub


#End Region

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

    Private Sub CargarGridTipoPrecio()

        Dim objEmb As New classEmbarques
        Me.gridVerifTipoPrecio.DataSource = Nothing

        Dim embarque As String = ""

        If Me.cmbVerInvEmbarques.Text = "TODOS LOS PICKING" Then
            embarque = Me.cmbVerInvEmbarques.SelectedValue.ToString
        Else
            embarque = "'" + Me.cmbVerInvEmbarques.SelectedValue.ToString + "'"
        End If

        Me.gridVerifTipoPrecio.DataSource = objEmb.tblTipoPrecio(embarque)

        Me.GridViewVerifTipoPrecio.Columns.Item(10).Visible = False 'tipoprecio (letra)
        Me.GridViewVerifTipoPrecio.Columns.Item(11).Visible = False 'tipo documento


    End Sub

    Private Sub GridViewVerifTipoPrecio_RowStyle(sender As Object, e As RowStyleEventArgs) Handles GridViewVerifTipoPrecio.RowStyle
        Try
            Dim tipoprecio As String = Me.GridViewVerifTipoPrecio.GetRowCellValue(e.RowHandle, "TIPOPRECIO").ToString

            If tipoprecio = "K" Then
                e.Appearance.BackColor = Color.Salmon
            End If

        Catch ex As Exception

        End Try

        'e.HighPriority = True
    End Sub

    Dim drtp As DataRow

    Private Sub GridViewVerifTipoPrecio_focusedRowChanged(sender As Object, e As DevExpress.XtraGrid.Views.Base.focusedRowChangedEventArgs) Handles GridViewVerifTipoPrecio.focusedRowChanged
        drtp = Nothing
        Try
            drtp = Me.GridViewVerifTipoPrecio.GetFocusedDataRow
        Catch ex As Exception

        End Try
    End Sub

    Private Sub GridViewVerifTipoPrecio_KeyDown(sender As Object, e As KeyEventArgs) Handles GridViewVerifTipoPrecio.KeyDown

        If e.KeyCode = Keys.Enter Then
            Try
                SelectedForm = "EMBARQUES"
                'lanza rutina para editar el documento
                If FlyoutDialog.Show(Me.ParentForm, New viewVentasEditar(drtp.Item(1).ToString, CType(drtp.Item(2), Double))) = DialogResult.OK Then
                    Call CargarGridTipoPrecio()
                Else
                    Call CargarGridTipoPrecio()
                End If
            Catch ex As Exception

            End Try
        End If


    End Sub

    Private Sub GridViewVerifTipoPrecio_DoubleClick(sender As Object, e As EventArgs) Handles GridViewVerifTipoPrecio.DoubleClick
        Try
            SelectedForm = "EMBARQUES"
            'lanza rutina para editar el documento
            If FlyoutDialog.Show(Me.ParentForm, New viewVentasEditar(drtp.Item(1).ToString, CType(drtp.Item(2), Double))) = DialogResult.OK Then
                Call CargarGridTipoPrecio()
            Else
                Call CargarGridTipoPrecio()
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub btnVerifObs_Click(sender As Object, e As EventArgs) Handles btnVerifObs.Click
        Me.NavigationFrameComparar.SelectedPage = NavPage_Obs
        Call CargarGridVerifObs()
    End Sub

    Private Sub CargarGridVerifObs()
        Dim objEmb As New classEmbarques
        Me.GridVerifObs.DataSource = Nothing

        Dim embarque As String = ""

        If Me.cmbVerInvEmbarques.Text = "TODOS LOS PICKING" Then
            embarque = Me.cmbVerInvEmbarques.SelectedValue.ToString
        Else
            embarque = "'" + Me.cmbVerInvEmbarques.SelectedValue.ToString + "'"
        End If
        Me.GridVerifObs.DataSource = objEmb.tblObs(embarque)
    End Sub

    Dim drwobs As DataRow
    Private Sub GridViewVerifObs_focusedRowChanged(sender As Object, e As DevExpress.XtraGrid.Views.Base.focusedRowChangedEventArgs) Handles GridViewVerifObs.focusedRowChanged
        drwobs = Nothing
        Try
            drwobs = Me.GridViewVerifObs.GetfocusedDataRow
        Catch ex As Exception

        End Try
    End Sub

    Private Sub GridViewVerifObs_KeyDown(sender As Object, e As KeyEventArgs) Handles GridViewVerifObs.KeyDown
        If e.KeyCode = Keys.Enter Then
            Try
                SelectedForm = "EMBARQUES"
                'lanza rutina para editar el documento
                If FlyoutDialog.Show(Me.ParentForm, New viewVentasEditar(drwobs.Item(1).ToString, CType(drwobs.Item(2), Double))) = DialogResult.OK Then
                End If
            Catch ex As Exception

            End Try
        End If
    End Sub

    Private Sub GridViewVerifObs_DoubleClick(sender As Object, e As EventArgs) Handles GridViewVerifObs.DoubleClick
        Try
            SelectedForm = "EMBARQUES"
            'lanza rutina para editar el documento
            If FlyoutDialog.Show(Me.ParentForm, New viewVentasEditar(drwobs.Item(1).ToString, CType(drwobs.Item(2), Double))) = DialogResult.OK Then
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub GridViewVerInvProductos_KeyDown(sender As Object, e As KeyEventArgs) Handles GridViewVerInvProductos.KeyDown
        If e.KeyCode = Keys.Delete Then
            MsgBox("Esta acción no se puede deshacer")
            If Confirmacion("¿Está completamente seguro que desea eliminar este producto de todos los pedidos en este Embarque?", Me.ParentForm) = True Then

                MsgBox("Próximamente, podrás usar esta opción")

            End If
        End If
    End Sub



    Dim drwEmb As DataRow
    Private Sub GridViewFacturas_focusedRowChanged(sender As Object, e As DevExpress.XtraGrid.Views.Base.focusedRowChangedEventArgs) Handles GridViewFacturas.focusedRowChanged
        drwEmb = Nothing
        Try
            drwEmb = Me.GridViewFacturas.GetfocusedDataRow
        Catch ex As Exception

        End Try
    End Sub


    Private Sub GridViewFacturas_DoubleClick(sender As Object, e As EventArgs) Handles GridViewFacturas.DoubleClick

        Exit Sub

        If getConfirmacion("¿Está seguro que desea agregar el embarque seleccionado a esta factura?") = True Then

            Dim objEmbarques As New classEmbarques
            If objEmbarques.putEmbarque(drwEmb.Item(1).ToString, Double.Parse(drwEmb.Item(2).ToString), Double.Parse(drwEmb.Item(2).ToString), Me.cmbEmbarque.SelectedValue.ToString,
                                        Me.txtFechaInicial.DateTime, Me.txtFechaFinal.DateTime) = True Then
                MsgBox("Embarque asignado exitosamente !!")
                Call CargarGridFacturas()
            Else
                MsgBox("No se pudo asignar el Embarque. Error: " + objEmbarques.DesError.ToString)
            End If

        End If
    End Sub


    Private Sub btnReporteCambios_Click(sender As Object, e As EventArgs) Handles btnReporteCambios.Click

        Call getLoader()

        Me.gridRptCambiosProducto.DataSource = Nothing
        Dim PATH As String = get_path_to_export_name("CAMBIOSPORFECHAS") 'get_path_to_export("xlsx")
        'Application.StartupPath + "/EXPORTS/CAMBIOSPORFECHAS.XLSX"


        Dim objEmbarques As New classEmbarques
        Me.gridRptCambiosProducto.DataSource = objEmbarques.tblRptCambios(Me.txtRepCambioFechaInicial.DateTime, Me.txtRepCambioFechaFinal.DateTime)
        Me.gridRptCambiosProducto.ExportToXlsx(PATH)

        Call closeLoader()

        Process.Start(PATH)
    End Sub


    Private Sub btnReporteCambiosPreview_Click(sender As Object, e As EventArgs) Handles btnReporteCambiosPreview.Click

        'alexis


    End Sub



#Region " ** TAB FACTURACION FEL ** "

    Private Sub btnFelCargarGrid_Click(sender As Object, e As EventArgs) Handles btnFelCargarGrid.Click
        Call CargarGridFel()
    End Sub


    Private Sub cmbFELFiltroLista_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbFELFiltroLista.SelectedIndexChanged
        'Call CargarGridFel()
    End Sub


    Private Sub CargarGridFel()

        Dim inicial As Date = Me.txtFelFechaInicial.DateTime
        Dim final As Date = Me.txtFelFechaFinal.DateTime

        Dim filtro As String = "T"

        If Me.cmbFELFiltroLista.Text = "TODAS" Then
        End If

        If Me.cmbFELFiltroLista.Text = "ACTIVAS" Then filtro = "O"
        If Me.cmbFELFiltroLista.Text = "ANULADAS" Then filtro = "A"

        Dim tbl As New DataTable
        tbl = objEmbarques.tblListaFacturasFEL(inicial, final, filtro)


        Dim total As Double = 0
        Dim conteo As Integer = 0
        Dim conteo_pendientes As Integer = 0

        For Each dr As DataRow In tbl.Rows
            If dr.Item(11).ToString <> "" Then
                total = total + Double.Parse(dr.Item(6))
                conteo = conteo + 1
            Else
                conteo_pendientes = conteo_pendientes + 1
            End If
        Next

        Me.lbTotalFELImporte.Text = FormatCurrency(total)
        Me.lbTotalFELPedidos.Text = conteo.ToString
        Me.lbTotalFELPendientes.Text = conteo_pendientes.ToString


        Me.GridFacturasFel.DataSource = Nothing
        Me.GridFacturasFel.DataSource = tbl

    End Sub

    Dim drwFEL As DataRow
    Private Sub GridViewFacturasFel_focusedRowChanged(sender As Object, e As DevExpress.XtraGrid.Views.Base.focusedRowChangedEventArgs) Handles GridViewFacturasFel.focusedRowChanged
        drwFEL = Nothing
        SelectedFELUudi = ""
        selectedNiclie = ""
        selectedNomclie = ""
        selectedDirclie = ""
        selectedEmbarque = ""
        selectedST = ""
        SelectedImporte = 0

        Try

            drwFEL = Me.GridViewFacturasFel.GetfocusedDataRow

            SelectedCoddoc = drwFEL.Item(1).ToString
            SelectedCorrelativo = Double.Parse(drwFEL.Item(2))
            SelectedFELUudi = drwFEL.Item(11).ToString

            selectedNiclie = drwFEL.Item(3).ToString
            selectedNomclie = drwFEL.Item(4).ToString
            selectedDirclie = drwFEL.Item(5).ToString
            selectedEmbarque = drwFEL.Item(9).ToString
            selectedNomVendedor = drwFEL.Item(8).ToString
            selectedST = drwFEL.Item(10).ToString
            selectedDocImporte = CType(drwFEL.Item(6), Double)

            SelectedImporte = Double.Parse(drwFEL.Item(6))

        Catch ex As Exception

        End Try
    End Sub

    Dim selectedNiclie As String = ""
    Dim selectedNomclie As String = ""
    Dim selectedDirclie As String = ""
    Dim selectedEmbarque As String = ""
    Dim selectedNomVendedor As String = ""
    Dim selectedST As String = ""
    Dim selectedDocImporte As Double = 0

    Private Sub GridViewFacturasFel_DoubleClick(sender As Object, e As EventArgs) Handles GridViewFacturasFel.DoubleClick
        Me.RadialMenuFEL.ShowPopup(MousePosition)
    End Sub

    Private Sub GridViewFacturasFel_KeyDown(sender As Object, e As KeyEventArgs) Handles GridViewFacturasFel.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.RadialMenuFEL.ShowPopup(MousePosition)
        End If
    End Sub

    Private Sub BarManager1_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarManager1.ItemClick



        Dim objFel As New classFEL
        Dim fel As New classFEL

        Dim f As String = DateTime.Now.ToShortDateString()
        Dim fvence As String = DateTime.Now.AddDays(30).ToShortDateString

        Dim tag As String = ""
        Dim felnormal As Boolean = Me.switchFELNormal.IsOn

        Dim direccionfactura As String = ""

        If felnormal = True Then
            direccionfactura = selectedDirclie
        Else
            direccionfactura = "CIUDAD"
        End If

        Try
            tag = e.Item.Tag.ToString
        Catch ex As Exception

        End Try



        Select Case tag
            Case "CERTIFICAR_CAMBIARIA"

                If selectedNiclie.ToUpper = "CF" Then
                    If selectedDocImporte >= 2500 Then
                        MsgBox("No se puede Certificar una factura mayor a 2,499.99 usando el nit CF - Consumidor Final")
                        Exit Sub
                    End If
                End If


                If selectedST = "A" Then
                    MsgBox("No se puede certificar una factura Anulada, vaya a Documentos y des-anúlela para continuar")
                    Exit Sub
                End If

                If SelectedFELUudi <> "" Then
                    MsgBox("Este documento ya fué certificado y no puede certificarse de nuevo")
                    Exit Sub
                End If


                'al ser cambiaria, se sobreentiende que llegará al cliente, por lo tanto, no se dejará que se certifique a costo
                If Me.switchFELNormal.IsOn = False Then
                    MsgBox("Este tipo de certificación es solo para facturas FEL normales, cambie el switch o verifique")
                    Exit Sub
                End If


                If getConfirmacion("¿Está seguro que desea Certificar como CAMBIARIA esta factura?") = True Then

                    If getConfirmacion("¿Está seguro que desea Certificar esta factura CAMBIARIA?") = True Then



                        If fel.facturaIVA_Cambiaria(f, SelectedCoddoc, SelectedCorrelativo, selectedNiclie, selectedNomclie, "", direccionfactura, "GUATEMALA", "GUATEMALA", fvence, 1, "",
                                                    selectedEmbarque, selectedNomVendedor, felnormal) = True Then

                            'actualiza los datos FEL del documento
                            GlobalSelectedFEL_UUDI = Strings.Replace(GlobalSelectedFEL_UUDI, " uuid:", "")
                            GlobalSelectedFEL_SERIE = Strings.Replace(GlobalSelectedFEL_SERIE, " serie:", "")
                            GlobalSelectedFEL_NUMERO = Strings.Replace(GlobalSelectedFEL_NUMERO, " numero:", "")

                            GlobalSelectedFEL_FECHA = Strings.Replace(GlobalSelectedFEL_FECHA, Chr(34), "") 'reemplaza las comillas dobles
                            GlobalSelectedFEL_FECHA = Strings.Replace(GlobalSelectedFEL_FECHA, "fecha:", "")

                            'actualiza el documento interno con los datos de FEL
                            Dim TIPOFEL As String = ""
                            If Me.switchFELNormal.IsOn = True Then
                                'si está habilitado la FEL es normal
                                TIPOFEL = "FELNORMAL"
                            Else
                                'si no, es una fel certificada sobre costo
                                TIPOFEL = "FELCOSTO"
                            End If
                            If fel.updateDocumentoFEL(GlobalEmpNit, SelectedCoddoc, SelectedCorrelativo, GlobalSelectedFEL_UUDI, GlobalSelectedFEL_SERIE, GlobalSelectedFEL_NUMERO, GlobalSelectedFEL_FECHA, selectedNiclie, TIPOFEL) = True Then
                                Call Form1.Mensaje("Serie FEL asignada a la factura del sistema")
                            Else
                                Call Form1.Mensaje("No se logró actualizar el correlativo en el documento local")
                            End If

                            'convierte el documento a un documento a crédito (cambiaria)
                            Dim objcxc As New ClassCxc()
                            objcxc.setCoddocCredito(SelectedCoddoc, SelectedCorrelativo, SelectedImporte, 0)

                            'abre la página con la factura
                            If Me.switchMostrarNavegador.IsOn = True Then
                                Process.Start(GlobalInfileUrl + GlobalSelectedFEL_UUDI)
                            End If

                            Call CargarGridFel()
                        Else
                            MsgBox("Error al certificar: " + GlobalDesError)

                        End If

                    End If


                End If

            Case "CERTIFICAR"

                If selectedNiclie.ToUpper = "CF" Then
                    If selectedDocImporte >= 2500 Then
                        MsgBox("No se puede Certificar una factura mayor a 2,499.99 usando el nit CF - Consumidor Final")
                        Exit Sub
                    End If
                End If


                If selectedST = "A" Then
                    MsgBox("No se puede certificar una factura Anulada, vaya a Documentos y des-anúlela para continuar")
                    Exit Sub
                End If

                If SelectedFELUudi <> "" Then
                    MsgBox("Este documento ya fué certificado y no puede certificarse de nuevo")
                    Exit Sub
                End If

                If getConfirmacion("¿Está seguro que desea Certificar esta factura?") = True Then



                    If fel.facturaIVA_Normal(f, SelectedCoddoc, SelectedCorrelativo, selectedNiclie, selectedNomclie, "", direccionfactura, "GUATEMALA", "GUATEMALA", "", selectedEmbarque, selectedNomVendedor, felnormal) = True Then

                        'actualiza los datos FEL del documento
                        GlobalSelectedFEL_UUDI = Strings.Replace(GlobalSelectedFEL_UUDI, " uuid:", "")
                        GlobalSelectedFEL_SERIE = Strings.Replace(GlobalSelectedFEL_SERIE, " serie:", "")
                        GlobalSelectedFEL_NUMERO = Strings.Replace(GlobalSelectedFEL_NUMERO, " numero:", "")

                        GlobalSelectedFEL_FECHA = Strings.Replace(GlobalSelectedFEL_FECHA, Chr(34), "") 'reemplaza las comillas dobles
                        GlobalSelectedFEL_FECHA = Strings.Replace(GlobalSelectedFEL_FECHA, "fecha:", "")

                        'actualiza el documento interno con los datos de FEL
                        Dim TIPOFEL As String = ""
                        If Me.switchFELNormal.IsOn = True Then
                            'si está habilitado la FEL es normal
                            TIPOFEL = "FELNORMAL"
                        Else
                            'si no, es una fel certificada sobre costo
                            TIPOFEL = "FELCOSTO"
                        End If
                        If fel.updateDocumentoFEL(GlobalEmpNit, SelectedCoddoc, SelectedCorrelativo, GlobalSelectedFEL_UUDI, GlobalSelectedFEL_SERIE, GlobalSelectedFEL_NUMERO, GlobalSelectedFEL_FECHA, selectedNiclie, TIPOFEL) = True Then
                            Call Form1.Mensaje("Serie FEL asignada a la factura del sistema")
                        Else
                            Call Form1.Mensaje("No se logró actualizar el correlativo en el documento local")
                        End If



                        'abre la página con la factura
                        If Me.switchMostrarNavegador.IsOn = True Then
                            Process.Start(GlobalInfileUrl + GlobalSelectedFEL_UUDI)
                        End If

                        Call CargarGridFel()
                    Else
                        MsgBox("Error al certificar: " + GlobalDesError)

                    End If

                End If

            Case "ANULAR"
                If selectedST = "A" Then
                    MsgBox("Este documento ya fué anulado, por lo tanto ya no puede ser modificado ni anulado")
                    Exit Sub
                End If
                If SelectedFELUudi <> "" Then
                    MsgBox("Está a punto de anular una Factura Electrónica Normal",, "AVISO")

                    If Confirmacion("¿Está seguro que desea Anular un Documento Electrónico?", Me.ParentForm) = True Then
                        If FlyoutDialog.Show(Me.ParentForm, New ViewClave(Form1.txtConfigClaveVerificaExistencia.Text)) = DialogResult.OK Then

                            Form1.Mensaje("Solicitando anulación del documento con el certificador...")

                            If objFel.AnularFacturaFEL(SelectedCoddoc, SelectedCorrelativo) = True Then

                                MsgBox("Anulacion realizada exitosamente")

                                'abre la página con la factura
                                Process.Start(GlobalInfileUrl + GlobalSelectedFEL_UUDI)


                                '******* ANULACION INTERNA DEL DOCUMENTO ****************
                                Call AbrirConexionSql()

                                Dim cmd As New SqlCommand("UPDATE DOCUMENTOS SET STATUS='A' WHERE EMPNIT='" & GlobalEmpNit & "' AND CODDOC='" & SelectedCoddoc & "' AND CORRELATIVO=" & SelectedCorrelativo.ToString, cn)
                                cmd.ExecuteNonQuery()
                                cmd.Dispose()
                                cn.Close()

                                Dim ClassDoc As New ClassDocumentos
                                If ClassDoc.DevolverInvFac(GlobalEmpNit, SelectedCoddoc, SelectedCorrelativo, 0, 0) = False Then
                                    MsgBox(GlobalDesError)
                                End If

                                Call CargarGridFel()

                                '****************************************************
                            Else
                                'anulacion interna nada mas
                                MsgBox("Lo siento, no se puede Anular este documento, verifique su conexion a internet e inténtelo de nuevo")

                                If getConfirmacion("¿No se pudo anular el documento FEL, quiere anularlo en el sistema solamente?") = True Then
                                    '******* ANULACION INTERNA DEL DOCUMENTO ****************
                                    Call AbrirConexionSql()


                                    Dim cmd2 As New SqlCommand("UPDATE DOCUMENTOS SET STATUS='A' WHERE EMPNIT='" & GlobalEmpNit & "' AND CODDOC='" & SelectedCoddoc & "' AND CORRELATIVO=" & SelectedCorrelativo.ToString, cn)
                                    cmd2.ExecuteNonQuery()
                                    cmd2.Dispose()
                                    cn.Close()

                                    Dim ClassDoc2 As New ClassDocumentos

                                    If ClassDoc2.DevolverInvFac(GlobalEmpNit, SelectedCoddoc, SelectedCorrelativo, 0, 0) = False Then
                                        MsgBox(GlobalDesError)
                                    End If

                                    Call CargarGridFel()

                                    '****************************************************
                                End If

                            End If

                        End If

                    End If
                Else
                    MsgBox("No puede solicitar la anulación FEL de un documento que no ha sido certificado, primero certifíquelo para solicitar una anulación por este medio")
                End If

            Case "VER"
                'abre la página con la factura
                Process.Start(GlobalInfileUrl + SelectedFELUudi)

            Case "EXPORTAR_PDF"

                objEmbarques.rpt_TICKET_FEL(SelectedCoddoc, SelectedCorrelativo)


        End Select
    End Sub


    Private Sub btnReportesSubirDatos_Click(sender As Object, e As EventArgs) Handles btnReportesSubirDatos.Click
        If Confirmacion("¿Está seguro que desea Subir los datos a Gerencia?", Me.ParentForm) = True Then
            Dim objS As New express_sync.classSqlSvrSync(strSqlConectionString, strHostConectionString, Token)

            getLoader()

            If objS.delete_ventasnetas(GlobalEmpNit, Me.txtFRptInicial.DateTime.Year, Me.txtFRptInicial.DateTime.Month) = True Then
                If objS.fcnSendVentas(Me.txtFRptInicial.DateTime.Year, Me.txtFRptInicial.DateTime.Month, GlobalEmpNit) = True Then
                    Form1.Mensaje("Datos subidos exitosamente!!")
                Else
                    Call Form1.Mensaje("Error al sincronizar ventas" & objS.DesError.ToString)
                End If

            End If


            closeLoader()


        End If


    End Sub

    Private Sub btnImprimirPickingDevoluciones_Click(sender As Object, e As EventArgs) Handles btnImprimirPickingDevoluciones.Click
        objEmbarques.rptEmbarqueProductosDevoluciones(strCodEmbarque)
    End Sub



    Private Sub btnFELAutocertificar_Click(sender As Object, e As EventArgs) Handles btnFELAutocertificar.Click

        If FlyoutDialog.Show(Me.ParentForm, New ViewClave(Form1.txtConfigClaveVerificaExistencia.Text)) = DialogResult.OK Then
            If Confirmacion("¿Está seguro que desea AUTO-CERTIFICAR los documentos en la lista?", Me.ParentForm) = True Then

                If Me.txtFELCantidadFactGeneral.Text <> "" Then
                Else
                    Me.txtFELCantidadFactGeneral.Text = "0"
                End If

                'INDICA EL NÚMERO DE FACTURAS A CERTIFICAR
                Dim varTotalFacturasCertificar As Integer = Integer.Parse(Me.txtFELCantidadFactGeneral.Text)
                varTotalFacturasCertificar = varTotalFacturasCertificar + 1 'se le suma 1 por el orden en el que está el contador

                Dim conteo As Integer = 0



                Call getLoader()

                'Dim objFel As New classFEL
                Dim fel As New classFEL

                Dim f As String = DateTime.Now.ToShortDateString()
                Dim felnormal As Boolean = Me.switchFELNormal.IsOn


                Using cn As New SqlConnection(strSqlConectionString)
                    Try
                        If cn.State <> ConnectionState.Open Then
                            cn.Open()
                        End If

                        Dim sql As String = "
                SELECT DOCUMENTOS.FECHA, 
			            DOCUMENTOS.CODDOC, 
                        DOCUMENTOS.CORRELATIVO, 
			            ISNULL(CLIENTES.NIT, 'CF') AS NIT, 
			            ISNULL(CLIENTES.NOMBRECLIENTE,ISNULL(CLIENTES.NEGOCIO,'CONSUMIDOR FINAL')) AS CLIENTE,  
			            CONCAT(CLIENTES.DIRCLIENTE, ',',MUNICIPIOS.DESMUNICIPIO) AS DIRECCION, 
			            DOCUMENTOS.TOTALPRECIO AS IMPORTE, 
			            DOCUMENTOS.CODVEN, 
			            EMPLEADOS.NOMEMPLEADO AS VENDEDOR, DOCUMENTOS.CODEMBARQUE AS EMBARQUE, 
                         DOCUMENTOS.STATUS AS ST, DOCUMENTOS.FEL_UUDI, DOCUMENTOS.FEL_FECHA, DOCUMENTOS.FEL_SERIE, DOCUMENTOS.FEL_NUMERO
                    FROM DOCUMENTOS LEFT OUTER JOIN
                         TIPODOCUMENTOS ON DOCUMENTOS.CODDOC = TIPODOCUMENTOS.CODDOC AND DOCUMENTOS.EMPNIT = TIPODOCUMENTOS.EMPNIT LEFT OUTER JOIN
                         CLIENTES ON DOCUMENTOS.EMPNIT = CLIENTES.EMPNIT AND DOCUMENTOS.CODCLIENTE = CLIENTES.CODCLIENTE LEFT OUTER JOIN
                         MUNICIPIOS ON CLIENTES.CODMUNICIPIO = MUNICIPIOS.CODMUNICIPIO LEFT OUTER JOIN
                         EMPLEADOS ON DOCUMENTOS.EMPNIT = EMPLEADOS.EMPNIT AND DOCUMENTOS.CODVEN = EMPLEADOS.CODEMPLEADO
                    WHERE (DOCUMENTOS.EMPNIT = @E) 
                        AND (DOCUMENTOS.FECHA BETWEEN @FI AND @FF) 
                        AND (TIPODOCUMENTOS.TIPODOC = 'FAC')
                        AND (DOCUMENTOS.FEL_UUDI IS NULL) 
                        AND (DOCUMENTOS.STATUS)<>'A'"

                        Dim cmd As New SqlCommand(sql, cn)
                        cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                        cmd.Parameters.AddWithValue("@FI", Me.txtFelFechaInicial.DateTime)
                        cmd.Parameters.AddWithValue("@FF", Me.txtFelFechaFinal.DateTime)

                        Dim dr As SqlDataReader = cmd.ExecuteReader
                        Do While dr.Read

                            'va contando e intentando certificar hasta llegar al monto indicado
                            conteo = conteo + 1
                            If (varTotalFacturasCertificar - 1) = 0 Then
                            Else
                                If conteo = varTotalFacturasCertificar Then
                                    If varTotalFacturasCertificar = 1 Then
                                    Else
                                        GoTo FINALIZAR
                                    End If

                                End If
                            End If

                            'MIENTRAS VAYA LEYENDO
                            'ASIGNA LOS VALORES A LAS VARIABLES
                            SelectedFELUudi = ""
                            selectedNiclie = ""
                            selectedNomclie = ""
                            selectedDirclie = ""
                            selectedEmbarque = ""
                            selectedST = ""
                            SelectedImporte = 0

                            SelectedCoddoc = dr(1).ToString
                            SelectedCorrelativo = Double.Parse(dr(2))
                            SelectedFELUudi = dr(11).ToString
                            selectedNiclie = dr(3).ToString
                            selectedNomclie = dr(4).ToString
                            selectedDirclie = "CIUDAD" 'dr(5).ToString
                            selectedEmbarque = dr(9).ToString
                            selectedNomVendedor = dr(8).ToString
                            selectedST = dr(10).ToString
                            SelectedImporte = Double.Parse(dr(6))

                            If selectedNiclie.ToUpper = "CF" Then
                                If SelectedImporte >= 2500 Then
                                    Form1.Mensaje("Error al certificar: " + SelectedCoddoc + " " + SelectedCorrelativo.ToString + ". No se puede Certificar una factura mayor a 2,499.99 usando el nit CF - Consumidor Final")
                                Else
                                    '----------------- FACTURA ---------------------------
                                    'LUEGO INTENTA LA CERTIFICACIÓN
                                    If fel.facturaIVA_Normal(f, SelectedCoddoc, SelectedCorrelativo, selectedNiclie, selectedNomclie, "", selectedDirclie, "GUATEMALA", "GUATEMALA", "", selectedEmbarque, selectedNomVendedor, felnormal) = True Then
                                        'actualiza los datos FEL del documento
                                        GlobalSelectedFEL_UUDI = Strings.Replace(GlobalSelectedFEL_UUDI, " uuid:", "")
                                        GlobalSelectedFEL_SERIE = Strings.Replace(GlobalSelectedFEL_SERIE, " serie:", "")
                                        GlobalSelectedFEL_NUMERO = Strings.Replace(GlobalSelectedFEL_NUMERO, " numero:", "")
                                        GlobalSelectedFEL_FECHA = Strings.Replace(GlobalSelectedFEL_FECHA, Chr(34), "") 'reemplaza las comillas dobles
                                        GlobalSelectedFEL_FECHA = Strings.Replace(GlobalSelectedFEL_FECHA, "fecha:", "")
                                        'actualiza el documento interno con los datos de FEL
                                        Dim TIPOFEL As String = ""
                                        If Me.switchFELNormal.IsOn = True Then
                                            'si está habilitado la FEL es normal
                                            TIPOFEL = "FELNORMAL"
                                        Else
                                            'si no, es una fel certificada sobre costo
                                            TIPOFEL = "FELCOSTO"
                                        End If
                                        If fel.updateDocumentoFEL(GlobalEmpNit, SelectedCoddoc, SelectedCorrelativo, GlobalSelectedFEL_UUDI, GlobalSelectedFEL_SERIE, GlobalSelectedFEL_NUMERO, GlobalSelectedFEL_FECHA, selectedNiclie, TIPOFEL) = True Then
                                            Call Form1.Mensaje("Serie FEL asignada a la factura del sistema No. : " + SelectedCoddoc + " " + SelectedCorrelativo.ToString)
                                        Else
                                            Call Form1.Mensaje("No se logró actualizar el correlativo en el documento local No. : " + SelectedCoddoc + " " + SelectedCorrelativo.ToString)
                                        End If
                                    Else
                                        Form1.Mensaje("Error al certificar: " + SelectedCoddoc + " " + SelectedCorrelativo.ToString)
                                    End If
                                    '----------------- FACTURA ---------------------------
                                End If
                            Else
                                '----------------- FACTURA ---------------------------
                                'LUEGO INTENTA LA CERTIFICACIÓN
                                If fel.facturaIVA_Normal(f, SelectedCoddoc, SelectedCorrelativo, selectedNiclie, selectedNomclie, "", selectedDirclie, "GUATEMALA", "GUATEMALA", "", selectedEmbarque, selectedNomVendedor, felnormal) = True Then
                                    'actualiza los datos FEL del documento
                                    GlobalSelectedFEL_UUDI = Strings.Replace(GlobalSelectedFEL_UUDI, " uuid:", "")
                                    GlobalSelectedFEL_SERIE = Strings.Replace(GlobalSelectedFEL_SERIE, " serie:", "")
                                    GlobalSelectedFEL_NUMERO = Strings.Replace(GlobalSelectedFEL_NUMERO, " numero:", "")
                                    GlobalSelectedFEL_FECHA = Strings.Replace(GlobalSelectedFEL_FECHA, Chr(34), "") 'reemplaza las comillas dobles
                                    GlobalSelectedFEL_FECHA = Strings.Replace(GlobalSelectedFEL_FECHA, "fecha:", "")
                                    'actualiza el documento interno con los datos de FEL
                                    Dim TIPOFEL As String = ""
                                    If Me.switchFELNormal.IsOn = True Then
                                        'si está habilitado la FEL es normal
                                        TIPOFEL = "FELNORMAL"
                                    Else
                                        'si no, es una fel certificada sobre costo
                                        TIPOFEL = "FELCOSTO"
                                    End If
                                    If fel.updateDocumentoFEL(GlobalEmpNit, SelectedCoddoc, SelectedCorrelativo, GlobalSelectedFEL_UUDI, GlobalSelectedFEL_SERIE, GlobalSelectedFEL_NUMERO, GlobalSelectedFEL_FECHA, selectedNiclie, TIPOFEL) = True Then
                                        Call Form1.Mensaje("Serie FEL asignada a la factura del sistema No. : " + SelectedCoddoc + " " + SelectedCorrelativo.ToString)
                                    Else
                                        Call Form1.Mensaje("No se logró actualizar el correlativo en el documento local No. : " + SelectedCoddoc + " " + SelectedCorrelativo.ToString)
                                    End If
                                Else
                                    Form1.Mensaje("Error al certificar: " + SelectedCoddoc + " " + SelectedCorrelativo.ToString)
                                End If
                                '----------------- FACTURA ---------------------------
                            End If

                        Loop



                    Catch ex As Exception
                        MsgBox(ex.ToString)
                    End Try
                End Using


FINALIZAR:


                Call closeLoader()

                Call CargarGridFel()
            End If
        Else
            MsgBox("Incorrecto..")
        End If







    End Sub


    Private Sub btnFELAutocertifVendedor_Click(sender As Object, e As EventArgs) Handles btnFELAutocertifVendedor.Click

        If FlyoutDialog.Show(Me.ParentForm, New ViewClave(Form1.txtConfigClaveVerificaExistencia.Text)) = DialogResult.OK Then
            If Confirmacion("¿Está seguro que desea AUTO-CERTIFICAR los documentos del vendedor?", Me.ParentForm) = True Then

                If Me.txtFELCantidadVendedor.Text <> "" Then
                Else
                    Me.txtFELCantidadVendedor.Text = "0"
                End If

                If Me.cmbFELVendedor.SelectedIndex >= 0 Then
                Else
                    MsgBox("Seleccione un vendedor")
                    Exit Sub
                End If



                'INDICA EL NÚMERO DE FACTURAS A CERTIFICAR
                Dim varTotalFacturasCertificar As Integer = Integer.Parse(Me.txtFELCantidadVendedor.Text)
                varTotalFacturasCertificar = varTotalFacturasCertificar + 1 'se le suma 1 por el orden en el que está el contador

                Dim conteo As Integer = 0
                Dim codven As Integer = Integer.Parse(Me.cmbFELVendedor.SelectedValue)



                Call getLoader()

                'Dim objFel As New classFEL
                Dim fel As New classFEL

                Dim f As String = DateTime.Now.ToShortDateString()
                Dim felnormal As Boolean = Me.switchFELNormal.IsOn


                Using cn As New SqlConnection(strSqlConectionString)
                    Try
                        If cn.State <> ConnectionState.Open Then
                            cn.Open()
                        End If

                        Dim sql As String = "
                SELECT DOCUMENTOS.FECHA, 
			            DOCUMENTOS.CODDOC, 
                        DOCUMENTOS.CORRELATIVO, 
			            ISNULL(CLIENTES.NIT, 'CF') AS NIT, 
			            ISNULL(CLIENTES.NOMBRECLIENTE,ISNULL(CLIENTES.NEGOCIO,'CONSUMIDOR FINAL')) AS CLIENTE,  
			            CONCAT(CLIENTES.DIRCLIENTE, ',',MUNICIPIOS.DESMUNICIPIO) AS DIRECCION, 
			            DOCUMENTOS.TOTALPRECIO AS IMPORTE, 
			            DOCUMENTOS.CODVEN, 
			            EMPLEADOS.NOMEMPLEADO AS VENDEDOR, DOCUMENTOS.CODEMBARQUE AS EMBARQUE, 
                         DOCUMENTOS.STATUS AS ST, DOCUMENTOS.FEL_UUDI, DOCUMENTOS.FEL_FECHA, DOCUMENTOS.FEL_SERIE, DOCUMENTOS.FEL_NUMERO
                    FROM DOCUMENTOS LEFT OUTER JOIN
                         TIPODOCUMENTOS ON DOCUMENTOS.CODDOC = TIPODOCUMENTOS.CODDOC AND DOCUMENTOS.EMPNIT = TIPODOCUMENTOS.EMPNIT LEFT OUTER JOIN
                         CLIENTES ON DOCUMENTOS.EMPNIT = CLIENTES.EMPNIT AND DOCUMENTOS.CODCLIENTE = CLIENTES.CODCLIENTE LEFT OUTER JOIN
                         MUNICIPIOS ON CLIENTES.CODMUNICIPIO = MUNICIPIOS.CODMUNICIPIO LEFT OUTER JOIN
                         EMPLEADOS ON DOCUMENTOS.EMPNIT = EMPLEADOS.EMPNIT AND DOCUMENTOS.CODVEN = EMPLEADOS.CODEMPLEADO
                    WHERE (DOCUMENTOS.EMPNIT = @E) 
                        AND (DOCUMENTOS.CODVEN=@C)
                        AND (DOCUMENTOS.FECHA BETWEEN @FI AND @FF) 
                        AND (TIPODOCUMENTOS.TIPODOC = 'FAC')
                        AND (DOCUMENTOS.FEL_UUDI IS NULL) 
                        AND (DOCUMENTOS.STATUS)<>'A'"

                        Dim cmd As New SqlCommand(sql, cn)
                        cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                        cmd.Parameters.AddWithValue("@C", codven)
                        cmd.Parameters.AddWithValue("@FI", Me.txtFelFechaInicial.DateTime)
                        cmd.Parameters.AddWithValue("@FF", Me.txtFelFechaFinal.DateTime)


                        Dim dr As SqlDataReader = cmd.ExecuteReader
                        Do While dr.Read

                            'va contando e intentando certificar hasta llegar al monto indicado
                            conteo = conteo + 1
                            If (varTotalFacturasCertificar - 1) = 0 Then
                            Else
                                If conteo = varTotalFacturasCertificar Then
                                    If varTotalFacturasCertificar = 1 Then
                                    Else
                                        GoTo FINALIZAR
                                    End If

                                End If
                            End If


                            'MIENTRAS VAYA LEYENDO
                            'ASIGNA LOS VALORES A LAS VARIABLES
                            SelectedFELUudi = ""
                            selectedNiclie = ""
                            selectedNomclie = ""
                            selectedDirclie = ""
                            selectedEmbarque = ""
                            selectedST = ""
                            SelectedImporte = 0

                            SelectedCoddoc = dr(1).ToString
                            SelectedCorrelativo = Double.Parse(dr(2))
                            SelectedFELUudi = dr(11).ToString
                            selectedNiclie = dr(3).ToString
                            selectedNomclie = dr(4).ToString
                            selectedDirclie = "CIUDAD" 'dr(5).ToString
                            selectedEmbarque = dr(9).ToString
                            selectedNomVendedor = dr(8).ToString
                            selectedST = dr(10).ToString
                            SelectedImporte = Double.Parse(dr(6))

                            If selectedNiclie.ToUpper = "CF" Then
                                If SelectedImporte >= 2500 Then
                                    Form1.Mensaje("Error al certificar: " + SelectedCoddoc + " " + SelectedCorrelativo.ToString + ". No se puede Certificar una factura mayor a 2,499.99 usando el nit CF - Consumidor Final")
                                Else
                                    '----------------- FACTURA ---------------------------
                                    'LUEGO INTENTA LA CERTIFICACIÓN
                                    If fel.facturaIVA_Normal(f, SelectedCoddoc, SelectedCorrelativo, selectedNiclie, selectedNomclie, "", selectedDirclie, "GUATEMALA", "GUATEMALA", "", selectedEmbarque, selectedNomVendedor, felnormal) = True Then
                                        'actualiza los datos FEL del documento
                                        GlobalSelectedFEL_UUDI = Strings.Replace(GlobalSelectedFEL_UUDI, " uuid:", "")
                                        GlobalSelectedFEL_SERIE = Strings.Replace(GlobalSelectedFEL_SERIE, " serie:", "")
                                        GlobalSelectedFEL_NUMERO = Strings.Replace(GlobalSelectedFEL_NUMERO, " numero:", "")
                                        GlobalSelectedFEL_FECHA = Strings.Replace(GlobalSelectedFEL_FECHA, Chr(34), "") 'reemplaza las comillas dobles
                                        GlobalSelectedFEL_FECHA = Strings.Replace(GlobalSelectedFEL_FECHA, "fecha:", "")
                                        'actualiza el documento interno con los datos de FEL
                                        Dim TIPOFEL As String = ""
                                        If Me.switchFELNormal.IsOn = True Then
                                            'si está habilitado la FEL es normal
                                            TIPOFEL = "FELNORMAL"
                                        Else
                                            'si no, es una fel certificada sobre costo
                                            TIPOFEL = "FELCOSTO"
                                        End If
                                        If fel.updateDocumentoFEL(GlobalEmpNit, SelectedCoddoc, SelectedCorrelativo, GlobalSelectedFEL_UUDI, GlobalSelectedFEL_SERIE, GlobalSelectedFEL_NUMERO, GlobalSelectedFEL_FECHA, selectedNiclie, TIPOFEL) = True Then
                                            Call Form1.Mensaje("Serie FEL asignada a la factura del sistema No. : " + SelectedCoddoc + " " + SelectedCorrelativo.ToString)
                                        Else
                                            Call Form1.Mensaje("No se logró actualizar el correlativo en el documento local No. : " + SelectedCoddoc + " " + SelectedCorrelativo.ToString)
                                        End If
                                    Else
                                        Form1.Mensaje("Error al certificar: " + SelectedCoddoc + " " + SelectedCorrelativo.ToString)
                                    End If
                                    '----------------- FACTURA ---------------------------
                                End If
                            Else
                                '----------------- FACTURA ---------------------------
                                'LUEGO INTENTA LA CERTIFICACIÓN
                                If fel.facturaIVA_Normal(f, SelectedCoddoc, SelectedCorrelativo, selectedNiclie, selectedNomclie, "", selectedDirclie, "GUATEMALA", "GUATEMALA", "", selectedEmbarque, selectedNomVendedor, felnormal) = True Then
                                    'actualiza los datos FEL del documento
                                    GlobalSelectedFEL_UUDI = Strings.Replace(GlobalSelectedFEL_UUDI, " uuid:", "")
                                    GlobalSelectedFEL_SERIE = Strings.Replace(GlobalSelectedFEL_SERIE, " serie:", "")
                                    GlobalSelectedFEL_NUMERO = Strings.Replace(GlobalSelectedFEL_NUMERO, " numero:", "")
                                    GlobalSelectedFEL_FECHA = Strings.Replace(GlobalSelectedFEL_FECHA, Chr(34), "") 'reemplaza las comillas dobles
                                    GlobalSelectedFEL_FECHA = Strings.Replace(GlobalSelectedFEL_FECHA, "fecha:", "")
                                    'actualiza el documento interno con los datos de FEL
                                    Dim TIPOFEL As String = ""
                                    If Me.switchFELNormal.IsOn = True Then
                                        'si está habilitado la FEL es normal
                                        TIPOFEL = "FELNORMAL"
                                    Else
                                        'si no, es una fel certificada sobre costo
                                        TIPOFEL = "FELCOSTO"
                                    End If
                                    If fel.updateDocumentoFEL(GlobalEmpNit, SelectedCoddoc, SelectedCorrelativo, GlobalSelectedFEL_UUDI, GlobalSelectedFEL_SERIE, GlobalSelectedFEL_NUMERO, GlobalSelectedFEL_FECHA, selectedNiclie, TIPOFEL) = True Then
                                        Call Form1.Mensaje("Serie FEL asignada a la factura del sistema No. : " + SelectedCoddoc + " " + SelectedCorrelativo.ToString)
                                    Else
                                        Call Form1.Mensaje("No se logró actualizar el correlativo en el documento local No. : " + SelectedCoddoc + " " + SelectedCorrelativo.ToString)
                                    End If
                                Else
                                    Form1.Mensaje("Error al certificar: " + SelectedCoddoc + " " + SelectedCorrelativo.ToString)
                                End If
                                '----------------- FACTURA ---------------------------
                            End If

                        Loop



                    Catch ex As Exception
                        MsgBox(ex.ToString)
                    End Try
                End Using


FINALIZAR:


                Call closeLoader()

                Call CargarGridFel()
            End If
        Else
            MsgBox("Incorrecto..")
        End If




    End Sub









#End Region


    Private Sub btnImprimirErrores_Click(sender As Object, e As EventArgs) Handles btnImprimirErrores.Click

        MsgBox("Se iniciará un proceso para encontrar pedidos con Error, anótelos y luego podrá verificarlos por su cuenta en la lista de documentos")

        Dim strMsn As String = "Errores detectados: " + vbCrLf
        If Confirmacion("¿Está seguro que desea iniciar el proceso de verificación de errores?", Me.ParentForm) = True Then

            Call getLoader()


            strMsn = strMsn + " " + objEmbarques.getErroresEmbarque(strCodEmbarque)

            Call closeLoader()

            MsgBox(strMsn)
        End If

    End Sub

    Private Sub btnPedidosOnline_Click(sender As Object, e As EventArgs) Handles btnPedidosOnline.Click
        Call NAVEGAR("ONLINE_PREVENTAS")
    End Sub

    Private Sub btnReporteGeneralProveedor_Click(sender As Object, e As EventArgs) Handles btnReporteGeneralProveedor.Click

        'SplashScreenManager.ShowForm(Form1, GeneralWaitForm.GetType, True, True, ParentFormState.Locked)


        Dim objReportes As New ClassReports
        ' Dim path As String = get_path_to_export("xlsx") 'Application.StartupPath + "\EXPORTS\ReporteVentasGeneralProveedor" + Me.cmbReporteProveedor.Text + ".xlsx"
        Dim path As String = get_path_to_export_name("ReporteVentasGeneralProveedor" + Me.cmbReporteProveedor.Text)

        Call getLoader()

        Try
            Me.dgvExports.DataSource = Nothing
            Me.dgvExports.DataSource = objReportes.ReporteGeneral_proveedor(GlobalEmpNit, Me.txtReportesFechaInicial.DateTime, Me.txtReportesFechaFinal.DateTime, CType(Me.cmbReporteProveedor.SelectedValue, Integer))

            Call closeLoader()

            Call exportToExcel(Me.dgvExports, path)
            Process.Start(path)

        Catch ex As Exception
            Call closeLoader()

            MsgBox("No se pudo Exportar. Error: " + ex.ToString)
        End Try

    End Sub


    Private Sub btnReporteDevoluciones_Click(sender As Object, e As EventArgs) Handles btnReporteDevoluciones.Click

        Dim objReportes As New ClassReports
        Dim path As String = get_path_to_export_name("ReporteDevoluciones")

        Call getLoader()

        Try
            Me.gridRptDevoluciones.DataSource = Nothing
            Me.gridRptDevoluciones.DataSource = objReportes.rpt_devoluciones_fechas(Me.txtReportesFechaInicial.DateTime, Me.txtReportesFechaFinal.DateTime)

            Call closeLoader()

            Me.gridRptDevoluciones.ExportToXlsx(path)

            Process.Start(path)

        Catch ex As Exception
            Call closeLoader()

            MsgBox("No se pudo Exportar. Error: " + ex.ToString)
        End Try


    End Sub



    Private Sub btnRepMarca_Click(sender As Object, e As EventArgs) Handles btnRepMarca.Click

        If Me.cmbReporteProveedor.SelectedIndex >= 0 Then

            Me.gridInventarioExports.DataSource = Nothing
            Me.gridInventarioExports.DataSource = tblInventarioMarca2(CType(Me.cmbReporteProveedor.SelectedValue, Integer))

            Try

                Dim ruta As String = get_path_to_export_name("InventarioMarca" & Me.cmbReporteProveedor.Text) 'get_path_to_export("xlsx") 'Application.StartupPath + "\EXPORTS\InventarioMarca" & Me.cmbReporteProveedor.Text & ".xlsx"
                Me.gridInventarioExports.ExportToXlsx(ruta)

                Process.Start(ruta)

            Catch ex As Exception
                MsgBox("Ha ocurrido un error y no se pudo cargar el Listado. Error: " & ex.ToString)
            End Try

        Else
            Call Aviso("Importante", "Debe seleccionar una marca para ver su inventario", Me.ParentForm)
        End If
    End Sub

    Private Sub btnTabFELOpcionesCert_Click(sender As Object, e As EventArgs) Handles btnTabFELOpcionesCert.Click
        Me.FlyoutPanelAutoCertificacion.ShowPopup()
    End Sub

    Private Sub SimpleButton1_Click(sender As Object, e As EventArgs) Handles SimpleButton1.Click
        Me.FlyoutPanelAutoCertificacion.HidePopup()
    End Sub





End Class

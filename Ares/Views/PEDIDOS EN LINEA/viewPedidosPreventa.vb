Imports System.Data.SqlClient
Imports DevExpress.XtraBars.Docking2010.Customization
Imports DevExpress.XtraReports.UI
Imports DevExpress.XtraSplashScreen

Public Class viewPedidosPreventa

    Private Sub viewPedidosPreventa_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Me.txtFechaFacturas.DateTime = Today.Date

        Dim objGen As New classGeneralHost(strSqlConectionString, strHostConectionString, strHostBiConectionString)
        If objGen.fcnTestConection = True Then
            Call CargarCombobox()
            Call CargarGridPedidosPendientes()
            Call CargarGridEmbarques()
            Call CargarGridUsuarios()
        Else
            MsgBox("No hay una conexión estable a la nube, inténtelo más tarde o verifique su conexión a internet")
            Exit Sub
        End If

        Me.cmbPedPendientesStatus.SelectedIndex = 0

        Call CargarDatosHost()

        'deja en blanco el embarque seleccionado para iniciarlo siempre
        GlobalSelectedCodEmbarqueDigitacion = ""

    End Sub


    Private Sub CargarDatosHost()

        Dim objGen As New classGeneralHost(strSqlConectionString, strHostConectionString, strHostBiConectionString)
        If objGen.getTotalesPendientes(GlobalEmpNit) = True Then
            Me.lbOnlinePedidos.Text = objGen.varTotalPedidos
            Me.lbOnlineImporte.Text = FormatCurrency(objGen.vartotalImportePedidos)
        Else
            Me.lbOnlineImporte.Text = "- - -"
            Me.lbOnlinePedidos.Text = "- - -"
        End If


        If objGen.getTotalesCatalogos(GlobalEmpNit) = True Then
            Me.lbOnlineProductos.Text = objGen.varTotalProductos
            Me.lbOnlineClientes.Text = objGen.varTotalClientes
        Else
            Me.lbOnlineProductos.Text = "- - -"
            Me.lbOnlineClientes.Text = "- - -"
        End If

    End Sub


    Private Sub btnRecargar_Click(sender As Object, e As EventArgs) Handles btnRecargar.Click

        Dim objGen As New classGeneralHost(strSqlConectionString, strHostConectionString, strHostBiConectionString)
        If objGen.fcnTestConection = True Then
            Call CargarCombobox()
            'Call CargarGrid()
            Call CargarGridPedidosPendientes()
            Call CargarGridUsuarios()
            Call CargarDatosHost()
        Else
            MsgBox("No hay una conexión estable a la nube, inténtelo más tarde o verifique su conexión a internet")
            Exit Sub
        End If


    End Sub

    Private Sub CargarGrid()

        'ventana de carga
        SplashScreenManager.ShowForm(Me, GeneralWaitForm.GetType, True, True, ParentFormState.Locked)

        Try

            Dim objGeneral As New classGeneralHost(strSqlConectionString, strHostConectionString, strHostBiConectionString)
            Me.GridPedidos.DataSource = Nothing
            Me.GridPedidos.DataSource = objGeneral.tblPedidosPicking(GlobalEmpNit, CType(Me.cmbVendedor.SelectedValue, Integer), Me.cmbEmbarque.SelectedValue.ToString)

            Me.lbEmbarqueActual.Text = Me.cmbEmbarque.SelectedValue.ToString & " - " & Me.cmbVendedor.Text

        Catch ex As Exception
            MsgBox("No se pudo cargar el listado de pedidos pendientes. Error: " & ex.ToString)
        End Try

        SplashScreenManager.CloseForm()

    End Sub

    Private Sub CargarCombobox()

        Dim objGen As New classGeneralHost(strSqlConectionString, strHostConectionString, strHostBiConectionString)
        Dim objEmbLocales As New classEmbarques

        'COMBOBOXES LOCALES
        With Me.cmbCoddocGenerar
            .DataSource = objGen.tblCoddoc("FAC")
            .ValueMember = "CORRELATIVO"
            .DisplayMember = "CODDOC"
        End With

        Dim objEmpleados As New ClassEmpleados()
        With Me.txtUsuarioCodigo
            .DataSource = objEmpleados.tblListaEmpleadosTipo(GlobalEmpNit, 3)
            .ValueMember = "CODEMP"
            .DisplayMember = "NOMEMP"
        End With

        Try
            'COMBOBOXES HOSTING
            With Me.cmbVendedor
                .DataSource = objGen.tblVendedores(GlobalEmpNit)
                .ValueMember = "CODVEN"
                .DisplayMember = "NOMVEN"
            End With

            With Me.cmbEmbarque
                .DataSource = objEmbLocales.tblEmbarquesPendientesTodos
                .ValueMember = "CODEMBARQUE"
                .DisplayMember = "DESEMBARQUE"
            End With

            With Me.cmbFacturadosEmbarques
                .DataSource = objEmbLocales.tblEmbarquesPendientesTodos
                .ValueMember = "CODEMBARQUE"
                .DisplayMember = "CODEMBARQUE"
            End With

        Catch ex As Exception

        End Try

    End Sub



#Region " ** MODULO FACTURADOR ** "

    Private Sub btnGenerarPedidos_Click(sender As Object, e As EventArgs) Handles btnGenerarPedidos.Click

        If Me.lbEmbarqueActual.Text = "--" Then
            MsgBox("Primero debe cargar un Embarque")
        Else
            If Confirmacion("¿Está seguro que desea generar los pedidos de este vendedor?", Me.ParentForm) = True Then

                'inicia el proceso
                Dim objGen As New classGeneralHost(strSqlConectionString, strHostConectionString, strHostBiConectionString)
                If objGen.fcnTestConection = True Then
                Else
                    MsgBox("No hay una conexión estable a la nube, inténtelo más tarde o verifique su conexión a internet")
                    Exit Sub
                End If

                'ventana de carga
                SplashScreenManager.ShowForm(Me, GeneralWaitForm.GetType, True, True, ParentFormState.Locked)



                Form1.Mensaje("Descargando pedidos del hosting a la pc")
                'genera el listado de pedidos del vendedor seleccionado
                If objGen.generarPedidosVendedor(GlobalEmpNit, Integer.Parse(Me.cmbVendedor.SelectedValue), Me.cmbEmbarque.SelectedValue.ToString, Me.cmbCoddocGenerar.Text, CType(Me.cmbCoddocGenerar.SelectedValue, Integer), Me.txtFechaFacturas.DateTime) = True Then

                    Form1.Mensaje("Los pedidos han sido descargados, ahora se convertirán en facturas locales")
                    'CAMBIA EL PEDIDO A FACTURACION
                    If objGen.changePedFac(Me.cmbCoddocGenerar.Text, Me.txtFechaFacturas.DateTime) = True Then
                        Form1.Mensaje("Pedidos transformados a Factura")
                    Else
                        Form1.Mensaje("No se pudo generar las facturas")
                    End If

                    Form1.Mensaje("Actualizando el status del pedido en la nube")
                    'cambia el ISCENVIADO a 1 para que no aparezcan otra vez en el HOST
                    If objGen.setPedidosGenerados(GlobalEmpNit, Integer.Parse(Me.cmbVendedor.SelectedValue), Me.cmbEmbarque.SelectedValue.ToString) = True Then
                        Form1.Mensaje("Pedidos generados exitosamente!!")
                    Else
                        Form1.Mensaje("Se generaron los pedidos, pero no se pudo cambiar el status de los mismos, inténtelo manualmente")
                    End If

                Else
                    Form1.Mensaje("No se pudo generar los pedidos")
                End If
                'finaliza el proceso

                'cierra la ventana de carga
                SplashScreenManager.CloseForm()

                Me.btnCancelarGrid.PerformClick()

            End If

        End If
    End Sub

    Private Sub btnCargarGrid_Click(sender As Object, e As EventArgs) Handles btnCargarGrid.Click
        Call CargarGrid()
        Me.btnCargarGrid.Enabled = False
        Me.cmbEmbarque.Enabled = False
        Me.cmbVendedor.Enabled = False

    End Sub

    Private Sub btnCancelarGrid_Click(sender As Object, e As EventArgs) Handles btnCancelarGrid.Click
        Me.GridPedidos.DataSource = Nothing

        Me.btnCargarGrid.Enabled = True
        Me.cmbEmbarque.Enabled = True
        Me.cmbVendedor.Enabled = True

        Me.lbEmbarqueActual.Text = "--"

    End Sub





#End Region


#Region " ** SUBIDA DE DATOS ** "

    Private Sub btnGetCenso_Click(sender As Object, e As EventArgs) Handles btnGetCenso.Click

        If FlyoutDialog.Show(Me.ParentForm, New viewOnlineClientesCenso) = DialogResult.OK Then

        End If

        'MsgBox("Opción no disponible de momento, pronto podrás usarla")
        Exit Sub

        If Confirmacion("¿Está seguro que desea Crear los clientes del censo?", Me.ParentForm) = True Then
            Dim objGen As New classGeneralHost(strSqlConectionString, strHostConectionString, strHostBiConectionString)
            If objGen.getGenerarCenso() = True Then
                Call Aviso("EXITO", "Censo generado exitosamente", Me.ParentForm)
            Else
                MsgBox("No se pudo generar. Error: " + objGen.strError)
            End If

        End If
    End Sub

    Private Sub btnUploadProductosLocal_Click(sender As Object, e As EventArgs) Handles btnUploadProductosLocal.Click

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

            Call CargarDatosHost()
            SplashScreenManager.CloseForm()

        End If
    End Sub

    Private Sub btnUploadEmbarques_Click(sender As Object, e As EventArgs) Handles btnUploadEmbarques.Click

        If Confirmacion("¿Está seguro que desea subir los EMBARQUES?", Me.ParentForm) = True Then
            Dim objGen As New classGeneralHost(strSqlConectionString, strHostConectionString, strHostBiConectionString)

            SplashScreenManager.ShowForm(Me.ParentForm, GeneralWaitForm.GetType, True, True, ParentFormState.Locked)

            'subiendo los embarques
            If objGen.delEmbarques() = True Then
                If objGen.postEmbarques() = True Then
                    Form1.Mensaje("EMBARQUES subidos con éxito")
                    Call CargarCombobox()
                Else
                    Form1.Mensaje("No se subieron los EMBARQUES")
                End If
            End If

            SplashScreenManager.CloseForm()

        End If

    End Sub

    Private Sub btnUploadClientes_Click(sender As Object, e As EventArgs) Handles btnUploadClientes.Click

        If Confirmacion("¿Está seguro que desea subir su catálogo de clientes?", Me.ParentForm) = True Then
            Dim objGen As New classGeneralHost(strSqlConectionString, strHostConectionString, strHostBiConectionString)

            SplashScreenManager.ShowForm(Me.ParentForm, GeneralWaitForm.GetType, True, True, ParentFormState.Locked)

            'subiendo clientes
            If objGen.delClientes() = True Then
                If objGen.postClientes() = True Then
                    If objGen.reindexarTabla("ME_CLIENTES") Then
                    End If
                    Form1.Mensaje("CLIENTES subidos con éxito")

                    Call CargarDatosHost()

                Else
                    Form1.Mensaje("No se subieron las CLIENTES")
                End If
            End If

            SplashScreenManager.CloseForm()

        End If

    End Sub





#End Region


#Region " ** SECCION DE PEDIDOS PENDIENTES ** "

    Private Sub CargarGridPedidosPendientes()

        SplashScreenManager.ShowForm(Me, GeneralWaitForm.GetType, True, True, ParentFormState.Locked)


        Try

            Dim objGeneral As New classGeneralHost(strSqlConectionString, strHostConectionString, strHostBiConectionString)
            Me.gridPedidosPendientes.DataSource = Nothing
            Me.gridPedidosPendientes.DataSource = objGeneral.tblPedidosPendientes(GlobalEmpNit, Me.cmbPedPendientesStatus.Text)

        Catch ex As Exception
            MsgBox("No se pudo cargar el listado de pedidos pendientes. Error: " & ex.ToString)
        End Try

        SplashScreenManager.CloseForm()

    End Sub




#End Region

#Region " REPARTIDORES "

    Private Sub CargarGridEmbarques()

        SplashScreenManager.ShowForm(Me, GeneralWaitForm.GetType, True, True, ParentFormState.Locked)

        Dim objEmb As New classEmbarques
        Me.gridEmbarquesLocales.DataSource = Nothing
        Me.gridEmbarquesLocales.DataSource = objEmb.tblEmbarquesPendientesTodos()


        Try

            Dim objGeneral As New classGeneralHost(strSqlConectionString, strHostConectionString, strHostBiConectionString)
            Me.gridEmbarquesHost.DataSource = Nothing
            Me.gridEmbarquesHost.DataSource = objGeneral.tblEmbarquesRepartidorOnline(GlobalEmpNit)

        Catch ex As Exception
            MsgBox("No se pudo cargar el listado de pedidos pendientes. Error: " & ex.ToString)
        End Try

        SplashScreenManager.CloseForm()

    End Sub

    Dim drwa As DataRow
    Private Sub GridViewEmbarquesLocales_DoubleClick(sender As Object, e As EventArgs) Handles GridViewEmbarquesLocales.DoubleClick

        If Confirmacion("¿Está seguro que desea Cargar Este Embarque a su respectivo repartidor?", Me.ParentForm) = True Then
            Dim objGen As New classGeneralHost(strSqlConectionString, strHostConectionString, strHostBiConectionString)

            If objGen.verifyEmbarqueRepartidor(drwa.Item(0).ToString) = True Then
                MsgBox("Este embarque ya ha sido subido anteriormente, elimínelo en la nube para poder volver a subirlo")
                Exit Sub

            End If


            SplashScreenManager.ShowForm(Me, GeneralWaitForm.GetType, True, True, ParentFormState.Locked)

            If objGen.sendEmbarqueRepartidor(drwa.Item(0).ToString) = True Then
                SplashScreenManager.CloseForm()
                Call CargarGridEmbarques()

            Else
                SplashScreenManager.CloseForm()
                MsgBox("Error al cargar Embarque. Error: " + GlobalDesError)
            End If


        End If

    End Sub

    Private Sub GridViewEmbarquesLocales_focusedRowChanged(sender As Object, e As DevExpress.XtraGrid.Views.Base.focusedRowChangedEventArgs) Handles GridViewEmbarquesLocales.focusedRowChanged

        drwa = Nothing

        Try
            drwa = Me.GridViewEmbarquesLocales.GetfocusedDataRow
        Catch ex As Exception

        End Try

    End Sub

    Dim drwe As DataRow
    Private Sub GridViewEmbarquesHost_focusedRowChanged(sender As Object, e As DevExpress.XtraGrid.Views.Base.focusedRowChangedEventArgs) Handles GridViewEmbarquesHost.focusedRowChanged
        drwe = Nothing
        Try
            drwe = Me.GridViewEmbarquesHost.GetfocusedDataRow
        Catch ex As Exception

        End Try
    End Sub

    Private Sub GridViewEmbarquesHost_DoubleClick(sender As Object, e As EventArgs) Handles GridViewEmbarquesHost.DoubleClick
        If Confirmacion("¿Está seguro que desea eliminar este Embarque de la nube?", Me.ParentForm) = True Then
            Dim objGen As New classGeneralHost(strSqlConectionString, strHostConectionString, strHostBiConectionString)

            SplashScreenManager.ShowForm(Me, GeneralWaitForm.GetType, True, True, ParentFormState.Locked)

            If objGen.deleteEmbarqueRepartidor(drwe.Item(0).ToString) = True Then
                SplashScreenManager.CloseForm()

                Call CargarGridEmbarques()
            Else
                SplashScreenManager.CloseForm()
                MsgBox("Error al cargar Embarque. Error: " + GlobalDesError)
            End If



        End If
    End Sub

    Dim drp As DataRow
    Private Sub GridViewPendientes_focusedRowChanged(sender As Object, e As DevExpress.XtraGrid.Views.Base.focusedRowChangedEventArgs) Handles GridViewPendientes.focusedRowChanged
        drp = Nothing
        Try
            drp = Me.GridViewPendientes.GetfocusedDataRow
        Catch ex As Exception

        End Try
    End Sub

    Private Sub GridViewPendientes_DoubleClick(sender As Object, e As EventArgs) Handles GridViewPendientes.DoubleClick
        Try
            Dim coddoc As String = drp.Item(3).ToString ' coddoc
            Dim correlativo As String = drp.Item(4).ToString  'correlativo

            Dim objGen As New classGeneralHost(strSqlConectionString, strHostConectionString, strHostBiConectionString)
            If objGen.verify_pedido_docproductos(GlobalEmpNit, coddoc, correlativo) = True Then
            Else
                MsgBox("Este pedido parece estar dañado, presione la tecla R sobre el pedido para REPARARLO")
                Exit Sub
            End If


            If drp.Item(6).ToString = "-undefined" Then
                MsgBox("No puedes asignarle picking a un pedido dañado, solicita al vendedor que lo reenvíe o lo anule")

                If get_pedidoconKambio(coddoc, correlativo) = True Then
                    If FlyoutDialog.Show(Me.ParentForm, New ViewClave(Form1.txtConfigClaveVerificaOperador.Text)) = DialogResult.OK Then
                    Else
                        MsgBox("Clave incorrecta")
                        Exit Sub
                    End If
                End If

                If FlyoutDialog.Show(Me.ParentForm, New viewAsignarPickingPedido(coddoc, correlativo, True)) = DialogResult.OK Then
                    Call CargarGridPedidosPendientes()
                End If

            Else
                If get_pedidoconKambio(coddoc, correlativo) = True Then
                    If FlyoutDialog.Show(Me.ParentForm, New ViewClave(Form1.txtConfigClaveVerificaOperador.Text)) = DialogResult.OK Then
                    Else
                        MsgBox("Clave incorrecta")
                        Exit Sub
                    End If
                End If

                If FlyoutDialog.Show(Me.ParentForm, New viewAsignarPickingPedido(coddoc, correlativo)) = DialogResult.OK Then
                    Call CargarGridPedidosPendientes()
                End If
            End If

        Catch ex As Exception
            MsgBox("Seleccione un item")
        End Try
    End Sub

    Private Function get_pedidoconKambio(ByVal coddoc As String, ByVal correlativo As String) As Boolean

        If Form1.SwitchConfigInternet.IsOn = True Then
        Else
            Return False
            Exit Function
        End If

        Dim r As Boolean

        Dim objGeneral As New classGeneralHost(strSqlConectionString, strHostConectionString, strHostBiConectionString)
        If objGeneral.verify_cambios_pedido(GlobalEmpNit, coddoc, correlativo) = True Then
            r = True
        Else
            r = False
        End If

        Return r


    End Function
    Private Sub GridViewPendientes_KeyDown(sender As Object, e As KeyEventArgs) Handles GridViewPendientes.KeyDown
        If e.KeyCode = Keys.Enter Then
            Try
                Dim coddoc As String = drp.Item(3).ToString ' coddoc
                Dim correlativo As String = drp.Item(4).ToString  'correlativo

                Dim objGen As New classGeneralHost(strSqlConectionString, strHostConectionString, strHostBiConectionString)
                If objGen.verify_pedido_docproductos(GlobalEmpNit, coddoc, correlativo) = True Then
                Else
                    MsgBox("Este pedido parece estar dañado, presione la tecla R sobre el pedido para REPARARLO")
                    Exit Sub
                End If


                If drp.Item(6).ToString = "-undefined" Then
                    MsgBox("No puedes asignarle picking a un pedido dañado, solicita al vendedor que lo reenvíe o lo anule")

                    If get_pedidoconKambio(coddoc, correlativo) = True Then
                        If FlyoutDialog.Show(Me.ParentForm, New ViewClave(Form1.txtConfigClaveVerificaOperador.Text)) = DialogResult.OK Then
                        Else
                            MsgBox("Clave incorrecta")
                            Exit Sub
                        End If
                    End If

                    If FlyoutDialog.Show(Me.ParentForm, New viewAsignarPickingPedido(coddoc, correlativo, True)) = DialogResult.OK Then
                        Call CargarGridPedidosPendientes()
                    End If

                Else
                    If get_pedidoconKambio(coddoc, correlativo) = True Then
                        If FlyoutDialog.Show(Me.ParentForm, New ViewClave(Form1.txtConfigClaveVerificaOperador.Text)) = DialogResult.OK Then
                        Else
                            MsgBox("Clave incorrecta")
                            Exit Sub
                        End If
                    End If

                    If FlyoutDialog.Show(Me.ParentForm, New viewAsignarPickingPedido(coddoc, correlativo)) = DialogResult.OK Then
                        Call CargarGridPedidosPendientes()
                    End If
                End If


            Catch ex As Exception
                MsgBox("Seleccione un item")
            End Try
        End If


        If e.KeyCode = Keys.P Then
            'impresion de este pedido
            Dim objGeneral As New classGeneralHost(strSqlConectionString, strHostConectionString, strHostBiConectionString)
            objGeneral.rptPedidoOnline(GlobalEmpNit, drp.Item(3).ToString, drp.Item(4).ToString)

        End If

        If e.KeyCode = Keys.R Then
            MsgBox("Iniciando el proceso de reparación de pedido dañado")

            MsgBox("proceso aún no definido")
            'alexis
        End If


    End Sub

    Private Sub btnTipoPrecio_Click(sender As Object, e As EventArgs) Handles btnTipoPrecio.Click
        FlyoutDialog.Show(Me.ParentForm, New viewTipoPrecio)
    End Sub

    Private Sub btnFacturadosCargarEmbarque_Click(sender As Object, e As EventArgs) Handles btnFacturadosCargarEmbarque.Click

        If Me.cmbFacturadosEmbarques.Text <> "" Then

        Else
            MsgBox("Escriba un Embarque o seleccione uno de la lista")
            Exit Sub
        End If

        Call CargarGridPedidosFacturados()

    End Sub

    Private Sub CargarGridPedidosFacturados()
        SplashScreenManager.ShowForm(Me, GeneralWaitForm.GetType, True, True, ParentFormState.Locked)


        Try

            Dim objGeneral As New classGeneralHost(strSqlConectionString, strHostConectionString, strHostBiConectionString)
            Me.gridPedidosFacturados.DataSource = Nothing
            Me.gridPedidosFacturados.DataSource = objGeneral.tblPedidosFacturados(GlobalEmpNit, Me.cmbFacturadosEmbarques.Text)

        Catch ex As Exception
            MsgBox("No se pudo cargar el listado de pedidos pendientes. Error: " & ex.ToString)
        End Try

        SplashScreenManager.CloseForm()
    End Sub

    Dim drwfac As DataRow
    Private Sub GridViewPedidosFacturados_focusedRowChanged(sender As Object, e As DevExpress.XtraGrid.Views.Base.focusedRowChangedEventArgs) Handles GridViewPedidosFacturados.focusedRowChanged

        drwfac = Nothing
        Try
            drwfac = Me.GridViewPedidosFacturados.GetfocusedDataRow
        Catch ex As Exception

        End Try

    End Sub

    Private Sub GridViewPedidosFacturados_KeyDown(sender As Object, e As KeyEventArgs) Handles GridViewPedidosFacturados.KeyDown

        If e.KeyCode = Keys.P Then
            Dim coddoc As String = drwfac.Item(3).ToString ' coddoc
            Dim correlativo As String = drwfac.Item(4).ToString  'correlativo


            Dim objGeneral As New classGeneralHost(strSqlConectionString, strHostConectionString, strHostBiConectionString)
            objGeneral.rptPedidoOnline(GlobalEmpNit, coddoc, correlativo)
        End If

    End Sub

    Private Sub GridViewPedidosFacturados_DoubleClick(sender As Object, e As EventArgs) Handles GridViewPedidosFacturados.DoubleClick
        If Confirmacion("¿Está seguro que desea Volver a activar este pedido para Facturación?", Me.ParentForm) = True Then

            Dim coddoc As String = drwfac.Item(3).ToString ' coddoc
            Dim correlativo As String = drwfac.Item(4).ToString  'correlativo

            Dim objGeneral As New classGeneralHost(strSqlConectionString, strHostConectionString, strHostBiConectionString)
            If objGeneral.updatePedidoNoEnviado(coddoc, correlativo) = True Then
                MsgBox("Pedido desbloqueado exitosamente!!")
                Call CargarGridPedidosPendientes()
                Call CargarGridPedidosFacturados()
            Else
                MsgBox("No se pudo desbloquear este pedido")
            End If

        End If
    End Sub

    Private Sub cmbPedPendientesStatus_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbPedPendientesStatus.SelectedIndexChanged
        Call CargarGridPedidosPendientes()
    End Sub


#End Region

#Region " ** SECCION DE USUARIOS ** "

    Dim drwusuario As DataRow

    Private Sub CargarGridUsuarios()

        SplashScreenManager.ShowForm(Me, GeneralWaitForm.GetType, True, True, ParentFormState.Locked)

        Try

            Dim objGeneral As New classGeneralHost(strSqlConectionString, strHostConectionString, strHostBiConectionString)
            Me.GridUsuarios.DataSource = Nothing
            Me.GridUsuarios.DataSource = objGeneral.tblUsuarios(GlobalEmpNit, Me.cmbUsuarioTipoFiltro.Text)

            With Me.cmbUsuarioCoddoc
                .DataSource = objGeneral.tblUsuariosCoddoc(GlobalEmpNit)
                .ValueMember = "CODDOC"
                .DisplayMember = "CODDOC"
            End With

        Catch ex As Exception
            MsgBox("No se pudo cargar el listado de usuarios. Error: " & ex.ToString)
        End Try

        SplashScreenManager.CloseForm()

    End Sub

    Private Sub cmbUsuarioTipoFiltro_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbUsuarioTipoFiltro.SelectedIndexChanged
        Call CargarGridUsuarios()
    End Sub

    Private Sub GridViewUsuarios_focusedRowChanged(sender As Object, e As DevExpress.XtraGrid.Views.Base.focusedRowChangedEventArgs) Handles GridViewUsuarios.focusedRowChanged

        drwusuario = Nothing

        Try
            drwusuario = Me.GridViewUsuarios.GetfocusedDataRow
            getDatosUsuario(drwusuario)
        Catch ex As Exception

        End Try


    End Sub

    Private Sub getDatosUsuario(ByVal drw As DataRow)

        Me.txtUsuarioCodigo.Enabled = False
        Me.txtUsuarioCodigo.SelectedValue = Integer.Parse(drw.Item(1).ToString)
        Me.txtUsuarioNombre.Text = drw.Item(2).ToString
        Me.txtUsuarioClave.Text = drw.Item(3).ToString
        Me.cmbUsuarioTipo.Text = drw.Item(5).ToString
        Me.txtUsuarioTelefono.Text = drw.Item(4).ToString
        Me.cmbUsuarioCoddoc.SelectedValue = drw.Item(6).ToString
        Me.txtUsuarioObjetivo.Text = drw.Item(11).ToString
        Me.btnUsuarioGuardar.Visible = False
        Me.btnUsuarioEliminar.Visible = False

    End Sub

    Private Sub btnUsuarioNuevo_Click(sender As Object, e As EventArgs) Handles btnUsuarioNuevo.Click

        Me.txtUsuarioCodigo.Enabled = True
        'Me.txtUsuarioCodigo.Text = ""
        Me.txtUsuarioNombre.Text = ""
        Me.txtUsuarioClave.Text = ""
        Me.cmbUsuarioTipo.Text = "VENDEDOR"
        Me.cmbUsuarioTipo.Enabled = True
        Me.txtUsuarioTelefono.Text = ""
        Me.txtUsuarioObjetivo.Text = "1"
        Me.btnUsuarioGuardar.Visible = True
        Me.btnUsuarioEliminar.Visible = False

    End Sub

    Private Sub GridViewUsuarios_DoubleClick(sender As Object, e As EventArgs) Handles GridViewUsuarios.DoubleClick
        If Confirmacion("¿Está seguro que desea EDITAR este usuario?", Me.ParentForm) = True Then
            Me.txtUsuarioCodigo.Enabled = False
            Me.btnUsuarioGuardar.Visible = True
            Me.cmbUsuarioTipo.Enabled = False
            Me.btnUsuarioEliminar.Visible = True
        End If
    End Sub

    Private Sub btnUsuarioGuardar_Click(sender As Object, e As EventArgs) Handles btnUsuarioGuardar.Click

        If Me.txtUsuarioNombre.Text <> "" Then
        Else
            MsgBox("Escriba el nombre del usuario")
            Me.txtUsuarioNombre.select()
            Exit Sub
        End If

        If Me.txtUsuarioClave.Text <> "" Then
        Else
            MsgBox("Escriba la clave de usuario")
            Me.txtUsuarioClave.select()
            Exit Sub
        End If



        If Me.txtUsuarioObjetivo.Text <> "" Then
        Else
            Me.txtUsuarioObjetivo.Text = "1"
        End If

        If Confirmacion("¿Está seguro que desea Guardar estos datos?", Me.ParentForm) = True Then
            'si esta activado se guarda
            If Me.txtUsuarioCodigo.Enabled = True Then

                Dim objGeneral As New classGeneralHost(strSqlConectionString, strHostConectionString, strHostBiConectionString)


                If objGeneral.verify_coddoc(GlobalEmpNit, Me.cmbUsuarioCoddoc.SelectedValue.ToString) = True Then
                    MsgBox("Esta serie de pedidos (CODDOC) ya está en uso por otro usuario")
                    Exit Sub
                End If

                If objGeneral.insertUsuario(
                                GlobalEmpNit,
                                CType(Me.txtUsuarioCodigo.SelectedValue, Integer),
                                Me.txtUsuarioNombre.Text,
                                Me.txtUsuarioClave.Text,
                                Me.txtUsuarioTelefono.Text,
                                Me.cmbUsuarioCoddoc.SelectedValue.ToString,
                                Me.cmbUsuarioTipo.Text,
                                CType(Me.txtUsuarioObjetivo.Text, Double)) = True Then

                    Call CargarGridUsuarios()
                Else
                    MsgBox("No se pudo guardar")
                    End If

                Else
                    'si esta deshabilitado, se actualizar
                    Dim objGeneral As New classGeneralHost(strSqlConectionString, strHostConectionString, strHostBiConectionString)
                If objGeneral.updateUsuario(
                          GlobalEmpNit,
                          CType(Me.txtUsuarioCodigo.SelectedValue, Integer),
                          Me.txtUsuarioNombre.Text,
                          Me.txtUsuarioClave.Text,
                          Me.txtUsuarioTelefono.Text,
                          Me.cmbUsuarioCoddoc.SelectedValue.ToString,
                          Me.cmbUsuarioTipo.Text,
                          CType(Me.txtUsuarioObjetivo.Text, Double)) = True Then

                    Call CargarGridUsuarios()
                Else
                    MsgBox("No se pudo guardar")
                End If

            End If

        End If

    End Sub



    Private Sub btnUsuarioEliminar_Click(sender As Object, e As EventArgs) Handles btnUsuarioEliminar.Click
        If Confirmacion("¿Está seguro que desea eliminar este usuario?", Me.ParentForm) = True Then
            Dim objGeneral As New classGeneralHost(strSqlConectionString, strHostConectionString, strHostBiConectionString)

            If objGeneral.deleteUsuario(GlobalEmpNit, CType(Me.txtUsuarioCodigo.SelectedValue, Integer), Me.cmbUsuarioTipo.Text) = True Then

            Else
                MsgBox("No se pudo eliminar este usuario. Error: " + objGeneral.strError)
            End If

            Call CargarGridUsuarios()


        End If
    End Sub


    Private Sub btnUsuarioActualizarCorrelativo_Click(sender As Object, e As EventArgs) Handles btnUsuarioActualizarCorrelativo.Click



    End Sub





#End Region

    Private Sub btnGenerarLimpiarCache_Click(sender As Object, e As EventArgs) Handles btnGenerarLimpiarCache.Click
        MsgBox("Está a punto de eliminar los datos descargados de pedidos por generar. Esto sirve cuando usted tiene un error en la descarga para evitar que se dupliquen los pedidos mal generados. Verifique que nadie más esté generando pedidos ya que puede crear conflictos")

        If Confirmacion("¿Está seguro que desea limpiar la tabla de pedidos descargados antes de generarse?", Me.ParentForm) = True Then
            If FlyoutDialog.Show(Me.ParentForm, New ViewClave(Form1.txtConfigClaveVerificaExistencia.Text)) = DialogResult.OK Then

                Dim r As Boolean = cleanDataTempDocumentos()
                MsgBox("Datos eliminados con éxito, proceda a generar nuevamente sus pedidos")

            End If

        End If

    End Sub




    Private Function cleanDataTempDocumentos() As Boolean
        Dim r As Boolean

        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("TRUNCATE TABLE TEMP_DOCUMENTOS; TRUNCATE TABLE TEMP_DOCPRODUCTOS;", cn)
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

    Private Sub SimpleButton1_Click(sender As Object, e As EventArgs) Handles SimpleButton1.Click
        Call NAVEGAR("EMBARQUES")
    End Sub


    'GENERAR UN SOLO PEDIDO
    Dim drwped As DataRow = Nothing
    Private Sub GridViewPedidos_focusedRowChanged(sender As Object, e As DevExpress.XtraGrid.Views.Base.focusedRowChangedEventArgs) Handles GridViewPedidos.focusedRowChanged
        drwped = Nothing
        Try
            drwped = Me.GridViewPedidos.GetfocusedDataRow
        Catch ex As Exception

        End Try
    End Sub

    Private Sub GridViewPedidos_DoubleClick(sender As Object, e As EventArgs) Handles GridViewPedidos.DoubleClick





        If getConfirmacion("¿Está seguro que desea generar este pedido?") = True Then

            Dim Selected_coddoc As String, Selected_correlativo As String

            Try
                Selected_coddoc = drwped.Item(0).ToString
                Selected_correlativo = drwped.Item(1).ToString

            Catch ex As Exception
                MsgBox("No se seleccionó ningún pedido")
                Exit Sub
            End Try


            Form1.Mensaje("Descargando pedido del hosting a la pc")

            Dim objGen As New classGeneralHost(strSqlConectionString, strHostConectionString, strHostBiConectionString)

            'genera el listado de pedidos del vendedor seleccionado
            If objGen.generarPedidoSeleccionado(GlobalEmpNit, Integer.Parse(Me.cmbVendedor.SelectedValue), Me.cmbEmbarque.SelectedValue.ToString, Me.cmbCoddocGenerar.Text, CType(Me.cmbCoddocGenerar.SelectedValue, Integer), Me.txtFechaFacturas.DateTime, Selected_coddoc, Selected_correlativo) = True Then

                Form1.Mensaje("El pedido ha sido descargado, ahora se convertirá en factura local")
                'CAMBIA EL PEDIDO A FACTURACION
                If objGen.setPedToFact(Selected_coddoc, Double.Parse(Selected_correlativo), Me.cmbCoddocGenerar.Text) = True Then
                    Form1.Mensaje(String.Format("Pedido Generado {0} - {1} ", Selected_coddoc, Selected_correlativo))
                Else
                    Form1.Mensaje(String.Format("Error al generar {0} - {1} ", Selected_coddoc, Selected_correlativo))
                End If

                Form1.Mensaje("Actualizando el status del pedido en la nube")

                'cambia el ISCENVIADO a 1 para que no aparezcan otra vez en el HOST
                If objGen.setPedidoGeneradoHost(GlobalEmpNit, Integer.Parse(Me.cmbVendedor.SelectedValue), Me.cmbEmbarque.SelectedValue.ToString, Selected_coddoc, Selected_correlativo) = True Then
                    Form1.Mensaje("Pedido generado exitosamente!!")
                Else
                    Form1.Mensaje("Se generó el pedido, pero no se pudo cambiar el status del mismo, inténtelo manualmente")
                End If

                'recarga el grid
                Call CargarGrid()

            Else
                Form1.Mensaje("No se pudo generar el pedido")
            End If


        End If



    End Sub

    Private Sub btnEmbarques_Click(sender As Object, e As EventArgs) Handles btnEmbarques.Click
        Dim dr As DataRow = Nothing

        If FlyoutDialog.Show(Me.ParentForm, New viewEmbarques(False, dr)) = DialogResult.OK Then
            Call CargarCombobox()

        End If
    End Sub

    Private Sub cmbUsuarioTipo_TextChanged(sender As Object, e As EventArgs) Handles cmbUsuarioTipo.TextChanged

        Dim objEmpleados As New ClassEmpleados()

        Select Case Me.cmbUsuarioTipo.Text
            Case "VENDEDOR"
                With Me.txtUsuarioCodigo
                    .DataSource = objEmpleados.tblListaEmpleadosTipo(GlobalEmpNit, 3)
                    .ValueMember = "CODEMP"
                    .DisplayMember = "NOMEMP"
                End With

            Case "SUPERVISOR"
                With Me.txtUsuarioCodigo
                    .DataSource = objEmpleados.tblListaEmpleadosTipo(GlobalEmpNit, 2)
                    .ValueMember = "CODEMP"
                    .DisplayMember = "NOMEMP"
                End With

            Case "REPARTIDOR"
                Dim objRep As New classRepartidores()
                With Me.txtUsuarioCodigo
                    .DataSource = objRep.tblRepartidoresActivos(GlobalEmpNit)
                    .ValueMember = "CODREP"
                    .DisplayMember = "DESREP"
                End With


        End Select




    End Sub
End Class

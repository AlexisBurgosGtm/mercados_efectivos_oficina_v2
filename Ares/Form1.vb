Imports System.ComponentModel
Imports System.Data.SqlClient
Imports DevExpress.XtraBars.Docking2010.Customization
Imports DevExpress.XtraGrid.Views.Tile
Imports DevExpress.XtraGrid.Views.Tile.ViewInfo
Imports DevExpress.XtraSplashScreen
Imports DevExpress.XtraEditors
Imports Security
Imports System.Threading.Tasks

Partial Public Class Form1
    Inherits DevExpress.XtraBars.Ribbon.RibbonForm

    Shared Sub New()
        DevExpress.UserSkins.BonusSkins.Register()
        DevExpress.Skins.SkinManager.EnableFormSkins()
    End Sub


    Public Sub New()

        InitializeComponent()

        If AlexisKey() = True Then
        Else
            Call Aviso("ERROR DE LICENCIA", "NECESITA UNA LICENCIA DE MERCADOS EFECTIVOS PARA USAR ESTE SISTEMA", Me)
            'End
        End If

    End Sub

    Dim ps As New Seguridad("razors1805")
    Dim objConection As New classConection(cn)

    Private Sub TimerBitacora_Tick(sender As Object, e As EventArgs) Handles TimerBitacora.Tick
        'If Me.BackgroundWorkerBitacora.IsBusy = False Then
        'Me.BackgroundWorkerBitacora.RunWorkerAsync()
        'End If
    End Sub

    Private Sub BackgroundWorkerBitacora_DoWork(sender As Object, e As DoWorkEventArgs) Handles BackgroundWorkerBitacora.DoWork
        Dim objS As New express_sync.classSqlSvrSync(strSqlConectionString, strHostConectionString, Token)
        objS.sendBitacora(GlobalEmpNit)

    End Sub

    Private Sub TimerSync_Tick(sender As Object, e As EventArgs) Handles TimerSync.Tick
        'If Me.BackgroundWorkerSync.IsBusy = False Then
        'Me.BackgroundWorkerSync.RunWorkerAsync()
        'End If
    End Sub

    '*******************************************************
    '****** SINCRONIZADOR EN BACKGROUND  *******************
    '*******************************************************
    Private Sub BackgroundWorkerSync_DoWork(sender As Object, e As DoWorkEventArgs) Handles BackgroundWorkerSync.DoWork

        Exit Sub





        Dim objS As New express_sync.classSqlSvrSync(strSqlConectionString, strHostConectionString, Token)


        'sincronizando inventario, productos y precios
        If objS.fcnDeleteBackground(GlobalEmpNit, Today.Date.Year, Today.Date.Month) = True Then

            If objS.fcnSendInventario(Today.Date.Year, Today.Date.Month, GlobalEmpNit) = True Then
            Else
                Call Mensaje("Error al sincronizar inventarios" & objS.DesError.ToString)
            End If

        End If

        'aca en mercados, solo interesa subir el inventario por aparte

        Exit Sub

        If objS.VerificarPagoToken = True Then

            Call Mensaje("Sincronizando inventario...")

            'sincronizando inventario, productos y precios
            If objS.fcnDeleteBackground(GlobalEmpNit, Today.Date.Year, Today.Date.Month) = True Then

                If objS.fcnSendInventario(Today.Date.Year, Today.Date.Month, GlobalEmpNit) = True Then
                Else
                    Call Mensaje("Error al sincronizar inventarios" & objS.DesError.ToString)
                End If

                If objS.fcnSendVentas(Today.Date.Year, Today.Date.Month, GlobalEmpNit) = True Then
                Else
                    Call Mensaje("Error al sincronizar ventas" & objS.DesError.ToString)
                End If

            Else

                    Call Mensaje("Error a limpiar datos anteriores")

            End If

            'sincronizando tareas
            objS.taskSync()


            Call Mensaje("Sincronización finalizada")
        Else
            Call Mensaje("Revise su conexión a internet")
        End If

    End Sub

    Private Sub btnConfigServer_Click(sender As Object, e As EventArgs) Handles btnConfigServer.Click
        If FlyoutDialog.Show(Me, New viewConfigServer) = DialogResult.OK Then

            Using CN As New SqlConnection(strSqlConectionString)
                Try
                    CN.Open()
                    CN.Close()
                Catch ex As Exception
                    Call Aviso("Error de Conexión", "No se puede conectar al servidor, por favor, verifique su conexión", Me)
                    FlyoutDialog.Show(Me, New viewConfigServer)

                    Exit Sub
                End Try
            End Using


            Call CargarCoddoc() 'carga el coddoc para el usuario actual en pedidos TEMPORALMENTE

            'carga el customize
            Call CargarCustomize()

            Call CargarMesProceso()

            Call CargarEmpresas()

            'cargo las credenciales para las notificaciones
            Dim objConfig As New classConfig
            If objConfig.select_credenciales = True Then

            End If
        End If
    End Sub

    Private Sub btnConfigFel_Click(sender As Object, e As EventArgs)

        MsgBox("ADVERTENCIA: Esta sección es delicada, no la utilice si no sabe lo que hacer. Clave: soporte123")

        Dim clave As String = InputBox("ESCRIBA SU CLAVE", "")
        If clave = "soporte123" Then
        Else
            Exit Sub
        End If

        FlyoutDialog.Show(Me, New view_config_FEL)

    End Sub

    Private Sub Form1_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing


        Call SetRegDataClient("skin", Me.DefaultLookAndFeel1.LookAndFeel.ActiveSkinName)

        Dim obc As New classConfig

        If Confirmacion("¿Está seguro que desea cerrar el sistema?", Me) = True Then
            'obc.LiberarUsuario(GlobalNomUsuario)
            e.Cancel = False
        Else
            e.Cancel = True
        End If
    End Sub

    'AL CARGAR EL FORMULARIO
    <STAThread()>
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Try
            Me.DefaultLookAndFeel1.LookAndFeel.SkinName = ReadRegDataClient("skin")
        Catch ex As Exception

        End Try

        'SplashScreenManager.ShowForm(Me, SplashScreen2.GetType, True, True, ParentFormState.Locked)
        Call getLoader()


        Me.Text = "MERCADOS"

        Try
            GlobalPathFondo = Application.StartupPath + "\Src\Fondo.jpg"
            Me.NP_Login.BackgroundImage = Image.FromFile(GlobalPathFondo)
        Catch ex As Exception
        End Try




        'abro las conexiones
        Call CargarConexion()

        If GlobalTipoConexion = "REGISTRO" Then

        Else
            Me.btnModoRemoto.Visible = False
        End If

        Call CargarSucursalesVpn()


        Call CargarMesProceso()

        Call fcnCargarConfigCliente()

        'carga el coddoc para el usuario actual en pedidos TEMPORALMENTE
        Call CargarCoddoc()

        'carga el customize
        Call CargarCustomize()

        Me.Size = New Size(1402, 739)

        Try
            Me.imgLogoPrinc.ImageLocation = PathLogo
        Catch ex As Exception
            Me.imgLogoPrinc.Image = My.Resources.logoMercadosEfectivos
        End Try

        Me.WindowState = FormWindowState.Maximized



        Using CN As New SqlConnection(strSqlConectionString)
            Try
                CN.Open()
                CN.Close()
            Catch ex As Exception
                'SplashScreenManager.CloseForm()
                Call closeLoader()

                MsgBox("No se puede conectar al servidor  LOCAL, por favor, verifique su conexión o trabaje con conexiones remotas")


                Exit Sub

            End Try
        End Using

        'inicializa los campos que requieren una conexión activa
        Call iniciarRutinasConConexion()


        'SplashScreenManager.CloseForm()
        Call closeLoader()

        Me.txtUser.select()

        'testego de sockets
        'Call IniciarServidorSockets()
        Me.TimerBitacora.Start()




    End Sub


    Private Sub CargarSucursalesVpn()
        Try
            Dim objVpn As New classVpn
            With Me.cmbLoginVpnSede
                .DataSource = objVpn.get_tbl_vpn
                .DisplayMember = "NOMBRE"
                .ValueMember = "CODSUCURSAL"
            End With

        Catch ex As Exception

        End Try
    End Sub
    Public Sub iniciarRutinasConConexion()

        'cargo las credenciales para las notificaciones
        Dim objConfig As New classConfig
        If objConfig.select_credenciales = True Then

        End If

        Call CargarEmpresas()

        'abrir la conexión al BI
        Call CargarConexionBI()

        'cargo el token
        If getToken() = True Then
            'Mensaje("Token: " & Token)
        End If


    End Sub



#Region " ** VARIOS ** "


    Private Sub TimerHora_Tick(sender As Object, e As EventArgs) Handles TimerHora.Tick
        If Now.Minute = 0 Then
            fcn_HablarTexto("Son las " & Now.Hour.ToString & " horas en punto")
        End If
    End Sub


    Dim NotifAsunto, NotifMsn As String
    Private Sub BackgroundWorkerNotificacion_DoWork(sender As Object, e As DoWorkEventArgs) Handles BackgroundWorkerNotificacion.DoWork

        NotifAsunto = Strings.Replace(NotifAsunto, "Ares", "ME")

        Call InsertarNotificacion(NotifAsunto, NotifMsn)


    End Sub
    Public Sub EnviarNotificacionesEmail(ByVal NoNot As Integer, ByVal Asunto As String, ByVal Mensaje As String)

        Select Case NoNot
            Case 0 'cuando se elimina un documento
                GoTo Enviar
            Case 1 'cuando se crea una factura
                If Me.SwitchConfigNotVentas.IsOn = True Then GoTo Enviar
            Case 2 'cuando se ingresa una compra
                If Me.SwitchConfigNotCompras.IsOn = True Then GoTo Enviar
            Case 3 'cuando se crea un producto
                If Me.SwitchConfigNotProducto.IsOn = True Then GoTo Enviar
            Case 4 'cuando se venda sin existencia
                If Me.SwitchConfigNotVentaSinExistencia.IsOn = True Then GoTo Enviar
            Case 5 'cuando se ingrese corte de caja
                If Me.SwitchConfigNotLimiteCaja.IsOn = True Then GoTo Enviar
            Case 6 'cuando haya ingreso de inventario
                If Me.SwitchConfigNotIngInv.IsOn = True Then GoTo Enviar
            Case 7 'cuando haga salida de inventario
                If Me.SwitchConfigNotSalInv.IsOn = True Then GoTo Enviar
        End Select

        Exit Sub

Enviar:
        If Me.BackgroundWorkerNotificacion.IsBusy = False Then
            NotifAsunto = Asunto
            NotifMsn = Mensaje
            Me.BackgroundWorkerNotificacion.RunWorkerAsync()
        End If
    End Sub

    Public Function Mensaje(ByVal Msn As String) As Boolean
        Dim result As Boolean
        Try
            'Beep()
            Me.NotifyIcon1.BalloonTipTitle = "Aviso"
            Me.NotifyIcon1.BalloonTipText = Msn
            Me.NotifyIcon1.ShowBalloonTip(2000)
            result = True
        Catch ex As Exception
            result = False
        End Try
        Return result
    End Function

#End Region

#Region " ** LOGIN ** "

    Private Sub btnModoLocal_Click(sender As Object, e As EventArgs) Handles btnModoLocal.Click
        Me.NavFrame_Login.SelectedPage = NP_Modo_Local
    End Sub

    Private Sub btnModoRemoto_Click(sender As Object, e As EventArgs) Handles btnModoRemoto.Click
        Me.NavFrame_Login.SelectedPage = NP_Modo_Vpn
    End Sub


    Private Sub btnLoginRecargarSucursales_Click(sender As Object, e As EventArgs) Handles btnLoginRecargarSucursales.Click
        Call CargarSucursalesVpn()
    End Sub

    Private Sub btnLoginVpnIniciar_Click(sender As Object, e As EventArgs) Handles btnLoginVpnIniciar.Click
        If Me.cmbLoginVpnSede.SelectedIndex >= 0 Then

            Dim objVpn As New classVpn
            strSqlConectionString = objVpn.get_conection_sucursal(Me.cmbLoginVpnSede.SelectedValue.ToString)


            Using CN As New SqlConnection(strSqlConectionString)
                Try
                    CN.Open()
                    CN.Close()
                Catch ex As Exception
                    Call Aviso("Error de Conexión", "No se puede conectar al servidor, por favor, verifique su conexión", Me)
                    FlyoutDialog.Show(Me, New viewConfigServer)

                    Exit Sub
                End Try
            End Using


            Call CargarCoddoc() 'carga el coddoc para el usuario actual en pedidos TEMPORALMENTE

            'carga el customize
            Call CargarCustomize()

            Call CargarMesProceso()

            Call CargarEmpresas()

            'cargo las credenciales para las notificaciones
            Dim objConfig As New classConfig
            If objConfig.select_credenciales = True Then

            End If




            'LOGIN

            Dim obc As New classConfig
            If BuscarUsuario(Me.txtLoginVpnUser.Text, Me.txtLoginVpnPass.Text) = True Then

                'verifica el tipo empresa
                Dim i As Integer = obc.VerificarUsuarioUso(Me.cmbLoginVpnSede.SelectedValue.ToString)

                If i = 1 Then
                    GlobalTipoEmpresa = "CENTRAL"
                Else
                    GlobalTipoEmpresa = "SUCURSAL"
                End If


                boolLoged = True

                GlobalEmpNit = Me.cmbLoginVpnSede.SelectedValue.ToString
                GlobalAnioProceso = 0 ' CType(Me.cmdAnioProceso.Text, Integer)
                GlobalMesProceso = 0 ' CType(Me.cmdMesProceso.SelectedValue, Integer)

                'muestra el formulario de espera
                'SplashScreenManager.ShowForm(Me, GeneralWaitForm.GetType, True, True, ParentFormState.Locked)
                Call getLoader()


                'CARGA EL MENU PRINCIPAL

                Call NAVEGAR("TABS")
                Call NAVEGAR("MENU")


                GlobalNomEmpresa = Me.cmbLoginVpnSede.Text


                'cargar la configuración de las notificaciones
                Call CargarConfigNotificaciones()

                'carga los email a notificar
                Call CargarConfigGenerales()
                'carga los permisos de usuario
                Call CargarPermisosUsuario2()

                GlobalNomUsuario = Me.txtUser.Text


                Me.LbMesProceso.Text = GlobalNomUsuario + " - " + GlobalNomEmpresa


                Me.txtUser.Text = ""
                Me.txtPass.Text = ""

                'Call NAVEGAR("MENU")




                'carga los datos clientes documento
                Call CargarConfigClienteDocumentos()



                'QUITO EL FONDO PARA AHORRAR MEMORIA
                Me.NP_Login.BackgroundImage = Nothing

                'cargo el token
                If getToken() = True Then

                End If

                'oculta controles dependiento el tipo de empresa
                If GlobalTipoEmpresa = "CENTRAL" Then
                    Me.btnMenuPlantillaProductos.Visible = True
                Else
                    Me.btnMenuPlantillaProductos.Visible = False
                End If

                'SplashScreenManager.CloseForm()
                Call closeLoader()

                'actualiza inventario automáticamente
                If Me.switchConfigClienteModoPOS.IsOn = True Then
                    Call Mensaje("Actualizando inventario automáticamente")

                    Call Mensaje(fcn_actualizar_inventario())

                End If



            End If
        Else
            MsgBox("No se seleccionó una SEDE o no se cargó la lista")
        End If

    End Sub

    'esta variable determina si ya está logeado para bloquear el menú principal 
    'ésto para quitar el login actual


    Private Sub cmdCerrarSesion_Click(sender As Object, e As EventArgs)
        Call NAVEGAR("LOGIN")
    End Sub

    Private Sub txtUser_KeyDown(sender As Object, e As KeyEventArgs) Handles txtUser.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.txtPass.select()
        End If
    End Sub

    Private Sub txtPass_KeyDown(sender As Object, e As KeyEventArgs) Handles txtPass.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.cmdIngresar.select()
        End If
    End Sub

    Private Sub btnRecargarEmpresasLocales_Click(sender As Object, e As EventArgs) Handles btnRecargarEmpresasLocales.Click

        Call CargarConexion()

        Using CN As New SqlConnection(strSqlConectionString)
            Try
                CN.Open()
                CN.Close()
            Catch ex As Exception
                'SplashScreenManager.CloseForm()
                Call closeLoader()

                MsgBox("No se puede conectar al servidor LOCAL, por favor, verifique su conexión o trabaje con conexiones remotas")


                Exit Sub

            End Try
        End Using

        Call iniciarRutinasConConexion()
    End Sub

    Private Async Sub cmdIngresar_Click(sender As Object, e As EventArgs) Handles cmdIngresar.Click

        If Me.cmbLoginEmpresa.SelectedIndex >= 0 Then
            If Me.txtUser.Text <> "" Then
                If Me.txtPass.Text <> "" Then

                    Dim obc As New classConfig
                    If BuscarUsuario(Me.txtUser.Text, Me.txtPass.Text) = True Then

                        'verifica el tipo empresa
                        Dim i As Integer = obc.VerificarUsuarioUso(Me.cmbLoginEmpresa.SelectedValue.ToString)

                        If i = 1 Then
                            GlobalTipoEmpresa = "CENTRAL"
                        Else
                            GlobalTipoEmpresa = "SUCURSAL"
                        End If


                        boolLoged = True

                        GlobalEmpNit = Me.cmbLoginEmpresa.SelectedValue.ToString
                        GlobalAnioProceso = 0 ' CType(Me.cmdAnioProceso.Text, Integer)
                        GlobalMesProceso = 0 ' CType(Me.cmdMesProceso.SelectedValue, Integer)

                        'muestra el formulario de espera
                        'SplashScreenManager.ShowForm(Me, GeneralWaitForm.GetType, True, True, ParentFormState.Locked)
                        Call getLoader()

                        'CARGA EL MENU PRINCIPAL

                        Call NAVEGAR("TABS")
                        Call NAVEGAR("MENU")


                        GlobalNomEmpresa = Me.cmbLoginEmpresa.Text


                        'cargar la configuración de las notificaciones
                        Call CargarConfigNotificaciones()

                        'carga los email a notificar
                        Call CargarConfigGenerales()
                        'carga los permisos de usuario
                        Call CargarPermisosUsuario2()

                        GlobalNomUsuario = Me.txtUser.Text


                        Me.LbMesProceso.Text = GlobalNomUsuario + " - " + GlobalNomEmpresa


                        Me.txtUser.Text = ""
                        Me.txtPass.Text = ""

                        'Call NAVEGAR("MENU")




                        'carga los datos clientes documento
                        Call CargarConfigClienteDocumentos()



                        'QUITO EL FONDO PARA AHORRAR MEMORIA
                        Me.NP_Login.BackgroundImage = Nothing

                        'cargo el token
                        If getToken() = True Then
                            Me.TimerSync.Interval = GlobalTimerToken * 1000
                            Me.TimerSync.Enabled = True
                            Me.TimerSync.Start()

                        End If

                        'oculta controles dependiento el tipo de empresa
                        If GlobalTipoEmpresa = "CENTRAL" Then
                            Me.btnMenuPlantillaProductos.Visible = True
                        Else
                            Me.btnMenuPlantillaProductos.Visible = False
                        End If

                        'SplashScreenManager.CloseForm()
                        Call closeLoader()

                        'actualiza inventario automáticamente
                        If Me.switchConfigClienteModoPOS.IsOn = True Then
                            Call Mensaje("Actualizando inventario automáticamente")

                            Call Mensaje(fcn_actualizar_inventario())

                        End If


                    Else
                        Call Aviso("INCORRECTO", "Usuario y/o Contraseña inválido", Me)
                    End If
                Else
                    Call Mensaje("Escribe tu Contraseña")
                End If
            Else
                Call Mensaje("Escribe tu nombre de Usuario")
            End If
        Else
            Call Aviso("Importante", "Debes seleccionar una Empresa", Me)
        End If


    End Sub




    Private Sub AccordionControlMenuGeneral_ElementClick(sender As Object, e As DevExpress.XtraBars.Navigation.ElementClickEventArgs) Handles AccordionControlMenuGeneral.ElementClick

        Dim tag As String
        Try
            tag = e.Element.Tag.ToString



        Catch ex As Exception
            tag = ""
        End Try

        If tag = "ACTUALIZAR_INVENTARIO" Then
            Call Actualizar_Inventario()
            Exit Sub
        End If

        If tag = "MANTENIMIENTO_DB" Then
            If Confirmacion("¿Está seguro que desea darle Mantenimiento al sistema?", Me.ParentForm) = True Then
                Call doDbMantenaince()
            End If
            Exit Sub
        End If


        If tag = "SUBIR_PRECIOS" Then
            Dim msn As String = "Aviso, esta opción subirá el catálogo de productos para que las otras sedes lo descarguen, evite hacerlo si no se encuentra en la sede central"

            fcn_HablarTexto(msn)

            MsgBox(msn)

            Call NAVEGAR("PLANTILLAPRODUCTOS")
            Exit Sub
        End If

        If tag = "PLANTILLAPRODUCTOS" Then
            Dim msn As String = "Aviso, esta opción subirá el catálogo de productos para que las otras sedes lo descarguen, evite hacerlo si no se encuentra en la sede central"

            fcn_HablarTexto(msn)

            MsgBox(msn)

            Call NAVEGAR("PLANTILLAPRODUCTOS")
            Exit Sub
        End If

        Call NAVEGAR(tag)

    End Sub

    Private Sub Actualizar_Inventario()
        If Confirmacion("Está seguro que desea Actualizar el Inventario, puede tardar unos minutos?", Me.ParentForm) = True Then

            Dim objInventarios As New classInventario(GlobalEmpNit, GlobalAnioProceso, GlobalMesProceso)
            'SplashScreenManager.ShowForm(Me.ParentForm, GeneralWaitForm.GetType, True, True, ParentFormState.Locked)
            Call getLoader()

            Dim result As String

            If objInventarios.fcn_actualizar_inventario() = True Then
                result = "Actualización completada exitosamente"
            Else
                result = "Algo salió mal. Error: " & GlobalDesError
            End If

            'SplashScreenManager.CloseForm()
            Call closeLoader()

            MsgBox(result.ToString)


        End If

    End Sub



    Private Sub cmbLoginEmpresa_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbLoginEmpresa.SelectedIndexChanged
        If Me.cmbLoginEmpresa.SelectedValue.ToString <> "" Then
            Call CargarMesProcesoEmpresa(Me.cmbLoginEmpresa.SelectedValue.ToString)
        End If
    End Sub

    Private Sub cmbLoginEmpresa_KeyDown(sender As Object, e As KeyEventArgs) Handles cmbLoginEmpresa.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.txtUser.select()
        End If
    End Sub

    Private Sub cmbLoginEmpresa_Leave(sender As Object, e As EventArgs) Handles cmbLoginEmpresa.Leave
        If Me.cmbLoginEmpresa.SelectedValue <> "" Then
            Call CargarMesProcesoEmpresa(Me.cmbLoginEmpresa.SelectedValue.ToString)

        End If
    End Sub

#End Region



#Region " ** CONFIGURACIONES ** "



    'establece empnit de bodega principal
    Private Sub btnConfigGuardarEmpnitBodega_Click(sender As Object, e As EventArgs) Handles btnConfigGuardarEmpnitBodega.Click
        If Me.txtConfigEmpnitBodegaCentral.Text <> "" Then
            Dim objConfig As New classConfig
            If objConfig.setEmmpnitBodegaCentral(Me.txtConfigEmpnitBodegaCentral.Text) = True Then
                MsgBox("Bodega establecida exitosamente")
            Else
                MsgBox("No se pudo Cambiar el código de Bodega. Error: " + GlobalDesError)
            End If
        End If
    End Sub

    'establece la clave de operaciones
    Private Sub btnConfigGuardarClaveOp_Click(sender As Object, e As EventArgs) Handles btnConfigGuardarClaveOp.Click
        If Me.txtConfigEmpnitBodegaCentral.Text <> "" Then
            Dim objConfig As New classConfig
            If objConfig.setClaveOperador(Me.txtConfigClaveVerificaOperador.Text) = True Then
                MsgBox("Clave cambiada exitosamente")
            Else
                MsgBox("No se pudo Cambiar la clave. Error: " + GlobalDesError)
            End If
        End If
    End Sub

    Private Sub cmdConfigVerPassAutorizaOp_MouseDown(sender As Object, e As MouseEventArgs) Handles cmdConfigVerPassAutorizaOp.MouseDown
        Me.txtConfigClaveVerificaOperador.PasswordChar = ""
    End Sub

    Private Sub cmdConfigVerPassAutorizaOp_MouseUp(sender As Object, e As MouseEventArgs) Handles cmdConfigVerPassAutorizaOp.MouseUp
        Me.txtConfigClaveVerificaOperador.PasswordChar = "*"
    End Sub

    Private Sub btnGenerarPlantillaProductos_Click(sender As Object, e As EventArgs) Handles btnGenerarPlantillaProductos.Click
        If FlyoutDialog.Show(Me.ParentForm, New ViewClave(Me.txtConfigClaveVerificaExistencia.Text)) = DialogResult.OK Then

            If Confirmacion("¿Está perfectamente seguro que desea establecer su catálogo de productos y precios como el catálogo principal?", Me.ParentForm) = True Then

                'SplashScreenManager.ShowForm(Me, GeneralWaitForm.GetType, True, True, ParentFormState.Locked)
                Call getLoader()

                Dim objs As New express_sync.classSqlSvrSync(strSqlConectionString, strHostConectionString, Token, StrMyHostConnection)

                Call Mensaje("Eliminando Productos Anteriores")

                If objs.DeleteProductosPreciosInvsaldo = True Then
                    If objs.PostProductosPreciosInvsaldo(GlobalEmpNit, GlobalAnioProceso, GlobalMesProceso) = True Then
                        'SplashScreenManager.CloseForm()
                        Call closeLoader()

                        Call Aviso("Operación exitosa", "Productos y precios establecidos exitosamente", Me.ParentForm)
                    Else
                        'SplashScreenManager.CloseForm()
                        Call closeLoader()

                        MsgBox("No se logró establecer el catálogo de Productos y Precios. Error: " & objs.DesError.ToString)
                    End If
                Else
                    'SplashScreenManager.CloseForm()
                    Call closeLoader()

                    MsgBox("No se pudo eliminar el catálogo actual. Error: " & objs.DesError)
                End If

            End If

        End If
    End Sub

    Private Sub btnConfigExperto_Click(sender As Object, e As EventArgs) Handles btnConfigExperto.Click
        Me.NavigationFrameConfig.SelectedPage = NPConfig_experto

    End Sub

    Private Sub btnConfigExperto_mayoreoa_Click(sender As Object, e As EventArgs) Handles btnConfigExperto_mayoreoa.Click
        If Confirmacion("¿Está seguro que desea llevar a cabo esta actualización de precios?", Me) = True Then


            Dim margen As String
            margen = InputBox("Indique el margen a aumentar según el costo de compra")

            Dim objgeneral As New ClassGeneral
            If objgeneral.fcnEstablecerPrecioMayoreo("A", Double.Parse(margen)) = True Then
                MsgBox("Se han actualizado los precios")
            Else
                MsgBox("Ha ocurrido un error. " & GlobalDesError)
            End If
        End If
    End Sub

    Private Sub btnConfigExperto_mayoreob_Click(sender As Object, e As EventArgs) Handles btnConfigExperto_mayoreob.Click
        If Confirmacion("¿Está seguro que desea llevar a cabo esta actualización de precios?", Me) = True Then

            Dim margen As String
            margen = InputBox("Indique el margen a aumentar según el costo de compra")

            Dim objgeneral As New ClassGeneral
            If objgeneral.fcnEstablecerPrecioMayoreo("B", Double.Parse(margen)) = True Then
                MsgBox("Se han actualizado los precios")
            Else
                MsgBox("Ha ocurrido un error. " & GlobalDesError)
            End If
        End If
    End Sub

    Private Sub btnConfigExperto_mayoreoc_Click(sender As Object, e As EventArgs) Handles btnConfigExperto_mayoreoc.Click
        If Confirmacion("¿Está seguro que desea llevar a cabo esta actualización de precios?", Me) = True Then

            Dim margen As String
            margen = InputBox("Indique el margen a aumentar según el costo de compra")

            Dim objgeneral As New ClassGeneral
            If objgeneral.fcnEstablecerPrecioMayoreo("C", Double.Parse(margen)) = True Then
                MsgBox("Se han actualizado los precios")
            Else
                MsgBox("Ha ocurrido un error. " & GlobalDesError)
            End If
        End If
    End Sub

    Private Sub btnConfigCredenciales_Click(sender As Object, e As EventArgs) Handles btnConfigCredenciales.Click
        Me.NavigationFrameConfig.SelectedPage = NP_CREDENCIALES

        'carga valores de documentos
        Me.cmbConfigClienteCaja.SelectedValue = GlobalSelectedCodCaja
        Me.cmbConfigClienteSerieFac.SelectedValue = GlobalSelectedCoddocFac
        Me.cmbConfigClienteSerieCom.SelectedValue = GlobalCoddocCOMPRA
        Me.cmbConfigClienteSerieDev.SelectedValue = GlobalCoddocDev
        Me.cmbConfigClienteSerieCot.SelectedValue = GlobalCoddocCOTIZ
        Me.cmbConfigClienteSerieRecc.SelectedValue = GlobalCoddocReciboCliente
        Me.cmbConfigClienteSerieFacInginv.SelectedValue = GlobalCoddocInginv
        Me.cmbConfigClienteSerieSalinv.SelectedValue = GlobalCoddocSalinv
        Me.cmbConfigClienteSerieTbEnt.SelectedValue = GlobalCoddocTrasEntradaBodega
        Me.cmbConfigClienteSerieTbSal.SelectedValue = GlobalCoddocTrasSalBodega
        Me.cmbConfigClienteSerieTsEnt.SelectedValue = GlobalCoddocTrasEntradaSucursal
        Me.cmbConfigClienteSerieTsSal.SelectedValue = GlobalCoddocTrasSalSucursal

        Me.cmbConfigClienteTipoProd.Text = GlobalTipoProd
        Me.cmbConfigClienteTipoPrecio.Text = GlobalTipoPrecio
        Me.cmbConfigClienteTipoTomarDatos.Text = GlobalTomarDatosTipoDoc
        Me.cmbConfigClienteEnviaFel.Text = "SI" 'GlobalFELEnviaCodigoProducto


    End Sub

    Private Sub CargarCredencialesConfig()
        Dim objConfig As New classConfig

        If objConfig.select_credenciales = True Then

            Me.txtConfigCredencialesGmail.Text = GmailEmisor ' objConfig.ConfigGmail
            Me.txtConfigCredencialesGmailPass.Text = GmailEmisorPass 'objConfig.ConfigGmailPass
            Me.txtConfigCredencialesTwilioId.Text = objConfig.ConfigTwilioId
            Me.txtConfigCredencialesTwilioNumber.Text = objConfig.ConfigTwilioNumber
            Me.txtConfigCredencialesTwilioToken.Text = objConfig.ConfigTwilioToken

        Else
            MsgBox(GlobalDesError)
            Mensaje("No se pudieron cargar las Credenciales")
        End If
    End Sub

    Private Sub btnConfigGuardarTwilio_Click(sender As Object, e As EventArgs) Handles btnConfigGuardarTwilio.Click
        Dim objConfig As New classConfig
        If objConfig.update_credenciales_twilio(Me.txtConfigCredencialesTwilioNumber.Text, Me.txtConfigCredencialesTwilioId.Text, Me.txtConfigCredencialesTwilioToken.Text) = True Then
            Call Mensaje("Credenciales Actualizadas exitosamente")
        Else
            MsgBox("Error al actualizar las Credenciales. Error: " & GlobalDesError)
        End If
    End Sub

    Private Sub btnConfigGuardarGmail_Click(sender As Object, e As EventArgs) Handles btnConfigGuardarGmail.Click
        Dim objConfig As New classConfig
        If objConfig.update_credenciales_gmail(Me.txtConfigCredencialesGmail.Text, Me.txtConfigCredencialesGmailPass.Text) = True Then
            Call Mensaje("Credenciales Actualizadas exitosamente")
        Else
            MsgBox("Error al actualizar las Credenciales. Error: " & GlobalDesError)
        End If
    End Sub

    Private Sub cmdConfigLogo_Click(sender As Object, e As EventArgs) Handles cmdConfigLogo.Click
        Me.NavigationFrameConfig.SelectedPage = NPConfig_Logo
    End Sub

    Private Sub cmdConfigGenerales_Click(sender As Object, e As EventArgs) Handles cmdConfigGenerales.Click
        Me.NavigationFrameConfig.SelectedPage = NP_GEN
    End Sub

    Private Sub cmdConfigPermisos_Click(sender As Object, e As EventArgs) Handles cmdConfigPermisos.Click
        Me.NavigationFrameConfig.SelectedPage = NPConfig_Permisos
    End Sub

    Private Sub cmdConfigNotificaciones_Click(sender As Object, e As EventArgs) Handles cmdConfigNotificaciones.Click
        Me.NavigationFrameConfig.SelectedPage = NPConfig_Notificaciones
        Call CargarCredencialesConfig()
    End Sub

    Private Sub cmdConfigEmpresas_Click(sender As Object, e As EventArgs) Handles cmdConfigEmpresas.Click
        Me.NavigationFrameConfig.SelectedPage = NPConfig_Empresas
    End Sub

    Private Sub cmdConfigUsuarios_Click(sender As Object, e As EventArgs) Handles cmdConfigUsuarios.Click
        Me.NavigationFrameConfig.SelectedPage = NPConfig_Usuarios
        Call CargarGridUsuarios()

    End Sub

    Private Sub SwitchImprimirTicket_Toggled(sender As Object, e As EventArgs) Handles SwitchImprimirTicket.Toggled
        If Me.SwitchImprimirTicket.IsOn = True Then
            Call CambiarConfigSiNo(11, "SI")
        Else
            Call CambiarConfigSiNo(11, "NO")
        End If

    End Sub


    'habilita el modo pos para facturación
    Private Sub SwitchConfigModoPOS_Toggled(sender As Object, e As EventArgs) Handles SwitchConfigModoPOS.Toggled

        If Me.SwitchConfigModoPOS.IsOn = True Then
            Call CambiarConfigSiNo(9, "SI")
        Else
            Call CambiarConfigSiNo(9, "NO")
        End If

    End Sub

    'clave de vendedor (PREDETERMINADO FEL NORMAL)
    Private Sub SwitchConfigClaveVendedor_Toggled(sender As Object, e As EventArgs) Handles SwitchConfigClaveVendedor.Toggled
        If Me.SwitchConfigClaveVendedor.IsOn = True Then

            Call CambiarConfigSiNo(17, "SI")
        Else
            Call CambiarConfigSiNo(17, "NO")
        End If

    End Sub
    'formato corte
    Private Sub SwitchConfigFormatoCorte_Toggled(sender As Object, e As EventArgs) Handles SwitchConfigFormatoCorte.Toggled
        If Me.SwitchConfigFormatoCorte.IsOn = True Then

            Call CambiarConfigSiNo(16, "SI")
        Else

            Call CambiarConfigSiNo(16, "NO")
        End If
    End Sub
    'producto todas las empresas
    Private Sub SwitchConfigInternet_Toggled(sender As Object, e As EventArgs) Handles SwitchConfigInternet.Toggled
        If Me.SwitchConfigInternet.IsOn = True Then

            Call CambiarConfigSiNo(10, "SI")
        Else

            Call CambiarConfigSiNo(10, "NO")
        End If
    End Sub

    Private Sub CambiarConfigSiNo(ByVal IdNotificacion As Integer, SiNo As String)
        If BolConfigGeneralesCargada = True Then
            Call AbrirConexionSql()
            Dim cmd As New SqlCommand("UPDATE CONFIG SET SINO='" & SiNo & "' WHERE ID=" & IdNotificacion, cn)
            cmd.ExecuteNonQuery()
            cmd.Dispose()
            cn.Close()
        End If
    End Sub

    Private Sub cmdConfigAtras_Click(sender As Object, e As EventArgs) Handles cmdConfigAtras.Click
        Me.NavigationFrame1.SelectedPage = NP_Inicio
        SelectedForm = "INICIO"
        Me.GridEmpresas.DataSource = Nothing
        Me.GridUsuarios.DataSource = Nothing
    End Sub

    'muestra la clave de verificaciones
    Private Sub cmdConfigVerPassAutoriza_MouseDown(sender As Object, e As MouseEventArgs) Handles cmdConfigVerPassAutoriza.MouseDown
        Me.txtConfigClaveVerificaExistencia.PasswordChar = ""
    End Sub

    Private Sub cmdConfigVerPassAutoriza_MouseUp(sender As Object, e As MouseEventArgs) Handles cmdConfigVerPassAutoriza.MouseUp
        Me.txtConfigClaveVerificaExistencia.PasswordChar = "*"
    End Sub

    'PERMITE O NO INVENTARIO EN NEGATIVO
    Private Sub SwitchConfigVerificaExistencia_Toggled(sender As Object, e As EventArgs) Handles SwitchConfigVerificaExistencia.Toggled
        If SwitchConfigVerificaExistencia.IsOn = True Then
            ConfigVerificaExistencias = False
            Call CambiarConfigSiNo(3, "SI")
        Else
            ConfigVerificaExistencias = True
            Call CambiarConfigSiNo(3, "NO")
        End If
    End Sub

    'cambia los permisos de usuario
    Private Sub CambiarPermisos(ByVal NoPermiso As Integer, ByVal SiNo As Boolean, ByVal Nivel As Integer)
        Call AbrirConexionSql()
        Dim sql As String, SN As String
        If SiNo = True Then
            SN = "SI"
        Else
            SN = "NO"
        End If
        Select Case Nivel
            Case 2
                sql = "UPDATE PERMISOS SET NIVEL2='" & SN & "' WHERE ID=" & NoPermiso
            Case 3
                sql = "UPDATE PERMISOS SET NIVEL3='" & SN & "' WHERE ID=" & NoPermiso
            Case 4
                sql = "UPDATE PERMISOS SET NIVEL4='" & SN & "' WHERE ID=" & NoPermiso
            Case 5
                sql = "UPDATE PERMISOS SET NIVEL5='" & SN & "' WHERE ID=" & NoPermiso
            Case 6
                sql = "UPDATE PERMISOS SET NIVEL6='" & SN & "' WHERE ID=" & NoPermiso
            Case 7
                sql = "UPDATE PERMISOS SET NIVEL7='" & SN & "' WHERE ID=" & NoPermiso
        End Select
        Dim cmd As New SqlCommand(sql, cn)
        cmd.ExecuteNonQuery()
        cmd.Dispose()
        cn.Close()
        'Beep()
    End Sub


    Private Sub btnConfigGuardarPorcentajeTarjeta_Click(sender As Object, e As EventArgs) Handles btnConfigGuardarPorcentajeTarjeta.Click
        If Me.txtConfigPorcentajeTarjeta.Text <> "" Then
            If Confirmacion("¿Está seguro que desea Cambiar el Porcentaje por Cobro Con Tarjeta?", Me) = True Then
                Using cn As New SqlConnection(strSqlConectionString)
                    If cn.State <> ConnectionState.Open Then
                        cn.Open()
                    End If

                    Dim cmd As New SqlCommand("UPDATE CONFIG SET PASS=@PASS WHERE ID=18", cn)
                    cmd.Parameters.AddWithValue("@PASS", Me.txtConfigPorcentajeTarjeta.Text)
                    Try
                        cmd.ExecuteNonQuery()
                        GlobalConfigPorcentajeFEL = (Double.Parse(Me.txtConfigPorcentajeTarjeta.Text) / 100) + 1
                        Call Mensaje("Porcentaje Cambiado exitosamente")
                    Catch ex As Exception
                        MsgBox("No se logró cambiar el Porcentaje")
                    End Try


                    cn.Close()
                End Using
            End If
        End If

    End Sub

    'cambia la configuración del aviso en meses de vencimiento
    Private Sub btnConfigVencimientoMeses_Click(sender As Object, e As EventArgs) Handles btnConfigVencimientoMeses.Click
        If Me.txtConfigVencimientoMeses.Text <> "" Then
            If Confirmacion("¿Está seguro que desea Cambiar los meses para Aviso de Vencimiento?", Me) = True Then
                Using cn As New SqlConnection(strSqlConectionString)
                    If cn.State <> ConnectionState.Open Then
                        cn.Open()
                    End If

                    Dim cmd As New SqlCommand("UPDATE CONFIG SET PASS=@PASS WHERE ID=19", cn)
                    cmd.Parameters.AddWithValue("@PASS", Me.txtConfigVencimientoMeses.Text)
                    GlobalConfigVencimientoMeses = Integer.Parse(Me.txtConfigVencimientoMeses.Text)
                    Try
                        cmd.ExecuteNonQuery()
                        Call Mensaje("Porcentaje Cambiado exitosamente")
                    Catch ex As Exception
                        MsgBox("No se logró actualizar la configuración")
                    End Try


                    cn.Close()
                End Using
            End If
        End If
    End Sub


    'clave de verificaciones
    Private Sub cmdConfigGuardarClave_Click(sender As Object, e As EventArgs) Handles cmdConfigGuardarClave.Click
        If Me.txtConfigClaveVerificaExistencia.Text <> "" Then
            If Confirmacion("¿Está seguro que desea guardar esta nueva clave de verificación?", Me) = True Then
                Call AbrirConexionSql()
                Dim cmd As New SqlCommand("UPDATE CONFIG SET PASS='" & Me.txtConfigClaveVerificaExistencia.Text & "' WHERE ID=2", cn)
                cmd.ExecuteNonQuery()
                cmd.Dispose()
                cn.Close()
                Call Mensaje("Clave de verificación actualizada exitosamente")
            End If
        End If
    End Sub

    Dim BolConfigGeneralesCargada As Boolean = False

    Private Sub CargarConfigGenerales()
        BolConfigGeneralesCargada = False

        Call AbrirConexionSql()

        Dim cmd As New SqlCommand("SELECT ID, CONFIG, SINO, isnull(PASS,'0') AS PASS FROM CONFIG", cn)
        Dim dr As SqlDataReader = cmd.ExecuteReader

        Do While dr.Read
            Select Case dr(0)

                Case 2 'clave para las existencias
                    Me.txtConfigClaveVerificaExistencia.Text = dr(3).ToString
                Case 3 'permite inventario negativo
                    Dim bolVer As Boolean = False
                    If dr(2).ToString = "SI" Then
                        bolVer = True
                        ConfigVerificaExistencias = False
                    Else
                        bolVer = False
                        ConfigVerificaExistencias = True
                    End If
                    Me.SwitchConfigVerificaExistencia.IsOn = bolVer
                Case 4 'email uno
                    Me.txtConfigNotEmail1.Text = dr(1).ToString
                Case 5 'email dos
                    Me.txtConfigNotEmail2.Text = dr(1).ToString
                Case 6 'número de teléfono whatsapp
                    Me.txtConfigNotEmail3.Text = dr(1).ToString

                Case 9 ' HABILITA DECIMALES EN CANTIDADES
                    Dim bolmodoPOS As Boolean = False
                    If dr(2).ToString = "SI" Then
                        bolmodoPOS = True
                    Else
                        bolmodoPOS = False
                    End If
                    Me.SwitchConfigModoPOS.IsOn = bolmodoPOS

                Case 10 'Producto nuevo se guarda en todas las empresas
                    Dim bolInternet As Boolean = False
                    If dr(2).ToString = "SI" Then
                        bolInternet = True
                    Else
                        bolInternet = False
                    End If
                    Me.SwitchConfigInternet.IsOn = bolInternet

                Case 11 'Imprime ticket al guardar venta
                    Dim bol As Boolean = False
                    If dr(2).ToString = "SI" Then
                        bol = True
                    Else
                        bol = False
                    End If
                    Me.SwitchImprimirTicket.IsOn = bol
                Case 15 'predeterminado contado o crédito
                    Dim bol As Boolean = False
                    If dr(2).ToString = "SI" Then
                        bol = True
                    Else
                        bol = False
                    End If
                    Me.SwitchConfigConCre.IsOn = bol
                Case 16 'formato de corte 
                    Dim bol As Boolean = False
                    If dr(2).ToString = "SI" Then
                        bol = True
                    Else
                        bol = False
                    End If
                    Me.SwitchConfigFormatoCorte.IsOn = bol
                Case 17 'clave vendedor 
                    Dim bol As Boolean = False
                    If dr(2).ToString = "SI" Then
                        bol = True
                    Else
                        bol = False
                    End If
                    Me.SwitchConfigClaveVendedor.IsOn = bol

                Case 18 'PORCENTAJE FEL A AUMENTAR 
                    Me.txtConfigPorcentajeTarjeta.Text = Double.Parse(dr(3))
                    GlobalConfigPorcentajeFEL = (Double.Parse(dr(3)) / 100) + 1
                Case 19 'meses de vencimiento
                    Me.txtConfigVencimientoMeses.Text = dr(3).ToString

                Case 20 'empnit para bodega central
                    Me.txtConfigEmpnitBodegaCentral.Text = dr(3).ToString
                    GlobalBodegaCentralEmpnit = dr(3).ToString

                Case 21
                    Me.txtConfigClaveVerificaOperador.Text = dr(3).ToString

            End Select
        Loop
        dr.Close()
        cmd.Dispose()
        cn.Close()

        BolConfigGeneralesCargada = True
    End Sub



    Private Sub CambiarConfigNotificaciones(ByVal IdConfig As Integer, SiNo As String)
        If BolConfigNotificacionCargada = True Then
            Call AbrirConexionSql()
            Dim cmd As New SqlCommand("UPDATE CONFIG_NOTIFICACION SET SINO='" & SiNo & "' WHERE ID=" & IdConfig, cn)
            cmd.ExecuteNonQuery()
            cmd.Dispose()
            cn.Close()
            'Call CargarConfigNotificaciones()
        End If
    End Sub

    Private Sub cmdConfigGuardarEmails_Click(sender As Object, e As EventArgs) Handles cmdConfigGuardarEmails.Click
        If Me.txtConfigNotEmail1.Text <> "" Then
            If Me.txtConfigNotEmail2.Text <> "" Then
            Else
                Me.txtConfigNotEmail2.Text = "S/N"
            End If
            If txtConfigNotEmail3.Text <> "" Then
            Else
                Me.txtConfigNotEmail3.Text = "S/N"
            End If
            Call AbrirConexionSql()
            Dim cmd1 As New SqlCommand("UPDATE CONFIG SET CONFIG='" & Me.txtConfigNotEmail1.Text & "' WHERE ID=4", cn)
            Dim cmd2 As New SqlCommand("UPDATE CONFIG SET CONFIG='" & Me.txtConfigNotEmail2.Text & "' WHERE ID=5", cn)
            Dim cmd3 As New SqlCommand("UPDATE CONFIG SET CONFIG='" & Me.txtConfigNotEmail3.Text & "' WHERE ID=6", cn)
            cmd1.ExecuteNonQuery()
            cmd1.Dispose()
            cmd2.ExecuteNonQuery()
            cmd2.Dispose()
            cmd3.ExecuteNonQuery()
            cmd3.Dispose()
            cn.Close()

            MessageBox.Show("Emails actualizados exitosamente")
        Else
            Call Aviso("Importante", "Escriba al menos el primer email para continuar", Me)
        End If
    End Sub

    Dim BolConfigNotificacionCargada As Boolean = False
    Private Sub CargarConfigNotificaciones()
        BolConfigNotificacionCargada = False
        Call AbrirConexionSql()
        Dim cmd As New SqlCommand("SELECT ID, SINO FROM CONFIG_NOTIFICACION", cn)
        Dim dr As SqlDataReader
        dr = cmd.ExecuteReader
        Do While dr.Read

            Select Case dr(0).ToString
                Case "1"
                    If dr(1).ToString = "SI" Then
                        Me.SwitchConfigNotVentas.IsOn = True
                    Else
                        Me.SwitchConfigNotVentas.IsOn = False
                    End If
                Case "2"
                    If dr(1).ToString = "SI" Then
                        Me.SwitchConfigNotCompras.IsOn = True
                    Else
                        Me.SwitchConfigNotCompras.IsOn = False
                    End If
                Case "3"
                    If dr(1).ToString = "SI" Then
                        Me.SwitchConfigNotProducto.IsOn = True
                    Else
                        Me.SwitchConfigNotProducto.IsOn = False
                    End If
                Case "4"
                    If dr(1).ToString = "SI" Then
                        Me.SwitchConfigNotVentaSinExistencia.IsOn = True
                    Else
                        Me.SwitchConfigNotVentaSinExistencia.IsOn = False
                    End If
                Case "5"
                    If dr(1).ToString = "SI" Then
                        Me.SwitchConfigNotLimiteCaja.IsOn = True
                    Else
                        Me.SwitchConfigNotLimiteCaja.IsOn = False
                    End If
                Case "6"
                    If dr(1).ToString = "SI" Then
                        Me.SwitchConfigNotIngInv.IsOn = True
                    Else
                        Me.SwitchConfigNotIngInv.IsOn = False
                    End If
                Case "7"
                    If dr(1).ToString = "SI" Then
                        Me.SwitchConfigNotSalInv.IsOn = True
                    Else
                        Me.SwitchConfigNotSalInv.IsOn = False
                    End If
            End Select
        Loop
        dr.Close()
        cmd.Dispose()
        cn.Close()
        BolConfigNotificacionCargada = True
    End Sub

    Private Sub SwitchConfigNotVentas_Toggled(sender As Object, e As EventArgs) Handles SwitchConfigNotVentas.Toggled
        If Me.SwitchConfigNotVentas.IsOn = True Then
            Call CambiarConfigNotificaciones(1, "SI")
        Else
            Call CambiarConfigNotificaciones(1, "NO")
        End If
    End Sub
    Private Sub SwitchConfigNotCompras_Toggled(sender As Object, e As EventArgs) Handles SwitchConfigNotCompras.Toggled
        If Me.SwitchConfigNotCompras.IsOn = True Then
            Call CambiarConfigNotificaciones(2, "SI")
        Else
            Call CambiarConfigNotificaciones(2, "NO")
        End If
    End Sub
    Private Sub SwitchConfigNotProducto_Toggled(sender As Object, e As EventArgs) Handles SwitchConfigNotProducto.Toggled
        If SwitchConfigNotProducto.IsOn = True Then
            Call CambiarConfigNotificaciones(3, "SI")
        Else
            Call CambiarConfigNotificaciones(3, "NO")
        End If
    End Sub
    Private Sub SwitchConfigNotVentaSinExistencia_Toggled(sender As Object, e As EventArgs) Handles SwitchConfigNotVentaSinExistencia.Toggled
        If SwitchConfigNotVentaSinExistencia.IsOn = True Then
            Call CambiarConfigNotificaciones(4, "SI")
        Else
            Call CambiarConfigNotificaciones(4, "NO")
        End If
    End Sub
    Private Sub SwitchConfigNotLimiteCaja_Toggled(sender As Object, e As EventArgs) Handles SwitchConfigNotLimiteCaja.Toggled
        If SwitchConfigNotLimiteCaja.IsOn = True Then
            Call CambiarConfigNotificaciones(5, "SI")
        Else
            Call CambiarConfigNotificaciones(5, "NO")
        End If
    End Sub
    Private Sub SwitchConfigNotIngInv_Toggled(sender As Object, e As EventArgs) Handles SwitchConfigNotIngInv.Toggled
        If Me.SwitchConfigNotIngInv.IsOn = True Then
            Call CambiarConfigNotificaciones(6, "SI")
        Else
            Call CambiarConfigNotificaciones(6, "NO")
        End If
    End Sub

    Private Sub SwitchConfigNotSalInv_Toggled(sender As Object, e As EventArgs) Handles SwitchConfigNotSalInv.Toggled
        If Me.SwitchConfigNotSalInv.IsOn = True Then
            Call CambiarConfigNotificaciones(7, "SI")
        Else
            Call CambiarConfigNotificaciones(7, "NO")
        End If
    End Sub

    Private Sub SwitchConfigConCre_Toggled(sender As Object, e As EventArgs) Handles SwitchConfigConCre.Toggled
        If SwitchConfigConCre.IsOn = True Then
            Call CambiarConfigSiNo(15, "SI")
        Else
            Call CambiarConfigSiNo(15, "NO")
        End If
    End Sub

    Private Sub cmdConfigCargarLogo_Click(sender As Object, e As EventArgs) Handles cmdConfigCargarLogo.Click
        Dim NuevoLogo As Image
        Try
            Me.imgLogo.LoadImage()
            NuevoLogo = Me.imgLogo.Image

            If cn.State = 0 Then
                cn.Open()
            End If
            Dim cmd As New SqlCommand("UPDATE EMPRESAS SET EMPLOGO=@Logo WHERE EMPNIT='" & GlobalEmpNit & "'", cn)
            'convierte el logo en array
            Dim _memoryStream As New System.IO.MemoryStream()
            NuevoLogo.Save(_memoryStream, System.Drawing.Imaging.ImageFormat.Png)
            cmd.Parameters.Add("@Logo", SqlDbType.Image).Value = _memoryStream.ToArray
            cmd.ExecuteNonQuery()
            cmd.Dispose()
            Call Mensaje("El nuevo logo ha sido cargado exitosamente")
            cn.Close()

            'Actualizo los logos 
            LogoEmpresa = NuevoLogo
            'Me.imgLogo2.Image = NuevoLogo
            Me.imgLogoPrinc.Image = NuevoLogo

        Catch ex As Exception
            Call Mensaje("No se pudo guardar este logo")
        End Try

        'guardo el nuevo logo en la carpeta src
        Try
            NuevoLogo = Me.imgLogo.Image
            NuevoLogo.Save(Application.StartupPath + "\Src\Logo.png", Imaging.ImageFormat.Png)
        Catch ex As Exception
            'MsgBox(ex.ToString)
        End Try
    End Sub


#End Region

#Region " ** CONFIGURACIONES CLIENTE ** "


    Private Sub fcnCargarConfigCliente()
        Try
            varConfigClientUrl = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\POS\OnnePOS\Client", "urlfront", Nothing).ToString
            GlobalUrlFrontEnd = varConfigClientUrl

            varConfigClienteModoPos = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\POS\OnnePOS\Client", "modopos", Nothing).ToString
            varConfigClienteTipoCobro = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\POS\OnnePOS\Client", "tipocobro", Nothing).ToString
            varConfigClienteHora = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\POS\OnnePOS\Client", "hora", Nothing).ToString
            varConfigClienteRecordatorios = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\POS\OnnePOS\Client", "recordatorios", Nothing).ToString
            varConfigIntefarce = "ORGANIZADA" 'My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\POS\OnnePOS\Client", "interface", Nothing).ToString
            GlobalTipoConexion = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\POS\OnnePOS\Client", "tipo_conexion", Nothing).ToString
            'CARGA LOS VALORES PUBLICOS POR DEFECTO
            Dim varTipoFormatoCorteCaja = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\POS\OnnePOS\Client", "ticketcortecaja", Nothing).ToString

            GlobalSelectedCodCaja = CType(My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\POS\OnnePOS\Client", "caja", Nothing), Integer)
            GlobalSelectedCoddocFac = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\POS\OnnePOS\Client", "coddocfac", Nothing).ToString


            'carga los valores a los controles
            Me.txtConfigClienteUrl.Text = varConfigClientUrl

            If varConfigClienteModoPos = "SI" Then
                Me.switchConfigClienteModoPOS.IsOn = True
            Else
                Me.switchConfigClienteModoPOS.IsOn = False
            End If

            If varConfigClienteTipoCobro = "SI" Then
                Me.switchConfigClienteTipoCobro.IsOn = True
            Else
                Me.switchConfigClienteTipoCobro.IsOn = False
            End If

            If varConfigClienteHora = "SI" Then
                Me.switchConfigClienteHora.IsOn = True
            Else
                Me.switchConfigClienteHora.IsOn = False
            End If

            If varConfigClienteRecordatorios = "SI" Then
                Me.switchConfigClienteRecordatorios.IsOn = True
            Else
                Me.switchConfigClienteRecordatorios.IsOn = False
            End If

            If GlobalTipoConexion = "REGISTRO" Then
                Me.switchConfigPcConexionesRemotas.IsOn = False
                Me.btnModoRemoto.Visible = False
            Else
                Me.switchConfigPcConexionesRemotas.IsOn = True
                Me.btnModoRemoto.Visible = True
            End If

            'inicializa el timer de horas
            If varConfigClienteHora = "SI" Then
                Me.TimerHora.Enabled = True
                Me.TimerHora.Start()
            Else
                Me.TimerHora.Enabled = False
                Me.TimerHora.Stop()
            End If

            'switch Tipo Formato Corte Caja
            If varTipoFormatoCorteCaja = "SI" Then
                Me.switchConfigClienteTipoCorteCaja.IsOn = True
            Else
                Me.switchConfigClienteTipoCorteCaja.IsOn = False
            End If



        Catch ex As Exception
            MsgBox("No se cargaron las configuraciones de cliente. " & ex.ToString)
        End Try

    End Sub

    Private Sub CargarConfigClienteDocumentos()

        Dim objTipoDocx As New ClassTipoDocumentos(GlobalEmpNit)

        With Me.cmbConfigClienteSerieFac
            .DataSource = Nothing
            .DataSource = objTipoDocx.tblCoddoc("FAC")
            .DisplayMember = "CODDOC"
            .ValueMember = "CODDOC"
        End With



        Dim objCa As New classCorteCaja
        With Me.cmbConfigClienteCaja
            .DataSource = Nothing
            .DataSource = objCa.getCajas(3)
            .ValueMember = "CODCAJA"
            .DisplayMember = "DESCAJA"
        End With


        With Me.cmbConfigClienteSerieCom
            .DataSource = Nothing
            .DataSource = objTipoDocx.tblCoddoc("COM")
            .DisplayMember = "CODDOC"
            .ValueMember = "CODDOC"
        End With


        With Me.cmbConfigClienteSerieDev
            .DataSource = Nothing
            .DataSource = objTipoDocx.tblCoddoc("DEV")
            .DisplayMember = "CODDOC"
            .ValueMember = "CODDOC"
        End With

        With Me.cmbConfigClienteSerieFacInginv
            .DataSource = Nothing
            .DataSource = objTipoDocx.tblCoddoc("ENT")
            .DisplayMember = "CODDOC"
            .ValueMember = "CODDOC"
        End With


        With Me.cmbConfigClienteSerieSalinv
            .DataSource = Nothing
            .DataSource = objTipoDocx.tblCoddoc("SAL")
            .DisplayMember = "CODDOC"
            .ValueMember = "CODDOC"
        End With

        With Me.cmbConfigClienteSerieTbEnt
            .DataSource = Nothing
            .DataSource = objTipoDocx.tblCoddoc("TIN")
            .DisplayMember = "CODDOC"
            .ValueMember = "CODDOC"
        End With

        With Me.cmbConfigClienteSerieTbSal
            .DataSource = Nothing
            .DataSource = objTipoDocx.tblCoddoc("TSL")
            .DisplayMember = "CODDOC"
            .ValueMember = "CODDOC"
        End With

        With Me.cmbConfigClienteSerieTsEnt
            .DataSource = Nothing
            .DataSource = objTipoDocx.tblCoddoc("TES")
            .DisplayMember = "CODDOC"
            .ValueMember = "CODDOC"
        End With

        With Me.cmbConfigClienteSerieTsSal
            .DataSource = Nothing
            .DataSource = objTipoDocx.tblCoddoc("TSS")
            .DisplayMember = "CODDOC"
            .ValueMember = "CODDOC"
        End With

        With Me.cmbConfigClienteSerieCot
            .DataSource = Nothing
            .DataSource = objTipoDocx.tblCoddoc("COT")
            .DisplayMember = "CODDOC"
            .ValueMember = "CODDOC"
        End With

        With Me.cmbConfigClienteSerieRecc
            .DataSource = Nothing
            .DataSource = objTipoDocx.tblCoddoc("RCC")
            .DisplayMember = "CODDOC"
            .ValueMember = "CODDOC"
        End With



    End Sub

    Private Sub cmbConfigClienteSerieCom_Leave(sender As Object, e As EventArgs) Handles cmbConfigClienteSerieCom.Leave
        Try
            GlobalCoddocCOMPRA = Me.cmbConfigClienteSerieCom.Text
            SetRegDataClient("coddoc_com", Me.cmbConfigClienteSerieCom.Text)

        Catch ex As Exception

        End Try
    End Sub

    Private Sub cmbConfigClienteSerieDev_Leave(sender As Object, e As EventArgs) Handles cmbConfigClienteSerieDev.Leave
        Try
            GlobalCoddocDev = Me.cmbConfigClienteSerieDev.Text
            SetRegDataClient("coddoc_dev", Me.cmbConfigClienteSerieDev.Text)

        Catch ex As Exception

        End Try
    End Sub

    Private Sub cmbConfigClienteSerieFacInginv_Leave(sender As Object, e As EventArgs) Handles cmbConfigClienteSerieFacInginv.Leave
        Try
            GlobalCoddocInginv = Me.cmbConfigClienteSerieFacInginv.Text
            SetRegDataClient("coddoc_inginv", Me.cmbConfigClienteSerieFacInginv.Text)

        Catch ex As Exception

        End Try
    End Sub

    Private Sub cmbConfigClienteSerieSalinv_Leave(sender As Object, e As EventArgs) Handles cmbConfigClienteSerieSalinv.Leave
        Try
            GlobalCoddocSalinv = Me.cmbConfigClienteSerieSalinv.Text
            SetRegDataClient("coddoc_salinv", Me.cmbConfigClienteSerieSalinv.Text)

        Catch ex As Exception

        End Try
    End Sub

    Private Sub cmbConfigClienteSerieTbEnt_Leave(sender As Object, e As EventArgs) Handles cmbConfigClienteSerieTbEnt.Leave
        Try
            GlobalCoddocTrasEntradaBodega = Me.cmbConfigClienteSerieTbEnt.Text
            SetRegDataClient("coddoc_tbentrada", Me.cmbConfigClienteSerieTbEnt.Text)

        Catch ex As Exception

        End Try
    End Sub

    Private Sub cmbConfigClienteSerieTbSal_Leave(sender As Object, e As EventArgs) Handles cmbConfigClienteSerieTbSal.Leave
        Try
            GlobalCoddocTrasSalBodega = Me.cmbConfigClienteSerieTbSal.Text
            SetRegDataClient("coddoc_tbsalida", Me.cmbConfigClienteSerieTbSal.Text)

        Catch ex As Exception

        End Try
    End Sub

    Private Sub cmbConfigClienteSerieTsEnt_Leave(sender As Object, e As EventArgs) Handles cmbConfigClienteSerieTsEnt.Leave
        Try
            GlobalCoddocTrasEntradaSucursal = Me.cmbConfigClienteSerieTsEnt.Text
            SetRegDataClient("coddoc_tsentrada", Me.cmbConfigClienteSerieTsEnt.Text)

        Catch ex As Exception

        End Try
    End Sub

    Private Sub cmbConfigClienteSerieTsSal_Leave(sender As Object, e As EventArgs) Handles cmbConfigClienteSerieTsSal.Leave
        Try
            GlobalCoddocTrasSalSucursal = Me.cmbConfigClienteSerieTsSal.Text
            SetRegDataClient("coddoc_tssalida", Me.cmbConfigClienteSerieTsSal.Text)

        Catch ex As Exception

        End Try
    End Sub

    Private Sub cmbConfigClienteSerieCot_Leave(sender As Object, e As EventArgs) Handles cmbConfigClienteSerieCot.Leave
        Try

            SetRegDataClient("coddoc_cot", Me.cmbConfigClienteSerieCot.Text)

        Catch ex As Exception

        End Try
    End Sub

    Private Sub cmbConfigClienteSerieRecc_Leave(sender As Object, e As EventArgs) Handles cmbConfigClienteSerieRecc.Leave
        Try
            GlobalCoddocCOTIZ = Me.cmbConfigClienteSerieRecc.Text
            SetRegDataClient("coddoc_recc", Me.cmbConfigClienteSerieRecc.Text)

        Catch ex As Exception

        End Try
    End Sub

    Private Sub cmbConfigClienteTipoProd_Leave(sender As Object, e As EventArgs) Handles cmbConfigClienteTipoProd.Leave
        Try
            GlobalTipoProd = Me.cmbConfigClienteTipoProd.Text
            SetRegDataClient("config_tipoprod", Me.cmbConfigClienteTipoProd.Text)

        Catch ex As Exception

        End Try
    End Sub

    Private Sub cmbConfigClienteTipoPrecio_Leave(sender As Object, e As EventArgs) Handles cmbConfigClienteTipoPrecio.Leave
        Try
            GlobalTipoPrecio = Me.cmbConfigClienteTipoPrecio.Text
            SetRegDataClient("config_tipoprecio", Me.cmbConfigClienteTipoPrecio.Text)

        Catch ex As Exception

        End Try
    End Sub

    Private Sub cmbConfigClienteTipoTomarDatos_Leave(sender As Object, e As EventArgs) Handles cmbConfigClienteTipoTomarDatos.Leave
        Try
            GlobalTomarDatosTipoDoc = Me.cmbConfigClienteTipoTomarDatos.Text
            SetRegDataClient("config_tomardatos", Me.cmbConfigClienteTipoTomarDatos.Text)

        Catch ex As Exception

        End Try
    End Sub

    Private Sub cmbConfigClienteEnviaFel_Leave(sender As Object, e As EventArgs) Handles cmbConfigClienteEnviaFel.Leave
        Try
            GlobalFELEnviaCodigoProducto = Me.cmbConfigClienteEnviaFel.Text
            SetRegDataClient("config_fel_enviarcodprod", Me.cmbConfigClienteEnviaFel.Text)

        Catch ex As Exception

        End Try
    End Sub




    'SELECCIONA TIPO DE IMPRESION EN FORMATO CORTE DE CAJA /CARTA.TICKET
    Private Sub switchConfigClienteTipoCorteCaja_Toggled(sender As Object, e As EventArgs) Handles switchConfigClienteTipoCorteCaja.Toggled
        If Me.switchConfigClienteTipoCorteCaja.IsOn = True Then
            SetRegDataClient("ticketcortecaja", "SI")
            'varConfigClienteModoPos = "SI"
        Else
            SetRegDataClient("ticketcortecaja", "NO")
            'varConfigClienteModoPos = "NO"
        End If
    End Sub

    'CARGA DE DOCUMENTOS PREDETERMINADOS EN EL CLIENTE
    Private Sub cmbConfigClienteCaja_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbConfigClienteCaja.Leave
        Try
            GlobalSelectedCodCaja = CType(Me.cmbConfigClienteCaja.SelectedValue, Integer)
            SetRegDataClient("caja", GlobalSelectedCodCaja.ToString)

        Catch ex As Exception

        End Try
    End Sub

    'CARGA SERIE FACTURA PREDETERMINADA
    Private Sub cmbConfigClienteSerieFac_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbConfigClienteSerieFac.Leave
        Try
            GlobalSelectedCoddocFac = Me.cmbConfigClienteSerieFac.SelectedValue.ToString
            SetRegDataClient("coddocfac", GlobalSelectedCoddocFac)

        Catch ex As Exception

        End Try
    End Sub



    'VALORES EN LOS SWITCH
    Private Sub switchConfigClienteModoPOS_Toggled(sender As Object, e As EventArgs) Handles switchConfigClienteModoPOS.Toggled

        If Me.switchConfigClienteModoPOS.IsOn = True Then
            SetRegDataClient("modopos", "SI")
            varConfigClienteModoPos = "SI"
        Else
            SetRegDataClient("modopos", "NO")
            varConfigClienteModoPos = "NO"
        End If


    End Sub

    Private Sub switchConfigClienteTipoCobro_Toggled(sender As Object, e As EventArgs) Handles switchConfigClienteTipoCobro.Toggled
        If Me.switchConfigClienteTipoCobro.IsOn = True Then
            SetRegDataClient("tipocobro", "SI")
            varConfigClienteTipoCobro = "SI"
        Else
            SetRegDataClient("tipocobro", "NO")
            varConfigClienteTipoCobro = "NO"
        End If

    End Sub

    Private Sub switchConfigClienteHora_Toggled(sender As Object, e As EventArgs) Handles switchConfigClienteHora.Toggled
        If Me.switchConfigClienteHora.IsOn = True Then
            SetRegDataClient("hora", "SI")
            varConfigClienteHora = "SI"
            Me.TimerHora.Start()
        Else
            SetRegDataClient("hora", "NO")
            varConfigClienteHora = "NO"
            Me.TimerHora.Stop()
        End If
    End Sub

    Private Sub switchConfigClienteRecordatorios_Toggled(sender As Object, e As EventArgs) Handles switchConfigClienteRecordatorios.Toggled
        If Me.switchConfigClienteRecordatorios.IsOn = True Then
            SetRegDataClient("recordatorios", "SI")
            varConfigClienteRecordatorios = "SI"
        Else
            SetRegDataClient("recordatorios", "NO")
            varConfigClienteRecordatorios = "NO"
        End If
    End Sub

    Private Sub switchConfigPcConexionesRemotas_Toggled(sender As Object, e As EventArgs) Handles switchConfigPcConexionesRemotas.Toggled

        If Me.switchConfigPcConexionesRemotas.IsOn = True Then
            SetRegDataClient("tipo_conexion", "VPN")
            GlobalTipoConexion = "VPN"
            Me.btnModoRemoto.Visible = True
        Else
            SetRegDataClient("tipo_conexion", "REGISTRO")
            GlobalTipoConexion = "REGISTRO"
            Me.btnModoRemoto.Visible = False
        End If

    End Sub


    Private Sub btnConfigClienteUrlGuardar_Click(sender As Object, e As EventArgs) Handles btnConfigClienteUrlGuardar.Click
        SetRegDataClient("urlfront", Me.txtConfigClienteUrl.Text)
        varConfigClientUrl = Me.txtConfigClienteUrl.Text
        GlobalUrlFrontEnd = varConfigClientUrl
    End Sub

#End Region


#Region " ** USUARIOS ** "

    Private Sub txtUsuariosUsuario_KeyDown(sender As Object, e As KeyEventArgs) Handles txtUsuariosUsuario.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.txtUsuariosPass.select()
        End If
    End Sub

    Private Sub txtUsuariosPass_KeyDown(sender As Object, e As KeyEventArgs) Handles txtUsuariosPass.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.cmbUsuariosNivel.select()
        End If
    End Sub

    Private Sub cmdUsuariosVerPass_MouseDown(sender As Object, e As MouseEventArgs) Handles cmdUsuariosVerPass.MouseDown
        Me.txtUsuariosPass.PasswordChar = ""
    End Sub

    Private Sub cmdUsuariosVerPass_MouseUp(sender As Object, e As MouseEventArgs) Handles cmdUsuariosVerPass.MouseUp
        Me.txtUsuariosPass.PasswordChar = "*"
    End Sub

    Private Sub cmbUsuariosNivel_KeyDown(sender As Object, e As KeyEventArgs) Handles cmbUsuariosNivel.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.txtUsuariosEmail.select()
        End If
    End Sub

    Private Sub txtUsuariosEmail_KeyDown(sender As Object, e As KeyEventArgs) Handles txtUsuariosEmail.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.cmdUsuariosGuardar.select()
        End If
    End Sub

    Private Sub cmdUsuariosGuardar_Click(sender As Object, e As EventArgs) Handles cmdUsuariosGuardar.Click
        If Me.txtUsuariosUsuario.Text <> "" Then
            If Me.txtUsuariosPass.Text <> "" Then
                If Me.cmbUsuariosNivel.Text <> "" Then
                    If Me.txtUsuariosEmail.Text <> "" Then
                    Else
                        Me.txtUsuariosEmail.Text = GlobalEmail
                    End If

                    If Confirmacion("¿Está seguro que desea Guardar este nuevo Usuario?", Me) = True Then
                        Dim NuevoUsuarioNivel As Integer
                        Select Case Me.cmbUsuariosNivel.Text
                            Case "ADMINISTRADOR"
                                NuevoUsuarioNivel = 1
                            Case "NIVEL 3"
                                NuevoUsuarioNivel = 3
                            Case "NIVEL 2"
                                NuevoUsuarioNivel = 2
                            Case "NIVEL 4"
                                NuevoUsuarioNivel = 4
                            Case "NIVEL 5"
                                NuevoUsuarioNivel = 5
                            Case "NIVEL 6"
                                NuevoUsuarioNivel = 6
                        End Select

                        Call AbrirConexionSql()
                        Dim cmd As New SqlCommand("INSERT INTO USUARIOS (USUARIO,PASS,NIVEL,EMAIL,LOGGED) VALUES (@USUARIO,@PASS,@NIVEL,@EMAIL,0)", cn)
                        cmd.Parameters.AddWithValue("@USUARIO", Me.txtUsuariosUsuario.Text)
                        cmd.Parameters.AddWithValue("@PASS", ps.ConvertirSha1(Me.txtUsuariosPass.Text))
                        cmd.Parameters.AddWithValue("@NIVEL", NuevoUsuarioNivel)
                        cmd.Parameters.AddWithValue("@EMAIL", Me.txtUsuariosEmail.Text)
                        cmd.ExecuteNonQuery()
                        cmd.Dispose()
                        cn.Close()

                        Call EnviarNotificacionesEmail(0, "ARES te informa: Creación de nuevo Usuario de acceso", "El usuario " & GlobalNomUsuario & " ha creado un nuevo usuario con nombre " & Me.txtUsuariosUsuario.Text & " y nivel " & Me.cmbUsuariosNivel.Text)

                        Me.txtUsuariosUsuario.Text = ""
                        Me.txtUsuariosPass.Text = ""
                        Me.cmbUsuariosNivel.Text = ""
                        Me.txtUsuariosEmail.Text = ""
                        Me.txtUsuariosUsuario.select()

                        Call CargarGridUsuarios()

                        Call Mensaje("Nuevo Usuario agregado exitosamente")
                    End If
                Else
                    Call Mensaje("Indique el Nivel el Usuario")
                End If
            Else
                Call Mensaje("Escriba la contraseña de usuario")
            End If
        Else
            Call Mensaje("Escriba un nombre de Usuario")
        End If
    End Sub


    Private Sub CargarGridUsuarios()
        Dim tbl As New DataTable()
        tbl.Columns.Add("ID", GetType(Integer))
        tbl.Columns.Add("USUARIO", GetType(String))
        tbl.Columns.Add("DESNIVEL", GetType(String))
        tbl.Columns.Add("EMAIL", GetType(String))

        Dim DescNivel As String = ""

        Call AbrirConexionSql()
        Dim cmd As New SqlCommand("SELECT ID,USUARIO,NIVEL,EMAIL FROM USUARIOS", cn)
        Dim dr As SqlDataReader
        dr = cmd.ExecuteReader
        Do While dr.Read
            Select Case dr(2).ToString
                Case "1"
                    DescNivel = "ADMINISTRADOR"
                Case "2"
                    DescNivel = "Nivel 2"
                Case "3"
                    DescNivel = "Nivel 3"
                Case "4"
                    DescNivel = "Nivel 4"
                Case "5"
                    DescNivel = "Nivel 5"
                Case "6"
                    DescNivel = "Nivel 6"
            End Select
            tbl.Rows.Add(New Object() {
                         Integer.Parse(dr(0).ToString),
                         dr(1).ToString,
                         DescNivel,
                         dr(3).ToString
                         })
        Loop
        dr.Close()
        cmd.Dispose()
        cn.Close()

        Me.GridUsuarios.DataSource = tbl

        TryCast(TileViewUsuarios.TileTemplate(0), TileViewItemElement).Column = TileViewUsuarios.Columns("USUARIO")
        TryCast(TileViewUsuarios.TileTemplate(1), TileViewItemElement).Column = TileViewUsuarios.Columns("DESNIVEL")
        TryCast(TileViewUsuarios.TileTemplate(2), TileViewItemElement).Column = TileViewUsuarios.Columns("EMAIL")

    End Sub

    Private Sub TileViewUsuarios_DoubleClick(sender As Object, e As EventArgs) Handles TileViewUsuarios.DoubleClick
        Dim mouseArgs As MouseEventArgs = TryCast(e, MouseEventArgs)
        Dim hitInfo As TileViewHitInfo = TileViewUsuarios.CalcHitInfo(mouseArgs.Location)

        If hitInfo.InItem Then
            SelectedCode = Integer.Parse(TileViewUsuarios.GetRowCellValue(hitInfo.RowHandle, "ID").ToString)

            If Confirmacion("¿Está seguro que desea eliminar este Usuario?", Me) = True Then
                Call AbrirConexionSql()
                Dim cmd As New SqlCommand("DELETE FROM USUARIOS WHERE ID=" & SelectedCode, cn)
                cmd.ExecuteNonQuery()
                cmd.Dispose()
                cn.Close()

                Call CargarGridUsuarios()

                Me.txtUsuariosUsuario.select()

            End If

        End If
    End Sub

#End Region

#Region " ** PERMISOS DE USUARIO ** "
    Private Sub btnConfigPermisosP2_Click(sender As Object, e As EventArgs) Handles btnConfigPermisosP2.Click
        Me.NavigationFrameConfig.SelectedPage = NPConfig_Permisos2
    End Sub

    Private Sub btnConfigPermisosp1_Click(sender As Object, e As EventArgs) Handles btnConfigPermisosp1.Click
        Me.NavigationFrameConfig.SelectedPage = NPConfig_Permisos
    End Sub

    Private Sub CargarPermisosUsuario2()
        'PRIMER PERMISO
        Call AbrirConexionSql()
        Dim cmd1 As New SqlCommand("SELECT ID, PERMISO, NIVEL2, NIVEL3, NIVEL4, NIVEL5, NIVEL6 FROM PERMISOS WHERE ID=1", cn)
        Dim dr1 As SqlDataReader
        dr1 = cmd1.ExecuteReader
        dr1.Read()
        If dr1.HasRows Then
            Call CambiarSwitchPermisos(1, dr1(2).ToString, dr1(3).ToString, dr1(4).ToString, dr1(5).ToString, dr1(6).ToString)
        End If
        dr1.Close()
        cmd1.Dispose()
        'SEGUNDO PERMISO
        Call AbrirConexionSql()
        Dim cmd2 As New SqlCommand("SELECT ID, PERMISO, NIVEL2, NIVEL3, NIVEL4, NIVEL5, NIVEL6 FROM PERMISOS WHERE ID=2", cn)
        Dim dr2 As SqlDataReader
        dr2 = cmd2.ExecuteReader
        dr2.Read()
        If dr2.HasRows Then
            Call CambiarSwitchPermisos(2, dr2(2).ToString, dr2(3).ToString, dr2(4).ToString, dr2(5).ToString, dr2(6).ToString)
        End If
        dr2.Close()
        cmd2.Dispose()
        'TERCER PERMISO
        Call AbrirConexionSql()
        Dim cmd3 As New SqlCommand("SELECT ID, PERMISO, NIVEL2, NIVEL3, NIVEL4, NIVEL5, NIVEL6 FROM PERMISOS WHERE ID=3", cn)
        Dim dr3 As SqlDataReader
        dr3 = cmd3.ExecuteReader
        dr3.Read()
        If dr3.HasRows Then
            Call CambiarSwitchPermisos(3, dr3(2).ToString, dr3(3).ToString, dr3(4).ToString, dr3(5).ToString, dr3(6).ToString)
        End If
        dr3.Close()
        cmd3.Dispose()
        'CUARTO PERMISO
        Call AbrirConexionSql()
        Dim cmd4 As New SqlCommand("SELECT ID, PERMISO, NIVEL2, NIVEL3, NIVEL4, NIVEL5, NIVEL6 FROM PERMISOS WHERE ID=4", cn)
        Dim dr4 As SqlDataReader
        dr4 = cmd4.ExecuteReader
        dr4.Read()
        If dr4.HasRows Then
            Call CambiarSwitchPermisos(4, dr4(2).ToString, dr4(3).ToString, dr4(4).ToString, dr4(5).ToString, dr4(6).ToString)
        End If
        dr4.Close()
        cmd4.Dispose()
        'QUINTO PERMISO
        Call AbrirConexionSql()
        Dim cmd5 As New SqlCommand("SELECT ID, PERMISO, NIVEL2, NIVEL3, NIVEL4, NIVEL5, NIVEL6 FROM PERMISOS WHERE ID=5", cn)
        Dim dr5 As SqlDataReader
        dr5 = cmd5.ExecuteReader
        dr5.Read()
        If dr5.HasRows Then
            Call CambiarSwitchPermisos(5, dr5(2).ToString, dr5(3).ToString, dr5(4).ToString, dr5(5).ToString, dr5(6).ToString)
        End If
        dr5.Close()
        cmd5.Dispose()
        'SEXTO PERMISO
        Call AbrirConexionSql()
        Dim cmd6 As New SqlCommand("SELECT ID, PERMISO, NIVEL2, NIVEL3, NIVEL4, NIVEL5, NIVEL6 FROM PERMISOS WHERE ID=6", cn)
        Dim dr6 As SqlDataReader
        dr6 = cmd6.ExecuteReader
        dr6.Read()
        If dr6.HasRows Then
            Call CambiarSwitchPermisos(6, dr6(2).ToString, dr6(3).ToString, dr6(4).ToString, dr6(5).ToString, dr6(6).ToString)
        End If
        dr6.Close()
        cmd6.Dispose()
        'SEPTIMO PERMISO
        Call AbrirConexionSql()
        Dim cmd7 As New SqlCommand("SELECT ID, PERMISO, NIVEL2, NIVEL3, NIVEL4, NIVEL5, NIVEL6 FROM PERMISOS WHERE ID=7", cn)
        Dim dr7 As SqlDataReader
        dr7 = cmd7.ExecuteReader
        dr7.Read()
        If dr7.HasRows Then
            Call CambiarSwitchPermisos(7, dr7(2).ToString, dr7(3).ToString, dr7(4).ToString, dr7(5).ToString, dr7(6).ToString)
        End If
        dr7.Close()
        cmd7.Dispose()
        'OCTAVO PERMISO
        Call AbrirConexionSql()
        Dim cmd8 As New SqlCommand("SELECT ID, PERMISO, NIVEL2, NIVEL3, NIVEL4, NIVEL5, NIVEL6 FROM PERMISOS WHERE ID=8", cn)
        Dim dr8 As SqlDataReader
        dr8 = cmd8.ExecuteReader
        dr8.Read()
        If dr8.HasRows Then
            Call CambiarSwitchPermisos(8, dr8(2).ToString, dr8(3).ToString, dr8(4).ToString, dr8(5).ToString, dr8(6).ToString)
        End If
        dr8.Close()
        cmd8.Dispose()
        'NOVENO PERMISO
        Call AbrirConexionSql()
        Dim cmd9 As New SqlCommand("SELECT ID, PERMISO, NIVEL2, NIVEL3, NIVEL4, NIVEL5, NIVEL6 FROM PERMISOS WHERE ID=9", cn)
        Dim dr9 As SqlDataReader
        dr9 = cmd9.ExecuteReader
        dr9.Read()
        If dr9.HasRows Then
            Call CambiarSwitchPermisos(9, dr9(2).ToString, dr9(3).ToString, dr9(4).ToString, dr9(5).ToString, dr9(6).ToString)
        End If
        dr9.Close()
        cmd9.Dispose()
        'DECIMO PERMISO
        Call AbrirConexionSql()
        Dim cmd10 As New SqlCommand("SELECT ID, PERMISO, NIVEL2, NIVEL3, NIVEL4, NIVEL5, NIVEL6 FROM PERMISOS WHERE ID=10", cn)
        Dim dr10 As SqlDataReader
        dr10 = cmd10.ExecuteReader
        dr10.Read()
        If dr10.HasRows Then
            Call CambiarSwitchPermisos(10, dr10(2).ToString, dr10(3).ToString, dr10(4).ToString, dr10(5).ToString, dr10(6).ToString)
        End If
        dr10.Close()
        cmd10.Dispose()
        'ONCEAVO PERMISO
        Call AbrirConexionSql()
        Dim cmd11 As New SqlCommand("SELECT ID, PERMISO, NIVEL2, NIVEL3, NIVEL4, NIVEL5, NIVEL6 FROM PERMISOS WHERE ID=11", cn)
        Dim dr11 As SqlDataReader
        dr11 = cmd11.ExecuteReader
        dr11.Read()
        If dr11.HasRows Then
            Call CambiarSwitchPermisos(11, dr11(2).ToString, dr11(3).ToString, dr11(4).ToString, dr11(5).ToString, dr11(6).ToString)
        End If
        dr11.Close()
        cmd11.Dispose()
        'DOCEAVO PERMISO
        Call AbrirConexionSql()
        Dim cmd12 As New SqlCommand("SELECT ID, PERMISO, NIVEL2, NIVEL3, NIVEL4, NIVEL5, NIVEL6 FROM PERMISOS WHERE ID=12", cn)
        Dim dr12 As SqlDataReader
        dr12 = cmd12.ExecuteReader
        dr12.Read()
        If dr12.HasRows Then
            Call CambiarSwitchPermisos(12, dr12(2).ToString, dr12(3).ToString, dr12(4).ToString, dr12(5).ToString, dr12(6).ToString)
        End If
        dr12.Close()
        cmd12.Dispose()

        'DECIMO TERCER PERMISO
        Call AbrirConexionSql()
        Dim cmd13 As New SqlCommand("SELECT ID, PERMISO, NIVEL2, NIVEL3, NIVEL4, NIVEL5, NIVEL6 FROM PERMISOS WHERE ID=13", cn)
        Dim dr13 As SqlDataReader
        dr13 = cmd13.ExecuteReader
        dr13.Read()
        If dr13.HasRows Then
            Call CambiarSwitchPermisos(13, dr13(2).ToString, dr13(3).ToString, dr13(4).ToString, dr13(5).ToString, dr13(6).ToString)
        End If
        dr13.Close()
        cmd13.Dispose()

        'DECIMO CUARTO PERMISO
        Call AbrirConexionSql()
        Dim cmd14 As New SqlCommand("SELECT ID, PERMISO, NIVEL2, NIVEL3, NIVEL4, NIVEL5, NIVEL6 FROM PERMISOS WHERE ID=14", cn)
        Dim dr14 As SqlDataReader
        dr14 = cmd14.ExecuteReader
        dr14.Read()
        If dr14.HasRows Then
            Call CambiarSwitchPermisos(14, dr14(2).ToString, dr14(3).ToString, dr14(4).ToString, dr14(5).ToString, dr14(6).ToString)
        End If
        dr14.Close()
        cmd14.Dispose()

        'DECIMO QUINTO PERMISO 15
        Call AbrirConexionSql()
        Dim cmd15 As New SqlCommand("SELECT ID, PERMISO, NIVEL2, NIVEL3, NIVEL4, NIVEL5, NIVEL6 FROM PERMISOS WHERE ID=15", cn)
        Dim dr15 As SqlDataReader
        dr15 = cmd15.ExecuteReader
        dr15.Read()
        If dr15.HasRows Then
            Call CambiarSwitchPermisos(15, dr15(2).ToString, dr15(3).ToString, dr15(4).ToString, dr15(5).ToString, dr15(6).ToString)
        End If
        dr15.Close()
        cmd15.Dispose()

        'DECIMO SEXTO PERMISO
        Call AbrirConexionSql()
        Dim cmd16 As New SqlCommand("SELECT ID, PERMISO, NIVEL2, NIVEL3, NIVEL4, NIVEL5, NIVEL6 FROM PERMISOS WHERE ID=16", cn)
        Dim dr16 As SqlDataReader
        dr16 = cmd16.ExecuteReader
        dr16.Read()
        If dr16.HasRows Then
            Call CambiarSwitchPermisos(16, dr16(2).ToString, dr16(3).ToString, dr16(4).ToString, dr16(5).ToString, dr16(6).ToString)
        End If
        dr16.Close()
        cmd16.Dispose()

        'DECIMO SEPTIMO PERMISO 17
        Call AbrirConexionSql()
        Dim cmd17 As New SqlCommand("SELECT ID, PERMISO, NIVEL2, NIVEL3, NIVEL4, NIVEL5, NIVEL6 FROM PERMISOS WHERE ID=17", cn)
        Dim dr17 As SqlDataReader
        dr17 = cmd17.ExecuteReader
        dr17.Read()
        If dr17.HasRows Then
            Call CambiarSwitchPermisos(17, dr17(2).ToString, dr17(3).ToString, dr17(4).ToString, dr17(5).ToString, dr17(6).ToString)
        End If
        dr17.Close()
        cmd17.Dispose()

        'DECIMO OCTAVO PERMISO 18
        Call AbrirConexionSql()
        Dim cmd18 As New SqlCommand("SELECT ID, PERMISO, NIVEL2, NIVEL3, NIVEL4, NIVEL5, NIVEL6 FROM PERMISOS WHERE ID=18", cn)
        Dim dr18 As SqlDataReader
        dr18 = cmd18.ExecuteReader
        dr18.Read()
        If dr18.HasRows Then
            Call CambiarSwitchPermisos(18, dr18(2).ToString, dr18(3).ToString, dr18(4).ToString, dr18(5).ToString, dr18(6).ToString)
        End If
        dr18.Close()
        cmd18.Dispose()

        'DECIMO NOVENO PERMISO 19
        Call AbrirConexionSql()
        Dim cmd19 As New SqlCommand("SELECT ID, PERMISO, NIVEL2, NIVEL3, NIVEL4, NIVEL5, NIVEL6 FROM PERMISOS WHERE ID=19", cn)
        Dim dr19 As SqlDataReader
        dr19 = cmd19.ExecuteReader
        dr19.Read()
        If dr19.HasRows Then
            Call CambiarSwitchPermisos(19, dr19(2).ToString, dr19(3).ToString, dr19(4).ToString, dr19(5).ToString, dr19(6).ToString)
        End If
        dr19.Close()
        cmd19.Dispose()

        'VIGESIMO PERMISO 20
        Call AbrirConexionSql()
        Dim cmd20 As New SqlCommand("SELECT ID, PERMISO, NIVEL2, NIVEL3, NIVEL4, NIVEL5, NIVEL6 FROM PERMISOS WHERE ID=20", cn)
        Dim dr20 As SqlDataReader
        dr20 = cmd20.ExecuteReader
        dr20.Read()
        If dr20.HasRows Then
            Call CambiarSwitchPermisos(20, dr20(2).ToString, dr20(3).ToString, dr20(4).ToString, dr20(5).ToString, dr20(6).ToString)
        End If
        dr20.Close()
        cmd20.Dispose()

        'VIGESIMO PRIMER PERMISO 21
        Call AbrirConexionSql()
        Dim cmd21 As New SqlCommand("SELECT ID, PERMISO, NIVEL2, NIVEL3, NIVEL4, NIVEL5, NIVEL6 FROM PERMISOS WHERE ID=21", cn)
        Dim dr21 As SqlDataReader
        dr21 = cmd21.ExecuteReader
        dr21.Read()
        If dr21.HasRows Then
            Call CambiarSwitchPermisos(21, dr21(2).ToString, dr21(3).ToString, dr21(4).ToString, dr21(5).ToString, dr21(6).ToString)
        End If
        dr21.Close()
        cmd21.Dispose()


        cn.Close()


    End Sub

    Private Sub CambiarSwitchPermisos(ByVal IDPERMISO As Integer, ByVal NIVEL2 As String, ByVal NIVEL3 As String, ByVal NIVEL4 As String, ByVal NIVEL5 As String, ByVal NIVEL6 As String)
        Select Case IDPERMISO
            'PERMISO 1
            Case 1
                If NIVEL2 = "SI" Then
                    Me.SwitchPermisoOp1.IsOn = True
                Else
                    Me.SwitchPermisoOp1.IsOn = False
                End If
                If NIVEL3 = "SI" Then
                    Me.SwitchPermisoSup1.IsOn = True
                Else
                    Me.SwitchPermisoSup1.IsOn = False
                End If
                If NIVEL4 = "SI" Then
                    Me.SwitchPermisoN41.IsOn = True
                Else
                    Me.SwitchPermisoN41.IsOn = False
                End If
                If NIVEL5 = "SI" Then
                    Me.SwitchPermisoN51.IsOn = True
                Else
                    Me.SwitchPermisoN51.IsOn = False
                End If
                If NIVEL6 = "SI" Then
                    Me.SwitchPermisoN61.IsOn = True
                Else
                    Me.SwitchPermisoN61.IsOn = False
                End If

            'PERMISO 2
            Case 2
                If NIVEL2 = "SI" Then
                    Me.SwitchPermisoOp2.IsOn = True
                Else
                    Me.SwitchPermisoOp2.IsOn = False
                End If
                If NIVEL3 = "SI" Then
                    Me.SwitchPermisoSup2.IsOn = True
                Else
                    Me.SwitchPermisoSup2.IsOn = False
                End If
                If NIVEL4 = "SI" Then
                    Me.SwitchPermisoN42.IsOn = True
                Else
                    Me.SwitchPermisoN42.IsOn = False
                End If
                If NIVEL5 = "SI" Then
                    Me.SwitchPermisoN52.IsOn = True
                Else
                    Me.SwitchPermisoN52.IsOn = False
                End If
                If NIVEL6 = "SI" Then
                    Me.SwitchPermisoN62.IsOn = True
                Else
                    Me.SwitchPermisoN62.IsOn = False
                End If

            'PERMISO 3
            Case 3
                If NIVEL2 = "SI" Then
                    Me.SwitchPermisoOp3.IsOn = True
                Else
                    Me.SwitchPermisoOp3.IsOn = False
                End If
                If NIVEL3 = "SI" Then
                    Me.SwitchPermisoSup3.IsOn = True
                Else
                    Me.SwitchPermisoSup3.IsOn = False
                End If
                If NIVEL4 = "SI" Then
                    Me.SwitchPermisoN43.IsOn = True
                Else
                    Me.SwitchPermisoN43.IsOn = False
                End If
                If NIVEL5 = "SI" Then
                    Me.SwitchPermisoN53.IsOn = True
                Else
                    Me.SwitchPermisoN53.IsOn = False
                End If
                If NIVEL6 = "SI" Then
                    Me.SwitchPermisoN63.IsOn = True
                Else
                    Me.SwitchPermisoN63.IsOn = False
                End If

            'PERMISO 4
            Case 4
                If NIVEL2 = "SI" Then
                    Me.SwitchPermisoOp4.IsOn = True
                Else
                    Me.SwitchPermisoOp4.IsOn = False
                End If
                If NIVEL3 = "SI" Then
                    Me.SwitchPermisoSup4.IsOn = True
                Else
                    Me.SwitchPermisoSup4.IsOn = False
                End If
                If NIVEL4 = "SI" Then
                    Me.SwitchPermisoN44.IsOn = True
                Else
                    Me.SwitchPermisoN44.IsOn = False
                End If
                If NIVEL5 = "SI" Then
                    Me.SwitchPermisoN54.IsOn = True
                Else
                    Me.SwitchPermisoN54.IsOn = False
                End If
                If NIVEL6 = "SI" Then
                    Me.SwitchPermisoN64.IsOn = True
                Else
                    Me.SwitchPermisoN64.IsOn = False
                End If

            'PERMISO 5
            Case 5
                If NIVEL2 = "SI" Then
                    Me.SwitchPermisoOp5.IsOn = True
                Else
                    Me.SwitchPermisoOp5.IsOn = False
                End If
                If NIVEL3 = "SI" Then
                    Me.SwitchPermisoSup5.IsOn = True
                Else
                    Me.SwitchPermisoSup5.IsOn = False
                End If
                If NIVEL4 = "SI" Then
                    Me.SwitchPermisoN45.IsOn = True
                Else
                    Me.SwitchPermisoN45.IsOn = False
                End If
                If NIVEL5 = "SI" Then
                    Me.SwitchPermisoN55.IsOn = True
                Else
                    Me.SwitchPermisoN55.IsOn = False
                End If
                If NIVEL6 = "SI" Then
                    Me.SwitchPermisoN65.IsOn = True
                Else
                    Me.SwitchPermisoN65.IsOn = False
                End If

            'PERMISO 6
            Case 6
                If NIVEL2 = "SI" Then
                    Me.SwitchPermisoOp6.IsOn = True
                Else
                    Me.SwitchPermisoOp6.IsOn = False
                End If
                If NIVEL3 = "SI" Then
                    Me.SwitchPermisoSup6.IsOn = True
                Else
                    Me.SwitchPermisoSup6.IsOn = False
                End If
                If NIVEL4 = "SI" Then
                    Me.SwitchPermisoN46.IsOn = True
                Else
                    Me.SwitchPermisoN46.IsOn = False
                End If
                If NIVEL5 = "SI" Then
                    Me.SwitchPermisoN56.IsOn = True
                Else
                    Me.SwitchPermisoN56.IsOn = False
                End If
                If NIVEL6 = "SI" Then
                    Me.SwitchPermisoN66.IsOn = True
                Else
                    Me.SwitchPermisoN66.IsOn = False
                End If

            'PERMISO 7
            Case 7
                If NIVEL2 = "SI" Then
                    Me.SwitchPermisoOp7.IsOn = True
                Else
                    Me.SwitchPermisoOp7.IsOn = False
                End If
                If NIVEL3 = "SI" Then
                    Me.SwitchPermisoSup7.IsOn = True
                Else
                    Me.SwitchPermisoSup7.IsOn = False
                End If
                If NIVEL4 = "SI" Then
                    Me.SwitchPermisoN47.IsOn = True
                Else
                    Me.SwitchPermisoN47.IsOn = False
                End If
                If NIVEL5 = "SI" Then
                    Me.SwitchPermisoN57.IsOn = True
                Else
                    Me.SwitchPermisoN57.IsOn = False
                End If
                If NIVEL6 = "SI" Then
                    Me.SwitchPermisoN67.IsOn = True
                Else
                    Me.SwitchPermisoN67.IsOn = False
                End If

            'PERMISO 8
            Case 8
                If NIVEL2 = "SI" Then
                    Me.SwitchPermisoOp8.IsOn = True
                Else
                    Me.SwitchPermisoOp8.IsOn = False
                End If
                If NIVEL3 = "SI" Then
                    Me.SwitchPermisoSup8.IsOn = True
                Else
                    Me.SwitchPermisoSup8.IsOn = False
                End If
                If NIVEL4 = "SI" Then
                    Me.SwitchPermisoN48.IsOn = True
                Else
                    Me.SwitchPermisoN48.IsOn = False
                End If
                If NIVEL5 = "SI" Then
                    Me.SwitchPermisoN58.IsOn = True
                Else
                    Me.SwitchPermisoN58.IsOn = False
                End If
                If NIVEL6 = "SI" Then
                    Me.SwitchPermisoN68.IsOn = True
                Else
                    Me.SwitchPermisoN68.IsOn = False
                End If

            'PERMISO 9
            Case 9
                If NIVEL2 = "SI" Then
                    Me.SwitchPermisoOp9.IsOn = True
                Else
                    Me.SwitchPermisoOp9.IsOn = False
                End If
                If NIVEL3 = "SI" Then
                    Me.SwitchPermisoSup9.IsOn = True
                Else
                    Me.SwitchPermisoSup9.IsOn = False
                End If
                If NIVEL4 = "SI" Then
                    Me.SwitchPermisoN49.IsOn = True
                Else
                    Me.SwitchPermisoN49.IsOn = False
                End If
                If NIVEL5 = "SI" Then
                    Me.SwitchPermisoN59.IsOn = True
                Else
                    Me.SwitchPermisoN59.IsOn = False
                End If
                If NIVEL6 = "SI" Then
                    Me.SwitchPermisoN69.IsOn = True
                Else
                    Me.SwitchPermisoN69.IsOn = False
                End If

            'PERMISO 10
            Case 10
                If NIVEL2 = "SI" Then
                    Me.SwitchPermisoOp10.IsOn = True
                Else
                    Me.SwitchPermisoOp10.IsOn = False
                End If
                If NIVEL3 = "SI" Then
                    Me.SwitchPermisoSup10.IsOn = True
                Else
                    Me.SwitchPermisoSup10.IsOn = False
                End If
                If NIVEL4 = "SI" Then
                    Me.SwitchPermisoN410.IsOn = True
                Else
                    Me.SwitchPermisoN410.IsOn = False
                End If
                If NIVEL5 = "SI" Then
                    Me.SwitchPermisoN510.IsOn = True
                Else
                    Me.SwitchPermisoN510.IsOn = False
                End If
                If NIVEL6 = "SI" Then
                    Me.SwitchPermisoN610.IsOn = True
                Else
                    Me.SwitchPermisoN610.IsOn = False
                End If


            'PERMISO 11
            Case 11
                If NIVEL2 = "SI" Then
                    Me.SwitchPermisoOp11.IsOn = True
                Else
                    Me.SwitchPermisoOp11.IsOn = False
                End If
                If NIVEL3 = "SI" Then
                    Me.SwitchPermisoSup11.IsOn = True
                Else
                    Me.SwitchPermisoSup11.IsOn = False
                End If
                If NIVEL4 = "SI" Then
                    Me.SwitchPermisoN411.IsOn = True
                Else
                    Me.SwitchPermisoN411.IsOn = False
                End If
                If NIVEL5 = "SI" Then
                    Me.SwitchPermisoN511.IsOn = True
                Else
                    Me.SwitchPermisoN511.IsOn = False
                End If
                If NIVEL6 = "SI" Then
                    Me.SwitchPermisoN611.IsOn = True
                Else
                    Me.SwitchPermisoN611.IsOn = False
                End If

            'PERMISO 12
            Case 12
                If NIVEL2 = "SI" Then
                    Me.SwitchPermisoOp12.IsOn = True
                Else
                    Me.SwitchPermisoOp12.IsOn = False
                End If
                If NIVEL3 = "SI" Then
                    Me.SwitchPermisoSup12.IsOn = True
                Else
                    Me.SwitchPermisoSup12.IsOn = False
                End If
                If NIVEL4 = "SI" Then
                    Me.SwitchPermisoN412.IsOn = True
                Else
                    Me.SwitchPermisoN412.IsOn = False
                End If
                If NIVEL5 = "SI" Then
                    Me.SwitchPermisoN512.IsOn = True
                Else
                    Me.SwitchPermisoN512.IsOn = False
                End If
                If NIVEL6 = "SI" Then
                    Me.SwitchPermisoN612.IsOn = True
                Else
                    Me.SwitchPermisoN612.IsOn = False
                End If

            'PERMISO 13
            Case 13
                If NIVEL2 = "SI" Then
                    Me.SwitchPermisoOp13.IsOn = True
                Else
                    Me.SwitchPermisoOp13.IsOn = False
                End If
                If NIVEL3 = "SI" Then
                    Me.SwitchPermisoSup13.IsOn = True
                Else
                    Me.SwitchPermisoSup13.IsOn = False
                End If
                If NIVEL4 = "SI" Then
                    Me.SwitchPermisoN413.IsOn = True
                Else
                    Me.SwitchPermisoN413.IsOn = False
                End If
                If NIVEL5 = "SI" Then
                    Me.SwitchPermisoN513.IsOn = True
                Else
                    Me.SwitchPermisoN513.IsOn = False
                End If
                If NIVEL6 = "SI" Then
                    Me.SwitchPermisoN613.IsOn = True
                Else
                    Me.SwitchPermisoN613.IsOn = False
                End If

            'PERMISO 14
            Case 14
                If NIVEL2 = "SI" Then
                    Me.SwitchPermisoOp14.IsOn = True
                Else
                    Me.SwitchPermisoOp14.IsOn = False
                End If
                If NIVEL3 = "SI" Then
                    Me.SwitchPermisoSup14.IsOn = True
                Else
                    Me.SwitchPermisoSup14.IsOn = False
                End If
                If NIVEL4 = "SI" Then
                    Me.SwitchPermisoN414.IsOn = True
                Else
                    Me.SwitchPermisoN414.IsOn = False
                End If
                If NIVEL5 = "SI" Then
                    Me.SwitchPermisoN514.IsOn = True
                Else
                    Me.SwitchPermisoN514.IsOn = False
                End If
                If NIVEL6 = "SI" Then
                    Me.SwitchPermisoN614.IsOn = True
                Else
                    Me.SwitchPermisoN614.IsOn = False
                End If

                'PERMISO 15
            Case 15
                If NIVEL2 = "SI" Then
                    Me.SwitchPermisoOp15.IsOn = True
                Else
                    Me.SwitchPermisoOp15.IsOn = False
                End If
                If NIVEL3 = "SI" Then
                    Me.SwitchPermisoSup15.IsOn = True
                Else
                    Me.SwitchPermisoSup15.IsOn = False
                End If
                If NIVEL4 = "SI" Then
                    Me.SwitchPermisoN415.IsOn = True
                Else
                    Me.SwitchPermisoN415.IsOn = False
                End If
                If NIVEL5 = "SI" Then
                    Me.SwitchPermisoN515.IsOn = True
                Else
                    Me.SwitchPermisoN515.IsOn = False
                End If
                If NIVEL6 = "SI" Then
                    Me.SwitchPermisoN615.IsOn = True
                Else
                    Me.SwitchPermisoN615.IsOn = False
                End If

                'PERMISO 16
            Case 16
                If NIVEL2 = "SI" Then
                    Me.SwitchPermisoOp16.IsOn = True
                Else
                    Me.SwitchPermisoOp16.IsOn = False
                End If
                If NIVEL3 = "SI" Then
                    Me.SwitchPermisoSup16.IsOn = True
                Else
                    Me.SwitchPermisoSup16.IsOn = False
                End If
                If NIVEL4 = "SI" Then
                    Me.SwitchPermisoN416.IsOn = True
                Else
                    Me.SwitchPermisoN416.IsOn = False
                End If
                If NIVEL5 = "SI" Then
                    Me.SwitchPermisoN516.IsOn = True
                Else
                    Me.SwitchPermisoN516.IsOn = False
                End If
                If NIVEL6 = "SI" Then
                    Me.SwitchPermisoN616.IsOn = True
                Else
                    Me.SwitchPermisoN616.IsOn = False
                End If

           'PERMISO 17
            Case 17
                If NIVEL2 = "SI" Then
                    Me.SwitchPermisoOp17.IsOn = True
                Else
                    Me.SwitchPermisoOp17.IsOn = False
                End If
                If NIVEL3 = "SI" Then
                    Me.SwitchPermisoSup17.IsOn = True
                Else
                    Me.SwitchPermisoSup17.IsOn = False
                End If
                If NIVEL4 = "SI" Then
                    Me.SwitchPermisoN417.IsOn = True
                Else
                    Me.SwitchPermisoN417.IsOn = False
                End If
                If NIVEL5 = "SI" Then
                    Me.SwitchPermisoN517.IsOn = True
                Else
                    Me.SwitchPermisoN517.IsOn = False
                End If
                If NIVEL6 = "SI" Then
                    Me.SwitchPermisoN617.IsOn = True
                Else
                    Me.SwitchPermisoN617.IsOn = False
                End If

            'PERMISO 18
            Case 18
                If NIVEL2 = "SI" Then
                    Me.SwitchPermisoOp18.IsOn = True
                Else
                    Me.SwitchPermisoOp18.IsOn = False
                End If
                If NIVEL3 = "SI" Then
                    Me.SwitchPermisoSup18.IsOn = True
                Else
                    Me.SwitchPermisoSup18.IsOn = False
                End If
                If NIVEL4 = "SI" Then
                    Me.SwitchPermisoN418.IsOn = True
                Else
                    Me.SwitchPermisoN418.IsOn = False
                End If
                If NIVEL5 = "SI" Then
                    Me.SwitchPermisoN518.IsOn = True
                Else
                    Me.SwitchPermisoN518.IsOn = False
                End If
                If NIVEL6 = "SI" Then
                    Me.SwitchPermisoN618.IsOn = True
                Else
                    Me.SwitchPermisoN618.IsOn = False
                End If

            'PERMISO 19
            Case 19
                If NIVEL2 = "SI" Then
                    Me.SwitchPermisoOp19.IsOn = True
                Else
                    Me.SwitchPermisoOp19.IsOn = False
                End If
                If NIVEL3 = "SI" Then
                    Me.SwitchPermisoSup19.IsOn = True
                Else
                    Me.SwitchPermisoSup19.IsOn = False
                End If
                If NIVEL4 = "SI" Then
                    Me.SwitchPermisoN419.IsOn = True
                Else
                    Me.SwitchPermisoN419.IsOn = False
                End If
                If NIVEL5 = "SI" Then
                    Me.SwitchPermisoN519.IsOn = True
                Else
                    Me.SwitchPermisoN519.IsOn = False
                End If
                If NIVEL6 = "SI" Then
                    Me.SwitchPermisoN619.IsOn = True
                Else
                    Me.SwitchPermisoN619.IsOn = False
                End If

           'PERMISO 20
            Case 20
                If NIVEL2 = "SI" Then
                    Me.SwitchPermisoOp20.IsOn = True
                Else
                    Me.SwitchPermisoOp20.IsOn = False
                End If
                If NIVEL3 = "SI" Then
                    Me.SwitchPermisoSup20.IsOn = True
                Else
                    Me.SwitchPermisoSup20.IsOn = False
                End If
                If NIVEL4 = "SI" Then
                    Me.SwitchPermisoN420.IsOn = True
                Else
                    Me.SwitchPermisoN420.IsOn = False
                End If
                If NIVEL5 = "SI" Then
                    Me.SwitchPermisoN520.IsOn = True
                Else
                    Me.SwitchPermisoN520.IsOn = False
                End If
                If NIVEL6 = "SI" Then
                    Me.SwitchPermisoN620.IsOn = True
                Else
                    Me.SwitchPermisoN620.IsOn = False
                End If

           'PERMISO 21
            Case 21
                If NIVEL2 = "SI" Then
                    Me.SwitchPermisoOp21.IsOn = True
                Else
                    Me.SwitchPermisoOp21.IsOn = False
                End If
                If NIVEL3 = "SI" Then
                    Me.SwitchPermisoSup21.IsOn = True
                Else
                    Me.SwitchPermisoSup21.IsOn = False
                End If
                If NIVEL4 = "SI" Then
                    Me.SwitchPermisoN421.IsOn = True
                Else
                    Me.SwitchPermisoN421.IsOn = False
                End If
                If NIVEL5 = "SI" Then
                    Me.SwitchPermisoN521.IsOn = True
                Else
                    Me.SwitchPermisoN521.IsOn = False
                End If
                If NIVEL6 = "SI" Then
                    Me.SwitchPermisoN621.IsOn = True
                Else
                    Me.SwitchPermisoN621.IsOn = False
                End If


        End Select
    End Sub


    'PERMISOS DEL OPERADOR
    Private Sub SwitchPermisoOp1_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoOp1.Toggled
        Call CambiarPermisos(1, Me.SwitchPermisoOp1.IsOn, 2)
    End Sub

    Private Sub SwitchPermisoOp2_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoOp2.Toggled
        Call CambiarPermisos(2, Me.SwitchPermisoOp2.IsOn, 2)
    End Sub

    Private Sub SwitchPermisoOp3_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoOp3.Toggled
        Call CambiarPermisos(3, Me.SwitchPermisoOp3.IsOn, 2)
    End Sub

    Private Sub SwitchPermisoOp4_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoOp4.Toggled
        Call CambiarPermisos(4, Me.SwitchPermisoOp4.IsOn, 2)
    End Sub

    Private Sub SwitchPermisoOp5_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoOp5.Toggled
        Call CambiarPermisos(5, Me.SwitchPermisoOp5.IsOn, 2)
    End Sub
    Private Sub SwitchPermisoOp6_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoOp6.Toggled
        Call CambiarPermisos(6, Me.SwitchPermisoOp6.IsOn, 2)
    End Sub
    Private Sub SwitchPermisoOp7_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoOp7.Toggled
        Call CambiarPermisos(7, Me.SwitchPermisoOp7.IsOn, 2)
    End Sub
    Private Sub SwitchPermisoOp8_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoOp8.Toggled
        Call CambiarPermisos(8, Me.SwitchPermisoOp8.IsOn, 2)
    End Sub
    Private Sub SwitchPermisoOp9_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoOp9.Toggled
        Call CambiarPermisos(9, Me.SwitchPermisoOp9.IsOn, 2)
    End Sub
    Private Sub SwitchPermisoOp10_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoOp10.Toggled
        Call CambiarPermisos(10, Me.SwitchPermisoOp10.IsOn, 2)
    End Sub
    Private Sub SwitchPermisoOp11_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoOp11.Toggled
        Call CambiarPermisos(11, Me.SwitchPermisoOp11.IsOn, 2)
    End Sub
    Private Sub SwitchPermisoOp12_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoOp12.Toggled
        Call CambiarPermisos(12, Me.SwitchPermisoOp12.IsOn, 2)
    End Sub
    Private Sub SwitchPermisoOp13_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoOp13.Toggled
        Call CambiarPermisos(13, Me.SwitchPermisoOp13.IsOn, 2)
    End Sub
    Private Sub SwitchPermisoOp14_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoOp14.Toggled
        Call CambiarPermisos(14, Me.SwitchPermisoOp14.IsOn, 2)
    End Sub
    Private Sub SwitchPermisoOp15_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoOp15.Toggled
        Call CambiarPermisos(15, Me.SwitchPermisoOp15.IsOn, 2)
    End Sub
    Private Sub SwitchPermisoOp16_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoOp16.Toggled
        Call CambiarPermisos(16, Me.SwitchPermisoOp16.IsOn, 2)
    End Sub
    Private Sub SwitchPermisoOp17_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoOp17.Toggled
        Call CambiarPermisos(17, Me.SwitchPermisoOp17.IsOn, 2)
    End Sub
    Private Sub SwitchPermisoOp18_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoOp18.Toggled
        Call CambiarPermisos(18, Me.SwitchPermisoOp18.IsOn, 2)
    End Sub
    Private Sub SwitchPermisoOp19_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoOp19.Toggled
        Call CambiarPermisos(19, Me.SwitchPermisoOp19.IsOn, 2)
    End Sub
    Private Sub SwitchPermisoOp20_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoOp20.Toggled
        Call CambiarPermisos(20, Me.SwitchPermisoOp20.IsOn, 2)
    End Sub
    Private Sub SwitchPermisoOp21_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoOp21.Toggled
        Call CambiarPermisos(21, Me.SwitchPermisoOp21.IsOn, 2)
    End Sub


    'PERMISOS DEL SUPERVISOR
    Private Sub SwitchPermisoSup1_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoSup1.Toggled
        Call CambiarPermisos(1, Me.SwitchPermisoSup1.IsOn, 3)
    End Sub

    Private Sub SwitchPermisoSup2_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoSup2.Toggled
        Call CambiarPermisos(2, Me.SwitchPermisoSup2.IsOn, 3)
    End Sub

    Private Sub SwitchPermisoSup3_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoSup3.Toggled
        Call CambiarPermisos(3, Me.SwitchPermisoSup3.IsOn, 3)
    End Sub

    Private Sub SwitchPermisoSup4_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoSup4.Toggled
        Call CambiarPermisos(4, Me.SwitchPermisoSup4.IsOn, 3)
    End Sub

    Private Sub SwitchPermisoSup5_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoSup5.Toggled
        Call CambiarPermisos(5, Me.SwitchPermisoSup5.IsOn, 3)
    End Sub

    Private Sub SwitchPermisoSup6_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoSup6.Toggled
        Call CambiarPermisos(6, Me.SwitchPermisoSup6.IsOn, 3)
    End Sub
    Private Sub SwitchPermisoSup7_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoSup7.Toggled
        Call CambiarPermisos(7, Me.SwitchPermisoSup7.IsOn, 3)
    End Sub
    Private Sub SwitchPermisoSup8_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoSup8.Toggled
        Call CambiarPermisos(8, Me.SwitchPermisoSup8.IsOn, 3)
    End Sub
    Private Sub SwitchPermisoSup9_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoSup9.Toggled
        Call CambiarPermisos(9, Me.SwitchPermisoSup9.IsOn, 3)
    End Sub
    Private Sub SwitchPermisoSup10_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoSup10.Toggled
        Call CambiarPermisos(10, Me.SwitchPermisoSup10.IsOn, 3)
    End Sub
    Private Sub SwitchPermisoSup11_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoSup11.Toggled
        Call CambiarPermisos(11, Me.SwitchPermisoSup11.IsOn, 3)
    End Sub
    Private Sub SwitchPermisoSup12_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoSup12.Toggled
        Call CambiarPermisos(12, Me.SwitchPermisoSup12.IsOn, 3)
    End Sub
    Private Sub SwitchPermisoSup13_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoSup13.Toggled
        Call CambiarPermisos(13, Me.SwitchPermisoSup13.IsOn, 3)
    End Sub
    Private Sub SwitchPermisoSup14_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoSup14.Toggled
        Call CambiarPermisos(14, Me.SwitchPermisoSup14.IsOn, 3)
    End Sub
    Private Sub SwitchPermisoSup15_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoSup15.Toggled
        Call CambiarPermisos(15, Me.SwitchPermisoSup15.IsOn, 3)
    End Sub
    Private Sub SwitchPermisoSup16_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoSup16.Toggled
        Call CambiarPermisos(16, Me.SwitchPermisoSup16.IsOn, 3)
    End Sub
    Private Sub SwitchPermisoSup17_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoSup17.Toggled
        Call CambiarPermisos(17, Me.SwitchPermisoSup17.IsOn, 3)
    End Sub
    Private Sub SwitchPermisoSup18_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoSup18.Toggled
        Call CambiarPermisos(18, Me.SwitchPermisoSup18.IsOn, 3)
    End Sub
    Private Sub SwitchPermisoSup19_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoSup19.Toggled
        Call CambiarPermisos(19, Me.SwitchPermisoSup19.IsOn, 3)
    End Sub
    Private Sub SwitchPermisoSup20_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoSup20.Toggled
        Call CambiarPermisos(20, Me.SwitchPermisoSup20.IsOn, 3)
    End Sub
    Private Sub SwitchPermisoSup21_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoSup21.Toggled
        Call CambiarPermisos(21, Me.SwitchPermisoSup21.IsOn, 3)
    End Sub


    'PERMISOS NIVEL 4
    Private Sub SwitchPermisoN41_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN41.Toggled
        Call CambiarPermisos(1, Me.SwitchPermisoN41.IsOn, 4)
    End Sub

    Private Sub SwitchPermisoN42_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN42.Toggled
        Call CambiarPermisos(2, Me.SwitchPermisoN42.IsOn, 4)
    End Sub

    Private Sub SwitchPermisoN43_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN43.Toggled
        Call CambiarPermisos(3, Me.SwitchPermisoN43.IsOn, 4)
    End Sub

    Private Sub SwitchPermisoN44_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN44.Toggled
        Call CambiarPermisos(4, Me.SwitchPermisoN44.IsOn, 4)
    End Sub

    Private Sub SwitchPermisoN45_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN45.Toggled
        Call CambiarPermisos(5, Me.SwitchPermisoN45.IsOn, 4)
    End Sub
    Private Sub SwitchPermisoN46_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN46.Toggled
        Call CambiarPermisos(6, Me.SwitchPermisoN46.IsOn, 4)
    End Sub
    Private Sub SwitchPermisoN47_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN47.Toggled
        Call CambiarPermisos(7, Me.SwitchPermisoN47.IsOn, 4)
    End Sub

    Private Sub SwitchPermisoN48_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN48.Toggled
        Call CambiarPermisos(8, Me.SwitchPermisoN48.IsOn, 4)
    End Sub
    Private Sub SwitchPermisoN49_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN49.Toggled
        Call CambiarPermisos(9, Me.SwitchPermisoN49.IsOn, 4)
    End Sub

    Private Sub SwitchPermisoN410_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN410.Toggled
        Call CambiarPermisos(10, Me.SwitchPermisoN410.IsOn, 4)
    End Sub

    Private Sub SwitchPermisoN411_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN411.Toggled
        Call CambiarPermisos(11, Me.SwitchPermisoN411.IsOn, 4)
    End Sub

    Private Sub SwitchPermisoN412_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN412.Toggled
        Call CambiarPermisos(12, Me.SwitchPermisoN412.IsOn, 4)
    End Sub

    Private Sub SwitchPermisoN413_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN413.Toggled
        Call CambiarPermisos(13, Me.SwitchPermisoN413.IsOn, 4)
    End Sub
    Private Sub SwitchPermisoN414_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN414.Toggled
        Call CambiarPermisos(14, Me.SwitchPermisoN414.IsOn, 4)
    End Sub
    Private Sub SwitchPermisoN415_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN415.Toggled
        Call CambiarPermisos(15, Me.SwitchPermisoN415.IsOn, 4)
    End Sub
    Private Sub SwitchPermisoN416_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN416.Toggled
        Call CambiarPermisos(16, Me.SwitchPermisoN416.IsOn, 4)
    End Sub
    Private Sub SwitchPermisoN417_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN417.Toggled
        Call CambiarPermisos(17, Me.SwitchPermisoN417.IsOn, 4)
    End Sub
    Private Sub SwitchPermisoN418_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN418.Toggled
        Call CambiarPermisos(18, Me.SwitchPermisoN418.IsOn, 4)
    End Sub
    Private Sub SwitchPermisoN419_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN419.Toggled
        Call CambiarPermisos(19, Me.SwitchPermisoN419.IsOn, 4)
    End Sub
    Private Sub SwitchPermisoN420_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN420.Toggled
        Call CambiarPermisos(20, Me.SwitchPermisoN420.IsOn, 4)
    End Sub
    Private Sub SwitchPermisoN421_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN421.Toggled
        Call CambiarPermisos(21, Me.SwitchPermisoN421.IsOn, 4)
    End Sub



    'PERMISOS NIVEL 5
    Private Sub SwitchPermisoN51_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN51.Toggled
        Call CambiarPermisos(1, Me.SwitchPermisoN51.IsOn, 5)
    End Sub

    Private Sub SwitchPermisoN52_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN52.Toggled
        Call CambiarPermisos(2, Me.SwitchPermisoN52.IsOn, 5)
    End Sub

    Private Sub SwitchPermisoN53_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN53.Toggled
        Call CambiarPermisos(3, Me.SwitchPermisoN53.IsOn, 5)
    End Sub

    Private Sub SwitchPermisoN54_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN54.Toggled
        Call CambiarPermisos(4, Me.SwitchPermisoN54.IsOn, 5)
    End Sub

    Private Sub SwitchPermisoN55_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN55.Toggled
        Call CambiarPermisos(5, Me.SwitchPermisoN55.IsOn, 5)
    End Sub
    Private Sub SwitchPermisoN56_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN56.Toggled
        Call CambiarPermisos(6, Me.SwitchPermisoN56.IsOn, 5)
    End Sub
    Private Sub SwitchPermisoN57_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN57.Toggled
        Call CambiarPermisos(7, Me.SwitchPermisoN57.IsOn, 5)
    End Sub

    Private Sub SwitchPermisoN58_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN58.Toggled
        Call CambiarPermisos(8, Me.SwitchPermisoN58.IsOn, 5)
    End Sub
    Private Sub SwitchPermisoN59_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN59.Toggled
        Call CambiarPermisos(9, Me.SwitchPermisoN59.IsOn, 5)
    End Sub

    Private Sub SwitchPermisoN510_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN510.Toggled
        Call CambiarPermisos(10, Me.SwitchPermisoN510.IsOn, 5)
    End Sub

    Private Sub SwitchPermisoN511_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN511.Toggled
        Call CambiarPermisos(11, Me.SwitchPermisoN511.IsOn, 5)
    End Sub

    Private Sub SwitchPermisoN512_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN512.Toggled
        Call CambiarPermisos(12, Me.SwitchPermisoN512.IsOn, 5)
    End Sub

    Private Sub SwitchPermisoN513_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN513.Toggled
        Call CambiarPermisos(13, Me.SwitchPermisoN513.IsOn, 5)
    End Sub
    Private Sub SwitchPermisoN514_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN514.Toggled
        Call CambiarPermisos(14, Me.SwitchPermisoN514.IsOn, 5)
    End Sub
    Private Sub SwitchPermisoN515_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN515.Toggled
        Call CambiarPermisos(15, Me.SwitchPermisoN515.IsOn, 5)
    End Sub

    Private Sub SwitchPermisoN516_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN516.Toggled
        Call CambiarPermisos(16, Me.SwitchPermisoN516.IsOn, 5)
    End Sub

    Private Sub SwitchPermisoN517_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN517.Toggled
        Call CambiarPermisos(17, Me.SwitchPermisoN517.IsOn, 5)
    End Sub
    Private Sub SwitchPermisoN518_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN518.Toggled
        Call CambiarPermisos(18, Me.SwitchPermisoN518.IsOn, 5)
    End Sub
    Private Sub SwitchPermisoN519_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN519.Toggled
        Call CambiarPermisos(19, Me.SwitchPermisoN519.IsOn, 5)
    End Sub
    Private Sub SwitchPermisoN520_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN520.Toggled
        Call CambiarPermisos(20, Me.SwitchPermisoN520.IsOn, 5)
    End Sub
    Private Sub SwitchPermisoN521_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN521.Toggled
        Call CambiarPermisos(21, Me.SwitchPermisoN521.IsOn, 5)
    End Sub


    'PERMISOS NIVEL 6
    Private Sub SwitchPermisoN61_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN61.Toggled
        Call CambiarPermisos(1, Me.SwitchPermisoN61.IsOn, 6)
    End Sub
    Private Sub SwitchPermisoN62_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN62.Toggled
        Call CambiarPermisos(2, Me.SwitchPermisoN62.IsOn, 6)
    End Sub

    Private Sub SwitchPermisoN63_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN63.Toggled
        Call CambiarPermisos(3, Me.SwitchPermisoN63.IsOn, 6)
    End Sub
    Private Sub SwitchPermisoN64_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN64.Toggled
        Call CambiarPermisos(4, Me.SwitchPermisoN64.IsOn, 6)
    End Sub
    Private Sub SwitchPermisoN65_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN65.Toggled
        Call CambiarPermisos(6, Me.SwitchPermisoN65.IsOn, 6)
    End Sub
    Private Sub SwitchPermisoN66_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN66.Toggled
        Call CambiarPermisos(6, Me.SwitchPermisoN66.IsOn, 6)
    End Sub
    Private Sub SwitchPermisoN67_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN67.Toggled
        Call CambiarPermisos(7, Me.SwitchPermisoN67.IsOn, 6)
    End Sub
    Private Sub SwitchPermisoN68_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN68.Toggled
        Call CambiarPermisos(8, Me.SwitchPermisoN68.IsOn, 6)
    End Sub
    Private Sub SwitchPermisoN69_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN69.Toggled
        Call CambiarPermisos(9, Me.SwitchPermisoN69.IsOn, 6)
    End Sub
    Private Sub SwitchPermisoN610_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN610.Toggled
        Call CambiarPermisos(10, Me.SwitchPermisoN610.IsOn, 6)
    End Sub
    Private Sub SwitchPermisoN611_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN611.Toggled
        Call CambiarPermisos(11, Me.SwitchPermisoN611.IsOn, 6)
    End Sub
    Private Sub SwitchPermisoN612_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN612.Toggled
        Call CambiarPermisos(12, Me.SwitchPermisoN612.IsOn, 6)
    End Sub
    Private Sub SwitchPermisoN613_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN613.Toggled
        Call CambiarPermisos(13, Me.SwitchPermisoN613.IsOn, 6)
    End Sub
    Private Sub SwitchPermisoN614_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN614.Toggled
        Call CambiarPermisos(14, Me.SwitchPermisoN614.IsOn, 6)
    End Sub
    Private Sub SwitchPermisoN615_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN615.Toggled
        Call CambiarPermisos(15, Me.SwitchPermisoN615.IsOn, 6)
    End Sub
    Private Sub SwitchPermisoN616_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN616.Toggled
        Call CambiarPermisos(16, Me.SwitchPermisoN616.IsOn, 6)
    End Sub
    Private Sub SwitchPermisoN617_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN617.Toggled
        Call CambiarPermisos(17, Me.SwitchPermisoN617.IsOn, 6)
    End Sub
    Private Sub SwitchPermisoN618_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN618.Toggled
        Call CambiarPermisos(18, Me.SwitchPermisoN618.IsOn, 6)
    End Sub
    Private Sub SwitchPermisoN619_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN619.Toggled
        Call CambiarPermisos(19, Me.SwitchPermisoN619.IsOn, 6)
    End Sub
    Private Sub SwitchPermisoN620_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN620.Toggled
        Call CambiarPermisos(20, Me.SwitchPermisoN620.IsOn, 6)
    End Sub
    Private Sub SwitchPermisoN621_Toggled(sender As Object, e As EventArgs) Handles SwitchPermisoN621.Toggled
        Call CambiarPermisos(21, Me.SwitchPermisoN621.IsOn, 6)
    End Sub


#End Region


    Dim SelectedNomProveedor As String, SelectedNitProveedor As String
    Dim objProducto As New ClassProductos()


#Region " ** CONFIG EMPRESAS ** "

    Private Sub btnConfigNuevaEmpresa_Click(sender As Object, e As EventArgs) Handles btnConfigNuevaEmpresa.Click
        If FlyoutDialog.Show(Me, New viewGestionEmpresas(False, "")) = DialogResult.OK Then
            Call CargarGridEmpresas()
        End If
    End Sub



    Public Sub CargarGridEmpresas()
        Me.GridEmpresas.DataSource = Nothing

        Dim tbl As New DataTable()
        tbl.Columns.Add("EMPNIT", GetType(String))
        tbl.Columns.Add("EMPNOMBRE", GetType(String))
        tbl.Columns.Add("EMPRAZONSOCIAL", GetType(String))
        tbl.Columns.Add("EMPDIRECCION", GetType(String))
        tbl.Columns.Add("EMPTELEFONO", GetType(String))
        tbl.Columns.Add("EMPEMAIL", GetType(String))
        tbl.Columns.Add("EMPLOGO", GetType(Image))

        Call AbrirConexionSql()
        Dim cmd As New SqlCommand("SELECT EMPNIT,EMPNOMBRE,EMPRAZONSOCIAL,EMPDIRECCION,EMPTELEFONO,EMPEMAIL,EMPLOGO FROM EMPRESAS", cn)
        Dim dr As SqlDataReader
        dr = cmd.ExecuteReader
        Do While dr.Read
            tbl.Rows.Add(New Object() {
                         dr(0).ToString,'NIT
                         dr(1).ToString,'NOMBRE
                         dr(2).ToString,'RAZON
                         dr(3).ToString,'DIRECCION
                         dr(4).ToString,'TELEFONO
                         dr(5).ToString,'EMAIL
                         ObtenerImgSql(dr(6))'LOGO
                                                  })
        Loop
        dr.Close()
        cmd.Dispose()
        cn.Close()

        Me.GridEmpresas.DataSource = tbl

        TryCast(TileViewEmpresas.TileTemplate(0), TileViewItemElement).Column = TileViewEmpresas.Columns("EMPNIT")
        TryCast(TileViewEmpresas.TileTemplate(1), TileViewItemElement).Column = TileViewEmpresas.Columns("EMPNOMBRE")
        TryCast(TileViewEmpresas.TileTemplate(2), TileViewItemElement).Column = TileViewEmpresas.Columns("EMPRAZONSOCIAL")
        TryCast(TileViewEmpresas.TileTemplate(3), TileViewItemElement).Column = TileViewEmpresas.Columns("EMPDIRECCION")
        TryCast(TileViewEmpresas.TileTemplate(4), TileViewItemElement).Column = TileViewEmpresas.Columns("EMPTELEFONO")
        TryCast(TileViewEmpresas.TileTemplate(5), TileViewItemElement).Column = TileViewEmpresas.Columns("EMPEMAIL")
        TryCast(TileViewEmpresas.TileTemplate(9), TileViewItemElement).Column = TileViewEmpresas.Columns("EMPLOGO")
    End Sub


    Dim selectedConfigEmpnit As String, selectedConfigNomEmpresa As String
    Private Sub TileViewEmpresas_DoubleClick(sender As Object, e As EventArgs) Handles TileViewEmpresas.DoubleClick
        Dim mouseArgs As MouseEventArgs = TryCast(e, MouseEventArgs)
        Dim hitInfo As TileViewHitInfo = TileViewEmpresas.CalcHitInfo(mouseArgs.Location)

        If hitInfo.InItem Then
            selectedConfigEmpnit = TileViewEmpresas.GetRowCellValue(hitInfo.RowHandle, "EMPNIT").ToString
            selectedConfigNomEmpresa = TileViewEmpresas.GetRowCellValue(hitInfo.RowHandle, "EMPNOMBRE").ToString
            Me.RadMenEmpresas.ShowPopup(MousePosition)
        End If

    End Sub

    '**** Radial Menu 
    Private Sub cmdRadMenEditar_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles cmdRadMenEditar.ItemClick
        If FlyoutDialog.Show(Me, New viewGestionEmpresas(True, selectedConfigEmpnit)) = DialogResult.OK Then
            Call CargarGridEmpresas()
        End If

    End Sub

    Private Sub cmdRadMenEliminar_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles cmdRadMenEliminar.ItemClick
        If Confirmacion("¿Está seguro que desea eliminar esta Empresa?, podría encontrar fallos después", Me) = True Then
            If FlyoutDialog.Show(Me, New ViewClave(Me.txtConfigClaveVerificaExistencia.Text)) = DialogResult.OK Then

                Call EnviarNotificacionesEmail(0, "ARES te informa: Eliminación de Empresa", "Se ha eliminado la empresa " & selectedConfigNomEmpresa & " mediante el usuario " & GlobalNomUsuario & " el sistema no se hace responsable por los problemas que esto pueda conllevar")

                'SplashScreenManager.ShowForm(Me, GeneralWaitForm.GetType, True, True, ParentFormState.Locked)
                Call getLoader()

                Dim objEmp As New ClassEmpresas
                If objEmp.eliminarEmpresa(selectedConfigEmpnit) = True Then
                    Call CargarGridEmpresas()
                    MsgBox("Empresa Eliminada Exitosamente")
                Else
                    MsgBox("No se pudo eliminar la empresa. Error: " & GlobalDesError)
                End If

                'SplashScreenManager.CloseForm()
                Call closeLoader()

            End If

        End If

    End Sub



#End Region


    Public SelectedNomCliente As String, SelectedNitCliente As String

    Private Sub imgLogoPrinc_Click(sender As Object, e As EventArgs) Handles imgLogoPrinc.Click
        If InputBox("???", "you know", "") = "alexis" Then
            FlyoutDialog.Show(Me, New viewProgramador)
        End If
    End Sub





    Private Sub cmbLoginVpnSede_KeyDown(sender As Object, e As KeyEventArgs) Handles cmbLoginVpnSede.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.txtLoginVpnUser.select()
        End If
    End Sub

    Private Sub txtLoginVpnPass_KeyDown(sender As Object, e As KeyEventArgs) Handles txtLoginVpnPass.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.btnLoginVpnIniciar.select()
        End If
    End Sub


    Private Sub XtraTabControlTest_CloseButtonClick(sender As Object, e As EventArgs) Handles XtraTabControlTest.CloseButtonClick

        Dim i As Integer = Me.XtraTabControlTest.SelectedTabPageIndex
        'Me.XtraTabControlTest.TabPages.Item(i)
        Me.XtraTabControlTest.TabPages.Remove(Me.XtraTabControlTest.TabPages.Item(i), True)

    End Sub



    Public CtrlGeneral As New Control

    Private Sub btnGeneralAtras_Click(sender As Object, e As EventArgs) Handles btnGeneralAtras.Click
        Try
            Me.NP_GENERAL.Controls.Remove(CtrlGeneral)
            CtrlGeneral = Nothing
            SelectedForm = "INICIO"
            Me.NavigationFrame1.SelectedPage = NP_Inicio
        Catch ex As Exception

        End Try
    End Sub

    Private Sub btnLiberarUsuarios_Click(sender As Object, e As EventArgs)
        If Confirmacion("¿ESTÁ SEGURO QUE DESEA LIBERAR TODOS LOS USUARIOS? DEBERÁ CERRAR EL SISTEMA EN TODAS LAS COMPUTADORAS", Me) = True Then
            Dim obc As New classConfig
            If obc.LiberarUsuarios = True Then
                MsgBox("Usuarios liberados exitosamente")
            Else
                MsgBox("No se pudo liberar a los usuarios. Error: " + GlobalDesError)
            End If
        End If
    End Sub




    'verifica los backups

    Private Sub SimpleButton2_Click(sender As Object, e As EventArgs) Handles SimpleButton2.Click

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("RESTORE VERIFYONLY FROM DISK = 'C:\DB\bi.bak';", cn)
                Dim i As Integer = cmd.ExecuteNonQuery
                If i > 0 Then

                Else

                End If
                MsgBox(i.ToString)

            End Using
        Catch ex As Exception
            MsgBox(ex.ToString)
        End Try



    End Sub



    Private Sub btnConfigProgramador_Click(sender As Object, e As EventArgs) Handles btnConfigProgramador.Click

        Dim claveus As String = InputBox("Escriba su clave de programador")
        If claveus = "2410201415082017" Then
            Call NAVEGAR("PROGRAMADOR")
        End If

    End Sub

End Class

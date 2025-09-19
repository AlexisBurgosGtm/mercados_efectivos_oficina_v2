Imports DevExpress.XtraBars.Docking2010.Customization
Imports DevExpress.XtraSplashScreen

Module NavegarModule

    Dim versionapp As String = "ME Oficina mod 09.2025"


#Region " ** NAVEGAR ** "


    Public Sub NAVEGAR(ByVal VIEW As String)
        If boolLoged = True Then

            Select Case VIEW

                Case "UPDATER"
                    Call NavUpdater()


                Case "PROGRAMADOR"
                    Call NavProgramador()

                Case "BODEGA_DEVOLUCION"
                    Call NavDevolucionBodega()

                Case "HOST"
                    Call NavConfigToken()

                Case "TABS"
                    Call NavMenuTabs()

                Case "CONFIG_FEL"
                    Call NavConfigFel()

                Case "CONFIG_HOST"
                    Call NavConfigHost()

                Case "CONTA_CUENTAS"
                    Call NavConta_Cuentas()
                Case "CONTA_FORMATOS"
                    Call NavConta_Formatos()
                Case "CONTA_POLIZAS"
                    Call NavConta_Polizas()


                Case "MENCARGADATOS"
                    Call NavCargaDatos()

                Case "VPN"
                    Call NavVpn()

                Case "MUNICIPIOS"
                    Call NavMunicipiosDeptos()

                Case "DOCUMENTOS_ELIMINADOS"
                    Call NavDocumentosEliminados()
                Case "BANCOS"
                    Call NavBancos()

                Case "DASHBOARD"
                    Call NavDashboard()


                Case "ORDENPROD"
                    Call NavOrdenProduccion()


                Case "ONLINE_PRECIOS_SUCURSALES"
                    Call NavGestionPreciosSucursales()

                Case "INVENTARIO_ONLINE"
                    Call NavGetInventarioOnline()
                Case "CORTES_ONLINE"
                    Call NavGetCortesOnline()

                Case "VENTAS_ONLINE"
                    Call NavGetVentasOnline()


                Case "INVFISICO"
                    Call NavInvFisico()

                Case "INVENTARIOS"
                    Call NavInventarios()

                Case "INGINV"
                    Call NavInventariosEntradas()

                Case "SALINV"
                    Call NavInventariosSalidas()

                Case "TRASSAL"
                    Call NavTrasSalBod()

                Case "TRASENT"
                    Call NavTrasEntBod()

                Case "TRASENTSUC"
                    Call NavTrasEntSuc()

                Case "TRASSALSUC"
                    Call NavTrasSalSuc()

                Case "PLANTILLAPRODUCTOS"
                    Call NavPlantillaProd()

                Case "INVMINIMOS"
                    Call NavInventariosMinimos()

                Case "CXP"
                    Call NavCxp()

                Case "RUTASCLIENTES"
                    Call NavRutasClientes()

                Case "REPARTIDORES"
                    Call NavMantenimientosRepartidores()

                Case "INVVENCIDOS"
                    Call NavInventariosVencidos()


                Case "SYNC"
                    Call NavSyncTraslados("TIN")

                Case "SYNC_2"
                    Call NavSyncTraslados("TES")

                Case "ONLINE_PREVENTAS"
                    Call NavOnlinePreventas()

                Case "CLIENTES_VEHICULOS"
                    Call NavMantenimientosVehiculos()

                Case "DEVOLUCIONES"
                    Call NavDevoluciones()

                Case "EMBARQUES"
                    Call NavEmbarques()

                Case "BITACORA"
                    Call NavBitacora()

                Case "LOGIN"
                    Call NavLogin()

                Case "MENU"
                    Call NavMenu()

                Case "INICIO"
                    Call NavInicio()

                Case "CONFIG"
                    Call NavConfig()

                Case "VENTAS"
                    Call NavVentas()

                Case "ENVIOS"
                    Call NavEnvios()

                Case "COTIZACIONES"
                    Call NavCotizaciones()

                Case "CXC"
                    Call NavCxc()

                Case "CATALOGO"
                    Call NavCatalogoProductos()

                Case "COMPRAS"
                    Call NavCompras()

                Case "ORDENCOMPRA"
                    Call NavOrdenCompra()

                Case "CORTECAJA"
                    Call NavCorteCaja()

                Case "REPORTES"
                    Call NavReportes()

                Case "GASTOS"
                    Call NavGastos()

                Case "EMPLEADOS"
                    Call NavMantenimientosEmpleados()

                Case "PROVEEDORES"
                    Call NavMantenimientosProveedores()

                Case "CLIENTES"
                    Call NavMantenimientosClientes()

                Case "DOCUMENTOS"
                    Call NavDocumentos()

                Case "LISTAPRECIOS"
                    Call NavInventariosListaPrecios()

                Case "ORDENTRABAJO"
                    Call NavOrdenTrabajo()

                Case "ETIQUETAS"
                    Call NavInventariosEtiquetas()

                Case "TRANSFERIRBOD"
                    Call NavInventariosTransferir("BODEGA")

                Case "TRANSFERIRSUC"
                    Call NavInventariosTransferir("SUCURSAL")

                Case "MANTENIMIENTOS"
                    Call NavMantenimientos()

                Case "TIPODOCUMENTOS"
                    Call NavTipoDocumentos()

                Case "SYNCPRECIOS"
                    Call NavSyncPrecios()

                Case "SYNCPRODUCTOS"
                    Call NavSyncProductos()

            End Select

            Form1.Text = versionapp & " - " & GlobalNomEmpresa

        End If

    End Sub


    Private Function AgregarNuevaTab(ByVal form As String, ByVal view As Control) As Boolean


        Dim bolexiste As Boolean = False
        For x = 0 To (Form1.XtraTabControlTest.TabPages.Count - 1)
            If Form1.XtraTabControlTest.TabPages.Item(x).Name = form Then
                bolexiste = True
            End If
        Next


        bolexiste = Form1.SwitchConfigInternet.IsOn

        If bolexiste = True Then
        Else

            'MsgBox("Página abierta actualmente, no se puede abrir más de una página a la vez")

            'Return False
            'Exit Function
        End If


        Dim pg As New DevExpress.XtraTab.XtraTabPage
        pg.Name = form
        pg.Text = form
        pg.ShowCloseButton = DevExpress.Utils.DefaultBoolean.True

        pg.Controls.Add(view)

        Form1.XtraTabControlTest.TabPages.Add(pg)

        Form1.XtraTabControlTest.SelectedTabPage = pg

        Return True


    End Function


#End Region

    Private Function NavProgramador() As Boolean

        Call AgregarNuevaTab("PROGRAMADOR", New viewProgramador)
        Return True

    End Function

    Private Function NavUpdater() As Boolean

        Call AgregarNuevaTab("ACTUALIZADOR DB", New view_update)
        Return True

    End Function



    Private Function NavDevolucionBodega() As Boolean

        Call AgregarNuevaTab("DEVOLUCIÓN BODEGA", New view_devoluciones_bodega)
        Return True

    End Function

    Private Function NavConfigToken() As Boolean

        Call AgregarNuevaTab("CONFIG HOST", New view_token)
        Return True

    End Function



    ' FlyoutDialog.Show(Me, New view_config_FEL)
    Private Function NavConfigFel() As Boolean

        Call AgregarNuevaTab("CONFIG FEL", New view_config_FEL)
        Return True

    End Function


    Private Function NavConfigHost() As Boolean

        Call AgregarNuevaTab("CONFIG HOST", New view_config_host)
        Return True

    End Function


    'TAB
    Private Function NavConta_Cuentas() As Boolean

        Call AgregarNuevaTab("CONTA_CUENTAS", New view_cuentas)
        Return True

    End Function

    'TAB
    Private Function NavConta_Formatos() As Boolean

        Call AgregarNuevaTab("CONTA_FORMATOS", New view_formatos)
        Return True

    End Function

    'TAB
    Private Function NavConta_Polizas() As Boolean

        Call AgregarNuevaTab("CONTA_POLIZAS", New view_polizas)
        Return True

    End Function


    'TAB
    Private Function NavCargaDatos() As Boolean

        Call AgregarNuevaTab("CARGADATOS", New viewCargaDatos)
        Return True

    End Function

    'TAB
    Private Function NavVpn() As Boolean

        Call AgregarNuevaTab("VPN", New viewServidores)
        Return True

    End Function


    'MUNICIPIOS DEPARTAMENTOS
    'TAB
    Private Function NavMunicipiosDeptos() As Boolean

        Call AgregarNuevaTab("MUNICIPIOS", New viewMunicipios)
        Return True

    End Function


    'RUTAS CLIENTES
    'TAB
    Private Function NavRutasClientes() As Boolean

        Call AgregarNuevaTab("RUTAS CLIENTES", New viewRutasClientes)
        Return True

    End Function



    'DOCUMENTOS ELIMINADOS
    'TAB
    Private Function NavDocumentosEliminados() As Boolean
        Dim r As Boolean

        If NivelUsuario = 1 Then GoTo PROCEDE_LISTADOS

        If NivelUsuario = 3 Then
            If Form1.SwitchPermisoOp11.IsOn = True Then
                GoTo PROCEDE_LISTADOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

        If NivelUsuario = 2 Then
            If Form1.SwitchPermisoSup11.IsOn = True Then
                GoTo PROCEDE_LISTADOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

        If NivelUsuario = 4 Then
            If Form1.SwitchPermisoN411.IsOn = True Then
                GoTo PROCEDE_LISTADOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 5 Then
            If Form1.SwitchPermisoN511.IsOn = True Then
                GoTo PROCEDE_LISTADOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 6 Then
            If Form1.SwitchPermisoN611.IsOn = True Then
                GoTo PROCEDE_LISTADOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

PROCEDE_LISTADOS:

        Call AgregarNuevaTab("DOCUMENTOS ELIMINADOS", New viewDocumentosEliminados)
        SelectedForm = "DOCUMENTOS_ELIMINADOS"

        Return r
    End Function


    'DOCUMENTOS
    'TAB
    Private Function NavDocumentos() As Boolean
        Dim r As Boolean

        If NivelUsuario = 1 Then GoTo PROCEDE_LISTADOS

        If NivelUsuario = 3 Then
            If Form1.SwitchPermisoOp11.IsOn = True Then
                GoTo PROCEDE_LISTADOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

        If NivelUsuario = 2 Then
            If Form1.SwitchPermisoSup11.IsOn = True Then
                GoTo PROCEDE_LISTADOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

        If NivelUsuario = 4 Then
            If Form1.SwitchPermisoN411.IsOn = True Then
                GoTo PROCEDE_LISTADOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 5 Then
            If Form1.SwitchPermisoN511.IsOn = True Then
                GoTo PROCEDE_LISTADOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 6 Then
            If Form1.SwitchPermisoN611.IsOn = True Then
                GoTo PROCEDE_LISTADOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

PROCEDE_LISTADOS:

        Call AgregarNuevaTab("DOCUMENTOS", New ViewDocumentos)
        SelectedForm = "LISTADOS"

        Return r
    End Function


    'BANCOS
    'TAB
    Private Function NavBancos() As Boolean
        Dim r As Boolean

        If NivelUsuario = 1 Then GoTo PROCEDE_LISTADOS

        If NivelUsuario = 3 Then
            If Form1.SwitchPermisoOp11.IsOn = True Then
                GoTo PROCEDE_LISTADOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

        If NivelUsuario = 2 Then
            If Form1.SwitchPermisoSup11.IsOn = True Then
                GoTo PROCEDE_LISTADOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

        If NivelUsuario = 4 Then
            If Form1.SwitchPermisoN411.IsOn = True Then
                GoTo PROCEDE_LISTADOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 5 Then
            If Form1.SwitchPermisoN511.IsOn = True Then
                GoTo PROCEDE_LISTADOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 6 Then
            If Form1.SwitchPermisoN611.IsOn = True Then
                GoTo PROCEDE_LISTADOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

PROCEDE_LISTADOS:

        Call AgregarNuevaTab("BANCOS", New viewBancos)

        Return r

    End Function

#Region " ** CONFIGURACIONES ** "

    'INICIO
    Private Function NavInicio() As Boolean
        Try
            cn.Close()
        Catch ex As Exception

        End Try

        Form1.NavigationFrame1.SelectedPage = Form1.NP_Inicio
        SelectedForm = "INICIO"

        Return True
    End Function

    'TABS
    Private Function NavMenuTabs() As Boolean

        Form1.NavigationFrame1.SelectedPage = Form1.NP_Inicio
        SelectedForm = "INICIO"
        Return True

    End Function


    'MENU
    'TAB
    Private Function NavMenu() As Boolean

        AgregarNuevaTab("MENU", New viewInterfaceNew)


        Return True

    End Function

    'LOGIN
    Private Function NavLogin() As Boolean
        boolLoged = False
        Form1.NavigationFrame1.SelectedPage = Form1.NP_Login

        Dim obc As New classConfig
        obc.LiberarUsuario(GlobalNomUsuario)

        GlobalNomUsuario = ""
        NivelUsuario = 100
        SelectedForm = "LOGIN"
        Try
            Form1.NP_Login.BackgroundImage = Image.FromFile(GlobalPathFondo)
        Catch ex As Exception
        End Try


        Return True
    End Function

    'BITACORA
    'TAB
    Private Function NavBitacora() As Boolean
        Dim r As Boolean

        If NivelUsuario = 1 Then

            Call AgregarNuevaTab("BITACORA", New ViewBitacora)
            SelectedForm = "BITACORA"

        Else
            Call Aviso("NO AUTORIZADO", "Debe ser Administrador usar esta opción", Form1)
        End If

        Return r
    End Function

    'REPORTES
    'TAB
    Private Function NavReportes() As Boolean
        Dim r As Boolean



        If NivelUsuario = 1 Then
            Call AgregarNuevaTab("REPORTES", New ViewReportes)
            SelectedForm = "REPORTES"

        Else
            Call Aviso("No Autorizado", "Solo los Usuarios Administradores puede acceder a esta sección", Form1)
        End If

        Return r

    End Function

    'TIPO DOCUMENTOS
    'TAB
    Private Function NavTipoDocumentos() As Boolean
        Dim r As Boolean


        If NivelUsuario = 1 Then
            Call AgregarNuevaTab("TIPO DOCUMENTOS", New viewTipoDocumentos)

            r = True
        Else
            Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
            Return False
            Exit Function
        End If

        Return r
    End Function

    'CONFIGURACIONES
    Private Function NavConfig() As Boolean
        Dim result As Boolean

        If NivelUsuario = 1 Then GoTo PROCEDE

        If NivelUsuario = 3 Then
            If Form1.SwitchPermisoOp6.IsOn = True Then
                GoTo PROCEDE
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

        If NivelUsuario = 2 Then
            If Form1.SwitchPermisoSup6.IsOn = True Then
                GoTo PROCEDE
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

        If NivelUsuario = 4 Then
            If Form1.SwitchPermisoN46.IsOn = True Then
                GoTo PROCEDE
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 5 Then
            If Form1.SwitchPermisoN56.IsOn = True Then
                GoTo PROCEDE
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 6 Then
            If Form1.SwitchPermisoN66.IsOn = True Then
                GoTo PROCEDE
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

PROCEDE:
        Form1.NavigationFrame1.SelectedPage = Form1.NP_Config
        SelectedForm = "CONFIG"

        Form1.imgLogo.Image = LogoEmpresa


        Call Form1.CargarGridEmpresas()


        Return result

    End Function

#End Region

#Region " ** OPERACIONES **"

    'ORDEN DE PRODUCCION
    'TAB
    Private Function NavOrdenProduccion() As Boolean

        Dim r As Boolean

        Call AgregarNuevaTab("ORDEN DE PRODUCCION", New viewOrdenProduccion)
        SelectedForm = "ORDENPROD"

        r = True
        Return r

    End Function

    'VENTAS
    Private Function NavVentas() As Boolean
        Dim result As Boolean

        If NivelUsuario = 1 Then GoTo PROCEDE_VENTAS

        If NivelUsuario = 3 Then
            If Form1.SwitchPermisoOp1.IsOn = True Then
                GoTo PROCEDE_VENTAS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

        If NivelUsuario = 2 Then
            If Form1.SwitchPermisoSup1.IsOn = True Then
                GoTo PROCEDE_VENTAS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 4 Then
            If Form1.SwitchPermisoN41.IsOn = True Then
                GoTo PROCEDE_VENTAS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 5 Then
            If Form1.SwitchPermisoN51.IsOn = True Then
                GoTo PROCEDE_VENTAS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 6 Then
            If Form1.SwitchPermisoN61.IsOn = True Then
                GoTo PROCEDE_VENTAS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
PROCEDE_VENTAS:

        GlobalBool = False ' DETERMINA SI VIENE DE LA VENTANA DE PEDIDOS PRE-VENTA
        GlobalModoPOS = False
        SelectedForm = "VENTAS"

        Call AgregarNuevaTab("VENTAS", New view_facturacion)

        Return result
    End Function

    'COTIZACIONES
    Private Function NavCotizaciones() As Boolean

        Dim result As Boolean

        If NivelUsuario = 1 Then GoTo PROCEDE_COTIZACIONES

        If NivelUsuario = 3 Then
            If Form1.SwitchPermisoOp12.IsOn = True Then
                GoTo PROCEDE_COTIZACIONES
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

        If NivelUsuario = 2 Then
            If Form1.SwitchPermisoSup12.IsOn = True Then
                GoTo PROCEDE_COTIZACIONES
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 4 Then
            If Form1.SwitchPermisoN412.IsOn = True Then
                GoTo PROCEDE_COTIZACIONES
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 5 Then
            If Form1.SwitchPermisoN512.IsOn = True Then
                GoTo PROCEDE_COTIZACIONES
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 6 Then
            If Form1.SwitchPermisoN612.IsOn = True Then
                GoTo PROCEDE_COTIZACIONES
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

PROCEDE_COTIZACIONES:

        SelectedForm = "COTIZACIONES"

        MsgBox("No disponible aún")
        Return result

    End Function

    'ENVIOS O PEDIDOS
    Private Function NavEnvios() As Boolean
        Dim result As Boolean

        If NivelUsuario = 1 Then GoTo PROCEDE_VENTAS

        If NivelUsuario = 3 Then
            If Form1.SwitchPermisoOp1.IsOn = True Then
                GoTo PROCEDE_VENTAS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

        If NivelUsuario = 2 Then
            If Form1.SwitchPermisoSup1.IsOn = True Then
                GoTo PROCEDE_VENTAS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 4 Then
            If Form1.SwitchPermisoN41.IsOn = True Then
                GoTo PROCEDE_VENTAS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 5 Then
            If Form1.SwitchPermisoN51.IsOn = True Then
                GoTo PROCEDE_VENTAS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 6 Then
            If Form1.SwitchPermisoN61.IsOn = True Then
                GoTo PROCEDE_VENTAS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

PROCEDE_VENTAS:

        GlobalModoPOS = False
        SelectedForm = "ENVIOS"

        MsgBox("Not disponible")

        Return result
    End Function

    'COMPRAS
    'TAB
    Private Function NavCompras() As Boolean

        Call AgregarNuevaTab("COMPRAS", New viewCompras)
        Return True
        Exit Function


        Dim result As Boolean

        If NivelUsuario = 1 Then GoTo PROCEDE_COMPRAS

        If NivelUsuario = 3 Then
            If Form1.SwitchPermisoOp2.IsOn = True Then
                GoTo PROCEDE_COMPRAS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

        If NivelUsuario = 2 Then
            If Form1.SwitchPermisoSup2.IsOn = True Then
                GoTo PROCEDE_COMPRAS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

        If NivelUsuario = 4 Then
            If Form1.SwitchPermisoN42.IsOn = True Then
                GoTo PROCEDE_COMPRAS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 5 Then
            If Form1.SwitchPermisoN52.IsOn = True Then
                GoTo PROCEDE_COMPRAS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 6 Then
            If Form1.SwitchPermisoN62.IsOn = True Then
                GoTo PROCEDE_COMPRAS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

PROCEDE_COMPRAS:

        SelectedForm = "COMPRAS"




        Return result
    End Function

    'ORDEN COMPRA
    Private Function NavOrdenCompra() As Boolean
        Dim result As Boolean

        If NivelUsuario = 1 Then GoTo PROCEDE_COMPRAS

        If NivelUsuario = 3 Then
            If Form1.SwitchPermisoOp2.IsOn = True Then
                GoTo PROCEDE_COMPRAS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

        If NivelUsuario = 2 Then
            If Form1.SwitchPermisoSup2.IsOn = True Then
                GoTo PROCEDE_COMPRAS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

        If NivelUsuario = 4 Then
            If Form1.SwitchPermisoN42.IsOn = True Then
                GoTo PROCEDE_COMPRAS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 5 Then
            If Form1.SwitchPermisoN52.IsOn = True Then
                GoTo PROCEDE_COMPRAS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 6 Then
            If Form1.SwitchPermisoN62.IsOn = True Then
                GoTo PROCEDE_COMPRAS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

PROCEDE_COMPRAS:
        SelectedForm = "ORDENCOMPRA"
        MsgBox("No existe de momento")

        Return result

    End Function

    'GASTOS
    'TAB
    Private Function NavGastos() As Boolean
        Dim r As Boolean

        If NivelUsuario = 1 Then GoTo PROCEDE_GASTOS

        If NivelUsuario = 3 Then
            If Form1.SwitchPermisoOp5.IsOn = True Then
                GoTo PROCEDE_GASTOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

        If NivelUsuario = 2 Then
            If Form1.SwitchPermisoSup5.IsOn = True Then
                GoTo PROCEDE_GASTOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 4 Then
            If Form1.SwitchPermisoN45.IsOn = True Then
                GoTo PROCEDE_GASTOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 5 Then
            If Form1.SwitchPermisoN55.IsOn = True Then
                GoTo PROCEDE_GASTOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 6 Then
            If Form1.SwitchPermisoN65.IsOn = True Then
                GoTo PROCEDE_GASTOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

PROCEDE_GASTOS:

        Call AgregarNuevaTab("GASTOS", New viewGastos)
        SelectedForm = "GASTOS"


        Return r
    End Function

    'CORTE DE CAJA
    'TAB
    Private Function NavCorteCaja() As Boolean
        Dim result As Boolean

        If NivelUsuario = 1 Then GoTo PROCEDE_CORTE

        If NivelUsuario = 3 Then
            If Form1.SwitchPermisoOp4.IsOn = True Then
                GoTo PROCEDE_CORTE
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

        If NivelUsuario = 2 Then
            If Form1.SwitchPermisoSup4.IsOn = True Then
                GoTo PROCEDE_CORTE
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

        If NivelUsuario = 4 Then
            If Form1.SwitchPermisoN44.IsOn = True Then
                GoTo PROCEDE_CORTE
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 5 Then
            If Form1.SwitchPermisoN54.IsOn = True Then
                GoTo PROCEDE_CORTE
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 6 Then
            If Form1.SwitchPermisoN64.IsOn = True Then
                GoTo PROCEDE_CORTE
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

PROCEDE_CORTE:
        Call AgregarNuevaTab("CORTE CAJA", New ViewCorteCaja)
        SelectedForm = "CORTECAJA"

        Return result
    End Function

    'CXC CUENTAS POR COBRAR
    'TAB
    Private Function NavCxc() As Boolean
        Dim result As Boolean

        If NivelUsuario = 1 Then GoTo PROCEDE_CXC

        If NivelUsuario = 3 Then
            If Form1.SwitchPermisoOp13.IsOn = True Then
                GoTo PROCEDE_CXC
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

        If NivelUsuario = 2 Then
            If Form1.SwitchPermisoSup13.IsOn = True Then
                GoTo PROCEDE_CXC
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

        If NivelUsuario = 4 Then
            If Form1.SwitchPermisoN413.IsOn = True Then
                GoTo PROCEDE_CXC
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 5 Then
            If Form1.SwitchPermisoN513.IsOn = True Then
                GoTo PROCEDE_CXC
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 6 Then
            If Form1.SwitchPermisoN613.IsOn = True Then
                GoTo PROCEDE_CXC
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

PROCEDE_CXC:
        Call AgregarNuevaTab("CxC", New ViewCxc)

        Return result
    End Function

    'CXP
    'TAB
    Private Function NavCxp() As Boolean
        Dim r As Boolean

        Call AgregarNuevaTab("CxP", New viewCxp)
        SelectedForm = "CXP"

        Return r
    End Function

    'ORDEN TRABAJO
    'TAB
    Private Function NavOrdenTrabajo() As Boolean

        Dim r As Boolean

        Call AgregarNuevaTab("ORDEN DE TRABAJO", New ViewOrdenTrabajo)
        SelectedForm = "ORDENTRABAJO"

        Return r

    End Function

    'DEVOLUCIONES
    'TAB
    Private Function NavDevoluciones() As Boolean

        If NivelUsuario = 1 Then GoTo PROCEDE

        If NivelUsuario = 3 Then
            If Form1.SwitchPermisoOp12.IsOn = True Then
                GoTo PROCEDE
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function

            End If
        End If

        If NivelUsuario = 2 Then
            If Form1.SwitchPermisoSup12.IsOn = True Then
                GoTo PROCEDE
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 4 Then
            If Form1.SwitchPermisoN412.IsOn = True Then
                GoTo PROCEDE
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function

            End If
        End If
        If NivelUsuario = 5 Then
            If Form1.SwitchPermisoN512.IsOn = True Then
                GoTo PROCEDE
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function

            End If
        End If
        If NivelUsuario = 6 Then
            If Form1.SwitchPermisoN612.IsOn = True Then
                GoTo PROCEDE
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

PROCEDE:

        Call AgregarNuevaTab("DEVOLUCIONES", New viewDevoluciones)
        SelectedForm = "DEVOLUCIONES"

        Return True
    End Function

    'EMBARQUES
    'TAB
    Private Function NavEmbarques() As Boolean

        Call AgregarNuevaTab("EMBARQUES", New viewGestionEmbarques)
        Return True

    End Function

#End Region

#Region " ** INVENTARIOS ** "

    'CATALOGO DE PRODUCTOS
    Private Function NavCatalogoProductos() As Boolean
        Dim result As Boolean

        If NivelUsuario = 1 Then GoTo PROCEDE_PRODUCTOS

        If NivelUsuario = 3 Then
            If Form1.SwitchPermisoOp3.IsOn = True Then
                GoTo PROCEDE_PRODUCTOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

        If NivelUsuario = 2 Then
            If Form1.SwitchPermisoSup3.IsOn = True Then
                GoTo PROCEDE_PRODUCTOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 4 Then
            If Form1.SwitchPermisoN43.IsOn = True Then
                GoTo PROCEDE_PRODUCTOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 5 Then
            If Form1.SwitchPermisoN53.IsOn = True Then
                GoTo PROCEDE_PRODUCTOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 6 Then
            If Form1.SwitchPermisoN63.IsOn = True Then
                GoTo PROCEDE_PRODUCTOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

PROCEDE_PRODUCTOS:

        Call AgregarNuevaTab("PRODUCTOS", New ViewProductos)
        SelectedForm = "CATALOGO"


        Return result
    End Function

    'ETIQUETAS
    'TAB
    Private Function NavInventariosEtiquetas() As Boolean

        Call AgregarNuevaTab("ETIQUETAS", New ViewEtiquetas)
        SelectedForm = "ETIQUETAS"
        Return True
    End Function

    'LISTADO DE PRECIOS
    'TAB
    Private Function NavInventariosListaPrecios() As Boolean
        Dim r As Boolean

        If NivelUsuario = 1 Then

            Call AgregarNuevaTab("LISTA PRECIOS", New ViewListaPrecios)
            SelectedForm = "LISTAPRECIOS"
        Else
            Call Aviso("NO AUTORIZADO", "Debe ser Administrador para ingresar a esta sección", Form1)
        End If

        Return r
    End Function

    'INVENTARIOS
    'TAB
    Private Function NavInventarios() As Boolean
        Dim result As Boolean

        If NivelUsuario = 1 Then GoTo PROCEDE_INVENTARIOS

        If NivelUsuario = 3 Then
            If Form1.SwitchPermisoOp7.IsOn = True Then
                GoTo PROCEDE_INVENTARIOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function

            End If
        End If

        If NivelUsuario = 2 Then
            If Form1.SwitchPermisoSup7.IsOn = True Then
                GoTo PROCEDE_INVENTARIOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function

            End If
        End If

        If NivelUsuario = 4 Then
            If Form1.SwitchPermisoN47.IsOn = True Then
                GoTo PROCEDE_INVENTARIOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function

            End If
        End If
        If NivelUsuario = 5 Then
            If Form1.SwitchPermisoN57.IsOn = True Then
                GoTo PROCEDE_INVENTARIOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function

            End If
        End If
        If NivelUsuario = 6 Then
            If Form1.SwitchPermisoN67.IsOn = True Then
                GoTo PROCEDE_INVENTARIOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

PROCEDE_INVENTARIOS:

        Call AgregarNuevaTab("INVENTARIO", New ViewInventarios)
        SelectedForm = "INVENTARIOS"

        Return result
    End Function

    'TRANSFERIR 
    'TAB
    Private Function NavInventariosTransferir(ByVal desde As String) As Boolean
        Dim r As Boolean

        If NivelUsuario = 1 Then GoTo PROCEDE_TRANSFERIR

        If NivelUsuario = 3 Then
            If Form1.SwitchPermisoOp14.IsOn = True Then
                GoTo PROCEDE_TRANSFERIR
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

        If NivelUsuario = 2 Then
            If Form1.SwitchPermisoSup14.IsOn = True Then
                GoTo PROCEDE_TRANSFERIR
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

        If NivelUsuario = 4 Then
            If Form1.SwitchPermisoN414.IsOn = True Then
                GoTo PROCEDE_TRANSFERIR
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 5 Then
            If Form1.SwitchPermisoN514.IsOn = True Then
                GoTo PROCEDE_TRANSFERIR
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 6 Then
            If Form1.SwitchPermisoN614.IsOn = True Then
                GoTo PROCEDE_TRANSFERIR
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

PROCEDE_TRANSFERIR:

        Call AgregarNuevaTab("TRANSFERIR", New viewTrasladoInventario(desde))
        SelectedForm = "TRANSFERIR"

        Return r
    End Function

    'INV MINIMOS
    'TAB
    Private Function NavInventariosMinimos() As Boolean
        Dim r As Boolean

        Call AgregarNuevaTab("MINIMOS INV", New viewInventariosMinimos)

        SelectedForm = "INVMINIMOS"

        Return r
    End Function

    'INV VENCIDOS
    'TAB
    Private Function NavInventariosVencidos() As Boolean
        Dim r As Boolean

        Call AgregarNuevaTab("VENCIDOS INV", New viewProductosVencimiento(True))
        SelectedForm = "INVVENCIDOS"

        Return r
    End Function


    'INGRESO DE INVENTARIO
    Private Function NavInventariosEntradas() As Boolean
        Dim r As Boolean

        If NivelUsuario = 1 Then GoTo PROCEDE_INGINV

        If NivelUsuario = 3 Then
            If Form1.SwitchPermisoOp15.IsOn = True Then
                GoTo PROCEDE_INGINV
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

        If NivelUsuario = 2 Then
            If Form1.SwitchPermisoSup15.IsOn = True Then
                GoTo PROCEDE_INGINV
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 4 Then
            If Form1.SwitchPermisoN415.IsOn = True Then
                GoTo PROCEDE_INGINV
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 5 Then
            If Form1.SwitchPermisoN515.IsOn = True Then
                GoTo PROCEDE_INGINV
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 6 Then
            If Form1.SwitchPermisoN615.IsOn = True Then
                GoTo PROCEDE_INGINV
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

PROCEDE_INGINV:

        SelectedForm = "INGINV"

        Call AgregarNuevaTab("ENTRADA INVENTARIO", New viewMovInv("INGINV"))

        Return r

    End Function

    'SALIDA DE INVENTARIO
    Private Function NavInventariosSalidas() As Boolean
        Dim r As Boolean

        If NivelUsuario = 1 Then GoTo PROCEDE_SALINV

        If NivelUsuario = 3 Then
            If Form1.SwitchPermisoOp16.IsOn = True Then
                GoTo PROCEDE_SALINV
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

        If NivelUsuario = 2 Then
            If Form1.SwitchPermisoSup16.IsOn = True Then
                GoTo PROCEDE_SALINV
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 4 Then
            If Form1.SwitchPermisoN416.IsOn = True Then
                GoTo PROCEDE_SALINV
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 5 Then
            If Form1.SwitchPermisoN516.IsOn = True Then
                GoTo PROCEDE_SALINV
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 6 Then
            If Form1.SwitchPermisoN616.IsOn = True Then
                GoTo PROCEDE_SALINV
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

PROCEDE_SALINV:


        SelectedForm = "SALINV"
        Call AgregarNuevaTab("SALIDA INVENTARIO", New viewMovInv("SALINV"))


        Return r
    End Function

    'TRASLADOS ENTRADA BODEGA
    Private Function NavTrasEntBod() As Boolean
        Dim r As Boolean

        If NivelUsuario = 1 Then GoTo PROCEDE

        If NivelUsuario = 3 Then
            If Form1.SwitchPermisoOp19.IsOn = True Then
                GoTo PROCEDE
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

        If NivelUsuario = 2 Then
            If Form1.SwitchPermisoSup19.IsOn = True Then
                GoTo PROCEDE
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 4 Then
            If Form1.SwitchPermisoN419.IsOn = True Then
                GoTo PROCEDE
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 5 Then
            If Form1.SwitchPermisoN519.IsOn = True Then
                GoTo PROCEDE
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 6 Then
            If Form1.SwitchPermisoN619.IsOn = True Then
                GoTo PROCEDE
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

PROCEDE:

        MsgBox("No disponible")

        Return r

    End Function

    'TRASLADOS SALIDA BODEGA
    Private Function NavTrasSalBod() As Boolean
        Dim r As Boolean

        If NivelUsuario = 1 Then GoTo PROCEDE

        If NivelUsuario = 3 Then
            If Form1.SwitchPermisoOp19.IsOn = True Then
                GoTo PROCEDE
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

        If NivelUsuario = 2 Then
            If Form1.SwitchPermisoSup19.IsOn = True Then
                GoTo PROCEDE
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 4 Then
            If Form1.SwitchPermisoN419.IsOn = True Then
                GoTo PROCEDE
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 5 Then
            If Form1.SwitchPermisoN519.IsOn = True Then
                GoTo PROCEDE
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 6 Then
            If Form1.SwitchPermisoN619.IsOn = True Then
                GoTo PROCEDE
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

PROCEDE:


        MsgBox("No disponible")

        Return r

    End Function

    'TRASLADOS ENTRADA SUCURSAL
    Private Function NavTrasEntSuc() As Boolean
        Dim r As Boolean

        If NivelUsuario = 1 Then GoTo PROCEDE

        If NivelUsuario = 3 Then
            If Form1.SwitchPermisoOp20.IsOn = True Then
                GoTo PROCEDE
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

        If NivelUsuario = 2 Then
            If Form1.SwitchPermisoSup20.IsOn = True Then
                GoTo PROCEDE
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 4 Then
            If Form1.SwitchPermisoN420.IsOn = True Then
                GoTo PROCEDE
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 5 Then
            If Form1.SwitchPermisoN520.IsOn = True Then
                GoTo PROCEDE
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 6 Then
            If Form1.SwitchPermisoN620.IsOn = True Then
                GoTo PROCEDE
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

PROCEDE:


        MsgBox("No disponible")

        Return r

    End Function

    'TRASLADOS SALIDA SUCURSAL
    Private Function NavTrasSalSuc() As Boolean
        Dim r As Boolean

        If NivelUsuario = 1 Then GoTo PROCEDE

        If NivelUsuario = 3 Then
            If Form1.SwitchPermisoOp20.IsOn = True Then
                GoTo PROCEDE
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

        If NivelUsuario = 2 Then
            If Form1.SwitchPermisoSup20.IsOn = True Then
                GoTo PROCEDE
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 4 Then
            If Form1.SwitchPermisoN420.IsOn = True Then
                GoTo PROCEDE
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 5 Then
            If Form1.SwitchPermisoN520.IsOn = True Then
                GoTo PROCEDE
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 6 Then
            If Form1.SwitchPermisoN620.IsOn = True Then
                GoTo PROCEDE
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

PROCEDE:


        MsgBox("no disponible")

        Return r
    End Function

    'INVENTARIO FISICO
    'TAB
    Private Function NavInvFisico() As Boolean
        Dim r As Boolean

        If NivelUsuario = 1 Then GoTo PROCEDE

        If NivelUsuario = 3 Then
            If Form1.SwitchPermisoOp21.IsOn = True Then
                GoTo PROCEDE
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

        If NivelUsuario = 2 Then
            If Form1.SwitchPermisoSup21.IsOn = True Then
                GoTo PROCEDE
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 4 Then
            If Form1.SwitchPermisoN421.IsOn = True Then
                GoTo PROCEDE
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 5 Then
            If Form1.SwitchPermisoN521.IsOn = True Then
                GoTo PROCEDE
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 6 Then
            If Form1.SwitchPermisoN621.IsOn = True Then
                GoTo PROCEDE
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

PROCEDE:

        Call AgregarNuevaTab("INVENTARIO FISICO", New viewInvFisico)
        SelectedForm = "INVFISICO"

        Return r
    End Function

#End Region

#Region " ** MANTENIMIENTOS  ** "

    'MANTENIMIENTOS
    'TAB
    Private Function NavMantenimientos() As Boolean
        Dim r As Boolean

        'utiliza el mismo permiso de la ventana de productos

        If NivelUsuario = 1 Then GoTo PROCEDE_MANTENIMIENTOS

        If NivelUsuario = 3 Then
            If Form1.SwitchPermisoOp9.IsOn = True Then
                GoTo PROCEDE_MANTENIMIENTOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

        If NivelUsuario = 2 Then
            If Form1.SwitchPermisoSup9.IsOn = True Then
                GoTo PROCEDE_MANTENIMIENTOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

        If NivelUsuario = 4 Then
            If Form1.SwitchPermisoN49.IsOn = True Then
                GoTo PROCEDE_MANTENIMIENTOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 5 Then
            If Form1.SwitchPermisoN59.IsOn = True Then
                GoTo PROCEDE_MANTENIMIENTOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 6 Then
            If Form1.SwitchPermisoN69.IsOn = True Then
                GoTo PROCEDE_MANTENIMIENTOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

PROCEDE_MANTENIMIENTOS:

        Call AgregarNuevaTab("MANTENIMIENTOS", New ViewMantenimientos)
        SelectedForm = "MANTENIMIENTOS"

        Return r
    End Function


    'EMPLEADOS
    'TAB
    Private Function NavMantenimientosEmpleados() As Boolean
        Dim r As Boolean

        If NivelUsuario = 1 Then GoTo PROCEDE_EMPLEADOS

        If NivelUsuario = 3 Then
            If Form1.SwitchPermisoOp8.IsOn = True Then
                GoTo PROCEDE_EMPLEADOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

        If NivelUsuario = 2 Then
            If Form1.SwitchPermisoSup8.IsOn = True Then
                GoTo PROCEDE_EMPLEADOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

        If NivelUsuario = 4 Then
            If Form1.SwitchPermisoN48.IsOn = True Then
                GoTo PROCEDE_EMPLEADOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 5 Then
            If Form1.SwitchPermisoN58.IsOn = True Then
                GoTo PROCEDE_EMPLEADOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 6 Then
            If Form1.SwitchPermisoN68.IsOn = True Then
                GoTo PROCEDE_EMPLEADOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If


PROCEDE_EMPLEADOS:

        Call AgregarNuevaTab("EMPLEADOS", New ViewEmpleados)
        SelectedForm = "VENDEDORES"

        Return r
    End Function


    'CLIENTES
    'TAB
    Private Function NavMantenimientosClientes() As Boolean
        Dim r As Boolean

        If NivelUsuario = 1 Then GoTo PROCEDE_CLIENTES

        If NivelUsuario = 3 Then
            If Form1.SwitchPermisoOp10.IsOn = True Then
                GoTo PROCEDE_CLIENTES
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

        If NivelUsuario = 2 Then
            If Form1.SwitchPermisoSup10.IsOn = True Then
                GoTo PROCEDE_CLIENTES
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

        If NivelUsuario = 4 Then
            If Form1.SwitchPermisoN410.IsOn = True Then
                GoTo PROCEDE_CLIENTES
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 5 Then
            If Form1.SwitchPermisoN510.IsOn = True Then
                GoTo PROCEDE_CLIENTES
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 6 Then
            If Form1.SwitchPermisoN610.IsOn = True Then
                GoTo PROCEDE_CLIENTES
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If


PROCEDE_CLIENTES:

        Call AgregarNuevaTab("CLIENTES", New viewClientes)
        SelectedForm = "CLIENTES"

        Return r
    End Function

    'PROVEEDORES
    'TAB
    Private Function NavMantenimientosProveedores() As Boolean
        Dim r As Boolean

        If NivelUsuario = 1 Then GoTo PROCEDE_PROVEEDORES

        If NivelUsuario = 3 Then
            If Form1.SwitchPermisoOp9.IsOn = True Then
                GoTo PROCEDE_PROVEEDORES
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

        If NivelUsuario = 2 Then
            If Form1.SwitchPermisoSup9.IsOn = True Then
                GoTo PROCEDE_PROVEEDORES
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

        If NivelUsuario = 4 Then
            If Form1.SwitchPermisoN49.IsOn = True Then
                GoTo PROCEDE_PROVEEDORES
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 5 Then
            If Form1.SwitchPermisoN59.IsOn = True Then
                GoTo PROCEDE_PROVEEDORES
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 6 Then
            If Form1.SwitchPermisoN69.IsOn = True Then
                GoTo PROCEDE_PROVEEDORES
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

PROCEDE_PROVEEDORES:


        Call AgregarNuevaTab("PROVEEDORES", New viewProveedores)

        Return r
    End Function

    'REPARTIDORES
    'TAB
    Private Function NavMantenimientosRepartidores() As Boolean
        Dim r As Boolean

        Call AgregarNuevaTab("REPARTIDORES", New viewRepartidores)
        SelectedForm = "REPARTIDORES"

        Return r
    End Function

    'VEHICULOS CLIENTES
    'TAB
    Private Function NavMantenimientosVehiculos() As Boolean
        Dim r As Boolean

        Call AgregarNuevaTab("VEHICULOS", New viewClientesVehiculos("CATALOGO"))
        SelectedForm = "CLIENTES_VEHICULOS"

        Return r

    End Function

#End Region

#Region " ** HOST ** "


    'TAB
    Private Function NavGestionPreciosSucursales() As Boolean
        If NivelUsuario = 1 Then


            Call AgregarNuevaTab("PRECIOS ONLINE", New viewGestionPreciosSucursal)

        Else
            Call Aviso("NO AUTORIZADO", "Debe ser Administrador usar esta opción", Form1)
        End If

        Return True
    End Function


    'OBTIENE LAS VENTAS ALOJADOS EN EL HOST
    'REV
    Private Function NavGetVentasOnline() As Boolean
        Dim r As Boolean
        If NivelUsuario = 1 Then GoTo PROCEDE_PLANTILLAPRODUCTOS

        If NivelUsuario = 3 Then
            If Form1.SwitchPermisoOp17.IsOn = True Then
                GoTo PROCEDE_PLANTILLAPRODUCTOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

        If NivelUsuario = 2 Then
            If Form1.SwitchPermisoSup17.IsOn = True Then
                GoTo PROCEDE_PLANTILLAPRODUCTOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

        If NivelUsuario = 4 Then
            If Form1.SwitchPermisoN417.IsOn = True Then
                GoTo PROCEDE_PLANTILLAPRODUCTOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 5 Then
            If Form1.SwitchPermisoN517.IsOn = True Then
                GoTo PROCEDE_PLANTILLAPRODUCTOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 6 Then
            If Form1.SwitchPermisoN617.IsOn = True Then
                GoTo PROCEDE_PLANTILLAPRODUCTOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

PROCEDE_PLANTILLAPRODUCTOS:

        If FlyoutDialog.Show(Form1.ParentForm, New ViewClave(Form1.txtConfigClaveVerificaExistencia.Text)) = DialogResult.OK Then

            If Confirmacion("¿Está seguro que desea descargar las VENTAS de todas las sucursales?", Form1.ParentForm) = True Then

                SplashScreenManager.ShowForm(Form1, GeneralWaitForm.GetType, True, True, ParentFormState.Locked)

                Dim objs As New express_sync.classSqlSvrSync(strSqlConectionString, strHostConectionString, Token, StrMyHostConnection)
                If objs.VerificarPagoToken() = True Then


                    Call Form1.Mensaje("Obteniendo inventarios")
                    Try


                        Dim strNombreAchivo As String = Application.StartupPath + "/EXPORTS/VENTAS-SUCURSALES" + Today.Day.ToString + "-" + Today.Month.ToString + "-" + Today.Year.ToString + ".XLSX"

                        Dim anio As Integer = CType(Today.Date.Year, Integer)
                        Dim mes As Integer = CType(Today.Date.Month, Integer)

                        Dim tbl As New DataTable
                        Form1.GridExportsGeneral.DataSource = tbl
                        Form1.GridExportsGeneral.Refresh()

                        Form1.GridExportsGeneral.DataSource = objs.getVentasSucursales(anio, mes)
                        Form1.GridExportsGeneral.ExportToXlsx(strNombreAchivo)
                        Form1.GridExportsGeneral.DataSource = Nothing
                        SplashScreenManager.CloseForm()

                        Process.Start(strNombreAchivo)

                        Call Form1.Mensaje("CORTES descargados exitosamente")
                    Catch ex As Exception
                        SplashScreenManager.CloseForm()
                        MsgBox(ex.ToString)
                    End Try

                Else
                    SplashScreenManager.CloseForm()
                    MsgBox("Mala conexión a internet o token deshabilitado, revise su conexión a internet e inténtelo nuevamente")
                End If


            End If

        End If



        Return r
    End Function

    'OBTIENE EL INVENTARIO DE TODAS LAS SUCURSALES
    'REV
    Private Function NavGetInventarioOnline() As Boolean
        Dim r As Boolean

        If NivelUsuario = 1 Then GoTo PROCEDE_PLANTILLAPRODUCTOS

        If NivelUsuario = 3 Then
            If Form1.SwitchPermisoOp17.IsOn = True Then
                GoTo PROCEDE_PLANTILLAPRODUCTOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

        If NivelUsuario = 2 Then
            If Form1.SwitchPermisoSup17.IsOn = True Then
                GoTo PROCEDE_PLANTILLAPRODUCTOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

        If NivelUsuario = 4 Then
            If Form1.SwitchPermisoN417.IsOn = True Then
                GoTo PROCEDE_PLANTILLAPRODUCTOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 5 Then
            If Form1.SwitchPermisoN517.IsOn = True Then
                GoTo PROCEDE_PLANTILLAPRODUCTOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 6 Then
            If Form1.SwitchPermisoN617.IsOn = True Then
                GoTo PROCEDE_PLANTILLAPRODUCTOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

PROCEDE_PLANTILLAPRODUCTOS:

        If FlyoutDialog.Show(Form1.ParentForm, New ViewClave(Form1.txtConfigClaveVerificaExistencia.Text)) = DialogResult.OK Then

            If Confirmacion("¿Está seguro que desea descargar el inventario de todas las sucursales?", Form1.ParentForm) = True Then

                SplashScreenManager.ShowForm(Form1, GeneralWaitForm.GetType, True, True, ParentFormState.Locked)

                Dim objs As New express_sync.classSqlSvrSync(strSqlConectionString, strHostConectionString, Token, StrMyHostConnection)
                If objs.VerificarPagoToken() = True Then


                    Call Form1.Mensaje("Obteniendo inventarios")
                    Try


                        Dim strNombreAchivo As String = Application.StartupPath + "/EXPORTS/INVENTARIOSUCURSALES" + Today.Day.ToString + "-" + Today.Month.ToString + "-" + Today.Year.ToString + ".XLSX"

                        Dim tbl As New DataTable
                        Form1.GridExportsGeneral.DataSource = tbl
                        Form1.GridExportsGeneral.Refresh()

                        Form1.GridExportsGeneral.DataSource = objs.getInventarioSucursales(GlobalAnioProceso, GlobalMesProceso)
                        Form1.GridExportsGeneral.ExportToXlsx(strNombreAchivo)
                        Form1.GridExportsGeneral.DataSource = Nothing
                        SplashScreenManager.CloseForm()

                        Process.Start(strNombreAchivo)

                        Call Form1.Mensaje("Inventario descargado exitosamente")
                    Catch ex As Exception
                        SplashScreenManager.CloseForm()
                        MsgBox(ex.ToString)
                    End Try

                Else
                    SplashScreenManager.CloseForm()
                    MsgBox("Mala conexión a internet o token deshabilitado, revise su conexión a internet e inténtelo nuevamente")
                End If


            End If

        End If



        Return r
    End Function

    'OBTIENE LOS CORTES ALOJADOS EN EL HOST
    'REV
    Private Function NavGetCortesOnline() As Boolean
        Dim r As Boolean
        If NivelUsuario = 1 Then GoTo PROCEDE_PLANTILLAPRODUCTOS

        If NivelUsuario = 3 Then
            If Form1.SwitchPermisoOp17.IsOn = True Then
                GoTo PROCEDE_PLANTILLAPRODUCTOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

        If NivelUsuario = 2 Then
            If Form1.SwitchPermisoSup17.IsOn = True Then
                GoTo PROCEDE_PLANTILLAPRODUCTOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

        If NivelUsuario = 4 Then
            If Form1.SwitchPermisoN417.IsOn = True Then
                GoTo PROCEDE_PLANTILLAPRODUCTOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 5 Then
            If Form1.SwitchPermisoN517.IsOn = True Then
                GoTo PROCEDE_PLANTILLAPRODUCTOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 6 Then
            If Form1.SwitchPermisoN617.IsOn = True Then
                GoTo PROCEDE_PLANTILLAPRODUCTOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

PROCEDE_PLANTILLAPRODUCTOS:

        If FlyoutDialog.Show(Form1.ParentForm, New ViewClave(Form1.txtConfigClaveVerificaExistencia.Text)) = DialogResult.OK Then

            If Confirmacion("¿Está seguro que desea descargar los CORTES DE CAJA de todas las sucursales?", Form1.ParentForm) = True Then

                SplashScreenManager.ShowForm(Form1, GeneralWaitForm.GetType, True, True, ParentFormState.Locked)

                Dim objs As New express_sync.classSqlSvrSync(strSqlConectionString, strHostConectionString, Token, StrMyHostConnection)
                If objs.VerificarPagoToken() = True Then


                    Call Form1.Mensaje("Obteniendo cortes")
                    Try

                        Form1.GridExportsGeneral.DataSource = Nothing
                        Dim strNombreAchivo As String = Application.StartupPath + "/EXPORTS/CORTES-SUCURSALES" + Today.Day.ToString + "-" + Today.Month.ToString + "-" + Today.Year.ToString + ".XLSX"

                        Dim anio As Integer = CType(Today.Date.Year, Integer)
                        Dim mes As Integer = CType(Today.Date.Month, Integer)

                        Dim tbl As New DataTable
                        Form1.GridExportsGeneral.DataSource = tbl
                        Form1.GridExportsGeneral.Refresh()

                        Form1.GridExportsGeneral.DataSource = objs.getCortesSucursales(anio, mes)
                        Form1.GridExportsGeneral.ExportToXlsx(strNombreAchivo)
                        Form1.GridExportsGeneral.DataSource = Nothing
                        SplashScreenManager.CloseForm()

                        Process.Start(strNombreAchivo)

                        Call Form1.Mensaje("CORTES descargados exitosamente")
                    Catch ex As Exception
                        SplashScreenManager.CloseForm()
                        MsgBox(ex.ToString)
                    End Try

                Else
                    SplashScreenManager.CloseForm()
                    MsgBox("Mala conexión a internet o token deshabilitado, revise su conexión a internet e inténtelo nuevamente")
                End If


            End If

        End If



        Return r
    End Function


    'SYNCRONIZAR PRODUCTOS Y PRECIOS
    'REV
    Private Function NavSyncPrecios() As Boolean

        Dim r As Boolean

        Dim objS As New express_sync.classSqlSvrSync(strSqlConectionString, strHostConectionString, Token, StrMyHostConnection)
        If objS.VerificarPagoToken() = True Then


            If FlyoutDialog.Show(Form1.ParentForm, New ViewClave(Form1.txtConfigClaveVerificaExistencia.Text)) = DialogResult.OK Then
                If Confirmacion("¿Está seguro que desea llevar a cabo la sincronización?, se borrarán todos sus productos y precios", Form1.ParentForm) = True Then


                    Dim strBackupdata As String = "BACKUP" & Today.Day.ToString & "-" & Today.Month.ToString & "-" & Today.Year.ToString & "-" & Now.Hour.ToString & "-" & Now.Minute.ToString

                    SplashScreenManager.ShowForm(Form1, GeneralWaitForm.GetType, True, True, ParentFormState.Locked)

                    '1) descarga los productos a la tabla TEMP_PRODUCTOS, 
                    'descarga la tabla TEMP_INVSALDO
                    'descarga TEMP_PRECIOS
                    If objS.GetProductosInvsaldoPreciosTemp(GlobalEmpNit, GlobalEmpNit, GlobalAnioProceso, GlobalMesProceso) = True Then



                        '2) cambia el empnit de las tablas principales
                        If objS.SetBackupProductosPreciosInvsaldo2(GlobalEmpNit, GlobalAnioProceso, GlobalMesProceso, strBackupdata) = True Then

                            '2.2) actualiza el costo en el campo costo unitario para mantener el costo actual
                            If objS.UpdCostoUnitarioProductos(GlobalEmpNit, strBackupdata) = True Then
                            Else
                                Call Form1.Mensaje("Error al actualizar costos de productos. " & objS.DesError)
                            End If


                            '3) finalmente reemplaza el catàlogo principal por los que se encuentran en la tabla temp
                            If objS.replaceProductosInvsaldoPreciosTemp(GlobalEmpNit) = True Then

                                'actualiza el costo de los precios
                                If objS.UpdCostoProductos(GlobalEmpNit) = True Then
                                Else
                                    Call Form1.Mensaje("Error al actualizar costos de precios. " & objS.DesError)
                                End If

                                'actualiza el inventario
                                If objS.UpdateProductosInvsaldo(GlobalEmpNit, GlobalAnioProceso, GlobalMesProceso, strBackupdata) = True Then
                                Else
                                    Call Form1.Mensaje("No se pudo actualizar las existencias, por favor inténtelo manualmente")
                                End If

                                'al final elimino el backup de productos y luego reindexo la info
                                If objS.DeleteBackupProductosPreciosInvsaldo = True Then
                                    Form1.Mensaje("Datos anteriores eliminados exitosamente")
                                End If

                                Call reindexarTablasCatalogoProductos()

                            End If
                            'MsgBox(objS.DesError)
                        Else
                            'NO SE ESTABLECIÒ EL BACKUP
                        End If
                    End If

                    SplashScreenManager.CloseForm()
                    Call Form1.Mensaje("Proceso finalizado exitosamente")
                End If

            Else
                MsgBox("Debe escribir la palabra AUTORIZADO para poder obtener los productos")
            End If

        Else
            MsgBox("Token deshabilitado o falló la conexión al host")
        End If

        Return r



    End Function



    'SYNCRONIZAR PRODUCTOS EXCEPTUANDO LOS PRECIOS
    'REV
    Private Function NavSyncProductos() As Boolean
        Dim r As Boolean

        Dim objS As New express_sync.classSqlSvrSync(strSqlConectionString, strHostConectionString, Token, StrMyHostConnection)
        If objS.VerificarPagoToken() = True Then


            If InputBox("Escriba AUTORIZADO para continuar") = "AUTORIZADO" Then
                If Confirmacion("¿Está seguro que desea llevar a cabo la sincronización?, se borrarán todos sus productos y mantendrá sus precios", Form1.ParentForm) = True Then

                    Dim strBackupdata As String = "BACKUP" & Today.Day.ToString & "-" & Today.Month.ToString & "-" & Today.Year.ToString & "-" & Now.Hour.ToString & "-" & Now.Minute.ToString

                    SplashScreenManager.ShowForm(Form1, GeneralWaitForm.GetType, True, True, ParentFormState.Locked)

                    '1) descarga los productos a la tabla TEMP_PRODUCTOS, descarga la tabla TEMP_INVSALDO
                    If objS.GetProductosInvsaldoTemp(GlobalEmpNit, GlobalEmpNit, GlobalAnioProceso, GlobalMesProceso) = True Then

                        '2) cambia el empnit de las tablas principales
                        If objS.SetBackupProductosPreciosInvsaldo3(GlobalEmpNit, GlobalAnioProceso, GlobalMesProceso, strBackupdata) = True Then

                            '3) finalmente reemplaza el catàlogo principal por los que se encuentran en la tabla temp
                            If objS.replaceProductosInvsaldoTemp(GlobalEmpNit) = True Then

                                'actualiza el costo de los precios
                                If objS.UpdCostoProductos(GlobalEmpNit) = True Then
                                Else
                                    Call Form1.Mensaje("Error al actualizar costos de precios. " & objS.DesError)
                                End If

                                'actualiza el inventario
                                If objS.UpdateProductosInvsaldo(GlobalEmpNit, GlobalAnioProceso, GlobalMesProceso, strBackupdata) = True Then
                                Else
                                    Call Form1.Mensaje("No se pudo actualizar las existencias, por favor inténtelo manualmente")
                                End If

                                'Call Aviso("EXITO", "Se ha descargado el catálogo de productos", Form1)

                            End If
                            'MsgBox(objS.DesError)
                        Else
                            'NO SE ESTABLECIÒ EL BACKUP
                        End If
                    End If

                    SplashScreenManager.CloseForm()
                    Call Form1.Mensaje("Proceso finalizado exitosamente")
                End If

            Else
                MsgBox("Debe escribir la palabra AUTORIZADO para poder obtener los productos")
            End If

        Else
            MsgBox("Token deshabilitado o falló la conexión al host")
        End If

        Return r
    End Function

    'PLANTILLA DE PRODUCTOS
    'REV
    Private Function NavPlantillaProd() As Boolean
        Dim r As Boolean

        If NivelUsuario = 1 Then GoTo PROCEDE_PLANTILLAPRODUCTOS

        If NivelUsuario = 3 Then
            If Form1.SwitchPermisoOp17.IsOn = True Then
                GoTo PROCEDE_PLANTILLAPRODUCTOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

        If NivelUsuario = 2 Then
            If Form1.SwitchPermisoSup17.IsOn = True Then
                GoTo PROCEDE_PLANTILLAPRODUCTOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

        If NivelUsuario = 4 Then
            If Form1.SwitchPermisoN417.IsOn = True Then
                GoTo PROCEDE_PLANTILLAPRODUCTOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 5 Then
            If Form1.SwitchPermisoN517.IsOn = True Then
                GoTo PROCEDE_PLANTILLAPRODUCTOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If
        If NivelUsuario = 6 Then
            If Form1.SwitchPermisoN617.IsOn = True Then
                GoTo PROCEDE_PLANTILLAPRODUCTOS
            Else
                Call Aviso("NO AUTORIZADO", "Usted no puede ingresar a esta sección", Form1)
                Exit Function
            End If
        End If

PROCEDE_PLANTILLAPRODUCTOS:

        If FlyoutDialog.Show(Form1.ParentForm, New ViewClave(Form1.txtConfigClaveVerificaExistencia.Text)) = DialogResult.OK Then

            If Confirmacion("¿Está perfectamente seguro que desea establecer su catálogo de productos y precios como el catálogo principal?", Form1.ParentForm) = True Then

                SplashScreenManager.ShowForm(Form1, GeneralWaitForm.GetType, True, True, ParentFormState.Locked)

                Dim objs As New express_sync.classSqlSvrSync(strSqlConectionString, strHostConectionString, Token, StrMyHostConnection)
                If objs.VerificarPagoToken() = True Then



                    Call Form1.Mensaje("Eliminando Productos Anteriores")


                    'SUBO LOS DATOS DEL BI
                    Dim objBi As New classBI
                    If objBi.deleteCatalogoGeneralProductos = True Then

                    End If
                    If objBi.setCatalogoGeneralProductos(GlobalEmpNit) = True Then
                        Form1.Mensaje("Catálogo BI cargado exitosamente !!")
                    Else
                        Form1.Mensaje("No se cargó el catálogo de productos BI")
                    End If


                    'aca corte el codigo

                    If objs.DeleteProductosPreciosInvsaldo = True Then
                        If objs.PostProductosPreciosInvsaldo(GlobalEmpNit, GlobalAnioProceso, GlobalMesProceso) = True Then
                            SplashScreenManager.CloseForm()
                            Call Aviso("Operación exitosa", "Productos y precios establecidos exitosamente", Form1.ParentForm)
                        Else
                            SplashScreenManager.CloseForm()
                            MsgBox("No se logró establecer el catálogo de Productos y Precios. Error: " & objs.DesError.ToString)
                        End If
                    Else
                        SplashScreenManager.CloseForm()
                        MsgBox("No se pudo eliminar el catálogo actual. Error: " & objs.DesError)
                    End If



                Else
                    SplashScreenManager.CloseForm()
                    MsgBox("Mala conexión a internet o token deshabilitado, revise su conexión a internet e inténtelo nuevamente")
                End If

            End If

        End If

        Return r
    End Function


    'TRASLADOS EN EL HOST
    'TAB
    Private Function NavSyncTraslados(ByVal tipodoc As String) As Boolean
        Dim r As Boolean

        Call AgregarNuevaTab("TRASLADOS EN HOST", New viewSyncTablas(tipodoc))
        SelectedForm = "SYNC"

        Return r
    End Function


    'PEDIDOS EN EL ONLINE - MEREFECT
    'TAB
    Private Function NavOnlinePreventas() As Boolean
        Dim r As Boolean

        Call AgregarNuevaTab("PEDIDOS ONLINE", New viewPedidosPreventa)
        SelectedForm = "ONLINE_PREVENTAS"

        Return r
    End Function





#End Region

    'TAB
    Private Function NavDashboard() As Boolean
        Dim r As Boolean

        If NivelUsuario = 1 Then

            Call AgregarNuevaTab("DASHBOARD", New viewDashboard)

        Else
            Call Aviso("NO AUTORIZADO", "Debe ser Administrador usar esta opción", Form1)
        End If

        Return r
    End Function


End Module

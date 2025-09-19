Imports System.Data.SqlClient
Imports DevExpress.XtraEditors.Camera

Module Variables

    Public GlobalPresupuestoEmpresa As Double = 0
    Public GlobalObjetivoEmpresa As Double = 0


    Public PathLogo As String = Application.StartupPath + "/src/logo.png"

    Public GlobalSelectedFEL_UUDI As String
    Public GlobalSelectedFEL_SERIE As String
    Public GlobalSelectedFEL_NUMERO As String
    Public GlobalSelectedFEL_FECHA As String
    Public GlobalConfigPorcentajeFEL As Double = 1

    Public GlobalInfileUrl As String = "https://report.feel.com.gt/ingfacereport/ingfacereport_documento?uuid="


    Public GlobalSelectedDirCliente As String
    Public GlobalSelectedTipoNit As String  '(devuelve NIT o DPI)

    Public GlobalSelectedString As String = ""
    Public GlobalSelectedCodEmbarqueDigitacion As String = ""

    Public GlobalObsEliminado As String = "NO SE ESPECIFICÓ MOTIVO"

    Public boolLoged As Boolean = False
    Public GlobalEmailEnviar As String

#Region " ** PUBLICAS **"

    Public PagoCliente As Double
    Public PagoClienteTarjeta As Double = 0
    Public PagoRecargoTarjeta As Double = 0

    Public Token As String = "sn" 'token de acceso al host
    Public GlobalUrlFrontEnd As String = ""

    Public GlobalBool As Boolean = False

    'TWILIO
    Public twilioSId As String
    Public twilioToken As String
    Public twilioNumber As String


    Public SelectedForm As String = "LOGIN"
    Public ConfigVerificaExistencias As Boolean

    Public GlobalNomUsuario As String
    Public NivelUsuario As Integer

    Public cn As SqlConnection
    Public cnhbi As SqlConnection

    'Public CnMysql As MySql.Data.MySqlClient.MySqlConnection

    Public FotoCapturada As Image
    Public d As New TakePictureDialog()

    Public Saludar As Boolean = False

    'globales para ver al cliente
    Public GlobalCodCliente As Integer
    Public GlobalNomCliente As String

    Public GlobalEmail As String = "sistemaarespos@gmail.com"

    Public GlobalEmpNit As String = "001"
    Public GlobalNomEmpresa As String
    Public GlobalBodegaCentralEmpnit As String

    Public GlobalFELEnviaCodigoProducto As String = "SI"
    Public GlobalTomarDatosTipoDoc As String = "ENV"
    Public GlobalCoddoc As String = "FACA1"
    Public GlobalCoddocENVIOS As String = "ENVIO01"
    Public GlobalCoddocCOMPRA As String = "COMP"
    Public GlobalCoddocDev As String = "DEV"
    Public GlobalCoddocInginv As String = "INGINV"
    Public GlobalCoddocSalinv As String = "SALINV"
    Public GlobalCoddocTrasSalBodega As String = "TSALBOD"
    Public GlobalCoddocTrasEntradaBodega As String = "TENTBOD"
    Public GlobalCoddocTrasSalSucursal As String = "TSALSUC"
    Public GlobalCoddocTrasEntradaSucursal As String = "TENTSUC"


    Public GlobalCoddocORDENCOMPRA As String = "ORDCOMP"
    Public GlobalCoddocCOTIZ As String = "COTIZ"
    Public GlobalCoddocCorteCaja As String = "CAJA"
    Public GlobalCoddocReciboCliente As String = "RECCLIE"

    Public SelectedNitCliente As String = ""
    Public SelectedNomCliente As String = ""
    Public SelectedTipoPrecioCliente As String = ""

    Public GlobalCodCaja As Integer = 1

    Public GlobalCodVend As Integer 'codigo de vendedor a nivel global

    Public LogoEmpresa As Image ' logo de la empresa que se usa en todos los formularios
    Public GlobalPathFondo As String = Application.StartupPath + "\Src\Fondo.jpg"  'imagen que se usa de fondo para el inicio


    Public GlobalCantidad As Double 'para representar cantidades en cualquier form

    Public GlobalTipoEmpresa As String
    'los tipos de empresa son para cambiar los labels de que los clientes verán
    'TIPOS:
    'POS - Son los puntos de venta, los labels cambian a descripción, descripción2, des3 por ej.
    'FAR - Son los tipo farmacia, los labels en productos son Descr2=Componente, Descr3=Uso del fármaco
    'RES - Es para los restaurantes
    'DIS - Distribuidoras de pre-venta


    Public GlobalSocketIp As String 'ip de la computadora que ejecuta el sistema
    Public GlobalSocketPort As Integer 'puerto para socket

    Public GlobalTituloReporte As String
    Public GlobalNomFac As String
    Public GlobalVendFac As String
    Public GlobalCodProd As String
    Public GlobalDesProd As String

    Public SelectedCode As Integer

    Public SelectedNitProveedor As String
    Public SelectedNomProveedor As String


    Public GlobalAnioProceso As Integer, GlobalMesProceso As Integer

    'variables para la generación de cotizaciones al email
    Public ListadosCoddoc As String, ListadosCorrelativo As Double, ListadosFecha As Date

    Public GlobalDesError As String

    Public GlobalInteger As Integer = 0

    Public GlobalTotalDocumento As Double = 0



#End Region

#Region " ** VENTAS ** "
    Public GlobalModoPOS As Boolean

    Public ClienteNuevoCargado As Boolean = False 'sirve para que no se abra dos veces el user control de nuevo cliente

    Public VentasCodCaja As Integer = 0
    Public VentasCodProducto As String
    Public VentasDesProducto As String
    Public VentasPrecioProducto As Double
    Public VentasCostoProducto As Double
    Public VentasCodMedida As String
    Public VentasEquivale As Integer
    Public VentasCorrelativo As Double
    Public VentasTotalVenta As Double
    Public VentasExento As Integer
    Public VentasConCre As String
    Public VentasAnio As Integer
    Public VentasMes As Integer
    Public VentasExistencia As Double
    Public VentasCodRepartidor As Integer = 0 'codigo de repartido público
    Public VentasDirEntrega As String 'establece la dirección de entrega de una factura o pedido
    Public VentasDireccionCliente As String
    Public VentasNoGuia As String = "SN" 'establece el número de guía o documento
    Public VentasFleteEntrega As Double = 0 'establece el valor del flete por entrega
    Public VentasObs As String
    Public VentasDiasCredito As Integer = 0
    Public VentasFechaVencimiento As Date = Today.Date

    Public VentasNoSerie As String

    Public VentasUnidadesAjuste As Double 'total de unidades a ajustar en inv fisico
    Public var_TotalCosto As Double = 0

    Public TotalVentaFAC As Double

    'Se usa para definir la serie final para ventas
    Public GlobalCoddocFinal As String = ""
    Public GlobalFechaFinal As Date
    Public GlobalCorrelativoFinal As Double = 0

#End Region

#Region " ** COMPRAS ** "
    Public ComprasCodProducto As String
    Public ComprasDesProducto As String
    Public ComprasPrecioProducto As Double
    Public ComprasCostoProducto As Double
    Public ComprasCodMedida As String
    Public ComprasEquivale As Integer
    Public ComprasCorrelativo As Double
    Public ComprasTotalVenta As Double
    Public ComprasConCre As String
    Public ComprasAnio As Integer
    Public ComprasMes As Integer
    Public ComprasExistencia As Double
#End Region

#Region " ** PRODUCTOS ** "
    Public EditarProducto As Boolean = False

    Public ProductosCodprod As String
    Public ProductosCodprod2 As String
    Public ProductosDesProd As String
    Public ProductosDesProd2 As String
    Public ProductosDesProd3 As String
    Public ProductosUxC As Integer
    Public ProductosCosto As Double
    Public ProductosPrecio As Double
    Public ProductosHabilitado As String
    Public ProductosCodMarca As Integer
    Public ProductosCodClaUno As Integer
    Public ProductosCodClaDos As Integer
    Public ProductosCodClaTres As Integer
    Public ProductosDesMarca As String
    Public ProductosDesClaUno As String
    Public ProductosDesClaDos As String
    Public ProductosDesClaTres As String
    Public ProductosFoto As Image
    Public ProductosVencimiento As Date
    Public ProductosSerie As Integer '0) cuando esté activada 1) cuando esté desactivada
    Public ProductosInvMinimo As Double
    Public ProductosExento As Integer
    Public ProductosNF As Integer
    Public ProductosTipoProd As String
    Public ProductosCodmedida As String

#End Region



    Public GlobalSelectedCodEmbarque As String = "GENERAL"
    Public SelectedFELUudi As String = ""

    Public GlobalSelected_FechaInicial As Date
    Public GlobalSelected_FechaFinal As Date

    Public SelectedNomSucursal As String
    Public SelectedDescripcion As String
    Public SelectedCoddoc As String
    Public SelectedFecha As Date
    Public SelectedImporte As Double = 0

    Public SelectedFechaInicial As Date
    Public SelectedFechaFinal As Date

    Public SelectedCodMedida As String
    Public SelectedPrecio As String

    Public SelectedCorrelativo As Double

    Public CorteTotalGastos As Double


    Public GlobalSelectedNitCliente As String
    Public GlobalSelectedNomCliente As String


#Region " ** parametros ** "
    Public GlobalParamAnioInicial, GlobalParamAnioFinal As Integer
    Public GlobalConfigVencimientoMeses As Integer = 0
    Public GlobalParamFechaInicial, GlobalParamFechaFinal As Date

#End Region



    Public Function getTblTipoGastos() As DataTable

        Dim tbl As New DataTable

        With tbl.Columns
            .Add("CODMEDIDA", GetType(String))
            .Add("DESTIPOGASTO", GetType(String))
        End With


        With tbl.Rows
            .Add(New Object() {"000", "GASTOS VARIOS"})
            .Add(New Object() {"001", "ALQUILERES"})
            .Add(New Object() {"002", "ELECTRICIDAD"})
            .Add(New Object() {"003", "TELEFONO"})
            .Add(New Object() {"004", "INTERNET"})
            .Add(New Object() {"005", "AGUA"})
            .Add(New Object() {"006", "GAS"})
            .Add(New Object() {"007", "MANTENIMIENTO"})
            .Add(New Object() {"008", "REPUESTOS"})
            .Add(New Object() {"009", "TALLER"})
            .Add(New Object() {"010", "EQUIPO DE COMPUTACION"})
            .Add(New Object() {"011", "MOBILIARIO Y EQUIPO"})
            .Add(New Object() {"012", "PUBLICIDAD"})
            .Add(New Object() {"013", "SUELDOS"})
            .Add(New Object() {"014", "MATERIALES DE OFICINA"})
            .Add(New Object() {"015", "VIATICOS"})
            .Add(New Object() {"016", "HOTELES"})
            .Add(New Object() {"017", "COMBUSTIBLES"})
            .Add(New Object() {"018", "TRANSPORTES"})
            .Add(New Object() {"019", "PERDIDAS"})
            .Add(New Object() {"020", "ALIMENTACION"})
            .Add(New Object() {"021", "IMPUESTOS"})
        End With

        Return tbl

    End Function


End Module

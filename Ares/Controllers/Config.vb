Module Config

    Public GlobalConfigIVA As Double = 1.12

#Region " Configuraciones Cliente"
    '1) url
    Public varConfigClientUrl As String = "https://www.google.com/"

    '2) modo pos
    Public varConfigClienteModoPos As String = "NO"

    '3) modo tipo cobro
    Public varConfigClienteTipoCobro As String = "NO"

    '4) hora
    Public varConfigClienteHora As String = "SI"

    '5) recordatorios
    Public varConfigClienteRecordatorios As String = "NO"

    '6) ventana inicial
    Public varConfigIntefarce As String




#End Region

#Region " DATOS PREDEFINIDOS "

    'CODIGO DE CAJA PREDEFINIDO
    Public GlobalSelectedCodCaja As Integer = 0

    'SERIE FACTURACION PREDEFINIDO
    Public GlobalSelectedCoddocFac As String = ""


    Public GlobalSelected_Coddoc As String = ""
    Public GlobalSelected_Correlativo As Double = 0
    Public GlobalSelected_FechaDocumento As Date

#End Region

    Public GlobalSelectedAnio As Integer = Today.Year
    Public GlobalSelectedMes As Integer = Today.Month

End Module

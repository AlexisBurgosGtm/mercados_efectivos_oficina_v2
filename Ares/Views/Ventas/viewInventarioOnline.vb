Public Class viewInventarioOnline

    Sub New(ByVal _empnit As String, ByVal _codprod As String)

        ' Esta llamada es exigida por el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().

        empnit = _empnit
        codprod = _codprod

    End Sub

    Dim empnit, codprod As String

    Private Sub viewInventarioOnline_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Call CargarGrid()
    End Sub
    Private Sub CargarGrid()
        Dim objs As New express_sync.classSqlSvrSync(strSqlConectionString, strHostConectionString, Token, StrMyHostConnection)
        Me.GridListado.DataSource = Nothing
        Me.GridListado.DataSource = objs.tblInventarioProductoEmpresas(empnit, codprod)

    End Sub

End Class

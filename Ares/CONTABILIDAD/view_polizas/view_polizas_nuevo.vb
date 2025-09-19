Public Class view_polizas_nuevo

    Sub New(ByVal _editar As Boolean, Optional _drw As DataRow = Nothing)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

        editar = _editar
        drw = _drw

    End Sub

    Dim editar As Boolean = False
    Dim drw As DataRow = Nothing

    Dim objConta As New classConta("POLIZAS")

    Private Sub view_polizas_nuevo_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        If editar = True Then
            Me.lbTitulo.Text = "Editar Póliza Contable"
            Me.txtCodigo.Text = drw.Item(2).ToString
            Me.txtCodigo.Enabled = False
            Me.txtDescripcion.Text = drw.Item(3).ToString
            Me.txtFecha.DateTime = CType(drw.Item(1), Date)
        Else
            Me.lbTitulo.Text = "Nueva Póliza Contable"
            Me.txtFecha.DateTime = Today.Date
            Me.txtCodigo.Select()
        End If

    End Sub

    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click

        If Me.txtCodigo.Text <> "" Then
        Else
            MsgBox("Indique el número de la Póliza")
            Me.txtCodigo.select()
            Exit Sub
        End If

        If Me.txtDescripcion.Text <> "" Then
        Else
            MsgBox("Indique la descripción de la Póliza")
            Me.txtDescripcion.select()
            Exit Sub
        End If

        If getConfirmacion("¿Está seguro que desea Guardar esta Póliza?") = True Then
            If editar = True Then
                'EDITAR
                If objConta.edit_poliza(GlobalEmpNit, CType(drw.Item(0), Integer), Me.txtFecha.DateTime, CType(Me.txtCodigo.Text, Double), Me.txtDescripcion.Text, Me.txtFecha.DateTime) = True Then
                    MsgBox("Póliza actualizada exitosamente!!")
                    Me.btnAceptarTrue.PerformClick()
                Else
                    MsgBox("No se pudo editar. Error: " + GlobalDesError)
                End If
            Else
                'CREAR
                If objConta.insert_poliza(GlobalEmpNit, Me.txtFecha.DateTime, CType(Me.txtCodigo.Text, Double), Me.txtDescripcion.Text, Me.txtFecha.DateTime) = True Then
                    MsgBox("Póliza creada exitosamente!!")
                    Me.btnAceptarTrue.PerformClick()
                Else
                    MsgBox("No se pudo crear. Error: " + GlobalDesError)
                End If
            End If
        End If



    End Sub

End Class

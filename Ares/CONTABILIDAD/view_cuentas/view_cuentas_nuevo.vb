Public Class view_cuentas_nuevo

    Sub New(ByVal _editar As Boolean, Optional _drw As DataRow = Nothing)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        editar = _editar
        drw = _drw

    End Sub

    Dim drw As DataRow
    Dim editar As Boolean = False
    Dim objConta As New classConta("CUENTAS")

    Private Sub view_cuentas_nuevo_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        If editar = True Then

            Me.txtCodigo.Enabled = False

            Me.lbTitulo.Text = "Edición de Cuenta Contable"

            Me.txtCodigo.Text = drw.Item(1).ToString
            Me.txtDescripcion.Text = drw.Item(2).ToString
            Me.cmbNivel.Text = drw.Item(3).ToString
            Me.cmbDA.Text = drw.Item(4).ToString
            Me.cmbPD.Text = drw.Item(5).ToString
            Me.cmbESTFIN.Text = drw.Item(6).ToString
            Me.cmbTIPOEF.Text = drw.Item(7).ToString

        Else
            Me.lbTitulo.Text = "Nueva Cuenta Contable"
            Me.txtCodigo.Select()
        End If



    End Sub



    Private Sub cmbDA_KeyDown(sender As Object, e As KeyEventArgs) Handles cmbDA.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.cmbPD.select()
        End If
    End Sub

    Private Sub cmbPD_KeyDown(sender As Object, e As KeyEventArgs) Handles cmbPD.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.cmbNivel.select()
        End If
    End Sub

    Private Sub cmbNivel_KeyDown(sender As Object, e As KeyEventArgs) Handles cmbNivel.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.cmbESTFIN.select()
        End If
    End Sub

    Private Sub cmbESTFIN_KeyDown(sender As Object, e As KeyEventArgs) Handles cmbESTFIN.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.cmbTIPOEF.select()
        End If
    End Sub

    Private Sub cmbTIPOEF_KeyDown(sender As Object, e As KeyEventArgs) Handles cmbTIPOEF.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.btnGuardar.select()
        End If
    End Sub



    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click

        If Me.txtCodigo.Text <> "" Then
        Else
            MsgBox("Indique el código de cuenta")
            Exit Sub
        End If

        If Me.txtDescripcion.Text <> "" Then
        Else
            MsgBox("Escriba la descripción de la Cuenta")
            Exit Sub
        End If

        If editar = False Then
            If objConta.verify_cuenta(GlobalEmpNit, Me.txtCodigo.Text) = True Then
                MsgBox("Este código de cuenta ya existe")
                Exit Sub
            End If
        End If


        If getConfirmacion("¿Está seguro que desea Guardar esta Cuenta?") = True Then

            If editar = True Then
                If objConta.edit_cuenta(GlobalEmpNit, Me.txtCodigo.Text, Me.txtDescripcion.Text, CType(Me.cmbNivel.Text, Integer), Me.cmbDA.Text, Me.cmbPD.Text, Me.cmbESTFIN.Text, Me.cmbTIPOEF.Text) = True Then
                    MsgBox("Cuenta guardada exitosamente!!")
                    Me.btnAceptarTrue.PerformClick()
                Else
                    MsgBox("No se pudo Guadar. Error: " + GlobalDesError)
                End If
            Else
                If objConta.insert_cuenta(GlobalEmpNit, Me.txtCodigo.Text, Me.txtDescripcion.Text, CType(Me.cmbNivel.Text, Integer), "SI", Me.cmbDA.Text, Me.cmbPD.Text, Me.cmbESTFIN.Text, Me.cmbTIPOEF.Text) = True Then
                    MsgBox("Cuenta guardada exitosamente!!")
                    Me.btnAceptarTrue.PerformClick()
                Else
                    MsgBox("No se pudo Guadar. Error: " + GlobalDesError)
                End If
            End If

        End If



    End Sub







End Class

Public Class view_formatos_nuevo
    Sub New(ByVal _editar As Boolean, Optional _codigo As String = "", Optional _descripcion As String = "")

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        editar = _editar
        codigo = _codigo
        descripcion = _descripcion
    End Sub


    Dim editar As Boolean = False
    Dim codigo As String = ""
    Dim descripcion As String = ""


    Dim objConta As New classConta("FORMATOS")

    Private Sub view_formatos_nuevo_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        If editar = True Then
            Me.lbTitulo.Text = "EDICIÓN FORMATO CONTABLE"
            Me.txtCodigo.Enabled = False
            Me.txtCodigo.Text = codigo
            Me.txtDescripcion.Text = descripcion

        Else
            Me.lbTitulo.Text = "NUEVO FORMATO CONTABLE"
            Me.txtCodigo.Select()
        End If


    End Sub

    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click

        If Me.txtCodigo.Text <> "" Then
        Else
            MsgBox("Indique el código de formato")
            Me.txtCodigo.select()
            Exit Sub
        End If

        If Me.txtDescripcion.Text <> "" Then
        Else
            MsgBox("Indique la descripción del formato")
            Me.txtDescripcion.select()
            Exit Sub
        End If


        If editar = False Then
            If objConta.verify_codformato(GlobalEmpNit, Me.txtCodigo.Text) = True Then
                MsgBox("Este código ya existe, indique otro")
                Exit Sub
            End If
        End If



        If getConfirmacion("¿Está seguro que desea Guardar este Formato?") = True Then

            If editar = True Then
                If objConta.edit_formato(GlobalEmpNit, Me.txtCodigo.Text, Me.txtDescripcion.Text) = True Then
                    MsgBox("Formato actualizado exitosamente !!")
                    Me.btnAceptarTrue.PerformClick()
                Else
                    MsgBox("No se pudo actualizar el formato. Error: " + GlobalDesError)
                End If
            Else
                If objConta.insert_formato(GlobalEmpNit, Me.txtCodigo.Text, Me.txtDescripcion.Text) = True Then
                    MsgBox("Formato creado exitosamente !!")
                    Me.btnAceptarTrue.PerformClick()
                Else
                    MsgBox("No se pudo crear el formato. Error: " + GlobalDesError)
                End If
            End If


        End If


    End Sub



End Class

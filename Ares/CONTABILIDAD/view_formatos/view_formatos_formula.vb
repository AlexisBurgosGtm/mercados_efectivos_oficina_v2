Public Class view_formatos_formula

    Sub New(ByVal _codformato As String, ByVal _desformato As String)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        codformato = _codformato
        desformato = _desformato

    End Sub

    Dim codformato As String = ""
    Dim desformato As String = ""

    Dim objConta As New classConta("PARTIDA_FORMATOS")

    Private Sub view_formatos_formula_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Me.lbFormato.Text = desformato + " (" + codformato + ")"


        With Me.cmbHaber
            .DataSource = objConta.tbl_debe_haber
            .DisplayMember = "DESCRIPCION"
            .ValueMember = "CODIGO"
            .SelectedIndex = 0
        End With

        With Me.cmbCodcuenta
            .DataSource = objConta.tbl_cuentas(GlobalEmpNit)
            .DisplayMember = "CODCUENTA"
            .ValueMember = "CODCUENTA"
        End With

        With Me.cmbDescuenta
            .DataSource = objConta.tbl_cuentas(GlobalEmpNit)
            .DisplayMember = "DESCRIPCION"
            .ValueMember = "CODCUENTA"
        End With


        Call CargarGridCuentasPartida()


    End Sub

    Private Sub cmbCodcuenta_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbCodcuenta.SelectedIndexChanged
        Try
            Me.cmbDescuenta.SelectedValue = Me.cmbCodcuenta.SelectedValue
        Catch ex As Exception

        End Try
    End Sub

    Private Sub cmbDescuenta_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbDescuenta.SelectedIndexChanged
        Try
            Me.cmbCodcuenta.SelectedValue = Me.cmbDescuenta.SelectedValue
        Catch ex As Exception

        End Try
    End Sub

    Private Sub btnAgregarPartida_Click(sender As Object, e As EventArgs) Handles btnAgregarPartida.Click
        If Me.cmbCodcuenta.SelectedValue.ToString <> "" Then
        Else
            MsgBox("Debe seleccionar una Cuenta")
            Me.cmbCodcuenta.select()
            Exit Sub

        End If

        If Me.cmbDebe.Text.ToString <> "" Then
        Else
            MsgBox("Seleccione si pertenece al DEBE o al HABER")
            Exit Sub
        End If

        If Me.cmbHaber.SelectedValue.ToString <> "" Then
        Else
            MsgBox("Seleccione un valor de la cuenta")
            Exit Sub
        End If



        If objConta.insert_cuenta_formato(GlobalEmpNit, codformato, Me.cmbCodcuenta.SelectedValue.ToString, Me.cmbDebe.Text.ToString, Me.cmbHaber.SelectedValue.ToString, "1") = True Then
            Call CargarGridCuentasPartida()
            Me.cmbCodcuenta.select()
        Else
            MsgBox("Error al cargar partida al formato. Error: " + GlobalDesError)
        End If


    End Sub


    Private Sub CargarGridCuentasPartida()
        Me.gridCuentas.DataSource = Nothing
        Me.gridCuentas.DataSource = objConta.tbl_formato_partida(GlobalEmpNit, codformato)
    End Sub



    Dim drw As DataRow
    Private Sub GridViewCuentas_focusedRowChanged(sender As Object, e As DevExpress.XtraGrid.Views.Base.focusedRowChangedEventArgs) Handles GridViewCuentas.focusedRowChanged
        drw = Nothing
        Try
            drw = Me.GridViewCuentas.GetfocusedDataRow
        Catch ex As Exception

        End Try
    End Sub

    Private Sub GridViewCuentas_DoubleClick(sender As Object, e As EventArgs) Handles GridViewCuentas.DoubleClick

        If getConfirmacion("¿Está seguro que desea QUITAR esta cuenta de la partida?") = True Then
            If objConta.delete_cuenta_formato(GlobalEmpNit, CType(drw.Item(0), Integer)) = True Then
                Call CargarGridCuentasPartida()
            Else
                MsgBox("No se puede quitar esta cuenta")
            End If
        End If

    End Sub



End Class

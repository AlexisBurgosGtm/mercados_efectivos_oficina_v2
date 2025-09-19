Public Class viewNuevoDepositoCxc

    Sub New(ByVal _codembarque As String, ByVal _coddoc As String, ByVal _correlativo As Double)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        CodEmbarque = _codembarque
        coddoc_ref = _coddoc
        correlativo_ref = _correlativo
    End Sub

    Dim coddoc_ref As String = ""
    Dim correlativo_ref As Double = 0
    Dim CodEmbarque As String = ""
    Dim objBanco As New classBancos
    Dim objTipoDoc As New ClassTipoDocumentos(GlobalEmpNit)
    Dim objcxc As New ClassCxc()

    Dim saldodocumento As Double = 0

    Private Sub viewNuevoDepositoCxc_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Me.txtFecha.DateTime = Today.Date
        Me.txtImporte.Text = "0"

        Dim tblCoddoc As DataTable
        tblCoddoc = objTipoDoc.tblCoddoc("DPE")


        With Me.cmbBanco
            .DataSource = objBanco.getTblCuentas
            .DisplayMember = "NOMCUENTA"
            .ValueMember = "CODCUENTA"
            .select()
        End With



        With Me.cmbCoddoc
            .DataSource = tblCoddoc
            .DisplayMember = "CODDOC"
            .ValueMember = "CODDOC"
        End With

        Me.txtCoddocRef.Text = coddoc_ref
        Me.txtCorrelativoRef.Text = correlativo_ref
        Me.lbCorrelativo.Text = objTipoDoc.GetCorrelativoDoc(Me.cmbCoddoc.SelectedValue.ToString)

        saldodocumento = objcxc.getSaldoDocumento(GlobalEmpNit, coddoc_ref, correlativo_ref)
        Me.txtRefSaldo.Text = saldodocumento

        Me.txtDescripcion.Text = "PAGO DE CLIENTE POR ABONO A FACTURA " + coddoc_ref + " " + correlativo_ref.ToString

        Me.cmbBanco.Select()

    End Sub


    Private Sub cmbCoddoc_Leave(sender As Object, e As EventArgs) Handles cmbCoddoc.Leave
        Me.lbCorrelativo.Text = objTipoDoc.GetCorrelativoDoc(Me.cmbCoddoc.SelectedValue.ToString)
    End Sub

    Private Sub cmbBanco_KeyDown(sender As Object, e As KeyEventArgs) Handles cmbBanco.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.txtDocumento.select()
        End If
    End Sub

    Private Sub txtDocumento_KeyDown(sender As Object, e As KeyEventArgs) Handles txtDocumento.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.txtResponsable.select()
        End If
    End Sub

    Private Sub txtResponsable_KeyDown(sender As Object, e As KeyEventArgs) Handles txtResponsable.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.txtDescripcion.select()
        End If
    End Sub

    Private Sub txtDescripcion_KeyDown(sender As Object, e As KeyEventArgs) Handles txtDescripcion.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.txtObs.select()
        End If
    End Sub

    Private Sub txtObs_KeyDown(sender As Object, e As KeyEventArgs) Handles txtObs.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.txtImporte.select()
        End If
    End Sub

    Private Sub txtImporte_KeyDown(sender As Object, e As KeyEventArgs) Handles txtImporte.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.btnGuardar.select()
        End If
    End Sub

    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click

        If Double.Parse(Me.txtImporte.Text) > saldodocumento Then
            MsgBox("Abono mayor al saldo actual del documento")
            Exit Sub
        End If

        If Me.txtDocumento.Text <> "" Then
        Else
            MsgBox("Escriba un número de documento, incluso si es inexistente")
            Exit Sub
        End If

        If Me.txtResponsable.Text <> "" Then
        Else
            Me.txtResponsable.Text = "PAGO DE CLIENTE"
        End If

        If Me.txtDescripcion.Text <> "" Then
        Else
            Me.txtDescripcion.Text = "PAGO DE CLIENTE POR ABONO A FACTURA " + coddoc_ref + " " + correlativo_ref.ToString
        End If

        If Me.txtObs.Text <> "" Then
        Else
            Me.txtObs.Text = "SN"
        End If

        If Me.txtImporte.Text <> "" Then
        Else
            MsgBox("Indique el monto del movimiento")
            Exit Sub
        End If

        'verifica si existe el número de documento
        If objBanco.verify_nodocumento(CType(Me.cmbBanco.SelectedValue, Integer), Me.txtDocumento.Text) = True Then
            MsgBox("Este número de documento en esta cuenta ya existe, por favor, rectifique")
            Exit Sub
        End If



        If getConfirmacion("¿Está seguro que desea agregar este depósito (Entrada)?") = True Then
            If objBanco.insert_CxcEntradaCuenta(Me.txtFecha.DateTime, Me.cmbCoddoc.SelectedValue.ToString, Double.Parse(Me.lbCorrelativo.Text), CType(Me.cmbBanco.SelectedValue, Integer), Me.txtDocumento.Text, Me.txtResponsable.Text, Me.txtDescripcion.Text, Me.txtObs.Text, CodEmbarque, Double.Parse(Me.txtImporte.Text), "PAGO CLIENTE CXC", Me.txtCoddocRef.Text, Double.Parse(Me.txtCorrelativoRef.Text)) = True Then

                objTipoDoc.UpdateCorrelativoDoc(Me.cmbCoddoc.SelectedValue.ToString, Double.Parse(Me.lbCorrelativo.Text))

                'ajusta el saldo del documento luego de guardar el abono
                objcxc.getSaldoDocumento(GlobalEmpNit, coddoc_ref, correlativo_ref)

                MsgBox("Movimiento registrado exitosamente !!")
                Me.btnAceptarTrue.PerformClick()
            Else
                MsgBox("No se pudo registrar este movimiento")
            End If
        End If




    End Sub
End Class

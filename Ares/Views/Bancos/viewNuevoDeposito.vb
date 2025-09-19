Public Class viewNuevoDeposito

    Sub New(ByVal _codembarque As String, ByVal _tipo As String)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        CodEmbarque = _codembarque
        TipoMovimiento = _tipo

    End Sub


    Dim TipoMovimiento As String = ""
    Dim CodEmbarque As String = ""
    Dim objBanco As New classBancos
    Dim objTipoDoc As New ClassTipoDocumentos(GlobalEmpNit)

    Private Sub viewNuevoDeposito_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Me.txtFecha.DateTime = Today.Date
        Me.txtImporte.Text = "0"

        Dim tblCoddoc As DataTable

        If TipoMovimiento = "ENTRADA" Then
            Me.lbTitulo.Text = "Nuevo Depósito (Entrada)"
            Me.lbTitulo.ForeColor = Color.ForestGreen
            tblCoddoc = objTipoDoc.tblCoddoc("DPE")
        Else
            Me.lbTitulo.Text = "Nuevo Gasto (Salida)"
            Me.lbTitulo.ForeColor = Color.Red
            tblCoddoc = objTipoDoc.tblCoddoc("DPS")
        End If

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

        With Me.cmbCategoria
            .DataSource = getTblTipoGastos()
            .ValueMember = "DESTIPOGASTO"
            .DisplayMember = "DESTIPOGASTO"
        End With

        Me.lbCorrelativo.Text = objTipoDoc.GetCorrelativoDoc(Me.cmbCoddoc.SelectedValue.ToString)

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
            Me.cmbCategoria.select()
        End If
    End Sub

    Private Sub cmbCategoria_KeyDown(sender As Object, e As KeyEventArgs) Handles cmbCategoria.KeyDown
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

        If Me.txtDocumento.Text <> "" Then
        Else
            MsgBox("Escriba un número de documento, incluso si es inexistente")
            Exit Sub
        End If

        If Me.txtResponsable.Text <> "" Then
        Else
            Me.txtResponsable.Text = "SN"
        End If

        If Me.txtDescripcion.Text <> "" Then
        Else
            MsgBox("Escriba la descripción o motivo del movimiento")
            Exit Sub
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
            MsgBox("Este número de documento en esta cuenta ya existe. A continuación se le mostrará el documento")
            objBanco.rptBoletaMovimiento2(CType(Me.cmbBanco.SelectedValue, Integer), Me.txtDocumento.Text)
            Exit Sub
        End If


        If TipoMovimiento = "ENTRADA" Then
            If getConfirmacion("¿Está seguro que desea agregar este depósito (Entrada)?") = True Then
                If objBanco.insert_EntradaCuenta(Me.txtFecha.DateTime, Me.cmbCoddoc.SelectedValue.ToString, Double.Parse(Me.lbCorrelativo.Text), CType(Me.cmbBanco.SelectedValue, Integer), Me.txtDocumento.Text, Me.txtResponsable.Text, Me.txtDescripcion.Text, Me.txtObs.Text, CodEmbarque, Double.Parse(Me.txtImporte.Text), Me.cmbCategoria.SelectedValue.ToString) = True Then

                    objTipoDoc.UpdateCorrelativoDoc(Me.cmbCoddoc.SelectedValue.ToString, Double.Parse(Me.lbCorrelativo.Text))

                    MsgBox("Movimiento registrado exitosamente !!")
                    Me.btnAceptarTrue.PerformClick()
                Else
                    MsgBox("No se pudo registrar este movimiento")
                End If
            End If
        Else
            If getConfirmacion("¿Está seguro que desea agregar este gasto (Salida)?") = True Then
                If objBanco.insert_SalidaCuenta(Me.txtFecha.DateTime, Me.cmbCoddoc.SelectedValue.ToString, Double.Parse(Me.lbCorrelativo.Text), CType(Me.cmbBanco.SelectedValue, Integer), Me.txtDocumento.Text, Me.txtResponsable.Text, Me.txtDescripcion.Text, Me.txtObs.Text, CodEmbarque, Double.Parse(Me.txtImporte.Text), Me.cmbCategoria.SelectedValue.ToString) = True Then

                    objTipoDoc.UpdateCorrelativoDoc(Me.cmbCoddoc.SelectedValue.ToString, Double.Parse(Me.lbCorrelativo.Text))

                    MsgBox("Movimiento registrado exitosamente !!")
                    Me.btnAceptarTrue.PerformClick()
                Else
                    MsgBox("No se pudo registrar este movimiento")
                End If
            End If
        End If


    End Sub



End Class

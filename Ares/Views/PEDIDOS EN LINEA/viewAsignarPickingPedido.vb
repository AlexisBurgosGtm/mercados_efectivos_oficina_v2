
Public Class viewAsignarPickingPedido

    Sub New(ByVal _coddoc As String, ByVal _correlativo As String, Optional _bloqueado As Boolean = False)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

        coddoc = _coddoc
        correlativo = _correlativo
        bloqueado = _bloqueado
    End Sub


    Dim coddoc, correlativo As String
    Dim bloqueado As Boolean = False
    Dim objHost As New classGeneralHost(strSqlConectionString, strHostConectionString, strHostBiConectionString)
    Dim objEmb As New classEmbarques()



    Private Sub viewAsignarPickingPedido_Load(sender As Object, e As EventArgs) Handles MyBase.Load



        If bloqueado = True Then
            Me.cmbEmbarques.Visible = False
            Me.btnAceptar.Visible = False
            Me.LabelControl1.Text = "UN PEDIDO DAÑADO SOLO PUEDE BLOQUEARSE O ANULARSE"
        End If

        With Me.cmbEmbarques
            '.DataSource = objEmb.tblEmbarquesPendientes(Today.Month, Today.Year)
            .DataSource = objEmb.tblEmbarquesPendientesTodos()
            .DisplayMember = "CODEMBARQUE"
            .ValueMember = "CODEMBARQUE"
            .SelectedIndex = 0
        End With

        If GlobalSelectedCodEmbarqueDigitacion = "" Then
        Else
            Me.cmbEmbarques.SelectedValue = GlobalSelectedCodEmbarqueDigitacion
        End If

        Me.cmbEmbarques.Select()

    End Sub



    Private Sub cmbEmbarques_KeyDown(sender As Object, e As KeyEventArgs) Handles cmbEmbarques.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.btnAceptar.select()
        End If
    End Sub

    Private Sub btnBloquear_Click(sender As Object, e As EventArgs) Handles btnBloquear.Click
        If Confirmacion("¿Está seguro que desea Bloquear este Pedido?", Me.ParentForm) = True Then
            If getConfirmacion("¿Está completamente seguro?") = True Then

                Dim obs As String = InputBox("Describa el motivo de la anulación")
                If obs = "" Then
                    MsgBox("No se puede anular sin explicación")
                    Exit Sub
                End If



                If objHost.updateBloquearPedido(coddoc, correlativo, obs) = True Then
                    MsgBox("Embarque Bloqueado exitosamente !!")
                    Me.btnAceptarTrue.PerformClick()
                Else
                    MsgBox("No se pudo bloquear este embarque")
                    End If

                End If

            End If
    End Sub

    Private Sub btnAceptar_Click(sender As Object, e As EventArgs) Handles btnAceptar.Click

        If Me.cmbEmbarques.SelectedIndex >= 0 Then
            If getConfirmacion("¿Está seguro que desea Confirmar este Pedido?") = True Then

                GlobalSelectedCodEmbarqueDigitacion = Me.cmbEmbarques.SelectedValue.ToString

                If objHost.updateEmbarquePedido(coddoc, correlativo, Me.cmbEmbarques.SelectedValue.ToString) = True Then
                    MsgBox("Embarque asignado exitosamente !!")
                    Me.btnAceptarTrue.PerformClick()
                Else
                    MsgBox("No se pudo asignar este embarque")
                End If

            End If
        Else
            MsgBox("Seleccione un Embarque de la lista")
        End If

    End Sub




    Private Sub btnQuitarEmbarque_Click(sender As Object, e As EventArgs) Handles btnQuitarEmbarque.Click
        If getConfirmacion("¿Está seguro que desea Quitar el Embarque a este pedido?") = True Then

            If objHost.deleteEmbarquePedido(coddoc, correlativo) = True Then
                MsgBox("Embarque quitado exitosamente !!")
                Me.btnAceptarTrue.PerformClick()
            Else
                MsgBox("No se pudo quitar este embarque")
            End If

        End If
    End Sub

    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click


        If getConfirmacion("¿Está seguro que desea Quitar este Pedido de la lista?") = True Then

            Dim confirma As String = InputBox("", "Escriba CONFIRMAR para continuar")
            If confirma = "CONFIRMAR" Then
            Else
                MsgBox("Confirmación incorrecta")
                Exit Sub
            End If

            Dim obs As String = InputBox("Escriba el motivo de la ELIMINACIÓN")
            If obs = "" Then
                MsgBox("Debe indicar el motivo de la eliminación")
                Exit Sub
            End If

            If objHost.updatePedidoEnviado(coddoc, correlativo, obs) = True Then
                MsgBox("El pedido ya no aparecerá en la lista !!")
                Me.btnAceptarTrue.PerformClick()
            Else
                MsgBox("No se pudo quitar de la lista")
            End If

        End If

    End Sub



End Class

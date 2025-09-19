
Imports System.Data.SqlClient
Imports Ares.Form1
Imports DevExpress.XtraBars.Docking2010.Customization

Public Class viewMovInvCantidad


    Sub New(ByVal _ModoPos As Boolean, ByVal _coddoc As String, ByVal _entsal As String)

        ' Esta llamada es exigida por el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().

        ModoPOS = False
        EntSal = _entsal
        Selected_Coddoc = _coddoc
    End Sub

    Dim ModoPOS As Boolean
    Dim EntSal As String
    Dim Selected_Coddoc As String

    Dim totalunidades_documento As Double = 0  'RECABA EL TOTAL DE UNIDADES CONTENIDAS YA EN EL DOCUMENTO

    <STAThread()>
    Private Sub UserControl_VentaCantidad_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        'VERIFICA SI EL SWITCH ESTÁ ACTIVADO PARA PERMITIR
        'DECIMALES EN CANTIDADES
        If Form1.SwitchConfigModoPOS.IsOn = False Then
            Me.txtUCCantidad.Properties.Mask.EditMask = "n0"
            Me.txtUCBonificacion.Properties.Mask.EditMask = "n0"
        End If


        If VentasNoSerie <> "" Then
        Else
            VentasNoSerie = "SN"
        End If



        Me.LbPrecioUnitarioCantidad.Text = "Costo Medida:"
        Me.txtUCPrecio.Enabled = True
        Me.txtUCPrecio.Text = FormatNumber(VentasCostoProducto, 2)
        Me.txtUCTotal.Text = FormatNumber(VentasCostoProducto, 2)

        'pongo invisibles todos los controles irrelevantes
        Me.LbBonif.Visible = False
        Me.txtUCBonificacion.Visible = False
        Me.txtUCPrecio.Visible = False
        Me.txtUCTotal.Visible = False
        Me.LbPrecioUnitarioCantidad.Visible = False
        Me.LabelControl4.Visible = False
        Me.LabelControl7.Visible = False
        Me.LabelControl8.Visible = False




        Me.lbUCDesProducto.Text = VentasDesProducto
        Me.txtUCCantidad.Text = 1
        Me.txtUCBonificacion.Text = 0

        Me.lbExistenciaProducto.Text = VentasExistencia.ToString

        Select Case VentasExistencia
            Case 0
                Me.lbExistenciaProducto.ForeColor = Color.Gray
            Case > 0
                Me.lbExistenciaProducto.ForeColor = Color.MediumSeaGreen
            Case < 0
                Me.lbExistenciaProducto.ForeColor = Color.OrangeRed
        End Select


        Call MostrarPintarColorExistencias()

        Call CargarMedidas()



        Me.cmbUCMedida.SelectedValue = VentasEquivale
        Me.cmbUCMedida.Text = VentasCodMedida
        Me.cmbUCMedida.Select()


        totalunidades_documento = GetCantidadProductoDocumento(Selected_Coddoc, VentasCodProducto)

    End Sub



    Private Sub txtUCCantidad_KeyDown(sender As Object, e As KeyEventArgs) Handles txtUCCantidad.KeyDown
        If e.KeyCode = Keys.Enter Then
            If Me.txtUCCantidad.Text <> "" Then

                Try
                    Me.txtUCTotal.Text = FormatNumber((Double.Parse(Me.txtUCCantidad.Text.Replace(",", "")) * Double.Parse(Me.txtUCPrecio.Text)), 2)
                Catch ex As Exception
                End Try
                Me.cmdUCAceptar.select()


            End If
        End If
    End Sub

    Private Function VerificarCantidad() As Boolean
        If Double.Parse(Me.txtUCCantidad.Text.Replace(",", "")) > 0 Then
            Return True
        Else
            Return False
        End If
    End Function


    'INSERTA EL ITEM EN LA TABLA TEMP O DOCPRODUCTOS

    Private Function InsertarProductoTemp() As Boolean

        Dim totalexentovalue As Double = Double.Parse(Me.txtUCTotal.Text) * VentasExento

        Dim result As Boolean

        Try
            Using cn_temp As New SqlConnection(strSqlConectionString)
                If cn_temp.State <> ConnectionState.Open Then
                    cn_temp.Open()
                End If
                Dim cmd As New SqlCommand("INSERT INTO Temp_Ventas 
                (EMPNIT,CODDOC,CORRELATIVO,CODPROD,DESPROD,CODMEDIDA,EQUIVALE,CANTIDAD,BONIF,TOTALBONIF,TOTALUNIDADES,COSTO,PRECIO,TOTALCOSTO,TOTALPRECIO,NOSERIE,USUARIO,EXENTO,OBS,PRECIOSINIVA,TOTALPRECIOSINIVA) 
                VALUES 
                (@EMPNIT,@CODDOC,@CORRELATIVO,@CODPROD,@DESPROD,@CODMEDIDA,@EQUIVALE,@CANTIDAD,@BONIF,@TOTALBONIF,@TOTALUNIDADES,@COSTO,@PRECIO,@TOTALCOSTO,@TOTALPRECIO,@NOSERIE,@USUARIO,@EXENTO,@OBS,@PRECIOSINIVA,@TOTALPRECIOSINIVA)", cn_temp)

                cmd.Parameters.AddWithValue("@EMPNIT", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@CODDOC", Selected_Coddoc)
                cmd.Parameters.AddWithValue("@CORRELATIVO", VentasCorrelativo)
                cmd.Parameters.AddWithValue("@USUARIO", GlobalNomUsuario)
                cmd.Parameters.AddWithValue("@EXENTO", totalexentovalue)
                cmd.Parameters.AddWithValue("@OBS", Me.txtObs.Text)

                'si el iva del producto es cero, se deja en cero (exento)
                Dim TOTALIVA As Double = 0

                cmd.Parameters.AddWithValue("@PRECIOSINIVA", TOTALIVA) 'TOTAL IVA
                cmd.Parameters.AddWithValue("@TOTALPRECIOSINIVA", Double.Parse(Me.txtUCTotal.Text) - TOTALIVA) 'TOTAL PRECIO SIN IVA
                cmd.Parameters.AddWithValue("@PRECIO", VentasPrecioProducto)
                cmd.Parameters.AddWithValue("@COSTO", Double.Parse(Me.txtUCPrecio.Text))
                cmd.Parameters.AddWithValue("@TOTALPRECIO", (Double.Parse(Me.txtUCCantidad.Text.Replace(",", "")) * VentasPrecioProducto))
                cmd.Parameters.AddWithValue("@TOTALCOSTO", Double.Parse(Me.txtUCCantidad.Text.Replace(",", "")) * Double.Parse(Me.txtUCPrecio.Text))
                cmd.Parameters.AddWithValue("@BONIF", Double.Parse(Me.txtUCBonificacion.Text))
                cmd.Parameters.AddWithValue("@TOTALBONIF", Double.Parse(Me.txtUCBonificacion.Text) * VentasEquivale)
                cmd.Parameters.AddWithValue("@NOSERIE", VentasNoSerie)
                cmd.Parameters.AddWithValue("@CODPROD", VentasCodProducto)
                cmd.Parameters.AddWithValue("@DESPROD", VentasDesProducto)
                cmd.Parameters.AddWithValue("@CODMEDIDA", VentasCodMedida)
                cmd.Parameters.AddWithValue("@EQUIVALE", VentasEquivale)
                cmd.Parameters.AddWithValue("@CANTIDAD", Double.Parse(Me.txtUCCantidad.Text.Replace(",", "")))
                cmd.Parameters.AddWithValue("@TOTALUNIDADES", (Double.Parse(Me.txtUCCantidad.Text.Replace(",", "")) * VentasEquivale))
                cmd.ExecuteNonQuery()
                cmd.Dispose()
                result = True
            End Using
        Catch ex As Exception
                MsgBox("INSERT TEMP: " & ex.ToString)
                GlobalDesError = ex.ToString
                result = False
            End Try

            Return result




    End Function



    Private Function InsertarProductoEdicionFactura() As Boolean

        Dim totalexentovalue As Double = Double.Parse(Me.txtUCTotal.Text) * VentasExento

        If fcn_CrearMovimientoInventario() = True Then

            Dim result As Boolean

            Try
                Using cn As New SqlConnection(strSqlConectionString)
                    If cn.State <> ConnectionState.Open Then
                        cn.Open()
                    End If

                    Dim qry As String = "INSERT INTO DOCPRODUCTOS 
                (EMPNIT,ANIO,MES,DIA,CODDOC,CORRELATIVO,CODPROD,DESPROD,CODMEDIDA,CANTIDAD,EQUIVALE,TOTALUNIDADES,COSTO,PRECIO,TOTALCOSTO,TOTALPRECIO,ENTREGADOS_TOTALUNIDADES,
				    ENTREGADOS_TOTALCOSTO,ENTREGADOS_TOTALPRECIO,COSTOANTERIOR,COSTOPROMEDIO,CANTIDADBONIF,TOTALBONIF,NOSERIE,EXENTO,OBS,TOTALIVA,TOTALSINIVA)
                    VALUES
                (@EMPNIT,@ANIO,@MES,@DIA,@CODDOC,@CORRELATIVO,@CODPROD,@DESPROD,@CODMEDIDA,@CANTIDAD,@EQUIVALE,@TOTALUNIDADES,@COSTO,@PRECIO,@TOTALCOSTO,@TOTALPRECIO,@ENTREGADOS_TOTALUNIDADES,
				    @ENTREGADOS_TOTALCOSTO,@ENTREGADOS_TOTALPRECIO,@COSTOANTERIOR,@COSTOPROMEDIO,@CANTIDADBONIF,@TOTALBONIF,@NOSERIE,@EXENTO,@OBS,@PRECIOSINIVA,@TOTALPRECIOSINIVA)"

                    Dim cmd As New SqlCommand(qry, cn)

                    cmd.Parameters.AddWithValue("@EMPNIT", GlobalEmpNit)
                    cmd.Parameters.AddWithValue("@ANIO", GlobalSelected_FechaDocumento.Year)
                    cmd.Parameters.AddWithValue("@MES", GlobalSelected_FechaDocumento.Month)
                    cmd.Parameters.AddWithValue("@DIA", GlobalSelected_FechaDocumento.Day)
                    cmd.Parameters.AddWithValue("@CODDOC", GlobalSelected_Coddoc)
                    cmd.Parameters.AddWithValue("@CORRELATIVO", GlobalSelected_Correlativo)
                    cmd.Parameters.AddWithValue("@CODPROD", VentasCodProducto)
                    cmd.Parameters.AddWithValue("@DESPROD", VentasDesProducto)
                    cmd.Parameters.AddWithValue("@CODMEDIDA", VentasCodMedida)
                    cmd.Parameters.AddWithValue("@CANTIDAD", Double.Parse(Me.txtUCCantidad.Text.Replace(",", "")))
                    cmd.Parameters.AddWithValue("@EQUIVALE", VentasEquivale)
                    cmd.Parameters.AddWithValue("@TOTALUNIDADES", (Double.Parse(Me.txtUCCantidad.Text.Replace(",", "")) * VentasEquivale))
                    cmd.Parameters.AddWithValue("@COSTO", VentasCostoProducto)
                    cmd.Parameters.AddWithValue("@PRECIO", Double.Parse(Me.txtUCPrecio.Text)) 'VentasPrecioProducto)
                    cmd.Parameters.AddWithValue("@TOTALCOSTO", Double.Parse(Me.txtUCCantidad.Text.Replace(",", "")) * VentasCostoProducto)
                    cmd.Parameters.AddWithValue("@TOTALPRECIO", Double.Parse(Me.txtUCTotal.Text))
                    cmd.Parameters.AddWithValue("@ENTREGADOS_TOTALUNIDADES", (Double.Parse(Me.txtUCCantidad.Text.Replace(",", "")) * VentasEquivale))
                    cmd.Parameters.AddWithValue("@ENTREGADOS_TOTALCOSTO", Double.Parse(Me.txtUCCantidad.Text.Replace(",", "")) * VentasCostoProducto)
                    cmd.Parameters.AddWithValue("@ENTREGADOS_TOTALPRECIO", Double.Parse(Me.txtUCTotal.Text))
                    cmd.Parameters.AddWithValue("@COSTOANTERIOR", VentasCostoProducto)
                    cmd.Parameters.AddWithValue("@COSTOPROMEDIO", VentasCostoProducto)
                    cmd.Parameters.AddWithValue("@CANTIDADBONIF", Double.Parse(Me.txtUCBonificacion.Text))
                    cmd.Parameters.AddWithValue("@TOTALBONIF", Double.Parse(Me.txtUCBonificacion.Text) * VentasEquivale)
                    cmd.Parameters.AddWithValue("@NOSERIE", VentasNoSerie)
                    cmd.Parameters.AddWithValue("@EXENTO", totalexentovalue)
                    cmd.Parameters.AddWithValue("@OBS", Me.txtObs.Text)
                    'si el iva del producto es cero, se deja en cero (exento)
                    Dim TOTALIVA As Double = 0
                    cmd.Parameters.AddWithValue("@PRECIOSINIVA", TOTALIVA) 'TOTAL IVA
                    cmd.Parameters.AddWithValue("@TOTALPRECIOSINIVA", Double.Parse(Me.txtUCTotal.Text) - TOTALIVA) 'TOTAL PRECIO SIN IVA

                    cmd.ExecuteNonQuery()
                    cmd.Dispose()
                    result = True

                End Using
            Catch ex As Exception
                GlobalDesError = ex.ToString
                result = False
            End Try

            Return result

        Else
            MsgBox("Lo lamento, no pude realizar el descuento del Stock, inténtalo de nuevo !! (Lo más seguro es que perdiste conexión al servidor)")
            Return False

        End If

    End Function



    Dim AJUSTE As Double

    Dim objInventario As New classInventario(GlobalEmpNit, GlobalAnioProceso, GlobalMesProceso)

    Private Function fcn_CrearMovimientoInventario() As Boolean

        Try

            Call ObtenerDatosInventario(VentasCodProducto, VentasAnio, VentasMes)

            If EntSal = "ENT" Then

                If objInventario.fcn_InsertarEntradaProducto(VentasCodProducto, (Double.Parse(Me.txtUCCantidad.Text.Replace(",", "")) * VentasEquivale)) = True Then
                End If
            End If
            If EntSal = "SAL" Then

                If objInventario.fcn_InsertarSalidaProducto(VentasCodProducto, (Double.Parse(Me.txtUCCantidad.Text.Replace(",", "")) * VentasEquivale)) = True Then
                End If
            End If

            Return True

        Catch ex As Exception
            MsgBox("Error al crear el movimiento de inventario: " & ex.ToString)
            Return False

        End Try
    End Function


    Private Sub txtUCCantidad_Leave(sender As Object, e As EventArgs) Handles txtUCCantidad.Leave
        Call VerificarCantidadVacios()

    End Sub

    Private Sub VerificarCantidadVacios()

        If Me.txtUCCantidad.Text <> "" Then

            Try
                Me.txtUCTotal.Text = FormatNumber((Double.Parse(Me.txtUCCantidad.Text.Replace(",", "")) * Double.Parse(Me.txtUCPrecio.Text)), 2)
            Catch ex As Exception
            End Try
            Me.cmdUCAceptar.select()


        End If
    End Sub

    Private Sub MostrarPintarColorExistencias()
        If NivelUsuario = 1 Then
            'si es administrador no hay problema
        End If
        If NivelUsuario = 2 Then
            If Form1.SwitchPermisoSup18.IsOn = True Then
                Me.lbExistenciaProducto.ForeColor = Color.White
                Me.lbExistenciaProducto.BackColor = Color.White
            End If
        End If
        If NivelUsuario = 3 Then
            If Form1.SwitchPermisoOp18.IsOn = True Then
                Me.lbExistenciaProducto.ForeColor = Color.White
                Me.lbExistenciaProducto.BackColor = Color.White
            End If
        End If
        If NivelUsuario = 4 Then
            If Form1.SwitchPermisoN418.IsOn = True Then
                Me.lbExistenciaProducto.ForeColor = Color.White
                Me.lbExistenciaProducto.BackColor = Color.White
            End If
        End If
        If NivelUsuario = 5 Then
            If Form1.SwitchPermisoN518.IsOn = True Then
                Me.lbExistenciaProducto.ForeColor = Color.White
                Me.lbExistenciaProducto.BackColor = Color.White
            End If
        End If
        If NivelUsuario = 6 Then
            If Form1.SwitchPermisoN618.IsOn = True Then
                Me.lbExistenciaProducto.ForeColor = Color.White
                Me.lbExistenciaProducto.BackColor = Color.White
            End If
        End If

    End Sub


    Private Sub txtUCPrecio_KeyDown(sender As Object, e As KeyEventArgs) Handles txtUCPrecio.KeyDown
        If e.KeyCode = Keys.Enter Then
            If Me.txtUCPrecio.Text <> "" Then

                If Double.Parse(Me.txtUCPrecio.Text) > 0 Then

                    If VentasCostoProducto >= Double.Parse(Me.txtUCPrecio.Text) Then
                        'If SelectedForm = "VENTAS" Or SelectedForm = "ENVIOS" Or SelectedForm = "LISTADOS" Or SelectedForm = "EMBARQUES" Then

                        'MsgBox("Precio menor o igual que el Costo, por favor rectifique")

                        'Me.txtUCPrecio.Text = FormatNumber(VentasPrecioProducto)

                        'Exit Sub
                        'End If
                    End If


                    Try
                        Me.txtUCTotal.Text = FormatNumber((Double.Parse(Me.txtUCCantidad.Text.Replace(",", "")) * Double.Parse(Me.txtUCPrecio.Text)), 2)
                    Catch ex As Exception
                    End Try

                    'Me.cmdUCAceptar.DialogResult = DialogResult.OK
                    Me.cmdUCAceptar.select()

                End If
            End If
        End If
    End Sub

    Private Sub cmbUCMedida_KeyDown(sender As Object, e As KeyEventArgs) Handles cmbUCMedida.KeyDown
        If e.KeyCode = Keys.Enter Then
            If Me.cmbUCMedida.Text <> "" Then
                Call CargarCostoPrecioMed()
                Me.txtUCCantidad.select()
            Else
                Me.cmbUCMedida.SelectedIndex = 0
                Call CargarCostoPrecioMed()
                Me.txtUCCantidad.select()
            End If

        End If
    End Sub

    Private Sub CargarMedidas()
        Using cn As New SqlConnection(strSqlConectionString)
            If cn.State <> ConnectionState.Open Then
                cn.Open()
            End If

            Dim cmd As New SqlCommand("SELECT CODMEDIDA,EQUIVALE FROM PRECIOS WHERE EMPNIT='" & GlobalEmpNit & "' AND CODPROD='" & VentasCodProducto & "'", cn)
            Dim Dt As DataTable
            Dim Da As New SqlDataAdapter
            Da.SelectCommand = cmd
            Dt = New DataTable
            Da.Fill(Dt)

            With cmbUCMedida
                .DataSource = Dt
                .DisplayMember = "CODMEDIDA"
                .ValueMember = "EQUIVALE"
            End With
            cmd.Dispose()
            'cn.Close()
        End Using

    End Sub

    Private Sub CargarCostoPrecioMed()
        Call AbrirConexionSql()

        Using cn As New SqlConnection(strSqlConectionString)
            If cn.State <> ConnectionState.Open Then
                cn.Open()
            End If

            'DETERMINA EL TIPO DE PRECIO SEGÚN CLIENTE
            Dim tipoprecio As String
            tipoprecio = "PRECIOS.PRECIO"

            'Select Case Form1.lbVentasTipoPrecio.Text
            'Case "PUBLICO"
            'tipoprecio = "PRECIOS.PRECIO"
            'Case "MAYOREO A"
            'tipoprecio = "PRECIOS.MAYOREOA"
            'Case "MAYOREO B"
            'tipoprecio = "PRECIOS.MAYOREOB"
            'Case "MAYOREO C"
            'tipoprecio = "PRECIOS.MAYOREOC"
            'Case Else
            'tipoprecio = "PRECIOS.PRECIO"
            'End Select

            Dim cmd As New SqlCommand("SELECT COSTO," & tipoprecio & " FROM PRECIOS WHERE EMPNIT='" & GlobalEmpNit & "' AND CODPROD='" & VentasCodProducto & "' AND CODMEDIDA='" & Me.cmbUCMedida.Text & "'", cn)
            Dim dr As SqlDataReader
            dr = cmd.ExecuteReader
            dr.Read()
            Try
                If dr.HasRows Then
                    VentasEquivale = Integer.Parse(Me.cmbUCMedida.SelectedValue)
                    VentasCodMedida = Me.cmbUCMedida.Text
                    VentasCostoProducto = Double.Parse(dr(0))
                    VentasPrecioProducto = Double.Parse(dr(1))
                    Me.txtUCPrecio.Text = FormatNumber(VentasCostoProducto, 2)
                    Me.txtUCTotal.Text = FormatNumber((VentasCostoProducto * Double.Parse(Me.txtUCCantidad.Text.Replace(",", ""))), 2)
                End If
            Catch ex As Exception
            End Try
            cmd.Dispose()
            'cn.Close()

        End Using

    End Sub


    Private Sub cmdUCAceptar_Click_1(sender As Object, e As EventArgs) Handles cmdUCAceptar.Click

        Call VerificarCantidadVacios()


Terminar:
        '***********************************************************
        If Me.txtUCCantidad.Text <> "" Then
            If Me.txtObs.Text <> "" Then
            Else
                Me.txtObs.Text = "SN"
            End If
            'verifica que todo esté lleno
            If Me.cmbUCMedida.SelectedIndex >= 0 Then
            Else
                Me.cmbUCMedida.SelectedIndex = 0
            End If
            If Me.txtUCCantidad.Text <> "" Then
            Else
                Me.txtUCCantidad.Text = 1
            End If

            If Double.Parse(Me.txtUCCantidad.Text.Replace(",", "")) = 0 Then

                MsgBox("El total no puede ser cero")

            Else

                If SelectedForm = "LISTADOS" Then
                    'TODAS LAS OPCIONES
                    If InsertarProductoEdicionFactura() = True Then
                        Me.btnRealAceptar.PerformClick()
                    Else
                        MsgBox("Lo siento, No se pudo agregar este producto.. inténtalo de nuevo!! (Seguramente el servidor no me permitió conectarme). " & GlobalDesError)
                    End If

                Else
                    'TODAS LAS OPCIONES
                    If InsertarProductoTemp() = True Then
                        Me.btnRealAceptar.PerformClick()
                    Else
                        MsgBox("Lo siento, No se pudo agregar este producto.. inténtalo de nuevo!! (Seguramente el servidor no me permitió conectarme). " & GlobalDesError)
                    End If

                End If



            End If


        End If
    End Sub

    Private Sub txtUCBonificacion_KeyDown(sender As Object, e As KeyEventArgs) Handles txtUCBonificacion.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.txtUCPrecio.select()
        End If
    End Sub

    Private Sub txtUCBonificacion_Leave(sender As Object, e As EventArgs) Handles txtUCBonificacion.Leave
        If Me.txtUCBonificacion.Text <> "" Then
        Else
            Me.txtUCBonificacion.Text = 0
        End If
        If Double.Parse(Me.txtUCBonificacion.Text) > 0 Then
        Else
            Me.txtUCBonificacion.Text = 0
        End If
    End Sub


    Private Sub btnDescuento_Click(sender As Object, e As EventArgs) Handles btnDescuento.Click
        If FlyoutDialog.Show(Me.ParentForm, New ViewClave(Form1.txtConfigClaveVerificaOperador.Text)) = DialogResult.OK Then
            Me.txtUCPrecio.Enabled = True
            Me.txtUCPrecio.select()
        End If
    End Sub

    Private Sub txtObs_KeyDown(sender As Object, e As KeyEventArgs) Handles txtObs.KeyDown
        If e.KeyCode = Keys.Enter Then
            Me.cmdUCAceptar.select()
        End If
    End Sub

End Class


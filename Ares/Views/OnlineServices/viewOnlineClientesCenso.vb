
Imports System.Data.SqlClient
Imports DevExpress.XtraBars.Docking2010.Customization

Public Class viewOnlineClientesCenso

    Dim objGen As New classGeneralHost(strSqlConectionString, strHostConectionString, strHostBiConectionString)
    Dim objCli As New classClientes(GlobalEmpNit)

    Private Sub viewOnlineClientesCenso_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Call CargarComboboxes()
        Call CargarGrid()

        Call OcultarControles(Me.switchTipoLista.IsOn)

    End Sub


    Private Sub OcultarControles(ByVal editar As Boolean)

        If editar = False Then

            Me.txtCodclie.Visible = True
            Me.txtNitClie.Visible = True
            Me.txtId.Visible = True
            Me.txtTipoNegocio.Visible = True
            Me.txtNegocio.Visible = True
            Me.txtNomclie.Visible = True
            Me.txtDirclie.Visible = True
            Me.txtReferencia.Visible = True
            Me.cmbMunicipio.Visible = True
            Me.cmbDepartamento.Visible = True
            Me.cmbRuta.Visible = True
            Me.txtObs.Visible = True
            Me.txtTelefono.Visible = True
            Me.txtVisita.Visible = True
            Me.cmbSector.Visible = True


        Else

            Me.txtCodclie.Visible = True
            Me.txtNitClie.Visible = True
            Me.txtId.Visible = True
            Me.txtTipoNegocio.Visible = True
            Me.txtNegocio.Visible = True
            Me.txtNomclie.Visible = True
            Me.txtDirclie.Visible = True
            Me.txtReferencia.Visible = True
            Me.cmbMunicipio.Visible = False
            Me.cmbDepartamento.Visible = False
            Me.cmbRuta.Visible = False
            Me.txtObs.Visible = False
            Me.txtTelefono.Visible = True
            Me.txtVisita.Visible = False
            Me.cmbSector.Visible = False

        End If



    End Sub


    Private Sub CargarComboboxes()
        Dim objClie As New classClientes(GlobalEmpNit)

        With Me.cmbMunicipio
            .DataSource = objClie.GetTblMunicipios
            .ValueMember = "CODMUNICIPIO"
            .DisplayMember = "DESMUNICIPIO"
        End With

        With Me.cmbDepartamento
            .DataSource = objClie.GetTblDepartamentos
            .ValueMember = "CODDEPARTAMENTO"
            .DisplayMember = "DESDEPARTAMENTO"
        End With

        With Me.cmbRuta
            .DataSource = objClie.getTblRutas
            .ValueMember = "CODRUTA"
            .DisplayMember = "DESRUTA"
        End With



    End Sub


    Private Sub CargarGrid()

        Me.gridClientesCenso.DataSource = Nothing
        Me.gridClientesCenso.DataSource = objGen.getClientesCenso("PENDIENTE")

    End Sub


    Private Sub CargarGridSolicitudes()

        Me.gridClientesCenso.DataSource = Nothing
        Me.gridClientesCenso.DataSource = objGen.getTblSolicitudClientes()

    End Sub

    Dim drw As DataRow
    Private Sub GridViewClientesCenso_focusedRowChanged(sender As Object, e As DevExpress.XtraGrid.Views.Base.focusedRowChangedEventArgs) Handles GridViewClientesCenso.focusedRowChanged
        drw = Nothing
        Try
            drw = Me.GridViewClientesCenso.GetfocusedDataRow
            Call getDataCliente(drw)
        Catch ex As Exception

        End Try
    End Sub

    Private Sub getDataCliente(ByVal data As DataRow)
        Try


            Me.txtId.Text = data.Item(0).ToString

            If Me.switchTipoLista.IsOn = False Then
                Me.txtCodclie.Text = ""
            Else
                Me.txtCodclie.Text = data.Item(1).ToString
            End If

            Dim objFel As New classFEL
            Me.txtNitClie.Text = objFel.cleanNitCliente(data.Item(2).ToString())
            Me.txtTipoNegocio.Text = data.Item(3).ToString
            Me.txtNegocio.Text = data.Item(4).ToString
            Me.txtNomclie.Text = data.Item(5).ToString
            Me.txtDirclie.Text = data.Item(6).ToString
            Me.txtReferencia.Text = data.Item(7).ToString
            Me.txtMunicipio.Text = data.Item(8).ToString
            Me.txtDepartamento.Text = data.Item(9).ToString
            Me.txtObs.Text = data.Item(10).ToString
            Me.txtTelefono.Text = data.Item(11).ToString
            Me.txtVisita.Text = data.Item(12).ToString
            Me.txtLatitud.Text = data.Item(13).ToString
            Me.txtLongitud.Text = data.Item(14).ToString

            If Me.txtLatitud.Text = "0" Then
                Me.txtLatitud.BackColor = Color.Salmon
                Me.txtLongitud.BackColor = Color.Salmon
            Else
                Me.txtLatitud.BackColor = Color.White
                Me.txtLongitud.BackColor = Color.White
            End If

            'status = data.Item(15).ToString
            Me.txtVendedor.Text = data.Item(16).ToString

            Me.cmbRuta.SelectedValue = getCodRutaEmpleado(CType(drw.Item(18), Integer))
            'email = data.Item(17).ToString
            'codven= data.Item(18).ToString
            Me.cmbMunicipio.SelectedValue = CType(data.Item(19), Integer)
            'codmun= data.Item(19).ToString
            Me.cmbDepartamento.SelectedValue = CType(data.Item(20), Integer)
            'coddepto= data.Item(20).ToString
            Me.cmbSector.Text = data.Item(21).ToString

        Catch ex As Exception

        End Try
    End Sub

    Private Sub btnGenerarCliente_Click(sender As Object, e As EventArgs) Handles btnGenerarCliente.Click

        If Me.txtCodclie.Text <> "" Then
        Else
            Me.btnGenerarCodclie.PerformClick()
            Form1.Mensaje("Se generó un código automáticamente")
        End If

        If Me.txtObs.Text <> "" Then
        Else
            Me.txtObs.Text = "SN"
        End If
        If Me.txtReferencia.Text <> "" Then
        Else
            Me.txtReferencia.Text = "SN"
        End If
        If Me.txtTelefono.Text <> "" Then
        Else
            Me.txtTelefono.Text = "0000"
        End If

        If Me.cmbSector.Text <> "" Then
        Else
            Me.cmbSector.Text = "1"
        End If

        If Me.txtLatitud.Text <> "" Then
        Else
            MsgBox("No se puede agregar un cliente con datos vacíos, por favor verifique la latitud y longitud")
            Exit Sub
        End If

        'INSERTA UN CLIENTE NUEVO
        If Me.switchTipoLista.IsOn = False Then

            'verifica si el campo codclie existe ya en la base de datos
            If objCli.verifyCodClie(Me.txtCodclie.Text) = True Then
                MsgBox("Este código de cliente ya existe, por favor, use otro")
            Else
                If Me.ToggleSwitchAutomatic.IsOn = True Then
                    GoTo insertar_Cliente
                End If

                Dim x As Integer
                x = MsgBox("¿Está a punto de generar un cliente nuevo, desea continuar?", MsgBoxStyle.OkCancel)
                If x = MsgBoxResult.Ok Then
insertar_Cliente:
                    If insertarCliente() = True Then
                        'cambia el status del cliente
                        Dim id As Integer = CType(Me.txtId.Text, Integer)
                        objGen.setStatusClienteCenso(id)

                        'obtiene el último id de clientes 
                        Dim codcli As Integer = getCodUltimoCliente()

                        'genera sube el cliente a la nube
                        If objGen.insertClienteHost(codcli) = True Then

                        End If

                        If Me.ToggleSwitchAutomatic.IsOn = False Then
                            MsgBox("Cliente generado exitosamente!!")
                        End If

                        Call CargarGrid()


                    Else
                        If Me.ToggleSwitchAutomatic.IsOn = False Then
                            MsgBox("No se pudo generar este cliente. Error: " + GlobalDesError)
                        Else
                            Call CargarGrid()
                        End If
                    End If
                End If

            End If



        Else

            'ACTUALIZA LOS DATOS DE UN CLIENTE
            Dim id As Integer = CType(Me.txtId.Text, Integer)

            If updateCliente() = True Then
                MsgBox("Cliente actualizado exitosamente!!")


                If objGen.deleteClienteSolicitud(id) = True Then
                Else
                    MsgBox("No se actualizó el status del cliente, hágalo manualmente. Error: " + GlobalDesError)
                End If

                Call CargarGridSolicitudes()

            Else
                MsgBox("No se pudo actualizar. Error: " + GlobalDesError)
            End If

        End If

    End Sub


    Private Sub btnGenerarCodclie_Click(sender As Object, e As EventArgs) Handles btnGenerarCodclie.Click
        Me.txtCodclie.Text = String.Format("aut{0}-{1}-{2}h{3}:{4}:{5}", Today.Date.Day.ToString, Today.Date.Month.ToString, Today.Date.Year.ToString, Now.Hour.ToString, Now.Minute.ToString, Now.Millisecond.ToString)
    End Sub

    Private Function insertarCliente() As Boolean
        Dim r As Boolean

        'Dim codRuta As Integer = getCodRutaEmpleado(CType(drw.Item(18), Integer))
        'If codRuta = 0 Then
        'Return False
        'Else

        '---------------------------------------------------
        'INSERTA EL CLIENTE EN LA SISTEMA LOCAL
        Using cn As New SqlConnection(strSqlConectionString)
                Try
                    If cn.State <> ConnectionState.Open Then
                        cn.Open()
                    End If

                    Dim sql As String

                    sql = "INSERT INTO CLIENTES (
                    EMPNIT,DPI,NIT,NOMBRECLIENTE,DIRCLIENTE,CODMUNICIPIO,CODDEPARTAMENTO,TELEFONOCLIENTE,EMAILCLIENTE,ESTADOCIVIL,SEXO,
                    FECHANACIMIENTOCLIENTE,LATITUDCLIENTE,LONGITUDCLIENTE,CATEGORIA,CIUDADANIA,OCUPACION,CODRUTA,CALIFICACION,SALDO,FECHAINICIO,
                    HABILITADO,DIAVISITA,LIMITECREDITO,DIASCREDITO,PROVINCIA,TIPONEGOCIO,NEGOCIO,CODCLIE) 
                    VALUES 
                    (@EMPNIT,@DPI,@NIT,@NOMBRECLIENTE,@DIRCLIENTE,@CODMUNICIPIO,@CODDEPARTAMENTO,@TELEFONOCLIENTE,@EMAILCLIENTE,@ESTADOCIVIL,@SEXO,
                    @FECHANACIMIENTOCLIENTE,@LATITUDCLIENTE,@LONGITUDCLIENTE,@CATEGORIA,@CIUDADANIA,@OCUPACION,@CODRUTA,@CALIFICACION,@SALDO,@FECHAINICIO,
                    'SI',@DIAVISITA,@LIMITECREDITO,@DIASCREDITO,@PROVINCIA,@TIPONEGOCIO,@NEGOCIO,@CODCLIE)"

                    Dim cmd As New SqlCommand(sql, cn)
                    cmd.Parameters.AddWithValue("@EMPNIT", GlobalEmpNit)
                    cmd.Parameters.AddWithValue("@DPI", "SN")
                    cmd.Parameters.AddWithValue("@NIT", Me.txtNitClie.Text)
                    cmd.Parameters.AddWithValue("@NOMBRECLIENTE", Me.txtNomclie.Text)
                    cmd.Parameters.AddWithValue("@DIRCLIENTE", Me.txtDirclie.Text)
                    cmd.Parameters.AddWithValue("@CODMUNICIPIO", CType(Me.cmbMunicipio.SelectedValue, Integer)) 'CType(drw.Item(19), Integer))
                    cmd.Parameters.AddWithValue("@CODDEPARTAMENTO", CType(Me.cmbDepartamento.SelectedValue, Integer)) 'CType(drw.Item(20), Integer))
                    cmd.Parameters.AddWithValue("@TELEFONOCLIENTE", Me.txtTelefono.Text)
                    cmd.Parameters.AddWithValue("@EMAILCLIENTE", "SN")
                    cmd.Parameters.AddWithValue("@ESTADOCIVIL", "SOLTERO-A")
                    cmd.Parameters.AddWithValue("@SEXO", "OTROS")
                    cmd.Parameters.AddWithValue("@FECHANACIMIENTOCLIENTE", Today.Date)
                    cmd.Parameters.AddWithValue("@LATITUDCLIENTE", Me.txtLatitud.Text)
                    cmd.Parameters.AddWithValue("@LONGITUDCLIENTE", Me.txtLongitud.Text)
                    cmd.Parameters.AddWithValue("@CATEGORIA", "P")
                cmd.Parameters.AddWithValue("@CIUDADANIA", Me.cmbSector.Text) 'SECTOR
                cmd.Parameters.AddWithValue("@OCUPACION", Me.txtObs.Text)
                    cmd.Parameters.AddWithValue("@CODRUTA", CType(Me.cmbRuta.SelectedValue, Integer)) 'codRuta)
                cmd.Parameters.AddWithValue("@CALIFICACION", "REGULAR")
                cmd.Parameters.AddWithValue("@SALDO", 0)
                    cmd.Parameters.AddWithValue("@FECHAINICIO", Today.Date)
                    cmd.Parameters.AddWithValue("@DIAVISITA", Me.txtVisita.Text)
                    cmd.Parameters.AddWithValue("@LIMITECREDITO", 0)
                    cmd.Parameters.AddWithValue("@DIASCREDITO", 0)
                    cmd.Parameters.AddWithValue("@PROVINCIA", Me.txtReferencia.Text)
                    cmd.Parameters.AddWithValue("@TIPONEGOCIO", Me.txtTipoNegocio.Text)
                    cmd.Parameters.AddWithValue("@NEGOCIO", Me.txtNegocio.Text)
                    cmd.Parameters.AddWithValue("@CODCLIE", Me.txtCodclie.Text)

                    Dim i As Integer = cmd.ExecuteNonQuery()


                    If i > 0 Then
                        r = True
                    Else
                        r = False
                    End If

                Catch ex As Exception
                    GlobalDesError = ex.ToString
                    r = False
                End Try

            End Using
        'End If

        Return r

    End Function


    Private Function updateCliente() As Boolean
        Dim r As Boolean


        '---------------------------------------------------
        'ACTUALIZA EL CLIENTE EN LA SISTEMA LOCAL
        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim sql As String

                sql = "UPDATE CLIENTES SET 
                                    NIT=@NIT,
                                    NOMBRECLIENTE=@NOMBRECLIENTE,
                                    DIRCLIENTE=@DIRCLIENTE,
                                    PROVINCIA=@PROVINCIA,
                                    LATITUDCLIENTE=@LATITUDCLIENTE,
                                    LONGITUDCLIENTE=@LONGITUDCLIENTE,
                                    TIPONEGOCIO=@TIPONEGOCIO,
                                    NEGOCIO=@NEGOCIO,
                                    TELEFONOCLIENTE=@TELEFONOCLIENTE
                            WHERE EMPNIT=@EMPNIT AND CODCLIENTE=@CODCLIE"

                Dim cmd As New SqlCommand(sql, cn)
                cmd.Parameters.AddWithValue("@EMPNIT", GlobalEmpNit)
                'cmd.Parameters.AddWithValue("@ID", CType(Me.txtId.Text, Integer))
                'cmd.Parameters.AddWithValue("@DPI", "SN")
                cmd.Parameters.AddWithValue("@NIT", Me.txtNitClie.Text)
                cmd.Parameters.AddWithValue("@NOMBRECLIENTE", Me.txtNomclie.Text)
                cmd.Parameters.AddWithValue("@DIRCLIENTE", Me.txtDirclie.Text)
                'cmd.Parameters.AddWithValue("@CODMUNICIPIO", CType(Me.cmbMunicipio.SelectedValue, Integer)) 'CType(drw.Item(19), Integer))
                'cmd.Parameters.AddWithValue("@CODDEPARTAMENTO", CType(Me.cmbDepartamento.SelectedValue, Integer)) 'CType(drw.Item(20), Integer))
                cmd.Parameters.AddWithValue("@TELEFONOCLIENTE", Me.txtTelefono.Text)
                'cmd.Parameters.AddWithValue("@EMAILCLIENTE", "SN")
                'cmd.Parameters.AddWithValue("@ESTADOCIVIL", "SOLTERO-A")
                'cmd.Parameters.AddWithValue("@SEXO", "OTROS")
                'cmd.Parameters.AddWithValue("@FECHANACIMIENTOCLIENTE", Today.Date)
                cmd.Parameters.AddWithValue("@LATITUDCLIENTE", Me.txtLatitud.Text)
                cmd.Parameters.AddWithValue("@LONGITUDCLIENTE", Me.txtLongitud.Text)
                'cmd.Parameters.AddWithValue("@CATEGORIA", "P")
                'cmd.Parameters.AddWithValue("@CIUDADANIA", Me.cmbSector.Text) 'SECTOR
                'cmd.Parameters.AddWithValue("@OCUPACION", Me.txtObs.Text)
                'cmd.Parameters.AddWithValue("@CODRUTA", CType(Me.cmbRuta.SelectedValue, Integer)) 'codRuta)
                'cmd.Parameters.AddWithValue("@CALIFICACION", "REGULAR")
                'cmd.Parameters.AddWithValue("@SALDO", 0)
                'cmd.Parameters.AddWithValue("@FECHAINICIO", Today.Date)
                'cmd.Parameters.AddWithValue("@DIAVISITA", Me.txtVisita.Text)
                'cmd.Parameters.AddWithValue("@LIMITECREDITO", 0)
                'cmd.Parameters.AddWithValue("@DIASCREDITO", 0)
                cmd.Parameters.AddWithValue("@PROVINCIA", Me.txtReferencia.Text)
                cmd.Parameters.AddWithValue("@TIPONEGOCIO", Me.txtTipoNegocio.Text)
                cmd.Parameters.AddWithValue("@NEGOCIO", Me.txtNegocio.Text)
                cmd.Parameters.AddWithValue("@CODCLIE", Me.txtCodclie.Text)

                Dim i As Integer = cmd.ExecuteNonQuery()


                If i > 0 Then
                    r = True
                Else
                    r = False
                End If

            Catch ex As Exception
                GlobalDesError = ex.ToString
                r = False
            End Try

        End Using
        'End If

        Return r



    End Function




    'RUTINA ORIGINAL PARA LA CREACION DE CLIENTES DESDE EL CENSO
    Private Function insertarClienteORIGINAL() As Boolean
        Dim r As Boolean

        Dim codRuta As Integer = getCodRutaEmpleado(CType(drw.Item(18), Integer))
        If codRuta = 0 Then
            Return False
        Else


            '---------------------------------------------------
            'INSERTA EL CLIENTE EN LA SISTEMA LOCAL
            Using cn As New SqlConnection(strSqlConectionString)
                Try
                    If cn.State <> ConnectionState.Open Then
                        cn.Open()
                    End If

                    Dim sql As String

                    sql = "INSERT INTO CLIENTES (
                    EMPNIT,DPI,NIT,NOMBRECLIENTE,DIRCLIENTE,CODMUNICIPIO,CODDEPARTAMENTO,TELEFONOCLIENTE,EMAILCLIENTE,ESTADOCIVIL,SEXO,
                    FECHANACIMIENTOCLIENTE,LATITUDCLIENTE,LONGITUDCLIENTE,CATEGORIA,CIUDADANIA,OCUPACION,CODRUTA,CALIFICACION,SALDO,FECHAINICIO,
                    HABILITADO,DIAVISITA,LIMITECREDITO,DIASCREDITO,PROVINCIA,TIPONEGOCIO,NEGOCIO,CODCLIE) 
                    VALUES 
                    (@EMPNIT,@DPI,@NIT,@NOMBRECLIENTE,@DIRCLIENTE,@CODMUNICIPIO,@CODDEPARTAMENTO,@TELEFONOCLIENTE,@EMAILCLIENTE,@ESTADOCIVIL,@SEXO,
                    @FECHANACIMIENTOCLIENTE,@LATITUDCLIENTE,@LONGITUDCLIENTE,@CATEGORIA,@CIUDADANIA,@OCUPACION,@CODRUTA,@CALIFICACION,@SALDO,@FECHAINICIO,
                    'SI',@DIAVISITA,@LIMITECREDITO,@DIASCREDITO,@PROVINCIA,@TIPONEGOCIO,@NEGOCIO,@CODCLIE)"

                    Dim cmd As New SqlCommand(sql, cn)
                    cmd.Parameters.AddWithValue("@EMPNIT", GlobalEmpNit)
                    cmd.Parameters.AddWithValue("@DPI", "SN")
                    cmd.Parameters.AddWithValue("@NIT", Me.txtNitClie.Text)
                    cmd.Parameters.AddWithValue("@NOMBRECLIENTE", Me.txtNomclie.Text)
                    cmd.Parameters.AddWithValue("@DIRCLIENTE", Me.txtDirclie.Text)
                    cmd.Parameters.AddWithValue("@CODMUNICIPIO", CType(drw.Item(19), Integer))
                    cmd.Parameters.AddWithValue("@CODDEPARTAMENTO", CType(drw.Item(20), Integer))
                    cmd.Parameters.AddWithValue("@TELEFONOCLIENTE", Me.txtTelefono.Text)
                    cmd.Parameters.AddWithValue("@EMAILCLIENTE", "SN")
                    cmd.Parameters.AddWithValue("@ESTADOCIVIL", "SOLTERO-A")
                    cmd.Parameters.AddWithValue("@SEXO", "OTROS")
                    cmd.Parameters.AddWithValue("@FECHANACIMIENTOCLIENTE", Today.Date)
                    cmd.Parameters.AddWithValue("@LATITUDCLIENTE", drw.Item(13).ToString)
                    cmd.Parameters.AddWithValue("@LONGITUDCLIENTE", drw.Item(14).ToString)
                    cmd.Parameters.AddWithValue("@CATEGORIA", "P")
                    cmd.Parameters.AddWithValue("@CIUDADANIA", "SN")
                    cmd.Parameters.AddWithValue("@OCUPACION", Me.txtObs.Text)
                    cmd.Parameters.AddWithValue("@CODRUTA", codRuta)
                    cmd.Parameters.AddWithValue("@CALIFICACION", "REGULAR")
                    cmd.Parameters.AddWithValue("@SALDO", 0)
                    cmd.Parameters.AddWithValue("@FECHAINICIO", Today.Date)
                    cmd.Parameters.AddWithValue("@DIAVISITA", Me.txtVisita.Text)
                    cmd.Parameters.AddWithValue("@LIMITECREDITO", 0)
                    cmd.Parameters.AddWithValue("@DIASCREDITO", 0)
                    cmd.Parameters.AddWithValue("@PROVINCIA", Me.txtReferencia.Text)
                    cmd.Parameters.AddWithValue("@TIPONEGOCIO", Me.txtTipoNegocio.Text)
                    cmd.Parameters.AddWithValue("@NEGOCIO", Me.txtNegocio.Text)
                    cmd.Parameters.AddWithValue("@CODCLIE", Me.txtCodclie.Text)

                    Dim i As Integer = cmd.ExecuteNonQuery()


                    If i > 0 Then
                        r = True
                    Else
                        r = False
                    End If

                Catch ex As Exception
                    GlobalDesError = ex.ToString
                    r = False
                End Try

            End Using
        End If

        Return r

    End Function


    'OBTIENE EL ID MÁXIMO DEL CLIENTE PARA OBTENER EL ÚLTIMO CÓDIGO GENERADO
    Private Function getCodUltimoCliente() As Integer
        Dim i As Integer = 0

        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If


                Dim cm As New SqlCommand("SELECT MAX(CODCLIENTE) AS ULTIMO FROM CLIENTES", cn)
                Dim dr As SqlDataReader = cm.ExecuteReader
                dr.Read()
                If dr.HasRows = True Then
                    i = CType(dr(0), Integer)
                Else
                    i = 0
                End If


            Catch ex As Exception
                i = 0
            End Try


        End Using

        Return i

    End Function


    'OBTIENE EL CÓDIGO DE LA RUTA DEL EMPLEADO
    Private Function getCodRutaEmpleado(ByVal codempleado As Integer) As Integer
        Dim i As Integer = 0

        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If


                Dim cm As New SqlCommand("SELECT CODRUTA FROM RUTAS WHERE EMPNIT=@E AND CODEMPLEADO=@C", cn)
                cm.Parameters.AddWithValue("@E", GlobalEmpNit)
                cm.Parameters.AddWithValue("@C", codempleado)
                Dim dr As SqlDataReader = cm.ExecuteReader
                dr.Read()
                If dr.HasRows = True Then
                    i = CType(dr(0), Integer)
                Else
                    i = 0
                End If


            Catch ex As Exception
                i = 0
            End Try


        End Using

        Return i
    End Function

    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click

        If Confirmacion("¿Está seguro que desea ELIMINAR este Cliente?", Me.ParentForm) = True Then

            If FlyoutDialog.Show(Me.ParentForm, New ViewClave(Form1.txtConfigClaveVerificaExistencia.Text)) = DialogResult.OK Then
                Dim id As Integer = CType(Me.txtId.Text, Integer)

                If Me.switchTipoLista.IsOn = False Then

                    If objGen.deleteClienteCenso(id) = True Then
                        MsgBox("Cliente eliminado exitosamente!!")
                        Call CargarGrid()
                    Else
                        MsgBox("No se pudo eliminar el cliente")
                    End If
                Else

                    If objGen.deleteClienteSolicitud(id) = True Then
                        MsgBox("Solicitud eliminada exitosamente!!")
                        Call CargarGrid()
                    Else
                        MsgBox("No se pudo eliminar la solicitud")
                    End If

                End If

            End If

        End If

    End Sub


    Private Sub btnRecargar_Click(sender As Object, e As EventArgs) Handles btnRecargar.Click

        If Me.switchTipoLista.IsOn = False Then
            Call CargarGrid()
        Else
            Call CargarGridSolicitudes()
        End If

    End Sub






    Private Sub SimpleButton1_Click(sender As Object, e As EventArgs) Handles SimpleButton1.Click
        Me.TimerCreate.Stop()
    End Sub

    Private Sub switchTipoLista_Toggled(sender As Object, e As EventArgs) Handles switchTipoLista.Toggled

        If Me.switchTipoLista.IsOn = False Then
            Call CargarGrid()
            Call OcultarControles(Me.switchTipoLista.IsOn)
        Else
            Call CargarGridSolicitudes()
            Call OcultarControles(Me.switchTipoLista.IsOn)
        End If
    End Sub



    Private Sub GridViewClientesCenso_DoubleClick(sender As Object, e As EventArgs) Handles GridViewClientesCenso.DoubleClick

        Dim drwh As DataRow = Me.GridViewClientesCenso.GetfocusedDataRow

        If Me.switchTipoLista.IsOn = True Then

            If Confirmacion("¿Está seguro que desea FINALIZAR los datos de este cliente?", Me.ParentForm) = True Then


                If objGen.setStatusClienteCenso(CType(drwh.Item(0), Integer)) = True Then
                    Call CargarGridSolicitudes()
                    Call OcultarControles(Me.switchTipoLista.IsOn)
                Else
                    MsgBox("No se pudo cambiar el status del cliente. Error: " + GlobalDesError)
                End If




            End If

        End If


    End Sub



End Class

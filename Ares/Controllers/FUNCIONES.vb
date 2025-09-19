Imports System.Data
Imports System.Data.OleDb
Imports System.Data.SqlClient
Imports System.Text
Imports DevExpress.XtraBars.Docking2010.Customization
Imports DevExpress.XtraBars.Docking2010.Views.WindowsUI
Imports Microsoft.Win32
'importaciones para el envio de correo
Imports System
Imports System.Collections
Imports System.Net
Imports System.Net.Mail
Imports System.Net.Mime
Imports DevExpress.XtraEditors.Camera
Imports System.IO
Imports System.Xml
Imports Security
Imports System.Speech.Synthesis
Imports System.ComponentModel
Imports DevExpress.XtraSplashScreen
'**********************************

Module Funciones

    'Función para quitar los saltos de línea de un texto
    Public Function EliminarSaltosLinea(ByVal texto As String, caracterReemplazar As String) As String
        EliminarSaltosLinea = Replace(Replace(texto, Chr(10), caracterReemplazar), Chr(13), caracterReemplazar)
    End Function


    Public Function get_path_to_export(ByVal extension As String) As String

        Dim ruta As String = ""

        Try
            Dim path As New SaveFileDialog
            'path.Filter = extension
            path.ShowDialog()

            ruta = path.FileName.ToString + "." + extension

        Catch ex As Exception
            ruta = Application.StartupPath + "\EXPORTS\EXPORTADO." + extension
        End Try

        Return ruta

    End Function


    Public Function get_path_to_export_name(ByVal nombre_archivo As String) As String

        Dim ruta As String = ""

        Try
            Dim path As New SaveFileDialog
            'path.Filter = extension
            path.Filter = "Excel 2010-2017|*.xlsx|Excel|*.xls" '"*." + extension
            path.FileName = nombre_archivo
            path.ShowDialog()

            ruta = path.FileName.ToString

        Catch ex As Exception
            ruta = Application.StartupPath + "\EXPORTS\EXPORTADO.xlsx" '+ extension
        End Try

        Return ruta

    End Function




#Region " ** LOADER ** "

    Public Sub getLoader()
        Try
            SplashScreenManager.ShowForm(Form1, GeneralWaitForm.GetType, True, True, ParentFormState.Locked)

        Catch ex As Exception

        End Try

    End Sub

    Public Sub closeLoader()
        Try
            SplashScreenManager.CloseForm()
        Catch ex As Exception

        End Try

    End Sub

#End Region


    Public Function get_clave_verificaciones() As Boolean
        If FlyoutDialog.Show(Form1, New ViewClave(Form1.txtConfigClaveVerificaExistencia.Text)) = DialogResult.OK Then
            Return True
        Else
            Return False
        End If
    End Function



    Public Function fcn_actualizar_inventario() As String



        Dim objInventarios As New classInventario(GlobalEmpNit, GlobalAnioProceso, GlobalMesProceso)

        getLoader()

        Dim result As String

        If objInventarios.fcn_actualizar_inventario() = True Then
            result = "Actualización completada exitosamente"
        Else
            result = "Algo salió mal. Error: " & GlobalDesError
        End If

        'SplashScreenManager.CloseForm()
        closeLoader()


        Return result

    End Function

    Public Function GetCantidadProductoDocumento(ByVal coddoc As String, ByVal codprod As String) As Double
        Dim r As Double

        Try
            Using cn_temp As New SqlConnection(strSqlConectionString)
                If cn_temp.State <> ConnectionState.Open Then
                    cn_temp.Open()
                End If

                Dim totalunidades As Double = 0

                Dim cmd As New SqlCommand("SELECT ISNULL(TOTALUNIDADES,0) AS TOTALUNIDADES, ISNULL(TOTALBONIF,0) AS TOTALBONIF 
                            FROM TEMP_VENTAS 
                            WHERE EMPNIT=@E AND CODDOC=@D AND CODPROD=@C", cn_temp)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@D", coddoc)
                cmd.Parameters.AddWithValue("@C", codprod)

                Dim dr As SqlDataReader = cmd.ExecuteReader
                Do While dr.Read
                    totalunidades = totalunidades + (Double.Parse(dr(0)) + Double.Parse(dr(1)))
                Loop
                r = totalunidades

            End Using
        Catch ex As Exception
            'MsgBox(ex.ToString)
            r = 0
        End Try



        Return r

    End Function




    Public Function verify_no_docto(ByVal coddoc As String, ByVal correlativo As Double) As Boolean

        Dim r As Boolean

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("SELECT CODDOC, CORRELATIVO FROM DOCUMENTOS WHERE EMPNIT=@E AND CODDOC=@D AND CORRELATIVO=@N", cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@D", coddoc)
                cmd.Parameters.AddWithValue("@N", correlativo)
                Dim dr As SqlDataReader = cmd.ExecuteReader
                dr.Read()
                If dr.HasRows = True Then
                    r = True
                Else
                    r = False
                End If

            End Using
        Catch ex As Exception
            r = False
        End Try

        Return r

    End Function

    Public Function reindexarTablasCatalogoProductos() As Boolean
        Dim r As Boolean

        Form1.Mensaje("Reindexando tablas del catálogo de productos")

        Try
            Using cn As New SqlConnection(strSqlConectionString)
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("DBCC DBREINDEX (productos);
                                            DBCC DBREINDEX (precios);
                                            DBCC DBREINDEX (invsaldo);
                                            DBCC DBREINDEX (marcas);", cn)
                Dim i As Integer = cmd.ExecuteNonQuery()
                If i > 0 Then
                    r = True
                Else
                    r = False
                End If

            End Using
        Catch ex As Exception
            r = False
        End Try

        Return r
    End Function

    Public Function getClaveVerificaciones() As Boolean
        If FlyoutDialog.Show(Form1, New ViewClave(Form1.txtConfigClaveVerificaExistencia.Text)) = DialogResult.OK Then
            Return True
        Else
            Return False
        End If

    End Function


    Public Function getStrHora() As String
        Dim str As String = ""

        Dim h As String = Now.Hour.ToString
        Dim m As String = Now.Minute.ToString

        str = h + ":" + m

        Return str

    End Function

    Public Function doDbMantenaince() As Boolean
        Dim r As Boolean
        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Form1.Mensaje("Eliminando archivos de backup...")

                Dim cmdDel As New SqlCommand("
                    DELETE FROM PRODUCTOS WHERE EMPNIT LIKE 'BACK%';
                    DELETE FROM PRECIOS WHERE EMPNIT LIKE 'BACK%';
                    DELETE FROM INVSALDO WHERE EMPNIT LIKE 'BACK%';
                    DELETE FROM MEDIDAS WHERE EMPNIT LIKE 'BACK%';
                    DELETE FROM MARCAS WHERE EMPNIT LIKE 'BACK%';", cn)
                cmdDel.ExecuteNonQuery()

                Form1.Mensaje("Reduciendo Log...")
                Dim cmd As New SqlCommand("DBCC SHRINKFILE (2, 1);", cn)
                cmd.ExecuteNonQuery()

                Form1.Mensaje("Indexando tablas...")
                Dim cmdindex As New SqlCommand("DECLARE @TableName varchar(200)
                            DECLARE TableCursor CURSOR FOR
                            SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES
                            WHERE TABLE_TYPE = 'BASE TABLE'
                            OPEN TableCursor
                            FETCH NEXT FROM TableCursor INTO @TableName
                            WHILE @@FETCH_STATUS = 0
                            BEGIN
                            PRINT 'Reindexando ' + @TableName
                            DBCC DBREINDEX (@TableName)
                            FETCH NEXT FROM TableCursor INTO @TableName
                            END
                            CLOSE TableCursor
                            DEALLOCATE TableCursor", cn)
                cmdindex.ExecuteNonQuery()


                Form1.Mensaje("Reduciendo DB...")
                Dim cmdred As New SqlCommand("DBCC SHRINKDATABASE(ONNE);", cn)
                cmdred.ExecuteNonQuery()

                r = True
            Catch ex As Exception
                r = False
            End Try
        End Using

        Return r

    End Function


    Public Function getExistenciaProd(ByVal codprod As String) As Double
        Dim r As Double

        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If

                Dim cmd As New SqlCommand("SELECT SALDO 
                                FROM INVSALDO 
                                WHERE EMPNIT=@E AND CODPROD=@C AND MES=0 AND ANIO=0", cn)
                cmd.Parameters.AddWithValue("@E", GlobalEmpNit)
                cmd.Parameters.AddWithValue("@C", codprod)
                Dim dr As SqlDataReader = cmd.ExecuteReader
                dr.Read()
                If dr.HasRows Then
                    r = Double.Parse(dr(0))
                Else
                    r = 0
                End If

            Catch ex As Exception
                r = 0
            End Try
        End Using

        Return r

    End Function

    Public Function ExisteNitCliente(ByVal NitClie As String) As Boolean
        'SI EL NIT ES CF RETORNA TRUE
        If NitClie = "CF" Then Return False

        Dim r As Boolean

        Using cn As New SqlConnection(strSqlConectionString)
            Try
                If cn.State <> ConnectionState.Open Then
                    cn.Open()
                End If
                Dim cmd As New SqlCommand("SELECT NIT, NOMBRECLIENTE FROM CLIENTES WHERE EMPNIT='" & GlobalEmpNit & "' AND NIT='" & NitClie & "'", cn)
                Dim dr As SqlDataReader = cmd.ExecuteReader
                dr.Read()
                Try
                    If dr.HasRows Then
                        r = True
                    End If
                Catch ex As Exception
                    r = False
                End Try
                dr.Close()
                cmd.Dispose()
            Catch ex As Exception
                r = False
            End Try
        End Using

        Return r
    End Function


    Public Function getConfirmacion(ByVal msn As String) As Boolean
        Dim r As Boolean

        Dim x As Integer
        x = MsgBox(msn, MsgBoxStyle.OkCancel)
        If x = 1 Then
            r = True
        Else
            r = False
        End If

        Return r
    End Function


    Public Function SetRegDataClient(ByVal keyname As String, valor As String) As Boolean
        Dim result As Boolean

        Try
            Dim KeyPath As String = "Software\POS\OnnePOS\Client"

            'Registry.CurrentUser.CreateSubKey(KeyPath)

            Dim key As RegistryKey = Registry.CurrentUser.OpenSubKey(KeyPath, True) ' True indica que se abre para escritura
            key.SetValue(keyname, valor, RegistryValueKind.String)

            result = True

        Catch ex As Exception
            result = False
            GlobalDesError = ex.ToString
        End Try

        Return result

    End Function

    Public Function ReadRegDataClient(ByVal keyname As String) As String
        Dim dt As String
        dt = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\POS\OnnePOS\Client", keyname, Nothing).ToString
        Return dt
    End Function


#Region " ** TOKEN ** "

    Public StrMyHostConnection As String

    Public GlobalTimerToken As Integer

    Public Function BACKUP_getToken() As Boolean

        Try
            Dim data As String
            Dim MyServidor, MyUsuario, MyPass As String
            Dim Mydb As String

            Dim mySqlDb, mySqlUser, mySqlPass, mySqlServer As String

            Dim fic As String = Application.StartupPath + "\token.token"
            Dim sr As New System.IO.StreamReader(fic)
            data = sr.ReadLine()
            MyServidor = sr.ReadLine()
            MyUsuario = sr.ReadLine()
            MyPass = sr.ReadLine()
            Mydb = sr.ReadLine()
            GlobalTimerToken = Integer.Parse(sr.ReadLine())

            Dim espacio As String = sr.ReadLine()

            mySqlServer = sr.ReadLine()
            mySqlUser = sr.ReadLine()
            mySqlPass = sr.ReadLine()
            mySqlDb = sr.ReadLine()

            sr.Close()

            Dim ps As New Seguridad("razors1805")
            Token = ps.DecryptData(data)

            MyUsuario = ps.DecryptData(MyUsuario)
            MyPass = ps.DecryptData(MyPass)

            strHostConectionString = "Data Source=" & MyServidor & ";Initial Catalog=" & Mydb & ";User ID=" & MyUsuario & ";Password=" & MyPass & ";MultipleActiveResultSets=True"
            StrMyHostConnection = String.Format("server={0};user id={1};password={2};database={3};pooling=false", mySqlServer, mySqlUser, mySqlPass, mySqlDb)

            Return True
        Catch ex As Exception
            Return False
        End Try

    End Function

    Public Function getToken() As Boolean

        Dim objToken As New classToken
        objToken.getDataToken()


        Try
            Dim data As String
            Dim MyServidor, MyUsuario, MyPass As String
            Dim Mydb As String


            data = objToken.token
            MyServidor = objToken.host
            MyUsuario = objToken.user
            MyPass = objToken.pass
            Mydb = objToken.db
            GlobalTimerToken = objToken.intervalo

            Token = data

            strHostConectionString = "Data Source=" & MyServidor & ";Initial Catalog=" & Mydb & ";User ID=" & MyUsuario & ";Password=" & MyPass & ";MultipleActiveResultSets=True"
            StrMyHostConnection = ""

            Return True
        Catch ex As Exception
            Return False
        End Try

    End Function


#End Region

#Region " ** NUMEROS A LETRAS ** "
    Public Function Letras(ByVal numero As String) As String
        '********Declara variables de tipo cadena************
        Dim palabras, entero, dec, flag As String

        '********Declara variables de tipo entero***********
        Dim num, x, y As Integer

        flag = "N"

        '**********Número Negativo***********
        If Mid(numero, 1, 1) = "-" Then
            numero = Mid(numero, 2, numero.ToString.Length - 1).ToString
            palabras = "menos "
        End If

        '**********Si tiene ceros a la izquierda*************
        For x = 1 To numero.ToString.Length
            If Mid(numero, 1, 1) = "0" Then
                numero = Trim(Mid(numero, 2, numero.ToString.Length).ToString)
                If Trim(numero.ToString.Length) = 0 Then palabras = ""
            Else
                Exit For
            End If
        Next

        '*********Dividir parte entera y decimal************
        For y = 1 To Len(numero)
            If Mid(numero, y, 1) = "." Then
                flag = "S"
            Else
                If flag = "N" Then
                    entero = entero + Mid(numero, y, 1)
                Else
                    dec = dec + Mid(numero, y, 1)
                End If
            End If
        Next y

        If Len(dec) = 1 Then dec = dec & "0"

        '**********proceso de conversión***********
        flag = "N"

        If Val(numero) <= 999999999 Then
            For y = Len(entero) To 1 Step -1
                num = Len(entero) - (y - 1)
                Select Case y
                    Case 3, 6, 9
                        '**********Asigna las palabras para las centenas***********
                        Select Case Mid(entero, num, 1)
                            Case "1"
                                If Mid(entero, num + 1, 1) = "0" And Mid(entero, num + 2, 1) = "0" Then
                                    palabras = palabras & "cien "
                                Else
                                    palabras = palabras & "ciento "
                                End If
                            Case "2"
                                palabras = palabras & "doscientos "
                            Case "3"
                                palabras = palabras & "trescientos "
                            Case "4"
                                palabras = palabras & "cuatrocientos "
                            Case "5"
                                palabras = palabras & "quinientos "
                            Case "6"
                                palabras = palabras & "seiscientos "
                            Case "7"
                                palabras = palabras & "setecientos "
                            Case "8"
                                palabras = palabras & "ochocientos "
                            Case "9"
                                palabras = palabras & "novecientos "
                        End Select
                    Case 2, 5, 8
                        '*********Asigna las palabras para las decenas************
                        Select Case Mid(entero, num, 1)
                            Case "1"
                                If Mid(entero, num + 1, 1) = "0" Then
                                    flag = "S"
                                    palabras = palabras & "diez "
                                End If
                                If Mid(entero, num + 1, 1) = "1" Then
                                    flag = "S"
                                    palabras = palabras & "once "
                                End If
                                If Mid(entero, num + 1, 1) = "2" Then
                                    flag = "S"
                                    palabras = palabras & "doce "
                                End If
                                If Mid(entero, num + 1, 1) = "3" Then
                                    flag = "S"
                                    palabras = palabras & "trece "
                                End If
                                If Mid(entero, num + 1, 1) = "4" Then
                                    flag = "S"
                                    palabras = palabras & "catorce "
                                End If
                                If Mid(entero, num + 1, 1) = "5" Then
                                    flag = "S"
                                    palabras = palabras & "quince "
                                End If
                                If Mid(entero, num + 1, 1) > "5" Then
                                    flag = "N"
                                    palabras = palabras & "dieci"
                                End If
                            Case "2"
                                If Mid(entero, num + 1, 1) = "0" Then
                                    palabras = palabras & "veinte "
                                    flag = "S"
                                Else
                                    palabras = palabras & "veinti"
                                    flag = "N"
                                End If
                            Case "3"
                                If Mid(entero, num + 1, 1) = "0" Then
                                    palabras = palabras & "treinta "
                                    flag = "S"
                                Else
                                    palabras = palabras & "treinta y "
                                    flag = "N"
                                End If
                            Case "4"
                                If Mid(entero, num + 1, 1) = "0" Then
                                    palabras = palabras & "cuarenta "
                                    flag = "S"
                                Else
                                    palabras = palabras & "cuarenta y "
                                    flag = "N"
                                End If
                            Case "5"
                                If Mid(entero, num + 1, 1) = "0" Then
                                    palabras = palabras & "cincuenta "
                                    flag = "S"
                                Else
                                    palabras = palabras & "cincuenta y "
                                    flag = "N"
                                End If
                            Case "6"
                                If Mid(entero, num + 1, 1) = "0" Then
                                    palabras = palabras & "sesenta "
                                    flag = "S"
                                Else
                                    palabras = palabras & "sesenta y "
                                    flag = "N"
                                End If
                            Case "7"
                                If Mid(entero, num + 1, 1) = "0" Then
                                    palabras = palabras & "setenta "
                                    flag = "S"
                                Else
                                    palabras = palabras & "setenta y "
                                    flag = "N"
                                End If
                            Case "8"
                                If Mid(entero, num + 1, 1) = "0" Then
                                    palabras = palabras & "ochenta "
                                    flag = "S"
                                Else
                                    palabras = palabras & "ochenta y "
                                    flag = "N"
                                End If
                            Case "9"
                                If Mid(entero, num + 1, 1) = "0" Then
                                    palabras = palabras & "noventa "
                                    flag = "S"
                                Else
                                    palabras = palabras & "noventa y "
                                    flag = "N"
                                End If
                        End Select
                    Case 1, 4, 7
                        '*********Asigna las palabras para las unidades*********
                        Select Case Mid(entero, num, 1)
                            Case "1"
                                If flag = "N" Then
                                    If y = 1 Then
                                        palabras = palabras & "uno "
                                    Else
                                        palabras = palabras & "un "
                                    End If
                                End If
                            Case "2"
                                If flag = "N" Then palabras = palabras & "dos "
                            Case "3"
                                If flag = "N" Then palabras = palabras & "tres "
                            Case "4"
                                If flag = "N" Then palabras = palabras & "cuatro "
                            Case "5"
                                If flag = "N" Then palabras = palabras & "cinco "
                            Case "6"
                                If flag = "N" Then palabras = palabras & "seis "
                            Case "7"
                                If flag = "N" Then palabras = palabras & "siete "
                            Case "8"
                                If flag = "N" Then palabras = palabras & "ocho "
                            Case "9"
                                If flag = "N" Then palabras = palabras & "nueve "
                        End Select
                End Select

                '***********Asigna la palabra mil***************
                If y = 4 Then
                    If Mid(entero, 6, 1) <> "0" Or Mid(entero, 5, 1) <> "0" Or Mid(entero, 4, 1) <> "0" Or
                    (Mid(entero, 6, 1) = "0" And Mid(entero, 5, 1) = "0" And Mid(entero, 4, 1) = "0" And
                    Len(entero) <= 6) Then palabras = palabras & "mil "
                End If

                '**********Asigna la palabra millón*************
                If y = 7 Then
                    If Len(entero) = 7 And Mid(entero, 1, 1) = "1" Then
                        palabras = palabras & " millón "
                    Else
                        palabras = palabras & " millones "
                    End If
                End If
            Next y

            '**********Une la parte entera y la parte decimal*************
            If dec <> "" Then
                Letras = palabras & "con " & dec & "/100"
            Else
                Letras = palabras
            End If
        Else
            Letras = ""
        End If
    End Function
#End Region

    Public Function VerificarClaveVendedor(ByVal Owner As Form, ByVal CodVen As Integer, ByVal Clave As String) As Boolean

        Call AbrirConexionSql()
        Dim cmd As New SqlCommand("SELECT NOMVEN FROM VENDEDORES WHERE CODVEN=" & CodVen & " AND EMPNIT='" & GlobalEmpNit & "' AND CLAVE='" & Clave & "'", cn)
        Dim dr As SqlDataReader = cmd.ExecuteReader
        dr.Read()
        Try
            If dr.HasRows Then
                Return True
            End If
        Catch ex As Exception
            Return False
        End Try
        dr.Close()
        cmd.Dispose()
        cn.Close()

    End Function


    Public Function fcn_HablarTexto(ByVal texto As String) As Boolean
        Try
            Dim Hablar As New SpeechSynthesizer
            Hablar.SpeakAsync(texto)
            'Hablar.Dispose()
            Return True
        Catch ex As Exception
            Return False
        End Try


    End Function


    Public Function AbrirConexionSql() As Boolean
        If cn.State = ConnectionState.Closed Then
            cn = New SqlConnection(strSqlConectionString)
            cn.Open()
        End If

        If cn.State = ConnectionState.Connecting Then

        End If

        'Try
        'If cn.State = 0 Then
        'cn.Open()
        'End If
        'Return True
        'Catch ex As Exception
        ' Return False
        ' End Try
    End Function


    'OBTIENE LA IMAGEN DEL CAMPO BINARIO DE SQL
    Public Function ObtenerImgSql(ByVal DrField As Object) As Image
        Try
            Dim imageData As Byte()

            If DrField Is DBNull.Value Then
                Return Nothing
            Else
                imageData = DrField
                Using ms As New MemoryStream(imageData, 0, imageData.Length)
                    ms.Write(imageData, 0, imageData.Length)
                    Return Image.FromStream(ms, True)
                End Using
            End If
        Catch ex As Exception
            Return Nothing
        End Try
    End Function

    Public Function DiaSemanaPago(ByVal fecha As Date) As Integer
        Return Weekday(fecha, 2)
    End Function


    Private Sub CargarCorrelativo()

        Using cn As New SqlConnection(strSqlConectionString)
            If cn.State <> ConnectionState.Open Then
                cn.Open()
            End If


            Dim dr As SqlDataReader
            Dim cmd As New SqlCommand
            cmd.Connection = cn
            cmd.CommandType = System.Data.CommandType.Text
            cmd.CommandText = "SELECT Correlativo FROM TipoDocumentos WHERE CodDocumento='SVC'"
            dr = cmd.ExecuteReader()
            dr.Read()

            If dr.HasRows Then
                'Me.txtCorrelativo.Text = dr(0).ToString
            End If

            dr.Close()
            dr = Nothing

            'cn.Close()
            cmd.Dispose()
        End Using

    End Sub

    Public Sub Aviso(ByVal Titulo As String, ByVal Mensaje As String, ByVal Owner As Form)
        Dim action As New FlyoutAction()
        action.Caption = Titulo
        action.Description = Mensaje
        action.Commands.Add(FlyoutCommand.OK)

        FlyoutDialog.Show(Owner, action)

    End Sub

    Public Function Confirmacion(ByVal Mensaje As String, ByVal Owner As Form) As Boolean
        Dim action As New FlyoutAction()
        action.Caption = "Confirme"
        action.Description = Mensaje
        action.Commands.Add(FlyoutCommand.OK)
        action.Commands.Add(FlyoutCommand.Cancel)

        '  action.Image = Image.FromFile("")
        Dim x As Integer
        x = FlyoutDialog.Show(Owner, action)

        If x = DialogResult.OK Then
            Return True
        Else
            Return False
        End If

    End Function


    ''' <summary>
    ''' String que contiene la cadena de conexión de la base de datos local SQl
    ''' </summary>
    Public strSqlConectionString As String

    ''' <summary>
    ''' String que contiene la cadena de conexión al host de sincronización
    ''' </summary>
    Public strHostConectionString As String 'cadena de conexión al host de sincronizacioens
    Public strHostBiConectionString As String 'cadena de conexión al bi

    Public GlobalTipoConexion As String = ""

    Public Sub CargarConexion()

        Try
            Dim ps As New Security.Seguridad("razors1805")

            Dim localdb = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\POS\OnnePOS\Server", "LocalDb", Nothing).ToString
            Dim server = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\POS\OnnePOS\Server", "server", Nothing).ToString
            Dim dbs = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\POS\OnnePOS\Server", "db", Nothing).ToString
            Dim user = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\POS\OnnePOS\Server", "user", Nothing).ToString
            Dim pass = ps.DecryptData(My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\POS\OnnePOS\Server", "pass", Nothing).ToString)
            GlobalTipoConexion = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\POS\OnnePOS\Server", "tipo_conexion", Nothing).ToString

            'If localdb = "SI" Then
            'strSqlConectionString = "Server=(localdb)\v11.0;Integrated Security=true;attachDbFileName=" + Application.StartupPath + "\SYNC\ARES.mdf;MultipleActiveResultSets=True"
            'Else
            strSqlConectionString = "Data Source=" & server & ";Initial Catalog=" & dbs & ";User ID=" & user & ";Password=" & pass & ";MultipleActiveResultSets=True"
            'End If

            cn = New SqlConnection(strSqlConectionString)

        Catch ex As Exception
            MsgBox("No hay registro de conexión")
        End Try


    End Sub


    Public Sub CargarConexionBI()

        Try

            Dim objToken As New classToken
            objToken.getDataTokenBi()


            Dim server = (objToken.Bihost).ToString
            Dim dbs = (objToken.Bidb).ToString
            Dim user = (objToken.Biuser).ToString
            Dim pass = (objToken.Bipass).ToString


            strHostBiConectionString = "Data Source=" & server & ";Initial Catalog=" & dbs & ";User ID=" & user & ";Password=" & pass & ";MultipleActiveResultSets=True"

            cnhbi = New SqlConnection(strHostBiConectionString)

        Catch ex As Exception
            'MsgBox("No hay registro de conexión al hosting bi")
            strHostBiConectionString = ""
        End Try


    End Sub

    Public Sub BACKUP_CargarConexionBI()

        Try
            Dim ps As New Security.Seguridad("razors1805")

            Dim server = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\POS\OnnePOS\ServerBI", "server", Nothing).ToString
            Dim dbs = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\POS\OnnePOS\ServerBI", "db", Nothing).ToString
            Dim user = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\POS\OnnePOS\ServerBI", "user", Nothing).ToString
            Dim pass = ps.DecryptData(My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\POS\OnnePOS\ServerBI", "pass", Nothing).ToString)


            strHostBiConectionString = "Data Source=" & server & ";Initial Catalog=" & dbs & ";User ID=" & user & ";Password=" & pass & ";MultipleActiveResultSets=True"

            cnhbi = New SqlConnection(strHostBiConectionString)

        Catch ex As Exception
            'MsgBox("No hay registro de conexión al hosting bi")
        End Try


    End Sub

    'customize
    Public GlobalSkin As String, TipoPOS As String, GlobalIndex As String
    Public GlobalTipoProd As String = "P"
    Public GlobalTipoPrecio As String = "PUBLICO"


    Public Sub CargarCustomize()
        Try
            Dim fic As String = Application.StartupPath + "\TEMP\Customize.txt"
            Dim sr As New System.IO.StreamReader(fic)
            GlobalTipoProd = sr.ReadLine()
            TipoPOS = sr.ReadLine()
            GlobalIndex = sr.ReadLine()
            sr.Close()

        Catch ex As Exception

        End Try
    End Sub

    Public GlobalPathReportes As String = Application.StartupPath + "\Reports\"

    '*********** RUTINA TEMPORAL PARA PRE-SELECCIONAR UN CODDOC PARA LAS VENTAS EN MÚLTIPLES USUARIOS
    Public Sub CargarCoddoc()
        GlobalSelectedCodCaja = CType(My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\POS\OnnePOS\Client", "caja", Nothing), Integer)
        GlobalSelectedCoddocFac = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\POS\OnnePOS\Client", "coddocfac", Nothing).ToString

        GlobalTipoProd = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\POS\OnnePOS\Client", "config_tipoprod", Nothing).ToString  'tipo producto
        GlobalTipoPrecio = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\POS\OnnePOS\Client", "config_tipoprecio", Nothing).ToString 'tipo precio
        GlobalCoddocDev = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\POS\OnnePOS\Client", "coddoc_dev", Nothing).ToString  'x devoluciones
        GlobalCoddocInginv = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\POS\OnnePOS\Client", "coddoc_inginv", Nothing).ToString  'x ingreso inventario
        GlobalCoddocSalinv = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\POS\OnnePOS\Client", "coddoc_salinv", Nothing).ToString  'x salida inventario

        GlobalCoddoc = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\POS\OnnePOS\Client", "coddocfac", Nothing).ToString

        GlobalCoddocCOTIZ = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\POS\OnnePOS\Client", "coddoc_cot", Nothing).ToString 'cotizaciones
        GlobalCoddocCOMPRA = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\POS\OnnePOS\Client", "coddoc_com", Nothing).ToString 'x compra
        GlobalCoddocReciboCliente = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\POS\OnnePOS\Client", "coddoc_recc", Nothing).ToString 'recibo
        GlobalCoddocTrasSalBodega = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\POS\OnnePOS\Client", "coddoc_tbsalida", Nothing).ToString 'tras salida bbodega
        GlobalCoddocTrasEntradaBodega = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\POS\OnnePOS\Client", "coddoc_tbentrada", Nothing).ToString 'tras entrada bodega
        GlobalCoddocTrasSalSucursal = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\POS\OnnePOS\Client", "coddoc_tssalida", Nothing).ToString 'tras salida sucursal
        GlobalCoddocTrasEntradaSucursal = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\POS\OnnePOS\Client", "coddoc_tsentrada", Nothing).ToString 'tras entrada sucursal
        GlobalTomarDatosTipoDoc = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\POS\OnnePOS\Client", "config_tomardatos", Nothing).ToString 'para tomar datos COT o ENV
        GlobalFELEnviaCodigoProducto = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\POS\OnnePOS\Client", "config_fel_enviarcodprod", Nothing).ToString 'envia o no el codprod en las fel

        GlobalPathReportes = Application.StartupPath + "\Reports\"
    End Sub


    Public Sub BACKUP_CargarCoddoc()
        Try
            Dim fic As String = Application.StartupPath + "\TEMP\CODDOC.TXT"
            Dim sr As New System.IO.StreamReader(fic)
            GlobalCoddocENVIOS = sr.ReadLine()
            GlobalCoddoc = sr.ReadLine()
            GlobalCoddocCOTIZ = sr.ReadLine()
            GlobalCoddocCOMPRA = sr.ReadLine()
            GlobalCoddocReciboCliente = sr.ReadLine()
            GlobalCoddocTrasSalBodega = sr.ReadLine()
            sr.Close()
        Catch ex As Exception
            MessageBox.Show("No existe Temp/coddoc.txt, consulte a servicio técnico")
            End
        End Try
    End Sub
    '*********************************


    Public Sub EnviarGmail(ByVal Subject As String, ByVal Body As String, ByVal Destino As String)
        'GmailEmisor = "sistemaarespos@gmail.com"
        'GmailEmisorPass = "razors1805"
        Try

            Dim MMessage As System.Net.Mail.MailMessage = New MailMessage

            Try
                MMessage.To.Add(Destino)
            Catch ex As Exception
                MMessage.To.Add("ralexmailreu@gmail.com")
            End Try


            MMessage.From = New MailAddress(GmailEmisor, GmailEmisor, System.Text.Encoding.UTF8)
            MMessage.Subject = Subject
            MMessage.SubjectEncoding = System.Text.Encoding.UTF8
            MMessage.Body = Body
            MMessage.BodyEncoding = System.Text.Encoding.UTF8
            MMessage.IsBodyHtml = False

            Dim sClient As New SmtpClient()
            sClient.Credentials = New System.Net.NetworkCredential(GmailEmisor, GmailEmisorPass)
            sClient.Host = "smtp.gmail.com"
            sClient.Port = 587

            sClient.EnableSsl = True


            sClient.Send(MMessage)
        Catch ex As System.Net.Mail.SmtpException
            'MsgBox(ex.ToString)
        End Try

    End Sub
    Public Sub EnviarGmailAdjunto(ByVal Subject As String, ByVal Body As String, ByVal Destino As String, ByVal RutaAdjunto As String)

        'GmailEmisor = "sistemaarespos@gmail.com"
        'GmailEmisorPass = "razors1805"

        Try

            Dim MMessage As System.Net.Mail.MailMessage = New MailMessage
            MMessage.To.Add(Destino)
            MMessage.From = New MailAddress(GmailEmisor, GmailEmisor, System.Text.Encoding.UTF8)
            MMessage.Subject = Subject
            MMessage.SubjectEncoding = System.Text.Encoding.UTF8
            MMessage.Body = Body
            MMessage.BodyEncoding = System.Text.Encoding.UTF8
            MMessage.IsBodyHtml = False
            Dim archivo As Net.Mail.Attachment = New Net.Mail.Attachment(RutaAdjunto)
            MMessage.Attachments.Add(archivo)

            Dim sClient As New SmtpClient()
            sClient.Credentials = New System.Net.NetworkCredential(GmailEmisor, GmailEmisorPass)
            sClient.Host = "smtp.gmail.com"
            sClient.Port = 587

            sClient.EnableSsl = True


            sClient.Send(MMessage)
        Catch ex As System.Net.Mail.SmtpException
            '   MsgBox(ex.ToString)
        End Try

    End Sub
    'variables globales para correo y pass del gmail
    Public GmailEmisor As String
    Public GmailEmisorPass As String


    Public Sub EnviarGmail2(ByVal Subject As String, ByVal Body As String)
        'GmailEmisor = "sistemaarespos@gmail.com"
        'GmailEmisorPass = "razors1805"

        Dim MMessage As System.Net.Mail.MailMessage = New MailMessage
        MMessage.To.Add("ralexmailreu@gmail.com")
        MMessage.From = New MailAddress(GmailEmisor, GmailEmisor, System.Text.Encoding.UTF8)
        MMessage.Subject = Subject
        MMessage.SubjectEncoding = System.Text.Encoding.UTF8
        MMessage.Body = Body
        MMessage.BodyEncoding = System.Text.Encoding.UTF8
        MMessage.IsBodyHtml = False

        Dim sClient As New SmtpClient()
        sClient.Credentials = New System.Net.NetworkCredential(GmailEmisor, GmailEmisorPass)
        sClient.Host = "smtp.gmail.com"
        sClient.Port = 587

        sClient.EnableSsl = True

        Try
            sClient.Send(MMessage)
        Catch ex As System.Net.Mail.SmtpException
            '   MsgBox(ex.ToString)
        End Try

    End Sub


#Region " ** LICENCIA DE USO ** "

    Public Function AlexisKey() As Boolean
        Try

            Dim readValue = My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\VB and VBA Program Settings\AresPOS\Datos PC", "PcId", Nothing)
            If readValue.ToString = "Ares" Then
                Return True
            Else
                Return False
            End If
        Catch ex As Exception

            Return False

        End Try

    End Function

    Public Sub CrearValue() 'crea un registro en el registro de win para compararlo desde la app access

        Try
            Dim KeyPath As String = "Software\VB and VBA Program Settings\AresPOS\Datos PC"
            Dim ValueName As String = "PcId"

            Registry.CurrentUser.CreateSubKey(KeyPath)

            Dim key As RegistryKey = Registry.CurrentUser.OpenSubKey(KeyPath, True) ' True indica que se abre para escritura
            key.SetValue(ValueName, "Ares", RegistryValueKind.String)
            MessageBox.Show("Key agregada")
        Catch ex As Exception
            MessageBox.Show(ex.ToString)
        End Try

    End Sub

#End Region


End Module

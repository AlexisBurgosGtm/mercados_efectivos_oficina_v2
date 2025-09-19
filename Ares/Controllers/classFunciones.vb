
Imports Newtonsoft.Json
Imports System.IO
Imports System.Threading.Tasks

Public Class classFunciones

    Public Function TextoSinAcentos(ByVal Texto As String) As String
        ' Esta función devuelve el texto sin acentos
        ' ***@olaz.net
        Dim lngTexto As Long
        Dim i As Long
        Dim strCaracter As String
        Dim strNormalizado As String

        lngTexto = Len(Texto)
        If lngTexto = 0 Then
            TextoSinAcentos = ""
            Exit Function
        End If
        For i = 1 To lngTexto
            strCaracter = Mid(Texto, i, 1)
            Select Case strCaracter
                Case "Á", "À", "Â", "Ä", "Ã"
                    strCaracter = "A"
                Case "á", "à", "â", "ä", "ã"
                    strCaracter = "a"
                Case "É", "È", "Ê", "Ë"
                    strCaracter = "E"
                Case "é", "è", "ê", "ë"
                    strCaracter = "e"
                Case "Í", "Ì", "Î", "Ï"
                    strCaracter = "I"
                Case "í", "ì", "î", "ï"
                    strCaracter = "i"
                Case "Ó", "Ò", "Ô", "Ö", "Õ"
                    strCaracter = "O"
                Case "ó", "ò", "ô", "ö", "õ"
                    strCaracter = "o"
                Case "Ú", "Ù", "Û", "Ü"
                    strCaracter = "U"
                Case "ú", "ù", "û", "ü"
                    strCaracter = "u"
                Case "Ý"
                    strCaracter = "Y"
                Case "ý", "ÿ"
                    strCaracter = "y"
            End Select
            TextoSinAcentos = TextoSinAcentos & strCaracter
        Next i

    End Function


    Public Function fcnCrearLog(ByVal texto As String) As Boolean
        Dim result As Boolean

        Try
            Dim ruta As String = Application.StartupPath + "\ErrorLog.txt"
            Dim escritor As StreamWriter
            escritor = File.AppendText(ruta)
            escritor.WriteLine(texto)
            escritor.Flush()
            escritor.Close()

        Catch ex As Exception

        End Try

        'Form1.Mensaje("Hay problemas con algunos productos, abre el archivo ErrorLog.txt para verificar la lista")
        Return result

    End Function

    Async Function MesageAsync(ByVal msn As String) As Threading.Tasks.Task(Of Boolean)
        Dim f As Boolean = Await Task(Of Boolean).Run(Function() Form1.Mensaje(msn))
    End Function

    Public Function ExportarJson(ByVal tbl As DataTable) As Boolean

        Dim result As Boolean

        Dim dataSet As DataSet = New DataSet("dataSet")
        dataSet.Tables.Add(tbl)

        Dim json As String = JsonConvert.SerializeObject(dataSet, Formatting.Indented)

        'QUITA LOS ESPACIOS DEL TBL
        'json = Strings.Mid(json, 22)
        'json = Strings.Left(json, Strings.Len(json) - 3)

        Dim fic As String = Application.StartupPath + "\EXPORTS\productos.json"

        Try

            Dim sw As New System.IO.StreamWriter(fic, True)
            sw.WriteLine(json)
            sw.Close()

            result = True

        Catch ex As Exception
            result = False
        End Try

        Return result

    End Function


End Class

Public Class ClassVpn

    Public Function getTblVpn() As DataTable

        Dim tbl As New DataTable
        With tbl.Columns
            .Add("SUCURSAL", GetType(String))
            .Add("TIPO", GetType(String))
            .Add("EMPNIT", GetType(String))
            .Add("SERVER", GetType(String))
            .Add("DB", GetType(String))
            .Add("USER", GetType(String))
            .Add("PASS", GetType(String))
        End With

        With tbl.Rows
            .Add(New Object() {"ME-ZACAPA", "CENTRAL", "ME-ZACAPA", "172.25.71.245\SQLEXPRESS", "ONNE", "iEx", "iEx"})
            .Add(New Object() {"ME-JUTIAPA", "SUCURSAL", "ME-JUTIAPA", "172.25.0.102\SQLEXPRESS", "ONNE", "iEx", "iEx"})
            .Add(New Object() {"ME-IZABAL", "SUCURSAL", "ME-IZABAL", "172.25.0.101\SQLEXPRESS", "ONNE", "iEx", "iEx"})
            .Add(New Object() {"ME-COBAN", "SUCURSAL", "ME-COBAN", "172.25.40.177\SQLEXPRESS", "ONNE", "iEx", "iEx"})
            .Add(New Object() {"ME-PETEN", "SUCURSAL", "ME-PETEN", "172.25.0.104\SQLEXPRESS", "ONNE", "iEx", "iEx"})
        End With


        Return tbl

    End Function

End Class





Partial Public Class VENTASDataSet
    Partial Public Class tblTicketDataTable
        Private Sub tblTicketDataTable_ColumnChanging(sender As Object, e As DataColumnChangeEventArgs) Handles Me.ColumnChanging
            If (e.Column.ColumnName = Me.CODDOCColumn.ColumnName) Then
                'Agregar código de usuario aquí
            End If

        End Sub

    End Class
End Class

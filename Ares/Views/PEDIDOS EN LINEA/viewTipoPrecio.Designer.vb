<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class viewTipoPrecio
    Inherits DevExpress.XtraEditors.XtraUserControl

    'UserControl overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.GroupControl1 = New DevExpress.XtraEditors.GroupControl()
        Me.gridTipoPrecio = New DevExpress.XtraGrid.GridControl()
        Me.GridViewTipoPrecio = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.SimpleButton1 = New DevExpress.XtraEditors.SimpleButton()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl1.SuspendLayout()
        CType(Me.gridTipoPrecio, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridViewTipoPrecio, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupControl1
        '
        Me.GroupControl1.Controls.Add(Me.gridTipoPrecio)
        Me.GroupControl1.Location = New System.Drawing.Point(12, 18)
        Me.GroupControl1.Name = "GroupControl1"
        Me.GroupControl1.Size = New System.Drawing.Size(923, 386)
        Me.GroupControl1.TabIndex = 0
        Me.GroupControl1.Text = "Tipo Precio en Pedidos Pendientes"
        '
        'gridTipoPrecio
        '
        Me.gridTipoPrecio.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gridTipoPrecio.Location = New System.Drawing.Point(2, 22)
        Me.gridTipoPrecio.MainView = Me.GridViewTipoPrecio
        Me.gridTipoPrecio.Name = "gridTipoPrecio"
        Me.gridTipoPrecio.Size = New System.Drawing.Size(919, 362)
        Me.gridTipoPrecio.TabIndex = 0
        Me.gridTipoPrecio.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridViewTipoPrecio})
        '
        'GridViewTipoPrecio
        '
        Me.GridViewTipoPrecio.GridControl = Me.gridTipoPrecio
        Me.GridViewTipoPrecio.Name = "GridViewTipoPrecio"
        '
        'SimpleButton1
        '
        Me.SimpleButton1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.SimpleButton1.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.SimpleButton1.ImageOptions.Image = Global.Ares.My.Resources.Resources.bt20
        Me.SimpleButton1.Location = New System.Drawing.Point(727, 410)
        Me.SimpleButton1.Name = "SimpleButton1"
        Me.SimpleButton1.Size = New System.Drawing.Size(206, 52)
        Me.SimpleButton1.TabIndex = 1
        Me.SimpleButton1.Text = "CERRAR"
        '
        'viewTipoPrecio
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.SimpleButton1)
        Me.Controls.Add(Me.GroupControl1)
        Me.Name = "viewTipoPrecio"
        Me.Size = New System.Drawing.Size(955, 471)
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        CType(Me.gridTipoPrecio, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridViewTipoPrecio, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents gridTipoPrecio As DevExpress.XtraGrid.GridControl
    Friend WithEvents GridViewTipoPrecio As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents SimpleButton1 As DevExpress.XtraEditors.SimpleButton
End Class

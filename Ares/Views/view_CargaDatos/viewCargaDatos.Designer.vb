<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class viewCargaDatos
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(viewCargaDatos))
        Me.GroupControl1 = New DevExpress.XtraEditors.GroupControl()
        Me.GridPrecios = New DevExpress.XtraGrid.GridControl()
        Me.GridViewPrecios = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.btnActualizarPrecios = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl1.SuspendLayout()
        CType(Me.GridPrecios, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridViewPrecios, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupControl1
        '
        Me.GroupControl1.Controls.Add(Me.GridPrecios)
        Me.GroupControl1.Location = New System.Drawing.Point(14, 114)
        Me.GroupControl1.Name = "GroupControl1"
        Me.GroupControl1.Size = New System.Drawing.Size(517, 429)
        Me.GroupControl1.TabIndex = 0
        Me.GroupControl1.Text = "Precios cargados actualmente"
        '
        'GridPrecios
        '
        Me.GridPrecios.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GridPrecios.Location = New System.Drawing.Point(2, 22)
        Me.GridPrecios.MainView = Me.GridViewPrecios
        Me.GridPrecios.Name = "GridPrecios"
        Me.GridPrecios.Size = New System.Drawing.Size(513, 405)
        Me.GridPrecios.TabIndex = 0
        Me.GridPrecios.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridViewPrecios})
        '
        'GridViewPrecios
        '
        Me.GridViewPrecios.GridControl = Me.GridPrecios
        Me.GridViewPrecios.Name = "GridViewPrecios"
        '
        'btnActualizarPrecios
        '
        Me.btnActualizarPrecios.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnActualizarPrecios.ImageOptions.Image = CType(resources.GetObject("btnActualizarPrecios.ImageOptions.Image"), System.Drawing.Image)
        Me.btnActualizarPrecios.Location = New System.Drawing.Point(343, 42)
        Me.btnActualizarPrecios.Name = "btnActualizarPrecios"
        Me.btnActualizarPrecios.Size = New System.Drawing.Size(188, 43)
        Me.btnActualizarPrecios.TabIndex = 2
        Me.btnActualizarPrecios.Text = "Actualizar Precios Cargados"
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Tahoma", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl1.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Appearance.Options.UseForeColor = True
        Me.LabelControl1.Location = New System.Drawing.Point(16, 15)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(181, 29)
        Me.LabelControl1.TabIndex = 3
        Me.LabelControl1.Text = "Carga de Datos"
        '
        'viewCargaDatos
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.LabelControl1)
        Me.Controls.Add(Me.btnActualizarPrecios)
        Me.Controls.Add(Me.GroupControl1)
        Me.Name = "viewCargaDatos"
        Me.Size = New System.Drawing.Size(1105, 556)
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        CType(Me.GridPrecios, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridViewPrecios, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents btnActualizarPrecios As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents GridPrecios As DevExpress.XtraGrid.GridControl
    Friend WithEvents GridViewPrecios As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
End Class

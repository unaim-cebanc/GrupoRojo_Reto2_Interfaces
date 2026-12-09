<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmDetalleCliente
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        PnlCabecera = New Panel()
        LblTitulo = New Label()
        LblSubtitulo = New Label()
        LblNombre = New Label()
        ' 
        ' PnlCabecera
        ' 
        PnlCabecera.BackColor = Color.FromArgb(CByte(255), CByte(67), CByte(67))
        PnlCabecera.Dock = DockStyle.Top
        PnlCabecera.Location = New Point(0, 0)
        PnlCabecera.Name = "PnlCabecera"
        PnlCabecera.Size = New Size(1264, 100)
        PnlCabecera.TabIndex = 2
        ' 
        ' LblTitulo
        ' 
        LblTitulo.BackColor = Color.FromArgb(CByte(255), CByte(67), CByte(67))
        LblTitulo.Font = New Font("Segoe UI", 18.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        LblTitulo.ForeColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        LblTitulo.Location = New Point(20, 20)
        LblTitulo.Name = "LblTitulo"
        LblTitulo.Size = New Size(600, 30)
        LblTitulo.TabIndex = 0
        LblTitulo.Text = "Cliente"
        ' 
        ' LblSubtitulo
        ' 
        LblSubtitulo.BackColor = Color.FromArgb(CByte(255), CByte(67), CByte(67))
        LblSubtitulo.ForeColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        LblSubtitulo.Location = New Point(23, 50)
        LblSubtitulo.Name = "LblSubtitulo"
        LblSubtitulo.Size = New Size(600, 30)
        LblSubtitulo.TabIndex = 1
        LblSubtitulo.Text = "Detalle"
        '
        ' LblNombre
        '
        LblNombre.Name = "LblNombre"
        LblNombre.Text = "Nombre:"
        LblNombre.Size = New Size(70, 30)
        LblNombre.Location = New Point(100, 200)
        LblNombre.TextAlign = ContentAlignment.MiddleCenter
        '
        ' FrmDetalleCliente
        '
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1264, 681)
        MinimumSize = New Size(1280, 720)
        StartPosition = FormStartPosition.CenterScreen
        Name = "FrmDetalleCliente"
        Text = "FrmDetalleCliente"
        Controls.Add(LblTitulo)
        Controls.Add(LblSubtitulo)
        Controls.Add(PnlCabecera)
        Controls.Add(LblNombre)
    End Sub
    Friend WithEvents PnlCabecera As Panel
    Friend WithEvents LblTitulo As Label
    Friend WithEvents LblSubtitulo As Label
    Friend WithEvents LblNombre As Label
End Class

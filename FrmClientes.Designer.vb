<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmClientes
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        PnlCabecera = New Panel()
        LblTitulo = New Label()
        LblSubtitulo = New Label()
        SuspendLayout()
        ' 
        ' PnlCabecera
        ' 
        PnlCabecera.Name = "PnlCabecera"
        PnlCabecera.Location = New Point(0, 0)
        PnlCabecera.Size = New Size(1264, 100)
        PnlCabecera.BackColor = Color.FromArgb(CByte(255), CByte(67), CByte(67))
        PnlCabecera.Dock = DockStyle.Top
        PnlCabecera.Margin = New Padding(3, 3, 3, 3)
        Controls.Add(LblTitulo)
        Controls.Add(LblSubtitulo)
        '
        ' LblTitulo
        '
        LblTitulo.Name = "LblTitulo"
        LblTitulo.Text = "Clientes"
        LblTitulo.Location = New Point(20, 20)
        LblTitulo.Size = New Size(600, 30)
        LblTitulo.Font = New Font("Segoe UI", 18.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        LblTitulo.ForeColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        LblTitulo.BackColor = Color.FromArgb(CByte(255), CByte(67), CByte(67))
        LblTitulo.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        '
        ' LblSubtitulo
        '
        LblSubtitulo.Name = "LblSubtitulo"
        LblSubtitulo.Text = "Listado de clientes"
        LblSubtitulo.Location = New Point(23, 50)
        LblSubtitulo.Size = New Size(600, 30)
        LblSubtitulo.ForeColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        LblSubtitulo.BackColor = Color.FromArgb(CByte(255), CByte(67), CByte(67))
        LblTitulo.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        ' 
        ' FrmClientes
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1264, 681)
        MinimumSize = New Size(1280, 720)
        StartPosition = FormStartPosition.CenterScreen
        Name = "FrmClientes"
        Text = "FrmClientes"
        Controls.Add(PnlCabecera)
        ResumeLayout(False)
    End Sub

    Friend WithEvents PnlCabecera As Panel
    Friend WithEvents LblTitulo As Label
    Friend WithEvents LblSubtitulo As Label

End Class

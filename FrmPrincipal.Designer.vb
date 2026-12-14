<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmPrincipal
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        PnlCabecera = New Panel()
        LblSubtitulo = New Label()
        LblTitulo = New Label()
        PnlContenido = New Panel()
        FlpModulos = New FlowLayoutPanel()
        PnlBotones = New Panel()
        LblEstado = New Label()
        BtnSalir = New Button()
        PnlCabecera.SuspendLayout()
        PnlContenido.SuspendLayout()
        PnlBotones.SuspendLayout()
        SuspendLayout()
        ' 
        ' PnlCabecera
        ' 
        PnlCabecera.BackColor = Color.FromArgb(CByte(255), CByte(67), CByte(67))
        PnlCabecera.Controls.Add(LblSubtitulo)
        PnlCabecera.Controls.Add(LblTitulo)
        PnlCabecera.Dock = DockStyle.Top
        PnlCabecera.Location = New Point(0, 0)
        PnlCabecera.Name = "PnlCabecera"
        PnlCabecera.Size = New Size(1000, 90)
        PnlCabecera.TabIndex = 2
        ' 
        ' LblSubtitulo
        ' 
        LblSubtitulo.AutoSize = True
        LblSubtitulo.BackColor = Color.Transparent
        LblSubtitulo.Font = New Font("Segoe UI", 10.0F)
        LblSubtitulo.ForeColor = Color.FromArgb(CByte(255), CByte(230), CByte(230))
        LblSubtitulo.Location = New Point(27, 52)
        LblSubtitulo.Name = "LblSubtitulo"
        LblSubtitulo.Size = New Size(110, 19)
        LblSubtitulo.TabIndex = 1
        LblSubtitulo.Text = "Panel principal"
        ' 
        ' LblTitulo
        ' 
        LblTitulo.AutoSize = True
        LblTitulo.BackColor = Color.Transparent
        LblTitulo.Font = New Font("Segoe UI Semibold", 20.0F, FontStyle.Bold)
        LblTitulo.ForeColor = Color.White
        LblTitulo.Location = New Point(24, 12)
        LblTitulo.Name = "LblTitulo"
        LblTitulo.Size = New Size(240, 37)
        LblTitulo.TabIndex = 0
        LblTitulo.Text = "Grupo Rojo · ERP"
        ' 
        ' PnlContenido
        ' 
        PnlContenido.Controls.Add(FlpModulos)
        PnlContenido.Dock = DockStyle.Fill
        PnlContenido.Location = New Point(0, 90)
        PnlContenido.Name = "PnlContenido"
        PnlContenido.Padding = New Padding(24, 24, 24, 8)
        PnlContenido.Size = New Size(1000, 438)
        PnlContenido.TabIndex = 0
        ' 
        ' FlpModulos
        ' 
        FlpModulos.AutoScroll = True
        FlpModulos.Dock = DockStyle.Fill
        FlpModulos.Location = New Point(24, 24)
        FlpModulos.Name = "FlpModulos"
        FlpModulos.Size = New Size(952, 406)
        FlpModulos.TabIndex = 0
        ' 
        ' PnlBotones
        ' 
        PnlBotones.Controls.Add(LblEstado)
        PnlBotones.Controls.Add(BtnSalir)
        PnlBotones.Dock = DockStyle.Bottom
        PnlBotones.Location = New Point(0, 528)
        PnlBotones.Name = "PnlBotones"
        PnlBotones.Padding = New Padding(24, 12, 24, 20)
        PnlBotones.Size = New Size(1000, 72)
        PnlBotones.TabIndex = 1
        ' 
        ' LblEstado
        ' 
        LblEstado.Dock = DockStyle.Fill
        LblEstado.Font = New Font("Segoe UI", 9.5F)
        LblEstado.ForeColor = Color.Gray
        LblEstado.Location = New Point(24, 12)
        LblEstado.Name = "LblEstado"
        LblEstado.Size = New Size(812, 40)
        LblEstado.TabIndex = 0
        LblEstado.Text = "● Conectando con la API..."
        LblEstado.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' BtnSalir
        ' 
        BtnSalir.Cursor = Cursors.Hand
        BtnSalir.Dock = DockStyle.Right
        BtnSalir.FlatAppearance.BorderColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        BtnSalir.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(245), CByte(245), CByte(245))
        BtnSalir.FlatStyle = FlatStyle.Flat
        BtnSalir.Font = New Font("Segoe UI", 9.5F)
        BtnSalir.Location = New Point(836, 12)
        BtnSalir.Name = "BtnSalir"
        BtnSalir.Size = New Size(140, 40)
        BtnSalir.TabIndex = 1
        BtnSalir.Text = "&Salir"
        BtnSalir.UseVisualStyleBackColor = True
        ' 
        ' FrmPrincipal
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1000, 600)
        Controls.Add(PnlContenido)
        Controls.Add(PnlCabecera)
        Controls.Add(PnlBotones)
        MinimumSize = New Size(900, 550)
        Name = "FrmPrincipal"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Grupo Rojo · ERP"
        PnlCabecera.ResumeLayout(False)
        PnlCabecera.PerformLayout()
        PnlContenido.ResumeLayout(False)
        PnlBotones.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents PnlCabecera As Panel
    Friend WithEvents LblTitulo As Label
    Friend WithEvents LblSubtitulo As Label
    Friend WithEvents PnlContenido As Panel
    Friend WithEvents FlpModulos As FlowLayoutPanel
    Friend WithEvents PnlBotones As Panel
    Friend WithEvents LblEstado As Label
    Friend WithEvents BtnSalir As Button

End Class
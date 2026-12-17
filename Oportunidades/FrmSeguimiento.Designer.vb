<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmSeguimiento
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

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        PnlCabecera = New Panel()
        LblSubtitulo = New Label()
        LblTitulo = New Label()
        PnlFiltros = New Panel()
        FlpFiltros = New FlowLayoutPanel()
        RdoLlamadas = New RadioButton()
        RdoReuniones = New RadioButton()
        RdoNotas = New RadioButton()
        PnlContenido = New Panel()
        TxtContenido = New TextBox()
        PnlBotones = New Panel()
        BtnRecargar = New Button()
        BtnSalir = New Button()
        PnlCabecera.SuspendLayout()
        PnlFiltros.SuspendLayout()
        FlpFiltros.SuspendLayout()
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
        PnlCabecera.Margin = New Padding(4)
        PnlCabecera.Name = "PnlCabecera"
        PnlCabecera.Size = New Size(1580, 112)
        PnlCabecera.TabIndex = 3
        ' 
        ' LblSubtitulo
        ' 
        LblSubtitulo.AutoSize = True
        LblSubtitulo.BackColor = Color.Transparent
        LblSubtitulo.Font = New Font("Segoe UI", 10.0F)
        LblSubtitulo.ForeColor = Color.FromArgb(CByte(255), CByte(230), CByte(230))
        LblSubtitulo.Location = New Point(34, 65)
        LblSubtitulo.Margin = New Padding(4, 0, 4, 0)
        LblSubtitulo.Name = "LblSubtitulo"
        LblSubtitulo.TabIndex = 1
        LblSubtitulo.Text = "Llamadas, reuniones y notas"
        ' 
        ' LblTitulo
        ' 
        LblTitulo.AutoSize = True
        LblTitulo.BackColor = Color.Transparent
        LblTitulo.Font = New Font("Segoe UI Semibold", 20.0F, FontStyle.Bold)
        LblTitulo.ForeColor = Color.White
        LblTitulo.Location = New Point(30, 15)
        LblTitulo.Margin = New Padding(4, 0, 4, 0)
        LblTitulo.Name = "LblTitulo"
        LblTitulo.TabIndex = 0
        LblTitulo.Text = "Seguimiento"
        ' 
        ' PnlFiltros
        ' 
        PnlFiltros.Controls.Add(FlpFiltros)
        PnlFiltros.Dock = DockStyle.Top
        PnlFiltros.Location = New Point(0, 112)
        PnlFiltros.Name = "PnlFiltros"
        PnlFiltros.Padding = New Padding(30, 20, 30, 0)
        PnlFiltros.Size = New Size(1580, 70)
        PnlFiltros.TabIndex = 0
        ' 
        ' FlpFiltros
        ' 
        FlpFiltros.BackColor = Color.FromArgb(CByte(245), CByte(245), CByte(245))
        FlpFiltros.Controls.Add(RdoLlamadas)
        FlpFiltros.Controls.Add(RdoReuniones)
        FlpFiltros.Controls.Add(RdoNotas)
        FlpFiltros.Dock = DockStyle.Fill
        FlpFiltros.Location = New Point(30, 20)
        FlpFiltros.Name = "FlpFiltros"
        FlpFiltros.Padding = New Padding(5)
        FlpFiltros.Size = New Size(1520, 50)
        FlpFiltros.TabIndex = 0
        FlpFiltros.WrapContents = False
        ' 
        ' RdoLlamadas
        ' 
        RdoLlamadas.Appearance = Appearance.Button
        RdoLlamadas.Checked = True
        RdoLlamadas.Cursor = Cursors.Hand
        RdoLlamadas.FlatAppearance.BorderSize = 0
        RdoLlamadas.FlatAppearance.CheckedBackColor = Color.FromArgb(CByte(255), CByte(226), CByte(226))
        RdoLlamadas.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(235), CByte(235), CByte(235))
        RdoLlamadas.FlatStyle = FlatStyle.Flat
        RdoLlamadas.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        RdoLlamadas.Margin = New Padding(0, 0, 5, 0)
        RdoLlamadas.Name = "RdoLlamadas"
        RdoLlamadas.Size = New Size(150, 40)
        RdoLlamadas.TabIndex = 0
        RdoLlamadas.TabStop = True
        RdoLlamadas.Text = "&Llamadas"
        RdoLlamadas.TextAlign = ContentAlignment.MiddleCenter
        RdoLlamadas.UseVisualStyleBackColor = False
        ' 
        ' RdoReuniones
        ' 
        RdoReuniones.Appearance = Appearance.Button
        RdoReuniones.Cursor = Cursors.Hand
        RdoReuniones.FlatAppearance.BorderSize = 0
        RdoReuniones.FlatAppearance.CheckedBackColor = Color.FromArgb(CByte(255), CByte(226), CByte(226))
        RdoReuniones.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(235), CByte(235), CByte(235))
        RdoReuniones.FlatStyle = FlatStyle.Flat
        RdoReuniones.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        RdoReuniones.Margin = New Padding(0, 0, 5, 0)
        RdoReuniones.Name = "RdoReuniones"
        RdoReuniones.Size = New Size(150, 40)
        RdoReuniones.TabIndex = 1
        RdoReuniones.Text = "Re&uniones"
        RdoReuniones.TextAlign = ContentAlignment.MiddleCenter
        RdoReuniones.UseVisualStyleBackColor = False
        ' 
        ' RdoNotas
        ' 
        RdoNotas.Appearance = Appearance.Button
        RdoNotas.Cursor = Cursors.Hand
        RdoNotas.FlatAppearance.BorderSize = 0
        RdoNotas.FlatAppearance.CheckedBackColor = Color.FromArgb(CByte(255), CByte(226), CByte(226))
        RdoNotas.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(235), CByte(235), CByte(235))
        RdoNotas.FlatStyle = FlatStyle.Flat
        RdoNotas.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        RdoNotas.Margin = New Padding(0, 0, 5, 0)
        RdoNotas.Name = "RdoNotas"
        RdoNotas.Size = New Size(150, 40)
        RdoNotas.TabIndex = 2
        RdoNotas.Text = "&Notas"
        RdoNotas.TextAlign = ContentAlignment.MiddleCenter
        RdoNotas.UseVisualStyleBackColor = False
        ' 
        ' PnlContenido
        ' 
        PnlContenido.Controls.Add(TxtContenido)
        PnlContenido.Dock = DockStyle.Fill
        PnlContenido.Location = New Point(0, 182)
        PnlContenido.Margin = New Padding(4)
        PnlContenido.Name = "PnlContenido"
        PnlContenido.Padding = New Padding(30, 15, 30, 10)
        PnlContenido.Size = New Size(1580, 579)
        PnlContenido.TabIndex = 1
        ' 
        ' TxtContenido
        ' 
        TxtContenido.AccessibleName = "Contenido del seguimiento"
        TxtContenido.BackColor = Color.White
        TxtContenido.BorderStyle = BorderStyle.FixedSingle
        TxtContenido.Dock = DockStyle.Fill
        TxtContenido.Font = New Font("Segoe UI", 10.0F)
        TxtContenido.ForeColor = Color.FromArgb(CByte(40), CByte(40), CByte(40))
        TxtContenido.Location = New Point(30, 15)
        TxtContenido.Multiline = True
        TxtContenido.Name = "TxtContenido"
        TxtContenido.ReadOnly = True
        TxtContenido.ScrollBars = ScrollBars.Vertical
        TxtContenido.Size = New Size(1520, 554)
        TxtContenido.TabIndex = 0
        ' 
        ' PnlBotones
        ' 
        PnlBotones.Controls.Add(BtnRecargar)
        PnlBotones.Controls.Add(BtnSalir)
        PnlBotones.Dock = DockStyle.Bottom
        PnlBotones.Location = New Point(0, 761)
        PnlBotones.Margin = New Padding(4)
        PnlBotones.Name = "PnlBotones"
        PnlBotones.Padding = New Padding(30, 15, 30, 25)
        PnlBotones.Size = New Size(1580, 90)
        PnlBotones.TabIndex = 2
        ' 
        ' BtnRecargar
        ' 
        BtnRecargar.Cursor = Cursors.Hand
        BtnRecargar.Dock = DockStyle.Left
        BtnRecargar.FlatAppearance.BorderColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        BtnRecargar.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(245), CByte(245), CByte(245))
        BtnRecargar.FlatStyle = FlatStyle.Flat
        BtnRecargar.Font = New Font("Segoe UI", 9.5F)
        BtnRecargar.Location = New Point(30, 15)
        BtnRecargar.Name = "BtnRecargar"
        BtnRecargar.Size = New Size(175, 50)
        BtnRecargar.TabIndex = 0
        BtnRecargar.Text = "&Recargar"
        BtnRecargar.UseVisualStyleBackColor = True
        ' 
        ' BtnSalir
        ' 
        BtnSalir.Cursor = Cursors.Hand
        BtnSalir.Dock = DockStyle.Right
        BtnSalir.FlatAppearance.BorderColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        BtnSalir.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(245), CByte(245), CByte(245))
        BtnSalir.FlatStyle = FlatStyle.Flat
        BtnSalir.Font = New Font("Segoe UI", 9.5F)
        BtnSalir.Location = New Point(1375, 15)
        BtnSalir.Name = "BtnSalir"
        BtnSalir.Size = New Size(175, 50)
        BtnSalir.TabIndex = 1
        BtnSalir.Text = "&Salir"
        BtnSalir.UseVisualStyleBackColor = True
        ' 
        ' FrmSeguimiento
        ' 
        AutoScaleDimensions = New SizeF(120.0F, 120.0F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.White
        ClientSize = New Size(1580, 851)
        Controls.Add(PnlContenido)
        Controls.Add(PnlBotones)
        Controls.Add(PnlFiltros)
        Controls.Add(PnlCabecera)
        Font = New Font("Segoe UI", 9.0F)
        Margin = New Padding(4)
        MinimumSize = New Size(1246, 738)
        Name = "FrmSeguimiento"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Seguimiento"
        PnlCabecera.ResumeLayout(False)
        PnlFiltros.ResumeLayout(False)
        FlpFiltros.ResumeLayout(False)
        PnlContenido.ResumeLayout(False)
        PnlBotones.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents PnlCabecera As Panel
    Friend WithEvents LblTitulo As Label
    Friend WithEvents LblSubtitulo As Label
    Friend WithEvents PnlFiltros As Panel
    Friend WithEvents FlpFiltros As FlowLayoutPanel
    Friend WithEvents RdoLlamadas As RadioButton
    Friend WithEvents RdoReuniones As RadioButton
    Friend WithEvents RdoNotas As RadioButton
    Friend WithEvents PnlContenido As Panel
    Friend WithEvents TxtContenido As TextBox
    Friend WithEvents PnlBotones As Panel
    Friend WithEvents BtnRecargar As Button
    Friend WithEvents BtnSalir As Button

End Class
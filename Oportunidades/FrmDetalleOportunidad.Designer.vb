<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmDetalleOportunidad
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
        GbContenido = New GroupBox()
        TlpDatos = New TableLayoutPanel()
        LblAsunto = New Label()
        TxtAsunto = New TextBox()
        LblCliente = New Label()
        TxtCliente = New TextBox()
        LblResponsable = New Label()
        TxtResponsable = New TextBox()
        LblEtapa = New Label()
        TxtEtapa = New TextBox()
        LblImporte = New Label()
        TxtImporte = New TextBox()
        LblFechaIngreso = New Label()
        TxtFechaIngreso = New TextBox()
        LblFechaCierre = New Label()
        TxtFechaCierre = New TextBox()
        LblMotivoPerdida = New Label()
        TxtMotivoPerdida = New TextBox()
        PnlBotones = New Panel()
        BtnVolver = New Button()
        PnlCabecera.SuspendLayout()
        PnlContenido.SuspendLayout()
        GbContenido.SuspendLayout()
        TlpDatos.SuspendLayout()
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
        PnlCabecera.Margin = New Padding(3, 4, 3, 4)
        PnlCabecera.Name = "PnlCabecera"
        PnlCabecera.Size = New Size(1143, 120)
        PnlCabecera.TabIndex = 2
        ' 
        ' LblSubtitulo
        ' 
        LblSubtitulo.AutoSize = True
        LblSubtitulo.BackColor = Color.Transparent
        LblSubtitulo.Font = New Font("Segoe UI", 10.0F)
        LblSubtitulo.ForeColor = Color.FromArgb(CByte(255), CByte(230), CByte(230))
        LblSubtitulo.Location = New Point(31, 69)
        LblSubtitulo.Name = "LblSubtitulo"
        LblSubtitulo.Size = New Size(170, 23)
        LblSubtitulo.TabIndex = 1
        LblSubtitulo.Text = "Detalles oportunidad"
        ' 
        ' LblTitulo
        ' 
        LblTitulo.AutoSize = True
        LblTitulo.BackColor = Color.Transparent
        LblTitulo.Font = New Font("Segoe UI Semibold", 20.0F, FontStyle.Bold)
        LblTitulo.ForeColor = Color.White
        LblTitulo.Location = New Point(27, 16)
        LblTitulo.Name = "LblTitulo"
        LblTitulo.Size = New Size(219, 46)
        LblTitulo.TabIndex = 0
        LblTitulo.Text = "Oportunidad"
        ' 
        ' PnlContenido
        ' 
        PnlContenido.Controls.Add(GbContenido)
        PnlContenido.Dock = DockStyle.Fill
        PnlContenido.Location = New Point(0, 120)
        PnlContenido.Margin = New Padding(3, 4, 3, 4)
        PnlContenido.Name = "PnlContenido"
        PnlContenido.Padding = New Padding(27, 32, 27, 11)
        PnlContenido.Size = New Size(1143, 584)
        PnlContenido.TabIndex = 0
        ' 
        ' GbContenido
        ' 
        GbContenido.Controls.Add(TlpDatos)
        GbContenido.Dock = DockStyle.Fill
        GbContenido.Font = New Font("Segoe UI", 12.0F, FontStyle.Bold)
        GbContenido.Location = New Point(27, 32)
        GbContenido.Margin = New Padding(3, 4, 3, 4)
        GbContenido.Name = "GbContenido"
        GbContenido.Padding = New Padding(23, 27, 23, 13)
        GbContenido.Size = New Size(1089, 541)
        GbContenido.TabIndex = 0
        GbContenido.TabStop = False
        GbContenido.Text = "Información General"
        ' 
        ' TlpDatos
        ' 
        TlpDatos.ColumnCount = 3
        TlpDatos.ColumnStyles.Add(New ColumnStyle())
        TlpDatos.ColumnStyles.Add(New ColumnStyle())
        TlpDatos.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        TlpDatos.Controls.Add(LblAsunto, 0, 0)
        TlpDatos.Controls.Add(TxtAsunto, 1, 0)
        TlpDatos.Controls.Add(LblCliente, 0, 1)
        TlpDatos.Controls.Add(TxtCliente, 1, 1)
        TlpDatos.Controls.Add(LblResponsable, 0, 2)
        TlpDatos.Controls.Add(TxtResponsable, 1, 2)
        TlpDatos.Controls.Add(LblEtapa, 0, 3)
        TlpDatos.Controls.Add(TxtEtapa, 1, 3)
        TlpDatos.Controls.Add(LblImporte, 0, 4)
        TlpDatos.Controls.Add(TxtImporte, 1, 4)
        TlpDatos.Controls.Add(LblFechaIngreso, 0, 5)
        TlpDatos.Controls.Add(TxtFechaIngreso, 1, 5)
        TlpDatos.Controls.Add(LblFechaCierre, 0, 6)
        TlpDatos.Controls.Add(TxtFechaCierre, 1, 6)
        TlpDatos.Controls.Add(LblMotivoPerdida, 0, 7)
        TlpDatos.Controls.Add(TxtMotivoPerdida, 1, 7)
        TlpDatos.Dock = DockStyle.Fill
        TlpDatos.Location = New Point(23, 54)
        TlpDatos.Margin = New Padding(3, 4, 3, 4)
        TlpDatos.Name = "TlpDatos"
        TlpDatos.Padding = New Padding(18, 16, 18, 16)
        TlpDatos.RowCount = 9
        TlpDatos.RowStyles.Add(New RowStyle())
        TlpDatos.RowStyles.Add(New RowStyle())
        TlpDatos.RowStyles.Add(New RowStyle())
        TlpDatos.RowStyles.Add(New RowStyle())
        TlpDatos.RowStyles.Add(New RowStyle())
        TlpDatos.RowStyles.Add(New RowStyle())
        TlpDatos.RowStyles.Add(New RowStyle())
        TlpDatos.RowStyles.Add(New RowStyle())
        TlpDatos.RowStyles.Add(New RowStyle(SizeType.Absolute, 20.0F))
        TlpDatos.Size = New Size(1043, 474)
        TlpDatos.TabIndex = 0
        ' 
        ' LblAsunto
        ' 
        LblAsunto.Anchor = AnchorStyles.Left
        LblAsunto.AutoSize = True
        LblAsunto.Font = New Font("Segoe UI", 10.0F)
        LblAsunto.Location = New Point(18, 27)
        LblAsunto.Margin = New Padding(0, 0, 14, 0)
        LblAsunto.Name = "LblAsunto"
        LblAsunto.Size = New Size(68, 23)
        LblAsunto.TabIndex = 0
        LblAsunto.Text = "Asunto:"
        ' 
        ' TxtAsunto
        ' 
        TxtAsunto.BackColor = Color.White
        TlpDatos.SetColumnSpan(TxtAsunto, 2)
        TxtAsunto.Dock = DockStyle.Fill
        TxtAsunto.Font = New Font("Segoe UI", 10.0F)
        TxtAsunto.ForeColor = Color.Black
        TxtAsunto.Location = New Point(186, 24)
        TxtAsunto.Margin = New Padding(0, 8, 18, 8)
        TxtAsunto.Name = "TxtAsunto"
        TxtAsunto.ReadOnly = True
        TxtAsunto.Size = New Size(821, 30)
        TxtAsunto.TabIndex = 1
        ' 
        ' LblCliente
        ' 
        LblCliente.Anchor = AnchorStyles.Left
        LblCliente.AutoSize = True
        LblCliente.Font = New Font("Segoe UI", 10.0F)
        LblCliente.Location = New Point(18, 73)
        LblCliente.Margin = New Padding(0, 0, 14, 0)
        LblCliente.Name = "LblCliente"
        LblCliente.Size = New Size(67, 23)
        LblCliente.TabIndex = 2
        LblCliente.Text = "Cliente:"
        ' 
        ' TxtCliente
        ' 
        TxtCliente.BackColor = Color.White
        TlpDatos.SetColumnSpan(TxtCliente, 2)
        TxtCliente.Dock = DockStyle.Fill
        TxtCliente.Font = New Font("Segoe UI", 10.0F)
        TxtCliente.ForeColor = Color.Black
        TxtCliente.Location = New Point(186, 70)
        TxtCliente.Margin = New Padding(0, 8, 18, 8)
        TxtCliente.Name = "TxtCliente"
        TxtCliente.ReadOnly = True
        TxtCliente.Size = New Size(821, 30)
        TxtCliente.TabIndex = 3
        ' 
        ' LblResponsable
        ' 
        LblResponsable.Anchor = AnchorStyles.Left
        LblResponsable.AutoSize = True
        LblResponsable.Font = New Font("Segoe UI", 10.0F)
        LblResponsable.Location = New Point(18, 119)
        LblResponsable.Margin = New Padding(0, 0, 14, 0)
        LblResponsable.Name = "LblResponsable"
        LblResponsable.Size = New Size(109, 23)
        LblResponsable.TabIndex = 4
        LblResponsable.Text = "Responsable:"
        ' 
        ' TxtResponsable
        ' 
        TxtResponsable.BackColor = Color.White
        TlpDatos.SetColumnSpan(TxtResponsable, 2)
        TxtResponsable.Dock = DockStyle.Fill
        TxtResponsable.Font = New Font("Segoe UI", 10.0F)
        TxtResponsable.ForeColor = Color.Black
        TxtResponsable.Location = New Point(186, 116)
        TxtResponsable.Margin = New Padding(0, 8, 18, 8)
        TxtResponsable.Name = "TxtResponsable"
        TxtResponsable.ReadOnly = True
        TxtResponsable.Size = New Size(821, 30)
        TxtResponsable.TabIndex = 5
        ' 
        ' LblEtapa
        ' 
        LblEtapa.Anchor = AnchorStyles.Left
        LblEtapa.AutoSize = True
        LblEtapa.Font = New Font("Segoe UI", 10.0F)
        LblEtapa.Location = New Point(18, 165)
        LblEtapa.Margin = New Padding(0, 0, 14, 0)
        LblEtapa.Name = "LblEtapa"
        LblEtapa.Size = New Size(57, 23)
        LblEtapa.TabIndex = 6
        LblEtapa.Text = "Etapa:"
        ' 
        ' TxtEtapa
        ' 
        TxtEtapa.BackColor = Color.White
        TlpDatos.SetColumnSpan(TxtEtapa, 2)
        TxtEtapa.Dock = DockStyle.Fill
        TxtEtapa.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        TxtEtapa.ForeColor = Color.Black
        TxtEtapa.Location = New Point(186, 162)
        TxtEtapa.Margin = New Padding(0, 8, 18, 8)
        TxtEtapa.Name = "TxtEtapa"
        TxtEtapa.ReadOnly = True
        TxtEtapa.Size = New Size(821, 30)
        TxtEtapa.TabIndex = 7
        ' 
        ' LblImporte
        ' 
        LblImporte.Anchor = AnchorStyles.Left
        LblImporte.AutoSize = True
        LblImporte.Font = New Font("Segoe UI", 10.0F)
        LblImporte.Margin = New Padding(0, 0, 14, 0)
        LblImporte.Name = "LblImporte"
        LblImporte.TabIndex = 8
        LblImporte.Text = "Ingreso previsto:"
        ' 
        ' TxtImporte
        ' 
        TxtImporte.BackColor = Color.White
        TlpDatos.SetColumnSpan(TxtImporte, 2)
        TxtImporte.Dock = DockStyle.Fill
        TxtImporte.Font = New Font("Segoe UI", 10.0F)
        TxtImporte.ForeColor = Color.Black
        TxtImporte.Margin = New Padding(0, 8, 18, 8)
        TxtImporte.Name = "TxtImporte"
        TxtImporte.ReadOnly = True
        TxtImporte.Size = New Size(821, 30)
        TxtImporte.TabIndex = 9
        ' 
        ' LblFechaIngreso
        ' 
        LblFechaIngreso.Anchor = AnchorStyles.Left
        LblFechaIngreso.AutoSize = True
        LblFechaIngreso.Font = New Font("Segoe UI", 10.0F)
        LblFechaIngreso.Location = New Point(18, 211)
        LblFechaIngreso.Margin = New Padding(0, 0, 14, 0)
        LblFechaIngreso.Name = "LblFechaIngreso"
        LblFechaIngreso.Size = New Size(146, 23)
        LblFechaIngreso.TabIndex = 10
        LblFechaIngreso.Text = "Fecha de ingreso:"
        ' 
        ' TxtFechaIngreso
        ' 
        TxtFechaIngreso.BackColor = Color.White
        TlpDatos.SetColumnSpan(TxtFechaIngreso, 2)
        TxtFechaIngreso.Dock = DockStyle.Fill
        TxtFechaIngreso.Font = New Font("Segoe UI", 10.0F)
        TxtFechaIngreso.ForeColor = Color.Black
        TxtFechaIngreso.Location = New Point(186, 208)
        TxtFechaIngreso.Margin = New Padding(0, 8, 18, 8)
        TxtFechaIngreso.Name = "TxtFechaIngreso"
        TxtFechaIngreso.ReadOnly = True
        TxtFechaIngreso.Size = New Size(821, 30)
        TxtFechaIngreso.TabIndex = 11
        ' 
        ' LblFechaCierre
        ' 
        LblFechaCierre.Anchor = AnchorStyles.Left
        LblFechaCierre.AutoSize = True
        LblFechaCierre.Font = New Font("Segoe UI", 10.0F)
        LblFechaCierre.Location = New Point(18, 257)
        LblFechaCierre.Margin = New Padding(0, 0, 14, 0)
        LblFechaCierre.Name = "LblFechaCierre"
        LblFechaCierre.Size = New Size(134, 23)
        LblFechaCierre.TabIndex = 12
        LblFechaCierre.Text = "Cierre estimado:"
        ' 
        ' TxtFechaCierre
        ' 
        TxtFechaCierre.BackColor = Color.White
        TlpDatos.SetColumnSpan(TxtFechaCierre, 2)
        TxtFechaCierre.Dock = DockStyle.Fill
        TxtFechaCierre.Font = New Font("Segoe UI", 10.0F)
        TxtFechaCierre.ForeColor = Color.Black
        TxtFechaCierre.Location = New Point(186, 254)
        TxtFechaCierre.Margin = New Padding(0, 8, 18, 8)
        TxtFechaCierre.Name = "TxtFechaCierre"
        TxtFechaCierre.ReadOnly = True
        TxtFechaCierre.Size = New Size(821, 30)
        TxtFechaCierre.TabIndex = 13
        ' 
        ' LblMotivoPerdida
        ' 
        LblMotivoPerdida.Anchor = AnchorStyles.Left
        LblMotivoPerdida.AutoSize = True
        LblMotivoPerdida.Font = New Font("Segoe UI", 10.0F)
        LblMotivoPerdida.Location = New Point(18, 303)
        LblMotivoPerdida.Margin = New Padding(0, 0, 14, 0)
        LblMotivoPerdida.Name = "LblMotivoPerdida"
        LblMotivoPerdida.Size = New Size(154, 23)
        LblMotivoPerdida.TabIndex = 14
        LblMotivoPerdida.Text = "Motivo de pérdida:"
        ' 
        ' TxtMotivoPerdida
        ' 
        TxtMotivoPerdida.BackColor = Color.White
        TlpDatos.SetColumnSpan(TxtMotivoPerdida, 2)
        TxtMotivoPerdida.Dock = DockStyle.Fill
        TxtMotivoPerdida.Font = New Font("Segoe UI", 10.0F)
        TxtMotivoPerdida.ForeColor = Color.Firebrick
        TxtMotivoPerdida.Location = New Point(186, 300)
        TxtMotivoPerdida.Margin = New Padding(0, 8, 18, 8)
        TxtMotivoPerdida.Name = "TxtMotivoPerdida"
        TxtMotivoPerdida.ReadOnly = True
        TxtMotivoPerdida.Size = New Size(821, 30)
        TxtMotivoPerdida.TabIndex = 15
        ' 
        ' PnlBotones
        ' 
        PnlBotones.Controls.Add(BtnVolver)
        PnlBotones.Dock = DockStyle.Bottom
        PnlBotones.Location = New Point(0, 704)
        PnlBotones.Margin = New Padding(3, 4, 3, 4)
        PnlBotones.Name = "PnlBotones"
        PnlBotones.Padding = New Padding(27, 16, 27, 27)
        PnlBotones.Size = New Size(1143, 96)
        PnlBotones.TabIndex = 1
        ' 
        ' BtnVolver
        ' 
        BtnVolver.Cursor = Cursors.Hand
        BtnVolver.Dock = DockStyle.Right
        BtnVolver.FlatAppearance.BorderColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        BtnVolver.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(245), CByte(245), CByte(245))
        BtnVolver.FlatStyle = FlatStyle.Flat
        BtnVolver.Font = New Font("Segoe UI", 9.5F)
        BtnVolver.Location = New Point(956, 16)
        BtnVolver.Margin = New Padding(3, 4, 3, 4)
        BtnVolver.Name = "BtnVolver"
        BtnVolver.Size = New Size(160, 53)
        BtnVolver.TabIndex = 1
        BtnVolver.Text = "&Volver"
        BtnVolver.UseVisualStyleBackColor = True
        ' 
        ' FrmDetalleOportunidad
        ' 
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1143, 800)
        Controls.Add(PnlContenido)
        Controls.Add(PnlCabecera)
        Controls.Add(PnlBotones)
        Margin = New Padding(3, 4, 3, 4)
        MinimumSize = New Size(1026, 718)
        Name = "FrmDetalleOportunidad"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Detalle oportunidad"
        PnlCabecera.ResumeLayout(False)
        PnlCabecera.PerformLayout()
        PnlContenido.ResumeLayout(False)
        GbContenido.ResumeLayout(False)
        TlpDatos.ResumeLayout(False)
        TlpDatos.PerformLayout()
        PnlBotones.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents PnlCabecera As Panel
    Friend WithEvents LblTitulo As Label
    Friend WithEvents LblSubtitulo As Label
    Friend WithEvents PnlContenido As Panel
    Friend WithEvents GbContenido As GroupBox
    Friend WithEvents TlpDatos As TableLayoutPanel
    Friend WithEvents LblAsunto As Label
    Friend WithEvents TxtAsunto As TextBox
    Friend WithEvents LblCliente As Label
    Friend WithEvents TxtCliente As TextBox
    Friend WithEvents LblResponsable As Label
    Friend WithEvents TxtResponsable As TextBox
    Friend WithEvents LblEtapa As Label
    Friend WithEvents TxtEtapa As TextBox
    Friend WithEvents LblImporte As Label
    Friend WithEvents TxtImporte As TextBox
    Friend WithEvents LblFechaIngreso As Label
    Friend WithEvents TxtFechaIngreso As TextBox
    Friend WithEvents LblFechaCierre As Label
    Friend WithEvents TxtFechaCierre As TextBox
    Friend WithEvents LblMotivoPerdida As Label
    Friend WithEvents TxtMotivoPerdida As TextBox
    Friend WithEvents PnlBotones As Panel
    Friend WithEvents BtnVolver As Button

End Class
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmAñadirOportunidad
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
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

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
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
        CmbCliente = New ComboBox()
        LblResponsable = New Label()
        NudResponsable = New NumericUpDown()
        LblEtapa = New Label()
        CmbEtapa = New ComboBox()
        LblImporte = New Label()
        TxtImporte = New TextBox()
        LblIngreso = New Label()
        DtpIngreso = New DateTimePicker()
        LblCierre = New Label()
        DtpCierre = New DateTimePicker()
        LblMotivo = New Label()
        TxtMotivo = New TextBox()
        PnlBotones = New Panel()
        BtnGuardar = New Button()
        BtnVolver = New Button()
        PnlCabecera.SuspendLayout()
        PnlContenido.SuspendLayout()
        GbContenido.SuspendLayout()
        TlpDatos.SuspendLayout()
        CType(NudResponsable, ComponentModel.ISupportInitialize).BeginInit()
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
        PnlCabecera.Size = New Size(900, 120)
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
        LblSubtitulo.Size = New Size(269, 23)
        LblSubtitulo.TabIndex = 1
        LblSubtitulo.Text = "Alta de una oportunidad de venta"
        ' 
        ' LblTitulo
        ' 
        LblTitulo.AutoSize = True
        LblTitulo.BackColor = Color.Transparent
        LblTitulo.Font = New Font("Segoe UI Semibold", 20.0F, FontStyle.Bold)
        LblTitulo.ForeColor = Color.White
        LblTitulo.Location = New Point(27, 16)
        LblTitulo.Name = "LblTitulo"
        LblTitulo.Size = New Size(320, 46)
        LblTitulo.TabIndex = 0
        LblTitulo.Text = "Nueva oportunidad"
        ' 
        ' PnlContenido
        ' 
        PnlContenido.Controls.Add(GbContenido)
        PnlContenido.Dock = DockStyle.Fill
        PnlContenido.Location = New Point(0, 120)
        PnlContenido.Margin = New Padding(3, 4, 3, 4)
        PnlContenido.Name = "PnlContenido"
        PnlContenido.Padding = New Padding(27, 32, 27, 11)
        PnlContenido.Size = New Size(900, 504)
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
        GbContenido.Size = New Size(846, 461)
        GbContenido.TabIndex = 0
        GbContenido.TabStop = False
        GbContenido.Text = "Datos de la oportunidad"
        ' 
        ' TlpDatos
        ' 
        TlpDatos.ColumnCount = 2
        TlpDatos.ColumnStyles.Add(New ColumnStyle())
        TlpDatos.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        TlpDatos.Controls.Add(LblAsunto, 0, 0)
        TlpDatos.Controls.Add(TxtAsunto, 1, 0)
        TlpDatos.Controls.Add(LblCliente, 0, 1)
        TlpDatos.Controls.Add(CmbCliente, 1, 1)
        TlpDatos.Controls.Add(LblResponsable, 0, 2)
        TlpDatos.Controls.Add(NudResponsable, 1, 2)
        TlpDatos.Controls.Add(LblEtapa, 0, 3)
        TlpDatos.Controls.Add(CmbEtapa, 1, 3)
        TlpDatos.Controls.Add(LblImporte, 0, 4)
        TlpDatos.Controls.Add(TxtImporte, 1, 4)
        TlpDatos.Controls.Add(LblIngreso, 0, 5)
        TlpDatos.Controls.Add(DtpIngreso, 1, 5)
        TlpDatos.Controls.Add(LblCierre, 0, 6)
        TlpDatos.Controls.Add(DtpCierre, 1, 6)
        TlpDatos.Controls.Add(LblMotivo, 0, 7)
        TlpDatos.Controls.Add(TxtMotivo, 1, 7)
        TlpDatos.Dock = DockStyle.Fill
        TlpDatos.Location = New Point(23, 54)
        TlpDatos.Margin = New Padding(3, 4, 3, 4)
        TlpDatos.Name = "TlpDatos"
        TlpDatos.Padding = New Padding(18, 16, 18, 16)
        TlpDatos.RowCount = 8
        TlpDatos.RowStyles.Add(New RowStyle())
        TlpDatos.RowStyles.Add(New RowStyle())
        TlpDatos.RowStyles.Add(New RowStyle())
        TlpDatos.RowStyles.Add(New RowStyle())
        TlpDatos.RowStyles.Add(New RowStyle())
        TlpDatos.RowStyles.Add(New RowStyle())
        TlpDatos.RowStyles.Add(New RowStyle())
        TlpDatos.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        TlpDatos.Size = New Size(800, 394)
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
        TxtAsunto.Dock = DockStyle.Fill
        TxtAsunto.Font = New Font("Segoe UI", 10.0F)
        TxtAsunto.Location = New Point(186, 24)
        TxtAsunto.Margin = New Padding(0, 8, 18, 8)
        TxtAsunto.MaxLength = 150
        TxtAsunto.Name = "TxtAsunto"
        TxtAsunto.Size = New Size(578, 30)
        TxtAsunto.TabIndex = 1
        ' 
        ' LblCliente
        ' 
        LblCliente.Anchor = AnchorStyles.Left
        LblCliente.AutoSize = True
        LblCliente.Font = New Font("Segoe UI", 10.0F)
        LblCliente.Location = New Point(18, 72)
        LblCliente.Margin = New Padding(0, 0, 14, 0)
        LblCliente.Name = "LblCliente"
        LblCliente.Size = New Size(67, 23)
        LblCliente.TabIndex = 2
        LblCliente.Text = "Cliente:"
        ' 
        ' CmbCliente
        ' 
        CmbCliente.DropDownStyle = ComboBoxStyle.DropDownList
        CmbCliente.Font = New Font("Segoe UI", 10.0F)
        CmbCliente.Location = New Point(186, 70)
        CmbCliente.Margin = New Padding(0, 8, 18, 8)
        CmbCliente.Name = "CmbCliente"
        CmbCliente.Size = New Size(400, 31)
        CmbCliente.TabIndex = 3
        ' 
        ' LblResponsable
        ' 
        LblResponsable.Anchor = AnchorStyles.Left
        LblResponsable.AutoSize = True
        LblResponsable.Font = New Font("Segoe UI", 10.0F)
        LblResponsable.Location = New Point(18, 117)
        LblResponsable.Margin = New Padding(0, 0, 14, 0)
        LblResponsable.Name = "LblResponsable"
        LblResponsable.Size = New Size(125, 23)
        LblResponsable.TabIndex = 4
        LblResponsable.Text = "Id responsable:"
        ' 
        ' NudResponsable
        ' 
        NudResponsable.Font = New Font("Segoe UI", 10.0F)
        NudResponsable.Location = New Point(186, 114)
        NudResponsable.Margin = New Padding(0, 8, 18, 8)
        NudResponsable.Maximum = New Decimal(New Integer() {9999, 0, 0, 0})
        NudResponsable.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        NudResponsable.Name = "NudResponsable"
        NudResponsable.Size = New Size(120, 30)
        NudResponsable.TabIndex = 5
        NudResponsable.TextAlign = HorizontalAlignment.Right
        NudResponsable.Value = New Decimal(New Integer() {1, 0, 0, 0})
        ' 
        ' LblEtapa
        ' 
        LblEtapa.Anchor = AnchorStyles.Left
        LblEtapa.AutoSize = True
        LblEtapa.Font = New Font("Segoe UI", 10.0F)
        LblEtapa.Location = New Point(18, 162)
        LblEtapa.Margin = New Padding(0, 0, 14, 0)
        LblEtapa.Name = "LblEtapa"
        LblEtapa.Size = New Size(57, 23)
        LblEtapa.TabIndex = 6
        LblEtapa.Text = "Etapa:"
        ' 
        ' CmbEtapa
        ' 
        CmbEtapa.DropDownStyle = ComboBoxStyle.DropDownList
        CmbEtapa.Font = New Font("Segoe UI", 10.0F)
        CmbEtapa.Location = New Point(186, 160)
        CmbEtapa.Margin = New Padding(0, 8, 18, 8)
        CmbEtapa.Name = "CmbEtapa"
        CmbEtapa.Size = New Size(200, 31)
        CmbEtapa.TabIndex = 7
        ' 
        ' LblImporte
        ' 
        LblImporte.Anchor = AnchorStyles.Left
        LblImporte.AutoSize = True
        LblImporte.Font = New Font("Segoe UI", 10.0F)
        LblImporte.Margin = New Padding(0, 0, 14, 0)
        LblImporte.Name = "LblImporte"
        LblImporte.TabIndex = 8
        LblImporte.Text = "Ingreso &previsto (€):"
        ' 
        ' TxtImporte
        ' 
        TxtImporte.AccessibleName = "Ingreso previsto en euros"
        TxtImporte.Font = New Font("Segoe UI", 10.0F)
        TxtImporte.Margin = New Padding(0, 8, 18, 8)
        TxtImporte.MaxLength = 15
        TxtImporte.Name = "TxtImporte"
        TxtImporte.PlaceholderText = "Opcional, p. ej. 1500,00"
        TxtImporte.Size = New Size(200, 30)
        TxtImporte.TabIndex = 9
        TxtImporte.TextAlign = HorizontalAlignment.Right
        ' 
        ' LblIngreso
        ' 
        LblIngreso.Anchor = AnchorStyles.Left
        LblIngreso.AutoSize = True
        LblIngreso.Font = New Font("Segoe UI", 10.0F)
        LblIngreso.Location = New Point(18, 207)
        LblIngreso.Margin = New Padding(0, 0, 14, 0)
        LblIngreso.Name = "LblIngreso"
        LblIngreso.Size = New Size(146, 23)
        LblIngreso.TabIndex = 10
        LblIngreso.Text = "Fecha de ingreso:"
        ' 
        ' DtpIngreso
        ' 
        DtpIngreso.Font = New Font("Segoe UI", 10.0F)
        DtpIngreso.Format = DateTimePickerFormat.Short
        DtpIngreso.Location = New Point(186, 204)
        DtpIngreso.Margin = New Padding(0, 8, 18, 8)
        DtpIngreso.Name = "DtpIngreso"
        DtpIngreso.ShowCheckBox = True
        DtpIngreso.Size = New Size(200, 30)
        DtpIngreso.TabIndex = 11
        ' 
        ' LblCierre
        ' 
        LblCierre.Anchor = AnchorStyles.Left
        LblCierre.AutoSize = True
        LblCierre.Font = New Font("Segoe UI", 10.0F)
        LblCierre.Location = New Point(18, 253)
        LblCierre.Margin = New Padding(0, 0, 14, 0)
        LblCierre.Name = "LblCierre"
        LblCierre.Size = New Size(134, 23)
        LblCierre.TabIndex = 12
        LblCierre.Text = "Cierre estimado:"
        ' 
        ' DtpCierre
        ' 
        DtpCierre.Font = New Font("Segoe UI", 10.0F)
        DtpCierre.Format = DateTimePickerFormat.Short
        DtpCierre.Location = New Point(186, 250)
        DtpCierre.Margin = New Padding(0, 8, 18, 8)
        DtpCierre.Name = "DtpCierre"
        DtpCierre.ShowCheckBox = True
        DtpCierre.Size = New Size(200, 30)
        DtpCierre.TabIndex = 13
        ' 
        ' LblMotivo
        ' 
        LblMotivo.AutoSize = True
        LblMotivo.Font = New Font("Segoe UI", 10.0F)
        LblMotivo.Location = New Point(18, 300)
        LblMotivo.Margin = New Padding(0, 12, 14, 0)
        LblMotivo.Name = "LblMotivo"
        LblMotivo.Size = New Size(154, 23)
        LblMotivo.TabIndex = 14
        LblMotivo.Text = "Motivo de pérdida:"
        ' 
        ' TxtMotivo
        ' 
        TxtMotivo.Dock = DockStyle.Fill
        TxtMotivo.Enabled = False
        TxtMotivo.Font = New Font("Segoe UI", 10.0F)
        TxtMotivo.Location = New Point(186, 296)
        TxtMotivo.Margin = New Padding(0, 8, 18, 8)
        TxtMotivo.MaxLength = 250
        TxtMotivo.Multiline = True
        TxtMotivo.Name = "TxtMotivo"
        TxtMotivo.ScrollBars = ScrollBars.Vertical
        TxtMotivo.Size = New Size(578, 74)
        TxtMotivo.TabIndex = 15
        ' 
        ' PnlBotones
        ' 
        PnlBotones.Controls.Add(BtnGuardar)
        PnlBotones.Controls.Add(BtnVolver)
        PnlBotones.Dock = DockStyle.Bottom
        PnlBotones.Location = New Point(0, 624)
        PnlBotones.Margin = New Padding(3, 4, 3, 4)
        PnlBotones.Name = "PnlBotones"
        PnlBotones.Padding = New Padding(27, 16, 27, 27)
        PnlBotones.Size = New Size(900, 96)
        PnlBotones.TabIndex = 1
        ' 
        ' BtnGuardar
        ' 
        BtnGuardar.BackColor = Color.FromArgb(CByte(255), CByte(67), CByte(67))
        BtnGuardar.Cursor = Cursors.Hand
        BtnGuardar.Dock = DockStyle.Left
        BtnGuardar.FlatAppearance.BorderSize = 0
        BtnGuardar.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(200), CByte(40), CByte(40))
        BtnGuardar.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(230), CByte(52), CByte(52))
        BtnGuardar.FlatStyle = FlatStyle.Flat
        BtnGuardar.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        BtnGuardar.ForeColor = Color.White
        BtnGuardar.Location = New Point(27, 16)
        BtnGuardar.Name = "BtnGuardar"
        BtnGuardar.Size = New Size(190, 53)
        BtnGuardar.TabIndex = 0
        BtnGuardar.Text = "&Añadir oportunidad"
        BtnGuardar.UseVisualStyleBackColor = False
        ' 
        ' BtnVolver
        ' 
        BtnVolver.Cursor = Cursors.Hand
        BtnVolver.Dock = DockStyle.Right
        BtnVolver.FlatAppearance.BorderColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        BtnVolver.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(245), CByte(245), CByte(245))
        BtnVolver.FlatStyle = FlatStyle.Flat
        BtnVolver.Font = New Font("Segoe UI", 9.5F)
        BtnVolver.Location = New Point(713, 16)
        BtnVolver.Name = "BtnVolver"
        BtnVolver.Size = New Size(160, 53)
        BtnVolver.TabIndex = 1
        BtnVolver.Text = "&Volver"
        BtnVolver.UseVisualStyleBackColor = True
        ' 
        ' FrmAñadirOportunidad
        ' 
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        CancelButton = BtnVolver
        ClientSize = New Size(900, 770)
        Controls.Add(PnlContenido)
        Controls.Add(PnlCabecera)
        Controls.Add(PnlBotones)
        Margin = New Padding(3, 4, 3, 4)
        MinimumSize = New Size(800, 750)
        Name = "FrmAñadirOportunidad"
        StartPosition = FormStartPosition.CenterParent
        Text = "Añadir oportunidad"
        PnlCabecera.ResumeLayout(False)
        PnlCabecera.PerformLayout()
        PnlContenido.ResumeLayout(False)
        GbContenido.ResumeLayout(False)
        TlpDatos.ResumeLayout(False)
        TlpDatos.PerformLayout()
        CType(NudResponsable, ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents CmbCliente As ComboBox
    Friend WithEvents LblResponsable As Label
    Friend WithEvents NudResponsable As NumericUpDown
    Friend WithEvents LblEtapa As Label
    Friend WithEvents CmbEtapa As ComboBox
    Friend WithEvents LblImporte As Label
    Friend WithEvents TxtImporte As TextBox
    Friend WithEvents LblIngreso As Label
    Friend WithEvents DtpIngreso As DateTimePicker
    Friend WithEvents LblCierre As Label
    Friend WithEvents DtpCierre As DateTimePicker
    Friend WithEvents LblMotivo As Label
    Friend WithEvents TxtMotivo As TextBox
    Friend WithEvents PnlBotones As Panel
    Friend WithEvents BtnGuardar As Button
    Friend WithEvents BtnVolver As Button

End Class
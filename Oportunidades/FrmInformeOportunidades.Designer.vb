<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmInformeOportunidades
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
        PnlContenido = New Panel()
        WebInforme = New WebBrowser()
        FlpFiltros = New FlowLayoutPanel()
        LblDesde = New Label()
        DtpDesde = New DateTimePicker()
        LblHasta = New Label()
        DtpHasta = New DateTimePicker()
        LblSituacion = New Label()
        CmbSituacion = New ComboBox()
        BtnLimpiarFiltros = New Button()
        PnlBotones = New Panel()
        FlpAcciones = New FlowLayoutPanel()
        BtnHtml = New Button()
        BtnPdf = New Button()
        BtnRecargar = New Button()
        BtnVolver = New Button()
        PnlCabecera.SuspendLayout()
        PnlContenido.SuspendLayout()
        FlpFiltros.SuspendLayout()
        PnlBotones.SuspendLayout()
        FlpAcciones.SuspendLayout()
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
        PnlCabecera.Size = New Size(1400, 112)
        PnlCabecera.TabIndex = 2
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
        LblSubtitulo.Size = New Size(420, 23)
        LblSubtitulo.TabIndex = 1
        LblSubtitulo.Text = "Oportunidades por etapa, con recuentos e ingresos previstos"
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
        LblTitulo.Size = New Size(420, 46)
        LblTitulo.TabIndex = 0
        LblTitulo.Text = "Informe de oportunidades"
        ' 
        ' PnlContenido
        ' 
        PnlContenido.Controls.Add(WebInforme)
        PnlContenido.Controls.Add(FlpFiltros)
        PnlContenido.Dock = DockStyle.Fill
        PnlContenido.Location = New Point(0, 112)
        PnlContenido.Margin = New Padding(4)
        PnlContenido.Name = "PnlContenido"
        PnlContenido.Padding = New Padding(30, 25, 30, 10)
        PnlContenido.Size = New Size(1400, 598)
        PnlContenido.TabIndex = 0
        ' 
        ' WebInforme
        ' 
        WebInforme.AccessibleName = "Vista previa del informe"
        WebInforme.Dock = DockStyle.Fill
        WebInforme.IsWebBrowserContextMenuEnabled = False
        WebInforme.Location = New Point(30, 80)
        WebInforme.MinimumSize = New Size(20, 20)
        WebInforme.Name = "WebInforme"
        WebInforme.ScriptErrorsSuppressed = True
        WebInforme.Size = New Size(1340, 508)
        WebInforme.TabIndex = 1
        ' 
        ' FlpFiltros
        ' 
        FlpFiltros.Controls.Add(LblDesde)
        FlpFiltros.Controls.Add(DtpDesde)
        FlpFiltros.Controls.Add(LblHasta)
        FlpFiltros.Controls.Add(DtpHasta)
        FlpFiltros.Controls.Add(LblSituacion)
        FlpFiltros.Controls.Add(CmbSituacion)
        FlpFiltros.Controls.Add(BtnLimpiarFiltros)
        FlpFiltros.Dock = DockStyle.Top
        FlpFiltros.Location = New Point(30, 25)
        FlpFiltros.Margin = New Padding(0)
        FlpFiltros.Name = "FlpFiltros"
        FlpFiltros.Size = New Size(1340, 55)
        FlpFiltros.TabIndex = 0
        FlpFiltros.WrapContents = False
        ' 
        ' LblDesde
        ' 
        LblDesde.AutoSize = True
        LblDesde.Font = New Font("Segoe UI", 9.5F)
        LblDesde.Margin = New Padding(0, 9, 8, 0)
        LblDesde.Name = "LblDesde"
        LblDesde.TabIndex = 0
        LblDesde.Text = "Cierre previsto &desde:"
        ' 
        ' DtpDesde
        ' 
        DtpDesde.AccessibleName = "Fecha prevista de cierre desde"
        DtpDesde.Font = New Font("Segoe UI", 9.5F)
        DtpDesde.Format = DateTimePickerFormat.Short
        DtpDesde.Margin = New Padding(0, 6, 20, 0)
        DtpDesde.Name = "DtpDesde"
        DtpDesde.ShowCheckBox = True
        DtpDesde.Size = New Size(170, 29)
        DtpDesde.TabIndex = 1
        ' 
        ' LblHasta
        ' 
        LblHasta.AutoSize = True
        LblHasta.Font = New Font("Segoe UI", 9.5F)
        LblHasta.Margin = New Padding(0, 9, 8, 0)
        LblHasta.Name = "LblHasta"
        LblHasta.TabIndex = 2
        LblHasta.Text = "&hasta:"
        ' 
        ' DtpHasta
        ' 
        DtpHasta.AccessibleName = "Fecha prevista de cierre hasta"
        DtpHasta.Font = New Font("Segoe UI", 9.5F)
        DtpHasta.Format = DateTimePickerFormat.Short
        DtpHasta.Margin = New Padding(0, 6, 24, 0)
        DtpHasta.Name = "DtpHasta"
        DtpHasta.ShowCheckBox = True
        DtpHasta.Size = New Size(170, 29)
        DtpHasta.TabIndex = 3
        ' 
        ' LblSituacion
        ' 
        LblSituacion.AutoSize = True
        LblSituacion.Font = New Font("Segoe UI", 9.5F)
        LblSituacion.Margin = New Padding(0, 9, 8, 0)
        LblSituacion.Name = "LblSituacion"
        LblSituacion.TabIndex = 4
        LblSituacion.Text = "&Situación:"
        ' 
        ' CmbSituacion
        ' 
        CmbSituacion.AccessibleName = "Situación de las oportunidades"
        CmbSituacion.DropDownStyle = ComboBoxStyle.DropDownList
        CmbSituacion.Font = New Font("Segoe UI", 9.5F)
        CmbSituacion.Margin = New Padding(0, 6, 24, 0)
        CmbSituacion.Name = "CmbSituacion"
        CmbSituacion.Size = New Size(240, 29)
        CmbSituacion.TabIndex = 5
        ' 
        ' BtnLimpiarFiltros
        ' 
        BtnLimpiarFiltros.Cursor = Cursors.Hand
        BtnLimpiarFiltros.FlatAppearance.BorderColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        BtnLimpiarFiltros.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(245), CByte(245), CByte(245))
        BtnLimpiarFiltros.FlatStyle = FlatStyle.Flat
        BtnLimpiarFiltros.Font = New Font("Segoe UI", 9.5F)
        BtnLimpiarFiltros.Margin = New Padding(0, 0, 20, 0)
        BtnLimpiarFiltros.Name = "BtnLimpiarFiltros"
        BtnLimpiarFiltros.Size = New Size(160, 40)
        BtnLimpiarFiltros.TabIndex = 6
        BtnLimpiarFiltros.Text = "&Limpiar filtros"
        BtnLimpiarFiltros.UseVisualStyleBackColor = True
        ' 
        ' PnlBotones
        ' 
        PnlBotones.Controls.Add(FlpAcciones)
        PnlBotones.Controls.Add(BtnVolver)
        PnlBotones.Dock = DockStyle.Bottom
        PnlBotones.Location = New Point(0, 710)
        PnlBotones.Margin = New Padding(4)
        PnlBotones.Name = "PnlBotones"
        PnlBotones.Padding = New Padding(30, 15, 30, 25)
        PnlBotones.Size = New Size(1400, 90)
        PnlBotones.TabIndex = 1
        ' 
        ' FlpAcciones
        ' 
        FlpAcciones.Controls.Add(BtnHtml)
        FlpAcciones.Controls.Add(BtnPdf)
        FlpAcciones.Controls.Add(BtnRecargar)
        FlpAcciones.Dock = DockStyle.Fill
        FlpAcciones.Location = New Point(30, 15)
        FlpAcciones.Margin = New Padding(4)
        FlpAcciones.Name = "FlpAcciones"
        FlpAcciones.Size = New Size(1165, 50)
        FlpAcciones.TabIndex = 0
        FlpAcciones.WrapContents = False
        ' 
        ' BtnHtml
        ' 
        BtnHtml.BackColor = Color.FromArgb(CByte(255), CByte(67), CByte(67))
        BtnHtml.Cursor = Cursors.Hand
        BtnHtml.FlatAppearance.BorderSize = 0
        BtnHtml.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(200), CByte(40), CByte(40))
        BtnHtml.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(230), CByte(52), CByte(52))
        BtnHtml.FlatStyle = FlatStyle.Flat
        BtnHtml.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        BtnHtml.ForeColor = Color.White
        BtnHtml.Location = New Point(0, 0)
        BtnHtml.Margin = New Padding(0, 0, 15, 0)
        BtnHtml.Name = "BtnExportar"
        BtnHtml.Size = New Size(175, 50)
        BtnHtml.TabIndex = 0
        BtnHtml.Text = "&Exportar a HTML"
        BtnHtml.UseVisualStyleBackColor = False
        ' 
        ' BtnPdf
        ' 
        BtnPdf.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        BtnPdf.Cursor = Cursors.Hand
        BtnPdf.FlatAppearance.BorderColor = Color.FromArgb(CByte(255), CByte(67), CByte(67))
        BtnPdf.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(255), CByte(226), CByte(226))
        BtnPdf.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(255), CByte(200), CByte(200))
        BtnPdf.ForeColor = Color.FromArgb(CByte(255), CByte(67), CByte(67))
        BtnPdf.FlatStyle = FlatStyle.Flat
        BtnPdf.Font = New Font("Segoe UI", 9.5F)
        BtnPdf.Location = New Point(0, 0)
        BtnPdf.Margin = New Padding(0, 0, 15, 0)
        BtnPdf.Name = "BtnExportar"
        BtnPdf.Size = New Size(175, 50)
        BtnPdf.TabIndex = 1
        BtnPdf.Text = "Exportar a &PDF"
        BtnPdf.UseVisualStyleBackColor = False
        ' 
        ' BtnRecargar
        ' 
        BtnRecargar.Cursor = Cursors.Hand
        BtnRecargar.FlatAppearance.BorderColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        BtnRecargar.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(245), CByte(245), CByte(245))
        BtnRecargar.FlatStyle = FlatStyle.Flat
        BtnRecargar.Font = New Font("Segoe UI", 9.5F)
        BtnRecargar.Location = New Point(190, 0)
        BtnRecargar.Margin = New Padding(0, 0, 15, 0)
        BtnRecargar.Name = "BtnRecargar"
        BtnRecargar.Size = New Size(175, 50)
        BtnRecargar.TabIndex = 1
        BtnRecargar.Text = "&Recargar datos"
        BtnRecargar.UseVisualStyleBackColor = True
        ' 
        ' BtnVolver
        ' 
        BtnVolver.Cursor = Cursors.Hand
        BtnVolver.Dock = DockStyle.Right
        BtnVolver.FlatAppearance.BorderColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        BtnVolver.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(245), CByte(245), CByte(245))
        BtnVolver.FlatStyle = FlatStyle.Flat
        BtnVolver.Font = New Font("Segoe UI", 9.5F)
        BtnVolver.Location = New Point(1195, 15)
        BtnVolver.Margin = New Padding(4)
        BtnVolver.Name = "BtnVolver"
        BtnVolver.Size = New Size(175, 50)
        BtnVolver.TabIndex = 1
        BtnVolver.Text = "&Volver"
        BtnVolver.UseVisualStyleBackColor = True
        ' 
        ' FrmInformeOportunidades
        ' 
        AutoScaleDimensions = New SizeF(120.0F, 120.0F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.White
        ClientSize = New Size(1400, 800)
        Controls.Add(PnlContenido)
        Controls.Add(PnlBotones)
        Controls.Add(PnlCabecera)
        Font = New Font("Segoe UI", 9.0F)
        Margin = New Padding(4)
        MinimumSize = New Size(1246, 600)
        Name = "FrmInformeOportunidades"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Informe de oportunidades"
        PnlCabecera.ResumeLayout(False)
        PnlContenido.ResumeLayout(False)
        FlpFiltros.ResumeLayout(False)
        PnlBotones.ResumeLayout(False)
        FlpAcciones.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents PnlCabecera As Panel
    Friend WithEvents LblTitulo As Label
    Friend WithEvents LblSubtitulo As Label
    Friend WithEvents PnlContenido As Panel
    Friend WithEvents WebInforme As WebBrowser
    Friend WithEvents FlpFiltros As FlowLayoutPanel
    Friend WithEvents LblDesde As Label
    Friend WithEvents DtpDesde As DateTimePicker
    Friend WithEvents LblHasta As Label
    Friend WithEvents DtpHasta As DateTimePicker
    Friend WithEvents LblSituacion As Label
    Friend WithEvents CmbSituacion As ComboBox
    Friend WithEvents BtnLimpiarFiltros As Button
    Friend WithEvents PnlBotones As Panel
    Friend WithEvents FlpAcciones As FlowLayoutPanel
    Friend WithEvents BtnHtml As Button
    Friend WithEvents BtnPdf As Button
    Friend WithEvents BtnRecargar As Button
    Friend WithEvents BtnVolver As Button

End Class

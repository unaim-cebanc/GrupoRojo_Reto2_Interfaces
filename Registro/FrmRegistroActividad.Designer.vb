<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmRegistroActividad
    Inherits System.Windows.Forms.Form

    Protected Overrides Sub Dispose(disposing As Boolean)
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
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As DataGridViewCellStyle = New DataGridViewCellStyle()
        PnlCabecera = New Panel()
        LblSubtitulo = New Label()
        LblTitulo = New Label()
        FlpFiltros = New FlowLayoutPanel()
        LblCantidad = New Label()
        NudCantidad = New NumericUpDown()
        LblEntradas = New Label()
        LblResumen = New Label()
        PnlContenido = New Panel()
        DgvActividad = New DataGridView()
        PnlBotones = New Panel()
        FlpAcciones = New FlowLayoutPanel()
        BtnRecargar = New Button()
        BtnExportar = New Button()
        BtnVolver = New Button()
        PnlCabecera.SuspendLayout()
        FlpFiltros.SuspendLayout()
        CType(NudCantidad, ComponentModel.ISupportInitialize).BeginInit()
        PnlContenido.SuspendLayout()
        CType(DgvActividad, ComponentModel.ISupportInitialize).BeginInit()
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
        PnlCabecera.Size = New Size(1380, 112)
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
        LblSubtitulo.Size = New Size(331, 23)
        LblSubtitulo.TabIndex = 1
        LblSubtitulo.Text = "Operaciones apuntadas en actividad.log"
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
        LblTitulo.Size = New Size(375, 46)
        LblTitulo.TabIndex = 0
        LblTitulo.Text = "Registro de actividad"
        '
        ' FlpFiltros
        '
        FlpFiltros.Controls.Add(LblCantidad)
        FlpFiltros.Controls.Add(NudCantidad)
        FlpFiltros.Controls.Add(LblEntradas)
        FlpFiltros.Controls.Add(LblResumen)
        FlpFiltros.Dock = DockStyle.Top
        FlpFiltros.Location = New Point(0, 112)
        FlpFiltros.Margin = New Padding(4)
        FlpFiltros.Name = "FlpFiltros"
        FlpFiltros.Padding = New Padding(30, 22, 30, 0)
        FlpFiltros.Size = New Size(1380, 70)
        FlpFiltros.TabIndex = 0
        FlpFiltros.WrapContents = False
        '
        ' LblCantidad
        '
        LblCantidad.AutoSize = True
        LblCantidad.Font = New Font("Segoe UI", 9.5F)
        LblCantidad.Location = New Point(30, 26)
        LblCantidad.Margin = New Padding(0, 4, 8, 0)
        LblCantidad.Name = "LblCantidad"
        LblCantidad.Size = New Size(146, 21)
        LblCantidad.TabIndex = 0
        LblCantidad.Text = "Mostrar las &últimas:"
        '
        ' NudCantidad
        '
        NudCantidad.AccessibleName = "Cantidad de entradas que se muestran"
        NudCantidad.Font = New Font("Segoe UI", 9.5F)
        NudCantidad.Increment = New Decimal(New Integer() {50, 0, 0, 0})
        NudCantidad.Location = New Point(184, 22)
        NudCantidad.Margin = New Padding(0, 0, 8, 0)
        NudCantidad.Maximum = New Decimal(New Integer() {5000, 0, 0, 0})
        NudCantidad.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        NudCantidad.Name = "NudCantidad"
        NudCantidad.Size = New Size(90, 29)
        NudCantidad.TabIndex = 1
        NudCantidad.TextAlign = HorizontalAlignment.Right
        NudCantidad.Value = New Decimal(New Integer() {100, 0, 0, 0})
        '
        ' LblEntradas
        '
        LblEntradas.AutoSize = True
        LblEntradas.Font = New Font("Segoe UI", 9.5F)
        LblEntradas.Location = New Point(282, 26)
        LblEntradas.Margin = New Padding(0, 4, 40, 0)
        LblEntradas.Name = "LblEntradas"
        LblEntradas.Size = New Size(67, 21)
        LblEntradas.TabIndex = 2
        LblEntradas.Text = "entradas"
        '
        ' LblResumen
        '
        LblResumen.AutoSize = True
        LblResumen.Font = New Font("Segoe UI", 9.5F)
        LblResumen.ForeColor = Color.FromArgb(CByte(90), CByte(90), CByte(90))
        LblResumen.Location = New Point(389, 26)
        LblResumen.Margin = New Padding(0, 4, 0, 0)
        LblResumen.Name = "LblResumen"
        LblResumen.Size = New Size(0, 21)
        LblResumen.TabIndex = 3
        '
        ' PnlContenido
        '
        PnlContenido.Controls.Add(DgvActividad)
        PnlContenido.Dock = DockStyle.Fill
        PnlContenido.Location = New Point(0, 182)
        PnlContenido.Margin = New Padding(4)
        PnlContenido.Name = "PnlContenido"
        PnlContenido.Padding = New Padding(30, 16, 30, 10)
        PnlContenido.Size = New Size(1380, 579)
        PnlContenido.TabIndex = 1
        '
        ' DgvActividad
        '
        DgvActividad.AccessibleName = "Entradas del registro de actividad"
        DgvActividad.AllowUserToAddRows = False
        DgvActividad.AllowUserToDeleteRows = False
        DgvActividad.AllowUserToResizeRows = False
        DataGridViewCellStyle1.BackColor = Color.FromArgb(CByte(250), CByte(250), CByte(250))
        DataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(CByte(255), CByte(226), CByte(226))
        DataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(CByte(40), CByte(40), CByte(40))
        DgvActividad.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        DgvActividad.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        DgvActividad.BackgroundColor = Color.White
        DgvActividad.BorderStyle = BorderStyle.None
        DgvActividad.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        DgvActividad.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = Color.FromArgb(CByte(245), CByte(245), CByte(245))
        DataGridViewCellStyle2.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        DataGridViewCellStyle2.ForeColor = Color.FromArgb(CByte(60), CByte(60), CByte(60))
        DataGridViewCellStyle2.Padding = New Padding(8, 0, 8, 0)
        DataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(CByte(245), CByte(245), CByte(245))
        DataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(CByte(60), CByte(60), CByte(60))
        DataGridViewCellStyle2.WrapMode = DataGridViewTriState.False
        DgvActividad.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        DgvActividad.ColumnHeadersHeight = 38
        DgvActividad.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = Color.White
        DataGridViewCellStyle3.Font = New Font("Segoe UI", 9.5F)
        DataGridViewCellStyle3.ForeColor = Color.FromArgb(CByte(40), CByte(40), CByte(40))
        DataGridViewCellStyle3.Padding = New Padding(8, 0, 8, 0)
        DataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(CByte(255), CByte(226), CByte(226))
        DataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(CByte(40), CByte(40), CByte(40))
        DataGridViewCellStyle3.WrapMode = DataGridViewTriState.False
        DgvActividad.DefaultCellStyle = DataGridViewCellStyle3
        DgvActividad.Dock = DockStyle.Fill
        DgvActividad.EnableHeadersVisualStyles = False
        DgvActividad.GridColor = Color.FromArgb(CByte(235), CByte(235), CByte(235))
        DgvActividad.Location = New Point(30, 16)
        DgvActividad.Margin = New Padding(4)
        DgvActividad.MultiSelect = False
        DgvActividad.Name = "DgvActividad"
        DgvActividad.ReadOnly = True
        DgvActividad.RowHeadersVisible = False
        DgvActividad.RowHeadersWidth = 51
        DgvActividad.RowTemplate.Height = 34
        DgvActividad.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        DgvActividad.Size = New Size(1320, 553)
        DgvActividad.StandardTab = True
        DgvActividad.TabIndex = 0
        '
        ' PnlBotones
        '
        PnlBotones.Controls.Add(FlpAcciones)
        PnlBotones.Controls.Add(BtnVolver)
        PnlBotones.Dock = DockStyle.Bottom
        PnlBotones.Location = New Point(0, 761)
        PnlBotones.Margin = New Padding(4)
        PnlBotones.Name = "PnlBotones"
        PnlBotones.Padding = New Padding(30, 15, 30, 25)
        PnlBotones.Size = New Size(1380, 90)
        PnlBotones.TabIndex = 2
        '
        ' FlpAcciones
        '
        FlpAcciones.Controls.Add(BtnRecargar)
        FlpAcciones.Controls.Add(BtnExportar)
        FlpAcciones.Dock = DockStyle.Fill
        FlpAcciones.Location = New Point(30, 15)
        FlpAcciones.Margin = New Padding(4)
        FlpAcciones.Name = "FlpAcciones"
        FlpAcciones.Size = New Size(1145, 50)
        FlpAcciones.TabIndex = 0
        FlpAcciones.WrapContents = False
        '
        ' BtnRecargar
        '
        BtnRecargar.Cursor = Cursors.Hand
        BtnRecargar.FlatAppearance.BorderColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        BtnRecargar.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(245), CByte(245), CByte(245))
        BtnRecargar.FlatStyle = FlatStyle.Flat
        BtnRecargar.Font = New Font("Segoe UI", 9.5F)
        BtnRecargar.Location = New Point(0, 0)
        BtnRecargar.Margin = New Padding(0, 0, 15, 0)
        BtnRecargar.Name = "BtnRecargar"
        BtnRecargar.Size = New Size(175, 50)
        BtnRecargar.TabIndex = 0
        BtnRecargar.Text = "&Recargar"
        BtnRecargar.UseVisualStyleBackColor = True
        '
        ' BtnExportar
        '
        BtnExportar.BackColor = Color.FromArgb(CByte(255), CByte(67), CByte(67))
        BtnExportar.Cursor = Cursors.Hand
        BtnExportar.FlatAppearance.BorderSize = 0
        BtnExportar.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(230), CByte(50), CByte(50))
        BtnExportar.FlatStyle = FlatStyle.Flat
        BtnExportar.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        BtnExportar.ForeColor = Color.White
        BtnExportar.Location = New Point(190, 0)
        BtnExportar.Margin = New Padding(0, 0, 15, 0)
        BtnExportar.Name = "BtnExportar"
        BtnExportar.Size = New Size(200, 50)
        BtnExportar.TabIndex = 1
        BtnExportar.Text = "&Exportar a HTML"
        BtnExportar.UseVisualStyleBackColor = False
        '
        ' BtnVolver
        '
        BtnVolver.Cursor = Cursors.Hand
        BtnVolver.DialogResult = DialogResult.Cancel
        BtnVolver.Dock = DockStyle.Right
        BtnVolver.FlatAppearance.BorderColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        BtnVolver.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(245), CByte(245), CByte(245))
        BtnVolver.FlatStyle = FlatStyle.Flat
        BtnVolver.Font = New Font("Segoe UI", 9.5F)
        BtnVolver.Location = New Point(1175, 15)
        BtnVolver.Margin = New Padding(4)
        BtnVolver.Name = "BtnVolver"
        BtnVolver.Size = New Size(175, 50)
        BtnVolver.TabIndex = 1
        BtnVolver.Text = "&Volver"
        BtnVolver.UseVisualStyleBackColor = True
        '
        ' FrmRegistroActividad
        '
        AutoScaleDimensions = New SizeF(120.0F, 120.0F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.White
        CancelButton = BtnVolver
        ClientSize = New Size(1380, 851)
        Controls.Add(PnlContenido)
        Controls.Add(FlpFiltros)
        Controls.Add(PnlBotones)
        Controls.Add(PnlCabecera)
        Font = New Font("Segoe UI", 9.0F)
        Margin = New Padding(4)
        MinimumSize = New Size(1100, 600)
        Name = "FrmRegistroActividad"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Registro de actividad"
        PnlCabecera.ResumeLayout(False)
        PnlCabecera.PerformLayout()
        FlpFiltros.ResumeLayout(False)
        FlpFiltros.PerformLayout()
        CType(NudCantidad, ComponentModel.ISupportInitialize).EndInit()
        PnlContenido.ResumeLayout(False)
        CType(DgvActividad, ComponentModel.ISupportInitialize).EndInit()
        PnlBotones.ResumeLayout(False)
        FlpAcciones.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents PnlCabecera As Panel
    Friend WithEvents LblTitulo As Label
    Friend WithEvents LblSubtitulo As Label
    Friend WithEvents FlpFiltros As FlowLayoutPanel
    Friend WithEvents LblCantidad As Label
    Friend WithEvents NudCantidad As NumericUpDown
    Friend WithEvents LblEntradas As Label
    Friend WithEvents LblResumen As Label
    Friend WithEvents PnlContenido As Panel
    Friend WithEvents DgvActividad As DataGridView
    Friend WithEvents PnlBotones As Panel
    Friend WithEvents FlpAcciones As FlowLayoutPanel
    Friend WithEvents BtnRecargar As Button
    Friend WithEvents BtnExportar As Button
    Friend WithEvents BtnVolver As Button

End Class

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmAñadirPresupuesto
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
        PnlContenido = New Panel()
        GbContenido = New GroupBox()
        DgvLineas = New DataGridView()
        LblTotal = New Label()
        FlpLinea = New FlowLayoutPanel()
        CmbProducto = New ComboBox()
        NudCantidad = New NumericUpDown()
        BtnAgregarLinea = New Button()
        BtnQuitarLinea = New Button()
        TlpDatos = New TableLayoutPanel()
        LblCliente = New Label()
        CmbCliente = New ComboBox()
        LblOportunidad = New Label()
        CmbOportunidad = New ComboBox()
        LblFecha = New Label()
        DtpFecha = New DateTimePicker()
        LblEstado = New Label()
        CmbEstado = New ComboBox()
        LblValidez = New Label()
        DtpValidez = New DateTimePicker()
        PnlBotones = New Panel()
        BtnAñadir = New Button()
        BtnVolver = New Button()
        PnlCabecera.SuspendLayout()
        PnlContenido.SuspendLayout()
        GbContenido.SuspendLayout()
        CType(DgvLineas, ComponentModel.ISupportInitialize).BeginInit()
        FlpLinea.SuspendLayout()
        CType(NudCantidad, ComponentModel.ISupportInitialize).BeginInit()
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
        LblSubtitulo.Size = New Size(260, 23)
        LblSubtitulo.TabIndex = 1
        LblSubtitulo.Text = "Rellena los datos del presupuesto"
        '
        ' LblTitulo
        '
        LblTitulo.AutoSize = True
        LblTitulo.BackColor = Color.Transparent
        LblTitulo.Font = New Font("Segoe UI Semibold", 20.0F, FontStyle.Bold)
        LblTitulo.ForeColor = Color.White
        LblTitulo.Location = New Point(27, 16)
        LblTitulo.Name = "LblTitulo"
        LblTitulo.Size = New Size(280, 46)
        LblTitulo.TabIndex = 0
        LblTitulo.Text = "Añadir presupuesto"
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
        GbContenido.Controls.Add(DgvLineas)
        GbContenido.Controls.Add(LblTotal)
        GbContenido.Controls.Add(FlpLinea)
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
        ' DgvLineas
        '
        DgvLineas.AccessibleName = "Líneas del presupuesto"
        DgvLineas.AllowUserToAddRows = False
        DgvLineas.AllowUserToDeleteRows = False
        DgvLineas.AllowUserToResizeRows = False
        DataGridViewCellStyle1.BackColor = Color.FromArgb(CByte(250), CByte(250), CByte(250))
        DataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(CByte(255), CByte(226), CByte(226))
        DataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(CByte(40), CByte(40), CByte(40))
        DgvLineas.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        DgvLineas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        DgvLineas.BackgroundColor = Color.White
        DgvLineas.BorderStyle = BorderStyle.None
        DgvLineas.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        DgvLineas.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = Color.FromArgb(CByte(245), CByte(245), CByte(245))
        DataGridViewCellStyle2.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        DataGridViewCellStyle2.ForeColor = Color.FromArgb(CByte(60), CByte(60), CByte(60))
        DataGridViewCellStyle2.Padding = New Padding(8, 0, 8, 0)
        DataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(CByte(245), CByte(245), CByte(245))
        DataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(CByte(60), CByte(60), CByte(60))
        DataGridViewCellStyle2.WrapMode = DataGridViewTriState.False
        DgvLineas.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        DgvLineas.ColumnHeadersHeight = 38
        DgvLineas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = Color.White
        DataGridViewCellStyle3.Font = New Font("Segoe UI", 9.5F)
        DataGridViewCellStyle3.ForeColor = Color.FromArgb(CByte(40), CByte(40), CByte(40))
        DataGridViewCellStyle3.Padding = New Padding(8, 0, 8, 0)
        DataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(CByte(255), CByte(226), CByte(226))
        DataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(CByte(40), CByte(40), CByte(40))
        DataGridViewCellStyle3.WrapMode = DataGridViewTriState.False
        DgvLineas.DefaultCellStyle = DataGridViewCellStyle3
        DgvLineas.Dock = DockStyle.Fill
        DgvLineas.EnableHeadersVisualStyles = False
        DgvLineas.GridColor = Color.FromArgb(CByte(235), CByte(235), CByte(235))
        DgvLineas.MultiSelect = False
        DgvLineas.Name = "DgvLineas"
        DgvLineas.ReadOnly = True
        DgvLineas.RowHeadersVisible = False
        DgvLineas.RowHeadersWidth = 51
        DgvLineas.RowTemplate.Height = 34
        DgvLineas.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        DgvLineas.StandardTab = True
        DgvLineas.TabIndex = 2
        '
        ' LblTotal
        '
        LblTotal.Dock = DockStyle.Bottom
        LblTotal.Font = New Font("Segoe UI Semibold", 11.0F, FontStyle.Bold)
        LblTotal.Name = "LblTotal"
        LblTotal.Size = New Size(1043, 40)
        LblTotal.TabIndex = 3
        LblTotal.Text = "Total: 0,00 €"
        LblTotal.TextAlign = ContentAlignment.MiddleRight
        '
        ' FlpLinea
        '
        FlpLinea.AutoSize = True
        FlpLinea.Controls.Add(CmbProducto)
        FlpLinea.Controls.Add(NudCantidad)
        FlpLinea.Controls.Add(BtnAgregarLinea)
        FlpLinea.Controls.Add(BtnQuitarLinea)
        FlpLinea.Dock = DockStyle.Top
        FlpLinea.Name = "FlpLinea"
        FlpLinea.Padding = New Padding(18, 4, 18, 8)
        FlpLinea.TabIndex = 1
        FlpLinea.WrapContents = False
        '
        ' CmbProducto
        '
        CmbProducto.AccessibleName = "Producto"
        CmbProducto.DropDownStyle = ComboBoxStyle.DropDownList
        CmbProducto.Font = New Font("Segoe UI", 10.0F)
        CmbProducto.Margin = New Padding(0, 0, 12, 0)
        CmbProducto.Name = "CmbProducto"
        CmbProducto.Size = New Size(380, 31)
        CmbProducto.TabIndex = 0
        '
        ' NudCantidad
        '
        NudCantidad.AccessibleName = "Cantidad"
        NudCantidad.Font = New Font("Segoe UI", 10.0F)
        NudCantidad.Margin = New Padding(0, 0, 12, 0)
        NudCantidad.Maximum = New Decimal(New Integer() {1000, 0, 0, 0})
        NudCantidad.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        NudCantidad.Name = "NudCantidad"
        NudCantidad.Size = New Size(90, 30)
        NudCantidad.TabIndex = 1
        NudCantidad.Value = New Decimal(New Integer() {1, 0, 0, 0})
        '
        ' BtnAgregarLinea
        '
        BtnAgregarLinea.Cursor = Cursors.Hand
        BtnAgregarLinea.FlatAppearance.BorderColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        BtnAgregarLinea.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(245), CByte(245), CByte(245))
        BtnAgregarLinea.FlatStyle = FlatStyle.Flat
        BtnAgregarLinea.Font = New Font("Segoe UI", 9.5F)
        BtnAgregarLinea.Margin = New Padding(0, 0, 12, 0)
        BtnAgregarLinea.Name = "BtnAgregarLinea"
        BtnAgregarLinea.Size = New Size(140, 34)
        BtnAgregarLinea.TabIndex = 2
        BtnAgregarLinea.Text = "A&gregar línea"
        BtnAgregarLinea.UseVisualStyleBackColor = True
        '
        ' BtnQuitarLinea
        '
        BtnQuitarLinea.Cursor = Cursors.Hand
        BtnQuitarLinea.FlatAppearance.BorderColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        BtnQuitarLinea.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(245), CByte(245), CByte(245))
        BtnQuitarLinea.FlatStyle = FlatStyle.Flat
        BtnQuitarLinea.Font = New Font("Segoe UI", 9.5F)
        BtnQuitarLinea.Name = "BtnQuitarLinea"
        BtnQuitarLinea.Size = New Size(140, 34)
        BtnQuitarLinea.TabIndex = 3
        BtnQuitarLinea.Text = "&Quitar línea"
        BtnQuitarLinea.UseVisualStyleBackColor = True
        '
        ' TlpDatos
        '
        TlpDatos.AutoSize = True
        TlpDatos.ColumnCount = 2
        TlpDatos.ColumnStyles.Add(New ColumnStyle())
        TlpDatos.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        TlpDatos.Controls.Add(LblCliente, 0, 0)
        TlpDatos.Controls.Add(CmbCliente, 1, 0)
        TlpDatos.Controls.Add(LblOportunidad, 0, 1)
        TlpDatos.Controls.Add(CmbOportunidad, 1, 1)
        TlpDatos.Controls.Add(LblFecha, 0, 2)
        TlpDatos.Controls.Add(DtpFecha, 1, 2)
        TlpDatos.Controls.Add(LblEstado, 0, 3)
        TlpDatos.Controls.Add(CmbEstado, 1, 3)
        TlpDatos.Controls.Add(LblValidez, 0, 4)
        TlpDatos.Controls.Add(DtpValidez, 1, 4)
        TlpDatos.Dock = DockStyle.Top
        TlpDatos.Location = New Point(23, 54)
        TlpDatos.Margin = New Padding(3, 4, 3, 4)
        TlpDatos.Name = "TlpDatos"
        TlpDatos.Padding = New Padding(18, 8, 18, 8)
        TlpDatos.RowCount = 5
        TlpDatos.RowStyles.Add(New RowStyle())
        TlpDatos.RowStyles.Add(New RowStyle())
        TlpDatos.RowStyles.Add(New RowStyle())
        TlpDatos.RowStyles.Add(New RowStyle())
        TlpDatos.RowStyles.Add(New RowStyle())
        TlpDatos.Size = New Size(1043, 230)
        TlpDatos.TabIndex = 0
        '
        ' LblCliente
        '
        LblCliente.Anchor = AnchorStyles.Left
        LblCliente.AutoSize = True
        LblCliente.Font = New Font("Segoe UI", 10.0F)
        LblCliente.Margin = New Padding(0, 0, 14, 0)
        LblCliente.Name = "LblCliente"
        LblCliente.TabIndex = 0
        LblCliente.Text = "&Cliente:"
        '
        ' CmbCliente
        '
        CmbCliente.Dock = DockStyle.Fill
        CmbCliente.DropDownStyle = ComboBoxStyle.DropDownList
        CmbCliente.Font = New Font("Segoe UI", 10.0F)
        CmbCliente.Margin = New Padding(0, 6, 18, 6)
        CmbCliente.Name = "CmbCliente"
        CmbCliente.TabIndex = 1
        '
        ' LblOportunidad
        '
        LblOportunidad.Anchor = AnchorStyles.Left
        LblOportunidad.AutoSize = True
        LblOportunidad.Font = New Font("Segoe UI", 10.0F)
        LblOportunidad.Margin = New Padding(0, 0, 14, 0)
        LblOportunidad.Name = "LblOportunidad"
        LblOportunidad.TabIndex = 2
        LblOportunidad.Text = "&Oportunidad:"
        '
        ' CmbOportunidad
        '
        CmbOportunidad.Dock = DockStyle.Fill
        CmbOportunidad.DropDownStyle = ComboBoxStyle.DropDownList
        CmbOportunidad.Font = New Font("Segoe UI", 10.0F)
        CmbOportunidad.Margin = New Padding(0, 6, 18, 6)
        CmbOportunidad.Name = "CmbOportunidad"
        CmbOportunidad.TabIndex = 3
        '
        ' LblFecha
        '
        LblFecha.Anchor = AnchorStyles.Left
        LblFecha.AutoSize = True
        LblFecha.Font = New Font("Segoe UI", 10.0F)
        LblFecha.Margin = New Padding(0, 0, 14, 0)
        LblFecha.Name = "LblFecha"
        LblFecha.TabIndex = 4
        LblFecha.Text = "&Fecha:"
        '
        ' DtpFecha
        '
        DtpFecha.Dock = DockStyle.Fill
        DtpFecha.Font = New Font("Segoe UI", 10.0F)
        DtpFecha.Format = DateTimePickerFormat.Short
        DtpFecha.Margin = New Padding(0, 6, 18, 6)
        DtpFecha.Name = "DtpFecha"
        DtpFecha.TabIndex = 5
        '
        ' LblEstado
        '
        LblEstado.Anchor = AnchorStyles.Left
        LblEstado.AutoSize = True
        LblEstado.Font = New Font("Segoe UI", 10.0F)
        LblEstado.Margin = New Padding(0, 0, 14, 0)
        LblEstado.Name = "LblEstado"
        LblEstado.TabIndex = 6
        LblEstado.Text = "&Estado:"
        '
        ' CmbEstado
        '
        CmbEstado.Dock = DockStyle.Fill
        CmbEstado.DropDownStyle = ComboBoxStyle.DropDownList
        CmbEstado.Font = New Font("Segoe UI", 10.0F)
        CmbEstado.Items.AddRange(New Object() {"Borrador", "Enviado", "Rechazado"})
        CmbEstado.Margin = New Padding(0, 6, 18, 6)
        CmbEstado.Name = "CmbEstado"
        CmbEstado.TabIndex = 7
        '
        ' LblValidez
        '
        LblValidez.Anchor = AnchorStyles.Left
        LblValidez.AutoSize = True
        LblValidez.Font = New Font("Segoe UI", 10.0F)
        LblValidez.Margin = New Padding(0, 0, 14, 0)
        LblValidez.Name = "LblValidez"
        LblValidez.TabIndex = 8
        LblValidez.Text = "&Válido hasta:"
        '
        ' DtpValidez
        '
        DtpValidez.Dock = DockStyle.Fill
        DtpValidez.Font = New Font("Segoe UI", 10.0F)
        DtpValidez.Format = DateTimePickerFormat.Short
        DtpValidez.Margin = New Padding(0, 6, 18, 6)
        DtpValidez.Name = "DtpValidez"
        DtpValidez.TabIndex = 9
        '
        ' PnlBotones
        '
        PnlBotones.Controls.Add(BtnAñadir)
        PnlBotones.Controls.Add(BtnVolver)
        PnlBotones.Dock = DockStyle.Bottom
        PnlBotones.Location = New Point(0, 704)
        PnlBotones.Margin = New Padding(3, 4, 3, 4)
        PnlBotones.Name = "PnlBotones"
        PnlBotones.Padding = New Padding(27, 16, 27, 27)
        PnlBotones.Size = New Size(1143, 96)
        PnlBotones.TabIndex = 1
        '
        ' BtnAñadir
        '
        BtnAñadir.BackColor = Color.FromArgb(CByte(255), CByte(67), CByte(67))
        BtnAñadir.Cursor = Cursors.Hand
        BtnAñadir.Dock = DockStyle.Left
        BtnAñadir.FlatAppearance.BorderSize = 0
        BtnAñadir.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(200), CByte(40), CByte(40))
        BtnAñadir.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(230), CByte(52), CByte(52))
        BtnAñadir.FlatStyle = FlatStyle.Flat
        BtnAñadir.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        BtnAñadir.ForeColor = Color.White
        BtnAñadir.Name = "BtnAñadir"
        BtnAñadir.Size = New Size(160, 53)
        BtnAñadir.TabIndex = 0
        BtnAñadir.Text = "&Añadir"
        BtnAñadir.UseVisualStyleBackColor = False
        '
        ' BtnVolver
        '
        BtnVolver.Cursor = Cursors.Hand
        BtnVolver.Dock = DockStyle.Right
        BtnVolver.FlatAppearance.BorderColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        BtnVolver.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(245), CByte(245), CByte(245))
        BtnVolver.FlatStyle = FlatStyle.Flat
        BtnVolver.Font = New Font("Segoe UI", 9.5F)
        BtnVolver.Name = "BtnVolver"
        BtnVolver.Size = New Size(160, 53)
        BtnVolver.TabIndex = 1
        BtnVolver.Text = "&Volver"
        BtnVolver.UseVisualStyleBackColor = True
        '
        ' FrmAñadirPresupuesto
        '
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1143, 800)
        Controls.Add(PnlContenido)
        Controls.Add(PnlCabecera)
        Controls.Add(PnlBotones)
        Margin = New Padding(3, 4, 3, 4)
        MinimumSize = New Size(1026, 718)
        Name = "FrmAñadirPresupuesto"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Añadir presupuesto"
        PnlCabecera.ResumeLayout(False)
        PnlCabecera.PerformLayout()
        PnlContenido.ResumeLayout(False)
        GbContenido.ResumeLayout(False)
        GbContenido.PerformLayout()
        CType(DgvLineas, ComponentModel.ISupportInitialize).EndInit()
        FlpLinea.ResumeLayout(False)
        CType(NudCantidad, ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents DgvLineas As DataGridView
    Friend WithEvents LblTotal As Label
    Friend WithEvents FlpLinea As FlowLayoutPanel
    Friend WithEvents CmbProducto As ComboBox
    Friend WithEvents NudCantidad As NumericUpDown
    Friend WithEvents BtnAgregarLinea As Button
    Friend WithEvents BtnQuitarLinea As Button
    Friend WithEvents TlpDatos As TableLayoutPanel
    Friend WithEvents LblCliente As Label
    Friend WithEvents CmbCliente As ComboBox
    Friend WithEvents LblOportunidad As Label
    Friend WithEvents CmbOportunidad As ComboBox
    Friend WithEvents LblFecha As Label
    Friend WithEvents DtpFecha As DateTimePicker
    Friend WithEvents LblEstado As Label
    Friend WithEvents CmbEstado As ComboBox
    Friend WithEvents LblValidez As Label
    Friend WithEvents DtpValidez As DateTimePicker
    Friend WithEvents PnlBotones As Panel
    Friend WithEvents BtnAñadir As Button
    Friend WithEvents BtnVolver As Button

End Class
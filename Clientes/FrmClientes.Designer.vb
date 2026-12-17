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

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As DataGridViewCellStyle = New DataGridViewCellStyle()
        PnlCabecera = New Panel()
        LblSubtitulo = New Label()
        LblTitulo = New Label()
        PnlContenido = New Panel()
        DgvClientes = New DataGridView()
        PnlBotones = New Panel()
        FlpAcciones = New FlowLayoutPanel()
        BtnCrearCliente = New Button()
        BtnModificarCliente = New Button()
        BtnVerCliente = New Button()
        BtnEliminarCliente = New Button()
        BtnRecargar = New Button()
        BtnVolver = New Button()
        FlpFiltros = New FlowLayoutPanel()
        LblBuscar = New Label()
        TxtBuscar = New TextBox()
        LblPostal = New Label()
        CmbPostal = New ComboBox()
        BtnLimpiarFiltros = New Button()
        BtnAplicar = New Button()
        LblResultados = New Label()
        PnlCabecera.SuspendLayout()
        PnlContenido.SuspendLayout()
        CType(DgvClientes, ComponentModel.ISupportInitialize).BeginInit()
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
        PnlCabecera.Name = "PnlCabecera"
        PnlCabecera.Size = New Size(1280, 90)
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
        LblSubtitulo.Size = New Size(121, 19)
        LblSubtitulo.TabIndex = 1
        LblSubtitulo.Text = "Listado de clientes"
        ' 
        ' LblTitulo
        ' 
        LblTitulo.AutoSize = True
        LblTitulo.BackColor = Color.Transparent
        LblTitulo.Font = New Font("Segoe UI Semibold", 20.0F, FontStyle.Bold)
        LblTitulo.ForeColor = Color.White
        LblTitulo.Location = New Point(24, 12)
        LblTitulo.Name = "LblTitulo"
        LblTitulo.Size = New Size(114, 37)
        LblTitulo.TabIndex = 0
        LblTitulo.Text = "Clientes"
        ' 
        ' PnlContenido
        ' 
        PnlContenido.Controls.Add(DgvClientes)
        PnlContenido.Controls.Add(FlpFiltros)
        PnlContenido.Dock = DockStyle.Fill
        PnlContenido.Location = New Point(0, 90)
        PnlContenido.Name = "PnlContenido"
        PnlContenido.Padding = New Padding(24, 24, 24, 8)
        PnlContenido.Size = New Size(1280, 558)
        PnlContenido.TabIndex = 0
        ' 
        ' DgvClientes
        ' 
        DgvClientes.AccessibleName = "Clientes encontrados"
        DgvClientes.AllowUserToAddRows = False
        DgvClientes.AllowUserToDeleteRows = False
        DgvClientes.AllowUserToResizeRows = False
        DataGridViewCellStyle1.BackColor = Color.FromArgb(CByte(250), CByte(250), CByte(250))
        DataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(CByte(255), CByte(226), CByte(226))
        DataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(CByte(40), CByte(40), CByte(40))
        DgvClientes.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        DgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        DgvClientes.BackgroundColor = Color.White
        DgvClientes.BorderStyle = BorderStyle.None
        DgvClientes.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        DgvClientes.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = Color.FromArgb(CByte(245), CByte(245), CByte(245))
        DataGridViewCellStyle2.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        DataGridViewCellStyle2.ForeColor = Color.FromArgb(CByte(60), CByte(60), CByte(60))
        DataGridViewCellStyle2.Padding = New Padding(8, 0, 8, 0)
        DataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(CByte(245), CByte(245), CByte(245))
        DataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(CByte(60), CByte(60), CByte(60))
        DataGridViewCellStyle2.WrapMode = DataGridViewTriState.False
        DgvClientes.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        DgvClientes.ColumnHeadersHeight = 38
        DgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = Color.White
        DataGridViewCellStyle3.Font = New Font("Segoe UI", 9.5F)
        DataGridViewCellStyle3.ForeColor = Color.FromArgb(CByte(40), CByte(40), CByte(40))
        DataGridViewCellStyle3.Padding = New Padding(8, 0, 8, 0)
        DataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(CByte(255), CByte(226), CByte(226))
        DataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(CByte(40), CByte(40), CByte(40))
        DataGridViewCellStyle3.WrapMode = DataGridViewTriState.False
        DgvClientes.DefaultCellStyle = DataGridViewCellStyle3
        DgvClientes.Dock = DockStyle.Fill
        DgvClientes.EnableHeadersVisualStyles = False
        DgvClientes.GridColor = Color.FromArgb(CByte(235), CByte(235), CByte(235))
        DgvClientes.Location = New Point(24, 24)
        DgvClientes.MultiSelect = False
        DgvClientes.Name = "DgvClientes"
        DgvClientes.ReadOnly = True
        DgvClientes.RowHeadersVisible = False
        DgvClientes.RowTemplate.Height = 34
        DgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        DgvClientes.Size = New Size(1232, 526)
        DgvClientes.StandardTab = True
        DgvClientes.TabIndex = 0
        '
        ' FlpFiltros
        '
        FlpFiltros.Controls.Add(LblBuscar)
        FlpFiltros.Controls.Add(TxtBuscar)
        FlpFiltros.Controls.Add(LblPostal)
        FlpFiltros.Controls.Add(CmbPostal)
        FlpFiltros.Controls.Add(BtnAplicar)
        FlpFiltros.Controls.Add(BtnLimpiarFiltros)
        FlpFiltros.Controls.Add(LblResultados)
        FlpFiltros.Dock = DockStyle.Top
        FlpFiltros.Margin = New Padding(0)
        FlpFiltros.Name = "FlpFiltros"
        FlpFiltros.Size = New Size(1232, 44)
        FlpFiltros.TabIndex = 0
        FlpFiltros.WrapContents = False
        '
        ' LblBuscar
        '
        LblBuscar.AutoSize = True
        LblBuscar.Font = New Font("Segoe UI", 9.5F)
        LblBuscar.Margin = New Padding(0, 7, 6, 0)
        LblBuscar.Name = "LblBuscar"
        LblBuscar.TabIndex = 0
        LblBuscar.Text = "&Buscar:"
        '
        ' TxtBuscar
        '
        TxtBuscar.AccessibleName = "Buscar clientes por nombre"
        TxtBuscar.Font = New Font("Segoe UI", 9.5F)
        TxtBuscar.Margin = New Padding(0, 4, 20, 0)
        TxtBuscar.Name = "TxtBuscar"
        TxtBuscar.PlaceholderText = "Nombre del cliente"
        TxtBuscar.Size = New Size(256, 24)
        TxtBuscar.TabIndex = 1
        '
        ' LblPostal
        '
        LblPostal.AutoSize = True
        LblPostal.Font = New Font("Segoe UI", 9.5F)
        LblPostal.Margin = New Padding(0, 7, 6, 0)
        LblPostal.Name = "LblCiudad"
        LblPostal.TabIndex = 2
        LblPostal.Text = "Codigo Postal:"
        '
        ' CmbPostal
        '
        CmbPostal.AccessibleName = "Filtrar por codigo postal"
        CmbPostal.DropDownStyle = ComboBoxStyle.DropDownList
        CmbPostal.Font = New Font("Segoe UI", 9.5F)
        CmbPostal.Margin = New Padding(0, 4, 20, 0)
        CmbPostal.Name = "CmbPostal"
        CmbPostal.Size = New Size(180, 25)
        CmbPostal.TabIndex = 3
        '
        ' BtnAplicar
        '
        BtnAplicar.BackColor = Color.FromArgb(CByte(255), CByte(67), CByte(67))
        BtnAplicar.Cursor = Cursors.Hand
        BtnAplicar.FlatAppearance.BorderSize = 0
        BtnAplicar.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(230), CByte(52), CByte(52))
        BtnAplicar.FlatStyle = FlatStyle.Flat
        BtnAplicar.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        BtnAplicar.ForeColor = Color.White
        BtnAplicar.Margin = New Padding(0, 0, 12, 0)
        BtnAplicar.Name = "BtnAplicar"
        BtnAplicar.Size = New Size(128, 32)
        BtnAplicar.TabIndex = 4
        BtnAplicar.Text = "Apli&car filtro"
        BtnAplicar.UseVisualStyleBackColor = False
        '
        ' BtnLimpiarFiltros
        '
        BtnLimpiarFiltros.Cursor = Cursors.Hand
        BtnLimpiarFiltros.FlatAppearance.BorderColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        BtnLimpiarFiltros.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(245), CByte(245), CByte(245))
        BtnLimpiarFiltros.FlatStyle = FlatStyle.Flat
        BtnLimpiarFiltros.Font = New Font("Segoe UI", 9.5F)
        BtnLimpiarFiltros.Margin = New Padding(0, 0, 16, 0)
        BtnLimpiarFiltros.Name = "BtnLimpiarFiltros"
        BtnLimpiarFiltros.Size = New Size(128, 32)
        BtnLimpiarFiltros.TabIndex = 4
        BtnLimpiarFiltros.Text = "&Limpiar filtros"
        BtnLimpiarFiltros.UseVisualStyleBackColor = True
        '
        ' LblResultados
        '
        LblResultados.AutoSize = True
        LblResultados.Font = New Font("Segoe UI", 9.5F)
        LblResultados.ForeColor = Color.FromArgb(CByte(110), CByte(110), CByte(110))
        LblResultados.Margin = New Padding(0, 7, 6, 0)
        LblResultados.Name = "LblResultados"
        LblResultados.TabIndex = 5
        ' 
        ' PnlBotones
        ' 
        PnlBotones.Controls.Add(FlpAcciones)
        PnlBotones.Controls.Add(BtnVolver)
        PnlBotones.Dock = DockStyle.Bottom
        PnlBotones.Location = New Point(0, 648)
        PnlBotones.Name = "PnlBotones"
        PnlBotones.Padding = New Padding(24, 12, 24, 20)
        PnlBotones.Size = New Size(1280, 72)
        PnlBotones.TabIndex = 1
        ' 
        ' FlpAcciones
        ' 
        FlpAcciones.Controls.Add(BtnCrearCliente)
        FlpAcciones.Controls.Add(BtnModificarCliente)
        FlpAcciones.Controls.Add(BtnVerCliente)
        FlpAcciones.Controls.Add(BtnEliminarCliente)
        FlpAcciones.Controls.Add(BtnRecargar)
        FlpAcciones.Dock = DockStyle.Fill
        FlpAcciones.Location = New Point(24, 12)
        FlpAcciones.Name = "FlpAcciones"
        FlpAcciones.Size = New Size(1092, 40)
        FlpAcciones.TabIndex = 0
        FlpAcciones.WrapContents = False
        ' 
        ' BtnCrearCliente
        ' 
        BtnCrearCliente.BackColor = Color.FromArgb(CByte(255), CByte(67), CByte(67))
        BtnCrearCliente.Cursor = Cursors.Hand
        BtnCrearCliente.FlatAppearance.BorderSize = 0
        BtnCrearCliente.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(200), CByte(40), CByte(40))
        BtnCrearCliente.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(230), CByte(52), CByte(52))
        BtnCrearCliente.FlatStyle = FlatStyle.Flat
        BtnCrearCliente.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        BtnCrearCliente.ForeColor = Color.White
        BtnCrearCliente.Location = New Point(0, 0)
        BtnCrearCliente.Margin = New Padding(0, 0, 12, 0)
        BtnCrearCliente.Name = "BtnCrearCliente"
        BtnCrearCliente.Size = New Size(140, 40)
        BtnCrearCliente.TabIndex = 0
        BtnCrearCliente.Text = "&Añadir Cliente"
        BtnCrearCliente.UseVisualStyleBackColor = False
        ' 
        ' BtnModificarCliente
        ' 
        BtnModificarCliente.Cursor = Cursors.Hand
        BtnModificarCliente.FlatAppearance.BorderColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        BtnModificarCliente.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(245), CByte(245), CByte(245))
        BtnModificarCliente.FlatStyle = FlatStyle.Flat
        BtnModificarCliente.Font = New Font("Segoe UI", 9.5F)
        BtnModificarCliente.Location = New Point(152, 0)
        BtnModificarCliente.Margin = New Padding(0, 0, 12, 0)
        BtnModificarCliente.Name = "BtnModificarCliente"
        BtnModificarCliente.Size = New Size(140, 40)
        BtnModificarCliente.TabIndex = 1
        BtnModificarCliente.Text = "&Modificar Cliente"
        BtnModificarCliente.UseVisualStyleBackColor = True
        ' 
        ' BtnVerCliente
        ' 
        BtnVerCliente.Cursor = Cursors.Hand
        BtnVerCliente.FlatAppearance.BorderColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        BtnVerCliente.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(245), CByte(245), CByte(245))
        BtnVerCliente.FlatStyle = FlatStyle.Flat
        BtnVerCliente.Font = New Font("Segoe UI", 9.5F)
        BtnVerCliente.Location = New Point(304, 0)
        BtnVerCliente.Margin = New Padding(0, 0, 12, 0)
        BtnVerCliente.Name = "BtnVerCliente"
        BtnVerCliente.Size = New Size(140, 40)
        BtnVerCliente.TabIndex = 2
        BtnVerCliente.Text = "&Ver Cliente"
        BtnVerCliente.UseVisualStyleBackColor = True
        ' 
        ' BtnEliminarCliente
        ' 
        BtnEliminarCliente.Cursor = Cursors.Hand
        BtnEliminarCliente.FlatAppearance.BorderColor = Color.FromArgb(CByte(255), CByte(67), CByte(67))
        BtnEliminarCliente.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(255), CByte(226), CByte(226))
        BtnEliminarCliente.FlatStyle = FlatStyle.Flat
        BtnEliminarCliente.Font = New Font("Segoe UI", 9.5F)
        BtnEliminarCliente.ForeColor = Color.FromArgb(CByte(200), CByte(40), CByte(40))
        BtnEliminarCliente.Location = New Point(456, 0)
        BtnEliminarCliente.Margin = New Padding(0, 0, 12, 0)
        BtnEliminarCliente.Name = "BtnEliminarCliente"
        BtnEliminarCliente.Size = New Size(140, 40)
        BtnEliminarCliente.TabIndex = 3
        BtnEliminarCliente.Text = "&Eliminar Cliente"
        BtnEliminarCliente.UseVisualStyleBackColor = True
        ' 
        ' BtnRecargar
        ' 
        BtnRecargar.Cursor = Cursors.Hand
        BtnRecargar.FlatAppearance.BorderColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        BtnRecargar.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(245), CByte(245), CByte(245))
        BtnRecargar.FlatStyle = FlatStyle.Flat
        BtnRecargar.Font = New Font("Segoe UI", 9.5F)
        BtnRecargar.Location = New Point(608, 0)
        BtnRecargar.Margin = New Padding(0, 0, 12, 0)
        BtnRecargar.Name = "BtnRecargar"
        BtnRecargar.Size = New Size(140, 40)
        BtnRecargar.TabIndex = 4
        BtnRecargar.Text = "&Recargar"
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
        BtnVolver.Location = New Point(1116, 12)
        BtnVolver.Name = "BtnSalir"
        BtnVolver.Size = New Size(140, 40)
        BtnVolver.TabIndex = 1
        BtnVolver.Text = "V&olver"
        BtnVolver.UseVisualStyleBackColor = True
        ' 
        ' FrmClientes
        ' 
        AutoScaleDimensions = New SizeF(96.0F, 96.0F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.White
        ClientSize = New Size(1280, 720)
        Controls.Add(PnlContenido)
        Controls.Add(PnlBotones)
        Controls.Add(PnlCabecera)
        Font = New Font("Segoe UI", 9.0F)
        MinimumSize = New Size(1080, 620)
        Name = "FrmClientes"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Clientes"
        PnlCabecera.ResumeLayout(False)
        PnlContenido.ResumeLayout(False)
        CType(DgvClientes, ComponentModel.ISupportInitialize).EndInit()
        PnlBotones.ResumeLayout(False)
        FlpAcciones.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents PnlCabecera As Panel
    Friend WithEvents LblTitulo As Label
    Friend WithEvents LblSubtitulo As Label
    Friend WithEvents PnlContenido As Panel
    Friend WithEvents DgvClientes As DataGridView
    Friend WithEvents PnlBotones As Panel
    Friend WithEvents FlpAcciones As FlowLayoutPanel
    Friend WithEvents BtnCrearCliente As Button
    Friend WithEvents BtnModificarCliente As Button
    Friend WithEvents BtnVerCliente As Button
    Friend WithEvents BtnEliminarCliente As Button
    Friend WithEvents BtnRecargar As Button
    Friend WithEvents BtnVolver As Button
    Friend WithEvents FlpFiltros As FlowLayoutPanel
    Friend WithEvents LblBuscar As Label
    Friend WithEvents TxtBuscar As TextBox
    Friend WithEvents LblPostal As Label
    Friend WithEvents CmbPostal As ComboBox
    Friend WithEvents BtnLimpiarFiltros As Button
    Friend WithEvents LblResultados As Label
    Friend WithEvents BtnAplicar As Button

End Class
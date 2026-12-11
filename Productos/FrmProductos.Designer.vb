<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmProductos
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
        DgvProductos = New DataGridView()
        PnlBotones = New Panel()
        FlpAcciones = New FlowLayoutPanel()
        BtnCrearProducto = New Button()
        BtnModificarProducto = New Button()
        BtnVerProducto = New Button()
        BtnRecargar = New Button()
        BtnSalir = New Button()
        PnlCabecera.SuspendLayout()
        PnlContenido.SuspendLayout()
        CType(DgvProductos, ComponentModel.ISupportInitialize).BeginInit()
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
        PnlCabecera.Size = New Size(1580, 112)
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
        LblSubtitulo.Size = New Size(170, 23)
        LblSubtitulo.TabIndex = 1
        LblSubtitulo.Text = "Listado de productos"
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
        LblTitulo.Size = New Size(176, 46)
        LblTitulo.TabIndex = 0
        LblTitulo.Text = "Productos"
        ' 
        ' PnlContenido
        ' 
        PnlContenido.Controls.Add(DgvProductos)
        PnlContenido.Dock = DockStyle.Fill
        PnlContenido.Location = New Point(0, 112)
        PnlContenido.Margin = New Padding(4)
        PnlContenido.Name = "PnlContenido"
        PnlContenido.Padding = New Padding(30, 30, 30, 10)
        PnlContenido.Size = New Size(1580, 649)
        PnlContenido.TabIndex = 0
        ' 
        ' DgvProductos
        ' 
        DgvProductos.AccessibleName = "Clientes encontrados"
        DgvProductos.AllowUserToAddRows = False
        DgvProductos.AllowUserToDeleteRows = False
        DgvProductos.AllowUserToResizeRows = False
        DataGridViewCellStyle1.BackColor = Color.FromArgb(CByte(250), CByte(250), CByte(250))
        DataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(CByte(255), CByte(226), CByte(226))
        DataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(CByte(40), CByte(40), CByte(40))
        DgvProductos.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        DgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        DgvProductos.BackgroundColor = Color.White
        DgvProductos.BorderStyle = BorderStyle.None
        DgvProductos.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        DgvProductos.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = Color.FromArgb(CByte(245), CByte(245), CByte(245))
        DataGridViewCellStyle2.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        DataGridViewCellStyle2.ForeColor = Color.FromArgb(CByte(60), CByte(60), CByte(60))
        DataGridViewCellStyle2.Padding = New Padding(8, 0, 8, 0)
        DataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(CByte(245), CByte(245), CByte(245))
        DataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(CByte(60), CByte(60), CByte(60))
        DataGridViewCellStyle2.WrapMode = DataGridViewTriState.False
        DgvProductos.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        DgvProductos.ColumnHeadersHeight = 38
        DgvProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = Color.White
        DataGridViewCellStyle3.Font = New Font("Segoe UI", 9.5F)
        DataGridViewCellStyle3.ForeColor = Color.FromArgb(CByte(40), CByte(40), CByte(40))
        DataGridViewCellStyle3.Padding = New Padding(8, 0, 8, 0)
        DataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(CByte(255), CByte(226), CByte(226))
        DataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(CByte(40), CByte(40), CByte(40))
        DataGridViewCellStyle3.WrapMode = DataGridViewTriState.False
        DgvProductos.DefaultCellStyle = DataGridViewCellStyle3
        DgvProductos.Dock = DockStyle.Fill
        DgvProductos.EnableHeadersVisualStyles = False
        DgvProductos.GridColor = Color.FromArgb(CByte(235), CByte(235), CByte(235))
        DgvProductos.Location = New Point(30, 30)
        DgvProductos.Margin = New Padding(4)
        DgvProductos.MultiSelect = False
        DgvProductos.Name = "DgvProductos"
        DgvProductos.ReadOnly = True
        DgvProductos.RowHeadersVisible = False
        DgvProductos.RowHeadersWidth = 51
        DgvProductos.RowTemplate.Height = 34
        DgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        DgvProductos.Size = New Size(1520, 609)
        DgvProductos.StandardTab = True
        DgvProductos.TabIndex = 0
        ' 
        ' PnlBotones
        ' 
        PnlBotones.Controls.Add(FlpAcciones)
        PnlBotones.Controls.Add(BtnSalir)
        PnlBotones.Dock = DockStyle.Bottom
        PnlBotones.Location = New Point(0, 761)
        PnlBotones.Margin = New Padding(4)
        PnlBotones.Name = "PnlBotones"
        PnlBotones.Padding = New Padding(30, 15, 30, 25)
        PnlBotones.Size = New Size(1580, 90)
        PnlBotones.TabIndex = 1
        ' 
        ' FlpAcciones
        ' 
        FlpAcciones.Controls.Add(BtnCrearProducto)
        FlpAcciones.Controls.Add(BtnModificarProducto)
        FlpAcciones.Controls.Add(BtnVerProducto)
        FlpAcciones.Controls.Add(BtnRecargar)
        FlpAcciones.Dock = DockStyle.Fill
        FlpAcciones.Location = New Point(30, 15)
        FlpAcciones.Margin = New Padding(4)
        FlpAcciones.Name = "FlpAcciones"
        FlpAcciones.Size = New Size(1345, 50)
        FlpAcciones.TabIndex = 0
        FlpAcciones.WrapContents = False
        ' 
        ' BtnCrearProducto
        ' 
        BtnCrearProducto.BackColor = Color.FromArgb(CByte(255), CByte(67), CByte(67))
        BtnCrearProducto.Cursor = Cursors.Hand
        BtnCrearProducto.FlatAppearance.BorderSize = 0
        BtnCrearProducto.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(200), CByte(40), CByte(40))
        BtnCrearProducto.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(230), CByte(52), CByte(52))
        BtnCrearProducto.FlatStyle = FlatStyle.Flat
        BtnCrearProducto.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        BtnCrearProducto.ForeColor = Color.White
        BtnCrearProducto.Location = New Point(0, 0)
        BtnCrearProducto.Margin = New Padding(0, 0, 15, 0)
        BtnCrearProducto.Name = "BtnCrearProducto"
        BtnCrearProducto.Size = New Size(175, 50)
        BtnCrearProducto.TabIndex = 0
        BtnCrearProducto.Text = "&Añadir Producto"
        BtnCrearProducto.UseVisualStyleBackColor = False
        ' 
        ' BtnModificarProducto
        ' 
        BtnModificarProducto.Cursor = Cursors.Hand
        BtnModificarProducto.FlatAppearance.BorderColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        BtnModificarProducto.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(245), CByte(245), CByte(245))
        BtnModificarProducto.FlatStyle = FlatStyle.Flat
        BtnModificarProducto.Font = New Font("Segoe UI", 9.5F)
        BtnModificarProducto.Location = New Point(190, 0)
        BtnModificarProducto.Margin = New Padding(0, 0, 15, 0)
        BtnModificarProducto.Name = "BtnModificarProducto"
        BtnModificarProducto.Size = New Size(175, 50)
        BtnModificarProducto.TabIndex = 1
        BtnModificarProducto.Text = "&Modificar Producto"
        BtnModificarProducto.UseVisualStyleBackColor = True
        ' 
        ' BtnVerProducto
        ' 
        BtnVerProducto.Cursor = Cursors.Hand
        BtnVerProducto.FlatAppearance.BorderColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        BtnVerProducto.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(245), CByte(245), CByte(245))
        BtnVerProducto.FlatStyle = FlatStyle.Flat
        BtnVerProducto.Font = New Font("Segoe UI", 9.5F)
        BtnVerProducto.Location = New Point(380, 0)
        BtnVerProducto.Margin = New Padding(0, 0, 15, 0)
        BtnVerProducto.Name = "BtnVerProducto"
        BtnVerProducto.Size = New Size(175, 50)
        BtnVerProducto.TabIndex = 2
        BtnVerProducto.Text = "&Ver Producto"
        BtnVerProducto.UseVisualStyleBackColor = True
        ' 
        ' BtnRecargar
        ' 
        BtnRecargar.Cursor = Cursors.Hand
        BtnRecargar.FlatAppearance.BorderColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        BtnRecargar.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(245), CByte(245), CByte(245))
        BtnRecargar.FlatStyle = FlatStyle.Flat
        BtnRecargar.Font = New Font("Segoe UI", 9.5F)
        BtnRecargar.Location = New Point(570, 0)
        BtnRecargar.Margin = New Padding(0, 0, 15, 0)
        BtnRecargar.Name = "BtnRecargar"
        BtnRecargar.Size = New Size(175, 50)
        BtnRecargar.TabIndex = 3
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
        BtnSalir.Margin = New Padding(4)
        BtnSalir.Name = "BtnSalir"
        BtnSalir.Size = New Size(175, 50)
        BtnSalir.TabIndex = 1
        BtnSalir.Text = "&Salir"
        BtnSalir.UseVisualStyleBackColor = True
        ' 
        ' FrmProductos
        ' 
        AutoScaleDimensions = New SizeF(120.0F, 120.0F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.White
        ClientSize = New Size(1580, 851)
        Controls.Add(PnlContenido)
        Controls.Add(PnlBotones)
        Controls.Add(PnlCabecera)
        Font = New Font("Segoe UI", 9.0F)
        Margin = New Padding(4)
        MinimumSize = New Size(1246, 738)
        Name = "FrmProductos"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Productos"
        PnlCabecera.ResumeLayout(False)
        PnlCabecera.PerformLayout()
        PnlContenido.ResumeLayout(False)
        CType(DgvProductos, ComponentModel.ISupportInitialize).EndInit()
        PnlBotones.ResumeLayout(False)
        FlpAcciones.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents PnlCabecera As Panel
    Friend WithEvents LblTitulo As Label
    Friend WithEvents LblSubtitulo As Label
    Friend WithEvents PnlContenido As Panel
    Friend WithEvents DgvProductos As DataGridView
    Friend WithEvents PnlBotones As Panel
    Friend WithEvents FlpAcciones As FlowLayoutPanel
    Friend WithEvents BtnCrearProducto As Button
    Friend WithEvents BtnModificarProducto As Button
    Friend WithEvents BtnVerProducto As Button
    Friend WithEvents BtnRecargar As Button
    Friend WithEvents BtnSalir As Button

End Class
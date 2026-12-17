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
        FlpFiltros = New FlowLayoutPanel()
        LblBuscar = New Label()
        TxtBuscar = New TextBox()
        ChkConExistencias = New CheckBox()
        BtnLimpiarFiltros = New Button()
        LblResultados = New Label()
        DgvProductos = New DataGridView()
        PnlBotones = New Panel()
        FlpAcciones = New FlowLayoutPanel()
        BtnVerProducto = New Button()
        BtnRecargar = New Button()
        BtnSalir = New Button()
        PnlCabecera.SuspendLayout()
        PnlContenido.SuspendLayout()
        FlpFiltros.SuspendLayout()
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
        PnlContenido.Controls.Add(FlpFiltros)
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
        DgvProductos.AccessibleName = "Productos encontrados"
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
        DgvProductos.TabIndex = 1
        ' 
        ' FlpFiltros
        ' 
        FlpFiltros.Controls.Add(LblBuscar)
        FlpFiltros.Controls.Add(TxtBuscar)
        FlpFiltros.Controls.Add(ChkConExistencias)
        FlpFiltros.Controls.Add(BtnLimpiarFiltros)
        FlpFiltros.Controls.Add(LblResultados)
        FlpFiltros.Dock = DockStyle.Top
        FlpFiltros.Location = New Point(30, 30)
        FlpFiltros.Margin = New Padding(0)
        FlpFiltros.Name = "FlpFiltros"
        FlpFiltros.Size = New Size(1520, 55)
        FlpFiltros.TabIndex = 0
        FlpFiltros.WrapContents = False
        ' 
        ' LblBuscar
        ' 
        LblBuscar.AutoSize = True
        LblBuscar.Font = New Font("Segoe UI", 9.5F)
        LblBuscar.Location = New Point(0, 9)
        LblBuscar.Margin = New Padding(0, 9, 8, 0)
        LblBuscar.Name = "LblBuscar"
        LblBuscar.TabIndex = 0
        LblBuscar.Text = "&Buscar:"
        ' 
        ' TxtBuscar
        ' 
        TxtBuscar.AccessibleName = "Buscar productos por nombre o id"
        TxtBuscar.Font = New Font("Segoe UI", 9.5F)
        TxtBuscar.Location = New Point(70, 6)
        TxtBuscar.Margin = New Padding(0, 6, 24, 0)
        TxtBuscar.Name = "TxtBuscar"
        TxtBuscar.PlaceholderText = "Nombre o id"
        TxtBuscar.Size = New Size(320, 29)
        TxtBuscar.TabIndex = 1
        ' 
        ' ChkConExistencias
        ' 
        ChkConExistencias.AutoSize = True
        ChkConExistencias.Font = New Font("Segoe UI", 9.5F)
        ChkConExistencias.Location = New Point(414, 8)
        ChkConExistencias.Margin = New Padding(0, 8, 24, 0)
        ChkConExistencias.Name = "ChkConExistencias"
        ChkConExistencias.TabIndex = 2
        ChkConExistencias.Text = "Solo con &existencias"
        ChkConExistencias.UseVisualStyleBackColor = True
        ' 
        ' BtnLimpiarFiltros
        ' 
        BtnLimpiarFiltros.Cursor = Cursors.Hand
        BtnLimpiarFiltros.FlatAppearance.BorderColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        BtnLimpiarFiltros.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(245), CByte(245), CByte(245))
        BtnLimpiarFiltros.FlatStyle = FlatStyle.Flat
        BtnLimpiarFiltros.Font = New Font("Segoe UI", 9.5F)
        BtnLimpiarFiltros.Location = New Point(640, 0)
        BtnLimpiarFiltros.Margin = New Padding(0, 0, 20, 0)
        BtnLimpiarFiltros.Name = "BtnLimpiarFiltros"
        BtnLimpiarFiltros.Size = New Size(160, 40)
        BtnLimpiarFiltros.TabIndex = 3
        BtnLimpiarFiltros.Text = "&Limpiar filtros"
        BtnLimpiarFiltros.UseVisualStyleBackColor = True
        ' 
        ' LblResultados
        ' 
        LblResultados.AutoSize = True
        LblResultados.Font = New Font("Segoe UI", 9.5F)
        LblResultados.ForeColor = Color.FromArgb(CByte(110), CByte(110), CByte(110))
        LblResultados.Location = New Point(820, 9)
        LblResultados.Margin = New Padding(0, 9, 8, 0)
        LblResultados.Name = "LblResultados"
        LblResultados.TabIndex = 4
        LblResultados.Text = ""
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
        ' BtnVerProducto
        ' 
        BtnVerProducto.BackColor = Color.FromArgb(CByte(255), CByte(67), CByte(67))
        BtnVerProducto.Cursor = Cursors.Hand
        BtnVerProducto.FlatAppearance.BorderSize = 0
        BtnVerProducto.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(200), CByte(40), CByte(40))
        BtnVerProducto.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(230), CByte(52), CByte(52))
        BtnVerProducto.FlatStyle = FlatStyle.Flat
        BtnVerProducto.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        BtnVerProducto.ForeColor = Color.White
        BtnVerProducto.Location = New Point(0, 0)
        BtnVerProducto.Margin = New Padding(0, 0, 15, 0)
        BtnVerProducto.Name = "BtnVerProducto"
        BtnVerProducto.Size = New Size(175, 50)
        BtnVerProducto.TabIndex = 0
        BtnVerProducto.Text = "&Ver Producto"
        BtnVerProducto.UseVisualStyleBackColor = False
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
        KeyPreview = True
        MinimumSize = New Size(1246, 738)
        Name = "FrmProductos"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Productos"
        PnlCabecera.ResumeLayout(False)
        PnlCabecera.PerformLayout()
        PnlContenido.ResumeLayout(False)
        CType(DgvProductos, ComponentModel.ISupportInitialize).EndInit()
        FlpFiltros.ResumeLayout(False)
        FlpFiltros.PerformLayout()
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
    Friend WithEvents BtnVerProducto As Button
    Friend WithEvents BtnRecargar As Button
    Friend WithEvents BtnSalir As Button
    Friend WithEvents FlpFiltros As FlowLayoutPanel
    Friend WithEvents LblBuscar As Label
    Friend WithEvents TxtBuscar As TextBox
    Friend WithEvents ChkConExistencias As CheckBox
    Friend WithEvents BtnLimpiarFiltros As Button
    Friend WithEvents LblResultados As Label

End Class
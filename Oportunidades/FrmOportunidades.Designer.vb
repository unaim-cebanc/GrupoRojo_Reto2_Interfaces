<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmOportunidades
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
        LblEtapa = New Label()
        CmbEtapa = New ComboBox()
        BtnLimpiarFiltros = New Button()
        LblResultados = New Label()
        DgvOportunidades = New DataGridView()
        PnlBotones = New Panel()
        FlpAcciones = New FlowLayoutPanel()
        BtnCrearOportunidad = New Button()
        BtnModificarOportunidad = New Button()
        BtnVerOportunidad = New Button()
        BtnEliminarOportunidad = New Button()
        BtnRecargar = New Button()
        BtnInforme = New Button()
        BtnSalir = New Button()
        BtnVerActuaciones = New Button()
        PnlCabecera.SuspendLayout()
        PnlContenido.SuspendLayout()
        FlpFiltros.SuspendLayout()
        CType(DgvOportunidades, ComponentModel.ISupportInitialize).BeginInit()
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
        LblSubtitulo.Text = "Listado de Oportunidades"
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
        LblTitulo.Text = "Oportunidades"
        ' 
        ' PnlContenido
        ' 
        PnlContenido.Controls.Add(DgvOportunidades)
        PnlContenido.Controls.Add(FlpFiltros)
        PnlContenido.Dock = DockStyle.Fill
        PnlContenido.Location = New Point(0, 112)
        PnlContenido.Margin = New Padding(4)
        PnlContenido.Name = "PnlContenido"
        PnlContenido.Padding = New Padding(30, 30, 30, 10)
        PnlContenido.Size = New Size(1580, 649)
        PnlContenido.TabIndex = 0
        ' 
        ' DgvOportunidades
        ' 
        DgvOportunidades.AccessibleName = "Oportunidades encontradas"
        DgvOportunidades.AllowUserToAddRows = False
        DgvOportunidades.AllowUserToDeleteRows = False
        DgvOportunidades.AllowUserToResizeRows = False
        DataGridViewCellStyle1.BackColor = Color.FromArgb(CByte(250), CByte(250), CByte(250))
        DataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(CByte(255), CByte(226), CByte(226))
        DataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(CByte(40), CByte(40), CByte(40))
        DgvOportunidades.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        DgvOportunidades.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        DgvOportunidades.BackgroundColor = Color.White
        DgvOportunidades.BorderStyle = BorderStyle.None
        DgvOportunidades.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        DgvOportunidades.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = Color.FromArgb(CByte(245), CByte(245), CByte(245))
        DataGridViewCellStyle2.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        DataGridViewCellStyle2.ForeColor = Color.FromArgb(CByte(60), CByte(60), CByte(60))
        DataGridViewCellStyle2.Padding = New Padding(8, 0, 8, 0)
        DataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(CByte(245), CByte(245), CByte(245))
        DataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(CByte(60), CByte(60), CByte(60))
        DataGridViewCellStyle2.WrapMode = DataGridViewTriState.False
        DgvOportunidades.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        DgvOportunidades.ColumnHeadersHeight = 38
        DgvOportunidades.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = Color.White
        DataGridViewCellStyle3.Font = New Font("Segoe UI", 9.5F)
        DataGridViewCellStyle3.ForeColor = Color.FromArgb(CByte(40), CByte(40), CByte(40))
        DataGridViewCellStyle3.Padding = New Padding(8, 0, 8, 0)
        DataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(CByte(255), CByte(226), CByte(226))
        DataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(CByte(40), CByte(40), CByte(40))
        DataGridViewCellStyle3.WrapMode = DataGridViewTriState.False
        DgvOportunidades.DefaultCellStyle = DataGridViewCellStyle3
        DgvOportunidades.Dock = DockStyle.Fill
        DgvOportunidades.EnableHeadersVisualStyles = False
        DgvOportunidades.GridColor = Color.FromArgb(CByte(235), CByte(235), CByte(235))
        DgvOportunidades.Location = New Point(30, 30)
        DgvOportunidades.Margin = New Padding(4)
        DgvOportunidades.MultiSelect = False
        DgvOportunidades.Name = "DgvOportunidades"
        DgvOportunidades.ReadOnly = True
        DgvOportunidades.RowHeadersVisible = False
        DgvOportunidades.RowHeadersWidth = 51
        DgvOportunidades.RowTemplate.Height = 34
        DgvOportunidades.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        DgvOportunidades.Size = New Size(1520, 609)
        DgvOportunidades.StandardTab = True
        DgvOportunidades.TabIndex = 1
        ' 
        ' FlpFiltros
        ' 
        FlpFiltros.Controls.Add(LblBuscar)
        FlpFiltros.Controls.Add(TxtBuscar)
        FlpFiltros.Controls.Add(LblEtapa)
        FlpFiltros.Controls.Add(CmbEtapa)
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
        TxtBuscar.AccessibleName = "Buscar oportunidades por asunto, cliente o responsable"
        TxtBuscar.Font = New Font("Segoe UI", 9.5F)
        TxtBuscar.Location = New Point(70, 6)
        TxtBuscar.Margin = New Padding(0, 6, 24, 0)
        TxtBuscar.Name = "TxtBuscar"
        TxtBuscar.PlaceholderText = "Asunto, cliente o responsable"
        TxtBuscar.Size = New Size(320, 29)
        TxtBuscar.TabIndex = 1
        ' 
        ' LblEtapa
        ' 
        LblEtapa.AutoSize = True
        LblEtapa.Font = New Font("Segoe UI", 9.5F)
        LblEtapa.Location = New Point(414, 9)
        LblEtapa.Margin = New Padding(0, 9, 8, 0)
        LblEtapa.Name = "LblEtapa"
        LblEtapa.TabIndex = 2
        LblEtapa.Text = "E&tapa:"
        ' 
        ' CmbEtapa
        ' 
        CmbEtapa.AccessibleName = "Filtrar por etapa"
        CmbEtapa.DropDownStyle = ComboBoxStyle.DropDownList
        CmbEtapa.Font = New Font("Segoe UI", 9.5F)
        CmbEtapa.Location = New Point(470, 6)
        CmbEtapa.Margin = New Padding(0, 6, 24, 0)
        CmbEtapa.Name = "CmbEtapa"
        CmbEtapa.Size = New Size(186, 29)
        CmbEtapa.TabIndex = 3
        ' 
        ' BtnLimpiarFiltros
        ' 
        BtnLimpiarFiltros.Cursor = Cursors.Hand
        BtnLimpiarFiltros.FlatAppearance.BorderColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        BtnLimpiarFiltros.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(245), CByte(245), CByte(245))
        BtnLimpiarFiltros.FlatStyle = FlatStyle.Flat
        BtnLimpiarFiltros.Font = New Font("Segoe UI", 9.5F)
        BtnLimpiarFiltros.Location = New Point(680, 0)
        BtnLimpiarFiltros.Margin = New Padding(0, 0, 20, 0)
        BtnLimpiarFiltros.Name = "BtnLimpiarFiltros"
        BtnLimpiarFiltros.Size = New Size(160, 40)
        BtnLimpiarFiltros.TabIndex = 4
        BtnLimpiarFiltros.Text = "&Limpiar filtros"
        BtnLimpiarFiltros.UseVisualStyleBackColor = True
        ' 
        ' LblResultados
        ' 
        LblResultados.AutoSize = True
        LblResultados.Font = New Font("Segoe UI", 9.5F)
        LblResultados.ForeColor = Color.FromArgb(CByte(110), CByte(110), CByte(110))
        LblResultados.Location = New Point(860, 9)
        LblResultados.Margin = New Padding(0, 9, 8, 0)
        LblResultados.Name = "LblResultados"
        LblResultados.TabIndex = 5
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
        FlpAcciones.Controls.Add(BtnCrearOportunidad)
        FlpAcciones.Controls.Add(BtnModificarOportunidad)
        FlpAcciones.Controls.Add(BtnVerOportunidad)
        FlpAcciones.Controls.Add(BtnVerActuaciones)
        FlpAcciones.Controls.Add(BtnEliminarOportunidad)
        FlpAcciones.Controls.Add(BtnRecargar)
        FlpAcciones.Controls.Add(BtnInforme)
        FlpAcciones.Dock = DockStyle.Fill
        FlpAcciones.Location = New Point(30, 15)
        FlpAcciones.Margin = New Padding(4)
        FlpAcciones.Name = "FlpAcciones"
        FlpAcciones.Size = New Size(1345, 50)
        FlpAcciones.TabIndex = 0
        FlpAcciones.WrapContents = False
        ' 
        ' BtnCrearOportunidad
        ' 
        BtnCrearOportunidad.BackColor = Color.FromArgb(CByte(255), CByte(67), CByte(67))
        BtnCrearOportunidad.Cursor = Cursors.Hand
        BtnCrearOportunidad.FlatAppearance.BorderSize = 0
        BtnCrearOportunidad.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(200), CByte(40), CByte(40))
        BtnCrearOportunidad.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(230), CByte(52), CByte(52))
        BtnCrearOportunidad.FlatStyle = FlatStyle.Flat
        BtnCrearOportunidad.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        BtnCrearOportunidad.ForeColor = Color.White
        BtnCrearOportunidad.Location = New Point(0, 0)
        BtnCrearOportunidad.Margin = New Padding(0, 0, 15, 0)
        BtnCrearOportunidad.Name = "BtnCrearOportunidad"
        BtnCrearOportunidad.Size = New Size(175, 50)
        BtnCrearOportunidad.TabIndex = 0
        BtnCrearOportunidad.Text = "&Añadir Oportunidad"
        BtnCrearOportunidad.UseVisualStyleBackColor = False
        ' 
        ' BtnModificarOportunidad
        ' 
        BtnModificarOportunidad.Cursor = Cursors.Hand
        BtnModificarOportunidad.FlatAppearance.BorderColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        BtnModificarOportunidad.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(245), CByte(245), CByte(245))
        BtnModificarOportunidad.FlatStyle = FlatStyle.Flat
        BtnModificarOportunidad.Font = New Font("Segoe UI", 9.5F)
        BtnModificarOportunidad.Location = New Point(190, 0)
        BtnModificarOportunidad.Margin = New Padding(0, 0, 15, 0)
        BtnModificarOportunidad.Name = "BtnModificarOportunidad"
        BtnModificarOportunidad.Size = New Size(130, 50)
        BtnModificarOportunidad.TabIndex = 1
        BtnModificarOportunidad.Text = "&Modificar"
        BtnModificarOportunidad.UseVisualStyleBackColor = True
        ' 
        ' BtnVerOportunidad
        ' 
        BtnVerOportunidad.Cursor = Cursors.Hand
        BtnVerOportunidad.FlatAppearance.BorderColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        BtnVerOportunidad.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(245), CByte(245), CByte(245))
        BtnVerOportunidad.FlatStyle = FlatStyle.Flat
        BtnVerOportunidad.Font = New Font("Segoe UI", 9.5F)
        BtnVerOportunidad.Location = New Point(335, 0)
        BtnVerOportunidad.Margin = New Padding(0, 0, 15, 0)
        BtnVerOportunidad.Name = "BtnVerOportunidad"
        BtnVerOportunidad.Size = New Size(160, 50)
        BtnVerOportunidad.TabIndex = 2
        BtnVerOportunidad.Text = "&Ver Oportunidad"
        BtnVerOportunidad.UseVisualStyleBackColor = True
        ' 
        ' BtnVerActuaciones
        ' 
        BtnVerActuaciones.Cursor = Cursors.Hand
        BtnVerActuaciones.FlatAppearance.BorderColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        BtnVerActuaciones.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(245), CByte(245), CByte(245))
        BtnVerActuaciones.FlatStyle = FlatStyle.Flat
        BtnVerActuaciones.Font = New Font("Segoe UI", 9.5F)
        BtnVerActuaciones.Location = New Point(510, 0)
        BtnVerActuaciones.Margin = New Padding(0, 0, 15, 0)
        BtnVerActuaciones.Name = "BtnVerActuaciones"
        BtnVerActuaciones.Size = New Size(160, 50)
        BtnVerActuaciones.TabIndex = 3
        BtnVerActuaciones.Text = "Ver A&ctuaciones"
        BtnVerActuaciones.UseVisualStyleBackColor = True
        ' 
        ' BtnEliminarOportunidad
        ' 
        BtnEliminarOportunidad.Cursor = Cursors.Hand
        BtnEliminarOportunidad.FlatAppearance.BorderColor = Color.FromArgb(CByte(255), CByte(67), CByte(67))
        BtnEliminarOportunidad.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(255), CByte(226), CByte(226))
        BtnEliminarOportunidad.FlatStyle = FlatStyle.Flat
        BtnEliminarOportunidad.Font = New Font("Segoe UI", 9.5F)
        BtnEliminarOportunidad.ForeColor = Color.FromArgb(CByte(200), CByte(40), CByte(40))
        BtnEliminarOportunidad.Location = New Point(685, 0)
        BtnEliminarOportunidad.Margin = New Padding(0, 0, 15, 0)
        BtnEliminarOportunidad.Name = "BtnEliminarOportunidad"
        BtnEliminarOportunidad.Size = New Size(130, 50)
        BtnEliminarOportunidad.TabIndex = 4
        BtnEliminarOportunidad.Text = "&Eliminar"
        BtnEliminarOportunidad.UseVisualStyleBackColor = True
        ' 
        ' BtnRecargar
        ' 
        BtnRecargar.Cursor = Cursors.Hand
        BtnRecargar.FlatAppearance.BorderColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        BtnRecargar.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(245), CByte(245), CByte(245))
        BtnRecargar.FlatStyle = FlatStyle.Flat
        BtnRecargar.Font = New Font("Segoe UI", 9.5F)
        BtnRecargar.Location = New Point(830, 0)
        BtnRecargar.Margin = New Padding(0, 0, 15, 0)
        BtnRecargar.Name = "BtnRecargar"
        BtnRecargar.Size = New Size(130, 50)
        BtnRecargar.TabIndex = 5
        BtnRecargar.Text = "&Recargar"
        BtnRecargar.UseVisualStyleBackColor = True
        ' 
        ' BtnInforme
        ' 
        BtnInforme.Cursor = Cursors.Hand
        BtnInforme.FlatAppearance.BorderColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        BtnInforme.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(245), CByte(245), CByte(245))
        BtnInforme.FlatStyle = FlatStyle.Flat
        BtnInforme.Font = New Font("Segoe UI", 9.5F)
        BtnInforme.Location = New Point(975, 0)
        BtnInforme.Margin = New Padding(0, 0, 15, 0)
        BtnInforme.Name = "BtnInforme"
        BtnInforme.Size = New Size(130, 50)
        BtnInforme.TabIndex = 6
        BtnInforme.Text = "&Informe"
        BtnInforme.UseVisualStyleBackColor = True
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
        ' FrmOportunidades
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
        MinimumSize = New Size(1420, 738)
        Name = "FrmOportunidades"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Oportunidades"
        PnlCabecera.ResumeLayout(False)
        PnlContenido.ResumeLayout(False)
        CType(DgvOportunidades, ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents DgvOportunidades As DataGridView
    Friend WithEvents PnlBotones As Panel
    Friend WithEvents FlpAcciones As FlowLayoutPanel
    Friend WithEvents BtnCrearOportunidad As Button
    Friend WithEvents BtnModificarOportunidad As Button
    Friend WithEvents BtnVerOportunidad As Button
    Friend WithEvents BtnEliminarOportunidad As Button
    Friend WithEvents BtnRecargar As Button
    Friend WithEvents BtnInforme As Button
    Friend WithEvents BtnSalir As Button
    Friend WithEvents BtnVerActuaciones As Button
    Friend WithEvents FlpFiltros As FlowLayoutPanel
    Friend WithEvents LblBuscar As Label
    Friend WithEvents TxtBuscar As TextBox
    Friend WithEvents LblEtapa As Label
    Friend WithEvents CmbEtapa As ComboBox
    Friend WithEvents BtnLimpiarFiltros As Button
    Friend WithEvents LblResultados As Label

End Class
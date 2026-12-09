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
        LblTitulo = New Label()
        LblSubtitulo = New Label()
        PnlContenido = New Panel()
        DgvClientes = New DataGridView()
        PnlBotones = New Panel()
        FlpAcciones = New FlowLayoutPanel()
        BtnCrearCliente = New Button()
        BtnModificarCliente = New Button()
        BtnVerCliente = New Button()
        BtnRecargar = New Button()
        BtnSalir = New Button()
        PnlCabecera.SuspendLayout()
        PnlContenido.SuspendLayout()
        CType(DgvClientes, ComponentModel.ISupportInitialize).BeginInit()
        PnlBotones.SuspendLayout()
        FlpAcciones.SuspendLayout()
        SuspendLayout()
        '
        ' PnlCabecera
        '
        PnlCabecera.BackColor = Color.FromArgb(255, 67, 67)
        PnlCabecera.Controls.Add(LblSubtitulo)
        PnlCabecera.Controls.Add(LblTitulo)
        PnlCabecera.Dock = DockStyle.Top
        PnlCabecera.Name = "PnlCabecera"
        PnlCabecera.Size = New Size(1264, 90)
        PnlCabecera.TabIndex = 2
        '
        ' LblTitulo
        '
        LblTitulo.AutoSize = True
        LblTitulo.BackColor = Color.Transparent
        LblTitulo.Font = New Font("Segoe UI Semibold", 20.0F, FontStyle.Bold, GraphicsUnit.Point)
        LblTitulo.ForeColor = Color.White
        LblTitulo.Location = New Point(24, 12)
        LblTitulo.Name = "LblTitulo"
        LblTitulo.TabIndex = 0
        LblTitulo.Text = "Clientes"
        '
        ' LblSubtitulo
        '
        LblSubtitulo.AutoSize = True
        LblSubtitulo.BackColor = Color.Transparent
        LblSubtitulo.Font = New Font("Segoe UI", 10.0F, FontStyle.Regular, GraphicsUnit.Point)
        LblSubtitulo.ForeColor = Color.FromArgb(255, 230, 230)
        LblSubtitulo.Location = New Point(27, 52)
        LblSubtitulo.Name = "LblSubtitulo"
        LblSubtitulo.TabIndex = 1
        LblSubtitulo.Text = "Listado de clientes"
        '
        ' PnlContenido
        '
        PnlContenido.Controls.Add(DgvClientes)
        PnlContenido.Dock = DockStyle.Fill
        PnlContenido.Name = "PnlContenido"
        PnlContenido.Padding = New Padding(24, 24, 24, 8)
        PnlContenido.TabIndex = 0
        '
        ' DgvClientes
        '
        DgvClientes.AccessibleName = "Clientes encontrados"
        DgvClientes.AllowUserToAddRows = False
        DgvClientes.AllowUserToDeleteRows = False
        DgvClientes.AllowUserToResizeRows = False
        DgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        DgvClientes.BackgroundColor = Color.White
        DgvClientes.BorderStyle = BorderStyle.None
        DgvClientes.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        DgvClientes.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        DgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DgvClientes.ColumnHeadersHeight = 38
        DgvClientes.Dock = DockStyle.Fill
        DgvClientes.EnableHeadersVisualStyles = False
        DgvClientes.GridColor = Color.FromArgb(235, 235, 235)
        DgvClientes.MultiSelect = False
        DgvClientes.Name = "DgvClientes"
        DgvClientes.ReadOnly = True
        DgvClientes.RowHeadersVisible = False
        DgvClientes.RowTemplate.Height = 34
        DgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        DgvClientes.StandardTab = True
        DgvClientes.TabIndex = 0
        '
        ' Estilo cabecera de columnas
        '
        DataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = Color.FromArgb(245, 245, 245)
        DataGridViewCellStyle1.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point)
        DataGridViewCellStyle1.ForeColor = Color.FromArgb(60, 60, 60)
        DataGridViewCellStyle1.Padding = New Padding(8, 0, 8, 0)
        DataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(245, 245, 245)
        DataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(60, 60, 60)
        DataGridViewCellStyle1.WrapMode = DataGridViewTriState.False
        DgvClientes.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        '
        ' Estilo de celdas
        '
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = Color.White
        DataGridViewCellStyle2.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point)
        DataGridViewCellStyle2.ForeColor = Color.FromArgb(40, 40, 40)
        DataGridViewCellStyle2.Padding = New Padding(8, 0, 8, 0)
        DataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(255, 226, 226)
        DataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(40, 40, 40)
        DataGridViewCellStyle2.WrapMode = DataGridViewTriState.False
        DgvClientes.DefaultCellStyle = DataGridViewCellStyle2
        '
        ' Filas alternas
        '
        DataGridViewCellStyle3.BackColor = Color.FromArgb(250, 250, 250)
        DataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(255, 226, 226)
        DataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(40, 40, 40)
        DgvClientes.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle3
        '
        ' PnlBotones
        '
        PnlBotones.Controls.Add(FlpAcciones)
        PnlBotones.Controls.Add(BtnSalir)
        PnlBotones.Dock = DockStyle.Bottom
        PnlBotones.Name = "PnlBotones"
        PnlBotones.Padding = New Padding(24, 12, 24, 20)
        PnlBotones.Size = New Size(1264, 72)
        PnlBotones.TabIndex = 1
        '
        ' FlpAcciones
        '
        FlpAcciones.Controls.Add(BtnCrearCliente)
        FlpAcciones.Controls.Add(BtnModificarCliente)
        FlpAcciones.Controls.Add(BtnVerCliente)
        FlpAcciones.Controls.Add(BtnRecargar)
        FlpAcciones.Dock = DockStyle.Fill
        FlpAcciones.FlowDirection = FlowDirection.LeftToRight
        FlpAcciones.Name = "FlpAcciones"
        FlpAcciones.TabIndex = 0
        FlpAcciones.WrapContents = False
        '
        ' BtnCrearCliente (acción principal)
        '
        BtnCrearCliente.BackColor = Color.FromArgb(255, 67, 67)
        BtnCrearCliente.Cursor = Cursors.Hand
        BtnCrearCliente.FlatAppearance.BorderSize = 0
        BtnCrearCliente.FlatAppearance.MouseDownBackColor = Color.FromArgb(200, 40, 40)
        BtnCrearCliente.FlatAppearance.MouseOverBackColor = Color.FromArgb(230, 52, 52)
        BtnCrearCliente.FlatStyle = FlatStyle.Flat
        BtnCrearCliente.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point)
        BtnCrearCliente.ForeColor = Color.White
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
        BtnModificarCliente.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 200)
        BtnModificarCliente.FlatAppearance.MouseOverBackColor = Color.FromArgb(245, 245, 245)
        BtnModificarCliente.FlatStyle = FlatStyle.Flat
        BtnModificarCliente.Font = New Font("Segoe UI", 9.5F)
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
        BtnVerCliente.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 200)
        BtnVerCliente.FlatAppearance.MouseOverBackColor = Color.FromArgb(245, 245, 245)
        BtnVerCliente.FlatStyle = FlatStyle.Flat
        BtnVerCliente.Font = New Font("Segoe UI", 9.5F)
        BtnVerCliente.Margin = New Padding(0, 0, 12, 0)
        BtnVerCliente.Name = "BtnVerCliente"
        BtnVerCliente.Size = New Size(140, 40)
        BtnVerCliente.TabIndex = 2
        BtnVerCliente.Text = "&Ver Cliente"
        BtnVerCliente.UseVisualStyleBackColor = True
        '
        ' BtnRecargar
        '
        BtnRecargar.Cursor = Cursors.Hand
        BtnRecargar.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 200)
        BtnRecargar.FlatAppearance.MouseOverBackColor = Color.FromArgb(245, 245, 245)
        BtnRecargar.FlatStyle = FlatStyle.Flat
        BtnRecargar.Font = New Font("Segoe UI", 9.5F)
        BtnRecargar.Margin = New Padding(0, 0, 12, 0)
        BtnRecargar.Name = "BtnRecargar"
        BtnRecargar.Size = New Size(140, 40)
        BtnRecargar.TabIndex = 3
        BtnRecargar.Text = "&Recargar"
        BtnRecargar.UseVisualStyleBackColor = True
        '
        ' BtnSalir
        '
        BtnSalir.Cursor = Cursors.Hand
        BtnSalir.Dock = DockStyle.Right
        BtnSalir.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 200)
        BtnSalir.FlatAppearance.MouseOverBackColor = Color.FromArgb(245, 245, 245)
        BtnSalir.FlatStyle = FlatStyle.Flat
        BtnSalir.Font = New Font("Segoe UI", 9.5F)
        BtnSalir.Name = "BtnSalir"
        BtnSalir.Size = New Size(140, 40)
        BtnSalir.TabIndex = 1
        BtnSalir.Text = "&Salir"
        BtnSalir.UseVisualStyleBackColor = True
        '
        ' FrmClientes
        '
        AutoScaleDimensions = New SizeF(96.0F, 96.0F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.White
        ClientSize = New Size(1264, 681)
        Controls.Add(PnlContenido)
        Controls.Add(PnlBotones)
        Controls.Add(PnlCabecera)
        Font = New Font("Segoe UI", 9.0F)
        MinimumSize = New Size(1000, 600)
        Name = "FrmClientes"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Clientes"
        PnlCabecera.ResumeLayout(False)
        PnlCabecera.PerformLayout()
        CType(DgvClientes, ComponentModel.ISupportInitialize).EndInit()
        PnlContenido.ResumeLayout(False)
        FlpAcciones.ResumeLayout(False)
        PnlBotones.ResumeLayout(False)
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
    Friend WithEvents BtnRecargar As Button
    Friend WithEvents BtnSalir As Button

End Class
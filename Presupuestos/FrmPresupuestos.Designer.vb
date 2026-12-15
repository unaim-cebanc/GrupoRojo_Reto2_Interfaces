
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmPresupuestos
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
        DgvPresupuestos = New DataGridView()

        PnlBotones = New Panel()
        FlpAcciones = New FlowLayoutPanel()

        BtnCrearPresupuesto = New Button()
        BtnVerPresupuesto = New Button()
        BtnEliminarPresupuesto = New Button()
        BtnRecargar = New Button()
        BtnSalir = New Button()

        PnlCabecera.SuspendLayout()
        PnlContenido.SuspendLayout()
        CType(DgvPresupuestos, ComponentModel.ISupportInitialize).BeginInit()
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
        PnlCabecera.Size = New Size(1143, 112)
        PnlCabecera.TabIndex = 2

        '
        ' LblSubtitulo
        '
        LblSubtitulo.AutoSize = True
        LblSubtitulo.BackColor = Color.Transparent
        LblSubtitulo.Font = New Font("Segoe UI", 10.0F)
        LblSubtitulo.ForeColor = Color.FromArgb(CByte(255), CByte(230), CByte(230))
        LblSubtitulo.Location = New Point(34, 65)
        LblSubtitulo.Name = "LblSubtitulo"
        LblSubtitulo.Size = New Size(300, 23)
        LblSubtitulo.TabIndex = 1
        LblSubtitulo.Text = "Consulta y gestiona tus presupuestos"

        '
        ' LblTitulo
        '
        LblTitulo.AutoSize = True
        LblTitulo.BackColor = Color.Transparent
        LblTitulo.Font = New Font("Segoe UI Semibold", 20.0F, FontStyle.Bold)
        LblTitulo.ForeColor = Color.White
        LblTitulo.Location = New Point(30, 15)
        LblTitulo.Name = "LblTitulo"
        LblTitulo.Size = New Size(260, 46)
        LblTitulo.TabIndex = 0
        LblTitulo.Text = "Presupuestos"

        '
        ' PnlContenido
        '
        PnlContenido.Controls.Add(DgvPresupuestos)
        PnlContenido.Dock = DockStyle.Fill
        PnlContenido.Location = New Point(0, 112)
        PnlContenido.Margin = New Padding(4)
        PnlContenido.Name = "PnlContenido"
        PnlContenido.Padding = New Padding(30, 30, 30, 10)
        PnlContenido.Size = New Size(1143, 498)
        PnlContenido.TabIndex = 0

        '
        ' DgvPresupuestos
        '
        DgvPresupuestos.AccessibleName = "Presupuestos"
        DgvPresupuestos.AllowUserToAddRows = False
        DgvPresupuestos.AllowUserToDeleteRows = False
        DgvPresupuestos.AllowUserToResizeRows = False

        DataGridViewCellStyle1.BackColor = Color.FromArgb(CByte(250), CByte(250), CByte(250))
        DataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(CByte(255), CByte(226), CByte(226))
        DataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(CByte(40), CByte(40), CByte(40))
        DgvPresupuestos.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1

        DgvPresupuestos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        DgvPresupuestos.BackgroundColor = Color.White
        DgvPresupuestos.BorderStyle = BorderStyle.None
        DgvPresupuestos.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        DgvPresupuestos.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None

        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = Color.FromArgb(CByte(245), CByte(245), CByte(245))
        DataGridViewCellStyle2.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        DataGridViewCellStyle2.ForeColor = Color.FromArgb(CByte(60), CByte(60), CByte(60))
        DataGridViewCellStyle2.Padding = New Padding(8, 0, 8, 0)
        DataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(CByte(245), CByte(245), CByte(245))
        DataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(CByte(60), CByte(60), CByte(60))
        DataGridViewCellStyle2.WrapMode = DataGridViewTriState.False

        DgvPresupuestos.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        DgvPresupuestos.ColumnHeadersHeight = 38
        DgvPresupuestos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing

        DataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = Color.White
        DataGridViewCellStyle3.Font = New Font("Segoe UI", 9.5F)
        DataGridViewCellStyle3.ForeColor = Color.FromArgb(CByte(40), CByte(40), CByte(40))
        DataGridViewCellStyle3.Padding = New Padding(8, 0, 8, 0)
        DataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(CByte(255), CByte(226), CByte(226))
        DataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(CByte(40), CByte(40), CByte(40))
        DataGridViewCellStyle3.WrapMode = DataGridViewTriState.False

        DgvPresupuestos.DefaultCellStyle = DataGridViewCellStyle3
        DgvPresupuestos.Dock = DockStyle.Fill
        DgvPresupuestos.EnableHeadersVisualStyles = False
        DgvPresupuestos.GridColor = Color.FromArgb(CByte(235), CByte(235), CByte(235))
        DgvPresupuestos.Location = New Point(30, 30)
        DgvPresupuestos.MultiSelect = False
        DgvPresupuestos.Name = "DgvPresupuestos"
        DgvPresupuestos.ReadOnly = True
        DgvPresupuestos.RowHeadersVisible = False
        DgvPresupuestos.RowHeadersWidth = 51
        DgvPresupuestos.RowTemplate.Height = 34
        DgvPresupuestos.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        DgvPresupuestos.Size = New Size(1083, 458)
        DgvPresupuestos.StandardTab = True
        DgvPresupuestos.TabIndex = 0

        '
        ' PnlBotones
        '
        PnlBotones.Controls.Add(FlpAcciones)
        PnlBotones.Controls.Add(BtnSalir)
        PnlBotones.Dock = DockStyle.Bottom
        PnlBotones.Location = New Point(0, 610)
        PnlBotones.Margin = New Padding(4)
        PnlBotones.Name = "PnlBotones"
        PnlBotones.Padding = New Padding(30, 15, 30, 25)
        PnlBotones.Size = New Size(1143, 90)
        PnlBotones.TabIndex = 1

        '
        ' FlpAcciones
        '
        FlpAcciones.Controls.Add(BtnCrearPresupuesto)
        FlpAcciones.Controls.Add(BtnVerPresupuesto)
        FlpAcciones.Controls.Add(BtnEliminarPresupuesto)
        FlpAcciones.Controls.Add(BtnRecargar)
        FlpAcciones.Dock = DockStyle.Fill
        FlpAcciones.Location = New Point(30, 15)
        FlpAcciones.Margin = New Padding(4)
        FlpAcciones.Name = "FlpAcciones"
        FlpAcciones.Size = New Size(908, 50)
        FlpAcciones.TabIndex = 0
        FlpAcciones.WrapContents = False

        '
        ' BtnCrearPresupuesto
        '
        BtnCrearPresupuesto.BackColor = Color.FromArgb(CByte(255), CByte(67), CByte(67))
        BtnCrearPresupuesto.Cursor = Cursors.Hand
        BtnCrearPresupuesto.FlatAppearance.BorderSize = 0
        BtnCrearPresupuesto.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(200), CByte(40), CByte(40))
        BtnCrearPresupuesto.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(230), CByte(52), CByte(52))
        BtnCrearPresupuesto.FlatStyle = FlatStyle.Flat
        BtnCrearPresupuesto.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        BtnCrearPresupuesto.ForeColor = Color.White
        BtnCrearPresupuesto.Location = New Point(0, 0)
        BtnCrearPresupuesto.Margin = New Padding(0, 0, 15, 0)
        BtnCrearPresupuesto.Name = "BtnCrearPresupuesto"
        BtnCrearPresupuesto.Size = New Size(175, 50)
        BtnCrearPresupuesto.TabIndex = 0
        BtnCrearPresupuesto.Text = "&Crear presupuesto"
        BtnCrearPresupuesto.UseVisualStyleBackColor = False

        '
        ' BtnVerPresupuesto
        '
        BtnVerPresupuesto.Cursor = Cursors.Hand
        BtnVerPresupuesto.FlatAppearance.BorderColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        BtnVerPresupuesto.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(245), CByte(245), CByte(245))
        BtnVerPresupuesto.FlatStyle = FlatStyle.Flat
        BtnVerPresupuesto.Font = New Font("Segoe UI", 9.5F)
        BtnVerPresupuesto.Location = New Point(190, 0)
        BtnVerPresupuesto.Margin = New Padding(0, 0, 15, 0)
        BtnVerPresupuesto.Name = "BtnVerPresupuesto"
        BtnVerPresupuesto.Size = New Size(175, 50)
        BtnVerPresupuesto.TabIndex = 1
        BtnVerPresupuesto.Text = "&Ver presupuesto"
        BtnVerPresupuesto.UseVisualStyleBackColor = True

        '
        ' BtnEliminarPresupuesto
        '
        BtnEliminarPresupuesto.Cursor = Cursors.Hand
        BtnEliminarPresupuesto.FlatAppearance.BorderColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        BtnEliminarPresupuesto.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(245), CByte(245), CByte(245))
        BtnEliminarPresupuesto.FlatStyle = FlatStyle.Flat
        BtnEliminarPresupuesto.Font = New Font("Segoe UI", 9.5F)
        BtnEliminarPresupuesto.Location = New Point(380, 0)
        BtnEliminarPresupuesto.Margin = New Padding(0, 0, 15, 0)
        BtnEliminarPresupuesto.Name = "BtnEliminarPresupuesto"
        BtnEliminarPresupuesto.Size = New Size(175, 50)
        BtnEliminarPresupuesto.TabIndex = 2
        BtnEliminarPresupuesto.Text = "&Eliminar presupuesto"
        BtnEliminarPresupuesto.UseVisualStyleBackColor = True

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
        BtnSalir.Location = New Point(938, 15)
        BtnSalir.Margin = New Padding(4)
        BtnSalir.Name = "BtnSalir"
        BtnSalir.Size = New Size(175, 50)
        BtnSalir.TabIndex = 1
        BtnSalir.Text = "&Salir"
        BtnSalir.UseVisualStyleBackColor = True

        '
        ' FrmPresupuestos
        '
        AutoScaleDimensions = New SizeF(120.0F, 120.0F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.White
        ClientSize = New Size(1143, 700)
        Controls.Add(PnlContenido)
        Controls.Add(PnlBotones)
        Controls.Add(PnlCabecera)
        Font = New Font("Segoe UI", 9.0F)
        Margin = New Padding(4)
        MinimumSize = New Size(900, 600)
        Name = "FrmPresupuestos"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Presupuestos"

        PnlCabecera.ResumeLayout(False)
        PnlCabecera.PerformLayout()
        PnlContenido.ResumeLayout(False)
        CType(DgvPresupuestos, ComponentModel.ISupportInitialize).EndInit()
        PnlBotones.ResumeLayout(False)
        FlpAcciones.ResumeLayout(False)
        ResumeLayout(False)

    End Sub

    Friend WithEvents PnlCabecera As Panel
    Friend WithEvents LblTitulo As Label
    Friend WithEvents LblSubtitulo As Label
    Friend WithEvents PnlContenido As Panel
    Friend WithEvents DgvPresupuestos As DataGridView
    Friend WithEvents PnlBotones As Panel
    Friend WithEvents FlpAcciones As FlowLayoutPanel
    Friend WithEvents BtnCrearPresupuesto As Button
    Friend WithEvents BtnVerPresupuesto As Button
    Friend WithEvents BtnEliminarPresupuesto As Button
    Friend WithEvents BtnRecargar As Button
    Friend WithEvents BtnSalir As Button

End Class

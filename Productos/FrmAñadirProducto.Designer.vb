<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmAñadirProducto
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
        LblNombre = New Label()
        TxtNombre = New TextBox()
        LblCantidad = New Label()
        NudCantidad = New NumericUpDown()
        LblPrecio = New Label()
        NudPrecio = New NumericUpDown()
        PnlBotones = New Panel()
        BtnAñadir = New Button()
        BtnVolver = New Button()
        PnlCabecera.SuspendLayout()
        PnlContenido.SuspendLayout()
        GbContenido.SuspendLayout()
        TlpDatos.SuspendLayout()
        CType(NudCantidad, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(NudPrecio, System.ComponentModel.ISupportInitialize).BeginInit()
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
        PnlCabecera.Size = New Size(800, 120)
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
        LblSubtitulo.TabIndex = 1
        LblSubtitulo.Text = "Alta de un producto en el catálogo"
        ' 
        ' LblTitulo
        ' 
        LblTitulo.AutoSize = True
        LblTitulo.BackColor = Color.Transparent
        LblTitulo.Font = New Font("Segoe UI Semibold", 20.0F, FontStyle.Bold)
        LblTitulo.ForeColor = Color.White
        LblTitulo.Location = New Point(27, 16)
        LblTitulo.Name = "LblTitulo"
        LblTitulo.TabIndex = 0
        LblTitulo.Text = "Nuevo producto"
        ' 
        ' PnlContenido
        ' 
        PnlContenido.Controls.Add(GbContenido)
        PnlContenido.Dock = DockStyle.Fill
        PnlContenido.Location = New Point(0, 120)
        PnlContenido.Margin = New Padding(3, 4, 3, 4)
        PnlContenido.Name = "PnlContenido"
        PnlContenido.Padding = New Padding(27, 32, 27, 11)
        PnlContenido.Size = New Size(800, 284)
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
        GbContenido.Size = New Size(746, 241)
        GbContenido.TabIndex = 0
        GbContenido.TabStop = False
        GbContenido.Text = "Datos del producto"
        ' 
        ' TlpDatos
        ' 
        TlpDatos.ColumnCount = 2
        TlpDatos.ColumnStyles.Add(New ColumnStyle())
        TlpDatos.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        TlpDatos.Controls.Add(LblNombre, 0, 0)
        TlpDatos.Controls.Add(TxtNombre, 1, 0)
        TlpDatos.Controls.Add(LblCantidad, 0, 1)
        TlpDatos.Controls.Add(NudCantidad, 1, 1)
        TlpDatos.Controls.Add(LblPrecio, 0, 2)
        TlpDatos.Controls.Add(NudPrecio, 1, 2)
        TlpDatos.Dock = DockStyle.Fill
        TlpDatos.Location = New Point(23, 54)
        TlpDatos.Margin = New Padding(3, 4, 3, 4)
        TlpDatos.Name = "TlpDatos"
        TlpDatos.Padding = New Padding(18, 16, 18, 16)
        TlpDatos.RowCount = 4
        TlpDatos.RowStyles.Add(New RowStyle())
        TlpDatos.RowStyles.Add(New RowStyle())
        TlpDatos.RowStyles.Add(New RowStyle())
        TlpDatos.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        TlpDatos.Size = New Size(700, 174)
        TlpDatos.TabIndex = 0
        ' 
        ' LblNombre
        ' 
        LblNombre.Anchor = AnchorStyles.Left
        LblNombre.AutoSize = True
        LblNombre.Font = New Font("Segoe UI", 10.0F)
        LblNombre.Margin = New Padding(0, 0, 14, 0)
        LblNombre.Name = "LblNombre"
        LblNombre.TabIndex = 0
        LblNombre.Text = "Nombre:"
        ' 
        ' TxtNombre
        ' 
        TxtNombre.Dock = DockStyle.Fill
        TxtNombre.Font = New Font("Segoe UI", 10.0F)
        TxtNombre.Margin = New Padding(0, 8, 18, 8)
        TxtNombre.MaxLength = 100
        TxtNombre.Name = "TxtNombre"
        TxtNombre.TabIndex = 1
        ' 
        ' LblCantidad
        ' 
        LblCantidad.Anchor = AnchorStyles.Left
        LblCantidad.AutoSize = True
        LblCantidad.Font = New Font("Segoe UI", 10.0F)
        LblCantidad.Margin = New Padding(0, 0, 14, 0)
        LblCantidad.Name = "LblCantidad"
        LblCantidad.TabIndex = 2
        LblCantidad.Text = "Existencias:"
        ' 
        ' NudCantidad
        ' 
        NudCantidad.Font = New Font("Segoe UI", 10.0F)
        NudCantidad.Margin = New Padding(0, 8, 18, 8)
        NudCantidad.Maximum = New Decimal(New Integer() {100000, 0, 0, 0})
        NudCantidad.Name = "NudCantidad"
        NudCantidad.Size = New Size(160, 30)
        NudCantidad.TabIndex = 3
        NudCantidad.TextAlign = HorizontalAlignment.Right
        NudCantidad.ThousandsSeparator = True
        ' 
        ' LblPrecio
        ' 
        LblPrecio.Anchor = AnchorStyles.Left
        LblPrecio.AutoSize = True
        LblPrecio.Font = New Font("Segoe UI", 10.0F)
        LblPrecio.Margin = New Padding(0, 0, 14, 0)
        LblPrecio.Name = "LblPrecio"
        LblPrecio.TabIndex = 4
        LblPrecio.Text = "Precio (€):"
        ' 
        ' NudPrecio
        ' 
        NudPrecio.DecimalPlaces = 2
        NudPrecio.Font = New Font("Segoe UI", 10.0F)
        NudPrecio.Increment = New Decimal(New Integer() {50, 0, 0, 131072})
        NudPrecio.Margin = New Padding(0, 8, 18, 8)
        NudPrecio.Maximum = New Decimal(New Integer() {100000, 0, 0, 0})
        NudPrecio.Name = "NudPrecio"
        NudPrecio.Size = New Size(160, 30)
        NudPrecio.TabIndex = 5
        NudPrecio.TextAlign = HorizontalAlignment.Right
        NudPrecio.ThousandsSeparator = True
        ' 
        ' PnlBotones
        ' 
        PnlBotones.Controls.Add(BtnAñadir)
        PnlBotones.Controls.Add(BtnVolver)
        PnlBotones.Dock = DockStyle.Bottom
        PnlBotones.Location = New Point(0, 404)
        PnlBotones.Margin = New Padding(3, 4, 3, 4)
        PnlBotones.Name = "PnlBotones"
        PnlBotones.Padding = New Padding(27, 16, 27, 27)
        PnlBotones.Size = New Size(800, 96)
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
        BtnAñadir.Size = New Size(175, 53)
        BtnAñadir.TabIndex = 0
        BtnAñadir.Text = "&Añadir producto"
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
        ' FrmAñadirProducto
        ' 
        AcceptButton = BtnAñadir
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        CancelButton = BtnVolver
        ClientSize = New Size(800, 500)
        Controls.Add(PnlContenido)
        Controls.Add(PnlCabecera)
        Controls.Add(PnlBotones)
        Margin = New Padding(3, 4, 3, 4)
        MinimumSize = New Size(700, 500)
        Name = "FrmAñadirProducto"
        StartPosition = FormStartPosition.CenterParent
        Text = "Añadir producto"
        PnlCabecera.ResumeLayout(False)
        PnlCabecera.PerformLayout()
        PnlContenido.ResumeLayout(False)
        GbContenido.ResumeLayout(False)
        TlpDatos.ResumeLayout(False)
        TlpDatos.PerformLayout()
        CType(NudCantidad, System.ComponentModel.ISupportInitialize).EndInit()
        CType(NudPrecio, System.ComponentModel.ISupportInitialize).EndInit()
        PnlBotones.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents PnlCabecera As Panel
    Friend WithEvents LblTitulo As Label
    Friend WithEvents LblSubtitulo As Label
    Friend WithEvents PnlContenido As Panel
    Friend WithEvents GbContenido As GroupBox
    Friend WithEvents TlpDatos As TableLayoutPanel
    Friend WithEvents LblNombre As Label
    Friend WithEvents TxtNombre As TextBox
    Friend WithEvents LblCantidad As Label
    Friend WithEvents NudCantidad As NumericUpDown
    Friend WithEvents LblPrecio As Label
    Friend WithEvents NudPrecio As NumericUpDown
    Friend WithEvents PnlBotones As Panel
    Friend WithEvents BtnAñadir As Button
    Friend WithEvents BtnVolver As Button

End Class
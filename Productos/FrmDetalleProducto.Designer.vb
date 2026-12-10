<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmDetalleProducto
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
        TxtCantidad = New TextBox()
        LblPrecio = New Label()
        TxtPrecio = New TextBox()
        PnlBotones = New Panel()
        BtnVolver = New Button()
        PnlCabecera.SuspendLayout()
        PnlContenido.SuspendLayout()
        GbContenido.SuspendLayout()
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
        LblSubtitulo.Size = New Size(145, 23)
        LblSubtitulo.TabIndex = 1
        LblSubtitulo.Text = "Detalles producto"
        ' 
        ' LblTitulo
        ' 
        LblTitulo.AutoSize = True
        LblTitulo.BackColor = Color.Transparent
        LblTitulo.Font = New Font("Segoe UI Semibold", 20.0F, FontStyle.Bold)
        LblTitulo.ForeColor = Color.White
        LblTitulo.Location = New Point(27, 16)
        LblTitulo.Name = "LblTitulo"
        LblTitulo.Size = New Size(161, 46)
        LblTitulo.TabIndex = 0
        LblTitulo.Text = "Producto"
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
        ' TlpDatos
        ' 
        TlpDatos.ColumnCount = 3
        TlpDatos.ColumnStyles.Add(New ColumnStyle())
        TlpDatos.ColumnStyles.Add(New ColumnStyle())
        TlpDatos.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        TlpDatos.Controls.Add(LblNombre, 0, 0)
        TlpDatos.Controls.Add(TxtNombre, 1, 0)
        TlpDatos.Controls.Add(LblCantidad, 0, 1)
        TlpDatos.Controls.Add(TxtCantidad, 1, 1)
        TlpDatos.Controls.Add(LblPrecio, 0, 2)
        TlpDatos.Controls.Add(TxtPrecio, 1, 2)
        TlpDatos.Dock = DockStyle.Fill
        TlpDatos.Location = New Point(23, 54)
        TlpDatos.Margin = New Padding(3, 4, 3, 4)
        TlpDatos.Name = "TlpDatos"
        TlpDatos.Padding = New Padding(18, 16, 18, 16)
        TlpDatos.RowCount = 4
        TlpDatos.RowStyles.Add(New RowStyle())
        TlpDatos.RowStyles.Add(New RowStyle())
        TlpDatos.RowStyles.Add(New RowStyle())
        TlpDatos.RowStyles.Add(New RowStyle(SizeType.Absolute, 20.0F))
        TlpDatos.Size = New Size(1043, 474)
        TlpDatos.TabIndex = 0
        ' 
        ' LblNombre
        ' 
        LblNombre.Anchor = AnchorStyles.Left
        LblNombre.AutoSize = True
        LblNombre.BackColor = Color.Transparent
        LblNombre.Font = New Font("Segoe UI", 10.0F)
        LblNombre.Location = New Point(18, 27)
        LblNombre.Margin = New Padding(0, 0, 14, 0)
        LblNombre.Name = "LblNombre"
        LblNombre.Size = New Size(77, 23)
        LblNombre.TabIndex = 0
        LblNombre.Text = "Nombre:"
        ' 
        ' TxtNombre
        ' 
        TxtNombre.BackColor = Color.White
        TlpDatos.SetColumnSpan(TxtNombre, 2)
        TxtNombre.Dock = DockStyle.Fill
        TxtNombre.Font = New Font("Segoe UI", 10.0F)
        TxtNombre.ForeColor = Color.Black
        TxtNombre.Location = New Point(127, 24)
        TxtNombre.Margin = New Padding(0, 8, 18, 8)
        TxtNombre.Name = "TxtNombre"
        TxtNombre.ReadOnly = True
        TxtNombre.Size = New Size(880, 30)
        TxtNombre.TabIndex = 1
        ' 
        ' LblCantidad
        ' 
        LblCantidad.Anchor = AnchorStyles.Left
        LblCantidad.AutoSize = True
        LblCantidad.BackColor = Color.Transparent
        LblCantidad.Font = New Font("Segoe UI", 10.0F)
        LblCantidad.Location = New Point(18, 73)
        LblCantidad.Margin = New Padding(0, 0, 14, 0)
        LblCantidad.Name = "LblCantidad"
        LblCantidad.Size = New Size(95, 23)
        LblCantidad.TabIndex = 2
        LblCantidad.Text = "Existencias:"
        ' 
        ' TxtCantidad
        ' 
        TxtCantidad.BackColor = Color.White
        TlpDatos.SetColumnSpan(TxtCantidad, 2)
        TxtCantidad.Dock = DockStyle.Fill
        TxtCantidad.Font = New Font("Segoe UI", 10.0F)
        TxtCantidad.ForeColor = Color.Black
        TxtCantidad.Location = New Point(127, 70)
        TxtCantidad.Margin = New Padding(0, 8, 18, 8)
        TxtCantidad.Name = "TxtCantidad"
        TxtCantidad.ReadOnly = True
        TxtCantidad.Size = New Size(880, 30)
        TxtCantidad.TabIndex = 3
        ' 
        ' LblPrecio
        ' 
        LblPrecio.Anchor = AnchorStyles.Left
        LblPrecio.AutoSize = True
        LblPrecio.BackColor = Color.Transparent
        LblPrecio.Font = New Font("Segoe UI", 10.0F)
        LblPrecio.Location = New Point(18, 119)
        LblPrecio.Margin = New Padding(0, 0, 14, 0)
        LblPrecio.Name = "LblPrecio"
        LblPrecio.Size = New Size(61, 23)
        LblPrecio.TabIndex = 4
        LblPrecio.Text = "Precio:"
        ' 
        ' TxtPrecio
        ' 
        TxtPrecio.BackColor = Color.White
        TlpDatos.SetColumnSpan(TxtPrecio, 2)
        TxtPrecio.Dock = DockStyle.Fill
        TxtPrecio.Font = New Font("Segoe UI", 10.0F)
        TxtPrecio.ForeColor = Color.Black
        TxtPrecio.Location = New Point(127, 116)
        TxtPrecio.Margin = New Padding(0, 8, 18, 8)
        TxtPrecio.Name = "TxtPrecio"
        TxtPrecio.ReadOnly = True
        TxtPrecio.Size = New Size(880, 30)
        TxtPrecio.TabIndex = 5
        ' 
        ' PnlBotones
        ' 
        PnlBotones.Controls.Add(BtnVolver)
        PnlBotones.Dock = DockStyle.Bottom
        PnlBotones.Location = New Point(0, 704)
        PnlBotones.Margin = New Padding(3, 4, 3, 4)
        PnlBotones.Name = "PnlBotones"
        PnlBotones.Padding = New Padding(27, 16, 27, 27)
        PnlBotones.Size = New Size(1143, 96)
        PnlBotones.TabIndex = 1
        ' 
        ' BtnVolver
        ' 
        BtnVolver.Cursor = Cursors.Hand
        BtnVolver.Dock = DockStyle.Right
        BtnVolver.FlatAppearance.BorderColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        BtnVolver.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(245), CByte(245), CByte(245))
        BtnVolver.FlatStyle = FlatStyle.Flat
        BtnVolver.Font = New Font("Segoe UI", 9.5F)
        BtnVolver.Location = New Point(956, 16)
        BtnVolver.Margin = New Padding(3, 4, 3, 4)
        BtnVolver.Name = "BtnVolver"
        BtnVolver.Size = New Size(160, 53)
        BtnVolver.TabIndex = 1
        BtnVolver.Text = "&Volver"
        BtnVolver.UseVisualStyleBackColor = True
        ' 
        ' FrmDetalleProducto
        ' 
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1143, 800)
        Controls.Add(PnlContenido)
        Controls.Add(PnlCabecera)
        Controls.Add(PnlBotones)
        Margin = New Padding(3, 4, 3, 4)
        MinimumSize = New Size(1026, 718)
        Name = "FrmDetalleProducto"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Detalle producto"
        PnlCabecera.ResumeLayout(False)
        PnlCabecera.PerformLayout()
        PnlContenido.ResumeLayout(False)
        GbContenido.ResumeLayout(False)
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
    Friend WithEvents LblNombre As Label
    Friend WithEvents TxtNombre As TextBox
    Friend WithEvents PnlBotones As Panel
    Friend WithEvents BtnVolver As Button
    Friend WithEvents TlpDatos As TableLayoutPanel
    Friend WithEvents LblCantidad As Label
    Friend WithEvents TxtCantidad As TextBox
    Friend WithEvents LblPrecio As Label
    Friend WithEvents TxtPrecio As TextBox

End Class
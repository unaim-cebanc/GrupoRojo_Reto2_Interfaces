<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmDetallePedido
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
        TlpDatos = New TableLayoutPanel()
        LblCliente = New Label()
        TxtCliente = New TextBox()
        LblFecha = New Label()
        TxtFecha = New TextBox()
        LblEstado = New Label()
        TxtEstado = New TextBox()
        LblValidez = New Label()
        TxtValidez = New TextBox()
        PnlBotones = New Panel()
        BtnVolver = New Button()
        BtnDocumento = New Button()
        PnlCabecera.SuspendLayout()
        PnlContenido.SuspendLayout()
        GbContenido.SuspendLayout()
        CType(DgvLineas, ComponentModel.ISupportInitialize).BeginInit()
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
        LblSubtitulo.Size = New Size(135, 23)
        LblSubtitulo.TabIndex = 1
        LblSubtitulo.Text = "Detalles del pedido"
        '
        ' LblTitulo
        '
        LblTitulo.AutoSize = True
        LblTitulo.BackColor = Color.Transparent
        LblTitulo.Font = New Font("Segoe UI Semibold", 20.0F, FontStyle.Bold)
        LblTitulo.ForeColor = Color.White
        LblTitulo.Location = New Point(27, 16)
        LblTitulo.Name = "LblTitulo"
        LblTitulo.Size = New Size(130, 46)
        LblTitulo.TabIndex = 0
        LblTitulo.Text = "Pedido"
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
        DgvLineas.AccessibleName = "Líneas del pedido"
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
        DgvLineas.Location = New Point(23, 245)
        DgvLineas.MultiSelect = False
        DgvLineas.Name = "DgvLineas"
        DgvLineas.ReadOnly = True
        DgvLineas.RowHeadersVisible = False
        DgvLineas.RowHeadersWidth = 51
        DgvLineas.RowTemplate.Height = 34
        DgvLineas.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        DgvLineas.Size = New Size(1043, 220)
        DgvLineas.StandardTab = True
        DgvLineas.TabIndex = 1
        '
        ' LblTotal
        '
        LblTotal.Dock = DockStyle.Bottom
        LblTotal.Font = New Font("Segoe UI Semibold", 11.0F, FontStyle.Bold)
        LblTotal.Location = New Point(23, 465)
        LblTotal.Name = "LblTotal"
        LblTotal.Size = New Size(1043, 63)
        LblTotal.TabIndex = 2
        LblTotal.Text = "Total: 0,00 €"
        LblTotal.TextAlign = ContentAlignment.MiddleRight
        '
        ' TlpDatos
        '
        TlpDatos.AutoSize = True
        TlpDatos.ColumnCount = 2
        TlpDatos.ColumnStyles.Add(New ColumnStyle())
        TlpDatos.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        TlpDatos.Controls.Add(LblCliente, 0, 0)
        TlpDatos.Controls.Add(TxtCliente, 1, 0)
        TlpDatos.Controls.Add(LblFecha, 0, 1)
        TlpDatos.Controls.Add(TxtFecha, 1, 1)
        TlpDatos.Controls.Add(LblEstado, 0, 2)
        TlpDatos.Controls.Add(TxtEstado, 1, 2)
        TlpDatos.Controls.Add(LblValidez, 0, 3)
        TlpDatos.Controls.Add(TxtValidez, 1, 3)
        TlpDatos.Dock = DockStyle.Top
        TlpDatos.Location = New Point(23, 54)
        TlpDatos.Margin = New Padding(3, 4, 3, 4)
        TlpDatos.Name = "TlpDatos"
        TlpDatos.Padding = New Padding(18, 16, 18, 16)
        TlpDatos.RowCount = 4
        TlpDatos.RowStyles.Add(New RowStyle())
        TlpDatos.RowStyles.Add(New RowStyle())
        TlpDatos.RowStyles.Add(New RowStyle())
        TlpDatos.RowStyles.Add(New RowStyle())
        TlpDatos.Size = New Size(1043, 191)
        TlpDatos.TabIndex = 0
        '
        ' LblCliente
        '
        LblCliente.Anchor = AnchorStyles.Left
        LblCliente.AutoSize = True
        LblCliente.BackColor = Color.Transparent
        LblCliente.Font = New Font("Segoe UI", 10.0F)
        LblCliente.Margin = New Padding(0, 0, 14, 0)
        LblCliente.Name = "LblCliente"
        LblCliente.TabIndex = 0
        LblCliente.Text = "Cliente:"
        '
        ' TxtCliente
        '
        TxtCliente.BackColor = Color.White
        TxtCliente.Dock = DockStyle.Fill
        TxtCliente.Font = New Font("Segoe UI", 10.0F)
        TxtCliente.Margin = New Padding(0, 8, 18, 8)
        TxtCliente.Name = "TxtCliente"
        TxtCliente.ReadOnly = True
        TxtCliente.TabIndex = 1
        '
        ' LblFecha
        '
        LblFecha.Anchor = AnchorStyles.Left
        LblFecha.AutoSize = True
        LblFecha.BackColor = Color.Transparent
        LblFecha.Font = New Font("Segoe UI", 10.0F)
        LblFecha.Margin = New Padding(0, 0, 14, 0)
        LblFecha.Name = "LblFecha"
        LblFecha.TabIndex = 2
        LblFecha.Text = "Fecha:"
        '
        ' TxtFecha
        '
        TxtFecha.BackColor = Color.White
        TxtFecha.Dock = DockStyle.Fill
        TxtFecha.Font = New Font("Segoe UI", 10.0F)
        TxtFecha.Margin = New Padding(0, 8, 18, 8)
        TxtFecha.Name = "TxtFecha"
        TxtFecha.ReadOnly = True
        TxtFecha.TabIndex = 3
        '
        ' LblEstado
        '
        LblEstado.Anchor = AnchorStyles.Left
        LblEstado.AutoSize = True
        LblEstado.BackColor = Color.Transparent
        LblEstado.Font = New Font("Segoe UI", 10.0F)
        LblEstado.Margin = New Padding(0, 0, 14, 0)
        LblEstado.Name = "LblEstado"
        LblEstado.TabIndex = 4
        LblEstado.Text = "Estado:"
        '
        ' TxtEstado
        '
        TxtEstado.BackColor = Color.White
        TxtEstado.Dock = DockStyle.Fill
        TxtEstado.Font = New Font("Segoe UI", 10.0F)
        TxtEstado.Margin = New Padding(0, 8, 18, 8)
        TxtEstado.Name = "TxtEstado"
        TxtEstado.ReadOnly = True
        TxtEstado.TabIndex = 5
        '
        ' LblValidez
        '
        LblValidez.Anchor = AnchorStyles.Left
        LblValidez.AutoSize = True
        LblValidez.BackColor = Color.Transparent
        LblValidez.Font = New Font("Segoe UI", 10.0F)
        LblValidez.Margin = New Padding(0, 0, 14, 0)
        LblValidez.Name = "LblValidez"
        LblValidez.TabIndex = 6
        LblValidez.Text = "Válido hasta:"
        '
        ' TxtValidez
        '
        TxtValidez.BackColor = Color.White
        TxtValidez.Dock = DockStyle.Fill
        TxtValidez.Font = New Font("Segoe UI", 10.0F)
        TxtValidez.Margin = New Padding(0, 8, 18, 8)
        TxtValidez.Name = "TxtValidez"
        TxtValidez.ReadOnly = True
        TxtValidez.TabIndex = 7
        '
        ' PnlBotones
        '
        PnlBotones.Controls.Add(BtnDocumento)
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
        ' BtnDocumento
        '
        BtnDocumento.Cursor = Cursors.Hand
        BtnDocumento.Dock = DockStyle.Left
        BtnDocumento.FlatAppearance.BorderColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        BtnDocumento.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(245), CByte(245), CByte(245))
        BtnDocumento.FlatStyle = FlatStyle.Flat
        BtnDocumento.Font = New Font("Segoe UI", 9.5F)
        BtnDocumento.Name = "BtnDocumento"
        BtnDocumento.Size = New Size(200, 53)
        BtnDocumento.TabIndex = 0
        BtnDocumento.Text = "&Documento del pedido"
        BtnDocumento.UseVisualStyleBackColor = True
        '
        ' FrmDetallePedido
        '
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1143, 800)
        Controls.Add(PnlContenido)
        Controls.Add(PnlCabecera)
        Controls.Add(PnlBotones)
        Margin = New Padding(3, 4, 3, 4)
        MinimumSize = New Size(1026, 718)
        Name = "FrmDetallePedido"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Detalle pedido"
        PnlCabecera.ResumeLayout(False)
        PnlCabecera.PerformLayout()
        PnlContenido.ResumeLayout(False)
        GbContenido.ResumeLayout(False)
        GbContenido.PerformLayout()
        CType(DgvLineas, ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents TlpDatos As TableLayoutPanel
    Friend WithEvents LblCliente As Label
    Friend WithEvents TxtCliente As TextBox
    Friend WithEvents LblFecha As Label
    Friend WithEvents TxtFecha As TextBox
    Friend WithEvents LblEstado As Label
    Friend WithEvents TxtEstado As TextBox
    Friend WithEvents LblValidez As Label
    Friend WithEvents TxtValidez As TextBox
    Friend WithEvents PnlBotones As Panel
    Friend WithEvents BtnVolver As Button
    Friend WithEvents BtnDocumento As Button

End Class

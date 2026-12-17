<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmDetallePresupuesto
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
        LblTitulo = New Label()
        PnlContenido = New Panel()
        TlpDatos = New TableLayoutPanel()
        LblClienteCap = New Label()
        TxtCliente = New TextBox()
        LblFechaCap = New Label()
        TxtFecha = New TextBox()
        LblEstadoCap = New Label()
        TxtEstado = New TextBox()
        LblValidezCap = New Label()
        TxtValidez = New TextBox()
        DgvLineas = New DataGridView()
        LblTotal = New Label()
        PnlBotones = New Panel()
        BtnDocumento = New Button()
        PnlHuecoBotones = New Panel()
        BtnVolver = New Button()
        BtnCancelar = New Button()
        BtnConfirmar = New Button()
        BtnGuardar = New Button()

        PnlCabecera.SuspendLayout()
        PnlContenido.SuspendLayout()
        TlpDatos.SuspendLayout()
        CType(DgvLineas, ComponentModel.ISupportInitialize).BeginInit()
        PnlBotones.SuspendLayout()
        SuspendLayout()

        '
        ' PnlCabecera
        '
        PnlCabecera.BackColor = Color.FromArgb(CByte(255), CByte(67), CByte(67))
        PnlCabecera.Controls.Add(LblTitulo)
        PnlCabecera.Dock = DockStyle.Top
        PnlCabecera.Location = New Point(0, 0)
        PnlCabecera.Margin = New Padding(3, 4, 3, 4)
        PnlCabecera.Name = "PnlCabecera"
        PnlCabecera.Size = New Size(900, 90)
        PnlCabecera.TabIndex = 0

        '
        ' LblTitulo
        '
        LblTitulo.AutoSize = True
        LblTitulo.BackColor = Color.Transparent
        LblTitulo.Font = New Font("Segoe UI Semibold", 18.0F, FontStyle.Bold)
        LblTitulo.ForeColor = Color.White
        LblTitulo.Location = New Point(27, 24)
        LblTitulo.Name = "LblTitulo"
        LblTitulo.Size = New Size(220, 41)
        LblTitulo.TabIndex = 0
        LblTitulo.Text = "Presupuesto"

        '
        ' PnlContenido
        '
        PnlContenido.Controls.Add(DgvLineas)
        PnlContenido.Controls.Add(LblTotal)
        PnlContenido.Controls.Add(TlpDatos)
        PnlContenido.Dock = DockStyle.Fill
        PnlContenido.Location = New Point(0, 90)
        PnlContenido.Margin = New Padding(3, 4, 3, 4)
        PnlContenido.Name = "PnlContenido"
        PnlContenido.Padding = New Padding(27, 20, 27, 11)
        PnlContenido.Size = New Size(900, 450)
        PnlContenido.TabIndex = 1

        '
        ' TlpDatos
        '
        TlpDatos.AutoSize = True
        TlpDatos.ColumnCount = 4
        TlpDatos.ColumnStyles.Add(New ColumnStyle())
        TlpDatos.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        TlpDatos.ColumnStyles.Add(New ColumnStyle())
        TlpDatos.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        TlpDatos.Controls.Add(LblClienteCap, 0, 0)
        TlpDatos.Controls.Add(TxtCliente, 1, 0)
        TlpDatos.Controls.Add(LblEstadoCap, 2, 0)
        TlpDatos.Controls.Add(TxtEstado, 3, 0)
        TlpDatos.Controls.Add(LblFechaCap, 0, 1)
        TlpDatos.Controls.Add(TxtFecha, 1, 1)
        TlpDatos.Controls.Add(LblValidezCap, 2, 1)
        TlpDatos.Controls.Add(TxtValidez, 3, 1)
        TlpDatos.Dock = DockStyle.Top
        TlpDatos.Location = New Point(27, 20)
        TlpDatos.Name = "TlpDatos"
        TlpDatos.Padding = New Padding(0, 0, 0, 16)
        TlpDatos.RowCount = 2
        TlpDatos.RowStyles.Add(New RowStyle())
        TlpDatos.RowStyles.Add(New RowStyle())
        TlpDatos.Size = New Size(846, 110)
        TlpDatos.TabIndex = 0

        '
        ' LblClienteCap
        '
        LblClienteCap.Anchor = AnchorStyles.Left
        LblClienteCap.AutoSize = True
        LblClienteCap.Font = New Font("Segoe UI Semibold", 10.0F, FontStyle.Bold)
        LblClienteCap.Margin = New Padding(0, 0, 14, 10)
        LblClienteCap.Name = "LblClienteCap"
        LblClienteCap.TabIndex = 0
        LblClienteCap.Text = "Cliente:"

        '
        ' TxtCliente
        '
        TxtCliente.Dock = DockStyle.Fill
        TxtCliente.Font = New Font("Segoe UI", 10.0F)
        TxtCliente.Margin = New Padding(0, 0, 18, 10)
        TxtCliente.Name = "TxtCliente"
        TxtCliente.ReadOnly = True
        TxtCliente.TabIndex = 1

        '
        ' LblEstadoCap
        '
        LblEstadoCap.Anchor = AnchorStyles.Left
        LblEstadoCap.AutoSize = True
        LblEstadoCap.Font = New Font("Segoe UI Semibold", 10.0F, FontStyle.Bold)
        LblEstadoCap.Margin = New Padding(0, 0, 14, 10)
        LblEstadoCap.Name = "LblEstadoCap"
        LblEstadoCap.TabIndex = 2
        LblEstadoCap.Text = "Estado:"

        '
        ' TxtEstado
        '
        TxtEstado.Dock = DockStyle.Fill
        TxtEstado.Font = New Font("Segoe UI", 10.0F)
        TxtEstado.Margin = New Padding(0, 0, 0, 10)
        TxtEstado.Name = "TxtEstado"
        TxtEstado.ReadOnly = True
        TxtEstado.TabIndex = 3

        '
        ' LblFechaCap
        '
        LblFechaCap.Anchor = AnchorStyles.Left
        LblFechaCap.AutoSize = True
        LblFechaCap.Font = New Font("Segoe UI Semibold", 10.0F, FontStyle.Bold)
        LblFechaCap.Margin = New Padding(0, 0, 14, 0)
        LblFechaCap.Name = "LblFechaCap"
        LblFechaCap.TabIndex = 4
        LblFechaCap.Text = "Fecha:"

        '
        ' TxtFecha
        '
        TxtFecha.Dock = DockStyle.Fill
        TxtFecha.Font = New Font("Segoe UI", 10.0F)
        TxtFecha.Margin = New Padding(0, 0, 18, 0)
        TxtFecha.Name = "TxtFecha"
        TxtFecha.ReadOnly = True
        TxtFecha.TabIndex = 5

        '
        ' LblValidezCap
        '
        LblValidezCap.Anchor = AnchorStyles.Left
        LblValidezCap.AutoSize = True
        LblValidezCap.Font = New Font("Segoe UI Semibold", 10.0F, FontStyle.Bold)
        LblValidezCap.Margin = New Padding(0, 0, 14, 0)
        LblValidezCap.Name = "LblValidezCap"
        LblValidezCap.TabIndex = 6
        LblValidezCap.Text = "Válido hasta:"

        '
        ' TxtValidez
        '
        TxtValidez.Dock = DockStyle.Fill
        TxtValidez.Font = New Font("Segoe UI", 10.0F)
        TxtValidez.Margin = New Padding(0, 0, 0, 0)
        TxtValidez.Name = "TxtValidez"
        TxtValidez.ReadOnly = True
        TxtValidez.TabIndex = 7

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
        DgvLineas.TabIndex = 1

        '
        ' LblTotal
        '
        LblTotal.Dock = DockStyle.Bottom
        LblTotal.Font = New Font("Segoe UI Semibold", 11.0F, FontStyle.Bold)
        LblTotal.Name = "LblTotal"
        LblTotal.Size = New Size(846, 40)
        LblTotal.TabIndex = 2
        LblTotal.Text = "Total: 0,00 €"
        LblTotal.TextAlign = ContentAlignment.MiddleRight

        '
        ' PnlBotones
        '
        PnlBotones.Controls.Add(BtnGuardar)
        PnlBotones.Controls.Add(BtnConfirmar)
        PnlBotones.Controls.Add(BtnCancelar)
        PnlBotones.Controls.Add(BtnDocumento)
        PnlBotones.Controls.Add(PnlHuecoBotones)
        PnlBotones.Controls.Add(BtnVolver)
        PnlBotones.Dock = DockStyle.Bottom
        PnlBotones.Location = New Point(0, 540)
        PnlBotones.Margin = New Padding(3, 4, 3, 4)
        PnlBotones.Name = "PnlBotones"
        PnlBotones.Padding = New Padding(27, 14, 27, 20)
        PnlBotones.Size = New Size(900, 76)
        PnlBotones.TabIndex = 2

        '
        ' BtnGuardar
        '
        BtnGuardar.Cursor = Cursors.Hand
        BtnGuardar.Dock = DockStyle.Left
        BtnGuardar.FlatAppearance.BorderColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        BtnGuardar.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(245), CByte(245), CByte(245))
        BtnGuardar.FlatStyle = FlatStyle.Flat
        BtnGuardar.Font = New Font("Segoe UI", 9.5F)
        BtnGuardar.Name = "BtnGuardar"
        BtnGuardar.Size = New Size(150, 42)
        BtnGuardar.TabIndex = 1
        BtnGuardar.Text = "&Guardar cambios"
        BtnGuardar.UseVisualStyleBackColor = True

        '
        ' BtnConfirmar
        '
        BtnConfirmar.Cursor = Cursors.Hand
        BtnConfirmar.Dock = DockStyle.Left
        BtnConfirmar.FlatAppearance.BorderColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        BtnConfirmar.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(245), CByte(245), CByte(245))
        BtnConfirmar.FlatStyle = FlatStyle.Flat
        BtnConfirmar.Font = New Font("Segoe UI", 9.5F)
        BtnConfirmar.Name = "BtnConfirmar"
        BtnConfirmar.Size = New Size(150, 42)
        BtnConfirmar.TabIndex = 2
        BtnConfirmar.Text = "C&onfirmar pedido"
        BtnConfirmar.UseVisualStyleBackColor = True

        '
        ' BtnCancelar
        '
        BtnCancelar.Cursor = Cursors.Hand
        BtnCancelar.Dock = DockStyle.Left
        BtnCancelar.FlatAppearance.BorderColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        BtnCancelar.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(245), CByte(245), CByte(245))
        BtnCancelar.FlatStyle = FlatStyle.Flat
        BtnCancelar.Font = New Font("Segoe UI", 9.5F)
        BtnCancelar.Name = "BtnCancelar"
        BtnCancelar.Size = New Size(150, 42)
        BtnCancelar.TabIndex = 3
        BtnCancelar.Text = "Ca&ncelar"
        BtnCancelar.UseVisualStyleBackColor = True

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
        BtnVolver.Size = New Size(140, 42)
        BtnVolver.TabIndex = 0
        BtnVolver.Text = "&Cerrar"
        BtnVolver.UseVisualStyleBackColor = True
        '
        ' BtnDocumento
        '
        BtnDocumento.Cursor = Cursors.Hand
        BtnDocumento.Dock = DockStyle.Right
        BtnDocumento.FlatAppearance.BorderColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        BtnDocumento.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(245), CByte(245), CByte(245))
        BtnDocumento.FlatStyle = FlatStyle.Flat
        BtnDocumento.Font = New Font("Segoe UI", 9.5F)
        BtnDocumento.Name = "BtnDocumento"
        BtnDocumento.Size = New Size(150, 42)
        BtnDocumento.TabIndex = 4
        BtnDocumento.Text = "&Documento"
        BtnDocumento.UseVisualStyleBackColor = True
        '
        ' PnlHuecoBotones
        '
        PnlHuecoBotones.Dock = DockStyle.Right
        PnlHuecoBotones.Name = "PnlHuecoBotones"
        PnlHuecoBotones.Size = New Size(10, 42)
        PnlHuecoBotones.TabStop = False

        '
        ' FrmDetallePresupuesto
        '
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(900, 616)
        Controls.Add(PnlContenido)
        Controls.Add(PnlCabecera)
        Controls.Add(PnlBotones)
        Margin = New Padding(3, 4, 3, 4)
        MinimumSize = New Size(760, 520)
        Name = "FrmDetallePresupuesto"
        StartPosition = FormStartPosition.CenterParent
        Text = "Detalles presupuesto"

        PnlCabecera.ResumeLayout(False)
        PnlCabecera.PerformLayout()
        PnlContenido.ResumeLayout(False)
        PnlContenido.PerformLayout()
        TlpDatos.ResumeLayout(False)
        TlpDatos.PerformLayout()
        CType(DgvLineas, ComponentModel.ISupportInitialize).EndInit()
        PnlBotones.ResumeLayout(False)
        ResumeLayout(False)

    End Sub

    Friend WithEvents PnlCabecera As Panel
    Friend WithEvents LblTitulo As Label
    Friend WithEvents PnlContenido As Panel
    Friend WithEvents TlpDatos As TableLayoutPanel
    Friend WithEvents LblClienteCap As Label
    Friend WithEvents TxtCliente As TextBox
    Friend WithEvents LblFechaCap As Label
    Friend WithEvents TxtFecha As TextBox
    Friend WithEvents LblEstadoCap As Label
    Friend WithEvents TxtEstado As TextBox
    Friend WithEvents LblValidezCap As Label
    Friend WithEvents TxtValidez As TextBox
    Friend WithEvents DgvLineas As DataGridView
    Friend WithEvents LblTotal As Label
    Friend WithEvents PnlBotones As Panel
    Friend WithEvents BtnVolver As Button
    Friend WithEvents BtnGuardar As Button
    Friend WithEvents BtnConfirmar As Button
    Friend WithEvents BtnCancelar As Button
    Friend WithEvents BtnDocumento As Button
    Friend WithEvents PnlHuecoBotones As Panel

End Class
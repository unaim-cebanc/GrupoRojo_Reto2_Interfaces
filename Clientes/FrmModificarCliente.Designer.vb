<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmModificarCliente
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
        PnlCabecera = New Panel()
        LblTitulo = New Label()
        LblSubtitulo = New Label()
        PnlContenido = New Panel()
        TlpDatos = New TableLayoutPanel()
        LblNombre = New Label()
        TxtNombre = New TextBox()
        LblContacto = New Label()
        TxtContacto = New TextBox()
        LblCorreo = New Label()
        TxtCorreo = New TextBox()
        LblTelefono = New Label()
        TxtTelefono = New TextBox()
        LblDireccion = New Label()
        LblCalle = New Label()
        TxtCalle = New TextBox()
        LblCodigoPostal = New Label()
        TxtCodigoPostal = New TextBox()
        LblCiudadProvincia = New Label()
        TxtCiudadProvincia = New TextBox()
        PnlBotones = New Panel()
        BtnGuardar = New Button()
        BtnVolver = New Button()
        PnlCabecera.SuspendLayout()
        PnlContenido.SuspendLayout()
        TlpDatos.SuspendLayout()
        PnlBotones.SuspendLayout()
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
        PnlCabecera.TabIndex = 0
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
        LblTitulo.Text = "Editar Cliente"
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
        LblSubtitulo.Text = "Modifca los datos de un cliente"
        '
        ' PnlContenido
        '
        PnlContenido.Controls.Add(TlpDatos)
        PnlContenido.Padding = New Padding(12, 12, 12, 12)
        PnlContenido.Dock = DockStyle.Fill
        PnlContenido.Name = "PnlContenido"
        PnlContenido.TabIndex = 1
        '
        ' TlpDatos
        '
        TlpDatos.Name = "TlpDatos"
        TlpDatos.Dock = DockStyle.Fill
        TlpDatos.Padding = New Padding(12, 12, 12, 12)
        TlpDatos.ColumnCount = 3
        TlpDatos.ColumnStyles.Add(New ColumnStyle())
        TlpDatos.ColumnStyles.Add(New ColumnStyle())
        TlpDatos.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        TlpDatos.RowCount = 9
        TlpDatos.RowStyles.Add(New RowStyle())
        TlpDatos.RowStyles.Add(New RowStyle())
        TlpDatos.RowStyles.Add(New RowStyle())
        TlpDatos.RowStyles.Add(New RowStyle())
        TlpDatos.RowStyles.Add(New RowStyle())
        TlpDatos.RowStyles.Add(New RowStyle())
        TlpDatos.RowStyles.Add(New RowStyle())
        TlpDatos.RowStyles.Add(New RowStyle())
        TlpDatos.RowStyles.Add(New RowStyle())
        TlpDatos.Controls.Add(LblNombre, 0, 0)
        TlpDatos.Controls.Add(TxtNombre, 1, 0)
        TlpDatos.Controls.Add(LblContacto, 0, 1)
        TlpDatos.Controls.Add(TxtContacto, 1, 1)
        TlpDatos.Controls.Add(LblCorreo, 0, 2)
        TlpDatos.Controls.Add(TxtCorreo, 1, 2)
        TlpDatos.Controls.Add(LblTelefono, 0, 3)
        TlpDatos.Controls.Add(TxtTelefono, 1, 3)
        TlpDatos.Controls.Add(LblDireccion, 0, 4)
        TlpDatos.Controls.Add(LblCalle, 1, 5)
        TlpDatos.Controls.Add(TxtCalle, 2, 5)
        TlpDatos.Controls.Add(LblCodigoPostal, 1, 6)
        TlpDatos.Controls.Add(TxtCodigoPostal, 2, 6)
        TlpDatos.Controls.Add(LblCiudadProvincia, 1, 7)
        TlpDatos.Controls.Add(TxtCiudadProvincia, 2, 7)
        ' 
        ' LblNombre
        ' 
        LblNombre.Name = "LblNombre"
        LblNombre.Text = "Nombre:"
        LblNombre.Font = New Font("Segoe UI", 10.0F)
        LblNombre.BackColor = Color.Transparent
        LblNombre.Anchor = AnchorStyles.Left
        LblNombre.Margin = New Padding(12, 12, 12, 12)
        LblNombre.AutoSize = True
        ' 
        ' TxtNombre
        ' 
        TxtNombre.Name = "TxtNombre"
        TxtNombre.Dock = DockStyle.Fill
        TlpDatos.SetColumnSpan(TxtNombre, 2)
        TxtNombre.Font = New Font("Segoe UI", 10.0F)
        TxtNombre.Margin = New Padding(12, 12, 12, 12)
        TxtNombre.TabIndex = 0
        ' 
        ' LblContacto
        ' 
        LblContacto.Anchor = AnchorStyles.Left
        LblContacto.AutoSize = True
        LblContacto.BackColor = Color.Transparent
        LblContacto.Font = New Font("Segoe UI", 10.0F)
        LblContacto.Margin = New Padding(12, 12, 12, 12)
        LblContacto.Name = "LblContacto"
        LblContacto.Text = "Contacto:"
        ' 
        ' TxtContacto
        ' 
        TxtContacto.Dock = DockStyle.Fill
        TlpDatos.SetColumnSpan(TxtContacto, 2)
        TxtContacto.Font = New Font("Segoe UI", 10.0F)
        TxtContacto.Margin = New Padding(12, 12, 12, 12)
        TxtContacto.Name = "TxtContacto"
        TxtContacto.TabIndex = 1
        ' 
        ' LblCorreo
        ' 
        LblCorreo.Anchor = AnchorStyles.Left
        LblCorreo.AutoSize = True
        LblCorreo.BackColor = Color.Transparent
        LblCorreo.Font = New Font("Segoe UI", 10.0F)
        LblCorreo.Margin = New Padding(12, 12, 12, 12)
        LblCorreo.Name = "LblCorreo"
        LblCorreo.Text = "Correo:"
        ' 
        ' TxtCorreo
        ' 
        TlpDatos.SetColumnSpan(TxtCorreo, 2)
        TxtCorreo.Dock = DockStyle.Fill
        TxtCorreo.Font = New Font("Segoe UI", 10.0F)
        TxtCorreo.Margin = New Padding(12, 12, 12, 12)
        TxtCorreo.Name = "TxtCorreo"
        TxtCorreo.TabIndex = 2
        ' 
        ' LblTelefono
        ' 
        LblTelefono.Anchor = AnchorStyles.Left
        LblTelefono.AutoSize = True
        LblTelefono.BackColor = Color.Transparent
        LblTelefono.Font = New Font("Segoe UI", 10.0F)
        LblTelefono.Margin = New Padding(12, 12, 12, 12)
        LblTelefono.Name = "LblTelefono"
        LblTelefono.Text = "Teléfono:"
        ' 
        ' TxtTelefono
        ' 
        TlpDatos.SetColumnSpan(TxtTelefono, 2)
        TxtTelefono.Dock = DockStyle.Fill
        TxtTelefono.Font = New Font("Segoe UI", 10.0F)
        TxtTelefono.Margin = New Padding(12, 12, 12, 12)
        TxtTelefono.Name = "TxtTelefono"
        TxtTelefono.TabIndex = 3
        ' 
        ' LblDireccion
        ' 
        LblDireccion.Anchor = AnchorStyles.Left
        LblDireccion.AutoSize = True
        LblDireccion.BackColor = Color.Transparent
        TlpDatos.SetColumnSpan(LblDireccion, 3)
        LblDireccion.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        LblDireccion.Margin = New Padding(12, 12, 12, 12)
        LblDireccion.Name = "LblDireccion"
        LblDireccion.Text = "Dirección:"
        ' 
        ' LblCalle
        ' 
        LblCalle.Anchor = AnchorStyles.Left
        LblCalle.AutoSize = True
        LblCalle.BackColor = Color.Transparent
        LblCalle.Font = New Font("Segoe UI", 10.0F)
        LblCalle.Margin = New Padding(12, 12, 12, 12)
        LblCalle.Name = "LblCalle"
        LblCalle.Text = "Calle:"
        ' 
        ' TxtCalle
        ' 
        TxtCalle.Dock = DockStyle.Fill
        TxtCalle.Font = New Font("Segoe UI", 10.0F)
        TxtCalle.Margin = New Padding(12, 12, 12, 12)
        TxtCalle.Name = "TxtCalle"
        TxtCalle.TabIndex = 4
        ' 
        ' LblCodigoPostal
        ' 
        LblCodigoPostal.Anchor = AnchorStyles.Left
        LblCodigoPostal.AutoSize = True
        LblCodigoPostal.BackColor = Color.Transparent
        LblCodigoPostal.Font = New Font("Segoe UI", 10.0F)
        LblCodigoPostal.Margin = New Padding(12, 12, 12, 12)
        LblCodigoPostal.Name = "LblCodigoPostal"
        LblCodigoPostal.Text = "Código Postal:"
        ' 
        ' TxtCodigoPostal
        ' 
        TxtCodigoPostal.Dock = DockStyle.Fill
        TxtCodigoPostal.Font = New Font("Segoe UI", 10.0F)
        TxtCodigoPostal.Margin = New Padding(12, 12, 12, 12)
        TxtCodigoPostal.Name = "TxtCodigoPostal"
        TxtCodigoPostal.TabIndex = 5
        ' 
        ' LblCiudadProvincia
        ' 
        LblCiudadProvincia.Anchor = AnchorStyles.Left
        LblCiudadProvincia.AutoSize = True
        LblCiudadProvincia.BackColor = Color.Transparent
        LblCiudadProvincia.Font = New Font("Segoe UI", 10.0F)
        LblCiudadProvincia.Margin = New Padding(12, 12, 12, 12)
        LblCiudadProvincia.Name = "LblCiudadProvincia"
        LblCiudadProvincia.Text = "Ciudad/Provincia:"
        ' 
        ' TxtCiudadProvincia
        ' 
        TxtCiudadProvincia.Dock = DockStyle.Fill
        TxtCiudadProvincia.Font = New Font("Segoe UI", 10.0F)
        TxtCiudadProvincia.Margin = New Padding(12, 12, 12, 12)
        TxtCiudadProvincia.Name = "TxtCiudadProvincia"
        TxtCiudadProvincia.TabIndex = 6
        '
        ' PnlBotones
        '
        PnlBotones.Controls.Add(BtnGuardar)
        PnlBotones.Controls.Add(BtnVolver)
        PnlBotones.Dock = DockStyle.Bottom
        PnlBotones.Name = "PnlBotones"
        PnlBotones.Padding = New Padding(12, 12, 12, 12)
        PnlBotones.Size = New Size(980, 72)
        PnlBotones.TabIndex = 0
        '
        ' BtnGuardar
        '
        BtnGuardar.BackColor = Color.FromArgb(255, 67, 67)
        BtnGuardar.Cursor = Cursors.Hand
        BtnGuardar.Dock = DockStyle.Left
        BtnGuardar.ForeColor = Color.White
        BtnGuardar.FlatAppearance.MouseDownBackColor = Color.FromArgb(200, 40, 40)
        BtnGuardar.FlatAppearance.MouseOverBackColor = Color.FromArgb(230, 52, 52)
        BtnGuardar.FlatAppearance.BorderSize = 0
        BtnGuardar.FlatStyle = FlatStyle.Flat
        BtnGuardar.Font = New Font("Segoe UI Semibold", 9.5F)
        BtnGuardar.Name = "BtnAñadir"
        BtnGuardar.Size = New Size(140, 40)
        BtnGuardar.TabIndex = 0
        BtnGuardar.Text = "&Guardar"
        BtnGuardar.UseVisualStyleBackColor = True
        '
        ' BtnVolver
        '
        BtnVolver.Cursor = Cursors.Hand
        BtnVolver.Dock = DockStyle.Right
        BtnVolver.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 200)
        BtnVolver.FlatAppearance.MouseOverBackColor = Color.FromArgb(245, 245, 245)
        BtnVolver.FlatStyle = FlatStyle.Flat
        BtnVolver.Font = New Font("Segoe UI", 9.5F)
        BtnVolver.Name = "BtnVolver"
        BtnVolver.Size = New Size(140, 40)
        BtnVolver.TabIndex = 1
        BtnVolver.Text = "&Volver"
        BtnVolver.UseVisualStyleBackColor = True
        '
        ' FrmClientes
        '
        AutoScaleDimensions = New SizeF(96.0F, 96.0F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.White
        ClientSize = New Size(980, 620)
        Controls.Add(PnlContenido)
        Controls.Add(PnlBotones)
        Controls.Add(PnlCabecera)
        Font = New Font("Segoe UI", 9.0F)
        MinimumSize = New Size(880, 520)
        Name = "FrmModificarCliente"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Editar Cliente"
        PnlCabecera.ResumeLayout(False)
        PnlContenido.ResumeLayout(False)
        TlpDatos.ResumeLayout(False)
        PnlBotones.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents PnlCabecera As Panel
    Friend WithEvents LblTitulo As Label
    Friend WithEvents LblSubtitulo As Label
    Friend WithEvents PnlContenido As Panel
    Friend WithEvents TlpDatos As TableLayoutPanel
    Friend WithEvents LblNombre As Label
    Friend WithEvents TxtNombre As TextBox
    Friend WithEvents LblContacto As Label
    Friend WithEvents TxtContacto As TextBox
    Friend WithEvents LblCorreo As Label
    Friend WithEvents TxtCorreo As TextBox
    Friend WithEvents LblTelefono As Label
    Friend WithEvents TxtTelefono As TextBox
    Friend WithEvents LblDireccion As Label
    Friend WithEvents LblCalle As Label
    Friend WithEvents TxtCalle As TextBox
    Friend WithEvents LblCodigoPostal As Label
    Friend WithEvents TxtCodigoPostal As TextBox
    Friend WithEvents LblCiudadProvincia As Label
    Friend WithEvents TxtCiudadProvincia As TextBox
    Friend WithEvents PnlBotones As Panel
    Friend WithEvents BtnGuardar As Button
    Friend WithEvents BtnVolver As Button

End Class
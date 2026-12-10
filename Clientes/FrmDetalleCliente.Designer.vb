Imports System.Diagnostics.SymbolStore

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmDetalleCliente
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
        PnlCabecera.Name = "PnlCabecera"
        PnlCabecera.Size = New Size(1000, 90)
        PnlCabecera.TabIndex = 2
        ' 
        ' LblSubtitulo
        ' 
        LblSubtitulo.AutoSize = True
        LblSubtitulo.BackColor = Color.Transparent
        LblSubtitulo.Font = New Font("Segoe UI", 10.0F)
        LblSubtitulo.ForeColor = Color.FromArgb(CByte(255), CByte(230), CByte(230))
        LblSubtitulo.Location = New Point(27, 52)
        LblSubtitulo.Name = "LblSubtitulo"
        LblSubtitulo.Size = New Size(100, 19)
        LblSubtitulo.TabIndex = 1
        LblSubtitulo.Text = "Detalles cliente"
        ' 
        ' LblTitulo
        ' 
        LblTitulo.AutoSize = True
        LblTitulo.BackColor = Color.Transparent
        LblTitulo.Font = New Font("Segoe UI Semibold", 20.0F, FontStyle.Bold)
        LblTitulo.ForeColor = Color.White
        LblTitulo.Location = New Point(24, 12)
        LblTitulo.Name = "LblTitulo"
        LblTitulo.Size = New Size(102, 37)
        LblTitulo.TabIndex = 0
        LblTitulo.Text = "Cliente"
        ' 
        ' PnlContenido
        ' 
        PnlContenido.Controls.Add(GbContenido)
        PnlContenido.Dock = DockStyle.Fill
        PnlContenido.Location = New Point(0, 90)
        PnlContenido.Name = "PnlContenido"
        PnlContenido.Padding = New Padding(24, 24, 24, 8)
        PnlContenido.Size = New Size(1000, 438)
        PnlContenido.TabIndex = 0
        ' 
        ' GbContenido
        ' 
        GbContenido.Controls.Add(TlpDatos)
        GbContenido.Dock = DockStyle.Fill
        GbContenido.Font = New Font("Segoe UI", 12.0F, FontStyle.Bold)
        GbContenido.Location = New Point(24, 24)
        GbContenido.Name = "GbContenido"
        GbContenido.Padding = New Padding(20, 20, 20, 10)
        GbContenido.Size = New Size(952, 406)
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
        TlpDatos.Dock = DockStyle.Fill
        TlpDatos.Location = New Point(20, 42)
        TlpDatos.Name = "TlpDatos"
        TlpDatos.Padding = New Padding(16, 12, 16, 12)
        TlpDatos.RowCount = 9
        TlpDatos.RowStyles.Add(New RowStyle())
        TlpDatos.RowStyles.Add(New RowStyle())
        TlpDatos.RowStyles.Add(New RowStyle())
        TlpDatos.RowStyles.Add(New RowStyle())
        TlpDatos.RowStyles.Add(New RowStyle())
        TlpDatos.RowStyles.Add(New RowStyle())
        TlpDatos.RowStyles.Add(New RowStyle())
        TlpDatos.RowStyles.Add(New RowStyle())
        TlpDatos.Size = New Size(912, 354)
        TlpDatos.TabIndex = 0
        ' 
        ' LblNombre
        ' 
        LblNombre.Anchor = AnchorStyles.Left
        LblNombre.AutoSize = True
        LblNombre.BackColor = Color.Transparent
        LblNombre.Font = New Font("Segoe UI", 10.0F)
        LblNombre.Location = New Point(16, 21)
        LblNombre.Margin = New Padding(0, 0, 12, 0)
        LblNombre.Name = "LblNombre"
        LblNombre.Size = New Size(62, 19)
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
        TxtNombre.Location = New Point(96, 18)
        TxtNombre.Margin = New Padding(0, 6, 16, 6)
        TxtNombre.Name = "TxtNombre"
        TxtNombre.ReadOnly = True
        TxtNombre.Size = New Size(784, 25)
        TxtNombre.TabIndex = 1
        ' 
        ' LblContacto
        ' 
        LblContacto.Anchor = AnchorStyles.Left
        LblContacto.AutoSize = True
        LblContacto.BackColor = Color.Transparent
        LblContacto.Font = New Font("Segoe UI", 10.0F)
        LblContacto.Location = New Point(16, 58)
        LblContacto.Margin = New Padding(0, 0, 12, 0)
        LblContacto.Name = "LblContacto"
        LblContacto.Size = New Size(68, 19)
        LblContacto.TabIndex = 2
        LblContacto.Text = "Contacto:"
        ' 
        ' TxtContacto
        ' 
        TxtContacto.BackColor = Color.White
        TlpDatos.SetColumnSpan(TxtContacto, 2)
        TxtContacto.Dock = DockStyle.Fill
        TxtContacto.Font = New Font("Segoe UI", 10.0F)
        TxtContacto.ForeColor = Color.Black
        TxtContacto.Location = New Point(96, 55)
        TxtContacto.Margin = New Padding(0, 6, 16, 6)
        TxtContacto.Name = "TxtContacto"
        TxtContacto.ReadOnly = True
        TxtContacto.Size = New Size(784, 25)
        TxtContacto.TabIndex = 3
        ' 
        ' LblCorreo
        ' 
        LblCorreo.Anchor = AnchorStyles.Left
        LblCorreo.AutoSize = True
        LblCorreo.BackColor = Color.Transparent
        LblCorreo.Font = New Font("Segoe UI", 10.0F)
        LblCorreo.Location = New Point(16, 95)
        LblCorreo.Margin = New Padding(0, 0, 12, 0)
        LblCorreo.Name = "LblCorreo"
        LblCorreo.Size = New Size(54, 19)
        LblCorreo.TabIndex = 4
        LblCorreo.Text = "Correo:"
        ' 
        ' TxtCorreo
        ' 
        TxtCorreo.BackColor = Color.White
        TlpDatos.SetColumnSpan(TxtCorreo, 2)
        TxtCorreo.Dock = DockStyle.Fill
        TxtCorreo.Font = New Font("Segoe UI", 10.0F)
        TxtCorreo.ForeColor = Color.Black
        TxtCorreo.Location = New Point(96, 92)
        TxtCorreo.Margin = New Padding(0, 6, 16, 6)
        TxtCorreo.Name = "TxtCorreo"
        TxtCorreo.ReadOnly = True
        TxtCorreo.Size = New Size(784, 25)
        TxtCorreo.TabIndex = 5
        ' 
        ' LblTelefono
        ' 
        LblTelefono.Anchor = AnchorStyles.Left
        LblTelefono.AutoSize = True
        LblTelefono.BackColor = Color.Transparent
        LblTelefono.Font = New Font("Segoe UI", 10.0F)
        LblTelefono.Location = New Point(16, 132)
        LblTelefono.Margin = New Padding(0, 0, 12, 0)
        LblTelefono.Name = "LblTelefono"
        LblTelefono.Size = New Size(63, 19)
        LblTelefono.TabIndex = 6
        LblTelefono.Text = "Teléfono:"
        ' 
        ' TxtTelefono
        ' 
        TxtTelefono.BackColor = Color.White
        TlpDatos.SetColumnSpan(TxtTelefono, 2)
        TxtTelefono.Dock = DockStyle.Fill
        TxtTelefono.Font = New Font("Segoe UI", 10.0F)
        TxtTelefono.ForeColor = Color.Black
        TxtTelefono.Location = New Point(96, 129)
        TxtTelefono.Margin = New Padding(0, 6, 16, 6)
        TxtTelefono.Name = "TxtTelefono"
        TxtTelefono.ReadOnly = True
        TxtTelefono.Size = New Size(784, 25)
        TxtTelefono.TabIndex = 7
        ' 
        ' LblDireccion
        ' 
        LblDireccion.Anchor = AnchorStyles.Left
        LblDireccion.AutoSize = True
        LblDireccion.BackColor = Color.Transparent
        TlpDatos.SetColumnSpan(LblDireccion, 3)
        LblDireccion.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        LblDireccion.Location = New Point(16, 176)
        LblDireccion.Margin = New Padding(0, 16, 12, 4)
        LblDireccion.Name = "LblDireccion"
        LblDireccion.Size = New Size(76, 19)
        LblDireccion.TabIndex = 8
        LblDireccion.Text = "Dirección:"
        ' 
        ' LblCalle
        ' 
        LblCalle.Anchor = AnchorStyles.Left
        LblCalle.AutoSize = True
        LblCalle.BackColor = Color.Transparent
        LblCalle.Font = New Font("Segoe UI", 10.0F)
        LblCalle.Location = New Point(96, 208)
        LblCalle.Margin = New Padding(0, 0, 12, 0)
        LblCalle.Name = "LblCalle"
        LblCalle.Size = New Size(41, 19)
        LblCalle.TabIndex = 9
        LblCalle.Text = "Calle:"
        ' 
        ' TxtCalle
        ' 
        TxtCalle.BackColor = Color.White
        TxtCalle.Dock = DockStyle.Fill
        TxtCalle.Font = New Font("Segoe UI", 10.0F)
        TxtCalle.ForeColor = Color.Black
        TxtCalle.Location = New Point(223, 205)
        TxtCalle.Margin = New Padding(0, 6, 16, 6)
        TxtCalle.Name = "TxtCalle"
        TxtCalle.ReadOnly = True
        TxtCalle.Size = New Size(657, 25)
        TxtCalle.TabIndex = 10
        ' 
        ' LblCodigoPostal
        ' 
        LblCodigoPostal.Anchor = AnchorStyles.Left
        LblCodigoPostal.AutoSize = True
        LblCodigoPostal.BackColor = Color.Transparent
        LblCodigoPostal.Font = New Font("Segoe UI", 10.0F)
        LblCodigoPostal.Location = New Point(96, 245)
        LblCodigoPostal.Margin = New Padding(0, 0, 12, 0)
        LblCodigoPostal.Name = "LblCodigoPostal"
        LblCodigoPostal.Size = New Size(96, 19)
        LblCodigoPostal.TabIndex = 11
        LblCodigoPostal.Text = "Código Postal:"
        ' 
        ' TxtCodigoPostal
        ' 
        TxtCodigoPostal.BackColor = Color.White
        TxtCodigoPostal.Dock = DockStyle.Fill
        TxtCodigoPostal.Font = New Font("Segoe UI", 10.0F)
        TxtCodigoPostal.ForeColor = Color.Black
        TxtCodigoPostal.Location = New Point(223, 242)
        TxtCodigoPostal.Margin = New Padding(0, 6, 16, 6)
        TxtCodigoPostal.Name = "TxtCodigoPostal"
        TxtCodigoPostal.ReadOnly = True
        TxtCodigoPostal.Size = New Size(657, 25)
        TxtCodigoPostal.TabIndex = 12
        ' 
        ' LblCiudadProvincia
        ' 
        LblCiudadProvincia.Anchor = AnchorStyles.Left
        LblCiudadProvincia.AutoSize = True
        LblCiudadProvincia.BackColor = Color.Transparent
        LblCiudadProvincia.Font = New Font("Segoe UI", 10.0F)
        LblCiudadProvincia.Location = New Point(96, 298)
        LblCiudadProvincia.Margin = New Padding(0, 0, 12, 0)
        LblCiudadProvincia.Name = "LblCiudadProvincia"
        LblCiudadProvincia.Size = New Size(115, 19)
        LblCiudadProvincia.TabIndex = 13
        LblCiudadProvincia.Text = "Ciudad/Provincia:"
        ' 
        ' TxtCiudadProvincia
        ' 
        TxtCiudadProvincia.BackColor = Color.White
        TxtCiudadProvincia.Dock = DockStyle.Fill
        TxtCiudadProvincia.Font = New Font("Segoe UI", 10.0F)
        TxtCiudadProvincia.ForeColor = Color.Black
        TxtCiudadProvincia.Location = New Point(223, 279)
        TxtCiudadProvincia.Margin = New Padding(0, 6, 16, 6)
        TxtCiudadProvincia.Name = "TxtCiudadProvincia"
        TxtCiudadProvincia.ReadOnly = True
        TxtCiudadProvincia.Size = New Size(657, 25)
        TxtCiudadProvincia.TabIndex = 14
        ' 
        ' PnlBotones
        ' 
        PnlBotones.Controls.Add(BtnVolver)
        PnlBotones.Dock = DockStyle.Bottom
        PnlBotones.Location = New Point(0, 528)
        PnlBotones.Name = "PnlBotones"
        PnlBotones.Padding = New Padding(24, 12, 24, 20)
        PnlBotones.Size = New Size(1000, 72)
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
        BtnVolver.Location = New Point(836, 12)
        BtnVolver.Name = "BtnVolver"
        BtnVolver.Size = New Size(140, 40)
        BtnVolver.TabIndex = 1
        BtnVolver.Text = "&Volver"
        BtnVolver.UseVisualStyleBackColor = True
        ' 
        ' FrmDetalleCliente
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1080, 620)
        Controls.Add(PnlContenido)
        Controls.Add(PnlCabecera)
        Controls.Add(PnlBotones)
        MinimumSize = New Size(980, 620)
        Name = "FrmDetalleCliente"
        StartPosition = FormStartPosition.CenterScreen
        Text = "FrmDetalleCliente"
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

End Class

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

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As DataGridViewCellStyle = New DataGridViewCellStyle()
        PnlCabecera = New Panel()
        LblTitulo = New Label()
        LblSubtitulo = New Label()
        DgvClientes = New DataGridView()
        BtnCrearCliente = New Button()
        BtnModificarCliente = New Button()
        BtnVerCliente = New Button()
        BtnSalir = New Button()
        BtnRecargar = New Button()
        CType(DgvClientes, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' PnlCabecera
        ' 
        PnlCabecera.BackColor = Color.FromArgb(CByte(255), CByte(67), CByte(67))
        PnlCabecera.Dock = DockStyle.Top
        PnlCabecera.Location = New Point(0, 0)
        PnlCabecera.Name = "PnlCabecera"
        PnlCabecera.Size = New Size(1264, 100)
        PnlCabecera.TabIndex = 2
        ' 
        ' LblTitulo
        ' 
        LblTitulo.BackColor = Color.FromArgb(CByte(255), CByte(67), CByte(67))
        LblTitulo.Font = New Font("Segoe UI", 18.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        LblTitulo.ForeColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        LblTitulo.Location = New Point(20, 20)
        LblTitulo.Name = "LblTitulo"
        LblTitulo.Size = New Size(600, 30)
        LblTitulo.TabIndex = 0
        LblTitulo.Text = "Clientes"
        ' 
        ' LblSubtitulo
        ' 
        LblSubtitulo.BackColor = Color.FromArgb(CByte(255), CByte(67), CByte(67))
        LblSubtitulo.ForeColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        LblSubtitulo.Location = New Point(23, 50)
        LblSubtitulo.Name = "LblSubtitulo"
        LblSubtitulo.Size = New Size(600, 30)
        LblSubtitulo.TabIndex = 1
        LblSubtitulo.Text = "Listado de clientes"
        ' 
        ' DgvClientes
        ' 
        DgvClientes.Name = "DgvClientes"
        DgvClientes.AccessibleName = "Clientes encontrados"
        DgvClientes.AllowUserToAddRows = False
        DgvClientes.AllowUserToDeleteRows = False
        DgvClientes.MultiSelect = False
        DgvClientes.ReadOnly = True
        DgvClientes.RowHeadersVisible = False
        DgvClientes.StandardTab = True
        DgvClientes.RowHeadersWidth = 4
        DgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        DgvClientes.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        DgvClientes.Location = New Point(40, 200)
        DgvClientes.Size = New Size(1180, 350)
        DgvClientes.TabIndex = 0

        DataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = SystemColors.Control
        DataGridViewCellStyle1.Font = New Font("Segoe UI", 9.0F)
        DataGridViewCellStyle1.ForeColor = SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = DataGridViewTriState.True
        DgvClientes.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        DgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize

        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = SystemColors.Window
        DataGridViewCellStyle2.Font = New Font("Segoe UI", 9.0F)
        DataGridViewCellStyle2.ForeColor = SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = DataGridViewTriState.False
        DgvClientes.DefaultCellStyle = DataGridViewCellStyle2

        DataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = SystemColors.Control
        DataGridViewCellStyle3.Font = New Font("Segoe UI", 9.0F)
        DataGridViewCellStyle3.ForeColor = SystemColors.WindowText
        DataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = DataGridViewTriState.True
        DgvClientes.RowHeadersDefaultCellStyle = DataGridViewCellStyle3
        '
        ' BtnCrearCliente
        '
        BtnCrearCliente.Name = "BtnCrearCliente"
        BtnCrearCliente.Text = "&Añadir Cliente"
        BtnCrearCliente.Location = New Point(40, 570)
        BtnCrearCliente.Size = New Size(130, 40)
        BtnCrearCliente.Margin = New Padding(2, 2, 2, 2)
        BtnCrearCliente.UseVisualStyleBackColor = True
        BtnCrearCliente.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        BtnCrearCliente.TabIndex = 1
        '
        ' BtnModificarCliente
        '
        BtnModificarCliente.Name = "BtnModificarCliente"
        BtnModificarCliente.Text = "&Modifcar Cliente"
        BtnModificarCliente.Location = New Point(190, 570)
        BtnModificarCliente.Size = New Size(130, 40)
        BtnModificarCliente.Margin = New Padding(2, 2, 2, 2)
        BtnModificarCliente.UseVisualStyleBackColor = True
        BtnModificarCliente.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        BtnModificarCliente.TabIndex = 2
        '
        ' BtnVerCliente
        '
        BtnVerCliente.Name = "BtnVerCliente"
        BtnVerCliente.Text = "&Ver Cliente"
        BtnVerCliente.Location = New Point(340, 570)
        BtnVerCliente.Size = New Size(130, 40)
        BtnVerCliente.Margin = New Padding(2, 2, 2, 2)
        BtnVerCliente.UseVisualStyleBackColor = True
        BtnVerCliente.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        BtnVerCliente.TabIndex = 3
        '
        ' BtnRecargar
        '
        BtnRecargar.Name = "BtnRecargar"
        BtnRecargar.Text = "&Recargar"
        BtnRecargar.Location = New Point(490, 570)
        BtnRecargar.Size = New Size(130, 40)
        BtnRecargar.Margin = New Padding(2, 2, 2, 2)
        BtnVerCliente.UseVisualStyleBackColor = True
        BtnVerCliente.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        BtnVerCliente.TabIndex = 4
        '
        ' BtnSalir
        '
        BtnSalir.Name = "BtnSalir"
        BtnSalir.Text = "&Salir"
        BtnSalir.Location = New Point(1090, 570)
        BtnSalir.Size = New Size(130, 40)
        BtnSalir.Margin = New Padding(2, 2, 2, 2)
        BtnSalir.UseVisualStyleBackColor = True
        BtnSalir.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        BtnSalir.TabIndex = 5
        ' 
        ' FrmClientes
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1264, 681)
        Controls.Add(LblTitulo)
        Controls.Add(LblSubtitulo)
        Controls.Add(PnlCabecera)
        Controls.Add(DgvClientes)
        Controls.Add(BtnCrearCliente)
        Controls.Add(BtnModificarCliente)
        Controls.Add(BtnVerCliente)
        Controls.Add(BtnSalir)
        Controls.Add(BtnRecargar)
        MinimumSize = New Size(1280, 720)
        Name = "FrmClientes"
        StartPosition = FormStartPosition.CenterScreen
        Text = "FrmClientes"
        CType(DgvClientes, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents PnlCabecera As Panel
    Friend WithEvents LblTitulo As Label
    Friend WithEvents LblSubtitulo As Label
    Friend WithEvents DgvClientes As DataGridView
    Friend WithEvents BtnCrearCliente As Button
    Friend WithEvents BtnModificarCliente As Button
    Friend WithEvents BtnVerCliente As Button
    Friend WithEvents BtnSalir As Button
    Friend WithEvents BtnRecargar As Button

End Class

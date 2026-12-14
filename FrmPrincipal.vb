Public Class FrmPrincipal
    Private Async Sub FrmPrincipal_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Una línea por módulo. Cuando un módulo esté listo, cambia Nothing por su formulario.
        AgregarModulo("Clientes", "Alta, consulta y modificación de clientes", Function() New FrmClientes())
        AgregarModulo("Productos", "Catálogo, existencias y precios", Function() New FrmProductos())
        AgregarModulo("Oportunidades", "Oportunidades de venta por cliente y etapa", Function() New FrmOportunidades())
        AgregarModulo("Presupuestos", "Presupuestos enviados a clientes", Nothing)
        AgregarModulo("Seguimiento comercial", "Evolución de las oportunidades", Nothing)
        AgregarModulo("Pedidos", "Pedidos y líneas de venta", Function() New FrmPedidos())

        Await ComprobarConexionAsync()
    End Sub

    ' Crea una tarjeta de módulo. Si crear es Nothing, el módulo sale como "Próximamente".
    Private Sub AgregarModulo(titulo As String, descripcion As String, crear As Func(Of Form))
        Dim disponible As Boolean = crear IsNot Nothing
        Dim tarjeta As New Button With {
            .Text = titulo & vbCrLf & If(disponible, descripcion, "Próximamente"),
            .Size = New Size(290, 110),
            .Margin = New Padding(0, 0, 16, 16),
            .Padding = New Padding(16, 0, 16, 0),
            .FlatStyle = FlatStyle.Flat,
            .BackColor = Color.White,
            .ForeColor = Color.FromArgb(40, 40, 40),
            .Font = New Font("Segoe UI Semibold", 11.0F),
            .TextAlign = ContentAlignment.MiddleLeft,
            .Cursor = If(disponible, Cursors.Hand, Cursors.Default),
            .Enabled = disponible
        }
        tarjeta.FlatAppearance.BorderColor = Color.FromArgb(220, 220, 220)
        tarjeta.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 236, 236)
        tarjeta.FlatAppearance.MouseDownBackColor = Color.FromArgb(255, 226, 226)

        If disponible Then
            AddHandler tarjeta.Click, Sub() AbrirModulo(crear)
        End If
        FlpModulos.Controls.Add(tarjeta)
    End Sub

    Private Sub AbrirModulo(crear As Func(Of Form))
        Using ventana As Form = crear()
            ventana.ShowDialog(Me)
        End Using
    End Sub

    Private Async Function ComprobarConexionAsync() As Task
        LblEstado.Text = "● Conectando con la API..."
        LblEstado.ForeColor = Color.Gray
        Try
            Await ConexionApi.ObtenerConexionAsync()
            LblEstado.Text = "● Conectado a la API"
            LblEstado.ForeColor = Color.SeaGreen
        Catch ex As Exception
            LblEstado.Text = "● Sin conexión con la API"
            LblEstado.ForeColor = Color.Firebrick
        End Try
    End Function

    Private Sub BtnSalir_Click(sender As Object, e As EventArgs) Handles BtnSalir.Click
        If MostrarSalir() Then Me.Close()
    End Sub

    Private Function MostrarSalir() As Boolean
        Dim ventana As New TaskDialogPage() With {
            .Caption = "Salir",
            .Heading = "¿Salir de la aplicación?",
            .Text = "Se cerrarán todos los módulos.",
            .Icon = TaskDialogIcon.Information,
            .AllowCancel = True
        }
        Dim btnSalir As New TaskDialogButton("&Salir")
        Dim btnVolver As New TaskDialogButton("&Volver")
        ventana.Buttons.Add(btnSalir)
        ventana.Buttons.Add(btnVolver)
        Return TaskDialog.ShowDialog(Me, ventana) Is btnSalir
    End Function
End Class
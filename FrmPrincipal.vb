
Imports System.IO
Imports System.Diagnostics

Public Class FrmPrincipal

    Dim btnClientes As Button
    Dim btnProductos As Button
    Dim btnOportunidades As Button
    Dim btnPresupuestos As Button
    Dim btnComercial As Button
    Dim btnPedidos As Button

    Private Async Sub FrmPrincipal_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' Módulo de Clientes
        btnClientes = AgregarModulo(
            "Clientes",
            "Alta, consulta y modificación de clientes",
            Function() New FrmClientes()
        )

        ' Módulo de Productos
        btnProductos = AgregarModulo(
            "Productos",
            "Catálogo, existencias y precios",
            Function() New FrmProductos()
        )

        ' Módulo de Oportunidades
        btnOportunidades = AgregarModulo(
            "Oportunidades",
            "Oportunidades de venta por cliente y etapa",
            Function() New FrmOportunidades()
        )

        ' Módulo de Presupuestos
        btnPresupuestos = AgregarModulo(
            "Presupuestos",
            "Gestión y consulta de presupuestos",
            Function() New FrmPresupuestos()
        )

        ' Módulo de Seguimiento comercial
        btnComercial = AgregarModulo(
            "Seguimiento comercial",
            "Evolución de las oportunidades",
            Function() New FrmOportunidades()
        )

        ' Módulo de Pedidos
        btnPedidos = AgregarModulo(
            "Pedidos",
            "Pedidos y líneas de venta",
            Function() New FrmPedidos()
        )

        ' Registro de actividad: lee actividad.log, así que no necesita el servidor
        AgregarModulo(
            "Registro de actividad",
            "Consulta y exportación de actividad.log",
            Function() New FrmRegistroActividad(),
            necesitaServidor:=False
        )

        Await EjecutarLogger(True)

        Await ComprobarConexionAsync()

    End Sub

    ' Crea una tarjeta de módulo.
    ' Si crear es Nothing, el módulo aparece como Próximamente.
    Private Function AgregarModulo(
        titulo As String,
        descripcion As String,
        crear As Func(Of Form),
        Optional necesitaServidor As Boolean = True
    ) As Button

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
            If necesitaServidor Then
                AddHandler tarjeta.Click, Sub() AbrirModulo(crear)
            Else
                AddHandler tarjeta.Click, Sub() AbrirSinServidor(crear)
            End If
        End If

        FlpModulos.Controls.Add(tarjeta)

        Return tarjeta

    End Function

    ' Abre el formulario correspondiente al módulo seleccionado.
    ' Antes se comprueba que el servidor responde: si no, el aviso sale aquí, encima de la
    ' página principal, en vez de quedarse detrás de un módulo que se abriría vacío.
    Private abriendo As Boolean

    Private Async Sub AbrirModulo(crear As Func(Of Form))

        If abriendo Then Return
        abriendo = True
        UseWaitCursor = True

        Try
            Await ConexionApi.ComprobarServidorAsync()
            MostrarEstado(True)
        Catch ex As Exception
            MostrarEstado(False)
            UseWaitCursor = False
            abriendo = False
            MessageBox.Show(Me, ex.Message, "Sin conexión con el servidor",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End Try

        UseWaitCursor = False
        abriendo = False

        Using ventana As Form = crear()
            ventana.ShowDialog(Me)
        End Using

    End Sub

    ' Abre un módulo que no usa la API, sin comprobar antes el servidor.
    Private Sub AbrirSinServidor(crear As Func(Of Form))
        Using ventana As Form = crear()
            ventana.ShowDialog(Me)
        End Using
    End Sub

    ' Pone abajo a la izquierda si hay conexión con la API o no.
    Private Sub MostrarEstado(conectado As Boolean)
        If conectado Then
            LblEstado.Text = "● Conectado a la API"
            LblEstado.ForeColor = Color.SeaGreen
        Else
            LblEstado.Text = "● Sin conexión con la API"
            LblEstado.ForeColor = Color.Firebrick
        End If
    End Sub

    ' Comprueba la conexión con la API.
    Private Async Function ComprobarConexionAsync() As Task

        LblEstado.Text = "● Conectando con la API..."
        LblEstado.ForeColor = Color.Gray

        btnClientes.Enabled = False
        btnProductos.Enabled = False
        btnOportunidades.Enabled = False
        btnPresupuestos.Enabled = False
        btnPedidos.Enabled = False
        btnComercial.Enabled = False

        UseWaitCursor = True

        Try

            Await ConexionApi.ObtenerConexionAsync()
            MostrarEstado(True)

        Catch ex As Exception

            MostrarEstado(False)

        Finally

            btnClientes.Enabled = True
            btnProductos.Enabled = True
            btnOportunidades.Enabled = True
            btnPresupuestos.Enabled = True
            btnPedidos.Enabled = True
            btnComercial.Enabled = True

            UseWaitCursor = False

        End Try

    End Function

    ' Botón para salir de la aplicación.
    Private Async Sub BtnSalir_Click(sender As Object, e As EventArgs) Handles BtnSalir.Click

        If MostrarSalir() Then
            Await EjecutarLogger(False)
            Me.Close()
        End If

    End Sub

    ' Confirmación antes de cerrar la aplicación.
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

    ' Apunta en el registro de actividad que se abre (True) o se cierra (False) la aplicación.
    ' Lo hace logger.jar; si no hay Java o falla, la aplicación sigue funcionando igual.
    Private Async Function EjecutarLogger(inicio As Boolean) As Task

        Await RegistroActividad.RegistrarAplicacionAsync(inicio)

    End Function

End Class

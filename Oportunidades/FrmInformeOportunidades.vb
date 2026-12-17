Imports System.IO

Public Class FrmInformeOportunidades
    Private ReadOnly oportunidades As New List(Of Oportunidad)
    ' Lo que se está viendo. Exportar guarda exactamente esto
    Private htmlActual As String = ""
    Private cargando As Boolean = True

    Private Async Sub FrmInformeOportunidades_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CmbSituacion.Items.AddRange(InformeOportunidades.Situaciones.Keys.ToArray())
        LimpiarFiltros()
        Await CargarAsync()
    End Sub

    ' Un botón plano desactivado mantiene su color de fondo y parece que se puede pulsar.
    ' Al desactivarlo se pone en gris para que se vea que no está disponible
    Private Sub BtnExportar_EnabledChanged(sender As Object, e As EventArgs) Handles BtnExportar.EnabledChanged
        If BtnExportar.Enabled Then
            BtnExportar.BackColor = Color.FromArgb(255, 67, 67)
            BtnExportar.ForeColor = Color.White
            BtnExportar.Cursor = Cursors.Hand
        Else
            BtnExportar.BackColor = Color.FromArgb(225, 225, 225)
            BtnExportar.ForeColor = Color.FromArgb(110, 110, 110)
            BtnExportar.Cursor = Cursors.Default
        End If
    End Sub

    ' Pide los datos a la API (oportunidades y clientes, para poner el nombre del cliente)
    Private Async Function CargarAsync() As Task
        cargando = True
        CambiarEstadoBotones(False)
        MostrarHtml(InformeOportunidades.Aviso("Cargando oportunidades..."), False)
        Try
            Dim tareaOportunidades = Api.ConsultarOportunidadesAsync()
            Dim tareaClientes = Api.ConsultarClientesAsync()
            Await Task.WhenAll(tareaOportunidades, tareaClientes)

            Dim nombres As New Dictionary(Of Integer, String)
            For Each cliente As Cliente In Await tareaClientes
                nombres(cliente.Id) = cliente.Nombre
            Next

            oportunidades.Clear()
            For Each fila As Oportunidad In Await tareaOportunidades
                Dim nombre As String = Nothing
                fila.NombreCliente = If(nombres.TryGetValue(fila.IdCliente, nombre), nombre, $"Cliente {fila.IdCliente}")
                oportunidades.Add(fila)
            Next
            cargando = False
            CambiarEstadoBotones(True)
            GenerarInforme()
        Catch ex As Exception
            cargando = False
            CambiarEstadoBotones(True)
            ' Si es un fallo de conexión, el mensaje de la API ya explica qué hacer; aquí solo se cambia el nombre del botón
            Dim motivo As String = If(ex.Message.StartsWith("No se ha podido conectar con el servidor"),
                                      "No hay conexión con el servidor. Comprueba que el equipo tiene red y pulsa Recargar datos. Si sigue sin funcionar, avisa al responsable del servidor.",
                                      ex.Message & " Pulsa Recargar datos para volver a intentarlo.")
            MostrarHtml(InformeOportunidades.Aviso("No se han podido cargar las oportunidades. " & motivo), False)
        End Try
    End Function

    ' Vuelve a hacer el informe con los filtros actuales. No llama a la API: usa los datos ya cargados
    Private Sub GenerarInforme()
        If cargando Then Return

        Dim desde As Date? = If(DtpDesde.Checked, DtpDesde.Value.Date, CType(Nothing, Date?))
        Dim hasta As Date? = If(DtpHasta.Checked, DtpHasta.Value.Date, CType(Nothing, Date?))
        If desde.HasValue AndAlso hasta.HasValue AndAlso desde.Value > hasta.Value Then
            MostrarHtml(InformeOportunidades.Aviso("La fecha ""desde"" es posterior a la fecha ""hasta"". Cambia una de las dos para ver el informe."), False)
            Return
        End If

        MostrarHtml(InformeOportunidades.Generar(oportunidades, desde, hasta, CStr(CmbSituacion.SelectedItem), DateTime.Now), True)
    End Sub

    ' Solo se puede exportar un informe de verdad, no un aviso
    Private Sub MostrarHtml(html As String, esInforme As Boolean)
        htmlActual = If(esInforme, html, "")
        BtnExportar.Enabled = esInforme
        WebInforme.DocumentText = html
    End Sub

    Private Sub LimpiarFiltros()
        Dim anterior As Boolean = cargando
        cargando = True
        DtpDesde.Value = New Date(Date.Today.Year, 1, 1)
        DtpHasta.Value = New Date(Date.Today.Year, 12, 31)
        DtpDesde.Checked = False
        DtpHasta.Checked = False
        CmbSituacion.SelectedIndex = 0
        cargando = anterior
        GenerarInforme()
    End Sub

    Private Sub Filtros_Cambiados(sender As Object, e As EventArgs) Handles DtpDesde.ValueChanged, DtpHasta.ValueChanged,
                                                                            CmbSituacion.SelectedIndexChanged
        GenerarInforme()
    End Sub

    Private Sub BtnLimpiarFiltros_Click(sender As Object, e As EventArgs) Handles BtnLimpiarFiltros.Click
        LimpiarFiltros()
        DtpDesde.Focus()
    End Sub

    Private Sub BtnExportar_Click(sender As Object, e As EventArgs) Handles BtnExportar.Click
        If htmlActual.Length = 0 Then Return

        Using dialogo As New SaveFileDialog With {
            .Title = "Exportar informe de oportunidades",
            .Filter = "Página web (*.html)|*.html",
            .FileName = $"informe-oportunidades-{DateTime.Now:yyyyMMdd-HHmm}.html",
            .OverwritePrompt = True
        }
            If dialogo.ShowDialog(Me) <> DialogResult.OK Then Return
            Try
                File.WriteAllText(dialogo.FileName, htmlActual, System.Text.Encoding.UTF8)
            Catch ex As Exception
                MessageBox.Show($"No se ha podido guardar el informe: {ex.Message}{Environment.NewLine}Prueba a guardarlo en otra carpeta.",
                                "Error al exportar", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End Try
            If PreguntarAbrir(dialogo.FileName) Then
                Process.Start(New ProcessStartInfo(dialogo.FileName) With {.UseShellExecute = True})
            End If
        End Using
    End Sub

    Private Function PreguntarAbrir(ruta As String) As Boolean
        Dim ventana As New TaskDialogPage() With {
            .Caption = "Informe exportado",
            .Heading = "Informe guardado",
            .Text = $"Se ha guardado en:{Environment.NewLine}{ruta}",
            .Icon = TaskDialogIcon.Information,
            .AllowCancel = True
        }
        Dim btnAbrir As New TaskDialogButton("&Abrir en el navegador")
        Dim btnCerrar As New TaskDialogButton("&Cerrar")
        ventana.Buttons.Add(btnAbrir)
        ventana.Buttons.Add(btnCerrar)
        Return TaskDialog.ShowDialog(Me, ventana) Is btnAbrir
    End Function

    Private Async Sub BtnRecargar_Click(sender As Object, e As EventArgs) Handles BtnRecargar.Click
        Await CargarAsync()
    End Sub

    Private Sub BtnVolver_Click(sender As Object, e As EventArgs) Handles BtnVolver.Click
        Close()
    End Sub

    Private Sub CambiarEstadoBotones(activo As Boolean)
        BtnRecargar.Enabled = activo
        FlpFiltros.Enabled = activo
        UseWaitCursor = Not activo
    End Sub
End Class

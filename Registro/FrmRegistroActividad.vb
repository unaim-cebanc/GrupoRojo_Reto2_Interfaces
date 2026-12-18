Imports System.IO

' Consulta del registro de actividad: enseña las últimas entradas de actividad.log
' (las lee logger.jar) y deja exportarlas a HTML tal como se ven
Public Class FrmRegistroActividad
    Private entradas As New List(Of EntradaActividad)
    Private cantidadMostrada As Integer

    Private Async Sub FrmRegistroActividad_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ConfigurarGrid()
        Await CargarAsync()
    End Sub

    Private Sub ConfigurarGrid()
        With DgvActividad
            .AutoGenerateColumns = False
            .Columns.Clear()
        End With

        AgregarColumna("FechaHora", "Fecha y hora", 200, fijo:=True, formato:="dd/MM/yyyy HH:mm:ss")
        AgregarColumna("Modulo", "Módulo", 130)
        AgregarColumna("Identificador", "Id", 70, fijo:=True)
        AgregarColumna("Operacion", "Operación", 260)
        AgregarColumna("Resultado", "Resultado", 130)
    End Sub

    Private Sub AgregarColumna(propiedad As String, rotulo As String, ancho As Integer,
                               Optional fijo As Boolean = False,
                               Optional formato As String = Nothing)
        Dim columna As New DataGridViewTextBoxColumn With {
            .Name = propiedad,
            .DataPropertyName = propiedad,
            .HeaderText = rotulo,
            .SortMode = DataGridViewColumnSortMode.NotSortable
        }

        If fijo Then
            columna.AutoSizeMode = DataGridViewAutoSizeColumnMode.None
            columna.Width = ancho
        Else
            columna.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            columna.FillWeight = ancho
        End If

        If formato IsNot Nothing Then
            columna.DefaultCellStyle.Format = formato
        End If

        DgvActividad.Columns.Add(columna)
    End Sub

    Private Async Function CargarAsync() As Task
        CambiarEstadoBotones(False)
        Try
            cantidadMostrada = CInt(NudCantidad.Value)
            entradas = Await RegistroActividad.ConsultarAsync(cantidadMostrada)
            ' Lo más reciente arriba, que es lo que se suele querer ver
            entradas.Reverse()
            DgvActividad.DataSource = entradas

            If entradas.Count = 0 Then
                LblResumen.Text = $"Todavía no hay actividad registrada · {RegistroActividad.RutaFichero}"
            Else
                Dim errores As Integer = entradas.Where(Function(entrada) Not entrada.Correcta).Count()
                LblResumen.Text = $"{entradas.Count} {If(entradas.Count = 1, "entrada", "entradas")}" &
                                  If(errores > 0, $" ({errores} con error)", "") &
                                  $" · {RegistroActividad.RutaFichero}"
            End If
        Catch ex As Exception
            entradas = New List(Of EntradaActividad)
            DgvActividad.DataSource = entradas
            LblResumen.Text = "No se ha podido leer el registro"
            MessageBox.Show($"No se ha podido leer el registro de actividad.{Environment.NewLine}{Environment.NewLine}{ex.Message}",
                            "Registro de actividad", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CambiarEstadoBotones(True)
            BtnExportar.Enabled = entradas.Count > 0
        End Try
    End Function

    ' Las operaciones que el servidor ha rechazado se ven en rojo oscuro (además del texto del resultado)
    Private Sub DgvActividad_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DgvActividad.CellFormatting
        If e.RowIndex < 0 OrElse e.RowIndex >= entradas.Count Then Return
        If Not entradas(e.RowIndex).Correcta Then
            e.CellStyle.ForeColor = Color.FromArgb(160, 30, 30)
            e.CellStyle.SelectionForeColor = Color.FromArgb(160, 30, 30)
        End If
    End Sub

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

    Private Sub BtnExportar_Click(sender As Object, e As EventArgs) Handles BtnExportar.Click
        If entradas.Count = 0 Then Return

        ' Mismas entradas y mismo orden que en la tabla
        Dim html As String = InformeActividad.Generar(entradas, cantidadMostrada, RegistroActividad.RutaFichero, DateTime.Now)

        Using dialogo As New SaveFileDialog With {
            .Title = "Exportar registro de actividad",
            .Filter = "Página web (*.html)|*.html",
            .FileName = $"registro-actividad-{DateTime.Now:yyyyMMdd-HHmm}.html",
            .OverwritePrompt = True
        }
            If dialogo.ShowDialog(Me) <> DialogResult.OK Then Return
            Try
                File.WriteAllText(dialogo.FileName, html, System.Text.Encoding.UTF8)
            Catch ex As Exception
                MessageBox.Show($"No se ha podido guardar el registro: {ex.Message}{Environment.NewLine}Prueba a guardarlo en otra carpeta.",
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
            .Caption = "Registro exportado",
            .Heading = "Registro guardado",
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

    ' Al cambiar la cantidad se vuelve a leer el fichero (Intro también recarga)
    Private Async Sub NudCantidad_KeyDown(sender As Object, e As KeyEventArgs) Handles NudCantidad.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            Await CargarAsync()
        End If
    End Sub

    Private Async Sub NudCantidad_Leave(sender As Object, e As EventArgs) Handles NudCantidad.Leave
        If CInt(NudCantidad.Value) <> cantidadMostrada Then Await CargarAsync()
    End Sub

    Private Sub BtnVolver_Click(sender As Object, e As EventArgs) Handles BtnVolver.Click
        Close()
    End Sub

    Private Sub CambiarEstadoBotones(activo As Boolean)
        BtnRecargar.Enabled = activo
        NudCantidad.Enabled = activo
        If Not activo Then BtnExportar.Enabled = False
        UseWaitCursor = Not activo
    End Sub
End Class

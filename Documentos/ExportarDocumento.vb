Imports System.IO
Imports System.Threading.Tasks
Imports Microsoft.Web.WebView2.Core

' Guarda un documento HTML en el formato que elija el usuario (HTML o PDF) y ofrece abrirlo.
' Lo usan el detalle del presupuesto y el del pedido
Public Module ExportarDocumento
    Public Async Function ExportarAsync(ventana As Form, html As String, nombreFichero As String, titulo As String) As Task
        Dim formato As String = ElegirFormato(ventana, titulo)
        If formato Is Nothing Then Return

        Dim esPdf As Boolean = formato = "pdf"
        Using dialogo As New SaveFileDialog With {
            .Title = "Guardar " & titulo.ToLower(),
            .Filter = If(esPdf, "Documento PDF (*.pdf)|*.pdf", "Página web (*.html)|*.html"),
            .FileName = nombreFichero & "." & formato,
            .OverwritePrompt = True
        }
            If dialogo.ShowDialog(ventana) <> DialogResult.OK Then Return

            ventana.UseWaitCursor = True
            Try
                If esPdf Then
                    Await GuardarPdfAsync(ventana, html, dialogo.FileName)
                Else
                    File.WriteAllText(dialogo.FileName, html, System.Text.Encoding.UTF8)
                End If
            Catch ex As Exception
                ventana.UseWaitCursor = False
                MessageBox.Show(ventana, $"No se ha podido guardar el documento: {ex.Message}{Environment.NewLine}Comprueba que no esté abierto en otro programa o prueba con otra carpeta.",
                                "Error al guardar", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            Finally
                ventana.UseWaitCursor = False
            End Try

            If PreguntarAbrir(ventana, dialogo.FileName) Then
                Process.Start(New ProcessStartInfo(dialogo.FileName) With {.UseShellExecute = True})
            End If
        End Using
    End Function

    ' Devuelve "pdf", "html" o Nothing si se cancela
    Private Function ElegirFormato(ventana As Form, titulo As String) As String
        Dim pagina As New TaskDialogPage() With {
            .Caption = titulo,
            .Heading = "¿En qué formato lo quieres guardar?",
            .Text = "El PDF está listo para imprimir o enviar al cliente. El HTML se abre en cualquier navegador.",
            .Icon = TaskDialogIcon.None,
            .AllowCancel = True
        }
        Dim btnPdf As New TaskDialogButton("&PDF")
        Dim btnHtml As New TaskDialogButton("&HTML")
        pagina.Buttons.Add(btnPdf)
        pagina.Buttons.Add(btnHtml)
        pagina.Buttons.Add(TaskDialogButton.Cancel)
        pagina.DefaultButton = btnPdf

        Dim elegido As TaskDialogButton = TaskDialog.ShowDialog(ventana, pagina)
        If elegido Is btnPdf Then Return "pdf"
        If elegido Is btnHtml Then Return "html"
        Return Nothing
    End Function

    Private Function PreguntarAbrir(ventana As Form, ruta As String) As Boolean
        Dim pagina As New TaskDialogPage() With {
            .Caption = "Documento guardado",
            .Heading = "Documento guardado",
            .Text = $"Se ha guardado en:{Environment.NewLine}{ruta}",
            .Icon = TaskDialogIcon.Information,
            .AllowCancel = True
        }
        Dim btnAbrir As New TaskDialogButton("&Abrir")
        Dim btnCerrar As New TaskDialogButton("&Cerrar")
        pagina.Buttons.Add(btnAbrir)
        pagina.Buttons.Add(btnCerrar)
        Return TaskDialog.ShowDialog(ventana, pagina) Is btnAbrir
    End Function

    ' Carga el HTML en un navegador oculto y lo imprime a PDF
    Private Async Function GuardarPdfAsync(ventana As Form, html As String, ruta As String) As Task
        Dim carpetaDatos = Path.Combine(Path.GetTempPath(), "InformePdfWebView2")
        Dim entorno = Await CoreWebView2Environment.CreateAsync(Nothing, carpetaDatos)

        Dim controlador = Await entorno.CreateCoreWebView2ControllerAsync(ventana.Handle)
        Try
            controlador.IsVisible = False

            Dim carga As New TaskCompletionSource(Of Boolean)()
            AddHandler controlador.CoreWebView2.NavigationCompleted,
                Sub(s, args) carga.TrySetResult(args.IsSuccess)

            controlador.CoreWebView2.NavigateToString(html)
            If Not Await carga.Task Then Throw New IOException("No se ha podido preparar el documento.")

            Dim ajustes = entorno.CreatePrintSettings()
            ajustes.ShouldPrintBackgrounds = True
            ajustes.ShouldPrintHeaderAndFooter = False
            ' Tamaño A4 en pulgadas; si no, sale en tamaño carta
            ajustes.PageWidth = 8.27
            ajustes.PageHeight = 11.69

            If Not Await controlador.CoreWebView2.PrintToPdfAsync(ruta, ajustes) Then
                Throw New IOException("No se ha podido escribir el PDF.")
            End If
        Finally
            controlador.Close()
        End Try
    End Function
End Module

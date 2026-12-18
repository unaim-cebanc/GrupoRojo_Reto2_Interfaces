Imports System.Globalization
Imports System.Net
Imports System.Text

' Página HTML con las entradas del registro de actividad que se están viendo en la pantalla.
' Se exporta exactamente lo mismo que se ve: las mismas entradas, en el mismo orden
Public Module InformeActividad

    Private ReadOnly Cultura As CultureInfo = CultureInfo.GetCultureInfo("es-ES")

    Public Function Generar(entradas As IEnumerable(Of EntradaActividad), cantidadPedida As Integer,
                            rutaFichero As String, generado As DateTime) As String
        Dim lista As List(Of EntradaActividad) = entradas.ToList()
        Dim correctas As Integer = lista.Where(Function(e) e.Correcta).Count()

        Dim html As New StringBuilder()
        html.AppendLine("<!DOCTYPE html>")
        html.AppendLine("<html lang=""es""><head><meta charset=""utf-8"">")
        html.AppendLine("<title>Registro de actividad</title>")
        html.AppendLine("<style>")
        html.AppendLine("body{font-family:'Segoe UI',Arial,sans-serif;color:#282828;margin:24px;font-size:14px}")
        html.AppendLine("h1{color:#c82828;margin:0 0 4px 0;font-size:26px}")
        html.AppendLine(".generado{color:#666;margin:0 0 16px 0}")
        html.AppendLine("table{border-collapse:collapse;width:100%;margin-bottom:8px}")
        html.AppendLine("th,td{padding:6px 10px;border-bottom:1px solid #e6e6e6;text-align:left;vertical-align:top}")
        html.AppendLine("th{background:#f5f5f5}")
        html.AppendLine("td.num,th.num{text-align:right;white-space:nowrap}")
        html.AppendLine("td.fecha{white-space:nowrap}")
        html.AppendLine("tr.fallo td{color:#a01e1e}")
        html.AppendLine("table.criterios{width:auto;margin-bottom:16px}table.criterios th{background:none;padding-left:0}")
        html.AppendLine(".vacio{color:#666;font-style:italic}")
        html.AppendLine("</style></head><body>")

        html.AppendLine("<h1>Registro de actividad</h1>")
        html.AppendLine($"<p class=""generado"">Generado el {generado.ToString("dd/MM/yyyy", Cultura)} a las {generado.ToString("HH:mm", Cultura)}</p>")

        html.AppendLine("<table class=""criterios"">")
        html.AppendLine($"<tr><th>Fichero</th><td>{Escapar(rutaFichero)}</td></tr>")
        html.AppendLine($"<tr><th>Entradas mostradas</th><td>{lista.Count} (las últimas {cantidadPedida} como máximo, de la más reciente a la más antigua)</td></tr>")
        html.AppendLine($"<tr><th>Correctas / con error</th><td>{correctas} / {lista.Count - correctas}</td></tr>")
        html.AppendLine("</table>")

        If lista.Count = 0 Then
            html.AppendLine("<p class=""vacio"">Todavía no hay actividad registrada.</p>")
        Else
            html.AppendLine("<table>")
            html.AppendLine("<thead><tr><th>Fecha y hora</th><th>Módulo</th><th class=""num"">Id</th><th>Operación</th><th>Resultado</th></tr></thead>")
            html.AppendLine("<tbody>")
            For Each entrada As EntradaActividad In lista
                Dim fecha As String = If(entrada.FechaHora.HasValue, entrada.FechaHora.Value.ToString("dd/MM/yyyy HH:mm:ss", Cultura), "-")
                html.AppendLine($"<tr{If(entrada.Correcta, "", " class=""fallo""")}>" &
                                $"<td class=""fecha"">{fecha}</td><td>{Escapar(entrada.Modulo)}</td><td class=""num"">{Escapar(entrada.Identificador)}</td>" &
                                $"<td>{Escapar(entrada.Operacion)}</td><td>{Escapar(entrada.Resultado)}</td></tr>")
            Next
            html.AppendLine("</tbody></table>")
        End If

        html.AppendLine("</body></html>")
        Return html.ToString()
    End Function

    Private Function Escapar(texto As String) As String
        Return WebUtility.HtmlEncode(If(texto, ""))
    End Function
End Module

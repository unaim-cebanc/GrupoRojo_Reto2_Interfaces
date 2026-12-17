Imports System.Globalization
Imports System.Net
Imports System.Text


' Genera el informe de oportunidades en HTML. La misma página se enseña dentro de la aplicación y es
' la que se exporta, así el fichero guardado tiene exactamente los datos y criterios que se han visto
Public Module InformeOportunidades
    ' La fecha que se usa para filtrar por periodo. El informe lo dice siempre en la cabecera
    Public Const FechaFiltro As String = "Fecha prevista de cierre"

    Public ReadOnly Etapas As String() = {"Nueva", "En proceso", "Completada", "Perdida"}

    ' Opciones del filtro de situación y qué etapas entran en cada una
    Public ReadOnly Situaciones As New Dictionary(Of String, String()) From {
        {"Todas", Etapas},
        {"Abiertas (Nueva y En proceso)", {"Nueva", "En proceso"}},
        {"Nueva", {"Nueva"}},
        {"En proceso", {"En proceso"}},
        {"Ganadas (Completada)", {"Completada"}},
        {"Perdidas", {"Perdida"}}
    }

    ' Los importes y fechas siempre en formato español, aunque el Windows esté en otro idioma
    Private ReadOnly Cultura As CultureInfo = CultureInfo.GetCultureInfo("es-ES")

    Public Function Generar(oportunidades As IEnumerable(Of Oportunidad), desde As Date?, hasta As Date?,
                            situacion As String, generado As DateTime) As String
        Dim etapasIncluidas As String() = Situaciones(situacion)
        Dim hayPeriodo As Boolean = desde.HasValue OrElse hasta.HasValue

        ' Primero por situación; después por periodo. Si hay periodo, las que no tienen fecha
        ' de cierre no pueden entrar, y se cuentan para avisarlo en el informe
        Dim enSituacion As List(Of Oportunidad) = oportunidades.Where(Function(o) etapasIncluidas.Contains(o.Etapa)).ToList()
        Dim sinFecha As Integer = If(hayPeriodo, enSituacion.Where(Function(o) Not o.FechaCierreEstimada.HasValue).Count(), 0)
        Dim incluidas As List(Of Oportunidad) = enSituacion.Where(Function(o) EnPeriodo(o.FechaCierreEstimada, desde, hasta)).
            OrderBy(Function(o) o.FechaCierreEstimada.GetValueOrDefault(Date.MaxValue)).ThenBy(Function(o) o.Id).ToList()

        Dim html As New StringBuilder()
        html.AppendLine("<!DOCTYPE html>")
        html.AppendLine("<html lang=""es""><head><meta charset=""utf-8"">")
        html.AppendLine("<meta http-equiv=""X-UA-Compatible"" content=""IE=edge"">")
        html.AppendLine("<title>Informe de oportunidades</title>")
        html.AppendLine("<style>")
        html.AppendLine("body{font-family:'Segoe UI',Arial,sans-serif;color:#282828;margin:24px;font-size:14px}")
        html.AppendLine("h1{color:#c82828;margin:0 0 4px 0;font-size:26px}")
        html.AppendLine("h2{font-size:18px;margin:28px 0 8px 0;padding-bottom:4px;border-bottom:2px solid #ff4343}")
        html.AppendLine(".generado{color:#666;margin:0 0 16px 0}")
        html.AppendLine("table{border-collapse:collapse;width:100%;margin-bottom:8px}")
        html.AppendLine("th,td{padding:6px 10px;border-bottom:1px solid #e6e6e6;text-align:left;vertical-align:top}")
        html.AppendLine("th{background:#f5f5f5}")
        html.AppendLine("td.num,th.num{text-align:right;white-space:nowrap}")
        html.AppendLine("tfoot td,tr.total td{font-weight:bold;background:#fafafa}")
        html.AppendLine("table.criterios{width:auto}table.criterios th{background:none;padding-left:0}")
        html.AppendLine(".aviso{background:#fff4e5;border-left:4px solid #e08a00;padding:8px 12px}")
        html.AppendLine(".vacio{color:#666;font-style:italic}")
        html.AppendLine("</style></head><body>")

        html.AppendLine("<h1>Informe de oportunidades</h1>")
        html.AppendLine($"<p class=""generado"">Generado el {generado.ToString("dd/MM/yyyy", Cultura)} a las {generado.ToString("HH:mm", Cultura)}</p>")

        ' Criterios usados, para que el informe exportado se entienda sin la aplicación
        html.AppendLine("<table class=""criterios"">")
        html.AppendLine($"<tr><th>Fecha utilizada para filtrar:</th><td>{FechaFiltro}</td></tr>")
        html.AppendLine($"<tr><th>Periodo:</th><td>{H(TextoPeriodo(desde, hasta))}</td></tr>")
        html.AppendLine($"<tr><th>Situación:</th><td>{H(situacion)}</td></tr>")
        html.AppendLine("</table>")

        If sinFecha > 0 Then
            html.AppendLine($"<p class=""aviso"">{sinFecha} oportunidad(es) de esta situación no tienen fecha prevista de cierre y por eso no entran en el periodo.</p>")
        End If

        ' Resumen: una fila por etapa con el recuento y la suma de ingresos previstos
        html.AppendLine("<h2>Resumen por etapa</h2>")
        html.AppendLine("<table><thead><tr><th>Etapa</th><th class=""num"">Oportunidades</th><th class=""num"">Ingreso previsto</th></tr></thead><tbody>")
        For Each etapa As String In etapasIncluidas
            Dim deEtapa = incluidas.Where(Function(o) o.Etapa = etapa)
            html.AppendLine($"<tr><td>{H(etapa)}</td><td class=""num"">{deEtapa.Count()}</td><td class=""num"">{Euros(Suma(deEtapa))}</td></tr>")
        Next
        html.AppendLine($"<tr class=""total""><td>Total</td><td class=""num"">{incluidas.Count}</td><td class=""num"">{Euros(Suma(incluidas))}</td></tr>")
        html.AppendLine("</tbody></table>")
        Dim sinImporte As Integer = incluidas.Where(Function(o) Not o.IngresoPrevisto.HasValue).Count()
        If sinImporte > 0 Then
            html.AppendLine($"<p class=""vacio"">{sinImporte} oportunidad(es) no tienen ingreso previsto y suman 0 €.</p>")
        End If

        ' Detalle agrupado por etapa
        For Each etapa As String In etapasIncluidas
            Dim deEtapa As List(Of Oportunidad) = incluidas.Where(Function(o) o.Etapa = etapa).ToList()
            Dim esPerdida As Boolean = etapa = "Perdida"
            html.AppendLine($"<h2>{H(etapa)} · {deEtapa.Count} oportunidad(es)</h2>")
            If deEtapa.Count = 0 Then
                html.AppendLine("<p class=""vacio"">No hay oportunidades en esta etapa con los filtros elegidos.</p>")
                Continue For
            End If

            html.Append("<table><thead><tr><th>Id</th><th>Asunto</th><th>Cliente</th><th>Responsable</th><th>Cierre previsto</th>")
            If esPerdida Then html.Append("<th>Motivo de pérdida</th>")
            html.AppendLine("<th class=""num"">Ingreso previsto</th></tr></thead><tbody>")
            For Each o As Oportunidad In deEtapa
                html.Append($"<tr><td>{o.Id}</td><td>{H(o.Asunto)}</td><td>{H(o.NombreCliente)}</td><td>{H(o.NombreResponsable)}</td><td>{Fecha(o.FechaCierreEstimada)}</td>")
                If esPerdida Then html.Append($"<td>{H(o.MotivoPerdida)}</td>")
                html.AppendLine($"<td class=""num"">{Euros(o.IngresoPrevisto)}</td></tr>")
            Next
            Dim columnas As Integer = If(esPerdida, 6, 5)
            html.AppendLine($"</tbody><tfoot><tr><td colspan=""{columnas}"">Subtotal {H(etapa)}</td><td class=""num"">{Euros(Suma(deEtapa))}</td></tr></tfoot></table>")
        Next

        html.AppendLine("</body></html>")
        Return html.ToString()
    End Function


    ' Página sencilla para enseñar un aviso en lugar del informe (error de carga o filtros mal puestos)
    Public Function Aviso(mensaje As String) As String
        Return "<!DOCTYPE html><html lang=""es""><head><meta charset=""utf-8""><meta http-equiv=""X-UA-Compatible"" content=""IE=edge"">" &
               "<style>body{font-family:'Segoe UI',Arial,sans-serif;margin:24px;color:#282828}" &
               "p{background:#fff4e5;border-left:4px solid #e08a00;padding:10px 14px;font-size:15px}</style></head>" &
               $"<body><p>{H(mensaje)}</p></body></html>"
    End Function

    Private Function EnPeriodo(fecha As Date?, desde As Date?, hasta As Date?) As Boolean
        If Not desde.HasValue AndAlso Not hasta.HasValue Then Return True
        If Not fecha.HasValue Then Return False
        If desde.HasValue AndAlso fecha.Value.Date < desde.Value.Date Then Return False
        If hasta.HasValue AndAlso fecha.Value.Date > hasta.Value.Date Then Return False
        Return True
    End Function

    Private Function TextoPeriodo(desde As Date?, hasta As Date?) As String
        If desde.HasValue AndAlso hasta.HasValue Then Return $"del {Fecha(desde)} al {Fecha(hasta)}"
        If desde.HasValue Then Return $"desde el {Fecha(desde)}"
        If hasta.HasValue Then Return $"hasta el {Fecha(hasta)}"
        Return "Sin límite (todas las fechas)"
    End Function

    Private Function Suma(lista As IEnumerable(Of Oportunidad)) As Decimal
        Return lista.Sum(Function(o) o.IngresoPrevisto.GetValueOrDefault())
    End Function

    Private Function Euros(importe As Decimal?) As String
        Return If(importe.HasValue, importe.Value.ToString("C2", Cultura), "—")
    End Function

    Private Function Fecha(valor As Date?) As String
        Return If(valor.HasValue, valor.Value.ToString("dd/MM/yyyy", Cultura), "—")
    End Function

    ' Escapa el texto para que un asunto con < o & no rompa la página
    Private Function H(texto As String) As String
        Return WebUtility.HtmlEncode(If(texto, ""))
    End Function
End Module

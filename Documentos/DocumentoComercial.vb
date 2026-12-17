Imports System.Globalization
Imports System.Net
Imports System.Text

' Genera el documento que se entrega al cliente: el presupuesto o el pedido con sus líneas, la base,
' el IVA y el total. Es una página HTML que se guarda tal cual o se pasa a PDF
Public Module DocumentoComercial
    ' Datos de la empresa que emite el documento. Si cambian, solo hay que tocarlos aquí
    Public Const EmisorNombre As String = "Grupo Rojo S.L."
    Public Const EmisorDireccion As String = "Donostia / San Sebastián (Gipuzkoa)"
    Public Const EmisorContacto As String = "Departamento comercial"

    ' Los importes y fechas siempre en formato español, aunque el Windows esté en otro idioma
    Private ReadOnly Cultura As CultureInfo = CultureInfo.GetCultureInfo("es-ES")

    ' Una línea ya calculada: lo que cuesta sin IVA, el IVA y el total
    Private Class Importe
        Public Property Linea As LineaPedido
        Public Property Base As Decimal
        Public Property Cuota As Decimal
        Public Property Total As Decimal
    End Class

    Public Function Generar(documento As Pedido, lineas As IEnumerable(Of LineaPedido), cliente As Cliente,
                            esPresupuesto As Boolean, generado As DateTime) As String
        Dim tipo As String = If(esPresupuesto, "Presupuesto", "Pedido")

        ' El total de cada línea se calcula igual que en la pantalla, para que el documento dé lo mismo.
        ' La cuota de IVA es lo que va de la base al total de la línea
        Dim importes As List(Of Importe) = lineas.Select(Function(l)
                                                              Dim baseLinea As Decimal = Math.Round(l.Cantidad * l.Precio, 2)
                                                              Dim totalLinea As Decimal = Math.Round(l.Cantidad * l.Precio * (1D + l.Iva / 100D), 2)
                                                              Return New Importe With {.Linea = l, .Base = baseLinea, .Cuota = totalLinea - baseLinea, .Total = totalLinea}
                                                          End Function).ToList()

        Dim html As New StringBuilder()
        html.AppendLine("<!DOCTYPE html>")
        html.AppendLine("<html lang=""es""><head><meta charset=""utf-8"">")
        html.AppendLine($"<title>{tipo} {documento.Id}</title>")
        html.AppendLine("<style>")
        html.AppendLine("@page{size:A4;margin:16mm}")
        html.AppendLine("body{font-family:'Segoe UI',Arial,sans-serif;color:#282828;margin:24px;font-size:13px}")
        html.AppendLine("@media print{body{margin:0}}")
        html.AppendLine(".cabecera{display:flex;justify-content:space-between;align-items:flex-start;border-bottom:3px solid #ff4343;padding-bottom:12px}")
        html.AppendLine(".emisor .nombre{font-size:20px;font-weight:600;color:#c82828}")
        html.AppendLine(".emisor div{color:#555}")
        html.AppendLine(".titulo{text-align:right}")
        html.AppendLine(".titulo h1{margin:0;font-size:26px;color:#282828}")
        html.AppendLine(".titulo .numero{font-size:15px;color:#555}")
        html.AppendLine(".bloques{display:flex;gap:24px;margin:20px 0}")
        html.AppendLine(".bloque{flex:1;background:#f7f7f7;padding:10px 14px;border-radius:4px}")
        html.AppendLine(".bloque h2{font-size:12px;text-transform:uppercase;letter-spacing:.05em;color:#888;margin:0 0 6px 0}")
        html.AppendLine(".bloque .fuerte{font-weight:600;font-size:14px}")
        html.AppendLine("table.datos{border-collapse:collapse}table.datos th{text-align:left;font-weight:normal;color:#666;padding:1px 12px 1px 0}table.datos td{padding:1px 0}")
        html.AppendLine("table.lineas{border-collapse:collapse;width:100%;margin-top:8px}")
        html.AppendLine("table.lineas th{background:#ff4343;color:#fff;text-align:left;padding:7px 10px;font-weight:600}")
        html.AppendLine("table.lineas td{padding:7px 10px;border-bottom:1px solid #e6e6e6;vertical-align:top}")
        html.AppendLine("table.lineas .num{text-align:right;white-space:nowrap}")
        html.AppendLine("table.totales{border-collapse:collapse;margin:14px 0 0 auto;min-width:280px}")
        html.AppendLine("table.totales td{padding:5px 10px}table.totales td.num{text-align:right;white-space:nowrap}")
        html.AppendLine("table.totales tr.total td{font-size:16px;font-weight:600;border-top:2px solid #282828}")
        html.AppendLine(".vacio{color:#666;font-style:italic}")
        html.AppendLine(".nota{margin-top:24px;padding:10px 14px;border-left:4px solid #ff4343;background:#fff4f4}")
        html.AppendLine(".pie{margin-top:28px;color:#888;font-size:11px;border-top:1px solid #e6e6e6;padding-top:8px}")
        html.AppendLine("</style></head><body>")

        ' Cabecera: quién lo emite y qué documento es
        html.AppendLine("<div class=""cabecera"">")
        html.AppendLine($"<div class=""emisor""><div class=""nombre"">{Texto(EmisorNombre)}</div><div>{Texto(EmisorContacto)}</div><div>{Texto(EmisorDireccion)}</div></div>")
        html.AppendLine($"<div class=""titulo""><h1>{tipo}</h1><div class=""numero"">Nº {documento.Id}</div></div>")
        html.AppendLine("</div>")

        ' Cliente y datos del documento
        html.AppendLine("<div class=""bloques"">")
        html.AppendLine("<div class=""bloque""><h2>Cliente</h2>")
        If cliente Is Nothing Then
            html.AppendLine($"<div class=""fuerte"">{Texto(documento.NombreCliente)}</div>")
        Else
            html.AppendLine($"<div class=""fuerte"">{Texto(cliente.Nombre)}</div>")
            ' La persona de contacto solo se pone si no es el mismo nombre de la empresa
            If Not String.IsNullOrWhiteSpace(cliente.Contacto) AndAlso
               Not String.Equals(cliente.Contacto.Trim(), If(cliente.Nombre, "").Trim(), StringComparison.OrdinalIgnoreCase) Then
                html.AppendLine($"<div>A la atención de {Texto(cliente.Contacto)}</div>")
            End If
            Dim direccion As String = TextoDireccion(cliente.Direccion)
            If direccion.Length > 0 Then html.AppendLine($"<div>{Texto(direccion)}</div>")
            If Not String.IsNullOrWhiteSpace(cliente.Correo) Then html.AppendLine($"<div>{Texto(cliente.Correo)}</div>")
            If Not String.IsNullOrWhiteSpace(cliente.Telefono) Then html.AppendLine($"<div>Tel. {Texto(cliente.Telefono)}</div>")
        End If
        html.AppendLine("</div>")

        html.AppendLine($"<div class=""bloque""><h2>Datos del {tipo.ToLower(Cultura)}</h2><table class=""datos"">")
        html.AppendLine($"<tr><th>Número</th><td>{documento.Id}</td></tr>")
        html.AppendLine($"<tr><th>Fecha</th><td>{Fecha(documento.Fecha)}</td></tr>")
        html.AppendLine($"<tr><th>Estado</th><td>{Texto(documento.Estado)}</td></tr>")
        If esPresupuesto Then html.AppendLine($"<tr><th>Válido hasta</th><td>{Fecha(documento.FechaValidez)}</td></tr>")
        If documento.IdOportunidad.HasValue Then html.AppendLine($"<tr><th>Oportunidad</th><td>Nº {documento.IdOportunidad.Value}</td></tr>")
        html.AppendLine("</table></div>")
        html.AppendLine("</div>")

        ' Líneas
        html.AppendLine("<table class=""lineas""><thead><tr><th>Producto</th><th class=""num"">Cantidad</th><th class=""num"">Precio</th><th class=""num"">IVA</th><th class=""num"">Base</th><th class=""num"">Total</th></tr></thead><tbody>")
        If importes.Count = 0 Then
            html.AppendLine($"<tr><td colspan=""6"" class=""vacio"">Este {tipo.ToLower(Cultura)} no tiene líneas.</td></tr>")
        End If
        For Each imp As Importe In importes
            html.AppendLine($"<tr><td>{Texto(imp.Linea.Descripcion)}</td><td class=""num"">{imp.Linea.Cantidad.ToString("N0", Cultura)}</td>" &
                            $"<td class=""num"">{Dinero(imp.Linea.Precio)}</td><td class=""num"">{imp.Linea.Iva} %</td>" &
                            $"<td class=""num"">{Dinero(imp.Base)}</td><td class=""num"">{Dinero(imp.Total)}</td></tr>")
        Next
        html.AppendLine("</tbody></table>")

        ' Totales: la base, el IVA de cada tipo y el total
        html.AppendLine("<table class=""totales"">")
        html.AppendLine($"<tr><td>Base imponible</td><td class=""num"">{Dinero(importes.Sum(Function(i) i.Base))}</td></tr>")
        For Each grupo In importes.GroupBy(Function(i) i.Linea.Iva).OrderBy(Function(g) g.Key)
            html.AppendLine($"<tr><td>IVA {grupo.Key} % sobre {Dinero(grupo.Sum(Function(i) i.Base))}</td><td class=""num"">{Dinero(grupo.Sum(Function(i) i.Cuota))}</td></tr>")
        Next
        html.AppendLine($"<tr class=""total""><td>Total</td><td class=""num"">{Dinero(importes.Sum(Function(i) i.Total))}</td></tr>")
        html.AppendLine("</table>")

        If esPresupuesto Then
            Dim validez As String = If(documento.FechaValidez.HasValue,
                                       $"Este presupuesto es válido hasta el {Fecha(documento.FechaValidez)}.",
                                       "Este presupuesto no tiene fecha de validez.")
            html.AppendLine($"<div class=""nota"">{validez} Para aceptarlo, comuníquenoslo y lo pasaremos a pedido.</div>")
        End If

        html.AppendLine($"<div class=""pie"">{Texto(EmisorNombre)} · Documento generado el {generado.ToString("dd/MM/yyyy", Cultura)} a las {generado.ToString("HH:mm", Cultura)}</div>")
        html.AppendLine("</body></html>")
        Return html.ToString()
    End Function

    Private Function TextoDireccion(direccion As Direccion) As String
        If direccion Is Nothing Then Return ""
        Dim partes As New List(Of String)
        If Not String.IsNullOrWhiteSpace(direccion.Calle) Then partes.Add(direccion.Calle.Trim())
        Dim poblacion As String = $"{direccion.CodigoPostal} {direccion.CiudadProvincia}".Trim()
        If poblacion.Length > 0 Then partes.Add(poblacion)
        Return String.Join(", ", partes)
    End Function

    Private Function Texto(valor As String) As String
        Return WebUtility.HtmlEncode(If(valor, ""))
    End Function

    Private Function Dinero(valor As Decimal) As String
        Return valor.ToString("C2", Cultura)
    End Function

    Private Function Fecha(valor As Date?) As String
        Return If(valor.HasValue, valor.Value.ToString("dd/MM/yyyy", Cultura), "—")
    End Function
End Module

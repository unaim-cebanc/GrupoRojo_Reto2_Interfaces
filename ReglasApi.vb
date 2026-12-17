Public Module ReglasApi
    Public Function ClienteCoincide(cliente As Cliente, id As Integer, nombre As String) As Boolean
        Dim coincideId As Boolean = (id = 0) OrElse cliente.Id = id
        Dim coincideNombre As Boolean = String.IsNullOrEmpty(nombre) OrElse
        (cliente.Nombre IsNot Nothing AndAlso
         cliente.Nombre.Contains(nombre, StringComparison.OrdinalIgnoreCase))
        Return coincideId AndAlso coincideNombre
    End Function

    ' texto: busca en el nombre y, si es un numero, tambien por id.
    ' soloConExistencias: deja fuera los productos que no quedan (cantidad 0)
    Public Function ProductoCoincide(producto As Producto, texto As String, soloConExistencias As Boolean) As Boolean
        Dim idBuscado As Integer
        Dim coincideTexto As Boolean = String.IsNullOrEmpty(texto) OrElse
            (Integer.TryParse(texto, idBuscado) AndAlso producto.Id = idBuscado) OrElse
            (producto.Nombre IsNot Nothing AndAlso
             producto.Nombre.Contains(texto, StringComparison.OrdinalIgnoreCase))
        Dim coincideExistencias As Boolean = Not soloConExistencias OrElse producto.Cantidad > 0
        Return coincideTexto AndAlso coincideExistencias
    End Function


    ' texto: busca en el asunto, en el nombre del cliente y en el del responsable. etapa: vacia = cualquiera.
    ' ocultarPerdidas: lo usa el filtro por defecto, que no enseña las perdidas
    Public Function OportunidadCoincide(oportunidad As Oportunidad, texto As String, etapa As String,
                                        Optional ocultarPerdidas As Boolean = False) As Boolean
        Dim coincideTexto As Boolean = String.IsNullOrEmpty(texto) OrElse
            (oportunidad.Asunto IsNot Nothing AndAlso oportunidad.Asunto.Contains(texto, StringComparison.OrdinalIgnoreCase)) OrElse
            (oportunidad.NombreCliente IsNot Nothing AndAlso oportunidad.NombreCliente.Contains(texto, StringComparison.OrdinalIgnoreCase)) OrElse
            oportunidad.NombreResponsable.Contains(texto, StringComparison.OrdinalIgnoreCase)
        Dim coincideEtapa As Boolean = String.IsNullOrEmpty(etapa) OrElse
            String.Equals(oportunidad.Etapa, etapa, StringComparison.OrdinalIgnoreCase)
        Dim esPerdida As Boolean = String.Equals(oportunidad.Etapa, "Perdida", StringComparison.OrdinalIgnoreCase)
        Return coincideTexto AndAlso coincideEtapa AndAlso Not (ocultarPerdidas AndAlso esPerdida)
    End Function

End Module

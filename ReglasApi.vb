Public Module ReglasApi
    Public Function ClienteCoincide(cliente As Cliente, id As Integer, nombre As String) As Boolean
        Dim coincideId As Boolean = (id = 0) OrElse cliente.Id = id
        Dim coincideNombre As Boolean = String.IsNullOrEmpty(nombre) OrElse
        (cliente.Nombre IsNot Nothing AndAlso
         cliente.Nombre.Contains(nombre, StringComparison.OrdinalIgnoreCase))
        Return coincideId AndAlso coincideNombre
    End Function

    Public Function ProductoCoincide(producto As Producto, id As Integer, nombre As String) As Boolean
        Dim coincideId As Boolean = (id = 0) OrElse producto.Id = id
        Dim coincideNombre As Boolean = String.IsNullOrEmpty(nombre) OrElse
            (producto.Nombre IsNot Nothing AndAlso
             producto.Nombre.Contains(nombre, StringComparison.OrdinalIgnoreCase))
        Return coincideId AndAlso coincideNombre
    End Function


    Public Function OportunidadCoincide(oportunidad As Oportunidad, texto As String, etapa As String) As Boolean
        Dim coincideTexto As Boolean = String.IsNullOrEmpty(texto) OrElse
            (oportunidad.Asunto IsNot Nothing AndAlso oportunidad.Asunto.Contains(texto, StringComparison.OrdinalIgnoreCase)) OrElse
            (oportunidad.NombreCliente IsNot Nothing AndAlso oportunidad.NombreCliente.Contains(texto, StringComparison.OrdinalIgnoreCase))
        Dim coincideEtapa As Boolean = String.IsNullOrEmpty(etapa) OrElse
            String.Equals(oportunidad.Etapa, etapa, StringComparison.OrdinalIgnoreCase)
        Return coincideTexto AndAlso coincideEtapa
    End Function

End Module

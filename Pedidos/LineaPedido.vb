Public Class LineaPedido
    Public Property Id As Integer
    Public Property IdProducto As Integer
    Public Property Descripcion As String
    Public Property Cantidad As Integer
    Public Property Precio As Decimal
    Public Property Iva As Integer = 21
    Public Property Total As Decimal
    Public Property IdPresupuesto As Integer
End Class

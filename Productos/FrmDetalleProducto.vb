Public Class FrmDetalleProducto
    Public Sub New(producto As Producto)
        InitializeComponent()
        Me.Text = "Detalles producto · " & producto.Id
        LblTitulo.Text = producto.Nombre
        TxtNombre.Text = producto.Nombre
        TxtCantidad.Text = producto.Cantidad.ToString("N0")
        TxtPrecio.Text = producto.Precio.ToString("C2")
    End Sub

    Private Sub BtnVolver_Click(sender As Object, e As EventArgs) Handles BtnVolver.Click
        Me.Close()
    End Sub
End Class
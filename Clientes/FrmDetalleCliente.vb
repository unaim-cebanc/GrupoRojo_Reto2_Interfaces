Public Class FrmDetalleCliente
    Public Sub New(cliente As Cliente)
        InitializeComponent()
        Me.Text = "Detalles cliente · " & cliente.Id
        LblTitulo.Text = cliente.Nombre
        TxtNombre.Text = cliente.Nombre
        TxtContacto.Text = cliente.Contacto
        TxtCorreo.Text = cliente.Correo
        TxtTelefono.Text = cliente.Telefono
        TxtCalle.Text = cliente.Direccion.Calle
        TxtCodigoPostal.Text = cliente.Direccion.CodigoPostal
        TxtCiudadProvincia.Text = cliente.Direccion.CiudadProvincia
    End Sub

    Private Sub BtnVolver_Click(sender As Object, e As EventArgs) Handles BtnVolver.Click
        Me.Close()
    End Sub
End Class
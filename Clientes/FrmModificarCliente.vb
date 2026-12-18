Public Class FrmModificarCliente
    Private _id As Integer
    Public Sub New(cliente As Cliente)
        ' Esta llamada es exigida por el diseñador.
        InitializeComponent()
        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        _id = cliente.Id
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
    Private Async Sub BtnGuardar_Click(sender As Object, e As EventArgs) Handles BtnGuardar.Click
        If Not ValidarFormulario() Then Return
        BtnGuardar.Enabled = False
        BtnVolver.Enabled = False
        UseWaitCursor = True
        Try
            Dim nuevoCliente As New Cliente With {
                .Id = _id,
                .Nombre = TxtNombre.Text.Trim(),
                .Contacto = TxtContacto.Text.Trim(),
                .Correo = TxtCorreo.Text.Trim(),
                .Telefono = TxtTelefono.Text.Trim(),
                .Direccion = New Direccion With {
                    .Calle = TxtCalle.Text.Trim(),
                    .CodigoPostal = TxtCodigoPostal.Text.Trim(),
                    .CiudadProvincia = TxtCiudadProvincia.Text.Trim()
                }
            }
            Await Api.ModifcarClienteAsync(nuevoCliente)
        Finally
            BtnGuardar.Enabled = True
            BtnVolver.Enabled = True
            UseWaitCursor = False
            Me.Close()
        End Try
    End Sub

    Private Function ValidarCampo(txt As TextBox, etiqueta As String, min As Integer, max As Integer) As String
        Dim valor As String = txt.Text.Trim()

        If valor.Length = 0 Then
            Return $"{etiqueta} es obligatorio."
        End If
        If valor.Length < min Then
            Return $"{etiqueta} debe tener al menos {min} caracteres."
        End If
        If valor.Length > max Then
            Return $"{etiqueta} no puede superar los {max} caracteres."
        End If

        Return Nothing
    End Function
    Private Function ValidarFormulario() As Boolean
        Dim reglas As (Txt As TextBox, Etiqueta As String, Min As Integer, Max As Integer)() = {
            (TxtNombre, LblNombre.Text, 2, 100),
            (TxtContacto, LblContacto.Text, 2, 100),
            (TxtCorreo, LblCorreo.Text, 5, 100),
            (TxtTelefono, LblTelefono.Text, 9, 20),
            (TxtCalle, LblCalle.Text, 3, 150),
            (TxtCodigoPostal, LblCodigoPostal.Text, 5, 5),
            (TxtCiudadProvincia, LblCiudadProvincia.Text, 2, 100)
        }

        For Each regla In reglas
            Dim mensaje As String = ValidarCampo(regla.Txt, regla.Etiqueta, regla.Min, regla.Max)

            If mensaje IsNot Nothing Then
                MessageBox.Show(mensaje, "Atencion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                regla.Txt.Focus()
                Return False
            End If
        Next

        Return True
    End Function
End Class
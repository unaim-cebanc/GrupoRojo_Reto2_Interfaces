Public Class FrmAñadirProducto
    Private Sub FrmAñadirProducto_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        TxtNombre.Focus()
    End Sub

    Private Async Sub BtnAñadir_Click(sender As Object, e As EventArgs) Handles BtnAñadir.Click
        If Not ValidarFormulario() Then Return

        CambiarEstadoBotones(False)
        Try
            Dim nuevoProducto As New Producto With {
                .Nombre = TxtNombre.Text.Trim(),
                .Cantidad = CInt(NudCantidad.Value),
                .Precio = NudPrecio.Value
            }
            If Await Api.CrearProductoAsync(nuevoProducto) Then
                DialogResult = DialogResult.OK
                Close()
            End If
        Finally
            CambiarEstadoBotones(True)
        End Try
    End Sub

    Private Sub BtnVolver_Click(sender As Object, e As EventArgs) Handles BtnVolver.Click
        Close()
    End Sub

    Private Sub CambiarEstadoBotones(activos As Boolean)
        BtnAñadir.Enabled = activos
        BtnVolver.Enabled = activos
        UseWaitCursor = Not activos
    End Sub

    Private Function ValidarFormulario() As Boolean
        Dim nombre As String = TxtNombre.Text.Trim()
        Dim mensaje As String = Nothing
        Dim control As Control = Nothing

        If nombre.Length = 0 Then
            mensaje = "El nombre es obligatorio."
            control = TxtNombre
        ElseIf nombre.Length < 2 OrElse nombre.Length > 100 Then
            mensaje = "El nombre debe tener entre 2 y 100 caracteres."
            control = TxtNombre
        ElseIf NudPrecio.Value <= 0 Then
            mensaje = "El precio tiene que ser mayor que 0."
            control = NudPrecio
        End If

        If mensaje Is Nothing Then Return True

        MessageBox.Show(mensaje, "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        control.Focus()
        Return False
    End Function
End Class
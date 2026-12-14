Public Class FrmAñadirProducto
    ' Si es Nothing el formulario da de alta; si no, modifica este producto
    Private ReadOnly productoEditado As Producto

    Public Sub New()
        InitializeComponent()
    End Sub

    Public Sub New(producto As Producto)
        Me.New()
        productoEditado = producto

        Text = "Modificar producto"
        LblTitulo.Text = "Modificar producto"
        LblSubtitulo.Text = $"Producto nº {producto.Id}"
        BtnAñadir.Text = "&Guardar cambios"

        TxtNombre.Text = producto.Nombre
        NudCantidad.Value = Math.Clamp(CDec(producto.Cantidad), NudCantidad.Minimum, NudCantidad.Maximum)
        NudPrecio.Value = Math.Clamp(producto.Precio, NudPrecio.Minimum, NudPrecio.Maximum)
    End Sub

    Private Sub FrmAñadirProducto_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        TxtNombre.Focus()
        TxtNombre.SelectAll()
    End Sub

    Private Async Sub BtnAñadir_Click(sender As Object, e As EventArgs) Handles BtnAñadir.Click
        If Not ValidarFormulario() Then Return

        CambiarEstadoBotones(False)
        Try
            Dim producto As New Producto With {
                .Nombre = TxtNombre.Text.Trim(),
                .Cantidad = CInt(NudCantidad.Value),
                .Precio = NudPrecio.Value
            }

            Dim guardado As Boolean
            If productoEditado Is Nothing Then
                guardado = Await Api.CrearProductoAsync(producto)
            Else
                producto.Id = productoEditado.Id
                guardado = Await Api.ModificarProductoAsync(producto)
            End If

            If guardado Then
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
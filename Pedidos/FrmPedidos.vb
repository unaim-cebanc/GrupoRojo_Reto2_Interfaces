Imports System.ComponentModel

Public Class FrmPedidos
    Private ReadOnly pedidos As New BindingList(Of Pedido)

    Private Async Sub FrmPedidos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ConfigurarGrid()
        BtnVerPedido.Enabled = False
        BtnEliminarPedido.Enabled = False
        Await RecargarAsync()
    End Sub

    Private Sub ConfigurarGrid()
        With DgvPedidos
            .AutoGenerateColumns = False
            .Columns.Clear()
        End With

        AgregarColumna("Id", "Id", 60, fijo:=True)
        AgregarColumna("NombreCliente", "Cliente", 200)
        AgregarColumna("Fecha", "Fecha", 100, formato:="dd/MM/yyyy")
        AgregarColumna("Estado", "Estado", 100)
        AgregarColumna("FechaValidez", "Válido hasta", 100, formato:="dd/MM/yyyy")
    End Sub

    Private Sub AgregarColumna(propiedad As String, rotulo As String, ancho As Integer,
                               Optional fijo As Boolean = False,
                               Optional formato As String = Nothing)
        Dim columna As New DataGridViewTextBoxColumn With {
            .Name = propiedad,
            .DataPropertyName = propiedad,
            .HeaderText = rotulo,
            .SortMode = DataGridViewColumnSortMode.NotSortable
        }

        If fijo Then
            columna.AutoSizeMode = DataGridViewAutoSizeColumnMode.None
            columna.Width = ancho
        Else
            columna.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            columna.FillWeight = ancho
        End If

        If formato IsNot Nothing Then
            columna.DefaultCellStyle.Format = formato
        End If

        DgvPedidos.Columns.Add(columna)
    End Sub

    Private Async Function RecargarAsync() As Task
        Try
            ' Pedimos pedidos y clientes a la vez para poner el nombre del cliente
            Dim tareaPedidos = Api.ConsultarPedidosAsync()
            Dim tareaClientes = Api.ConsultarClientesAsync()
            Await Task.WhenAll(tareaPedidos, tareaClientes)

            Dim nombres As New Dictionary(Of Integer, String)
            For Each cliente As Cliente In Await tareaClientes
                nombres(cliente.Id) = cliente.Nombre
            Next

            pedidos.Clear()
            For Each fila As Pedido In Await tareaPedidos
                Dim nombre As String = Nothing
                fila.NombreCliente = If(nombres.TryGetValue(fila.IdCliente, nombre), nombre, $"Cliente {fila.IdCliente}")
                pedidos.Add(fila)
            Next
            DgvPedidos.DataSource = pedidos
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error al cargar los pedidos",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Private Async Sub BtnVerPedido_Click(sender As Object, e As EventArgs) Handles BtnVerPedido.Click
        If DgvPedidos.CurrentRow Is Nothing Then Return
        Dim seleccionado As Pedido = TryCast(DgvPedidos.CurrentRow.DataBoundItem, Pedido)
        If seleccionado Is Nothing Then Return
        Try
            Dim pedido As Pedido = Await Api.ConsultarPedidoPorId(seleccionado.Id)
            pedido.NombreCliente = seleccionado.NombreCliente
            Dim lineas As List(Of LineaPedido) = Await Api.ConsultarLineasPedidoAsync(pedido.Id)
            Using ventana As New FrmDetallePedido(pedido, lineas)
                ventana.ShowDialog(Me)
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error al cargar el pedido",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Async Sub BtnCrearPedido_Click(sender As Object, e As EventArgs) Handles BtnCrearPedido.Click
        Using ventana As New FrmAñadirPedido()
            If ventana.ShowDialog(Me) = DialogResult.OK Then Await RecargarAsync()
        End Using
    End Sub

    Private Sub DgvPedidos_SelectionChanged(sender As Object, e As EventArgs) Handles DgvPedidos.SelectionChanged
        Dim haySeleccion As Boolean = DgvPedidos.CurrentRow IsNot Nothing
        BtnVerPedido.Enabled = haySeleccion
        BtnEliminarPedido.Enabled = haySeleccion
    End Sub

    Private Async Sub BtnEliminarPedido_Click(sender As Object, e As EventArgs) Handles BtnEliminarPedido.Click
        If DgvPedidos.CurrentRow Is Nothing Then Return
        Dim seleccionado As Pedido = TryCast(DgvPedidos.CurrentRow.DataBoundItem, Pedido)
        If seleccionado Is Nothing Then Return
        If Not ConfirmarEliminar(seleccionado) Then Return

        BtnEliminarPedido.Enabled = False
        Try
            If Await Api.EliminarPedidoAsync(seleccionado.Id) Then Await RecargarAsync()
        Finally
            BtnEliminarPedido.Enabled = DgvPedidos.CurrentRow IsNot Nothing
        End Try
    End Sub

    Private Function ConfirmarEliminar(pedido As Pedido) As Boolean
        Dim ventana As New TaskDialogPage() With {
            .Caption = "Eliminar pedido",
            .Heading = $"¿Eliminar el pedido {pedido.Id}?",
            .Text = $"Se borrará el pedido de {pedido.NombreCliente} y todas sus líneas. Esta acción no se puede deshacer.",
            .Icon = TaskDialogIcon.Warning,
            .AllowCancel = True
        }
        Dim btnEliminar As New TaskDialogButton("&Eliminar")
        Dim btnCancelar As New TaskDialogButton("&Cancelar")
        ventana.Buttons.Add(btnEliminar)
        ventana.Buttons.Add(btnCancelar)
        Return TaskDialog.ShowDialog(Me, ventana) Is btnEliminar
    End Function

    Private Sub DgvPedidos_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvPedidos.CellDoubleClick
        If e.RowIndex >= 0 Then BtnVerPedido.PerformClick()
    End Sub

    Private Async Sub BtnRecargar_Click(sender As Object, e As EventArgs) Handles BtnRecargar.Click
        BtnRecargar.Enabled = False
        Try
            Await RecargarAsync()
        Finally
            BtnRecargar.Enabled = True
        End Try
    End Sub

    Private Sub BtnSalir_Click(sender As Object, e As EventArgs) Handles BtnSalir.Click
        If MostrarSalir() Then Me.Close()
    End Sub

    Private Function MostrarSalir() As Boolean
        Dim ventana As New TaskDialogPage() With {
            .Caption = "Salir",
            .Heading = "¿Salir?",
            .Text = "¿Seguro que quieres salir?",
            .Icon = TaskDialogIcon.Information,
            .AllowCancel = True
        }
        Dim btnSalir As New TaskDialogButton("&Salir")
        Dim btnVolver As New TaskDialogButton("&Volver")
        ventana.Buttons.Add(btnSalir)
        ventana.Buttons.Add(btnVolver)
        Return TaskDialog.ShowDialog(Me, ventana) Is btnSalir
    End Function
End Class

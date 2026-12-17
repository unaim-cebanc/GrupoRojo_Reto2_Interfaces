Imports System.ComponentModel
Imports System.Drawing
Imports System.Linq

Public Class FrmPresupuestos
    Private ReadOnly presupuestos As New BindingList(Of Pedido)

    ' Incluye "Cancelado" para que los presupuestos cancelados (manuales o por oportunidad perdida)
    ' sigan visibles en la lista marcados como Cancelado.
    Private ReadOnly estadosPresupuesto As String() = {"Borrador", "Enviado", "Rechazado", "Cancelado"}

    Private Async Sub FrmPresupuestos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ConfigurarGrid()
        BtnVerPresupuesto.Enabled = False
        BtnEliminarPresupuesto.Enabled = False
        Await RecargarAsync()
    End Sub

    Private Sub ConfigurarGrid()
        With DgvPresupuestos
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

        DgvPresupuestos.Columns.Add(columna)
    End Sub

    Private Async Function RecargarAsync() As Task
        Try
            ' Pedimos presupuestos y clientes a la vez para poner el nombre del cliente
            Dim tareaPedidos = Api.ConsultarPedidosAsync()
            Dim tareaClientes = Api.ConsultarClientesAsync()
            Await Task.WhenAll(tareaPedidos, tareaClientes)

            Dim nombres As New Dictionary(Of Integer, String)
            For Each cliente As Cliente In Await tareaClientes
                nombres(cliente.Id) = cliente.Nombre
            Next

            presupuestos.Clear()
            For Each fila As Pedido In Await tareaPedidos
                If Not estadosPresupuesto.Contains(fila.Estado) Then Continue For

                Dim nombre As String = Nothing
                fila.NombreCliente = If(nombres.TryGetValue(fila.IdCliente, nombre), nombre, $"Cliente {fila.IdCliente}")
                presupuestos.Add(fila)
            Next
            DgvPresupuestos.DataSource = presupuestos
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error al cargar los presupuestos",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Private Sub DgvPresupuestos_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DgvPresupuestos.CellFormatting
        If e.RowIndex < 0 Then Return
        Dim fila As Pedido = TryCast(DgvPresupuestos.Rows(e.RowIndex).DataBoundItem, Pedido)
        If fila Is Nothing Then Return

        If String.Equals(fila.Estado, "Cancelado", StringComparison.OrdinalIgnoreCase) Then
            e.CellStyle.ForeColor = Color.DarkRed
            e.CellStyle.BackColor = Color.MistyRose
        End If
    End Sub

    Private Async Sub BtnVerPresupuesto_Click(sender As Object, e As EventArgs) Handles BtnVerPresupuesto.Click
        If DgvPresupuestos.CurrentRow Is Nothing Then Return
        Dim seleccionado As Pedido = TryCast(DgvPresupuestos.CurrentRow.DataBoundItem, Pedido)
        If seleccionado Is Nothing Then Return
        Try
            Dim presupuesto As Pedido = Await Api.ConsultarPedidoPorId(seleccionado.Id)
            presupuesto.NombreCliente = seleccionado.NombreCliente
            Dim lineas As List(Of LineaPedido) = Await Api.ConsultarLineasPedidoAsync(presupuesto.Id)
            Using ventana As New FrmDetallePresupuesto(presupuesto, lineas)
                If ventana.ShowDialog(Me) = DialogResult.OK Then
                    Await RecargarAsync()
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error al cargar el presupuesto",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Async Sub BtnCrearPresupuesto_Click(sender As Object, e As EventArgs) Handles BtnCrearPresupuesto.Click
        Using ventana As New FrmAñadirPresupuesto()
            If ventana.ShowDialog(Me) = DialogResult.OK Then Await RecargarAsync()
        End Using
    End Sub

    Private Sub DgvPresupuestos_SelectionChanged(sender As Object, e As EventArgs) Handles DgvPresupuestos.SelectionChanged
        Dim haySeleccion As Boolean = DgvPresupuestos.CurrentRow IsNot Nothing
        BtnVerPresupuesto.Enabled = haySeleccion
        BtnEliminarPresupuesto.Enabled = haySeleccion
    End Sub

    Private Async Sub BtnEliminarPresupuesto_Click(sender As Object, e As EventArgs) Handles BtnEliminarPresupuesto.Click
        If DgvPresupuestos.CurrentRow Is Nothing Then Return
        Dim seleccionado As Pedido = TryCast(DgvPresupuestos.CurrentRow.DataBoundItem, Pedido)
        If seleccionado Is Nothing Then Return
        If Not ConfirmarEliminar(seleccionado) Then Return

        BtnEliminarPresupuesto.Enabled = False
        Try
            If Await Api.EliminarPedidoAsync(seleccionado.Id) Then Await RecargarAsync()
        Finally
            BtnEliminarPresupuesto.Enabled = DgvPresupuestos.CurrentRow IsNot Nothing
        End Try
    End Sub

    Private Function ConfirmarEliminar(presupuesto As Pedido) As Boolean
        Dim ventana As New TaskDialogPage() With {
            .Caption = "Eliminar presupuesto",
            .Heading = $"¿Eliminar el presupuesto {presupuesto.Id}?",
            .Text = $"Se borrará el presupuesto de {presupuesto.NombreCliente} y todas sus líneas. Esta acción no se puede deshacer.",
            .Icon = TaskDialogIcon.Warning,
            .AllowCancel = True
        }
        Dim btnEliminar As New TaskDialogButton("&Eliminar")
        Dim btnCancelar As New TaskDialogButton("&Cancelar")
        ventana.Buttons.Add(btnEliminar)
        ventana.Buttons.Add(btnCancelar)
        Return TaskDialog.ShowDialog(Me, ventana) Is btnEliminar
    End Function

    Private Sub DgvPresupuestos_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvPresupuestos.CellDoubleClick
        If e.RowIndex >= 0 Then BtnVerPresupuesto.PerformClick()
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
Imports System.ComponentModel

Public Class FrmAñadirPresupuesto
    Private ReadOnly lineas As New BindingList(Of LineaPedido)
    Private oportunidades As New List(Of Oportunidad)

    Private Async Sub FrmAñadirPresupuesto_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ConfigurarGrid()
        DgvLineas.DataSource = lineas
        CmbEstado.SelectedIndex = 0
        DtpValidez.Value = DtpFecha.Value.AddMonths(1)
        BtnAñadir.Enabled = False
        Try
            Dim tareaClientes = Api.ConsultarClientesAsync()
            Dim tareaOportunidades = Api.ConsultarOportunidadesAsync()
            Dim tareaProductos = Api.ConsultarProductosAsync()
            Await Task.WhenAll(tareaClientes, tareaOportunidades, tareaProductos)

            oportunidades = Await tareaOportunidades
            CmbProducto.DisplayMember = "Nombre"
            CmbProducto.DataSource = Await tareaProductos
            CmbCliente.DisplayMember = "Nombre"
            CmbCliente.DataSource = Await tareaClientes
            BtnAñadir.Enabled = True
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error al cargar los datos",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            Me.Close()
        End Try
    End Sub

    Private Sub ConfigurarGrid()
        DgvLineas.AutoGenerateColumns = False
        DgvLineas.Columns.Clear()
        AgregarColumna("Descripcion", "Producto", 200)
        AgregarColumna("Cantidad", "Cantidad", 70, "N0")
        AgregarColumna("Precio", "Precio", 80, "C2")
        AgregarColumna("Iva", "IVA %", 60, "N0")
        AgregarColumna("Total", "Total", 90, "C2")
    End Sub

    Private Sub AgregarColumna(propiedad As String, rotulo As String, ancho As Integer,
                               Optional formato As String = Nothing)
        Dim columna As New DataGridViewTextBoxColumn With {
            .Name = propiedad,
            .DataPropertyName = propiedad,
            .HeaderText = rotulo,
            .SortMode = DataGridViewColumnSortMode.NotSortable,
            .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
            .FillWeight = ancho
        }
        If formato IsNot Nothing Then
            columna.DefaultCellStyle.Format = formato
            columna.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        End If
        DgvLineas.Columns.Add(columna)
    End Sub

    ' Al cambiar de cliente solo se ofrecen sus oportunidades
    Private Sub CmbCliente_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CmbCliente.SelectedIndexChanged
        Dim cliente As Cliente = TryCast(CmbCliente.SelectedItem, Cliente)
        If cliente Is Nothing Then Return

        Dim lista As New List(Of Oportunidad) From {New Oportunidad With {.Id = 0, .Asunto = "(Sin oportunidad)"}}
        lista.AddRange(oportunidades.Where(Function(o) o.IdCliente = cliente.Id))
        CmbOportunidad.DisplayMember = "Asunto"
        CmbOportunidad.DataSource = lista
    End Sub

    Private Sub BtnAgregarLinea_Click(sender As Object, e As EventArgs) Handles BtnAgregarLinea.Click
        Dim producto As Producto = TryCast(CmbProducto.SelectedItem, Producto)
        If producto Is Nothing Then Return

        Dim cantidad As Integer = CInt(NudCantidad.Value)
        Dim linea As New LineaPedido With {
            .IdProducto = producto.Id,
            .Descripcion = producto.Nombre,
            .Cantidad = cantidad,
            .Precio = producto.Precio
        }
        linea.Total = Math.Round(cantidad * linea.Precio * (1 + linea.Iva / 100D), 2)
        lineas.Add(linea)
        ActualizarTotal()
    End Sub

    Private Sub BtnQuitarLinea_Click(sender As Object, e As EventArgs) Handles BtnQuitarLinea.Click
        If DgvLineas.CurrentRow Is Nothing Then Return
        lineas.RemoveAt(DgvLineas.CurrentRow.Index)
        ActualizarTotal()
    End Sub

    Private Sub ActualizarTotal()
        LblTotal.Text = "Total: " & lineas.Sum(Function(l) l.Total).ToString("C2")
    End Sub

    Private Function ValidarFormulario() As Boolean
        Dim mensaje As String = Nothing
        If CmbCliente.SelectedItem Is Nothing Then
            mensaje = "Selecciona un cliente."
        ElseIf DtpValidez.Value.Date < DtpFecha.Value.Date Then
            mensaje = "La fecha de validez no puede ser anterior a la fecha del presupuesto."
        ElseIf lineas.Count = 0 Then
            mensaje = "Añade al menos una línea al presupuesto."
        End If

        If mensaje IsNot Nothing Then
            MessageBox.Show(mensaje, "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        Return True
    End Function

    Private Async Sub BtnAñadir_Click(sender As Object, e As EventArgs) Handles BtnAñadir.Click
        If Not ValidarFormulario() Then Return
        BtnAñadir.Enabled = False
        BtnVolver.Enabled = False
        UseWaitCursor = True
        Dim creado As Boolean = False
        Try
            Dim oportunidad As Oportunidad = TryCast(CmbOportunidad.SelectedItem, Oportunidad)
            Dim nuevo As New Pedido With {
                .IdCliente = DirectCast(CmbCliente.SelectedItem, Cliente).Id,
                .IdOportunidad = If(oportunidad Is Nothing OrElse oportunidad.Id = 0, CType(Nothing, Integer?), oportunidad.Id),
                .Fecha = DtpFecha.Value.Date,
                .Estado = CmbEstado.Text,
                .FechaValidez = DtpValidez.Value.Date
            }
            creado = Await Api.CrearPedidoAsync(nuevo, lineas)
        Finally
            BtnAñadir.Enabled = True
            BtnVolver.Enabled = True
            UseWaitCursor = False
        End Try
        If creado Then
            DialogResult = DialogResult.OK
            Me.Close()
        End If
    End Sub

    Private Sub BtnVolver_Click(sender As Object, e As EventArgs) Handles BtnVolver.Click
        Me.Close()
    End Sub
End Class
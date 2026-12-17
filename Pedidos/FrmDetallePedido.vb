Imports System.ComponentModel

Public Class FrmDetallePedido
    Public Sub New(pedido As Pedido, lineas As List(Of LineaPedido))
        InitializeComponent()
        Me.Text = "Detalles pedido · " & pedido.Id
        LblTitulo.Text = "Pedido " & pedido.Id
        TxtCliente.Text = pedido.NombreCliente
        TxtFecha.Text = If(pedido.Fecha.HasValue, pedido.Fecha.Value.ToString("dd/MM/yyyy"), "")
        TxtEstado.Text = pedido.Estado
        TxtValidez.Text = If(pedido.FechaValidez.HasValue, pedido.FechaValidez.Value.ToString("dd/MM/yyyy"), "")

        ConfigurarGrid()
        DgvLineas.DataSource = New BindingList(Of LineaPedido)(lineas)
        LblTotal.Text = "Total: " & lineas.Sum(Function(l) l.Total).ToString("C2")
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

    Private Sub BtnVolver_Click(sender As Object, e As EventArgs) Handles BtnVolver.Click
        Me.Close()
    End Sub
End Class

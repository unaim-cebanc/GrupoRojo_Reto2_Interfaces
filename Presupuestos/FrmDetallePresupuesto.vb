Imports System.ComponentModel

Public Class FrmDetallePresupuesto
    Public Sub New(presupuesto As Pedido, lineas As List(Of LineaPedido))
        InitializeComponent()
        Me.Text = "Detalles presupuesto · " & presupuesto.Id
        LblTitulo.Text = "Presupuesto " & presupuesto.Id
        TxtCliente.Text = presupuesto.NombreCliente
        TxtFecha.Text = If(presupuesto.Fecha.HasValue, presupuesto.Fecha.Value.ToString("dd/MM/yyyy"), "")
        TxtEstado.Text = presupuesto.Estado
        TxtValidez.Text = If(presupuesto.FechaValidez.HasValue, presupuesto.FechaValidez.Value.ToString("dd/MM/yyyy"), "")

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
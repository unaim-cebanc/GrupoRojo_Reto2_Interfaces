Imports System.ComponentModel

Public Class FrmDetallePedido
    Private ReadOnly _pedido As Pedido
    Private ReadOnly _lineas As List(Of LineaPedido)

    Public Sub New(pedido As Pedido, lineas As List(Of LineaPedido))
        InitializeComponent()
        _pedido = pedido
        _lineas = lineas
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

    ' Saca el pedido en HTML o PDF para dárselo al cliente
    Private Async Sub BtnDocumento_Click(sender As Object, e As EventArgs) Handles BtnDocumento.Click
        BtnDocumento.Enabled = False
        Try
            Dim html As String = Await GenerarDocumentoAsync()
            If html Is Nothing Then Return
            Await ExportarDocumento.ExportarAsync(Me, html, $"pedido-{_pedido.Id}", "Documento del pedido")
        Finally
            BtnDocumento.Enabled = True
        End Try
    End Sub

    ' Los datos completos del cliente (dirección, correo...) se piden a la API en el momento
    Private Async Function GenerarDocumentoAsync() As Task(Of String)
        Dim cliente As Cliente
        UseWaitCursor = True
        Try
            cliente = Await Api.ConsultarClientePorId(_pedido.IdCliente)
        Catch ex As Exception
            UseWaitCursor = False
            MessageBox.Show(Me, "No se han podido cargar los datos del cliente." & Environment.NewLine & Environment.NewLine & ex.Message,
                            "Documento del pedido", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
        UseWaitCursor = False
        Return DocumentoComercial.Generar(_pedido, _lineas, cliente, esPresupuesto:=False, DateTime.Now)
    End Function

    Private Sub BtnVolver_Click(sender As Object, e As EventArgs) Handles BtnVolver.Click
        Me.Close()
    End Sub
End Class

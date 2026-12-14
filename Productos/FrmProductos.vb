Imports System.ComponentModel

Public Class FrmProductos
    Private ReadOnly productos As New BindingList(Of Producto)
    Private idAplicado As Integer = 0
    Private nombreAplicado As String = ""

    Private Async Sub FrmProductos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ConfigurarGrid()
        BtnModificarProducto.Enabled = False
        BtnVerProducto.Enabled = False
        Await RecargarAsync()
    End Sub

    Private Sub ConfigurarGrid()
        With DgvProductos
            .AutoGenerateColumns = False
            .Columns.Clear()
        End With

        AgregarColumna("Id", "Id", 60, fijo:=True)
        AgregarColumna("Nombre", "Nombre", 200)
        AgregarColumna("Cantidad", "Existencias", 80, formato:="N0")
        AgregarColumna("Precio", "Precio", 80, formato:="C2")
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
            columna.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        End If

        DgvProductos.Columns.Add(columna)
    End Sub

    Private Sub ActualizarTabla()
        Dim visibles As New BindingList(Of Producto)
        For Each producto As Producto In productos
            If ProductoCoincide(producto, idAplicado, nombreAplicado) Then
                visibles.Add(producto)
            End If
        Next
        DgvProductos.DataSource = visibles
    End Sub

    Private Async Function RecargarAsync() As Task
        Try
            Dim nuevas = Await Api.ConsultarProductosAsync()
            productos.Clear()
            For Each fila As Producto In nuevas
                productos.Add(fila)
            Next
            ActualizarTabla()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error al cargar los productos",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Private Async Sub BtnVerProducto_Click(sender As Object, e As EventArgs) Handles BtnVerProducto.Click
        If DgvProductos.CurrentRow Is Nothing Then Return
        Dim seleccionado As Producto = TryCast(DgvProductos.CurrentRow.DataBoundItem, Producto)
        If seleccionado Is Nothing Then Return
        Try
            Dim producto As Producto = Await Api.ConsultarProductoPorId(seleccionado.Id)
            Using ventana As New FrmDetalleProducto(producto)
                ventana.ShowDialog(Me)
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error al cargar el producto",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub DgvProductos_SelectionChanged(sender As Object, e As EventArgs) Handles DgvProductos.SelectionChanged
        Dim haySeleccion As Boolean = DgvProductos.CurrentRow IsNot Nothing
        BtnModificarProducto.Enabled = haySeleccion
        BtnVerProducto.Enabled = haySeleccion
    End Sub

    Private Sub DgvProductos_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvProductos.CellDoubleClick
        If e.RowIndex >= 0 Then BtnVerProducto.PerformClick()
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

    Private Async Sub BtnCrearProducto_Click(sender As Object, e As EventArgs) Handles BtnCrearProducto.Click
        Using ventana As New FrmAñadirProducto()
            If ventana.ShowDialog(Me) = DialogResult.OK Then
                Await RecargarAsync()
            End If
        End Using
    End Sub

    Private Async Sub BtnModificarProducto_Click(sender As Object, e As EventArgs) Handles BtnModificarProducto.Click
        If DgvProductos.CurrentRow Is Nothing Then Return
        Dim seleccionado As Producto = TryCast(DgvProductos.CurrentRow.DataBoundItem, Producto)
        If seleccionado Is Nothing Then Return
        Try
            Dim producto As Producto = Await Api.ConsultarProductoPorId(seleccionado.Id)
            Using ventana As New FrmAñadirProducto(producto)
                If ventana.ShowDialog(Me) = DialogResult.OK Then
                    Await RecargarAsync()
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error al cargar el producto",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub



End Class
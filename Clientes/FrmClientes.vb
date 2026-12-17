Imports System.ComponentModel
Imports System.IO

Public Class FrmClientes
    Private ReadOnly clientes As New BindingList(Of Cliente)
    Private _textoAplicado As String = ""
    Private _postal As String = ""
    Private Sub BtnVolver_Click(sender As Object, e As EventArgs) Handles BtnVolver.Click
        Me.Close()
    End Sub
    Private Async Sub FrmClientes_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ConfigurarGrid()
        BtnModificarCliente.Enabled = False
        BtnVerCliente.Enabled = False
        BtnEliminarCliente.Enabled = False
        Await RecargarAsync()
    End Sub
    Private Sub ConfigurarGrid()
        With DgvClientes
            .AutoGenerateColumns = False
            .Columns.Clear()
        End With

        AgregarColumna("Id", "Id", 60, fijo:=True)
        AgregarColumna("Nombre", "Nombre", 120)
        AgregarColumna("Contacto", "Contacto", 120)
        AgregarColumna("Correo", "Correo", 140)
        AgregarColumna("Telefono", "Teléfono", 90)
    End Sub
    Private Sub AgregarColumna(propiedad As String, rotulo As String, ancho As Integer,
                           Optional fijo As Boolean = False)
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

        DgvClientes.Columns.Add(columna)
    End Sub
    Private Async Sub BtnVerCliente_Click(sender As Object, e As EventArgs) Handles BtnVerCliente.Click
        If DgvClientes.CurrentRow Is Nothing Then Return
        Dim seleccionado As Cliente = TryCast(DgvClientes.CurrentRow.DataBoundItem, Cliente)
        If seleccionado Is Nothing Then Return
        Try
            Dim cliente As Cliente = Await Api.ConsultarClientePorId(seleccionado.Id)
            Using ventana As New FrmDetalleCliente(cliente)
                ventana.ShowDialog(Me)
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error al cargar el cliente",
                    MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Async Sub BtnModificarCliente_Click(sender As Object, e As EventArgs) Handles BtnModificarCliente.Click
        If DgvClientes.CurrentRow Is Nothing Then Return
        Dim seleccionado As Cliente = TryCast(DgvClientes.CurrentRow.DataBoundItem, Cliente)
        If seleccionado Is Nothing Then Return
        Try
            Dim cliente As Cliente = Await Api.ConsultarClientePorId(seleccionado.Id)
            Using ventana As New FrmModificarCliente(cliente)
                ventana.ShowDialog(Me)
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error al cargar el cliente",
                    MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub DgvClientes_SelectionChanged(sender As Object, e As EventArgs) Handles DgvClientes.SelectionChanged
        Dim haySeleccion As Boolean = DgvClientes.CurrentRow IsNot Nothing
        BtnModificarCliente.Enabled = haySeleccion
        BtnVerCliente.Enabled = haySeleccion
        BtnEliminarCliente.Enabled = haySeleccion
    End Sub
    Private Async Sub BtnEliminarCliente_Click(sender As Object, e As EventArgs) Handles BtnEliminarCliente.Click
        If DgvClientes.CurrentRow Is Nothing Then Return
        Dim seleccionado As Cliente = TryCast(DgvClientes.CurrentRow.DataBoundItem, Cliente)
        If seleccionado Is Nothing Then Return
        If Not ConfirmarEliminar(seleccionado) Then Return

        BtnEliminarCliente.Enabled = False
        Try
            If Await Api.EliminarClienteAsync(seleccionado.Id) Then Await RecargarAsync()
        Finally
            BtnEliminarCliente.Enabled = DgvClientes.CurrentRow IsNot Nothing
        End Try
    End Sub
    Private Function ConfirmarEliminar(cliente As Cliente) As Boolean
        Dim ventana As New TaskDialogPage() With {
            .Caption = "Eliminar cliente",
            .Heading = $"¿Eliminar el cliente {cliente.Nombre}?",
            .Text = "Solo se puede eliminar un cliente sin oportunidades ni presupuestos. Esta acción no se puede deshacer.",
            .Icon = TaskDialogIcon.Warning,
            .AllowCancel = True
        }
        Dim btnEliminar As New TaskDialogButton("&Eliminar")
        Dim btnCancelar As New TaskDialogButton("&Cancelar")
        ventana.Buttons.Add(btnEliminar)
        ventana.Buttons.Add(btnCancelar)
        Return TaskDialog.ShowDialog(Me, ventana) Is btnEliminar
    End Function
    Private Sub DgvClientes_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvClientes.CellDoubleClick
        If e.RowIndex >= 0 Then BtnVerCliente.PerformClick()
    End Sub
    Private Async Sub BtnRecargar_Click(sender As Object, e As EventArgs) Handles BtnRecargar.Click
        Await RecargarAsync()
    End Sub
    Private Sub BtnCrearCliente_Click(sender As Object, e As EventArgs) Handles BtnCrearCliente.Click
        Using ventana As New FrmAñadirCliente()
            ventana.ShowDialog(Me)
        End Using
    End Sub
    Private Async Function RecargarAsync(Optional altaGuardada As Boolean = False) As Task
        BtnCrearCliente.Enabled = False
        BtnModificarCliente.Enabled = False
        BtnVerCliente.Enabled = False
        BtnEliminarCliente.Enabled = False
        BtnRecargar.Enabled = False
        BtnVolver.Enabled = False
        UseWaitCursor = True
        Try
            Dim nuevas = Await Api.ConsultarClientesAsync()
            clientes.Clear()
            For Each fila As Cliente In nuevas
                clientes.Add(fila)
            Next
            ActualizarOpcionesPostal()
            ActualizarListado()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error al cargar los clientes",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            BtnCrearCliente.Enabled = True
            Dim haySeleccion As Boolean = DgvClientes.CurrentRow IsNot Nothing
            BtnModificarCliente.Enabled = haySeleccion
            BtnVerCliente.Enabled = haySeleccion
            BtnEliminarCliente.Enabled = haySeleccion
            BtnRecargar.Enabled = True
            BtnVolver.Enabled = True
            UseWaitCursor = False
        End Try
    End Function
    Private Sub ActualizarOpcionesPostal()
        Dim postalAnterior As String = _postal
        Dim codigosPostales As New SortedSet(Of String)(StringComparer.OrdinalIgnoreCase)

        For Each cliente As Cliente In clientes
            If cliente IsNot Nothing AndAlso cliente.Direccion IsNot Nothing AndAlso
               Not String.IsNullOrWhiteSpace(cliente.Direccion.CodigoPostal) Then
                codigosPostales.Add(cliente.Direccion.CodigoPostal.Trim())
            End If
        Next

        CmbPostal.BeginUpdate()
        Try
            CmbPostal.Items.Clear()
            CmbPostal.Items.Add("Todos")
            For Each codigoPostal As String In codigosPostales
                CmbPostal.Items.Add(codigoPostal)
            Next

            If String.IsNullOrWhiteSpace(postalAnterior) Then
                CmbPostal.SelectedIndex = 0
            Else
                Dim indicePostal As Integer = CmbPostal.Items.IndexOf(postalAnterior)
                If indicePostal >= 0 Then
                    CmbPostal.SelectedIndex = indicePostal
                Else
                    CmbPostal.SelectedIndex = 0
                    _postal = ""
                End If
            End If
        Finally
            CmbPostal.EndUpdate()
        End Try
    End Sub
    Private Sub ActualizarListado()
        Dim visibles As New BindingList(Of Cliente)
        For Each cliente As Cliente In clientes
            If Coincide(cliente, _textoAplicado, _postal) Then
                visibles.Add(cliente)
            End If
        Next
        DgvClientes.DataSource = visibles
        LblResultados.Text = visibles.Count.ToString() & " de " &
            clientes.Count.ToString() & " clientes recibidos."

        If clientes.Count = 0 Then
            LblResultados.Text = "El servicio no tiene clientes."
        ElseIf visibles.Count = 0 Then
            LblResultados.Text = "0 de " & clientes.Count.ToString() &
                " incidencias. Cambia la búsqueda o pulsa Limpiar filtros."
        End If
        BtnVerCliente.Enabled = visibles.Count > 0
    End Sub
    Public Function Coincide(cliente As Cliente, texto As String,
                             postal As String) As Boolean
        If cliente Is Nothing Then Return False

        Dim nombre As String = If(cliente.Nombre, "")
        Dim codigoPostal As String = If(cliente.Direccion?.CodigoPostal, "").Trim()
        Dim coincideTexto As Boolean = String.IsNullOrWhiteSpace(texto) OrElse
            nombre.IndexOf(texto, StringComparison.OrdinalIgnoreCase) >= 0 OrElse
            codigoPostal.IndexOf(texto, StringComparison.OrdinalIgnoreCase) >= 0
        Dim coincidePostal As Boolean = String.IsNullOrWhiteSpace(postal) OrElse
            String.Equals(codigoPostal, postal.Trim(), StringComparison.OrdinalIgnoreCase)
        Return coincideTexto AndAlso coincidePostal
    End Function
    Private Sub BtnAplicar_Click(sender As Object, e As EventArgs) Handles BtnAplicar.Click
        _textoAplicado = TxtBuscar.Text.Trim()
        _postal = If(CmbPostal.SelectedIndex > 0 AndAlso CmbPostal.SelectedItem IsNot Nothing,
                     CmbPostal.SelectedItem.ToString().Trim(), "")
        ActualizarListado()
    End Sub
    Private Sub BtnLimpiarFiltros_Click(sender As Object, e As EventArgs) Handles BtnLimpiarFiltros.Click
        TxtBuscar.Clear()
        If CmbPostal.Items.Count > 0 Then CmbPostal.SelectedIndex = 0
        _textoAplicado = ""
        _postal = ""
        ActualizarListado()
    End Sub
End Class


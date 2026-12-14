Imports System.ComponentModel
Imports System.IO

Public Class FrmClientes
    Private ReadOnly clientes As New BindingList(Of Cliente)
    Private idAplicado As Integer = 0
    Private nombreAplicado As String = ""
    Private Async Sub BtnSalir_Click(sender As Object, e As EventArgs) Handles BtnSalir.Click
        If MostrarSalir() Then
            Await EjecutarLogger(False)
            Me.Close()
        End If
    End Sub
    Private Async Sub FrmClientes_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ConfigurarGrid()
        BtnModificarCliente.Enabled = False
        BtnVerCliente.Enabled = False
        Await EjecutarLogger(True)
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
    Private Sub ActualizarTabla()
        Dim visibles As New BindingList(Of Cliente)
        For Each cliente As Cliente In clientes
            If ClienteCoincide(cliente, idAplicado, nombreAplicado) Then
                visibles.Add(cliente)
            End If
        Next
        DgvClientes.DataSource = visibles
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
            columna.FillWeight = ancho   ' proporción relativa entre columnas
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
    End Sub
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
        BtnRecargar.Enabled = False
        BtnSalir.Enabled = False
        UseWaitCursor = True
        Try
            Dim nuevas = Await Api.ConsultarClientesAsync()
            clientes.Clear()
            For Each fila As Cliente In nuevas
                clientes.Add(fila)
            Next
            ActualizarTabla()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error al cargar los clientes",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            BtnCrearCliente.Enabled = True
            BtnModificarCliente.Enabled = True
            BtnVerCliente.Enabled = True
            BtnRecargar.Enabled = True
            BtnSalir.Enabled = True
            UseWaitCursor = False
        End Try
    End Function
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
    Private Async Function EjecutarLogger(inicio As Boolean) As Task
        Dim jarPath As String = Path.Combine(AppContext.BaseDirectory, "lib", "logger.jar")
        Debug.WriteLine(jarPath)
        Dim psi As New ProcessStartInfo()
        psi.FileName = "java"
        psi.Arguments = $"-jar ""{jarPath}"" {inicio.ToString().ToLower()}"
        psi.UseShellExecute = False
        psi.CreateNoWindow = True
        Using p As Process = Process.Start(psi)
            Await p.WaitForExitAsync()
        End Using
    End Function
End Class

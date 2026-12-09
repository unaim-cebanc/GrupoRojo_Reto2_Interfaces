Imports System.ComponentModel
Imports System.Net.Http
Imports System.Text.Json

Public Class FrmClientes
    Private ReadOnly clientes As New BindingList(Of Cliente)
    Private idAplicado As Integer = 0
    Private nombreAplicado As String = ""
    Private Sub BtnSalir_Click(sender As Object, e As EventArgs) Handles BtnSalir.Click
        Me.Close()
    End Sub
    Private Async Sub FrmListado_Load(sender As Object, e As EventArgs) _
        Handles MyBase.Load
        ConfigurarTabla()
        Await RecargarAsync()
        ActualizarTabla()
    End Sub
    Private Sub ConfigurarTabla()
        DgvClientes.AutoGenerateColumns = False
        DgvClientes.Columns.Clear()
        AgregarColumna("Id", "Id", 50)
        AgregarColumna("Nombre", "Nombre", 200)
        AgregarColumna("Contacto", "Contacto", 300)
        AgregarColumna("Correo", "Correo", 300)
        AgregarColumna("Telefono", "Telefono", 150)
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
    Private Sub AgregarColumna(propiedad As String, rotulo As String, ancho As Integer)
        Dim columna As New DataGridViewTextBoxColumn With {
            .Name = propiedad, .DataPropertyName = propiedad,
            .HeaderText = rotulo, .Width = ancho,
            .SortMode = DataGridViewColumnSortMode.NotSortable
        }
        DgvClientes.Columns.Add(columna)
    End Sub

    Private Async Function RecargarAsync(Optional altaGuardada As Boolean = False) As Task
        Dim recibida As Boolean = False
        Try
            Dim nuevas = Await Api.ConsultarClientesAsync()
            clientes.Clear()
            For Each fila As Cliente In nuevas
                clientes.Add(fila)
            Next
            recibida = True
        Catch ex As HttpRequestException
            MessageBox.Show("Error", "Error al realizar la consulta", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As OperationCanceledException
            MessageBox.Show("Error", "Excepcion por Timeout", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As JsonException
            MessageBox.Show("Error", "Formato recibido inesperado", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

End Class

Imports System.ComponentModel

Public Class FrmOportunidades
    Private ReadOnly oportunidades As New BindingList(Of Oportunidad)
    Private textoAplicado As String = ""
    Private etapaAplicada As String = ""
    Private fuenteEtapa As Font

    Private Async Sub FrmOportunidades_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ConfigurarGrid()
        Await RecargarAsync()
    End Sub

    Private Sub ConfigurarGrid()
        With DgvOportunidades
            .AutoGenerateColumns = False
            .Columns.Clear()
        End With
        fuenteEtapa = New Font(DgvOportunidades.Font, FontStyle.Bold)

        AgregarColumna("Id", "Id", 50, fijo:=True)
        AgregarColumna("Asunto", "Asunto", 220)
        AgregarColumna("NombreCliente", "Cliente", 150)
        AgregarColumna("Etapa", "Etapa", 90)
        AgregarColumna("FechaIngresoEstimada", "Ingreso estimado", 90, formato:="dd/MM/yyyy")
        AgregarColumna("FechaCierreEstimada", "Cierre estimado", 90, formato:="dd/MM/yyyy")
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
            columna.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        End If

        DgvOportunidades.Columns.Add(columna)
    End Sub

    Private Sub ActualizarTabla()
        Dim visibles As New BindingList(Of Oportunidad)
        For Each oportunidad As Oportunidad In oportunidades
            If OportunidadCoincide(oportunidad, textoAplicado, etapaAplicada) Then
                visibles.Add(oportunidad)
            End If
        Next
        DgvOportunidades.DataSource = visibles
    End Sub

    Private Async Function RecargarAsync() As Task
        CambiarEstadoBotones(False)
        Try
            ' Pedimos oportunidades y clientes a la vez para poner el nombre del cliente
            Dim tareaOportunidades = Api.ConsultarOportunidadesAsync()
            Dim tareaClientes = Api.ConsultarClientesAsync()
            Await Task.WhenAll(tareaOportunidades, tareaClientes)

            Dim nombres As New Dictionary(Of Integer, String)
            For Each cliente As Cliente In Await tareaClientes
                nombres(cliente.Id) = cliente.Nombre
            Next

            oportunidades.Clear()
            For Each fila As Oportunidad In Await tareaOportunidades
                Dim nombre As String = Nothing
                fila.NombreCliente = If(nombres.TryGetValue(fila.IdCliente, nombre), nombre, $"Cliente {fila.IdCliente}")
                oportunidades.Add(fila)
            Next
            ActualizarTabla()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error al cargar las oportunidades",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CambiarEstadoBotones(True)
        End Try
    End Function

    Private Sub CambiarEstadoBotones(activo As Boolean)
        Dim haySeleccion As Boolean = DgvOportunidades.CurrentRow IsNot Nothing
        BtnCrearOportunidad.Enabled = activo
        BtnModificarOportunidad.Enabled = activo AndAlso haySeleccion
        BtnVerOportunidad.Enabled = activo AndAlso haySeleccion
        BtnEliminarOportunidad.Enabled = activo AndAlso haySeleccion
        BtnRecargar.Enabled = activo
        BtnSalir.Enabled = activo
        UseWaitCursor = Not activo
    End Sub

    Private Sub DgvOportunidades_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DgvOportunidades.CellFormatting
        If DgvOportunidades.Columns(e.ColumnIndex).Name <> "Etapa" Then Return
        Select Case TryCast(e.Value, String)
            Case "Nueva" : e.CellStyle.ForeColor = Color.RoyalBlue
            Case "En proceso" : e.CellStyle.ForeColor = Color.DarkOrange
            Case "Completada" : e.CellStyle.ForeColor = Color.SeaGreen
            Case "Perdida" : e.CellStyle.ForeColor = Color.Firebrick
        End Select
        e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor
        e.CellStyle.Font = fuenteEtapa
    End Sub

    Private Async Sub BtnVerOportunidad_Click(sender As Object, e As EventArgs) Handles BtnVerOportunidad.Click
        If DgvOportunidades.CurrentRow Is Nothing Then Return
        Dim seleccionada As Oportunidad = TryCast(DgvOportunidades.CurrentRow.DataBoundItem, Oportunidad)
        If seleccionada Is Nothing Then Return
        Try
            Dim oportunidad As Oportunidad = Await Api.ConsultarOportunidadPorId(seleccionada.Id)
            oportunidad.NombreCliente = seleccionada.NombreCliente
            Using ventana As New FrmDetalleOportunidad(oportunidad)
                ventana.ShowDialog(Me)
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error al cargar la oportunidad",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub DgvOportunidades_SelectionChanged(sender As Object, e As EventArgs) Handles DgvOportunidades.SelectionChanged
        Dim haySeleccion As Boolean = DgvOportunidades.CurrentRow IsNot Nothing
        BtnModificarOportunidad.Enabled = haySeleccion
        BtnVerOportunidad.Enabled = haySeleccion
        BtnEliminarOportunidad.Enabled = haySeleccion
    End Sub

    Private Sub DgvOportunidades_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvOportunidades.CellDoubleClick
        If e.RowIndex >= 0 Then BtnVerOportunidad.PerformClick()
    End Sub

    Private Async Sub BtnRecargar_Click(sender As Object, e As EventArgs) Handles BtnRecargar.Click
        Await RecargarAsync()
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

    Private Async Sub BtnCrearOportunidad_Click(sender As Object, e As EventArgs) Handles BtnCrearOportunidad.Click
        Using ventana As New FrmAñadirOportunidad()
            If ventana.ShowDialog(Me) = DialogResult.OK Then
                Await RecargarAsync()
            End If
        End Using
    End Sub

    Private Async Sub BtnModificarOportunidad_Click(sender As Object, e As EventArgs) Handles BtnModificarOportunidad.Click
        If DgvOportunidades.CurrentRow Is Nothing Then Return
        Dim seleccionada As Oportunidad = TryCast(DgvOportunidades.CurrentRow.DataBoundItem, Oportunidad)
        If seleccionada Is Nothing Then Return
        Try
            Dim oportunidad As Oportunidad = Await Api.ConsultarOportunidadPorId(seleccionada.Id)
            Using ventana As New FrmAñadirOportunidad(oportunidad)
                If ventana.ShowDialog(Me) = DialogResult.OK Then
                    Await RecargarAsync()
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error al cargar la oportunidad",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Async Sub BtnEliminarOportunidad_Click(sender As Object, e As EventArgs) Handles BtnEliminarOportunidad.Click
        If DgvOportunidades.CurrentRow Is Nothing Then Return
        Dim seleccionada As Oportunidad = TryCast(DgvOportunidades.CurrentRow.DataBoundItem, Oportunidad)
        If seleccionada Is Nothing Then Return
        If Not ConfirmarEliminar(seleccionada) Then Return

        BtnEliminarOportunidad.Enabled = False
        Try
            If Await Api.EliminarOportunidadAsync(seleccionada.Id) Then Await RecargarAsync()
        Finally
            BtnEliminarOportunidad.Enabled = DgvOportunidades.CurrentRow IsNot Nothing
        End Try
    End Sub
    Private Sub BtnVerActuaciones_Click(sender As Object, e As EventArgs) Handles BtnVerActuaciones.Click
        If DgvOportunidades.CurrentRow Is Nothing Then
            MessageBox.Show("Selecciona una oportunidad.")
            Return
        End If

        ' Columna 0 = Id
        Dim id As Integer = CInt(DgvOportunidades.CurrentRow.Cells(0).Value)

        Using frm As New FrmSeguimiento(id)
            frm.ShowDialog(Me)
        End Using
    End Sub

    Private Function ConfirmarEliminar(oportunidad As Oportunidad) As Boolean
        Dim ventana As New TaskDialogPage() With {
            .Caption = "Eliminar oportunidad",
            .Heading = $"¿Eliminar la oportunidad {oportunidad.Id}?",
            .Text = $"«{oportunidad.Asunto}». Solo se puede eliminar si no tiene presupuestos. Esta acción no se puede deshacer.",
            .Icon = TaskDialogIcon.Warning,
            .AllowCancel = True
        }
        Dim btnEliminar As New TaskDialogButton("&Eliminar")
        Dim btnCancelar As New TaskDialogButton("&Cancelar")
        ventana.Buttons.Add(btnEliminar)
        ventana.Buttons.Add(btnCancelar)
        Return TaskDialog.ShowDialog(Me, ventana) Is btnEliminar
    End Function

End Class
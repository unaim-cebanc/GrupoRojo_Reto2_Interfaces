Imports System.ComponentModel

Public Class FrmOportunidades
    Private ReadOnly oportunidades As New BindingList(Of Oportunidad)
    Private fuenteEtapa As Font

    ' Opciones del filtro de etapa. Por defecto no se ven las perdidas (en Odoo quedan archivadas):
    ' para recuperar una hay que elegir "Perdida" en el filtro, abrirla y cambiarle la etapa
    Private Const FiltroActivas As String = "Activas (sin perdidas)"
    Private Const FiltroTodas As String = "Todas"

    Private Async Sub FrmOportunidades_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ConfigurarGrid()
        CmbEtapa.Items.AddRange({FiltroActivas, FiltroTodas, "Nueva", "En proceso", "Completada", "Perdida"})
        CmbEtapa.SelectedIndex = 0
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
        AgregarColumna("NombreResponsable", "Responsable", 120)
        AgregarColumna("Etapa", "Etapa", 90)
        AgregarColumna("IngresoPrevisto", "Ingreso previsto", 100, formato:="C2")
        AgregarColumna("FechaIngresoEstimada", "Fecha ingreso", 90, formato:="dd/MM/yyyy")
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
            ' Los importes a la derecha (para comparar cifras) y las fechas centradas
            columna.DefaultCellStyle.Alignment = If(formato = "C2", DataGridViewContentAlignment.MiddleRight,
                                                    DataGridViewContentAlignment.MiddleCenter)
            columna.DefaultCellStyle.NullValue = "—"
        End If

        DgvOportunidades.Columns.Add(columna)
    End Sub

    ' Enseña solo las oportunidades que cumplen los filtros. No vuelve a llamar a la API:
    ' filtra la lista que ya se ha descargado
    Private Sub ActualizarTabla()
        Dim texto As String = TxtBuscar.Text.Trim()
        Dim filtro As String = CStr(CmbEtapa.SelectedItem)
        Dim ocultarPerdidas As Boolean = filtro = FiltroActivas
        Dim etapa As String = If(filtro = FiltroActivas OrElse filtro = FiltroTodas, "", filtro)

        Dim visibles As New BindingList(Of Oportunidad)
        Dim perdidasOcultas As Integer = 0
        For Each oportunidad As Oportunidad In oportunidades
            If OportunidadCoincide(oportunidad, texto, etapa, ocultarPerdidas) Then
                visibles.Add(oportunidad)
            ElseIf ocultarPerdidas AndAlso OportunidadCoincide(oportunidad, texto, "Perdida") Then
                perdidasOcultas += 1
            End If
        Next
        DgvOportunidades.DataSource = visibles

        If oportunidades.Count = 0 Then
            LblResultados.Text = "No hay oportunidades"
        ElseIf visibles.Count = 0 Then
            LblResultados.Text = "Ninguna oportunidad cumple los filtros"
        Else
            LblResultados.Text = $"{visibles.Count} de {oportunidades.Count} oportunidades"
        End If
        If perdidasOcultas > 0 Then
            LblResultados.Text &= $" · {perdidasOcultas} perdida(s) oculta(s): elige ""Perdida"" en Etapa para verlas"
        End If
        ActualizarBotonesSeleccion()
    End Sub

    Private Sub TxtBuscar_TextChanged(sender As Object, e As EventArgs) Handles TxtBuscar.TextChanged
        ActualizarTabla()
    End Sub

    Private Sub CmbEtapa_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CmbEtapa.SelectedIndexChanged
        ActualizarTabla()
    End Sub

    Private Sub BtnLimpiarFiltros_Click(sender As Object, e As EventArgs) Handles BtnLimpiarFiltros.Click
        TxtBuscar.Clear()
        CmbEtapa.SelectedIndex = 0
        TxtBuscar.Focus()
    End Sub

    ' Esc en el buscador borra lo escrito
    Private Sub TxtBuscar_KeyDown(sender As Object, e As KeyEventArgs) Handles TxtBuscar.KeyDown
        If e.KeyCode = Keys.Escape AndAlso TxtBuscar.TextLength > 0 Then
            TxtBuscar.Clear()
            e.SuppressKeyPress = True
        End If
    End Sub

    ' Ctrl+F lleva al buscador desde cualquier parte de la ventana (KeyPreview = True)
    Private Sub FrmOportunidades_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If e.Control AndAlso e.KeyCode = Keys.F Then
            TxtBuscar.Focus()
            TxtBuscar.SelectAll()
            e.SuppressKeyPress = True
        End If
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
        BtnVerActuaciones.Enabled = activo AndAlso haySeleccion
        BtnEliminarOportunidad.Enabled = activo AndAlso haySeleccion
        BtnRecargar.Enabled = activo
        BtnInforme.Enabled = activo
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
        ActualizarBotonesSeleccion()
    End Sub

    ' Si el filtro deja la tabla vacia no hay nada seleccionado y estos botones se desactivan
    Private Sub ActualizarBotonesSeleccion()
        Dim haySeleccion As Boolean = DgvOportunidades.CurrentRow IsNot Nothing
        BtnModificarOportunidad.Enabled = haySeleccion
        BtnVerOportunidad.Enabled = haySeleccion
        BtnVerActuaciones.Enabled = haySeleccion
        BtnEliminarOportunidad.Enabled = haySeleccion
    End Sub

    Private Sub DgvOportunidades_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvOportunidades.CellDoubleClick
        If e.RowIndex >= 0 Then BtnVerOportunidad.PerformClick()
    End Sub

    ' Intro en la tabla abre el detalle, igual que el doble clic (por defecto bajaría a la fila siguiente)
    Private Sub DgvOportunidades_KeyDown(sender As Object, e As KeyEventArgs) Handles DgvOportunidades.KeyDown
        If e.KeyCode = Keys.Enter AndAlso DgvOportunidades.CurrentRow IsNot Nothing Then
            BtnVerOportunidad.PerformClick()
            e.Handled = True
        End If
    End Sub

    Private Async Sub BtnRecargar_Click(sender As Object, e As EventArgs) Handles BtnRecargar.Click
        Await RecargarAsync()
    End Sub

    Private Sub BtnInforme_Click(sender As Object, e As EventArgs) Handles BtnInforme.Click
        Using ventana As New FrmInformeOportunidades()
            ventana.ShowDialog(Me)
        End Using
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
        If DgvOportunidades.SelectedRows.Count = 0 Then
            MessageBox.Show("Selecciona una oportunidad para consultar sus actuaciones.", "Seguimiento comercial",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim seleccionada As Oportunidad = TryCast(DgvOportunidades.SelectedRows(0).DataBoundItem, Oportunidad)
        If seleccionada Is Nothing Then Return

        Using frm As New FrmSeguimiento(seleccionada.Id)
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

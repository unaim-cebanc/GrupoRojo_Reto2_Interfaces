Imports System.ComponentModel
Imports System.Globalization
Imports System.Linq

Public Class FrmDetallePresupuesto
    Private ReadOnly _presupuesto As Pedido
    Private ReadOnly _lineas As List(Of LineaPedido)
    ' Si se ha cambiado algo sin guardar, el documento no saldría igual que lo que hay en el servidor
    Private _hayCambios As Boolean

    Public Sub New(presupuesto As Pedido, lineas As List(Of LineaPedido))
        InitializeComponent()
        _presupuesto = presupuesto
        _lineas = lineas

        Me.Text = "Detalles presupuesto · " & presupuesto.Id
        LblTitulo.Text = "Presupuesto " & presupuesto.Id
        TxtCliente.Text = presupuesto.NombreCliente
        TxtFecha.Text = If(presupuesto.Fecha.HasValue, presupuesto.Fecha.Value.ToString("dd/MM/yyyy"), "")
        TxtEstado.Text = presupuesto.Estado
        TxtValidez.Text = If(presupuesto.FechaValidez.HasValue, presupuesto.FechaValidez.Value.ToString("dd/MM/yyyy"), "")

        ConfigurarGrid()
        DgvLineas.DataSource = New BindingList(Of LineaPedido)(_lineas)
        RecalcularTotal()
        ActualizarEstadoControles()
        _hayCambios = False
    End Sub

    Private Sub ConfigurarGrid()
        DgvLineas.AutoGenerateColumns = False
        DgvLineas.Columns.Clear()
        AgregarColumna("Descripcion", "Producto", 200, soloLectura:=True)
        AgregarColumna("Cantidad", "Cantidad", 70, "N0")
        AgregarColumna("Precio", "Precio", 80, "C2")
        AgregarColumna("Iva", "IVA %", 60, "N0")
        AgregarColumna("Total", "Total", 90, "C2", soloLectura:=True)
    End Sub

    Private Sub AgregarColumna(propiedad As String, rotulo As String, ancho As Integer,
                               Optional formato As String = Nothing,
                               Optional soloLectura As Boolean = False)
        Dim columna As New DataGridViewTextBoxColumn With {
            .Name = propiedad,
            .DataPropertyName = propiedad,
            .HeaderText = rotulo,
            .ReadOnly = soloLectura,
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

    Private Sub ActualizarEstadoControles()
        Dim esBorrador As Boolean = String.Equals(_presupuesto.Estado, "Borrador", StringComparison.OrdinalIgnoreCase)
        Dim estaCancelado As Boolean = String.Equals(_presupuesto.Estado, "Cancelado", StringComparison.OrdinalIgnoreCase)

        TxtFecha.ReadOnly = Not esBorrador
        TxtValidez.ReadOnly = Not esBorrador
        DgvLineas.ReadOnly = Not esBorrador

        BtnGuardar.Enabled = esBorrador
        BtnConfirmar.Enabled = esBorrador
        BtnCancelar.Enabled = Not estaCancelado AndAlso esBorrador
    End Sub

    Private Sub RecalcularTotal()
        For Each linea As LineaPedido In _lineas
            linea.Total = Math.Round(linea.Cantidad * linea.Precio * (1D + linea.Iva / 100D), 2)
        Next
        LblTotal.Text = "Total: " & _lineas.Sum(Function(l) l.Total).ToString("C2")
    End Sub

    Private Sub DgvLineas_CellValueChanged(sender As Object, e As DataGridViewCellEventArgs) Handles DgvLineas.CellValueChanged
        If e.RowIndex >= 0 Then
            _hayCambios = True
            RecalcularTotal()
            DgvLineas.InvalidateRow(e.RowIndex)
        End If
    End Sub

    Private Sub DgvLineas_CurrentCellDirtyStateChanged(sender As Object, e As EventArgs) Handles DgvLineas.CurrentCellDirtyStateChanged
        If DgvLineas.IsCurrentCellDirty Then
            DgvLineas.CommitEdit(DataGridViewDataErrorContexts.Commit)
        End If
    End Sub

    Private Function IntentarLeerFechas(ByRef fecha As Date?, ByRef fechaValidez As Date?) As Boolean
        fecha = Nothing
        fechaValidez = Nothing

        If Not String.IsNullOrWhiteSpace(TxtFecha.Text) Then
            Dim f As Date
            If Not Date.TryParseExact(TxtFecha.Text.Trim(), {"dd/MM/yyyy", "yyyy-MM-dd"},
                                      CultureInfo.InvariantCulture, DateTimeStyles.None, f) Then
                MessageBox.Show("La fecha debe tener el formato dd/MM/yyyy.", "Fecha no válida",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
                TxtFecha.Focus()
                Return False
            End If
            fecha = f
        End If

        If Not String.IsNullOrWhiteSpace(TxtValidez.Text) Then
            Dim fv As Date
            If Not Date.TryParseExact(TxtValidez.Text.Trim(), {"dd/MM/yyyy", "yyyy-MM-dd"},
                                      CultureInfo.InvariantCulture, DateTimeStyles.None, fv) Then
                MessageBox.Show("La validez debe tener el formato dd/MM/yyyy.", "Fecha no válida",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
                TxtValidez.Focus()
                Return False
            End If
            fechaValidez = fv
        End If

        Return True
    End Function

    Private Async Sub BtnGuardar_Click(sender As Object, e As EventArgs) Handles BtnGuardar.Click
        If Not String.Equals(_presupuesto.Estado, "Borrador", StringComparison.OrdinalIgnoreCase) Then Return
        DgvLineas.EndEdit()

        Dim fecha As Date?
        Dim validez As Date?
        If Not IntentarLeerFechas(fecha, validez) Then Return

        _presupuesto.Fecha = fecha
        _presupuesto.FechaValidez = validez
        RecalcularTotal()

        BloquearAcciones(True)
        Try
            If Await Api.ModificarPresupuestoAsync(_presupuesto.Id, _presupuesto, _lineas) Then
                Me.DialogResult = DialogResult.OK
                Me.Close()
            End If
        Finally
            BloquearAcciones(False)
            ActualizarEstadoControles()
        End Try
    End Sub

    Private Async Sub BtnConfirmar_Click(sender As Object, e As EventArgs) Handles BtnConfirmar.Click
        If Not String.Equals(_presupuesto.Estado, "Borrador", StringComparison.OrdinalIgnoreCase) Then Return

        Dim resp = MessageBox.Show($"¿Confirmar el presupuesto {_presupuesto.Id} para pasarlo a pedido?",
                                   "Confirmar presupuesto", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If resp <> DialogResult.Yes Then Return

        BloquearAcciones(True)
        Try
            If Await Api.ConfirmarPresupuestoAsync(_presupuesto.Id) Then
                Me.DialogResult = DialogResult.OK
                Me.Close()
            End If
        Finally
            BloquearAcciones(False)
            ActualizarEstadoControles()
        End Try
    End Sub

    Private Async Sub BtnCancelar_Click(sender As Object, e As EventArgs) Handles BtnCancelar.Click
        If String.Equals(_presupuesto.Estado, "Cancelado", StringComparison.OrdinalIgnoreCase) Then Return

        Dim resp = MessageBox.Show($"¿Cancelar el presupuesto {_presupuesto.Id}? Quedará marcado como Cancelado y no se eliminará.",
                                   "Cancelar presupuesto", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
        If resp <> DialogResult.Yes Then Return

        BloquearAcciones(True)
        Try
            If Await Api.CancelarPresupuestoAsync(_presupuesto.Id) Then
                _presupuesto.Estado = "Cancelado"
                TxtEstado.Text = "Cancelado"
                Me.DialogResult = DialogResult.OK
                Me.Close()
            End If
        Finally
            BloquearAcciones(False)
            ActualizarEstadoControles()
        End Try
    End Sub

    Private Sub BloquearAcciones(bloqueado As Boolean)
        BtnGuardar.Enabled = Not bloqueado
        BtnConfirmar.Enabled = Not bloqueado
        BtnCancelar.Enabled = Not bloqueado
        BtnVolver.Enabled = Not bloqueado
        BtnDocumento.Enabled = Not bloqueado
    End Sub

    Private Sub Fechas_TextChanged(sender As Object, e As EventArgs) Handles TxtFecha.TextChanged, TxtValidez.TextChanged
        _hayCambios = True
    End Sub

    ' Saca el presupuesto en HTML o PDF para dárselo al cliente
    Private Async Sub BtnDocumento_Click(sender As Object, e As EventArgs) Handles BtnDocumento.Click
        If _hayCambios Then
            MessageBox.Show(Me, "Has cambiado el presupuesto y todavía no lo has guardado." & Environment.NewLine &
                            "Pulsa Guardar cambios antes de sacar el documento, para que el cliente reciba lo mismo que queda guardado.",
                            "Documento del presupuesto", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        BtnDocumento.Enabled = False
        Try
            Dim cliente As Cliente
            UseWaitCursor = True
            Try
                cliente = Await Api.ConsultarClientePorId(_presupuesto.IdCliente)
            Catch ex As Exception
                UseWaitCursor = False
                MessageBox.Show(Me, "No se han podido cargar los datos del cliente." & Environment.NewLine & Environment.NewLine & ex.Message,
                                "Documento del presupuesto", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End Try
            UseWaitCursor = False

            Dim html As String = DocumentoComercial.Generar(_presupuesto, _lineas, cliente, esPresupuesto:=True, DateTime.Now)
            Await ExportarDocumento.ExportarAsync(Me, html, $"presupuesto-{_presupuesto.Id}", "Documento del presupuesto")
        Finally
            BtnDocumento.Enabled = True
        End Try
    End Sub

    Private Sub BtnVolver_Click(sender As Object, e As EventArgs) Handles BtnVolver.Click
        Me.Close()
    End Sub
End Class
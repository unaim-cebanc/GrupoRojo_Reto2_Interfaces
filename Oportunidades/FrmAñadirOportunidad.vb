Public Class FrmAñadirOportunidad
    ' Si es Nothing el formulario da de alta; si no, modifica esta oportunidad
    Private ReadOnly oportunidadEditada As Oportunidad
    Private ReadOnly etapas As String() = {"Nueva", "En proceso", "Completada", "Perdida"}

    Public Sub New()
        InitializeComponent()
        CmbEtapa.Items.AddRange(etapas)
        CmbEtapa.SelectedIndex = 0
        PonerFecha(DtpIngreso, Nothing)
        PonerFecha(DtpCierre, Nothing)
    End Sub

    Public Sub New(oportunidad As Oportunidad)
        Me.New()
        oportunidadEditada = oportunidad

        Text = "Modificar oportunidad"
        LblTitulo.Text = "Modificar oportunidad"
        LblSubtitulo.Text = $"Oportunidad nº {oportunidad.Id}"
        BtnGuardar.Text = "&Guardar cambios"

        TxtAsunto.Text = oportunidad.Asunto
        NudResponsable.Value = Math.Clamp(CDec(oportunidad.IdResponsable), NudResponsable.Minimum, NudResponsable.Maximum)
        If etapas.Contains(oportunidad.Etapa) Then CmbEtapa.SelectedItem = oportunidad.Etapa
        PonerFecha(DtpIngreso, oportunidad.FechaIngresoEstimada)
        PonerFecha(DtpCierre, oportunidad.FechaCierreEstimada)
        TxtMotivo.Text = oportunidad.MotivoPerdida
    End Sub

    Private Async Sub FrmAñadirOportunidad_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CambiarEstadoBotones(False)
        Try
            Dim clientes As List(Of Cliente) = Await Api.ConsultarClientesAsync()
            CmbCliente.DisplayMember = "Nombre"
            CmbCliente.ValueMember = "Id"
            CmbCliente.DataSource = clientes.OrderBy(Function(c) c.Nombre).ToList()

            If oportunidadEditada Is Nothing Then
                CmbCliente.SelectedIndex = -1
            Else
                CmbCliente.SelectedValue = oportunidadEditada.IdCliente
            End If
            TxtAsunto.Focus()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error al cargar los clientes",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            Close()
        Finally
            CambiarEstadoBotones(True)
        End Try
    End Sub

    Private Sub CmbEtapa_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CmbEtapa.SelectedIndexChanged
        ' El motivo de pérdida solo tiene sentido si la oportunidad está perdida
        Dim perdida As Boolean = EstaPerdida()
        LblMotivo.Enabled = perdida
        TxtMotivo.Enabled = perdida
    End Sub

    Private Async Sub BtnGuardar_Click(sender As Object, e As EventArgs) Handles BtnGuardar.Click
        If Not ValidarFormulario() Then Return

        CambiarEstadoBotones(False)
        Try
            Dim oportunidad As New Oportunidad With {
                .Id = If(oportunidadEditada Is Nothing, 0, oportunidadEditada.Id),
                .Asunto = TxtAsunto.Text.Trim(),
                .IdCliente = CInt(CmbCliente.SelectedValue),
                .IdResponsable = CInt(NudResponsable.Value),
                .Etapa = CStr(CmbEtapa.SelectedItem),
                .FechaIngresoEstimada = LeerFecha(DtpIngreso),
                .FechaCierreEstimada = LeerFecha(DtpCierre),
                .MotivoPerdida = If(EstaPerdida(), TxtMotivo.Text.Trim(), Nothing)
            }

            If Await Api.GuardarOportunidadAsync(oportunidad) Then
                DialogResult = DialogResult.OK
                Close()
            End If
        Finally
            CambiarEstadoBotones(True)
        End Try
    End Sub

    Private Sub BtnVolver_Click(sender As Object, e As EventArgs) Handles BtnVolver.Click
        Close()
    End Sub

    Private Sub CambiarEstadoBotones(activos As Boolean)
        BtnGuardar.Enabled = activos
        BtnVolver.Enabled = activos
        UseWaitCursor = Not activos
    End Sub

    Private Function EstaPerdida() As Boolean
        Return CStr(CmbEtapa.SelectedItem) = "Perdida"
    End Function

    ' Las fechas son opcionales: la casilla del DateTimePicker indica si hay fecha
    Private Shared Sub PonerFecha(selector As DateTimePicker, fecha As Date?)
        If fecha.HasValue Then
            selector.Value = fecha.Value
            selector.Checked = True
        Else
            selector.Value = Date.Today
            selector.Checked = False
        End If
    End Sub

    Private Shared Function LeerFecha(selector As DateTimePicker) As Date?
        If selector.Checked Then Return selector.Value.Date
        Return Nothing
    End Function

    Private Function ValidarFormulario() As Boolean
        Dim asunto As String = TxtAsunto.Text.Trim()
        Dim ingreso As Date? = LeerFecha(DtpIngreso)
        Dim cierre As Date? = LeerFecha(DtpCierre)
        Dim mensaje As String = Nothing
        Dim control As Control = Nothing

        If asunto.Length < 3 OrElse asunto.Length > 150 Then
            mensaje = "El asunto debe tener entre 3 y 150 caracteres."
            control = TxtAsunto
        ElseIf CmbCliente.SelectedIndex < 0 Then
            mensaje = "Elige un cliente."
            control = CmbCliente
        ElseIf ingreso.HasValue AndAlso cierre.HasValue AndAlso cierre.Value < ingreso.Value Then
            mensaje = "La fecha de cierre no puede ser anterior a la de ingreso."
            control = DtpCierre
        ElseIf EstaPerdida() AndAlso TxtMotivo.Text.Trim().Length = 0 Then
            mensaje = "Indica el motivo por el que se ha perdido la oportunidad."
            control = TxtMotivo
        End If

        If mensaje Is Nothing Then Return True

        MessageBox.Show(mensaje, "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        control.Focus()
        Return False
    End Function

End Class
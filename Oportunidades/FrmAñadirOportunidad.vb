Public Class FrmAñadirOportunidad
    ' Si es Nothing el formulario da de alta; si no, modifica esta oportunidad
    Private ReadOnly oportunidadEditada As Oportunidad
    Private ReadOnly etapas As String() = {"Nueva", "En proceso", "Completada", "Perdida"}

    Public Sub New()
        InitializeComponent()
        CmbEtapa.Items.AddRange(etapas)
        CmbEtapa.SelectedIndex = 0
        CmbResponsable.Items.AddRange(Responsable.Lista)
        CmbResponsable.SelectedIndex = -1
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
        ' Si no tenía responsable el desplegable queda vacío y al guardar pide elegir uno
        CmbResponsable.SelectedItem = Responsable.Buscar(oportunidad.IdResponsable)
        If etapas.Contains(oportunidad.Etapa) Then CmbEtapa.SelectedItem = oportunidad.Etapa
        If oportunidad.IngresoPrevisto.HasValue Then TxtImporte.Text = oportunidad.IngresoPrevisto.Value.ToString("N2")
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
                .IdResponsable = DirectCast(CmbResponsable.SelectedItem, Responsable).Id,
                .Etapa = CStr(CmbEtapa.SelectedItem),
                .IngresoPrevisto = LeerImporte(),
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

    ' El ingreso previsto es opcional. Se acepta con o sin separador de miles y con el símbolo €
    ' (1500, 1.500,50, 1500,50 €). Devuelve Nothing si está vacío o no es un importe válido
    Private Function LeerImporte() As Decimal?
        Dim texto As String = TxtImporte.Text.Replace("€", "").Trim()
        ' Si solo hay un punto y no va seguido de 3 cifras (1500.5, 1500.50) es un decimal escrito
        ' a la inglesa, no un separador de miles: sin esto 1500.50 se leería como 150050
        Dim punto As Integer = texto.LastIndexOf("."c)
        If Not texto.Contains(","c) AndAlso punto >= 0 AndAlso texto.IndexOf("."c) = punto AndAlso
           texto.Length - punto - 1 <> 3 Then
            texto = texto.Replace("."c, ","c)
        End If
        Dim importe As Decimal
        If texto.Length > 0 AndAlso Decimal.TryParse(texto, Globalization.NumberStyles.Number,
                                                      Globalization.CultureInfo.CurrentCulture, importe) Then
            Return Math.Round(importe, 2)
        End If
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
        ElseIf CmbResponsable.SelectedIndex < 0 Then
            mensaje = "Elige el responsable de la oportunidad."
            control = CmbResponsable
        ElseIf TxtImporte.Text.Trim().Length > 0 AndAlso
               (Not LeerImporte().HasValue OrElse LeerImporte().Value < 0) Then
            mensaje = "El ingreso previsto tiene que ser un importe en euros mayor o igual que 0 (por ejemplo 1500,00), o dejarse vacío."
            control = TxtImporte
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
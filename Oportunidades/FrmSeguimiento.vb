Public Class FrmSeguimiento

    Private ReadOnly _idOportunidad As Integer
    Private _actuaciones As List(Of Actuacion)
    Private WithEvents CmbTipoActuacion As ComboBox
    Private WithEvents TxtNuevaActuacion As TextBox
    Private WithEvents BtnGuardarActuacion As Button

    Public Sub New(idOportunidad As Integer)
        InitializeComponent()
        _idOportunidad = idOportunidad
        CrearEditor()
    End Sub

    Private Sub CrearEditor()
        Dim panel As New Panel With {
            .Dock = DockStyle.Bottom,
            .Height = 155,
            .Padding = New Padding(0, 10, 0, 0),
            .BackColor = Color.White
        }
        Dim lbl As New Label With {.Text = "Nueva actuación", .AutoSize = True, .Location = New Point(0, 5), .Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)}
        CmbTipoActuacion = New ComboBox With {
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .Location = New Point(0, 32),
            .Size = New Size(180, 30),
            .Font = New Font("Segoe UI", 9.5F)
        }
        CmbTipoActuacion.Items.AddRange({"Llamada", "Reunión", "Nota"})
        CmbTipoActuacion.SelectedIndex = 0
        TxtNuevaActuacion = New TextBox With {
            .Location = New Point(0, 70),
            .Size = New Size(900, 70),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right,
            .Multiline = True,
            .ScrollBars = ScrollBars.Vertical,
            .Font = New Font("Segoe UI", 9.5F),
            .PlaceholderText = "Describe la llamada, reunión o nota..."
        }
        BtnGuardarActuacion = New Button With {
            .Text = "&Guardar actuación",
            .Size = New Size(175, 40),
            .Location = New Point(0, 0),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Right,
            .BackColor = Color.FromArgb(255, 67, 67),
            .ForeColor = Color.White,
            .FlatStyle = FlatStyle.Flat,
            .Cursor = Cursors.Hand,
            .Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        }
        BtnGuardarActuacion.FlatAppearance.BorderSize = 0
        panel.Controls.Add(lbl)
        panel.Controls.Add(CmbTipoActuacion)
        panel.Controls.Add(TxtNuevaActuacion)
        panel.Controls.Add(BtnGuardarActuacion)
        AddHandler panel.Resize, Sub()
                                     TxtNuevaActuacion.Width = panel.ClientSize.Width - BtnGuardarActuacion.Width - 15
                                     BtnGuardarActuacion.Location = New Point(panel.ClientSize.Width - BtnGuardarActuacion.Width, 32)
                                 End Sub
        PnlContenido.Controls.Add(panel)
        PnlContenido.Controls.SetChildIndex(panel, 0)
    End Sub

    Private Async Sub FrmSeguimiento_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Await CargarDatosAsync()
    End Sub

    Private Async Sub BtnRecargar_Click(sender As Object, e As EventArgs) Handles BtnRecargar.Click
        Await CargarDatosAsync()
    End Sub

    Private Async Function CargarDatosAsync() As Task
        BtnRecargar.Enabled = False
        TxtContenido.Text = "Cargando..."
        Try
            Dim oportunidad = Await Api.ConsultarOportunidadPorId(_idOportunidad)
            LblSubtitulo.Text = $"Oportunidad {_idOportunidad} · {oportunidad.Asunto}"
            _actuaciones = Await Api.ConsultarActuacionesPorId(_idOportunidad)
            MostrarContenido()
        Catch ex As Exception
            _actuaciones = Nothing
            TxtContenido.Clear()
            MessageBox.Show("No se han podido cargar los datos: " & ex.Message,
                            "Seguimiento", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            BtnRecargar.Enabled = True
        End Try
    End Function

    Private Sub Filtro_CheckedChanged(sender As Object, e As EventArgs) _
        Handles RdoLlamadas.CheckedChanged, RdoReuniones.CheckedChanged, RdoNotas.CheckedChanged
        If DirectCast(sender, RadioButton).Checked Then MostrarContenido()
    End Sub

    Private Sub MostrarContenido()
        If _actuaciones Is Nothing Then Return
        Dim tipo As String = If(RdoLlamadas.Checked, "llamada", If(RdoReuniones.Checked, "reuni", "nota"))
        Dim lista = _actuaciones.Where(Function(x) x.Tipo IsNot Nothing AndAlso
                                        x.Tipo.StartsWith(tipo, StringComparison.OrdinalIgnoreCase)).ToList()
        If lista.Count = 0 Then
            TxtContenido.Text = "No hay registros."
            Return
        End If
        TxtContenido.Text = String.Join(Environment.NewLine & Environment.NewLine,
            lista.Select(Function(x) x.Fecha.ToString("dd/MM/yyyy") & " · " & x.Tipo & Environment.NewLine & x.Descripcion))
    End Sub

    Private Async Sub BtnGuardarActuacion_Click(sender As Object, e As EventArgs) Handles BtnGuardarActuacion.Click
        Dim descripcion As String = TxtNuevaActuacion.Text.Trim()
        If String.IsNullOrWhiteSpace(descripcion) Then
            MessageBox.Show("Escribe una descripción para la actuación.", "Dato obligatorio",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            TxtNuevaActuacion.Focus()
            Return
        End If

        BtnGuardarActuacion.Enabled = False
        Try
            ' La API solo acepta el tipo tal cual: "Llamada", "Reunión" o "Nota" (con mayúscula y tilde),
            ' que son justo los textos de la lista
            Dim tipo As String = CStr(CmbTipoActuacion.SelectedItem)
            Await Api.RegistrarActuacionAsync(_idOportunidad, tipo, descripcion)
            TxtNuevaActuacion.Clear()
            Await CargarDatosAsync()
            MessageBox.Show("La actuación se ha guardado correctamente.", "Seguimiento",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("No se ha podido guardar la actuación. El texto se conserva para que puedas reintentar." &
                            Environment.NewLine & ex.Message, "Error al guardar",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            BtnGuardarActuacion.Enabled = True
        End Try
    End Sub

    Private Sub BtnSalir_Click(sender As Object, e As EventArgs) Handles BtnSalir.Click
        Close()
    End Sub

End Class

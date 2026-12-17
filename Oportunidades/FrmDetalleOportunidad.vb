Public Class FrmDetalleOportunidad
    Public Sub New(oportunidad As Oportunidad)
        InitializeComponent()
        Me.Text = "Detalles oportunidad · " & oportunidad.Id
        LblTitulo.Text = oportunidad.Asunto
        TxtAsunto.Text = oportunidad.Asunto
        TxtCliente.Text = oportunidad.NombreCliente
        TxtResponsable.Text = Responsable.NombreDe(oportunidad.IdResponsable)
        TxtEtapa.Text = oportunidad.Etapa
        TxtEtapa.ForeColor = ColorEtapa(oportunidad.Etapa)
        TxtImporte.Text = If(oportunidad.IngresoPrevisto.HasValue, oportunidad.IngresoPrevisto.Value.ToString("C2"), "—")
        TxtFechaIngreso.Text = FormatearFecha(oportunidad.FechaIngresoEstimada)
        TxtFechaCierre.Text = FormatearFecha(oportunidad.FechaCierreEstimada)

        ' El motivo de pérdida solo tiene sentido si la oportunidad se ha perdido
        Dim perdida As Boolean = String.Equals(oportunidad.Etapa, "Perdida", StringComparison.OrdinalIgnoreCase)
        LblMotivoPerdida.Visible = perdida
        TxtMotivoPerdida.Visible = perdida
        TxtMotivoPerdida.Text = oportunidad.MotivoPerdida
    End Sub

    Private Shared Function FormatearFecha(fecha As Date?) As String
        Return If(fecha.HasValue, fecha.Value.ToString("dd/MM/yyyy"), "—")
    End Function

    Private Shared Function ColorEtapa(etapa As String) As Color
        Select Case etapa
            Case "Nueva" : Return Color.RoyalBlue
            Case "En proceso" : Return Color.DarkOrange
            Case "Completada" : Return Color.SeaGreen
            Case "Perdida" : Return Color.Firebrick
            Case Else : Return Color.Black
        End Select
    End Function

    Private Sub BtnVolver_Click(sender As Object, e As EventArgs) Handles BtnVolver.Click
        Me.Close()
    End Sub
End Class
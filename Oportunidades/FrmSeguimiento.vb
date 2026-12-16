Public Class FrmSeguimiento

    Private ReadOnly _idOportunidad As Integer
    Private _actuaciones As List(Of Actuacion)

    Public Sub New(idOportunidad As Integer)
        InitializeComponent()
        _idOportunidad = idOportunidad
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
            _actuaciones = Await ConsultarActuacionesPorId(_idOportunidad)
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

        ' Principio del valor "tipo" que envía el servidor
        Dim tipo As String = If(RdoLlamadas.Checked, "llamada",
                             If(RdoReuniones.Checked, "reuni", "nota"))

        Dim lista = _actuaciones.
            Where(Function(x) x.Tipo IsNot Nothing AndAlso
                              x.Tipo.StartsWith(tipo, StringComparison.OrdinalIgnoreCase)).
            ToList()

        If lista.Count = 0 Then
            TxtContenido.Text = "No hay registros."
            Return
        End If

        ' El servidor ya las envía ordenadas, de más reciente a más antigua
        TxtContenido.Text = String.Join(
            Environment.NewLine & Environment.NewLine,
            lista.Select(Function(x) x.Fecha.ToString("dd/MM/yyyy") & Environment.NewLine & x.Descripcion))
    End Sub

    Private Sub BtnSalir_Click(sender As Object, e As EventArgs) Handles BtnSalir.Click
        Close()
    End Sub

End Class
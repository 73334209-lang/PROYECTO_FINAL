Imports System.ComponentModel
Imports System.Data.OleDb
Imports System.Drawing.Printing

Public Class FrmReportes
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property TipoReporte As String = "Estudiantes activos"

    Private dtReporteActual As DataTable
    Private cargando As Boolean = False
    Private WithEvents docImpresion As New PrintDocument()

    Private Sub FrmReportes_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cargando = True
        cmbTipoReporte.Items.Clear()
        cmbTipoReporte.Items.AddRange(New Object() {
            "Estudiantes activos",
            "Docentes activos",
            "Carreras",
            "Cursos por carrera",
            "Matrículas por periodo",
            "Pagos",
            "Calificaciones",
            "Asistencia",
            "Horarios"
        })

        If cmbTipoReporte.Items.Contains(TipoReporte) Then
            cmbTipoReporte.SelectedItem = TipoReporte
        Else
            cmbTipoReporte.SelectedIndex = 0
        End If
        cargando = False

        GenerarReporte()
    End Sub

    Private Sub cmbTipoReporte_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbTipoReporte.SelectedIndexChanged
        If Not cargando Then GenerarReporte()
    End Sub

    Private Sub btnGenerarReporte_Click(sender As Object, e As EventArgs) Handles btnGenerarReporte.Click
        GenerarReporte()
    End Sub

    Private Sub btnLimpiarReporte_Click(sender As Object, e As EventArgs) Handles btnLimpiarReporte.Click
        txtBuscarReporte.Clear()
        GenerarReporte()
    End Sub

    Private Sub GenerarReporte()
        If cmbTipoReporte.SelectedItem Is Nothing Then Return
        Dim tipo As String = cmbTipoReporte.SelectedItem.ToString()
        Dim filtro As String = txtBuscarReporte.Text.Trim()
        Dim dt As DataTable = Nothing

        Try
            Select Case tipo
                Case "Estudiantes activos"
                    dt = ModuleEstilos.ConsultarTabla(
                        "SELECT E.CodigoEstudiante AS [Código], E.DNI, (E.ApellidoPaterno & ' ' & E.ApellidoMaterno & ', ' & E.Nombres) AS Estudiante, " &
                        "CA.NombreCarrera AS Carrera, E.Telefono AS [Teléfono], E.Correo " &
                        "FROM Estudiantes AS E LEFT JOIN Carreras AS CA ON E.IdCarrera = CA.IdCarrera WHERE E.Estado = 'Activo' ORDER BY E.ApellidoPaterno"
                    )
                Case "Docentes activos"
                    dt = ModuleEstilos.ConsultarTabla(
                        "SELECT DNI, (Apellidos & ', ' & Nombres) AS Docente, Especialidad, GradoAcademico AS [Grado], Telefono AS [Teléfono], Correo " &
                        "FROM Docentes WHERE Estado = 'Activo' ORDER BY Apellidos"
                    )
                Case "Carreras"
                    dt = ModuleEstilos.ConsultarTabla(
                        "SELECT CodigoCarrera AS [Código], NombreCarrera AS Carrera, DuracionCiclos AS Ciclos, Modalidad, Turno, Estado FROM Carreras ORDER BY NombreCarrera"
                    )
                Case "Cursos por carrera"
                    dt = ModuleEstilos.ConsultarTabla(
                        "SELECT CA.NombreCarrera AS Carrera, C.CodigoCurso AS [Código], C.NombreCurso AS Curso, C.Ciclo, C.Creditos AS [Créditos], C.TipoCurso AS Tipo " &
                        "FROM Cursos AS C INNER JOIN Carreras AS CA ON C.IdCarrera = CA.IdCarrera ORDER BY CA.NombreCarrera, C.Ciclo"
                    )
                Case "Matrículas por periodo"
                    dt = ModuleEstilos.ConsultarTabla(
                        "SELECT P.NombrePeriodo AS Periodo, M.IdMatricula AS [N° Matrícula], E.CodigoEstudiante AS [Código], " &
                        "(E.ApellidoPaterno & ' ' & E.ApellidoMaterno & ', ' & E.Nombres) AS Estudiante, M.FechaMatricula AS Fecha, M.TotalPagar AS Total, M.Estado " &
                        "FROM (Matriculas AS M INNER JOIN Estudiantes AS E ON M.IdEstudiante = E.IdEstudiante) INNER JOIN Periodos AS P ON M.IdPeriodo = P.IdPeriodo ORDER BY P.NombrePeriodo DESC, M.IdMatricula DESC"
                    )
                Case "Pagos"
                    dt = ModuleEstilos.ConsultarTabla(
                        "SELECT P.IdPago AS [N°], P.IdMatricula AS [Matrícula], (E.ApellidoPaterno & ' ' & E.ApellidoMaterno & ', ' & E.Nombres) AS Estudiante, " &
                        "P.Concepto, P.Monto, P.FechaPago AS Fecha, P.MetodoPago AS [Método], P.NumeroOperacion AS [Operación] " &
                        "FROM (Pagos AS P INNER JOIN Matriculas AS M ON P.IdMatricula = M.IdMatricula) INNER JOIN Estudiantes AS E ON M.IdEstudiante = E.IdEstudiante ORDER BY P.FechaPago DESC"
                    )
                Case "Calificaciones"
                    dt = ModuleEstilos.ConsultarTabla(
                        "SELECT E.CodigoEstudiante AS [Código], (E.ApellidoPaterno & ' ' & E.ApellidoMaterno & ', ' & E.Nombres) AS Estudiante, " &
                        "C.NombreCurso AS Curso, D.NotaFinal AS [Promedio Final], D.EstadoCurso AS [Estado] " &
                        "FROM ((DetalleMatricula AS D INNER JOIN Matriculas AS M ON D.IdMatricula = M.IdMatricula) " &
                        "INNER JOIN Estudiantes AS E ON M.IdEstudiante = E.IdEstudiante) INNER JOIN Cursos AS C ON D.IdCurso = C.IdCurso ORDER BY E.ApellidoPaterno"
                    )
                Case "Asistencia"
                    dt = ModuleEstilos.ConsultarTabla(
                        "SELECT A.Fecha, C.NombreCurso AS Curso, E.CodigoEstudiante AS [Código], " &
                        "(E.ApellidoPaterno & ' ' & E.ApellidoMaterno & ', ' & E.Nombres) AS Estudiante, A.EstadoAsistencia AS Estado " &
                        "FROM (((Asistencias AS A INNER JOIN DetalleMatricula AS D ON A.IdDetalleMatricula = D.IdDetalle) " &
                        "INNER JOIN Matriculas AS M ON D.IdMatricula = M.IdMatricula) INNER JOIN Estudiantes AS E ON M.IdEstudiante = E.IdEstudiante) " &
                        "INNER JOIN Cursos AS C ON D.IdCurso = C.IdCurso ORDER BY A.Fecha DESC"
                    )
                Case "Horarios"
                    dt = ModuleEstilos.ConsultarTabla(
                        "SELECT P.NombrePeriodo AS Periodo, H.DiaSemana AS [Día], Format(H.HoraInicio, 'hh:nn') AS Inicio, Format(H.HoraFin, 'hh:nn') AS Fin, " &
                        "C.NombreCurso AS Curso, (D.Apellidos & ', ' & D.Nombres) AS Docente, A.CodigoAula AS Aula " &
                        "FROM (((Horarios AS H INNER JOIN Periodos AS P ON H.IdPeriodo = P.IdPeriodo) INNER JOIN Cursos AS C ON H.IdCurso = C.IdCurso) " &
                        "INNER JOIN Docentes AS D ON H.IdDocente = D.IdDocente) INNER JOIN Aulas AS A ON H.IdAula = A.IdAula ORDER BY H.DiaSemana"
                    )
            End Select

            If dt IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(filtro) Then
                Dim dv As DataView = dt.DefaultView
                Dim condiciones As New List(Of String)()
                Dim esc As String = filtro.Replace("'", "''")
                For Each col As DataColumn In dt.Columns
                    condiciones.Add("CONVERT([" & col.ColumnName & "], 'System.String') LIKE '%" & esc & "%'")
                Next
                dv.RowFilter = String.Join(" OR ", condiciones)
                dt = dv.ToTable()
            End If

            dtReporteActual = dt
            dgvReportes.DataSource = dtReporteActual
            lblTotalReporte.Text = "Total de registros: " & If(dtReporteActual IsNot Nothing, dtReporteActual.Rows.Count.ToString(), "0")
        Catch ex As Exception
            MessageBox.Show("Error al generar reporte: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub docImpresion_PrintPage(sender As Object, e As PrintPageEventArgs) Handles docImpresion.PrintPage
        Dim g As Graphics = e.Graphics
        Dim y As Integer = 45
        Dim xIzq As Integer = 45
        Dim titulo As String = If(cmbTipoReporte.SelectedItem IsNot Nothing, cmbTipoReporte.SelectedItem.ToString(), "Reporte")

        g.DrawString("SISTEMA DE GESTIÓN ACADÉMICA", New Font("Segoe UI", 14, FontStyle.Bold), New SolidBrush(ModuleEstilos.ColorAzulOscuro), xIzq, y)
        y += 26
        g.DrawString("REPORTE: " & titulo.ToUpper(), New Font("Segoe UI", 11, FontStyle.Bold), New SolidBrush(ModuleEstilos.ColorAzulPrincipal), xIzq, y)
        y += 22
        g.DrawString("Fecha de emisión: " & DateTime.Now.ToString("dd/MM/yyyy HH:mm"), New Font("Segoe UI", 9), Brushes.DimGray, xIzq, y)
        y += 26

        If dtReporteActual Is Nothing OrElse dtReporteActual.Rows.Count = 0 Then Return

        Dim fHeader As New Font("Segoe UI", 8.5F, FontStyle.Bold)
        Dim fRow As New Font("Segoe UI", 8.0F)
        Dim maxCols As Integer = Math.Min(dtReporteActual.Columns.Count, 6)
        Dim colAncho As Integer = CInt((e.PageBounds.Width - 90) / maxCols)

        g.FillRectangle(New SolidBrush(ModuleEstilos.ColorAzulPrincipal), xIzq, y, colAncho * maxCols, 24)
        For c As Integer = 0 To maxCols - 1
            g.DrawString(dtReporteActual.Columns(c).ColumnName, fHeader, Brushes.White, xIzq + (c * colAncho) + 4, y + 4)
        Next
        y += 26

        Dim maxFilas As Integer = Math.Min(dtReporteActual.Rows.Count, 35)
        For r As Integer = 0 To maxFilas - 1
            For c As Integer = 0 To maxCols - 1
                Dim val As String = dtReporteActual.Rows(r)(c).ToString()
                If val.Length > 24 Then val = val.Substring(0, 21) & "..."
                g.DrawString(val, fRow, Brushes.Black, xIzq + (c * colAncho) + 4, y + 3)
            Next
            g.DrawLine(Pens.LightGray, xIzq, y + 20, xIzq + (colAncho * maxCols), y + 20)
            y += 22
        Next
    End Sub

    Private Sub btnImprimirReporte_Click(sender As Object, e As EventArgs) Handles btnImprimirReporte.Click
        If dtReporteActual Is Nothing OrElse dtReporteActual.Rows.Count = 0 Then
            MessageBox.Show("No hay datos para imprimir.", "Reportes", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Using dlg As New PrintPreviewDialog()
            dlg.Document = docImpresion
            dlg.WindowState = FormWindowState.Maximized
            dlg.ShowDialog()
        End Using
    End Sub

    Private Sub btnExportarPDFReporte_Click(sender As Object, e As EventArgs) Handles btnExportarPDFReporte.Click
        If dtReporteActual Is Nothing OrElse dtReporteActual.Rows.Count = 0 Then
            MessageBox.Show("No hay datos para exportar.", "Reportes", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Using sfd As New SaveFileDialog()
            sfd.Filter = "Archivo PDF (*.pdf)|*.pdf"
            sfd.FileName = "Reporte_" & cmbTipoReporte.Text.Replace(" ", "_") & ".pdf"
            If sfd.ShowDialog() = DialogResult.OK Then
                docImpresion.PrinterSettings.PrinterName = "Microsoft Print to PDF"
                docImpresion.PrinterSettings.PrintToFile = True
                docImpresion.PrinterSettings.PrintFileName = sfd.FileName
                docImpresion.Print()
                MessageBox.Show("Reporte exportado a PDF correctamente.", "Exportar PDF", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End Using
    End Sub

    Private Sub btnCerrarReportes_Click(sender As Object, e As EventArgs) Handles btnCerrarReportes.Click
        Me.Close()
    End Sub

End Class

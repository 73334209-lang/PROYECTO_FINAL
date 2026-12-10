Imports System.Data.OleDb

Public Class FrmAsistencia
    Private idDetalleSeleccionado As Integer = 0
    Private idAsistenciaSeleccionada As Integer = 0
    Private cargando As Boolean = False

    Private Sub FrmAsistencia_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cargando = True
        CargarPeriodos()
        CargarCursos()
        CargarDocentes()
        cmbEstadoAsistencia.Items.Clear()
        cmbEstadoAsistencia.Items.AddRange(New Object() {"Presente", "Ausente", "Tardanza", "Justificado"})
        cmbEstadoAsistencia.SelectedIndex = 0
        cargando = False

        CargarEstudiantesMatriculados()
    End Sub

    Private Sub CargarPeriodos()
        Dim dt As DataTable = ModuleEstilos.ConsultarTabla("SELECT IdPeriodo, NombrePeriodo FROM Periodos ORDER BY IdPeriodo DESC")
        cmbPeriodoAsistencia.DataSource = dt
        cmbPeriodoAsistencia.DisplayMember = "NombrePeriodo"
        cmbPeriodoAsistencia.ValueMember = "IdPeriodo"
        If dt.Rows.Count > 0 Then cmbPeriodoAsistencia.SelectedIndex = 0
    End Sub

    Private Sub CargarCursos()
        Dim dt As DataTable = ModuleEstilos.ConsultarTabla("SELECT IdCurso, NombreCurso FROM Cursos WHERE Estado = 'Activo' ORDER BY NombreCurso")
        cmbCursoAsistencia.DataSource = dt
        cmbCursoAsistencia.DisplayMember = "NombreCurso"
        cmbCursoAsistencia.ValueMember = "IdCurso"
        If dt.Rows.Count > 0 Then cmbCursoAsistencia.SelectedIndex = 0
    End Sub

    Private Sub CargarDocentes()
        Dim dt As DataTable = ModuleEstilos.ConsultarTabla("SELECT IdDocente, (Apellidos & ', ' & Nombres) AS NombreCompleto FROM Docentes WHERE Estado = 'Activo' ORDER BY Apellidos")
        cmbDocenteAsistencia.DataSource = dt
        cmbDocenteAsistencia.DisplayMember = "NombreCompleto"
        cmbDocenteAsistencia.ValueMember = "IdDocente"
        If dt.Rows.Count > 0 Then cmbDocenteAsistencia.SelectedIndex = 0
    End Sub

    Private Sub Filtros_Changed(sender As Object, e As EventArgs) Handles cmbPeriodoAsistencia.SelectedIndexChanged, cmbCursoAsistencia.SelectedIndexChanged, dtpFechaAsistencia.ValueChanged
        If Not cargando Then
            CargarEstudiantesMatriculados()
        End If
    End Sub

    Private Sub CargarEstudiantesMatriculados()
        If cmbPeriodoAsistencia.SelectedValue Is Nothing OrElse TypeOf cmbPeriodoAsistencia.SelectedValue Is DataRowView Then Return
        If cmbCursoAsistencia.SelectedValue Is Nothing OrElse TypeOf cmbCursoAsistencia.SelectedValue Is DataRowView Then Return

        Dim idPeriodo As Integer = Convert.ToInt32(cmbPeriodoAsistencia.SelectedValue)
        Dim idCurso As Integer = Convert.ToInt32(cmbCursoAsistencia.SelectedValue)
        Dim fechaSel As DateTime = dtpFechaAsistencia.Value.Date

        Try
            Dim sql As String =
                "SELECT D.IdDetalle, E.CodigoEstudiante, " &
                "(E.ApellidoPaterno & ' ' & E.ApellidoMaterno & ', ' & E.Nombres) AS Estudiante, " &
                "A.IdAsistencia, A.EstadoAsistencia, A.Observacion " &
                "FROM ((DetalleMatricula AS D " &
                "INNER JOIN Matriculas AS M ON D.IdMatricula = M.IdMatricula) " &
                "INNER JOIN Estudiantes AS E ON M.IdEstudiante = E.IdEstudiante) " &
                "LEFT JOIN Asistencias AS A ON (D.IdDetalle = A.IdDetalleMatricula AND A.Fecha = ?) " &
                "WHERE M.IdPeriodo = ? AND D.IdCurso = ? AND M.Estado <> 'Anulada' " &
                "ORDER BY E.ApellidoPaterno, E.Nombres"

            Dim dt As DataTable = ModuleEstilos.ConsultarTabla(
                sql,
                New OleDbParameter("@p1", OleDbType.Date) With {.Value = fechaSel},
                New OleDbParameter("@p2", OleDbType.Integer) With {.Value = idPeriodo},
                New OleDbParameter("@p3", OleDbType.Integer) With {.Value = idCurso}
            )

            dgvEstudiantesAsistencia.DataSource = dt
            If dgvEstudiantesAsistencia.Columns.Contains("IdDetalle") Then dgvEstudiantesAsistencia.Columns("IdDetalle").Visible = False
            If dgvEstudiantesAsistencia.Columns.Contains("IdAsistencia") Then dgvEstudiantesAsistencia.Columns("IdAsistencia").Visible = False
            If dgvEstudiantesAsistencia.Columns.Contains("CodigoEstudiante") Then dgvEstudiantesAsistencia.Columns("CodigoEstudiante").HeaderText = "Código"
            If dgvEstudiantesAsistencia.Columns.Contains("EstadoAsistencia") Then dgvEstudiantesAsistencia.Columns("EstadoAsistencia").HeaderText = "Estado"
            If dgvEstudiantesAsistencia.Columns.Contains("Observacion") Then dgvEstudiantesAsistencia.Columns("Observacion").HeaderText = "Observación"

            idDetalleSeleccionado = 0
            idAsistenciaSeleccionada = 0
        Catch ex As Exception
            MessageBox.Show("Error al cargar estudiantes matriculados: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub dgvEstudiantesAsistencia_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvEstudiantesAsistencia.CellClick
        If e.RowIndex < 0 Then Return
        Dim fila As DataGridViewRow = dgvEstudiantesAsistencia.Rows(e.RowIndex)
        idDetalleSeleccionado = Convert.ToInt32(fila.Cells("IdDetalle").Value)
        idAsistenciaSeleccionada = If(IsDBNull(fila.Cells("IdAsistencia").Value), 0, Convert.ToInt32(fila.Cells("IdAsistencia").Value))

        If Not IsDBNull(fila.Cells("EstadoAsistencia").Value) AndAlso Not String.IsNullOrWhiteSpace(fila.Cells("EstadoAsistencia").Value.ToString()) Then
            cmbEstadoAsistencia.Text = fila.Cells("EstadoAsistencia").Value.ToString()
        Else
            cmbEstadoAsistencia.SelectedIndex = 0
        End If
        txtObservacionAsistencia.Text = If(IsDBNull(fila.Cells("Observacion").Value), "", fila.Cells("Observacion").Value.ToString())
    End Sub

    Private Sub btnGuardarAsistencia_Click(sender As Object, e As EventArgs) Handles btnGuardarAsistencia.Click
        If idDetalleSeleccionado = 0 Then
            MessageBox.Show("Seleccione un estudiante de la lista.", "Asistencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If idAsistenciaSeleccionada > 0 Then
            MessageBox.Show("El estudiante ya tiene asistencia registrada en esta fecha. Use Modificar si desea actualizarla.", "Registro duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Dim idUsuarioReg As Integer = If(ModuleSesion.IdUsuarioActual > 0, ModuleSesion.IdUsuarioActual, 1)
            ModuleEstilos.EjecutarComando(
                "INSERT INTO Asistencias (IdDetalleMatricula, Fecha, EstadoAsistencia, Observacion, IdUsuario) VALUES (?, ?, ?, ?, ?)",
                New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idDetalleSeleccionado},
                New OleDbParameter("@p2", OleDbType.Date) With {.Value = dtpFechaAsistencia.Value.Date},
                New OleDbParameter("@p3", OleDbType.VarWChar) With {.Value = cmbEstadoAsistencia.Text},
                New OleDbParameter("@p4", OleDbType.VarWChar) With {.Value = txtObservacionAsistencia.Text.Trim()},
                New OleDbParameter("@p5", OleDbType.Integer) With {.Value = idUsuarioReg}
            )
            MessageBox.Show("Asistencia registrada correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarEstudiantesMatriculados()
        Catch ex As Exception
            MessageBox.Show("Error al guardar asistencia: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnModificarAsistencia_Click(sender As Object, e As EventArgs) Handles btnModificarAsistencia.Click
        If idAsistenciaSeleccionada = 0 Then
            MessageBox.Show("Seleccione un estudiante que ya tenga asistencia registrada en esta fecha.", "Modificar asistencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            ModuleEstilos.EjecutarComando(
                "UPDATE Asistencias SET EstadoAsistencia = ?, Observacion = ? WHERE IdAsistencia = ?",
                New OleDbParameter("@p1", OleDbType.VarWChar) With {.Value = cmbEstadoAsistencia.Text},
                New OleDbParameter("@p2", OleDbType.VarWChar) With {.Value = txtObservacionAsistencia.Text.Trim()},
                New OleDbParameter("@p3", OleDbType.Integer) With {.Value = idAsistenciaSeleccionada}
            )
            MessageBox.Show("Asistencia modificada correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarEstudiantesMatriculados()
        Catch ex As Exception
            MessageBox.Show("Error al modificar asistencia: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnLimpiarAsistencia_Click(sender As Object, e As EventArgs) Handles btnLimpiarAsistencia.Click
        idDetalleSeleccionado = 0
        idAsistenciaSeleccionada = 0
        cmbEstadoAsistencia.SelectedIndex = 0
        txtObservacionAsistencia.Clear()
        dgvEstudiantesAsistencia.ClearSelection()
    End Sub

    Private Sub btnCerrarAsistencia_Click(sender As Object, e As EventArgs) Handles btnCerrarAsistencia.Click
        Me.Close()
    End Sub

End Class

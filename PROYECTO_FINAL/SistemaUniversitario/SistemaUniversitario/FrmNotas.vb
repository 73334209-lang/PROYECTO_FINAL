Imports System.Data.OleDb

Public Class FrmNotas
    Private idNotaSeleccionada As Integer = 0
    Private cargando As Boolean = False

    Private Sub FrmNotas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cargando = True
        CargarPeriodos()
        CargarCursos()
        CargarDocentes()
        cmbTipoEvaluacion.Items.Clear()
        cmbTipoEvaluacion.Items.AddRange(New Object() {"Práctica calificada 1", "Práctica calificada 2", "Examen parcial", "Examen final", "Trabajo / Proyecto"})
        cmbTipoEvaluacion.SelectedIndex = 0
        cargando = False

        CargarEstudiantesDelCurso()
    End Sub

    Private Sub CargarPeriodos()
        Dim dt As DataTable = ModuleEstilos.ConsultarTabla("SELECT IdPeriodo, NombrePeriodo FROM Periodos ORDER BY IdPeriodo DESC")
        cmbPeriodoNotas.DataSource = dt
        cmbPeriodoNotas.DisplayMember = "NombrePeriodo"
        cmbPeriodoNotas.ValueMember = "IdPeriodo"
        If dt.Rows.Count > 0 Then cmbPeriodoNotas.SelectedIndex = 0
    End Sub

    Private Sub CargarCursos()
        Dim dt As DataTable = ModuleEstilos.ConsultarTabla("SELECT IdCurso, NombreCurso FROM Cursos WHERE Estado = 'Activo' ORDER BY NombreCurso")
        cmbCursoNotas.DataSource = dt
        cmbCursoNotas.DisplayMember = "NombreCurso"
        cmbCursoNotas.ValueMember = "IdCurso"
        If dt.Rows.Count > 0 Then cmbCursoNotas.SelectedIndex = 0
    End Sub

    Private Sub CargarDocentes()
        Dim dt As DataTable = ModuleEstilos.ConsultarTabla("SELECT IdDocente, (Apellidos & ', ' & Nombres) AS NombreCompleto FROM Docentes WHERE Estado = 'Activo' ORDER BY Apellidos")
        cmbDocenteNotas.DataSource = dt
        cmbDocenteNotas.DisplayMember = "NombreCompleto"
        cmbDocenteNotas.ValueMember = "IdDocente"
        If dt.Rows.Count > 0 Then cmbDocenteNotas.SelectedIndex = 0
    End Sub

    Private Sub Filtros_Changed(sender As Object, e As EventArgs) Handles cmbPeriodoNotas.SelectedIndexChanged, cmbCursoNotas.SelectedIndexChanged
        If Not cargando Then
            CargarEstudiantesDelCurso()
        End If
    End Sub

    Private Sub CargarEstudiantesDelCurso()
        If cmbPeriodoNotas.SelectedValue Is Nothing OrElse TypeOf cmbPeriodoNotas.SelectedValue Is DataRowView Then Return
        If cmbCursoNotas.SelectedValue Is Nothing OrElse TypeOf cmbCursoNotas.SelectedValue Is DataRowView Then Return

        Dim idPeriodo As Integer = Convert.ToInt32(cmbPeriodoNotas.SelectedValue)
        Dim idCurso As Integer = Convert.ToInt32(cmbCursoNotas.SelectedValue)

        Dim dt As DataTable = ModuleEstilos.ConsultarTabla(
            "SELECT D.IdDetalle, (E.CodigoEstudiante & ' - ' & E.ApellidoPaterno & ' ' & E.ApellidoMaterno & ', ' & E.Nombres) AS Estudiante " &
            "FROM (DetalleMatricula AS D " &
            "INNER JOIN Matriculas AS M ON D.IdMatricula = M.IdMatricula) " &
            "INNER JOIN Estudiantes AS E ON M.IdEstudiante = E.IdEstudiante " &
            "WHERE M.IdPeriodo = ? AND D.IdCurso = ? AND M.Estado <> 'Anulada' " &
            "ORDER BY E.ApellidoPaterno",
            New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idPeriodo},
            New OleDbParameter("@p2", OleDbType.Integer) With {.Value = idCurso}
        )

        cargando = True
        cmbEstudianteNotas.DataSource = dt
        cmbEstudianteNotas.DisplayMember = "Estudiante"
        cmbEstudianteNotas.ValueMember = "IdDetalle"
        If dt.Rows.Count > 0 Then
            cmbEstudianteNotas.SelectedIndex = 0
        Else
            cmbEstudianteNotas.SelectedIndex = -1
        End If
        cargando = False

        CargarNotasEstudiante()
    End Sub

    Private Sub cmbEstudianteNotas_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbEstudianteNotas.SelectedIndexChanged
        If Not cargando Then
            CargarNotasEstudiante()
        End If
    End Sub

    Private Sub CargarNotasEstudiante()
        If cmbEstudianteNotas.SelectedValue Is Nothing OrElse TypeOf cmbEstudianteNotas.SelectedValue Is DataRowView Then
            dgvNotas.DataSource = Nothing
            lblPromedioNotas.Text = "Promedio actual: 0.00  |  Estado: --"
            Return
        End If

        Dim idDetalle As Integer = Convert.ToInt32(cmbEstudianteNotas.SelectedValue)
        Dim dt As DataTable = ModuleEstilos.ConsultarTabla(
            "SELECT N.IdNota, N.TipoEvaluacion, N.Nota, N.Porcentaje, N.FechaRegistro, (D.Apellidos & ', ' & D.Nombres) AS Docente " &
            "FROM Notas AS N LEFT JOIN Docentes AS D ON N.IdDocente = D.IdDocente " &
            "WHERE N.IdDetalleMatricula = ? ORDER BY N.IdNota DESC",
            New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idDetalle}
        )

        dgvNotas.DataSource = dt
        If dgvNotas.Columns.Contains("IdNota") Then dgvNotas.Columns("IdNota").Visible = False
        If dgvNotas.Columns.Contains("TipoEvaluacion") Then dgvNotas.Columns("TipoEvaluacion").HeaderText = "Evaluación"
        If dgvNotas.Columns.Contains("FechaRegistro") Then
            dgvNotas.Columns("FechaRegistro").HeaderText = "Fecha"
            dgvNotas.Columns("FechaRegistro").DefaultCellStyle.Format = "dd/MM/yyyy"
        End If

        ActualizarPromedio(idDetalle, dt)
        idNotaSeleccionada = 0
    End Sub

    Private Sub ActualizarPromedio(idDetalle As Integer, dt As DataTable)
        Dim sumaPonderada As Double = 0
        Dim sumaPorcentajes As Double = 0
        For Each r As DataRow In dt.Rows
            Dim nota As Double = Convert.ToDouble(r("Nota"))
            Dim pct As Double = Convert.ToDouble(r("Porcentaje"))
            sumaPonderada += (nota * pct)
            sumaPorcentajes += pct
        Next

        Dim promedio As Double = If(sumaPorcentajes > 0, sumaPonderada / sumaPorcentajes, 0)
        Dim estado As String = If(dt.Rows.Count = 0, "En curso", If(promedio >= 11.0, "Aprobado", "Desaprobado"))
        lblPromedioNotas.Text = "Promedio actual: " & promedio.ToString("0.00") & "  |  Estado: " & estado
        lblPromedioNotas.ForeColor = If(promedio >= 11.0, ModuleEstilos.ColorVerdeConfirmar, ModuleEstilos.ColorRojoEliminar)

        ModuleEstilos.EjecutarComando(
            "UPDATE DetalleMatricula SET NotaFinal = ?, EstadoCurso = ? WHERE IdDetalle = ?",
            New OleDbParameter("@p1", OleDbType.Double) With {.Value = Math.Round(promedio, 2)},
            New OleDbParameter("@p2", OleDbType.VarWChar) With {.Value = estado},
            New OleDbParameter("@p3", OleDbType.Integer) With {.Value = idDetalle}
        )
    End Sub

    Private Function ValidarNota(ByRef valorNota As Double) As Boolean
        If cmbEstudianteNotas.SelectedIndex = -1 OrElse cmbDocenteNotas.SelectedIndex = -1 Then
            MessageBox.Show("Seleccione un estudiante matriculado y un docente.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        If Not Double.TryParse(txtNota.Text.Trim(), valorNota) OrElse valorNota < 0 OrElse valorNota > 20 Then
            MessageBox.Show("Ingrese una nota válida entre 0 y 20.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNota.Focus()
            Return False
        End If
        Return True
    End Function

    Private Sub btnGuardarNota_Click(sender As Object, e As EventArgs) Handles btnGuardarNota.Click
        Dim notaVal As Double
        If Not ValidarNota(notaVal) Then Return

        Dim idDetalle As Integer = Convert.ToInt32(cmbEstudianteNotas.SelectedValue)
        Dim tipoEval As String = cmbTipoEvaluacion.Text

        Dim existe As Object = ModuleEstilos.EjecutarEscalar(
            "SELECT COUNT(*) FROM Notas WHERE IdDetalleMatricula = ? AND TipoEvaluacion = ?",
            New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idDetalle},
            New OleDbParameter("@p2", OleDbType.VarWChar) With {.Value = tipoEval}
        )
        If Convert.ToInt32(existe) > 0 Then
            MessageBox.Show("Ya existe una calificación registrada para esa evaluación. Use Modificar.", "Registro duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            ModuleEstilos.EjecutarComando(
                "INSERT INTO Notas (IdDetalleMatricula, TipoEvaluacion, Nota, Porcentaje, FechaRegistro, IdDocente) VALUES (?, ?, ?, ?, ?, ?)",
                New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idDetalle},
                New OleDbParameter("@p2", OleDbType.VarWChar) With {.Value = tipoEval},
                New OleDbParameter("@p3", OleDbType.Double) With {.Value = notaVal},
                New OleDbParameter("@p4", OleDbType.Double) With {.Value = Convert.ToDouble(nudPorcentaje.Value)},
                New OleDbParameter("@p5", OleDbType.Date) With {.Value = DateTime.Now},
                New OleDbParameter("@p6", OleDbType.Integer) With {.Value = Convert.ToInt32(cmbDocenteNotas.SelectedValue)}
            )
            MessageBox.Show("Calificación registrada correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtNota.Clear()
            CargarNotasEstudiante()
        Catch ex As Exception
            MessageBox.Show("Error al guardar calificación: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub dgvNotas_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvNotas.CellClick
        If e.RowIndex < 0 Then Return
        Dim fila As DataGridViewRow = dgvNotas.Rows(e.RowIndex)
        idNotaSeleccionada = Convert.ToInt32(fila.Cells("IdNota").Value)
        cmbTipoEvaluacion.Text = fila.Cells("TipoEvaluacion").Value.ToString()
        txtNota.Text = fila.Cells("Nota").Value.ToString()
        nudPorcentaje.Value = Convert.ToDecimal(fila.Cells("Porcentaje").Value)
    End Sub

    Private Sub btnModificarNota_Click(sender As Object, e As EventArgs) Handles btnModificarNota.Click
        If idNotaSeleccionada = 0 Then
            MessageBox.Show("Seleccione una calificación de la lista.", "Modificar", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Dim notaVal As Double
        If Not ValidarNota(notaVal) Then Return

        Try
            ModuleEstilos.EjecutarComando(
                "UPDATE Notas SET TipoEvaluacion = ?, Nota = ?, Porcentaje = ?, IdDocente = ? WHERE IdNota = ?",
                New OleDbParameter("@p1", OleDbType.VarWChar) With {.Value = cmbTipoEvaluacion.Text},
                New OleDbParameter("@p2", OleDbType.Double) With {.Value = notaVal},
                New OleDbParameter("@p3", OleDbType.Double) With {.Value = Convert.ToDouble(nudPorcentaje.Value)},
                New OleDbParameter("@p4", OleDbType.Integer) With {.Value = Convert.ToInt32(cmbDocenteNotas.SelectedValue)},
                New OleDbParameter("@p5", OleDbType.Integer) With {.Value = idNotaSeleccionada}
            )
            MessageBox.Show("Calificación modificada correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtNota.Clear()
            CargarNotasEstudiante()
        Catch ex As Exception
            MessageBox.Show("Error al modificar calificación: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnEliminarNota_Click(sender As Object, e As EventArgs) Handles btnEliminarNota.Click
        If idNotaSeleccionada = 0 Then
            MessageBox.Show("Seleccione una calificación de la lista.", "Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If MessageBox.Show("¿Desea eliminar la calificación seleccionada?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return
        Try
            ModuleEstilos.EjecutarComando("DELETE FROM Notas WHERE IdNota = ?", New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idNotaSeleccionada})
            MessageBox.Show("Calificación eliminada correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtNota.Clear()
            CargarNotasEstudiante()
        Catch ex As Exception
            MessageBox.Show("Error al eliminar calificación: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnLimpiarNota_Click(sender As Object, e As EventArgs) Handles btnLimpiarNota.Click
        idNotaSeleccionada = 0
        txtNota.Clear()
        nudPorcentaje.Value = 25
        dgvNotas.ClearSelection()
    End Sub

    Private Sub btnCerrarNotas_Click(sender As Object, e As EventArgs) Handles btnCerrarNotas.Click
        Me.Close()
    End Sub

End Class

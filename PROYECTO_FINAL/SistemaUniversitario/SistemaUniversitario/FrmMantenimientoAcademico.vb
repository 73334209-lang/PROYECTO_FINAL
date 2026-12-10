Imports System.ComponentModel
Imports System.Data.OleDb

Public Class FrmMantenimientoAcademico
    Private idCarreraSeleccionada As Integer = 0
    Private idCursoSeleccionado As Integer = 0
    Private idPeriodoSeleccionado As Integer = 0
    Private idAulaSeleccionada As Integer = 0

    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property TabInicial As Integer = 0

    Private Sub FrmMantenimientoAcademico_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If TabInicial >= 0 AndAlso TabInicial < TabControl1.TabCount Then
            TabControl1.SelectedIndex = TabInicial
        End If

        ConfigurarCombos()
        CargarCarreras()
        CargarCarrerasEnComboCursos()
        CargarCursos()
        CargarPeriodos()
        CargarAulas()

        PrepararNuevaCarrera()
        PrepararNuevoCurso()
        PrepararNuevoPeriodo()
        PrepararNuevaAula()
    End Sub

    Private Sub ConfigurarCombos()
        ' Carreras
        cmbModalidad.Items.Clear()
        cmbModalidad.Items.AddRange(New Object() {"Presencial", "Semipresencial", "Virtual"})
        cmbTurno.Items.Clear()
        cmbTurno.Items.AddRange(New Object() {"Mañana", "Tarde", "Noche"})
        cmbEstadoCarrera.Items.Clear()
        cmbEstadoCarrera.Items.AddRange(New Object() {"Activo", "Inactivo"})

        ' Cursos
        cmbTipoCurso.Items.Clear()
        cmbTipoCurso.Items.AddRange(New Object() {"Obligatorio", "Electivo"})
        cmbEstadoCurso.Items.Clear()
        cmbEstadoCurso.Items.AddRange(New Object() {"Activo", "Inactivo"})

        ' Periodos
        cmbEstadoPeriodo.Items.Clear()
        cmbEstadoPeriodo.Items.AddRange(New Object() {"Planificado", "En curso", "Finalizado", "Cerrado"})

        ' Aulas
        cmbTipoAula.Items.Clear()
        cmbTipoAula.Items.AddRange(New Object() {"Aula convencional", "Laboratorio", "Taller", "Auditorio"})
        cmbEstadoAula.Items.Clear()
        cmbEstadoAula.Items.AddRange(New Object() {"Activo", "Inactivo"})
    End Sub

#Region "1. Carreras"

    Private Sub CargarCarreras(Optional filtro As String = "")
        Try
            Dim sqlBase As String = "SELECT IdCarrera, CodigoCarrera, NombreCarrera, DuracionCiclos, Modalidad, Turno, Estado FROM Carreras "
            Dim tabla As DataTable
            If String.IsNullOrWhiteSpace(filtro) Then
                tabla = ModuleEstilos.ConsultarTabla(sqlBase & "ORDER BY IdCarrera DESC")
            Else
                Dim crit As String = "%" & filtro.Trim() & "%"
                tabla = ModuleEstilos.ConsultarTabla(
                    sqlBase & "WHERE CodigoCarrera LIKE ? OR NombreCarrera LIKE ? ORDER BY IdCarrera DESC",
                    New OleDbParameter("@p1", OleDbType.VarWChar) With {.Value = crit},
                    New OleDbParameter("@p2", OleDbType.VarWChar) With {.Value = crit}
                )
            End If

            dgvCarreras.DataSource = tabla
            If dgvCarreras.Columns.Contains("IdCarrera") Then dgvCarreras.Columns("IdCarrera").Visible = False
            If dgvCarreras.Columns.Contains("CodigoCarrera") Then dgvCarreras.Columns("CodigoCarrera").HeaderText = "Código"
            If dgvCarreras.Columns.Contains("NombreCarrera") Then dgvCarreras.Columns("NombreCarrera").HeaderText = "Carrera"
            If dgvCarreras.Columns.Contains("DuracionCiclos") Then dgvCarreras.Columns("DuracionCiclos").HeaderText = "Ciclos"
            lblTotalCarreras.Text = "Total de carreras: " & tabla.Rows.Count.ToString()
        Catch ex As Exception
            MessageBox.Show("Error al cargar carreras: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub PrepararNuevaCarrera()
        idCarreraSeleccionada = 0
        txtCodigoCarrera.Clear()
        txtNombreCarrera.Clear()
        nudDuracionCarrera.Value = 6
        cmbModalidad.SelectedIndex = 0
        cmbTurno.SelectedIndex = 0
        cmbEstadoCarrera.SelectedIndex = 0
        dgvCarreras.ClearSelection()
        txtCodigoCarrera.Focus()
    End Sub

    Private Function ValidarCarrera() As Boolean
        If String.IsNullOrWhiteSpace(txtCodigoCarrera.Text) Then
            MessageBox.Show("Ingrese el código de la carrera.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtCodigoCarrera.Focus()
            Return False
        End If
        If String.IsNullOrWhiteSpace(txtNombreCarrera.Text) Then
            MessageBox.Show("Ingrese el nombre de la carrera.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNombreCarrera.Focus()
            Return False
        End If
        If cmbModalidad.SelectedIndex = -1 OrElse cmbTurno.SelectedIndex = -1 OrElse cmbEstadoCarrera.SelectedIndex = -1 Then
            MessageBox.Show("Seleccione modalidad, turno y estado.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        Return True
    End Function

    Private Function ExisteCodigoCarrera(codigo As String, idExcluir As Integer) As Boolean
        Dim res As Object = ModuleEstilos.EjecutarEscalar(
            "SELECT COUNT(*) FROM Carreras WHERE CodigoCarrera = ? AND IdCarrera <> ?",
            New OleDbParameter("@p1", OleDbType.VarWChar) With {.Value = codigo},
            New OleDbParameter("@p2", OleDbType.Integer) With {.Value = idExcluir}
        )
        Return Convert.ToInt32(res) > 0
    End Function

    Private Sub btnNuevaCarrera_Click(sender As Object, e As EventArgs) Handles btnNuevaCarrera.Click
        PrepararNuevaCarrera()
    End Sub

    Private Sub btnLimpiarCarrera_Click(sender As Object, e As EventArgs) Handles btnLimpiarCarrera.Click
        txtBuscarCarrera.Clear()
        PrepararNuevaCarrera()
        CargarCarreras()
    End Sub

    Private Sub btnGuardarCarrera_Click(sender As Object, e As EventArgs) Handles btnGuardarCarrera.Click
        If Not ValidarCarrera() Then Return
        Dim codigo As String = txtCodigoCarrera.Text.Trim()
        Try
            If ExisteCodigoCarrera(codigo, 0) Then
                MessageBox.Show("Ya existe una carrera con ese código.", "Registro duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            ModuleEstilos.EjecutarComando(
                "INSERT INTO Carreras (CodigoCarrera, NombreCarrera, DuracionCiclos, Modalidad, Turno, Estado) VALUES (?, ?, ?, ?, ?, ?)",
                New OleDbParameter("@p1", OleDbType.VarWChar) With {.Value = codigo},
                New OleDbParameter("@p2", OleDbType.VarWChar) With {.Value = txtNombreCarrera.Text.Trim()},
                New OleDbParameter("@p3", OleDbType.Integer) With {.Value = Convert.ToInt32(nudDuracionCarrera.Value)},
                New OleDbParameter("@p4", OleDbType.VarWChar) With {.Value = cmbModalidad.Text},
                New OleDbParameter("@p5", OleDbType.VarWChar) With {.Value = cmbTurno.Text},
                New OleDbParameter("@p6", OleDbType.VarWChar) With {.Value = cmbEstadoCarrera.Text}
            )
            MessageBox.Show("Carrera registrada correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarCarreras()
            CargarCarrerasEnComboCursos()
            PrepararNuevaCarrera()
        Catch ex As Exception
            MessageBox.Show("No se pudo guardar la carrera: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub dgvCarreras_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvCarreras.CellClick
        If e.RowIndex < 0 Then Return
        Dim fila As DataGridViewRow = dgvCarreras.Rows(e.RowIndex)
        idCarreraSeleccionada = Convert.ToInt32(fila.Cells("IdCarrera").Value)
        txtCodigoCarrera.Text = fila.Cells("CodigoCarrera").Value.ToString()
        txtNombreCarrera.Text = fila.Cells("NombreCarrera").Value.ToString()
        nudDuracionCarrera.Value = Convert.ToDecimal(fila.Cells("DuracionCiclos").Value)
        cmbModalidad.Text = fila.Cells("Modalidad").Value.ToString()
        cmbTurno.Text = fila.Cells("Turno").Value.ToString()
        cmbEstadoCarrera.Text = fila.Cells("Estado").Value.ToString()
    End Sub

    Private Sub btnModificarCarrera_Click(sender As Object, e As EventArgs) Handles btnModificarCarrera.Click
        If idCarreraSeleccionada = 0 Then
            MessageBox.Show("Seleccione una carrera de la lista.", "Modificar", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If Not ValidarCarrera() Then Return
        Dim codigo As String = txtCodigoCarrera.Text.Trim()
        Try
            If ExisteCodigoCarrera(codigo, idCarreraSeleccionada) Then
                MessageBox.Show("Ya existe otra carrera con ese código.", "Registro duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            ModuleEstilos.EjecutarComando(
                "UPDATE Carreras SET CodigoCarrera = ?, NombreCarrera = ?, DuracionCiclos = ?, Modalidad = ?, Turno = ?, Estado = ? WHERE IdCarrera = ?",
                New OleDbParameter("@p1", OleDbType.VarWChar) With {.Value = codigo},
                New OleDbParameter("@p2", OleDbType.VarWChar) With {.Value = txtNombreCarrera.Text.Trim()},
                New OleDbParameter("@p3", OleDbType.Integer) With {.Value = Convert.ToInt32(nudDuracionCarrera.Value)},
                New OleDbParameter("@p4", OleDbType.VarWChar) With {.Value = cmbModalidad.Text},
                New OleDbParameter("@p5", OleDbType.VarWChar) With {.Value = cmbTurno.Text},
                New OleDbParameter("@p6", OleDbType.VarWChar) With {.Value = cmbEstadoCarrera.Text},
                New OleDbParameter("@p7", OleDbType.Integer) With {.Value = idCarreraSeleccionada}
            )
            MessageBox.Show("Carrera modificada correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarCarreras()
            CargarCarrerasEnComboCursos()
            PrepararNuevaCarrera()
        Catch ex As Exception
            MessageBox.Show("No se pudo modificar la carrera: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnEliminarCarrera_Click(sender As Object, e As EventArgs) Handles btnEliminarCarrera.Click
        If idCarreraSeleccionada = 0 Then
            MessageBox.Show("Seleccione una carrera de la lista.", "Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If MessageBox.Show("¿Desea eliminar la carrera seleccionada?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return
        Try
            ModuleEstilos.EjecutarComando("DELETE FROM Carreras WHERE IdCarrera = ?", New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idCarreraSeleccionada})
            MessageBox.Show("Carrera eliminada correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarCarreras()
            CargarCarrerasEnComboCursos()
            PrepararNuevaCarrera()
        Catch ex As OleDbException
            MessageBox.Show("No se puede eliminar la carrera porque tiene estudiantes o cursos asociados.", "Error de eliminación", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnBuscarCarrera_Click(sender As Object, e As EventArgs) Handles btnBuscarCarrera.Click
        CargarCarreras(txtBuscarCarrera.Text)
    End Sub

    Private Sub txtBuscarCarrera_TextChanged(sender As Object, e As EventArgs) Handles txtBuscarCarrera.TextChanged
        If String.IsNullOrWhiteSpace(txtBuscarCarrera.Text) Then CargarCarreras()
    End Sub

#End Region

#Region "2. Cursos"

    Private Sub CargarCarrerasEnComboCursos()
        Try
            Dim tabla As DataTable = ModuleEstilos.ConsultarTabla("SELECT IdCarrera, NombreCarrera FROM Carreras ORDER BY NombreCarrera")
            cmbCarreraCurso.DataSource = tabla
            cmbCarreraCurso.DisplayMember = "NombreCarrera"
            cmbCarreraCurso.ValueMember = "IdCarrera"
            cmbCarreraCurso.SelectedIndex = -1
        Catch ex As Exception
            MessageBox.Show("Error al cargar carreras: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CargarCursos(Optional filtro As String = "")
        Try
            Dim sqlBase As String =
                "SELECT C.IdCurso, C.CodigoCurso, C.NombreCurso, CA.NombreCarrera, C.Ciclo, C.Creditos, C.HorasSemanales, C.TipoCurso, C.Estado " &
                "FROM Cursos AS C LEFT JOIN Carreras AS CA ON C.IdCarrera = CA.IdCarrera "
            Dim tabla As DataTable
            If String.IsNullOrWhiteSpace(filtro) Then
                tabla = ModuleEstilos.ConsultarTabla(sqlBase & "ORDER BY C.IdCurso DESC")
            Else
                Dim crit As String = "%" & filtro.Trim() & "%"
                tabla = ModuleEstilos.ConsultarTabla(
                    sqlBase & "WHERE C.CodigoCurso LIKE ? OR C.NombreCurso LIKE ? OR CA.NombreCarrera LIKE ? ORDER BY C.IdCurso DESC",
                    New OleDbParameter("@p1", OleDbType.VarWChar) With {.Value = crit},
                    New OleDbParameter("@p2", OleDbType.VarWChar) With {.Value = crit},
                    New OleDbParameter("@p3", OleDbType.VarWChar) With {.Value = crit}
                )
            End If

            dgvCursos.DataSource = tabla
            If dgvCursos.Columns.Contains("IdCurso") Then dgvCursos.Columns("IdCurso").Visible = False
            If dgvCursos.Columns.Contains("CodigoCurso") Then dgvCursos.Columns("CodigoCurso").HeaderText = "Código"
            If dgvCursos.Columns.Contains("NombreCurso") Then dgvCursos.Columns("NombreCurso").HeaderText = "Curso"
            If dgvCursos.Columns.Contains("NombreCarrera") Then dgvCursos.Columns("NombreCarrera").HeaderText = "Carrera"
            If dgvCursos.Columns.Contains("HorasSemanales") Then dgvCursos.Columns("HorasSemanales").HeaderText = "Horas"
            If dgvCursos.Columns.Contains("TipoCurso") Then dgvCursos.Columns("TipoCurso").HeaderText = "Tipo"
            lblTotalCursos.Text = "Total de cursos: " & tabla.Rows.Count.ToString()
        Catch ex As Exception
            MessageBox.Show("Error al cargar cursos: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub PrepararNuevoCurso()
        idCursoSeleccionado = 0
        txtCodigoCurso.Clear()
        txtNombreCurso.Clear()
        cmbCarreraCurso.SelectedIndex = -1
        nudCicloCurso.Value = 1
        nudCreditosCurso.Value = 4
        nudHorasSemanales.Value = 4
        cmbTipoCurso.SelectedIndex = 0
        cmbEstadoCurso.SelectedIndex = 0
        dgvCursos.ClearSelection()
        txtCodigoCurso.Focus()
    End Sub

    Private Function ValidarCurso() As Boolean
        If String.IsNullOrWhiteSpace(txtCodigoCurso.Text) OrElse String.IsNullOrWhiteSpace(txtNombreCurso.Text) Then
            MessageBox.Show("Ingrese el código y nombre del curso.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        If cmbCarreraCurso.SelectedIndex = -1 Then
            MessageBox.Show("Seleccione la carrera del curso.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        If nudCicloCurso.Value <= 0 OrElse nudCreditosCurso.Value <= 0 OrElse nudHorasSemanales.Value <= 0 Then
            MessageBox.Show("Ciclo, créditos y horas semanales deben ser mayores que cero.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        Return True
    End Function

    Private Function ExisteCodigoCurso(codigo As String, idExcluir As Integer) As Boolean
        Dim res As Object = ModuleEstilos.EjecutarEscalar(
            "SELECT COUNT(*) FROM Cursos WHERE CodigoCurso = ? AND IdCurso <> ?",
            New OleDbParameter("@p1", OleDbType.VarWChar) With {.Value = codigo},
            New OleDbParameter("@p2", OleDbType.Integer) With {.Value = idExcluir}
        )
        Return Convert.ToInt32(res) > 0
    End Function

    Private Sub btnNuevoCurso_Click(sender As Object, e As EventArgs) Handles btnNuevoCurso.Click
        PrepararNuevoCurso()
    End Sub

    Private Sub btnLimpiarCurso_Click(sender As Object, e As EventArgs) Handles btnLimpiarCurso.Click
        txtBuscarCurso.Clear()
        PrepararNuevoCurso()
        CargarCursos()
    End Sub

    Private Sub btnGuardarCurso_Click(sender As Object, e As EventArgs) Handles btnGuardarCurso.Click
        If Not ValidarCurso() Then Return
        Dim codigo As String = txtCodigoCurso.Text.Trim()
        Try
            If ExisteCodigoCurso(codigo, 0) Then
                MessageBox.Show("Ya existe un curso con ese código.", "Registro duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            ModuleEstilos.EjecutarComando(
                "INSERT INTO Cursos (CodigoCurso, NombreCurso, IdCarrera, Ciclo, Creditos, HorasSemanales, TipoCurso, Estado) VALUES (?, ?, ?, ?, ?, ?, ?, ?)",
                New OleDbParameter("@p1", OleDbType.VarWChar) With {.Value = codigo},
                New OleDbParameter("@p2", OleDbType.VarWChar) With {.Value = txtNombreCurso.Text.Trim()},
                New OleDbParameter("@p3", OleDbType.Integer) With {.Value = Convert.ToInt32(cmbCarreraCurso.SelectedValue)},
                New OleDbParameter("@p4", OleDbType.Integer) With {.Value = Convert.ToInt32(nudCicloCurso.Value)},
                New OleDbParameter("@p5", OleDbType.Integer) With {.Value = Convert.ToInt32(nudCreditosCurso.Value)},
                New OleDbParameter("@p6", OleDbType.Integer) With {.Value = Convert.ToInt32(nudHorasSemanales.Value)},
                New OleDbParameter("@p7", OleDbType.VarWChar) With {.Value = cmbTipoCurso.Text},
                New OleDbParameter("@p8", OleDbType.VarWChar) With {.Value = cmbEstadoCurso.Text}
            )
            MessageBox.Show("Curso registrado correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarCursos()
            PrepararNuevoCurso()
        Catch ex As Exception
            MessageBox.Show("No se pudo guardar el curso: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub dgvCursos_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvCursos.CellClick
        If e.RowIndex < 0 Then Return
        Dim fila As DataGridViewRow = dgvCursos.Rows(e.RowIndex)
        idCursoSeleccionado = Convert.ToInt32(fila.Cells("IdCurso").Value)
        txtCodigoCurso.Text = fila.Cells("CodigoCurso").Value.ToString()
        txtNombreCurso.Text = fila.Cells("NombreCurso").Value.ToString()
        cmbCarreraCurso.Text = fila.Cells("NombreCarrera").Value.ToString()
        nudCicloCurso.Value = Convert.ToDecimal(fila.Cells("Ciclo").Value)
        nudCreditosCurso.Value = Convert.ToDecimal(fila.Cells("Creditos").Value)
        nudHorasSemanales.Value = Convert.ToDecimal(fila.Cells("HorasSemanales").Value)
        cmbTipoCurso.Text = fila.Cells("TipoCurso").Value.ToString()
        cmbEstadoCurso.Text = fila.Cells("Estado").Value.ToString()
    End Sub

    Private Sub btnModificarCurso_Click(sender As Object, e As EventArgs) Handles btnModificarCurso.Click
        If idCursoSeleccionado = 0 Then
            MessageBox.Show("Seleccione un curso de la lista.", "Modificar", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If Not ValidarCurso() Then Return
        Dim codigo As String = txtCodigoCurso.Text.Trim()
        Try
            If ExisteCodigoCurso(codigo, idCursoSeleccionado) Then
                MessageBox.Show("Ya existe otro curso con ese código.", "Registro duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            ModuleEstilos.EjecutarComando(
                "UPDATE Cursos SET CodigoCurso = ?, NombreCurso = ?, IdCarrera = ?, Ciclo = ?, Creditos = ?, HorasSemanales = ?, TipoCurso = ?, Estado = ? WHERE IdCurso = ?",
                New OleDbParameter("@p1", OleDbType.VarWChar) With {.Value = codigo},
                New OleDbParameter("@p2", OleDbType.VarWChar) With {.Value = txtNombreCurso.Text.Trim()},
                New OleDbParameter("@p3", OleDbType.Integer) With {.Value = Convert.ToInt32(cmbCarreraCurso.SelectedValue)},
                New OleDbParameter("@p4", OleDbType.Integer) With {.Value = Convert.ToInt32(nudCicloCurso.Value)},
                New OleDbParameter("@p5", OleDbType.Integer) With {.Value = Convert.ToInt32(nudCreditosCurso.Value)},
                New OleDbParameter("@p6", OleDbType.Integer) With {.Value = Convert.ToInt32(nudHorasSemanales.Value)},
                New OleDbParameter("@p7", OleDbType.VarWChar) With {.Value = cmbTipoCurso.Text},
                New OleDbParameter("@p8", OleDbType.VarWChar) With {.Value = cmbEstadoCurso.Text},
                New OleDbParameter("@p9", OleDbType.Integer) With {.Value = idCursoSeleccionado}
            )
            MessageBox.Show("Curso modificado correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarCursos()
            PrepararNuevoCurso()
        Catch ex As Exception
            MessageBox.Show("No se pudo modificar el curso: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnEliminarCurso_Click(sender As Object, e As EventArgs) Handles btnEliminarCurso.Click
        If idCursoSeleccionado = 0 Then
            MessageBox.Show("Seleccione un curso de la lista.", "Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If MessageBox.Show("¿Desea eliminar el curso seleccionado?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return
        Try
            ModuleEstilos.EjecutarComando("DELETE FROM Cursos WHERE IdCurso = ?", New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idCursoSeleccionado})
            MessageBox.Show("Curso eliminado correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarCursos()
            PrepararNuevoCurso()
        Catch ex As OleDbException
            MessageBox.Show("No se puede eliminar el curso porque tiene horarios o matrículas asociadas.", "Error de eliminación", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnBuscarCurso_Click(sender As Object, e As EventArgs) Handles btnBuscarCurso.Click
        CargarCursos(txtBuscarCurso.Text)
    End Sub

    Private Sub txtBuscarCurso_TextChanged(sender As Object, e As EventArgs) Handles txtBuscarCurso.TextChanged
        If String.IsNullOrWhiteSpace(txtBuscarCurso.Text) Then CargarCursos()
    End Sub

#End Region

#Region "3. Periodos"

    Private Sub CargarPeriodos(Optional filtro As String = "")
        Try
            Dim sqlBase As String = "SELECT IdPeriodo, NombrePeriodo, FechaInicio, FechaFin, FechaLimiteMatricula, Estado FROM Periodos "
            Dim tabla As DataTable
            If String.IsNullOrWhiteSpace(filtro) Then
                tabla = ModuleEstilos.ConsultarTabla(sqlBase & "ORDER BY IdPeriodo DESC")
            Else
                Dim crit As String = "%" & filtro.Trim() & "%"
                tabla = ModuleEstilos.ConsultarTabla(
                    sqlBase & "WHERE NombrePeriodo LIKE ? OR Estado LIKE ? ORDER BY IdPeriodo DESC",
                    New OleDbParameter("@p1", OleDbType.VarWChar) With {.Value = crit},
                    New OleDbParameter("@p2", OleDbType.VarWChar) With {.Value = crit}
                )
            End If

            dgvPeriodos.DataSource = tabla
            If dgvPeriodos.Columns.Contains("IdPeriodo") Then dgvPeriodos.Columns("IdPeriodo").Visible = False
            If dgvPeriodos.Columns.Contains("NombrePeriodo") Then dgvPeriodos.Columns("NombrePeriodo").HeaderText = "Periodo"
            If dgvPeriodos.Columns.Contains("FechaInicio") Then
                dgvPeriodos.Columns("FechaInicio").HeaderText = "Inicio"
                dgvPeriodos.Columns("FechaInicio").DefaultCellStyle.Format = "dd/MM/yyyy"
            End If
            If dgvPeriodos.Columns.Contains("FechaFin") Then
                dgvPeriodos.Columns("FechaFin").HeaderText = "Fin"
                dgvPeriodos.Columns("FechaFin").DefaultCellStyle.Format = "dd/MM/yyyy"
            End If
            If dgvPeriodos.Columns.Contains("FechaLimiteMatricula") Then
                dgvPeriodos.Columns("FechaLimiteMatricula").HeaderText = "Límite matrícula"
                dgvPeriodos.Columns("FechaLimiteMatricula").DefaultCellStyle.Format = "dd/MM/yyyy"
            End If
            lblTotalPeriodos.Text = "Total de periodos: " & tabla.Rows.Count.ToString()
        Catch ex As Exception
            MessageBox.Show("Error al cargar periodos: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub PrepararNuevoPeriodo()
        idPeriodoSeleccionado = 0
        txtNombrePeriodo.Clear()
        dtpFechaInicioPeriodo.Value = DateTime.Now.Date
        dtpFechaFinPeriodo.Value = DateTime.Now.Date.AddMonths(4)
        dtpFechaLimiteMatricula.Value = DateTime.Now.Date.AddDays(7)
        cmbEstadoPeriodo.SelectedIndex = 0
        dgvPeriodos.ClearSelection()
        txtNombrePeriodo.Focus()
    End Sub

    Private Function ValidarPeriodo() As Boolean
        If String.IsNullOrWhiteSpace(txtNombrePeriodo.Text) Then
            MessageBox.Show("Ingrese el nombre del periodo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNombrePeriodo.Focus()
            Return False
        End If
        If dtpFechaInicioPeriodo.Value.Date >= dtpFechaFinPeriodo.Value.Date Then
            MessageBox.Show("La fecha de inicio debe ser menor que la fecha de fin.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        If dtpFechaLimiteMatricula.Value.Date < dtpFechaInicioPeriodo.Value.Date OrElse dtpFechaLimiteMatricula.Value.Date > dtpFechaFinPeriodo.Value.Date Then
            MessageBox.Show("La fecha límite de matrícula debe estar dentro del rango del periodo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        Return True
    End Function

    Private Function ExisteNombrePeriodo(nombre As String, idExcluir As Integer) As Boolean
        Dim res As Object = ModuleEstilos.EjecutarEscalar(
            "SELECT COUNT(*) FROM Periodos WHERE NombrePeriodo = ? AND IdPeriodo <> ?",
            New OleDbParameter("@p1", OleDbType.VarWChar) With {.Value = nombre},
            New OleDbParameter("@p2", OleDbType.Integer) With {.Value = idExcluir}
        )
        Return Convert.ToInt32(res) > 0
    End Function

    Private Sub btnNuevoPeriodo_Click(sender As Object, e As EventArgs) Handles btnNuevoPeriodo.Click
        PrepararNuevoPeriodo()
    End Sub

    Private Sub btnLimpiarPeriodo_Click(sender As Object, e As EventArgs) Handles btnLimpiarPeriodo.Click
        txtBuscarPeriodo.Clear()
        PrepararNuevoPeriodo()
        CargarPeriodos()
    End Sub

    Private Sub btnGuardarPeriodo_Click(sender As Object, e As EventArgs) Handles btnGuardarPeriodo.Click
        If Not ValidarPeriodo() Then Return
        Dim nombre As String = txtNombrePeriodo.Text.Trim()
        Try
            If ExisteNombrePeriodo(nombre, 0) Then
                MessageBox.Show("Ya existe un periodo con ese nombre.", "Registro duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            ModuleEstilos.EjecutarComando(
                "INSERT INTO Periodos (NombrePeriodo, FechaInicio, FechaFin, FechaLimiteMatricula, Estado) VALUES (?, ?, ?, ?, ?)",
                New OleDbParameter("@p1", OleDbType.VarWChar) With {.Value = nombre},
                New OleDbParameter("@p2", OleDbType.Date) With {.Value = dtpFechaInicioPeriodo.Value.Date},
                New OleDbParameter("@p3", OleDbType.Date) With {.Value = dtpFechaFinPeriodo.Value.Date},
                New OleDbParameter("@p4", OleDbType.Date) With {.Value = dtpFechaLimiteMatricula.Value.Date},
                New OleDbParameter("@p5", OleDbType.VarWChar) With {.Value = cmbEstadoPeriodo.Text}
            )
            MessageBox.Show("Periodo registrado correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarPeriodos()
            PrepararNuevoPeriodo()
        Catch ex As Exception
            MessageBox.Show("No se pudo guardar el periodo: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub dgvPeriodos_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvPeriodos.CellClick
        If e.RowIndex < 0 Then Return
        Dim fila As DataGridViewRow = dgvPeriodos.Rows(e.RowIndex)
        idPeriodoSeleccionado = Convert.ToInt32(fila.Cells("IdPeriodo").Value)
        txtNombrePeriodo.Text = fila.Cells("NombrePeriodo").Value.ToString()
        dtpFechaInicioPeriodo.Value = Convert.ToDateTime(fila.Cells("FechaInicio").Value)
        dtpFechaFinPeriodo.Value = Convert.ToDateTime(fila.Cells("FechaFin").Value)
        dtpFechaLimiteMatricula.Value = Convert.ToDateTime(fila.Cells("FechaLimiteMatricula").Value)
        cmbEstadoPeriodo.Text = fila.Cells("Estado").Value.ToString()
    End Sub

    Private Sub btnModificarPeriodo_Click(sender As Object, e As EventArgs) Handles btnModificarPeriodo.Click
        If idPeriodoSeleccionado = 0 Then
            MessageBox.Show("Seleccione un periodo de la lista.", "Modificar", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If Not ValidarPeriodo() Then Return
        Dim nombre As String = txtNombrePeriodo.Text.Trim()
        Try
            If ExisteNombrePeriodo(nombre, idPeriodoSeleccionado) Then
                MessageBox.Show("Ya existe otro periodo con ese nombre.", "Registro duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            ModuleEstilos.EjecutarComando(
                "UPDATE Periodos SET NombrePeriodo = ?, FechaInicio = ?, FechaFin = ?, FechaLimiteMatricula = ?, Estado = ? WHERE IdPeriodo = ?",
                New OleDbParameter("@p1", OleDbType.VarWChar) With {.Value = nombre},
                New OleDbParameter("@p2", OleDbType.Date) With {.Value = dtpFechaInicioPeriodo.Value.Date},
                New OleDbParameter("@p3", OleDbType.Date) With {.Value = dtpFechaFinPeriodo.Value.Date},
                New OleDbParameter("@p4", OleDbType.Date) With {.Value = dtpFechaLimiteMatricula.Value.Date},
                New OleDbParameter("@p5", OleDbType.VarWChar) With {.Value = cmbEstadoPeriodo.Text},
                New OleDbParameter("@p6", OleDbType.Integer) With {.Value = idPeriodoSeleccionado}
            )
            MessageBox.Show("Periodo modificado correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarPeriodos()
            PrepararNuevoPeriodo()
        Catch ex As Exception
            MessageBox.Show("No se pudo modificar el periodo: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnEliminarPeriodo_Click(sender As Object, e As EventArgs) Handles btnEliminarPeriodo.Click
        If idPeriodoSeleccionado = 0 Then
            MessageBox.Show("Seleccione un periodo de la lista.", "Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If MessageBox.Show("¿Desea eliminar el periodo seleccionado?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return
        Try
            ModuleEstilos.EjecutarComando("DELETE FROM Periodos WHERE IdPeriodo = ?", New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idPeriodoSeleccionado})
            MessageBox.Show("Periodo eliminado correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarPeriodos()
            PrepararNuevoPeriodo()
        Catch ex As OleDbException
            MessageBox.Show("No se puede eliminar el periodo porque tiene matrículas u horarios asociados.", "Error de eliminación", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnBuscarPeriodo_Click(sender As Object, e As EventArgs) Handles btnBuscarPeriodo.Click
        CargarPeriodos(txtBuscarPeriodo.Text)
    End Sub

    Private Sub txtBuscarPeriodo_TextChanged(sender As Object, e As EventArgs) Handles txtBuscarPeriodo.TextChanged
        If String.IsNullOrWhiteSpace(txtBuscarPeriodo.Text) Then CargarPeriodos()
    End Sub

#End Region

#Region "4. Aulas"

    Private Sub CargarAulas(Optional filtro As String = "")
        Try
            Dim sqlBase As String = "SELECT IdAula, CodigoAula, Descripcion, Capacidad, TipoAula, Estado FROM Aulas "
            Dim tabla As DataTable
            If String.IsNullOrWhiteSpace(filtro) Then
                tabla = ModuleEstilos.ConsultarTabla(sqlBase & "ORDER BY IdAula DESC")
            Else
                Dim crit As String = "%" & filtro.Trim() & "%"
                tabla = ModuleEstilos.ConsultarTabla(
                    sqlBase & "WHERE CodigoAula LIKE ? OR Descripcion LIKE ? OR TipoAula LIKE ? ORDER BY IdAula DESC",
                    New OleDbParameter("@p1", OleDbType.VarWChar) With {.Value = crit},
                    New OleDbParameter("@p2", OleDbType.VarWChar) With {.Value = crit},
                    New OleDbParameter("@p3", OleDbType.VarWChar) With {.Value = crit}
                )
            End If

            dgvAulas.DataSource = tabla
            If dgvAulas.Columns.Contains("IdAula") Then dgvAulas.Columns("IdAula").Visible = False
            If dgvAulas.Columns.Contains("CodigoAula") Then dgvAulas.Columns("CodigoAula").HeaderText = "Código"
            If dgvAulas.Columns.Contains("Descripcion") Then dgvAulas.Columns("Descripcion").HeaderText = "Descripción"
            If dgvAulas.Columns.Contains("TipoAula") Then dgvAulas.Columns("TipoAula").HeaderText = "Tipo"
            lblTotalAulas.Text = "Total de aulas: " & tabla.Rows.Count.ToString()
        Catch ex As Exception
            MessageBox.Show("Error al cargar aulas: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub PrepararNuevaAula()
        idAulaSeleccionada = 0
        txtCodigoAula.Clear()
        txtDescripcionAula.Clear()
        nudCapacidadAula.Value = 35
        cmbTipoAula.SelectedIndex = 0
        cmbEstadoAula.SelectedIndex = 0
        dgvAulas.ClearSelection()
        txtCodigoAula.Focus()
    End Sub

    Private Function ValidarAula() As Boolean
        If String.IsNullOrWhiteSpace(txtCodigoAula.Text) OrElse String.IsNullOrWhiteSpace(txtDescripcionAula.Text) Then
            MessageBox.Show("Ingrese el código y descripción del aula.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        If nudCapacidadAula.Value <= 0 Then
            MessageBox.Show("La capacidad debe ser mayor que cero.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        Return True
    End Function

    Private Function ExisteCodigoAula(codigo As String, idExcluir As Integer) As Boolean
        Dim res As Object = ModuleEstilos.EjecutarEscalar(
            "SELECT COUNT(*) FROM Aulas WHERE CodigoAula = ? AND IdAula <> ?",
            New OleDbParameter("@p1", OleDbType.VarWChar) With {.Value = codigo},
            New OleDbParameter("@p2", OleDbType.Integer) With {.Value = idExcluir}
        )
        Return Convert.ToInt32(res) > 0
    End Function

    Private Sub btnNuevaAula_Click(sender As Object, e As EventArgs) Handles btnNuevaAula.Click
        PrepararNuevaAula()
    End Sub

    Private Sub btnLimpiarAula_Click(sender As Object, e As EventArgs) Handles btnLimpiarAula.Click
        txtBuscarAula.Clear()
        PrepararNuevaAula()
        CargarAulas()
    End Sub

    Private Sub btnGuardarAula_Click(sender As Object, e As EventArgs) Handles btnGuardarAula.Click
        If Not ValidarAula() Then Return
        Dim codigo As String = txtCodigoAula.Text.Trim()
        Try
            If ExisteCodigoAula(codigo, 0) Then
                MessageBox.Show("Ya existe un aula con ese código.", "Registro duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            ModuleEstilos.EjecutarComando(
                "INSERT INTO Aulas (CodigoAula, Descripcion, Capacidad, TipoAula, Estado) VALUES (?, ?, ?, ?, ?)",
                New OleDbParameter("@p1", OleDbType.VarWChar) With {.Value = codigo},
                New OleDbParameter("@p2", OleDbType.VarWChar) With {.Value = txtDescripcionAula.Text.Trim()},
                New OleDbParameter("@p3", OleDbType.Integer) With {.Value = Convert.ToInt32(nudCapacidadAula.Value)},
                New OleDbParameter("@p4", OleDbType.VarWChar) With {.Value = cmbTipoAula.Text},
                New OleDbParameter("@p5", OleDbType.VarWChar) With {.Value = cmbEstadoAula.Text}
            )
            MessageBox.Show("Aula registrada correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarAulas()
            PrepararNuevaAula()
        Catch ex As Exception
            MessageBox.Show("No se pudo guardar el aula: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub dgvAulas_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvAulas.CellClick
        If e.RowIndex < 0 Then Return
        Dim fila As DataGridViewRow = dgvAulas.Rows(e.RowIndex)
        idAulaSeleccionada = Convert.ToInt32(fila.Cells("IdAula").Value)
        txtCodigoAula.Text = fila.Cells("CodigoAula").Value.ToString()
        txtDescripcionAula.Text = fila.Cells("Descripcion").Value.ToString()
        nudCapacidadAula.Value = Convert.ToDecimal(fila.Cells("Capacidad").Value)
        cmbTipoAula.Text = fila.Cells("TipoAula").Value.ToString()
        cmbEstadoAula.Text = fila.Cells("Estado").Value.ToString()
    End Sub

    Private Sub btnModificarAula_Click(sender As Object, e As EventArgs) Handles btnModificarAula.Click
        If idAulaSeleccionada = 0 Then
            MessageBox.Show("Seleccione un aula de la lista.", "Modificar", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If Not ValidarAula() Then Return
        Dim codigo As String = txtCodigoAula.Text.Trim()
        Try
            If ExisteCodigoAula(codigo, idAulaSeleccionada) Then
                MessageBox.Show("Ya existe otra aula con ese código.", "Registro duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            ModuleEstilos.EjecutarComando(
                "UPDATE Aulas SET CodigoAula = ?, Descripcion = ?, Capacidad = ?, TipoAula = ?, Estado = ? WHERE IdAula = ?",
                New OleDbParameter("@p1", OleDbType.VarWChar) With {.Value = codigo},
                New OleDbParameter("@p2", OleDbType.VarWChar) With {.Value = txtDescripcionAula.Text.Trim()},
                New OleDbParameter("@p3", OleDbType.Integer) With {.Value = Convert.ToInt32(nudCapacidadAula.Value)},
                New OleDbParameter("@p4", OleDbType.VarWChar) With {.Value = cmbTipoAula.Text},
                New OleDbParameter("@p5", OleDbType.VarWChar) With {.Value = cmbEstadoAula.Text},
                New OleDbParameter("@p6", OleDbType.Integer) With {.Value = idAulaSeleccionada}
            )
            MessageBox.Show("Aula modificada correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarAulas()
            PrepararNuevaAula()
        Catch ex As Exception
            MessageBox.Show("No se pudo modificar el aula: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnEliminarAula_Click(sender As Object, e As EventArgs) Handles btnEliminarAula.Click
        If idAulaSeleccionada = 0 Then
            MessageBox.Show("Seleccione un aula de la lista.", "Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If MessageBox.Show("¿Desea eliminar el aula seleccionada?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return
        Try
            ModuleEstilos.EjecutarComando("DELETE FROM Aulas WHERE IdAula = ?", New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idAulaSeleccionada})
            MessageBox.Show("Aula eliminada correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarAulas()
            PrepararNuevaAula()
        Catch ex As OleDbException
            MessageBox.Show("No se puede eliminar el aula porque tiene horarios asignados.", "Error de eliminación", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnBuscarAula_Click(sender As Object, e As EventArgs) Handles btnBuscarAula.Click
        CargarAulas(txtBuscarAula.Text)
    End Sub

    Private Sub txtBuscarAula_TextChanged(sender As Object, e As EventArgs) Handles txtBuscarAula.TextChanged
        If String.IsNullOrWhiteSpace(txtBuscarAula.Text) Then CargarAulas()
    End Sub

#End Region

    Private Sub btnCerrarAcademico_Click(sender As Object, e As EventArgs) Handles btnCerrarAcademico.Click
        Me.Close()
    End Sub

End Class

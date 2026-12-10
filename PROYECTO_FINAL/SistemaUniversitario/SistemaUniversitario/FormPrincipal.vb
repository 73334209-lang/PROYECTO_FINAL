Imports System.Data.OleDb
Imports System.Globalization

Public Class FormPrincipal

    Private cerrandoSesion As Boolean = False

    Private Sub FormPrincipal_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            CargarDatosUsuario()
            CargarFechaActual()
            CargarIndicadores()
            ConfigurarPermisos()
        Catch ex As Exception
            MessageBox.Show(
                "Error al cargar el formulario principal:" & Environment.NewLine & ex.Message,
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            )
        End Try
    End Sub

    Private Sub FormPrincipal_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        If Not cerrandoSesion Then
            Application.Exit()
        End If
    End Sub

    Private Sub ConfigurarPermisos()
        Select Case ModuleSesion.RolUsuarioActual
            Case "Administrador"
                PersonasToolStripMenuItem.Enabled = True
                AcadémicoToolStripMenuItem.Enabled = True
                ProcesosToolStripMenuItem.Enabled = True
                EvaluacionToolStripMenuItem.Enabled = True
                ConsultasToolStripMenuItem.Enabled = True
                ReportesToolStripMenuItem.Enabled = True

                btnMantenimientoper.Enabled = True
                btnMantenimientoAca.Enabled = True
                btnHorarios.Enabled = True
                btnMatricula.Enabled = True
                btnPagos.Enabled = True
                btnAsistencia.Enabled = True
                btnCalificaciones.Enabled = True

            Case "Secretaría"
                PersonasToolStripMenuItem.Enabled = True
                AcadémicoToolStripMenuItem.Enabled = True
                ProcesosToolStripMenuItem.Enabled = True
                EvaluacionToolStripMenuItem.Enabled = False
                ConsultasToolStripMenuItem.Enabled = True
                ReportesToolStripMenuItem.Enabled = True

                btnMantenimientoper.Enabled = True
                btnMantenimientoAca.Enabled = True
                btnHorarios.Enabled = True
                btnMatricula.Enabled = True
                btnPagos.Enabled = True
                btnAsistencia.Enabled = False
                btnCalificaciones.Enabled = False

            Case "Docente"
                PersonasToolStripMenuItem.Enabled = False
                AcadémicoToolStripMenuItem.Enabled = False
                ProcesosToolStripMenuItem.Enabled = True
                GestiónDeHorariosToolStripMenuItem.Enabled = True
                RegistroDeMatrículaToolStripMenuItem.Enabled = False
                RegistroDePagosToolStripMenuItem.Enabled = False
                ConstanciaDeMatrículaToolStripMenuItem.Enabled = False
                EvaluacionToolStripMenuItem.Enabled = True
                ConsultasToolStripMenuItem.Enabled = True
                ReportesToolStripMenuItem.Enabled = True

                btnMantenimientoper.Enabled = False
                btnMantenimientoAca.Enabled = False
                btnHorarios.Enabled = True
                btnMatricula.Enabled = False
                btnPagos.Enabled = False
                btnAsistencia.Enabled = True
                btnCalificaciones.Enabled = True

            Case "Estudiante"
                PersonasToolStripMenuItem.Enabled = False
                AcadémicoToolStripMenuItem.Enabled = False
                ProcesosToolStripMenuItem.Enabled = False
                EvaluacionToolStripMenuItem.Enabled = False
                ConsultasToolStripMenuItem.Enabled = True
                ReportesToolStripMenuItem.Enabled = False

                ' Consultas permitidas para Estudiante
                ConsultasGeneralesToolStripMenuItem.Enabled = False
                DocentesConsultasToolStripMenuItem.Enabled = False
                AsistenciaToolStripMenuItem.Enabled = True
                EstudiantesToolStripMenuItem.Enabled = True
                MatrículasToolStripMenuItem.Enabled = True
                PagosToolStripMenuItem.Enabled = True
                HorariosConsultasToolStripMenuItem.Enabled = True
                CalificacionesToolStripMenuItem.Enabled = True

                btnMantenimientoper.Enabled = False
                btnMantenimientoAca.Enabled = False
                btnHorarios.Enabled = False
                btnMatricula.Enabled = False
                btnPagos.Enabled = False
                btnAsistencia.Enabled = False
                btnCalificaciones.Enabled = False

            Case Else
                PersonasToolStripMenuItem.Enabled = False
                AcadémicoToolStripMenuItem.Enabled = False
                ProcesosToolStripMenuItem.Enabled = False
                EvaluacionToolStripMenuItem.Enabled = False
                ConsultasToolStripMenuItem.Enabled = False
                ReportesToolStripMenuItem.Enabled = False

                btnMantenimientoper.Enabled = False
                btnMantenimientoAca.Enabled = False
                btnHorarios.Enabled = False
                btnMatricula.Enabled = False
                btnPagos.Enabled = False
                btnAsistencia.Enabled = False
                btnCalificaciones.Enabled = False
        End Select
    End Sub

    Private Sub CargarDatosUsuario()
        Dim rolMostrar As String = If(String.IsNullOrWhiteSpace(ModuleSesion.RolUsuarioActual), "Usuario", ModuleSesion.RolUsuarioActual)
        Dim nombreMostrar As String = If(String.IsNullOrWhiteSpace(ModuleSesion.NombreUsuarioActual), "invitado", ModuleSesion.NombreUsuarioActual)

        lblUsuarioActual.Text = "Bienvenido, " & rolMostrar & " (" & nombreMostrar & ")"

        Dim cultura As New CultureInfo("es-PE")
        Dim fechaTexto As String = DateTime.Now.ToString("ddd. dd 'de' MMM. 'de' yyyy  |  hh:mm tt", cultura)
        lblEstadoConexion.Text = "● Conectado  |  Usuario: " & nombreMostrar & "  |  Rol: " & rolMostrar & "  |  " & fechaTexto
    End Sub

    Private Sub CargarFechaActual()
        Dim cultura As New CultureInfo("es-PE")
        LblFechaActual.Text = DateTime.Now.ToString("ddd. dd 'de' MMMM 'de' yyyy", cultura)
    End Sub

    Private Sub CargarIndicadores()
        Try
            lblValorEstudiantes.Text = ObtenerCantidad("SELECT COUNT(*) FROM Estudiantes WHERE Estado = 'Activo'").ToString("N0")
            lblValorMatriculas.Text = ObtenerCantidad("SELECT COUNT(*) FROM Matriculas WHERE Estado = 'Confirmada'").ToString("N0")
            lblValorPagos.Text = ObtenerPagosPendientes().ToString("N0")
            lblValorCursos.Text = ObtenerCantidad("SELECT COUNT(*) FROM Cursos WHERE Estado = 'Activo'").ToString("N0")
            lblValorAsistencia.Text = ObtenerPromedioAsistencia().ToString("0") & "%"
            lblValorPromedio.Text = ObtenerPromedioAcademico().ToString("0.0")
        Catch ex As Exception
            MessageBox.Show(
                "No se pudieron cargar los indicadores." & Environment.NewLine & ex.Message,
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            )
        End Try
    End Sub

    Private Function ObtenerCantidad(consulta As String) As Integer
        Using conexion As New OleDbConnection(ModuleConexion.CadenaConexion)
            Using comando As New OleDbCommand(consulta, conexion)
                conexion.Open()
                Return Convert.ToInt32(comando.ExecuteScalar())
            End Using
        End Using
    End Function

    Private Function ObtenerPagosPendientes() As Integer
        Dim pendientes As Integer = 0
        Dim consulta As String =
            "SELECT M.IdMatricula, M.TotalPagar, " &
            "(SELECT SUM(P.Monto) FROM Pagos AS P WHERE P.IdMatricula = M.IdMatricula) AS Pagado " &
            "FROM Matriculas AS M WHERE M.Estado <> 'Anulada'"

        Dim tabla As DataTable = ModuleEstilos.ConsultarTabla(consulta)
        For Each fila As DataRow In tabla.Rows
            Dim totalPagar As Decimal = If(IsDBNull(fila("TotalPagar")), 0D, Convert.ToDecimal(fila("TotalPagar")))
            Dim pagado As Decimal = If(IsDBNull(fila("Pagado")), 0D, Convert.ToDecimal(fila("Pagado")))
            If totalPagar > pagado Then
                pendientes += 1
            End If
        Next
        Return pendientes
    End Function

    Private Function ObtenerPromedioAcademico() As Double
        Using conexion As New OleDbConnection(ModuleConexion.CadenaConexion)
            Dim consulta As String = "SELECT AVG(Nota) FROM Notas"
            Using comando As New OleDbCommand(consulta, conexion)
                conexion.Open()
                Dim resultado As Object = comando.ExecuteScalar()
                If resultado Is DBNull.Value OrElse resultado Is Nothing Then Return 0
                Return Convert.ToDouble(resultado)
            End Using
        End Using
    End Function

    Private Function ObtenerPromedioAsistencia() As Double
        Using conexion As New OleDbConnection(ModuleConexion.CadenaConexion)
            Dim consulta As String = "SELECT EstadoAsistencia FROM Asistencias"
            Using comando As New OleDbCommand(consulta, conexion)
                conexion.Open()
                Using lector As OleDbDataReader = comando.ExecuteReader()
                    Dim total As Integer = 0
                    Dim presentes As Integer = 0
                    While lector.Read()
                        total += 1
                        If lector("EstadoAsistencia").ToString() = "Presente" Then
                            presentes += 1
                        End If
                    End While
                    If total = 0 Then Return 0
                    Return (presentes * 100.0) / total
                End Using
            End Using
        End Using
    End Function

    Private Sub AbrirFormularioPersonas(tabIndex As Integer)
        Try
            Using formulario As New FormMantenimientoPersonas()
                formulario.TabInicial = tabIndex
                formulario.ShowDialog()
            End Using
            CargarIndicadores()
        Catch ex As Exception
            MessageBox.Show("No se pudo abrir el mantenimiento de personas." & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub AbrirFormularioAcademico(tabIndex As Integer)
        Try
            Using formulario As New FrmMantenimientoAcademico()
                formulario.TabInicial = tabIndex
                formulario.ShowDialog()
            End Using
            CargarIndicadores()
        Catch ex As Exception
            MessageBox.Show("No se pudo abrir el mantenimiento académico." & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub AbrirConsulta(tipo As String)
        Try
            Using formulario As New FrmConsultas()
                formulario.TipoConsultaInicial = tipo
                formulario.ShowDialog()
            End Using
        Catch ex As Exception
            MessageBox.Show("No se pudo abrir el módulo de consultas." & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub AbrirReporte(tipo As String)
        Try
            Using formulario As New FrmReportes()
                formulario.TipoReporte = tipo
                formulario.ShowDialog()
            End Using
        Catch ex As Exception
            MessageBox.Show("No se pudo abrir el módulo de reportes." & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub InicioToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles InicioToolStripMenuItem.Click
        pnlContenido.Visible = True
        CargarIndicadores()
        CargarFechaActual()
    End Sub

    ' --- MENÚ PERSONAS ---
    Private Sub UsuariosToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles UsuariosToolStripMenuItem.Click
        AbrirFormularioPersonas(0)
    End Sub

    Private Sub EstudiantesPersonasToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles EstudiantesPersonasToolStripMenuItem.Click
        AbrirFormularioPersonas(1)
    End Sub

    Private Sub DocentesPersonasToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DocentesPersonasToolStripMenuItem.Click
        AbrirFormularioPersonas(2)
    End Sub

    Private Sub MantenimientoDePersonasToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles MantenimientoDePersonasToolStripMenuItem.Click
        AbrirFormularioPersonas(0)
    End Sub

    Private Sub CerrarMenúToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CerrarMenúToolStripMenuItem.Click
        If MessageBox.Show("¿Desea salir completamente del sistema?", "Salir del sistema", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub

    ' --- MENÚ ACADÉMICO ---
    Private Sub MantenimientoAcadémicoToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles MantenimientoAcadémicoToolStripMenuItem.Click
        AbrirFormularioAcademico(0)
    End Sub

    Private Sub CarrerasToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CarrerasToolStripMenuItem.Click
        AbrirFormularioAcademico(0)
    End Sub

    Private Sub CursosToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CursosToolStripMenuItem.Click
        AbrirFormularioAcademico(1)
    End Sub

    Private Sub PeriodosAcadémicosToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PeriodosAcadémicosToolStripMenuItem.Click
        AbrirFormularioAcademico(2)
    End Sub

    Private Sub AulasToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AulasToolStripMenuItem.Click
        AbrirFormularioAcademico(3)
    End Sub

    ' --- MENÚ PROCESOS ---
    Private Sub GestiónDeHorariosToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles GestiónDeHorariosToolStripMenuItem.Click
        btnHorarios_Click(sender, e)
    End Sub

    Private Sub RegistroDeMatrículaToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RegistroDeMatrículaToolStripMenuItem.Click
        btnMatricula_Click(sender, e)
    End Sub

    Private Sub RegistroDePagosToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RegistroDePagosToolStripMenuItem.Click
        btnPagos_Click(sender, e)
    End Sub

    Private Sub ConstanciaDeMatrículaToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ConstanciaDeMatrículaToolStripMenuItem.Click
        Try
            Using formulario As New FrmConstanciaMatricula()
                formulario.ShowDialog()
            End Using
        Catch ex As Exception
            MessageBox.Show("No se pudo abrir la constancia de matrícula." & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' --- MENÚ EVALUACIÓN ---
    Private Sub RegistroDeAsistenciaToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RegistroDeAsistenciaToolStripMenuItem.Click
        btnAsistencia_Click(sender, e)
    End Sub

    Private Sub RegistroDeCalificacionesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RegistroDeCalificacionesToolStripMenuItem.Click
        btnCalificaciones_Click(sender, e)
    End Sub

    Private Sub PromediosFinalesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PromediosFinalesToolStripMenuItem.Click
        btnCalificaciones_Click(sender, e)
    End Sub

    ' --- MENÚ CONSULTAS ---
    Private Sub ConsultasGeneralesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ConsultasGeneralesToolStripMenuItem.Click
        AbrirConsulta("Estudiantes")
    End Sub

    Private Sub EstudiantesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles EstudiantesToolStripMenuItem.Click
        AbrirConsulta("Estudiantes")
    End Sub

    Private Sub DocentesConsultasToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DocentesConsultasToolStripMenuItem.Click
        AbrirConsulta("Docentes")
    End Sub

    Private Sub MatrículasToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles MatrículasToolStripMenuItem.Click
        AbrirConsulta("Matrículas")
    End Sub

    Private Sub PagosToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PagosToolStripMenuItem.Click
        AbrirConsulta("Pagos")
    End Sub

    Private Sub HorariosConsultasToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles HorariosConsultasToolStripMenuItem.Click
        AbrirConsulta("Horarios")
    End Sub

    Private Sub AsistenciaToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AsistenciaToolStripMenuItem.Click
        AbrirConsulta("Asistencia")
    End Sub

    Private Sub CalificacionesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CalificacionesToolStripMenuItem.Click
        AbrirConsulta("Calificaciones")
    End Sub

    ' --- MENÚ REPORTES ---
    Private Sub EstudiantesToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles EstudiantesToolStripMenuItem1.Click
        AbrirReporte("Estudiantes activos")
    End Sub

    Private Sub DocentesReportesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DocentesReportesToolStripMenuItem.Click
        AbrirReporte("Docentes activos")
    End Sub

    Private Sub CarrerasReportesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CarrerasReportesToolStripMenuItem.Click
        AbrirReporte("Carreras")
    End Sub

    Private Sub CursosReportesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CursosReportesToolStripMenuItem.Click
        AbrirReporte("Cursos por carrera")
    End Sub

    Private Sub MatrículasToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles MatrículasToolStripMenuItem1.Click
        AbrirReporte("Matrículas por periodo")
    End Sub

    Private Sub PagosToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles PagosToolStripMenuItem1.Click
        AbrirReporte("Pagos")
    End Sub

    Private Sub AsistenciaToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles AsistenciaToolStripMenuItem1.Click
        AbrirReporte("Asistencia")
    End Sub

    Private Sub CalificacionesToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles CalificacionesToolStripMenuItem1.Click
        AbrirReporte("Calificaciones")
    End Sub

    Private Sub HorariosToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles HorariosToolStripMenuItem.Click
        AbrirReporte("Horarios")
    End Sub

    ' --- MENÚ AYUDA ---
    Private Sub VerificarConexiónToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles VerificarConexiónToolStripMenuItem.Click
        Dim ok As Boolean = ModuleConexion.ProbarConexion()
        Dim mensaje As String = ModuleConexion.ObtenerMensajeDiagnosticoConexion()
        MessageBox.Show(
            mensaje,
            "Diagnóstico de conexión Access",
            MessageBoxButtons.OK,
            If(ok, MessageBoxIcon.Information, MessageBoxIcon.Error)
        )
    End Sub

    Private Sub AcercaDelSistemaToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AcercaDelSistemaToolStripMenuItem.Click
        MessageBox.Show(
            "SISTEMA DE GESTIÓN ACADÉMICA v1.0.0" & Environment.NewLine & Environment.NewLine &
            "Desarrollado en Visual Basic .NET Windows Forms con controles Guna UI 2 y base de datos Microsoft Access (.accdb)." & Environment.NewLine &
            "Módulos: Seguridad, Personas, Estructura Académica, Horarios, Matrícula, Pagos, Constancias, Asistencia, Calificaciones, Consultas y Reportes.",
            "Acerca del sistema",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        )
    End Sub

    Private Sub ManualDeUsuarioToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ManualDeUsuarioToolStripMenuItem.Click
        MessageBox.Show(
            "GUÍA RÁPIDA DE USO:" & Environment.NewLine & Environment.NewLine &
            "1. Personas: Administre usuarios, estudiantes y docentes." & Environment.NewLine &
            "2. Académico: Configure carreras, cursos, periodos y aulas." & Environment.NewLine &
            "3. Procesos: Programe horarios sin cruces, registre matrículas, pagos y emita constancias." & Environment.NewLine &
            "4. Evaluación: Controle la asistencia y registre calificaciones." & Environment.NewLine &
            "5. Consultas y Reportes: Filtre información e imprima o exporte a PDF." & Environment.NewLine & Environment.NewLine &
            "Consulte MANUAL_USUARIO.md en la carpeta del proyecto para instrucciones detalladas.",
            "Manual de usuario",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        )
    End Sub

    ' --- CERRAR SESIÓN ---
    Private Sub CerrarSesiónToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CerrarSesiónToolStripMenuItem.Click
        Dim respuesta As DialogResult = MessageBox.Show(
            "¿Desea cerrar la sesión?",
            "Cerrar sesión",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        )

        If respuesta = DialogResult.Yes Then
            ModuleSesion.LimpiarSesion()
            cerrandoSesion = True
            Dim login As New FormLogin()
            login.Show()
            Me.Close()
        End If
    End Sub

    ' --- ACCESOS RÁPIDOS ---
    Private Sub btnMantenimientoper_Click(sender As Object, e As EventArgs) Handles btnMantenimientoper.Click
        AbrirFormularioPersonas(0)
    End Sub

    Private Sub btnMantenimientoAca_Click(sender As Object, e As EventArgs) Handles btnMantenimientoAca.Click
        AbrirFormularioAcademico(0)
    End Sub

    Private Sub btnHorarios_Click(sender As Object, e As EventArgs) Handles btnHorarios.Click
        Try
            Using formulario As New FrmHorarios()
                formulario.ShowDialog()
            End Using
            CargarIndicadores()
        Catch ex As Exception
            MessageBox.Show("No se pudo abrir el formulario de horarios." & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnMatricula_Click(sender As Object, e As EventArgs) Handles btnMatricula.Click
        Try
            Using formulario As New FrmMatricula()
                formulario.ShowDialog()
            End Using
            CargarIndicadores()
        Catch ex As Exception
            MessageBox.Show("No se pudo abrir el formulario de matrícula." & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnPagos_Click(sender As Object, e As EventArgs) Handles btnPagos.Click
        Try
            Using formulario As New FrmPagos()
                formulario.ShowDialog()
            End Using
            CargarIndicadores()
        Catch ex As Exception
            MessageBox.Show("No se pudo abrir el formulario de pagos." & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnAsistencia_Click(sender As Object, e As EventArgs) Handles btnAsistencia.Click
        Try
            Using formulario As New FrmAsistencia()
                formulario.ShowDialog()
            End Using
            CargarIndicadores()
        Catch ex As Exception
            MessageBox.Show("No se pudo abrir el formulario de asistencia." & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnCalificaciones_Click(sender As Object, e As EventArgs) Handles btnCalificaciones.Click
        Try
            Using formulario As New FrmNotas()
                formulario.ShowDialog()
            End Using
            CargarIndicadores()
        Catch ex As Exception
            MessageBox.Show("No se pudo abrir el formulario de calificaciones." & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class

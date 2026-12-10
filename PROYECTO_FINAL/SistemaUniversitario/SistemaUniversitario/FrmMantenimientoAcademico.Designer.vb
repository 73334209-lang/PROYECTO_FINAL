<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmMantenimientoAcademico
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.TabControl1 = New System.Windows.Forms.TabControl()
        Me.TabPage1 = New System.Windows.Forms.TabPage()
        Me.TabPage2 = New System.Windows.Forms.TabPage()
        Me.TabPage3 = New System.Windows.Forms.TabPage()
        Me.TabPage4 = New System.Windows.Forms.TabPage()
        Me.btnCerrarAcademico = New Guna.UI2.WinForms.Guna2Button()

        ' Controles TabPage1 - Carreras
        Me.txtCodigoCarrera = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtNombreCarrera = New Guna.UI2.WinForms.Guna2TextBox()
        Me.nudDuracionCarrera = New System.Windows.Forms.NumericUpDown()
        Me.cmbModalidad = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.cmbTurno = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.cmbEstadoCarrera = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.btnNuevaCarrera = New Guna.UI2.WinForms.Guna2Button()
        Me.btnGuardarCarrera = New Guna.UI2.WinForms.Guna2Button()
        Me.btnModificarCarrera = New Guna.UI2.WinForms.Guna2Button()
        Me.btnEliminarCarrera = New Guna.UI2.WinForms.Guna2Button()
        Me.btnLimpiarCarrera = New Guna.UI2.WinForms.Guna2Button()
        Me.txtBuscarCarrera = New Guna.UI2.WinForms.Guna2TextBox()
        Me.btnBuscarCarrera = New Guna.UI2.WinForms.Guna2Button()
        Me.lblTotalCarreras = New System.Windows.Forms.Label()
        Me.dgvCarreras = New Guna.UI2.WinForms.Guna2DataGridView()

        ' Controles TabPage2 - Cursos
        Me.txtCodigoCurso = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtNombreCurso = New Guna.UI2.WinForms.Guna2TextBox()
        Me.cmbCarreraCurso = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.nudCicloCurso = New System.Windows.Forms.NumericUpDown()
        Me.nudCreditosCurso = New System.Windows.Forms.NumericUpDown()
        Me.nudHorasSemanales = New System.Windows.Forms.NumericUpDown()
        Me.cmbTipoCurso = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.cmbEstadoCurso = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.btnNuevoCurso = New Guna.UI2.WinForms.Guna2Button()
        Me.btnGuardarCurso = New Guna.UI2.WinForms.Guna2Button()
        Me.btnModificarCurso = New Guna.UI2.WinForms.Guna2Button()
        Me.btnEliminarCurso = New Guna.UI2.WinForms.Guna2Button()
        Me.btnLimpiarCurso = New Guna.UI2.WinForms.Guna2Button()
        Me.txtBuscarCurso = New Guna.UI2.WinForms.Guna2TextBox()
        Me.btnBuscarCurso = New Guna.UI2.WinForms.Guna2Button()
        Me.lblTotalCursos = New System.Windows.Forms.Label()
        Me.dgvCursos = New Guna.UI2.WinForms.Guna2DataGridView()

        ' Controles TabPage3 - Periodos
        Me.txtNombrePeriodo = New Guna.UI2.WinForms.Guna2TextBox()
        Me.dtpFechaInicioPeriodo = New System.Windows.Forms.DateTimePicker()
        Me.dtpFechaFinPeriodo = New System.Windows.Forms.DateTimePicker()
        Me.dtpFechaLimiteMatricula = New System.Windows.Forms.DateTimePicker()
        Me.cmbEstadoPeriodo = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.btnNuevoPeriodo = New Guna.UI2.WinForms.Guna2Button()
        Me.btnGuardarPeriodo = New Guna.UI2.WinForms.Guna2Button()
        Me.btnModificarPeriodo = New Guna.UI2.WinForms.Guna2Button()
        Me.btnEliminarPeriodo = New Guna.UI2.WinForms.Guna2Button()
        Me.btnLimpiarPeriodo = New Guna.UI2.WinForms.Guna2Button()
        Me.txtBuscarPeriodo = New Guna.UI2.WinForms.Guna2TextBox()
        Me.btnBuscarPeriodo = New Guna.UI2.WinForms.Guna2Button()
        Me.lblTotalPeriodos = New System.Windows.Forms.Label()
        Me.dgvPeriodos = New Guna.UI2.WinForms.Guna2DataGridView()

        ' Controles TabPage4 - Aulas
        Me.txtCodigoAula = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtDescripcionAula = New Guna.UI2.WinForms.Guna2TextBox()
        Me.nudCapacidadAula = New System.Windows.Forms.NumericUpDown()
        Me.cmbTipoAula = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.cmbEstadoAula = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.btnNuevaAula = New Guna.UI2.WinForms.Guna2Button()
        Me.btnGuardarAula = New Guna.UI2.WinForms.Guna2Button()
        Me.btnModificarAula = New Guna.UI2.WinForms.Guna2Button()
        Me.btnEliminarAula = New Guna.UI2.WinForms.Guna2Button()
        Me.btnLimpiarAula = New Guna.UI2.WinForms.Guna2Button()
        Me.txtBuscarAula = New Guna.UI2.WinForms.Guna2TextBox()
        Me.btnBuscarAula = New Guna.UI2.WinForms.Guna2Button()
        Me.lblTotalAulas = New System.Windows.Forms.Label()
        Me.dgvAulas = New Guna.UI2.WinForms.Guna2DataGridView()

        Me.TabControl1.SuspendLayout()
        Me.TabPage1.SuspendLayout()
        Me.TabPage2.SuspendLayout()
        Me.TabPage3.SuspendLayout()
        Me.TabPage4.SuspendLayout()
        CType(Me.nudDuracionCarrera, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvCarreras, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nudCicloCurso, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nudCreditosCurso, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nudHorasSemanales, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvCursos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvPeriodos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nudCapacidadAula, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvAulas, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()

        ' Form
        Me.ClientSize = New System.Drawing.Size(960, 720)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.BackColor = System.Drawing.Color.White
        Me.Font = New System.Drawing.Font("Segoe UI", 9.5F)
        Me.Name = "FrmMantenimientoAcademico"
        Me.Text = "Mantenimiento Académico - Sistema Académico"

        ' Encabezado e Inferior desde ModuleEstilos
        Dim pnlEncabezado As Panel = ModuleEstilos.CrearPanelEncabezado("MANTENIMIENTO ACADÉMICO", "Gestiona la información curricular: carreras, cursos, periodos y aulas", 960)
        Dim pnlInferior As Panel = ModuleEstilos.CrearPanelInferior(Me.btnCerrarAcademico, 960)

        ' TabControl1
        Me.TabControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabControl1.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0F, System.Drawing.FontStyle.Bold)
        Me.TabControl1.Padding = New System.Drawing.Point(16, 6)
        Me.TabControl1.Controls.Add(Me.TabPage1)
        Me.TabControl1.Controls.Add(Me.TabPage2)
        Me.TabControl1.Controls.Add(Me.TabPage3)
        Me.TabControl1.Controls.Add(Me.TabPage4)

        ' ================= TAB 1: CARRERAS =================
        Me.TabPage1.Text = "Carreras"
        Me.TabPage1.BackColor = System.Drawing.Color.White
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(16)

        AgregarEtiqueta(Me.TabPage1, "Datos de la carrera", 16, 10, True)
        AgregarEtiqueta(Me.TabPage1, "Código de carrera:", 16, 46)
        ConfigurarTextBox(Me.txtCodigoCarrera, 160, 40, 220, "Ej. C001")
        AgregarEtiqueta(Me.TabPage1, "Nombre de carrera:", 16, 86)
        ConfigurarTextBox(Me.txtNombreCarrera, 160, 80, 340, "Nombre completo de la carrera")
        AgregarEtiqueta(Me.TabPage1, "Duración (ciclos):", 16, 126)
        ConfigurarNumeric(Me.nudDuracionCarrera, 160, 120, 120, 1, 14, 6)

        AgregarEtiqueta(Me.TabPage1, "Modalidad:", 530, 46)
        ConfigurarCombo(Me.cmbModalidad, 630, 40, 280)
        AgregarEtiqueta(Me.TabPage1, "Turno:", 530, 86)
        ConfigurarCombo(Me.cmbTurno, 630, 80, 280)
        AgregarEtiqueta(Me.TabPage1, "Estado:", 530, 126)
        ConfigurarCombo(Me.cmbEstadoCarrera, 630, 120, 280)

        ConfigurarBotonesCrud(Me.TabPage1, 174, Me.btnNuevaCarrera, Me.btnGuardarCarrera, Me.btnModificarCarrera, Me.btnEliminarCarrera, Me.btnLimpiarCarrera)
        ConfigurarSeccionListado(Me.TabPage1, 228, "Listado de carreras", Me.txtBuscarCarrera, "Buscar por código o nombre de carrera...", Me.btnBuscarCarrera, Me.lblTotalCarreras, Me.dgvCarreras, 265)

        ' ================= TAB 2: CURSOS =================
        Me.TabPage2.Text = "Cursos"
        Me.TabPage2.BackColor = System.Drawing.Color.White
        Me.TabPage2.Padding = New System.Windows.Forms.Padding(16)

        AgregarEtiqueta(Me.TabPage2, "Datos del curso", 16, 10, True)
        AgregarEtiqueta(Me.TabPage2, "Código del curso:", 16, 46)
        ConfigurarTextBox(Me.txtCodigoCurso, 150, 40, 180, "Ej. C001-01")
        AgregarEtiqueta(Me.TabPage2, "Nombre del curso:", 16, 86)
        ConfigurarTextBox(Me.txtNombreCurso, 150, 80, 300, "Nombre del curso")
        AgregarEtiqueta(Me.TabPage2, "Carrera:", 16, 126)
        ConfigurarCombo(Me.cmbCarreraCurso, 150, 120, 300)
        AgregarEtiqueta(Me.TabPage2, "Ciclo:", 16, 166)
        ConfigurarNumeric(Me.nudCicloCurso, 150, 160, 110, 1, 12, 1)

        AgregarEtiqueta(Me.TabPage2, "Créditos:", 490, 46)
        ConfigurarNumeric(Me.nudCreditosCurso, 630, 40, 110, 1, 10, 4)
        AgregarEtiqueta(Me.TabPage2, "Horas semanales:", 490, 86)
        ConfigurarNumeric(Me.nudHorasSemanales, 630, 80, 110, 1, 20, 4)
        AgregarEtiqueta(Me.TabPage2, "Tipo de curso:", 490, 126)
        ConfigurarCombo(Me.cmbTipoCurso, 630, 120, 280)
        AgregarEtiqueta(Me.TabPage2, "Estado:", 490, 166)
        ConfigurarCombo(Me.cmbEstadoCurso, 630, 160, 280)

        ConfigurarBotonesCrud(Me.TabPage2, 208, Me.btnNuevoCurso, Me.btnGuardarCurso, Me.btnModificarCurso, Me.btnEliminarCurso, Me.btnLimpiarCurso)
        ConfigurarSeccionListado(Me.TabPage2, 258, "Listado de cursos", Me.txtBuscarCurso, "Buscar por código, nombre o carrera...", Me.btnBuscarCurso, Me.lblTotalCursos, Me.dgvCursos, 235)

        ' ================= TAB 3: PERIODOS =================
        Me.TabPage3.Text = "Periodos"
        Me.TabPage3.BackColor = System.Drawing.Color.White
        Me.TabPage3.Padding = New System.Windows.Forms.Padding(16)

        AgregarEtiqueta(Me.TabPage3, "Datos del periodo académico", 16, 10, True)
        AgregarEtiqueta(Me.TabPage3, "Nombre del periodo:", 16, 46)
        ConfigurarTextBox(Me.txtNombrePeriodo, 170, 40, 250, "Ej. 2026-I")
        AgregarEtiqueta(Me.TabPage3, "Fecha de inicio:", 16, 86)
        ConfigurarDatePicker(Me.dtpFechaInicioPeriodo, 170, 80, 250)
        AgregarEtiqueta(Me.TabPage3, "Fecha de fin:", 16, 126)
        ConfigurarDatePicker(Me.dtpFechaFinPeriodo, 170, 120, 250)

        AgregarEtiqueta(Me.TabPage3, "Límite matrícula:", 470, 46)
        ConfigurarDatePicker(Me.dtpFechaLimiteMatricula, 610, 40, 260)
        AgregarEtiqueta(Me.TabPage3, "Estado:", 470, 86)
        ConfigurarCombo(Me.cmbEstadoPeriodo, 610, 80, 260)

        ConfigurarBotonesCrud(Me.TabPage3, 174, Me.btnNuevoPeriodo, Me.btnGuardarPeriodo, Me.btnModificarPeriodo, Me.btnEliminarPeriodo, Me.btnLimpiarPeriodo)
        ConfigurarSeccionListado(Me.TabPage3, 228, "Listado de periodos", Me.txtBuscarPeriodo, "Buscar por nombre de periodo o estado...", Me.btnBuscarPeriodo, Me.lblTotalPeriodos, Me.dgvPeriodos, 265)

        ' ================= TAB 4: AULAS =================
        Me.TabPage4.Text = "Aulas"
        Me.TabPage4.BackColor = System.Drawing.Color.White
        Me.TabPage4.Padding = New System.Windows.Forms.Padding(16)

        AgregarEtiqueta(Me.TabPage4, "Datos del aula", 16, 10, True)
        AgregarEtiqueta(Me.TabPage4, "Código de aula:", 16, 46)
        ConfigurarTextBox(Me.txtCodigoAula, 150, 40, 220, "Ej. A-101")
        AgregarEtiqueta(Me.TabPage4, "Descripción:", 16, 86)
        ConfigurarTextBox(Me.txtDescripcionAula, 150, 80, 340, "Ej. Laboratorio de cómputo")
        AgregarEtiqueta(Me.TabPage4, "Capacidad:", 16, 126)
        ConfigurarNumeric(Me.nudCapacidadAula, 150, 120, 120, 1, 300, 35)

        AgregarEtiqueta(Me.TabPage4, "Tipo de aula:", 530, 46)
        ConfigurarCombo(Me.cmbTipoAula, 630, 40, 280)
        AgregarEtiqueta(Me.TabPage4, "Estado:", 530, 86)
        ConfigurarCombo(Me.cmbEstadoAula, 630, 80, 280)

        ConfigurarBotonesCrud(Me.TabPage4, 174, Me.btnNuevaAula, Me.btnGuardarAula, Me.btnModificarAula, Me.btnEliminarAula, Me.btnLimpiarAula)
        ConfigurarSeccionListado(Me.TabPage4, 228, "Listado de aulas", Me.txtBuscarAula, "Buscar por código, descripción o tipo...", Me.btnBuscarAula, Me.lblTotalAulas, Me.dgvAulas, 265)

        ' Agregar contenedores principales en orden Dock correcto
        Me.Controls.Add(Me.TabControl1)
        Me.Controls.Add(pnlInferior)
        Me.Controls.Add(pnlEncabezado)

        Me.TabControl1.ResumeLayout(False)
        Me.TabPage1.ResumeLayout(False)
        Me.TabPage1.PerformLayout()
        Me.TabPage2.ResumeLayout(False)
        Me.TabPage2.PerformLayout()
        Me.TabPage3.ResumeLayout(False)
        Me.TabPage3.PerformLayout()
        Me.TabPage4.ResumeLayout(False)
        Me.TabPage4.PerformLayout()
        CType(Me.nudDuracionCarrera, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvCarreras, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nudCicloCurso, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nudCreditosCurso, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nudHorasSemanales, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvCursos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvPeriodos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nudCapacidadAula, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvAulas, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
    End Sub

    Private Sub AgregarEtiqueta(contenedor As TabPage, texto As String, x As Integer, y As Integer, Optional esTituloSeccion As Boolean = False)
        Dim lbl As New Label With {
            .AutoSize = True,
            .Location = New Point(x, y),
            .Text = texto,
            .Font = If(esTituloSeccion, New Font("Segoe UI Semibold", 10.5F, FontStyle.Bold), New Font("Segoe UI", 9.5F)),
            .ForeColor = If(esTituloSeccion, ModuleEstilos.ColorAzulOscuro, ModuleEstilos.ColorTextoPrincipal)
        }
        contenedor.Controls.Add(lbl)
    End Sub

    Private Sub ConfigurarTextBox(txt As Guna.UI2.WinForms.Guna2TextBox, x As Integer, y As Integer, w As Integer, placeholder As String)
        txt.Location = New Point(x, y)
        txt.Size = New Size(w, 34)
        txt.BorderRadius = 6
        txt.Font = New Font("Segoe UI", 9.5F)
        txt.PlaceholderText = placeholder
    End Sub

    Private Sub ConfigurarCombo(cmb As Guna.UI2.WinForms.Guna2ComboBox, x As Integer, y As Integer, w As Integer)
        cmb.Location = New Point(x, y)
        cmb.Size = New Size(w, 34)
        cmb.BorderRadius = 6
        cmb.Font = New Font("Segoe UI", 9.5F)
        cmb.DropDownStyle = ComboBoxStyle.DropDownList
    End Sub

    Private Sub ConfigurarNumeric(nud As NumericUpDown, x As Integer, y As Integer, w As Integer, minVal As Decimal, maxVal As Decimal, defVal As Decimal)
        nud.Location = New Point(x, y)
        nud.Size = New Size(w, 30)
        nud.Font = New Font("Segoe UI", 9.5F)
        nud.Minimum = minVal
        nud.Maximum = maxVal
        nud.Value = defVal
    End Sub

    Private Sub ConfigurarDatePicker(dtp As DateTimePicker, x As Integer, y As Integer, w As Integer)
        dtp.Location = New Point(x, y)
        dtp.Size = New Size(w, 30)
        dtp.Font = New Font("Segoe UI", 9.5F)
        dtp.Format = DateTimePickerFormat.Short
    End Sub

    Private Sub ConfigurarBotonesCrud(contenedor As TabPage, y As Integer, btnNuevo As Guna.UI2.WinForms.Guna2Button, btnGuardar As Guna.UI2.WinForms.Guna2Button, btnModificar As Guna.UI2.WinForms.Guna2Button, btnEliminar As Guna.UI2.WinForms.Guna2Button, btnLimpiar As Guna.UI2.WinForms.Guna2Button)
        Dim botones() As Guna.UI2.WinForms.Guna2Button = {btnNuevo, btnGuardar, btnModificar, btnEliminar, btnLimpiar}
        Dim textos() As String = {"Nuevo", "Guardar", "Modificar", "Eliminar", "Limpiar"}
        Dim tipos() As TipoBotonSistema = {
            TipoBotonSistema.PrimarioAzul,
            TipoBotonSistema.PrimarioAzul,
            TipoBotonSistema.NeutroGris,
            TipoBotonSistema.EliminarRojo,
            TipoBotonSistema.NeutroGris
        }

        For i As Integer = 0 To botones.Length - 1
            botones(i).Location = New Point(16 + (i * 135), y)
            botones(i).Size = New Size(122, 38)
            botones(i).Text = textos(i)
            ModuleEstilos.EstilizarBoton(botones(i), tipos(i))
            contenedor.Controls.Add(botones(i))
        Next
    End Sub

    Private Sub ConfigurarSeccionListado(contenedor As TabPage, y As Integer, titulo As String, txtBuscar As Guna.UI2.WinForms.Guna2TextBox, placeholder As String, btnBuscar As Guna.UI2.WinForms.Guna2Button, lblTotal As Label, dgv As Guna.UI2.WinForms.Guna2DataGridView, altoGrid As Integer)
        AgregarEtiqueta(contenedor, titulo, 16, y, True)
        ConfigurarTextBox(txtBuscar, 16, y + 26, 460, placeholder)
        btnBuscar.Location = New Point(486, y + 26)
        btnBuscar.Size = New Size(110, 34)
        btnBuscar.Text = "Buscar"
        ModuleEstilos.EstilizarBoton(btnBuscar, TipoBotonSistema.PrimarioAzul)

        lblTotal.AutoSize = True
        lblTotal.Location = New Point(730, y + 34)
        lblTotal.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        lblTotal.ForeColor = ModuleEstilos.ColorAzulOscuro
        lblTotal.Text = "Total de registros: 0"

        dgv.Location = New Point(16, y + 68)
        dgv.Size = New Size(900, altoGrid)
        ModuleEstilos.EstilizarDataGrid(dgv)

        contenedor.Controls.Add(txtBuscar)
        contenedor.Controls.Add(btnBuscar)
        contenedor.Controls.Add(lblTotal)
        contenedor.Controls.Add(dgv)
    End Sub

    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents TabPage3 As TabPage
    Friend WithEvents TabPage4 As TabPage
    Friend WithEvents btnCerrarAcademico As Guna.UI2.WinForms.Guna2Button

    ' Tab 1: Carreras
    Friend WithEvents txtCodigoCarrera As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtNombreCarrera As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents nudDuracionCarrera As NumericUpDown
    Friend WithEvents cmbModalidad As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents cmbTurno As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents cmbEstadoCarrera As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents btnNuevaCarrera As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnGuardarCarrera As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnModificarCarrera As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnEliminarCarrera As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnLimpiarCarrera As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents txtBuscarCarrera As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents btnBuscarCarrera As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents lblTotalCarreras As Label
    Friend WithEvents dgvCarreras As Guna.UI2.WinForms.Guna2DataGridView

    ' Tab 2: Cursos
    Friend WithEvents txtCodigoCurso As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtNombreCurso As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents cmbCarreraCurso As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents nudCicloCurso As NumericUpDown
    Friend WithEvents nudCreditosCurso As NumericUpDown
    Friend WithEvents nudHorasSemanales As NumericUpDown
    Friend WithEvents cmbTipoCurso As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents cmbEstadoCurso As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents btnNuevoCurso As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnGuardarCurso As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnModificarCurso As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnEliminarCurso As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnLimpiarCurso As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents txtBuscarCurso As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents btnBuscarCurso As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents lblTotalCursos As Label
    Friend WithEvents dgvCursos As Guna.UI2.WinForms.Guna2DataGridView

    ' Tab 3: Periodos
    Friend WithEvents txtNombrePeriodo As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents dtpFechaInicioPeriodo As DateTimePicker
    Friend WithEvents dtpFechaFinPeriodo As DateTimePicker
    Friend WithEvents dtpFechaLimiteMatricula As DateTimePicker
    Friend WithEvents cmbEstadoPeriodo As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents btnNuevoPeriodo As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnGuardarPeriodo As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnModificarPeriodo As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnEliminarPeriodo As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnLimpiarPeriodo As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents txtBuscarPeriodo As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents btnBuscarPeriodo As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents lblTotalPeriodos As Label
    Friend WithEvents dgvPeriodos As Guna.UI2.WinForms.Guna2DataGridView

    ' Tab 4: Aulas
    Friend WithEvents txtCodigoAula As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtDescripcionAula As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents nudCapacidadAula As NumericUpDown
    Friend WithEvents cmbTipoAula As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents cmbEstadoAula As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents btnNuevaAula As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnGuardarAula As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnModificarAula As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnEliminarAula As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnLimpiarAula As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents txtBuscarAula As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents btnBuscarAula As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents lblTotalAulas As Label
    Friend WithEvents dgvAulas As Guna.UI2.WinForms.Guna2DataGridView
End Class

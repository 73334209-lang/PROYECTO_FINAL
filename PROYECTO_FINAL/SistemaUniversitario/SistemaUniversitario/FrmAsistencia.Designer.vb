<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmAsistencia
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
        Me.cmbPeriodoAsistencia = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.cmbCursoAsistencia = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.cmbDocenteAsistencia = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.dtpFechaAsistencia = New System.Windows.Forms.DateTimePicker()
        Me.cmbEstadoAsistencia = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.txtObservacionAsistencia = New Guna.UI2.WinForms.Guna2TextBox()
        Me.btnGuardarAsistencia = New Guna.UI2.WinForms.Guna2Button()
        Me.btnModificarAsistencia = New Guna.UI2.WinForms.Guna2Button()
        Me.btnLimpiarAsistencia = New Guna.UI2.WinForms.Guna2Button()
        Me.dgvEstudiantesAsistencia = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.btnCerrarAsistencia = New Guna.UI2.WinForms.Guna2Button()

        CType(Me.dgvEstudiantesAsistencia, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()

        Me.ClientSize = New System.Drawing.Size(960, 700)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.BackColor = System.Drawing.Color.White
        Me.Font = New System.Drawing.Font("Segoe UI", 9.5F)
        Me.Name = "FrmAsistencia"
        Me.Text = "Control de Asistencia - Sistema Académico"

        Dim pnlEncabezado As Panel = ModuleEstilos.CrearPanelEncabezado("CONTROL DE ASISTENCIA", "Registro diario de asistencia de estudiantes por curso", 960)
        Dim pnlInferior As Panel = ModuleEstilos.CrearPanelInferior(Me.btnCerrarAsistencia, 960)

        Dim pnlCuerpo As New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = Color.White
        }

        AgregarEtiqueta(pnlCuerpo, "Datos de la sesión de clase", 20, 14, True)

        AgregarEtiqueta(pnlCuerpo, "Periodo:", 20, 50)
        ConfigurarCombo(Me.cmbPeriodoAsistencia, 110, 44, 330)
        AgregarEtiqueta(pnlCuerpo, "Curso:", 20, 90)
        ConfigurarCombo(Me.cmbCursoAsistencia, 110, 84, 330)
        AgregarEtiqueta(pnlCuerpo, "Docente:", 20, 130)
        ConfigurarCombo(Me.cmbDocenteAsistencia, 110, 124, 330)

        AgregarEtiqueta(pnlCuerpo, "Fecha:", 485, 50)
        Me.dtpFechaAsistencia.Location = New Point(590, 46)
        Me.dtpFechaAsistencia.Size = New Size(340, 30)
        Me.dtpFechaAsistencia.Format = DateTimePickerFormat.Short

        AgregarEtiqueta(pnlCuerpo, "Asistencia:", 485, 90)
        ConfigurarCombo(Me.cmbEstadoAsistencia, 590, 84, 340)

        AgregarEtiqueta(pnlCuerpo, "Observación:", 485, 130)
        Me.txtObservacionAsistencia.Location = New Point(590, 124)
        Me.txtObservacionAsistencia.Size = New Size(340, 34)
        Me.txtObservacionAsistencia.BorderRadius = 6
        Me.txtObservacionAsistencia.PlaceholderText = "Opcional..."

        Me.btnGuardarAsistencia.Location = New Point(20, 178)
        Me.btnGuardarAsistencia.Size = New Size(175, 38)
        Me.btnGuardarAsistencia.Text = "Guardar asistencia"
        ModuleEstilos.EstilizarBoton(Me.btnGuardarAsistencia, TipoBotonSistema.ConfirmarVerde)

        Me.btnModificarAsistencia.Location = New Point(210, 178)
        Me.btnModificarAsistencia.Size = New Size(165, 38)
        Me.btnModificarAsistencia.Text = "Modificar"
        ModuleEstilos.EstilizarBoton(Me.btnModificarAsistencia, TipoBotonSistema.NeutroGris)

        Me.btnLimpiarAsistencia.Location = New Point(390, 178)
        Me.btnLimpiarAsistencia.Size = New Size(140, 38)
        Me.btnLimpiarAsistencia.Text = "Limpiar"
        ModuleEstilos.EstilizarBoton(Me.btnLimpiarAsistencia, TipoBotonSistema.NeutroGris)

        AgregarEtiqueta(pnlCuerpo, "Estudiantes matriculados en el curso", 20, 234, True)
        Me.dgvEstudiantesAsistencia.Location = New Point(20, 264)
        Me.dgvEstudiantesAsistencia.Size = New Size(915, 285)
        ModuleEstilos.EstilizarDataGrid(Me.dgvEstudiantesAsistencia)

        pnlCuerpo.Controls.AddRange(New Control() {
            cmbPeriodoAsistencia, cmbCursoAsistencia, cmbDocenteAsistencia, dtpFechaAsistencia,
            cmbEstadoAsistencia, txtObservacionAsistencia, btnGuardarAsistencia,
            btnModificarAsistencia, btnLimpiarAsistencia, dgvEstudiantesAsistencia
        })

        Me.Controls.Add(pnlCuerpo)
        Me.Controls.Add(pnlInferior)
        Me.Controls.Add(pnlEncabezado)

        CType(Me.dgvEstudiantesAsistencia, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
    End Sub

    Private Sub AgregarEtiqueta(contenedor As Control, texto As String, x As Integer, y As Integer, Optional esTitulo As Boolean = False)
        Dim lbl As New Label With {
            .AutoSize = True,
            .Location = New Point(x, y),
            .Text = texto,
            .Font = If(esTitulo, New Font("Segoe UI Semibold", 10.5F, FontStyle.Bold), New Font("Segoe UI", 9.5F)),
            .ForeColor = If(esTitulo, ModuleEstilos.ColorAzulOscuro, ModuleEstilos.ColorTextoPrincipal)
        }
        contenedor.Controls.Add(lbl)
    End Sub

    Private Sub ConfigurarCombo(cmb As Guna.UI2.WinForms.Guna2ComboBox, x As Integer, y As Integer, w As Integer)
        cmb.Location = New Point(x, y)
        cmb.Size = New Size(w, 34)
        cmb.BorderRadius = 6
        cmb.Font = New Font("Segoe UI", 9.5F)
        cmb.DropDownStyle = ComboBoxStyle.DropDownList
    End Sub

    Friend WithEvents cmbPeriodoAsistencia As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents cmbCursoAsistencia As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents cmbDocenteAsistencia As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents dtpFechaAsistencia As DateTimePicker
    Friend WithEvents cmbEstadoAsistencia As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents txtObservacionAsistencia As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents btnGuardarAsistencia As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnModificarAsistencia As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnLimpiarAsistencia As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents dgvEstudiantesAsistencia As Guna.UI2.WinForms.Guna2DataGridView
    Friend WithEvents btnCerrarAsistencia As Guna.UI2.WinForms.Guna2Button
End Class

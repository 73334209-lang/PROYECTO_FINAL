<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmNotas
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
        Me.cmbPeriodoNotas = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.cmbCursoNotas = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.cmbDocenteNotas = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.cmbEstudianteNotas = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.cmbTipoEvaluacion = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.txtNota = New Guna.UI2.WinForms.Guna2TextBox()
        Me.nudPorcentaje = New System.Windows.Forms.NumericUpDown()
        Me.lblPromedioNotas = New System.Windows.Forms.Label()
        Me.btnGuardarNota = New Guna.UI2.WinForms.Guna2Button()
        Me.btnModificarNota = New Guna.UI2.WinForms.Guna2Button()
        Me.btnEliminarNota = New Guna.UI2.WinForms.Guna2Button()
        Me.btnLimpiarNota = New Guna.UI2.WinForms.Guna2Button()
        Me.dgvNotas = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.btnCerrarNotas = New Guna.UI2.WinForms.Guna2Button()

        CType(Me.nudPorcentaje, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvNotas, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()

        Me.ClientSize = New System.Drawing.Size(960, 720)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.BackColor = System.Drawing.Color.White
        Me.Font = New System.Drawing.Font("Segoe UI", 9.5F)
        Me.Name = "FrmNotas"
        Me.Text = "Registro de Calificaciones - Sistema Académico"

        Dim pnlEncabezado As Panel = ModuleEstilos.CrearPanelEncabezado("REGISTRO DE CALIFICACIONES", "Evaluaciones, cálculo de promedio final y estado académico", 960)
        Dim pnlInferior As Panel = ModuleEstilos.CrearPanelInferior(Me.btnCerrarNotas, 960)

        Dim pnlCuerpo As New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = Color.White
        }

        AgregarEtiqueta(pnlCuerpo, "Datos de evaluación", 20, 14, True)

        ' Izquierda
        AgregarEtiqueta(pnlCuerpo, "Periodo:", 20, 50)
        ConfigurarCombo(Me.cmbPeriodoNotas, 120, 44, 320)
        AgregarEtiqueta(pnlCuerpo, "Curso:", 20, 90)
        ConfigurarCombo(Me.cmbCursoNotas, 120, 84, 320)
        AgregarEtiqueta(pnlCuerpo, "Docente:", 20, 130)
        ConfigurarCombo(Me.cmbDocenteNotas, 120, 124, 320)
        AgregarEtiqueta(pnlCuerpo, "Estudiante:", 20, 170)
        ConfigurarCombo(Me.cmbEstudianteNotas, 120, 164, 320)

        ' Derecha
        AgregarEtiqueta(pnlCuerpo, "Evaluación:", 485, 50)
        ConfigurarCombo(Me.cmbTipoEvaluacion, 600, 44, 330)

        AgregarEtiqueta(pnlCuerpo, "Nota (0 - 20):", 485, 90)
        Me.txtNota.Location = New Point(600, 84)
        Me.txtNota.Size = New Size(140, 34)
        Me.txtNota.BorderRadius = 6
        Me.txtNota.PlaceholderText = "Ej. 16.5"

        AgregarEtiqueta(pnlCuerpo, "Porcentaje (%):", 485, 130)
        Me.nudPorcentaje.Location = New Point(600, 126)
        Me.nudPorcentaje.Size = New Size(140, 30)
        Me.nudPorcentaje.Minimum = 1
        Me.nudPorcentaje.Maximum = 100
        Me.nudPorcentaje.Value = 25

        Me.lblPromedioNotas.AutoSize = True
        Me.lblPromedioNotas.Location = New Point(485, 170)
        Me.lblPromedioNotas.Font = New Font("Segoe UI", 10.5F, FontStyle.Bold)
        Me.lblPromedioNotas.ForeColor = ModuleEstilos.ColorAzulOscuro
        Me.lblPromedioNotas.Text = "Promedio actual: 0.00  |  Estado: --"

        ' Botones
        Dim botones() As Guna.UI2.WinForms.Guna2Button = {btnGuardarNota, btnModificarNota, btnEliminarNota, btnLimpiarNota}
        Dim textos() As String = {"Guardar nota", "Modificar", "Eliminar", "Limpiar"}
        Dim tipos() As TipoBotonSistema = {
            TipoBotonSistema.ConfirmarVerde,
            TipoBotonSistema.NeutroGris,
            TipoBotonSistema.EliminarRojo,
            TipoBotonSistema.NeutroGris
        }
        For i As Integer = 0 To botones.Length - 1
            botones(i).Location = New Point(20 + (i * 155), 214)
            botones(i).Size = New Size(142, 38)
            botones(i).Text = textos(i)
            ModuleEstilos.EstilizarBoton(botones(i), tipos(i))
            pnlCuerpo.Controls.Add(botones(i))
        Next

        AgregarEtiqueta(pnlCuerpo, "Calificaciones registradas", 20, 268, True)
        Me.dgvNotas.Location = New Point(20, 298)
        Me.dgvNotas.Size = New Size(915, 270)
        ModuleEstilos.EstilizarDataGrid(Me.dgvNotas)

        pnlCuerpo.Controls.AddRange(New Control() {
            cmbPeriodoNotas, cmbCursoNotas, cmbDocenteNotas, cmbEstudianteNotas,
            cmbTipoEvaluacion, txtNota, nudPorcentaje, lblPromedioNotas, dgvNotas
        })

        Me.Controls.Add(pnlCuerpo)
        Me.Controls.Add(pnlInferior)
        Me.Controls.Add(pnlEncabezado)

        CType(Me.nudPorcentaje, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvNotas, System.ComponentModel.ISupportInitialize).EndInit()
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

    Friend WithEvents cmbPeriodoNotas As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents cmbCursoNotas As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents cmbDocenteNotas As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents cmbEstudianteNotas As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents cmbTipoEvaluacion As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents txtNota As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents nudPorcentaje As NumericUpDown
    Friend WithEvents lblPromedioNotas As Label
    Friend WithEvents btnGuardarNota As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnModificarNota As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnEliminarNota As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnLimpiarNota As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents dgvNotas As Guna.UI2.WinForms.Guna2DataGridView
    Friend WithEvents btnCerrarNotas As Guna.UI2.WinForms.Guna2Button
End Class

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmReportes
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
        Me.cmbTipoReporte = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.txtBuscarReporte = New Guna.UI2.WinForms.Guna2TextBox()
        Me.btnGenerarReporte = New Guna.UI2.WinForms.Guna2Button()
        Me.btnLimpiarReporte = New Guna.UI2.WinForms.Guna2Button()
        Me.btnImprimirReporte = New Guna.UI2.WinForms.Guna2Button()
        Me.btnExportarPDFReporte = New Guna.UI2.WinForms.Guna2Button()
        Me.lblTotalReporte = New System.Windows.Forms.Label()
        Me.dgvReportes = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.btnCerrarReportes = New Guna.UI2.WinForms.Guna2Button()

        CType(Me.dgvReportes, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()

        Me.ClientSize = New System.Drawing.Size(980, 720)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.BackColor = System.Drawing.Color.White
        Me.Font = New System.Drawing.Font("Segoe UI", 9.5F)
        Me.Name = "FrmReportes"
        Me.Text = "Reportes Académicos - Sistema Académico"

        Dim pnlEncabezado As Panel = ModuleEstilos.CrearPanelEncabezado("REPORTES ACADÉMICOS Y ADMINISTRATIVOS", "Generación, filtrado, vista previa e impresión de reportes", 980)
        Dim pnlInferior As Panel = ModuleEstilos.CrearPanelInferior(Me.btnCerrarReportes, 980)

        Dim pnlCuerpo As New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = Color.White
        }

        Dim lblTipo As New Label With {
            .AutoSize = True,
            .Location = New Point(20, 22),
            .Text = "Reporte:",
            .Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
            .ForeColor = ModuleEstilos.ColorAzulOscuro
        }

        Me.cmbTipoReporte.Location = New Point(95, 16)
        Me.cmbTipoReporte.Size = New Size(250, 34)
        Me.cmbTipoReporte.BorderRadius = 6
        Me.cmbTipoReporte.DropDownStyle = ComboBoxStyle.DropDownList

        Me.txtBuscarReporte.Location = New Point(358, 16)
        Me.txtBuscarReporte.Size = New Size(265, 34)
        Me.txtBuscarReporte.BorderRadius = 6
        Me.txtBuscarReporte.PlaceholderText = "Filtrar resultados..."

        Me.btnGenerarReporte.Location = New Point(635, 16)
        Me.btnGenerarReporte.Size = New Size(110, 34)
        Me.btnGenerarReporte.Text = "Generar"
        ModuleEstilos.EstilizarBoton(Me.btnGenerarReporte, TipoBotonSistema.PrimarioAzul)

        Me.btnLimpiarReporte.Location = New Point(755, 16)
        Me.btnLimpiarReporte.Size = New Size(100, 34)
        Me.btnLimpiarReporte.Text = "Limpiar"
        ModuleEstilos.EstilizarBoton(Me.btnLimpiarReporte, TipoBotonSistema.NeutroGris)

        Me.btnImprimirReporte.Location = New Point(635, 62)
        Me.btnImprimirReporte.Size = New Size(155, 36)
        Me.btnImprimirReporte.Text = "Imprimir"
        ModuleEstilos.EstilizarBoton(Me.btnImprimirReporte, TipoBotonSistema.ConfirmarVerde)

        Me.btnExportarPDFReporte.Location = New Point(800, 62)
        Me.btnExportarPDFReporte.Size = New Size(158, 36)
        Me.btnExportarPDFReporte.Text = "Exportar PDF"
        ModuleEstilos.EstilizarBoton(Me.btnExportarPDFReporte, TipoBotonSistema.NeutroGris)

        Me.lblTotalReporte.AutoSize = True
        Me.lblTotalReporte.Location = New Point(20, 72)
        Me.lblTotalReporte.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        Me.lblTotalReporte.ForeColor = ModuleEstilos.ColorAzulOscuro
        Me.lblTotalReporte.Text = "Total de registros: 0"

        Me.dgvReportes.Location = New Point(20, 110)
        Me.dgvReportes.Size = New Size(938, 456)
        ModuleEstilos.EstilizarDataGrid(Me.dgvReportes)

        pnlCuerpo.Controls.AddRange(New Control() {
            lblTipo, cmbTipoReporte, txtBuscarReporte, btnGenerarReporte, btnLimpiarReporte,
            btnImprimirReporte, btnExportarPDFReporte, lblTotalReporte, dgvReportes
        })

        Me.Controls.Add(pnlCuerpo)
        Me.Controls.Add(pnlInferior)
        Me.Controls.Add(pnlEncabezado)

        CType(Me.dgvReportes, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents cmbTipoReporte As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents txtBuscarReporte As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents btnGenerarReporte As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnLimpiarReporte As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnImprimirReporte As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnExportarPDFReporte As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents lblTotalReporte As Label
    Friend WithEvents dgvReportes As Guna.UI2.WinForms.Guna2DataGridView
    Friend WithEvents btnCerrarReportes As Guna.UI2.WinForms.Guna2Button
End Class

namespace SirabiRobot
{
    /// <summary>
    /// Parte generada por el diseñador de Windows Forms: declaración de controles y su
    /// disposición visual. No contiene lógica de negocio (ver <c>FrmPrincipal.cs</c>).
    /// </summary>
    partial class FrmPrincipal
    {
        /// <summary>
        /// Contenedor de componentes requerido por el diseñador.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Libera los recursos utilizados por el formulario.
        /// </summary>
        /// <param name="disposing">
        /// <see langword="true"/> si los recursos administrados deben liberarse.
        /// </param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        private System.Windows.Forms.GroupBox groupBoxEstado;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanelEstado;
        private System.Windows.Forms.Label lblTituloEstadoRobot;
        private System.Windows.Forms.Label lblEstadoRobot;
        private System.Windows.Forms.Label lblTituloNavegador;
        private System.Windows.Forms.Label lblEstadoNavegador;
        private System.Windows.Forms.Label lblTituloSesion;
        private System.Windows.Forms.Label lblEstadoSesion;
        private System.Windows.Forms.Label lblTituloPendientes;
        private System.Windows.Forms.Label lblSolicitudesPendientes;
        private System.Windows.Forms.Label lblTituloUltimaCadena;
        private System.Windows.Forms.Label lblUltimaCadenaProcesada;
        private System.Windows.Forms.Label lblTituloUltimoPdf;
        private System.Windows.Forms.Label lblUltimoPdfGenerado;
        private System.Windows.Forms.Label lblTituloUltimoError;
        private System.Windows.Forms.Label lblUltimoError;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelBotones;
        private System.Windows.Forms.Button btnIniciar;
        private System.Windows.Forms.Button btnPausar;
        private System.Windows.Forms.Button btnReanudar;
        private System.Windows.Forms.Button btnSalir;

        /// <summary>
        /// Método requerido para admitir el Diseñador; no se debe modificar el contenido de
        /// este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBoxEstado = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanelEstado = new System.Windows.Forms.TableLayoutPanel();
            this.lblTituloEstadoRobot = new System.Windows.Forms.Label();
            this.lblEstadoRobot = new System.Windows.Forms.Label();
            this.lblTituloNavegador = new System.Windows.Forms.Label();
            this.lblEstadoNavegador = new System.Windows.Forms.Label();
            this.lblTituloSesion = new System.Windows.Forms.Label();
            this.lblEstadoSesion = new System.Windows.Forms.Label();
            this.lblTituloPendientes = new System.Windows.Forms.Label();
            this.lblSolicitudesPendientes = new System.Windows.Forms.Label();
            this.lblTituloUltimaCadena = new System.Windows.Forms.Label();
            this.lblUltimaCadenaProcesada = new System.Windows.Forms.Label();
            this.lblTituloUltimoPdf = new System.Windows.Forms.Label();
            this.lblUltimoPdfGenerado = new System.Windows.Forms.Label();
            this.lblTituloUltimoError = new System.Windows.Forms.Label();
            this.lblUltimoError = new System.Windows.Forms.Label();
            this.flowLayoutPanelBotones = new System.Windows.Forms.FlowLayoutPanel();
            this.btnIniciar = new System.Windows.Forms.Button();
            this.btnPausar = new System.Windows.Forms.Button();
            this.btnReanudar = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.groupBoxEstado.SuspendLayout();
            this.tableLayoutPanelEstado.SuspendLayout();
            this.flowLayoutPanelBotones.SuspendLayout();
            this.SuspendLayout();
            //
            // groupBoxEstado
            //
            this.groupBoxEstado.Controls.Add(this.tableLayoutPanelEstado);
            this.groupBoxEstado.Location = new System.Drawing.Point(12, 12);
            this.groupBoxEstado.Name = "groupBoxEstado";
            this.groupBoxEstado.Padding = new System.Windows.Forms.Padding(10);
            this.groupBoxEstado.Size = new System.Drawing.Size(560, 245);
            this.groupBoxEstado.TabIndex = 0;
            this.groupBoxEstado.TabStop = false;
            this.groupBoxEstado.Text = "Estado del Robot";
            //
            // tableLayoutPanelEstado
            //
            this.tableLayoutPanelEstado.ColumnCount = 2;
            this.tableLayoutPanelEstado.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.tableLayoutPanelEstado.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.tableLayoutPanelEstado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanelEstado.Location = new System.Drawing.Point(10, 23);
            this.tableLayoutPanelEstado.Name = "tableLayoutPanelEstado";
            this.tableLayoutPanelEstado.RowCount = 7;
            this.tableLayoutPanelEstado.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28F));
            this.tableLayoutPanelEstado.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28F));
            this.tableLayoutPanelEstado.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28F));
            this.tableLayoutPanelEstado.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28F));
            this.tableLayoutPanelEstado.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28F));
            this.tableLayoutPanelEstado.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28F));
            this.tableLayoutPanelEstado.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28F));
            this.tableLayoutPanelEstado.Size = new System.Drawing.Size(540, 212);
            this.tableLayoutPanelEstado.TabIndex = 0;
            this.tableLayoutPanelEstado.Controls.Add(this.lblTituloEstadoRobot, 0, 0);
            this.tableLayoutPanelEstado.Controls.Add(this.lblEstadoRobot, 1, 0);
            this.tableLayoutPanelEstado.Controls.Add(this.lblTituloNavegador, 0, 1);
            this.tableLayoutPanelEstado.Controls.Add(this.lblEstadoNavegador, 1, 1);
            this.tableLayoutPanelEstado.Controls.Add(this.lblTituloSesion, 0, 2);
            this.tableLayoutPanelEstado.Controls.Add(this.lblEstadoSesion, 1, 2);
            this.tableLayoutPanelEstado.Controls.Add(this.lblTituloPendientes, 0, 3);
            this.tableLayoutPanelEstado.Controls.Add(this.lblSolicitudesPendientes, 1, 3);
            this.tableLayoutPanelEstado.Controls.Add(this.lblTituloUltimaCadena, 0, 4);
            this.tableLayoutPanelEstado.Controls.Add(this.lblUltimaCadenaProcesada, 1, 4);
            this.tableLayoutPanelEstado.Controls.Add(this.lblTituloUltimoPdf, 0, 5);
            this.tableLayoutPanelEstado.Controls.Add(this.lblUltimoPdfGenerado, 1, 5);
            this.tableLayoutPanelEstado.Controls.Add(this.lblTituloUltimoError, 0, 6);
            this.tableLayoutPanelEstado.Controls.Add(this.lblUltimoError, 1, 6);
            //
            // lblTituloEstadoRobot
            //
            this.lblTituloEstadoRobot.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTituloEstadoRobot.AutoSize = true;
            this.lblTituloEstadoRobot.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTituloEstadoRobot.Name = "lblTituloEstadoRobot";
            this.lblTituloEstadoRobot.Text = "Estado del robot:";
            //
            // lblEstadoRobot
            //
            this.lblEstadoRobot.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblEstadoRobot.AutoSize = true;
            this.lblEstadoRobot.Name = "lblEstadoRobot";
            this.lblEstadoRobot.Text = "Detenido";
            //
            // lblTituloNavegador
            //
            this.lblTituloNavegador.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTituloNavegador.AutoSize = true;
            this.lblTituloNavegador.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTituloNavegador.Name = "lblTituloNavegador";
            this.lblTituloNavegador.Text = "Estado del navegador:";
            //
            // lblEstadoNavegador
            //
            this.lblEstadoNavegador.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblEstadoNavegador.AutoSize = true;
            this.lblEstadoNavegador.Name = "lblEstadoNavegador";
            this.lblEstadoNavegador.Text = "Desconectado";
            //
            // lblTituloSesion
            //
            this.lblTituloSesion.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTituloSesion.AutoSize = true;
            this.lblTituloSesion.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTituloSesion.Name = "lblTituloSesion";
            this.lblTituloSesion.Text = "Estado de la sesión:";
            //
            // lblEstadoSesion
            //
            this.lblEstadoSesion.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblEstadoSesion.AutoSize = true;
            this.lblEstadoSesion.Name = "lblEstadoSesion";
            this.lblEstadoSesion.Text = "Inactiva";
            //
            // lblTituloPendientes
            //
            this.lblTituloPendientes.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTituloPendientes.AutoSize = true;
            this.lblTituloPendientes.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTituloPendientes.Name = "lblTituloPendientes";
            this.lblTituloPendientes.Text = "Solicitudes pendientes:";
            //
            // lblSolicitudesPendientes
            //
            this.lblSolicitudesPendientes.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblSolicitudesPendientes.AutoSize = true;
            this.lblSolicitudesPendientes.Name = "lblSolicitudesPendientes";
            this.lblSolicitudesPendientes.Text = "0";
            //
            // lblTituloUltimaCadena
            //
            this.lblTituloUltimaCadena.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTituloUltimaCadena.AutoSize = true;
            this.lblTituloUltimaCadena.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTituloUltimaCadena.Name = "lblTituloUltimaCadena";
            this.lblTituloUltimaCadena.Text = "Última cadena procesada:";
            //
            // lblUltimaCadenaProcesada
            //
            this.lblUltimaCadenaProcesada.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblUltimaCadenaProcesada.AutoEllipsis = true;
            this.lblUltimaCadenaProcesada.AutoSize = true;
            this.lblUltimaCadenaProcesada.Name = "lblUltimaCadenaProcesada";
            this.lblUltimaCadenaProcesada.Text = "(ninguna)";
            //
            // lblTituloUltimoPdf
            //
            this.lblTituloUltimoPdf.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTituloUltimoPdf.AutoSize = true;
            this.lblTituloUltimoPdf.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTituloUltimoPdf.Name = "lblTituloUltimoPdf";
            this.lblTituloUltimoPdf.Text = "Último PDF generado:";
            //
            // lblUltimoPdfGenerado
            //
            this.lblUltimoPdfGenerado.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblUltimoPdfGenerado.AutoEllipsis = true;
            this.lblUltimoPdfGenerado.AutoSize = true;
            this.lblUltimoPdfGenerado.Name = "lblUltimoPdfGenerado";
            this.lblUltimoPdfGenerado.Text = "(ninguno)";
            //
            // lblTituloUltimoError
            //
            this.lblTituloUltimoError.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTituloUltimoError.AutoSize = true;
            this.lblTituloUltimoError.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTituloUltimoError.Name = "lblTituloUltimoError";
            this.lblTituloUltimoError.Text = "Último error:";
            //
            // lblUltimoError
            //
            this.lblUltimoError.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblUltimoError.AutoEllipsis = true;
            this.lblUltimoError.AutoSize = true;
            this.lblUltimoError.ForeColor = System.Drawing.Color.DarkRed;
            this.lblUltimoError.Name = "lblUltimoError";
            this.lblUltimoError.Text = "(sin errores)";
            //
            // flowLayoutPanelBotones
            //
            this.flowLayoutPanelBotones.Controls.Add(this.btnIniciar);
            this.flowLayoutPanelBotones.Controls.Add(this.btnPausar);
            this.flowLayoutPanelBotones.Controls.Add(this.btnReanudar);
            this.flowLayoutPanelBotones.Controls.Add(this.btnSalir);
            this.flowLayoutPanelBotones.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.flowLayoutPanelBotones.Location = new System.Drawing.Point(12, 267);
            this.flowLayoutPanelBotones.Name = "flowLayoutPanelBotones";
            this.flowLayoutPanelBotones.Size = new System.Drawing.Size(560, 50);
            this.flowLayoutPanelBotones.TabIndex = 1;
            //
            // btnIniciar
            //
            this.btnIniciar.Location = new System.Drawing.Point(3, 3);
            this.btnIniciar.Name = "btnIniciar";
            this.btnIniciar.Size = new System.Drawing.Size(130, 40);
            this.btnIniciar.TabIndex = 0;
            this.btnIniciar.Text = "Iniciar";
            this.btnIniciar.UseVisualStyleBackColor = true;
            this.btnIniciar.Click += new System.EventHandler(this.btnIniciar_Click);
            //
            // btnPausar
            //
            this.btnPausar.Enabled = false;
            this.btnPausar.Location = new System.Drawing.Point(139, 3);
            this.btnPausar.Name = "btnPausar";
            this.btnPausar.Size = new System.Drawing.Size(130, 40);
            this.btnPausar.TabIndex = 1;
            this.btnPausar.Text = "Pausar";
            this.btnPausar.UseVisualStyleBackColor = true;
            this.btnPausar.Click += new System.EventHandler(this.btnPausar_Click);
            //
            // btnReanudar
            //
            this.btnReanudar.Enabled = false;
            this.btnReanudar.Location = new System.Drawing.Point(275, 3);
            this.btnReanudar.Name = "btnReanudar";
            this.btnReanudar.Size = new System.Drawing.Size(130, 40);
            this.btnReanudar.TabIndex = 2;
            this.btnReanudar.Text = "Reanudar";
            this.btnReanudar.UseVisualStyleBackColor = true;
            this.btnReanudar.Click += new System.EventHandler(this.btnReanudar_Click);
            //
            // btnSalir
            //
            this.btnSalir.Location = new System.Drawing.Point(411, 3);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(130, 40);
            this.btnSalir.TabIndex = 3;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            //
            // FrmPrincipal
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(584, 331);
            this.Controls.Add(this.flowLayoutPanelBotones);
            this.Controls.Add(this.groupBoxEstado);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SirabiRobot - Panel de Control";
            this.groupBoxEstado.ResumeLayout(false);
            this.tableLayoutPanelEstado.ResumeLayout(false);
            this.tableLayoutPanelEstado.PerformLayout();
            this.flowLayoutPanelBotones.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion
    }
}

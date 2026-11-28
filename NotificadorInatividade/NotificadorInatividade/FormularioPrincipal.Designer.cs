namespace NotificadorInatividade
{
    partial class FormularioPrincipal
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTempoInativo = new Label();
            lblStatus = new Label();
            grupoConfiguracoes = new GroupBox();
            txtSenha = new TextBox();
            txtEmail = new TextBox();
            lblEmail = new Label();
            numLimiteEmail = new NumericUpDown();
            lblLimiteEmail = new Label();
            numLimite = new NumericUpDown();
            lblLimite = new Label();
            botaoIniciar = new Button();
            botaoParar = new Button();
            botaoAbrirLog = new Button();
            grupoPeriodos = new GroupBox();
            listBoxPeriodos = new ListBox();
            grupoProgramas = new GroupBox();
            listBoxProgramas = new ListBox();
            lblSenha = new Label();
            grupoConfiguracoes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numLimiteEmail).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numLimite).BeginInit();
            grupoPeriodos.SuspendLayout();
            grupoProgramas.SuspendLayout();
            SuspendLayout();
            // 
            // lblTempoInativo
            // 
            lblTempoInativo.AutoSize = true;
            lblTempoInativo.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTempoInativo.Location = new Point(21, 19);
            lblTempoInativo.Name = "lblTempoInativo";
            lblTempoInativo.Size = new Size(310, 46);
            lblTempoInativo.TabIndex = 0;
            lblTempoInativo.Text = "Tempo inativo: 0 s";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblStatus.ForeColor = Color.Gray;
            lblStatus.Location = new Point(24, 77);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(223, 25);
            lblStatus.TabIndex = 1;
            lblStatus.Text = "Monitoramento parado";
            // 
            // grupoConfiguracoes
            // 
            grupoConfiguracoes.Controls.Add(txtSenha);
            grupoConfiguracoes.Controls.Add(lblSenha);
            grupoConfiguracoes.Controls.Add(txtEmail);
            grupoConfiguracoes.Controls.Add(lblEmail);
            grupoConfiguracoes.Controls.Add(numLimiteEmail);
            grupoConfiguracoes.Controls.Add(lblLimiteEmail);
            grupoConfiguracoes.Controls.Add(numLimite);
            grupoConfiguracoes.Controls.Add(lblLimite);
            grupoConfiguracoes.Location = new Point(23, 123);
            grupoConfiguracoes.Margin = new Padding(3, 4, 3, 4);
            grupoConfiguracoes.Name = "grupoConfiguracoes";
            grupoConfiguracoes.Padding = new Padding(3, 4, 3, 4);
            grupoConfiguracoes.Size = new Size(480, 227);
            grupoConfiguracoes.TabIndex = 2;
            grupoConfiguracoes.TabStop = false;
            grupoConfiguracoes.Text = "Configurações";
            // 
            // txtSenha
            // 
            txtSenha.Location = new Point(126, 172);
            txtSenha.Margin = new Padding(3, 4, 3, 4);
            txtSenha.Name = "txtSenha";
            txtSenha.Size = new Size(331, 27);
            txtSenha.TabIndex = 7;
            txtSenha.UseSystemPasswordChar = true;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(126, 128);
            txtEmail.Margin = new Padding(3, 4, 3, 4);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(331, 27);
            txtEmail.TabIndex = 5;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(16, 132);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(55, 20);
            lblEmail.TabIndex = 4;
            lblEmail.Text = "E-mail:";
            // 
            // numLimiteEmail
            // 
            numLimiteEmail.Location = new Point(354, 84);
            numLimiteEmail.Margin = new Padding(3, 4, 3, 4);
            numLimiteEmail.Maximum = new decimal(new int[] { 86400, 0, 0, 0 });
            numLimiteEmail.Minimum = new decimal(new int[] { 10, 0, 0, 0 });
            numLimiteEmail.Name = "numLimiteEmail";
            numLimiteEmail.Size = new Size(103, 27);
            numLimiteEmail.TabIndex = 3;
            numLimiteEmail.Value = new decimal(new int[] { 300, 0, 0, 0 });
            // 
            // lblLimiteEmail
            // 
            lblLimiteEmail.AutoSize = true;
            lblLimiteEmail.Location = new Point(16, 84);
            lblLimiteEmail.Name = "lblLimiteEmail";
            lblLimiteEmail.Size = new Size(212, 20);
            lblLimiteEmail.TabIndex = 2;
            lblLimiteEmail.Text = "Enviar e-mail após (segundos):";
            // 
            // numLimite
            // 
            numLimite.Location = new Point(354, 41);
            numLimite.Margin = new Padding(3, 4, 3, 4);
            numLimite.Maximum = new decimal(new int[] { 3600, 0, 0, 0 });
            numLimite.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            numLimite.Name = "numLimite";
            numLimite.Size = new Size(103, 27);
            numLimite.TabIndex = 1;
            numLimite.Value = new decimal(new int[] { 60, 0, 0, 0 });
            // 
            // lblLimite
            // 
            lblLimite.AutoSize = true;
            lblLimite.Location = new Point(16, 41);
            lblLimite.Name = "lblLimite";
            lblLimite.Size = new Size(165, 20);
            lblLimite.TabIndex = 0;
            lblLimite.Text = "Avisar após (segundos):";
            // 
            // botaoIniciar
            // 
            botaoIniciar.Location = new Point(23, 365);
            botaoIniciar.Margin = new Padding(3, 4, 3, 4);
            botaoIniciar.Name = "botaoIniciar";
            botaoIniciar.Size = new Size(149, 45);
            botaoIniciar.TabIndex = 3;
            botaoIniciar.Text = "Iniciar";
            botaoIniciar.UseVisualStyleBackColor = true;
            botaoIniciar.Click += botaoIniciar_Click;
            // 
            // botaoParar
            // 
            botaoParar.Enabled = false;
            botaoParar.Location = new Point(183, 365);
            botaoParar.Margin = new Padding(3, 4, 3, 4);
            botaoParar.Name = "botaoParar";
            botaoParar.Size = new Size(149, 45);
            botaoParar.TabIndex = 4;
            botaoParar.Text = "Parar";
            botaoParar.UseVisualStyleBackColor = true;
            botaoParar.Click += botaoParar_Click;
            // 
            // botaoAbrirLog
            // 
            botaoAbrirLog.Location = new Point(354, 365);
            botaoAbrirLog.Margin = new Padding(3, 4, 3, 4);
            botaoAbrirLog.Name = "botaoAbrirLog";
            botaoAbrirLog.Size = new Size(149, 45);
            botaoAbrirLog.TabIndex = 5;
            botaoAbrirLog.Text = "Abrir log";
            botaoAbrirLog.UseVisualStyleBackColor = true;
            botaoAbrirLog.Click += botaoAbrirLog_Click;
            // 
            // grupoPeriodos
            // 
            grupoPeriodos.Controls.Add(listBoxPeriodos);
            grupoPeriodos.Location = new Point(23, 429);
            grupoPeriodos.Margin = new Padding(3, 4, 3, 4);
            grupoPeriodos.Name = "grupoPeriodos";
            grupoPeriodos.Padding = new Padding(3, 4, 3, 4);
            grupoPeriodos.Size = new Size(480, 275);
            grupoPeriodos.TabIndex = 6;
            grupoPeriodos.TabStop = false;
            grupoPeriodos.Text = "Períodos de inatividade";
            // 
            // listBoxPeriodos
            // 
            listBoxPeriodos.Dock = DockStyle.Fill;
            listBoxPeriodos.FormattingEnabled = true;
            listBoxPeriodos.Location = new Point(3, 24);
            listBoxPeriodos.Margin = new Padding(3, 4, 3, 4);
            listBoxPeriodos.Name = "listBoxPeriodos";
            listBoxPeriodos.Size = new Size(474, 247);
            listBoxPeriodos.TabIndex = 0;
            // 
            // grupoProgramas
            // 
            grupoProgramas.Controls.Add(listBoxProgramas);
            grupoProgramas.Location = new Point(523, 19);
            grupoProgramas.Margin = new Padding(3, 4, 3, 4);
            grupoProgramas.Name = "grupoProgramas";
            grupoProgramas.Padding = new Padding(3, 4, 3, 4);
            grupoProgramas.Size = new Size(872, 685);
            grupoProgramas.TabIndex = 7;
            grupoProgramas.TabStop = false;
            grupoProgramas.Text = "Programas abertos";
            // 
            // listBoxProgramas
            // 
            listBoxProgramas.Dock = DockStyle.Fill;
            listBoxProgramas.FormattingEnabled = true;
            listBoxProgramas.HorizontalScrollbar = true;
            listBoxProgramas.Location = new Point(3, 24);
            listBoxProgramas.Margin = new Padding(3, 4, 3, 4);
            listBoxProgramas.Name = "listBoxProgramas";
            listBoxProgramas.Size = new Size(866, 657);
            listBoxProgramas.TabIndex = 0;
            // 
            // lblSenha
            // 
            lblSenha.AutoSize = true;
            lblSenha.Location = new Point(16, 176);
            lblSenha.Name = "lblSenha";
            lblSenha.Size = new Size(103, 20);
            lblSenha.TabIndex = 6;
            lblSenha.Text = "Senha de app:";
            // 
            // FormularioPrincipal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1407, 727);
            Controls.Add(grupoProgramas);
            Controls.Add(grupoPeriodos);
            Controls.Add(botaoAbrirLog);
            Controls.Add(botaoParar);
            Controls.Add(botaoIniciar);
            Controls.Add(grupoConfiguracoes);
            Controls.Add(lblStatus);
            Controls.Add(lblTempoInativo);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "FormularioPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Notificador de Inatividade";
            FormClosing += FormularioPrincipal_FormClosing;
            Load += FormularioPrincipal_Load;
            grupoConfiguracoes.ResumeLayout(false);
            grupoConfiguracoes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numLimiteEmail).EndInit();
            ((System.ComponentModel.ISupportInitialize)numLimite).EndInit();
            grupoPeriodos.ResumeLayout(false);
            grupoProgramas.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTempoInativo;
        private Label lblStatus;
        private GroupBox grupoConfiguracoes;
        private Label lblLimite;
        private NumericUpDown numLimite;
        private Label lblLimiteEmail;
        private NumericUpDown numLimiteEmail;
        private Label lblEmail;
        private TextBox txtEmail;
        private TextBox txtSenha;
        private Button botaoIniciar;
        private Button botaoParar;
        private Button botaoAbrirLog;
        private GroupBox grupoPeriodos;
        private ListBox listBoxPeriodos;
        private GroupBox grupoProgramas;
        private ListBox listBoxProgramas;
        private Label lblSenha;
    }
}

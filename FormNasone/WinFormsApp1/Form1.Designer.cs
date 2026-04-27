namespace WinFormsApp1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            tabControl = new TabControl();
            tabLetture = new TabPage();
            dgvLetture = new DataGridView();
            panelLettureTop = new Panel();
            lblDispositivo = new Label();
            cboDispositivo = new ComboBox();
            lblFiltro = new Label();
            cboFiltro = new ComboBox();
            tabDispositivi = new TabPage();
            dgvDispositivi = new DataGridView();
            panelDispositivi = new Panel();
            lblNomeDispositivo = new Label();
            txtNomeDispositivo = new TextBox();
            lblPosizione = new Label();
            txtPosizione = new TextBox();
            lblUtenteDispositivo = new Label();
            cboUtenteDispositivo = new ComboBox();
            btnSalvaDispositivo = new Button();
            btnEliminaDispositivo = new Button();
            tabUtenti = new TabPage();
            dgvUtenti = new DataGridView();
            panelUtenti = new Panel();
            lblNome = new Label();
            txtNome = new TextBox();
            lblCognome = new Label();
            txtCognome = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            btnSalvaUtente = new Button();
            btnEliminaUtente = new Button();
            tabSensori = new TabPage();
            dgvSensori = new DataGridView();
            panelSensori = new Panel();
            lblDispositivoSensore = new Label();
            cboDispositivoSensore = new ComboBox();
            lblTipoSensore = new Label();
            cboTipoSensore = new ComboBox();
            btnSalvaSensore = new Button();
            btnEliminaSensore = new Button();
            timerAggiornamento = new System.Windows.Forms.Timer(components);
            tabControl.SuspendLayout();
            tabLetture.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLetture).BeginInit();
            panelLettureTop.SuspendLayout();
            tabDispositivi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDispositivi).BeginInit();
            panelDispositivi.SuspendLayout();
            tabUtenti.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUtenti).BeginInit();
            panelUtenti.SuspendLayout();
            tabSensori.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSensori).BeginInit();
            panelSensori.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl
            // 
            tabControl.Controls.Add(tabLetture);
            tabControl.Controls.Add(tabDispositivi);
            tabControl.Controls.Add(tabUtenti);
            tabControl.Controls.Add(tabSensori);
            tabControl.Dock = DockStyle.Fill;
            tabControl.Location = new Point(0, 0);
            tabControl.Name = "tabControl";
            tabControl.SelectedIndex = 0;
            tabControl.Size = new Size(882, 553);
            tabControl.TabIndex = 0;
            // 
            // tabLetture
            // 
            tabLetture.Controls.Add(dgvLetture);
            tabLetture.Controls.Add(panelLettureTop);
            tabLetture.Location = new Point(4, 29);
            tabLetture.Name = "tabLetture";
            tabLetture.Padding = new Padding(5);
            tabLetture.Size = new Size(874, 520);
            tabLetture.TabIndex = 0;
            tabLetture.Text = "Letture";
            // 
            // dgvLetture
            // 
            dgvLetture.AllowUserToAddRows = false;
            dgvLetture.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLetture.BackgroundColor = SystemColors.Control;
            dgvLetture.ColumnHeadersHeight = 29;
            dgvLetture.Dock = DockStyle.Fill;
            dgvLetture.Location = new Point(5, 45);
            dgvLetture.Name = "dgvLetture";
            dgvLetture.ReadOnly = true;
            dgvLetture.RowHeadersVisible = false;
            dgvLetture.RowHeadersWidth = 51;
            dgvLetture.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLetture.Size = new Size(864, 470);
            dgvLetture.TabIndex = 0;
            // 
            // panelLettureTop
            // 
            panelLettureTop.Controls.Add(lblDispositivo);
            panelLettureTop.Controls.Add(cboDispositivo);
            panelLettureTop.Controls.Add(lblFiltro);
            panelLettureTop.Controls.Add(cboFiltro);
            panelLettureTop.Dock = DockStyle.Top;
            panelLettureTop.Location = new Point(5, 5);
            panelLettureTop.Name = "panelLettureTop";
            panelLettureTop.Size = new Size(864, 40);
            panelLettureTop.TabIndex = 1;
            // 
            // lblDispositivo
            // 
            lblDispositivo.AutoSize = true;
            lblDispositivo.Location = new Point(5, 10);
            lblDispositivo.Name = "lblDispositivo";
            lblDispositivo.Size = new Size(75, 20);
            lblDispositivo.TabIndex = 0;
            lblDispositivo.Text = "Macchina:";
            // 
            // cboDispositivo
            // 
            cboDispositivo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDispositivo.Location = new Point(86, 7);
            cboDispositivo.Name = "cboDispositivo";
            cboDispositivo.Size = new Size(200, 28);
            cboDispositivo.TabIndex = 1;
            // 
            // lblFiltro
            // 
            lblFiltro.AutoSize = true;
            lblFiltro.Location = new Point(290, 10);
            lblFiltro.Name = "lblFiltro";
            lblFiltro.Size = new Size(63, 20);
            lblFiltro.TabIndex = 2;
            lblFiltro.Text = "Periodo:";
            // 
            // cboFiltro
            // 
            cboFiltro.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFiltro.Location = new Point(359, 7);
            cboFiltro.Name = "cboFiltro";
            cboFiltro.Size = new Size(130, 28);
            cboFiltro.TabIndex = 3;
            // 
            // tabDispositivi
            // 
            tabDispositivi.Controls.Add(dgvDispositivi);
            tabDispositivi.Controls.Add(panelDispositivi);
            tabDispositivi.Location = new Point(4, 29);
            tabDispositivi.Name = "tabDispositivi";
            tabDispositivi.Padding = new Padding(5);
            tabDispositivi.Size = new Size(874, 520);
            tabDispositivi.TabIndex = 1;
            tabDispositivi.Text = "Dispositivi";
            // 
            // dgvDispositivi
            // 
            dgvDispositivi.AllowUserToAddRows = false;
            dgvDispositivi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDispositivi.BackgroundColor = SystemColors.Control;
            dgvDispositivi.ColumnHeadersHeight = 29;
            dgvDispositivi.Dock = DockStyle.Fill;
            dgvDispositivi.Location = new Point(5, 5);
            dgvDispositivi.Name = "dgvDispositivi";
            dgvDispositivi.ReadOnly = true;
            dgvDispositivi.RowHeadersVisible = false;
            dgvDispositivi.RowHeadersWidth = 51;
            dgvDispositivi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDispositivi.Size = new Size(864, 460);
            dgvDispositivi.TabIndex = 0;
            // 
            // panelDispositivi
            // 
            panelDispositivi.BackColor = Color.WhiteSmoke;
            panelDispositivi.Controls.Add(lblNomeDispositivo);
            panelDispositivi.Controls.Add(txtNomeDispositivo);
            panelDispositivi.Controls.Add(lblPosizione);
            panelDispositivi.Controls.Add(txtPosizione);
            panelDispositivi.Controls.Add(lblUtenteDispositivo);
            panelDispositivi.Controls.Add(cboUtenteDispositivo);
            panelDispositivi.Controls.Add(btnSalvaDispositivo);
            panelDispositivi.Controls.Add(btnEliminaDispositivo);
            panelDispositivi.Dock = DockStyle.Bottom;
            panelDispositivi.Location = new Point(5, 465);
            panelDispositivi.Name = "panelDispositivi";
            panelDispositivi.Size = new Size(864, 50);
            panelDispositivi.TabIndex = 1;
            // 
            // lblNomeDispositivo
            // 
            lblNomeDispositivo.AutoSize = true;
            lblNomeDispositivo.Location = new Point(3, 12);
            lblNomeDispositivo.Name = "lblNomeDispositivo";
            lblNomeDispositivo.Size = new Size(53, 20);
            lblNomeDispositivo.TabIndex = 0;
            lblNomeDispositivo.Text = "Nome:";
            // 
            // txtNomeDispositivo
            // 
            txtNomeDispositivo.Location = new Point(59, 12);
            txtNomeDispositivo.Name = "txtNomeDispositivo";
            txtNomeDispositivo.Size = new Size(150, 27);
            txtNomeDispositivo.TabIndex = 1;
            // 
            // lblPosizione
            // 
            lblPosizione.AutoSize = true;
            lblPosizione.Location = new Point(208, 12);
            lblPosizione.Name = "lblPosizione";
            lblPosizione.Size = new Size(74, 20);
            lblPosizione.TabIndex = 2;
            lblPosizione.Text = "Posizione:";
            // 
            // txtPosizione
            // 
            txtPosizione.Location = new Point(288, 12);
            txtPosizione.Name = "txtPosizione";
            txtPosizione.Size = new Size(120, 27);
            txtPosizione.TabIndex = 3;
            // 
            // lblUtenteDispositivo
            // 
            lblUtenteDispositivo.AutoSize = true;
            lblUtenteDispositivo.Location = new Point(414, 12);
            lblUtenteDispositivo.Name = "lblUtenteDispositivo";
            lblUtenteDispositivo.Size = new Size(56, 20);
            lblUtenteDispositivo.TabIndex = 4;
            lblUtenteDispositivo.Text = "Utente:";
            // 
            // cboUtenteDispositivo
            // 
            cboUtenteDispositivo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboUtenteDispositivo.Location = new Point(476, 12);
            cboUtenteDispositivo.Name = "cboUtenteDispositivo";
            cboUtenteDispositivo.Size = new Size(150, 28);
            cboUtenteDispositivo.TabIndex = 5;
            // 
            // btnSalvaDispositivo
            // 
            btnSalvaDispositivo.BackColor = Color.MediumSeaGreen;
            btnSalvaDispositivo.FlatStyle = FlatStyle.Flat;
            btnSalvaDispositivo.ForeColor = Color.White;
            btnSalvaDispositivo.Location = new Point(646, 12);
            btnSalvaDispositivo.Name = "btnSalvaDispositivo";
            btnSalvaDispositivo.Size = new Size(70, 30);
            btnSalvaDispositivo.TabIndex = 6;
            btnSalvaDispositivo.Text = "Salva";
            btnSalvaDispositivo.UseVisualStyleBackColor = false;
            btnSalvaDispositivo.Click += btnSalvaDispositivo_Click;
            // 
            // btnEliminaDispositivo
            // 
            btnEliminaDispositivo.BackColor = Color.Tomato;
            btnEliminaDispositivo.FlatStyle = FlatStyle.Flat;
            btnEliminaDispositivo.ForeColor = Color.White;
            btnEliminaDispositivo.Location = new Point(722, 12);
            btnEliminaDispositivo.Name = "btnEliminaDispositivo";
            btnEliminaDispositivo.Size = new Size(78, 30);
            btnEliminaDispositivo.TabIndex = 7;
            btnEliminaDispositivo.Text = "Elimina";
            btnEliminaDispositivo.UseVisualStyleBackColor = false;
            btnEliminaDispositivo.Click += btnEliminaDispositivo_Click;
            // 
            // tabUtenti
            // 
            tabUtenti.Controls.Add(dgvUtenti);
            tabUtenti.Controls.Add(panelUtenti);
            tabUtenti.Location = new Point(4, 29);
            tabUtenti.Name = "tabUtenti";
            tabUtenti.Padding = new Padding(5);
            tabUtenti.Size = new Size(874, 520);
            tabUtenti.TabIndex = 2;
            tabUtenti.Text = "Utenti";
            // 
            // dgvUtenti
            // 
            dgvUtenti.AllowUserToAddRows = false;
            dgvUtenti.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUtenti.BackgroundColor = SystemColors.Control;
            dgvUtenti.ColumnHeadersHeight = 29;
            dgvUtenti.Dock = DockStyle.Fill;
            dgvUtenti.Location = new Point(5, 5);
            dgvUtenti.Name = "dgvUtenti";
            dgvUtenti.ReadOnly = true;
            dgvUtenti.RowHeadersVisible = false;
            dgvUtenti.RowHeadersWidth = 51;
            dgvUtenti.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUtenti.Size = new Size(864, 460);
            dgvUtenti.TabIndex = 0;
            // 
            // panelUtenti
            // 
            panelUtenti.BackColor = Color.WhiteSmoke;
            panelUtenti.Controls.Add(lblNome);
            panelUtenti.Controls.Add(txtNome);
            panelUtenti.Controls.Add(lblCognome);
            panelUtenti.Controls.Add(txtCognome);
            panelUtenti.Controls.Add(lblEmail);
            panelUtenti.Controls.Add(txtEmail);
            panelUtenti.Controls.Add(btnSalvaUtente);
            panelUtenti.Controls.Add(btnEliminaUtente);
            panelUtenti.Dock = DockStyle.Bottom;
            panelUtenti.Location = new Point(5, 465);
            panelUtenti.Name = "panelUtenti";
            panelUtenti.Size = new Size(864, 50);
            panelUtenti.TabIndex = 1;
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Location = new Point(3, 15);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(53, 20);
            lblNome.TabIndex = 0;
            lblNome.Text = "Nome:";
            // 
            // txtNome
            // 
            txtNome.Location = new Point(57, 9);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(130, 27);
            txtNome.TabIndex = 1;
            // 
            // lblCognome
            // 
            lblCognome.AutoSize = true;
            lblCognome.Location = new Point(185, 12);
            lblCognome.Name = "lblCognome";
            lblCognome.Size = new Size(77, 20);
            lblCognome.TabIndex = 2;
            lblCognome.Text = "Cognome:";
            // 
            // txtCognome
            // 
            txtCognome.Location = new Point(268, 9);
            txtCognome.Name = "txtCognome";
            txtCognome.Size = new Size(130, 27);
            txtCognome.TabIndex = 3;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(405, 12);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(49, 20);
            lblEmail.TabIndex = 4;
            lblEmail.Text = "Email:";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(460, 12);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(180, 27);
            txtEmail.TabIndex = 5;
            // 
            // btnSalvaUtente
            // 
            btnSalvaUtente.BackColor = Color.MediumSeaGreen;
            btnSalvaUtente.FlatStyle = FlatStyle.Flat;
            btnSalvaUtente.ForeColor = Color.White;
            btnSalvaUtente.Location = new Point(646, 12);
            btnSalvaUtente.Name = "btnSalvaUtente";
            btnSalvaUtente.Size = new Size(74, 29);
            btnSalvaUtente.TabIndex = 6;
            btnSalvaUtente.Text = "Salva";
            btnSalvaUtente.UseVisualStyleBackColor = false;
            btnSalvaUtente.Click += btnSalvaUtente_Click;
            // 
            // btnEliminaUtente
            // 
            btnEliminaUtente.BackColor = Color.Tomato;
            btnEliminaUtente.FlatStyle = FlatStyle.Flat;
            btnEliminaUtente.ForeColor = Color.White;
            btnEliminaUtente.Location = new Point(726, 12);
            btnEliminaUtente.Name = "btnEliminaUtente";
            btnEliminaUtente.Size = new Size(75, 29);
            btnEliminaUtente.TabIndex = 7;
            btnEliminaUtente.Text = "Elimina";
            btnEliminaUtente.UseVisualStyleBackColor = false;
            btnEliminaUtente.Click += btnEliminaUtente_Click;
            // 
            // tabSensori
            // 
            tabSensori.Controls.Add(dgvSensori);
            tabSensori.Controls.Add(panelSensori);
            tabSensori.Location = new Point(4, 29);
            tabSensori.Name = "tabSensori";
            tabSensori.Padding = new Padding(5);
            tabSensori.Size = new Size(874, 520);
            tabSensori.TabIndex = 3;
            tabSensori.Text = "Sensori";
            // 
            // dgvSensori
            // 
            dgvSensori.AllowUserToAddRows = false;
            dgvSensori.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSensori.BackgroundColor = SystemColors.Control;
            dgvSensori.ColumnHeadersHeight = 29;
            dgvSensori.Dock = DockStyle.Fill;
            dgvSensori.Location = new Point(5, 5);
            dgvSensori.Name = "dgvSensori";
            dgvSensori.ReadOnly = true;
            dgvSensori.RowHeadersVisible = false;
            dgvSensori.RowHeadersWidth = 51;
            dgvSensori.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSensori.Size = new Size(864, 460);
            dgvSensori.TabIndex = 0;
            // 
            // panelSensori
            // 
            panelSensori.BackColor = Color.WhiteSmoke;
            panelSensori.Controls.Add(lblDispositivoSensore);
            panelSensori.Controls.Add(cboDispositivoSensore);
            panelSensori.Controls.Add(lblTipoSensore);
            panelSensori.Controls.Add(cboTipoSensore);
            panelSensori.Controls.Add(btnSalvaSensore);
            panelSensori.Controls.Add(btnEliminaSensore);
            panelSensori.Dock = DockStyle.Bottom;
            panelSensori.Location = new Point(5, 465);
            panelSensori.Name = "panelSensori";
            panelSensori.Size = new Size(864, 50);
            panelSensori.TabIndex = 1;
            // 
            // lblDispositivoSensore
            // 
            lblDispositivoSensore.AutoSize = true;
            lblDispositivoSensore.Location = new Point(5, 15);
            lblDispositivoSensore.Name = "lblDispositivoSensore";
            lblDispositivoSensore.Size = new Size(75, 20);
            lblDispositivoSensore.TabIndex = 0;
            lblDispositivoSensore.Text = "Macchina:";
            // 
            // cboDispositivoSensore
            // 
            cboDispositivoSensore.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDispositivoSensore.Location = new Point(86, 12);
            cboDispositivoSensore.Name = "cboDispositivoSensore";
            cboDispositivoSensore.Size = new Size(180, 28);
            cboDispositivoSensore.TabIndex = 1;
            // 
            // lblTipoSensore
            // 
            lblTipoSensore.AutoSize = true;
            lblTipoSensore.Location = new Point(264, 15);
            lblTipoSensore.Name = "lblTipoSensore";
            lblTipoSensore.Size = new Size(98, 20);
            lblTipoSensore.TabIndex = 2;
            lblTipoSensore.Text = "Tipo Sensore:";
            // 
            // cboTipoSensore
            // 
            cboTipoSensore.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTipoSensore.Location = new Point(368, 12);
            cboTipoSensore.Name = "cboTipoSensore";
            cboTipoSensore.Size = new Size(180, 28);
            cboTipoSensore.TabIndex = 3;
            // 
            // btnSalvaSensore
            // 
            btnSalvaSensore.BackColor = Color.MediumSeaGreen;
            btnSalvaSensore.FlatStyle = FlatStyle.Flat;
            btnSalvaSensore.ForeColor = Color.White;
            btnSalvaSensore.Location = new Point(554, 10);
            btnSalvaSensore.Name = "btnSalvaSensore";
            btnSalvaSensore.Size = new Size(74, 30);
            btnSalvaSensore.TabIndex = 4;
            btnSalvaSensore.Text = "Salva";
            btnSalvaSensore.UseVisualStyleBackColor = false;
            btnSalvaSensore.Click += btnSalvaSensore_Click;
            // 
            // btnEliminaSensore
            // 
            btnEliminaSensore.BackColor = Color.Tomato;
            btnEliminaSensore.FlatStyle = FlatStyle.Flat;
            btnEliminaSensore.ForeColor = Color.White;
            btnEliminaSensore.Location = new Point(634, 10);
            btnEliminaSensore.Name = "btnEliminaSensore";
            btnEliminaSensore.Size = new Size(71, 30);
            btnEliminaSensore.TabIndex = 5;
            btnEliminaSensore.Text = "Elimina";
            btnEliminaSensore.UseVisualStyleBackColor = false;
            btnEliminaSensore.Click += btnEliminaSensore_Click;
            // 
            // timerAggiornamento
            // 
            timerAggiornamento.Tick += timerAggiornamento_Tick;
            // 
            // Form1
            // 
            ClientSize = new Size(882, 553);
            Controls.Add(tabControl);
            MinimumSize = new Size(800, 500);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Nasone - Monitor IoT";
            Load += Form1_Load;
            tabControl.ResumeLayout(false);
            tabLetture.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvLetture).EndInit();
            panelLettureTop.ResumeLayout(false);
            panelLettureTop.PerformLayout();
            tabDispositivi.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDispositivi).EndInit();
            panelDispositivi.ResumeLayout(false);
            panelDispositivi.PerformLayout();
            tabUtenti.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvUtenti).EndInit();
            panelUtenti.ResumeLayout(false);
            panelUtenti.PerformLayout();
            tabSensori.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvSensori).EndInit();
            panelSensori.ResumeLayout(false);
            panelSensori.PerformLayout();
            ResumeLayout(false);
        }

        // ── Control declarations ───────────────────────────────────
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabLetture;
        private System.Windows.Forms.TabPage tabDispositivi;
        private System.Windows.Forms.TabPage tabUtenti;
        private System.Windows.Forms.TabPage tabSensori;

        private System.Windows.Forms.Panel panelLettureTop;
        private System.Windows.Forms.Label lblDispositivo;
        private System.Windows.Forms.ComboBox cboDispositivo;
        private System.Windows.Forms.Label lblFiltro;
        private System.Windows.Forms.ComboBox cboFiltro;
        private System.Windows.Forms.DataGridView dgvLetture;
        private System.Windows.Forms.Timer timerAggiornamento;

        private System.Windows.Forms.DataGridView dgvDispositivi;
        private System.Windows.Forms.Panel panelDispositivi;
        private System.Windows.Forms.Label lblNomeDispositivo;
        private System.Windows.Forms.TextBox txtNomeDispositivo;
        private System.Windows.Forms.Label lblPosizione;
        private System.Windows.Forms.TextBox txtPosizione;
        private System.Windows.Forms.Label lblUtenteDispositivo;
        private System.Windows.Forms.ComboBox cboUtenteDispositivo;
        private System.Windows.Forms.Button btnSalvaDispositivo;
        private System.Windows.Forms.Button btnEliminaDispositivo;

        private System.Windows.Forms.DataGridView dgvUtenti;
        private System.Windows.Forms.Panel panelUtenti;
        private System.Windows.Forms.Label lblNome;
        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.Label lblCognome;
        private System.Windows.Forms.TextBox txtCognome;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Button btnSalvaUtente;
        private System.Windows.Forms.Button btnEliminaUtente;

        private System.Windows.Forms.DataGridView dgvSensori;
        private System.Windows.Forms.Panel panelSensori;
        private System.Windows.Forms.Label lblDispositivoSensore;
        private System.Windows.Forms.ComboBox cboDispositivoSensore;
        private System.Windows.Forms.Label lblTipoSensore;
        private System.Windows.Forms.ComboBox cboTipoSensore;
        private System.Windows.Forms.Button btnSalvaSensore;
        private System.Windows.Forms.Button btnEliminaSensore;
    }
}
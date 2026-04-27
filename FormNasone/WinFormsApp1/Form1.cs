using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private readonly string _connString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\bassos\\Downloads\\Progetto-NasoV0.1-20260427T110820Z-3-001\\Progetto-NasoV0.1\\Database\\DataBaseNas.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=True";
        private static Random rnd = new Random();

        public Form1()
        {
            InitializeComponent();
        }

        // ==================== GENERA ID ====================

        private string GeneraId(string prefisso)
        {
            int numero = rnd.Next(100, 1000);
            return $"{prefisso}{numero}";
        }

        private bool IdEsiste(SqlConnection conn, string tabella, string id)
        {
            string sql = $"SELECT COUNT(*) FROM {tabella} WHERE Id = @id";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            return (int)cmd.ExecuteScalar() > 0;
        }

        private string GeneraIdUnico(SqlConnection conn, string tabella, string prefisso)
        {
            string id;
            do { id = GeneraId(prefisso); }
            while (IdEsiste(conn, tabella, id));
            return id;
        }

        // ==================== FORM LOAD ====================

        private void Form1_Load(object sender, EventArgs e)
        {
            // Tab Letture
            cboFiltro.Items.AddRange(new string[] { "Tempo reale", "Settimana" });
            cboFiltro.SelectedIndex = 0;
            cboFiltro.SelectedIndexChanged += (s, ev) => CaricaLetture();
            cboDispositivo.SelectedIndexChanged += (s, ev) => CaricaLetture();

            // Timer
            timerAggiornamento.Interval = 3000;
            timerAggiornamento.Start();

            // Carica tutto
            CaricaUtenti();
            CaricaDispositivi();
            CaricaSensori();
            CaricaTipiSensore();
        }

        // ==================== TAB LETTURE ====================

        private void CaricaLetture()
        {
            if (cboDispositivo.SelectedValue == null) return;

            try
            {
                string idDispositivo = cboDispositivo.SelectedValue.ToString();

                string filtroSql = cboFiltro.SelectedIndex == 0
                    ? "AND l.Timestamp >= DATEADD(MINUTE, -5, GETDATE())"
                    : "AND l.Timestamp >= DATEADD(DAY, -7, GETDATE())";

                string sql = $@"SELECT 
                    l.Timestamp,
                    d.Nome AS Dispositivo,
                    t.Nome AS Sensore,
                    t.Unita,
                    l.Valore
                FROM Letture l
                JOIN Sensori s     ON l.IdSensore     = s.Id
                JOIN Dispositivi d ON s.IdDispositivo = d.Id
                JOIN TipiSensore t ON s.IdTipoSensore = t.Id
                WHERE d.Id = @idDispositivo
                {filtroSql}
                ORDER BY l.Timestamp DESC";

                using var conn = new SqlConnection(_connString);
                conn.Open();
                using var adapter = new SqlDataAdapter(sql, conn);
                adapter.SelectCommand.Parameters.AddWithValue("@idDispositivo", idDispositivo);
                var table = new DataTable();
                adapter.Fill(table);
                dgvLetture.DataSource = table;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Errore Letture: {ex.Message}");
            }
        }

        private void timerAggiornamento_Tick(object sender, EventArgs e)
        {
            CaricaLetture();
        }

        // ==================== TAB DISPOSITIVI ====================

        private void CaricaDispositivi()
        {
            try
            {
                using var conn = new SqlConnection(_connString);
                conn.Open();

                // Griglia
                string sql = @"SELECT d.Id, d.Nome, d.Posizione, d.Latitudine, d.Longitudine,
                                      u.Nome + ' ' + u.Cognome AS Utente, d.DataCreazione
                               FROM Dispositivi d
                               JOIN Utenti u ON d.IdUtente = u.Id";
                using var adapter = new SqlDataAdapter(sql, conn);
                var table = new DataTable();
                adapter.Fill(table);
                dgvDispositivi.DataSource = table;

                // ComboBox tab Letture
                var cboTable = new DataTable();
                new SqlDataAdapter("SELECT Id, Nome FROM Dispositivi", conn).Fill(cboTable);
                cboDispositivo.DisplayMember = "Nome";
                cboDispositivo.ValueMember = "Id";
                cboDispositivo.DataSource = cboTable;

                // ComboBox tab Sensori
                var cboTable2 = new DataTable();
                new SqlDataAdapter("SELECT Id, Nome FROM Dispositivi", conn).Fill(cboTable2);
                cboDispositivoSensore.DisplayMember = "Nome";
                cboDispositivoSensore.ValueMember = "Id";
                cboDispositivoSensore.DataSource = cboTable2;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Errore Dispositivi: {ex.Message}");
            }
        }

        private void btnSalvaDispositivo_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNomeDispositivo.Text))
            {
                MessageBox.Show("Inserisci il nome del dispositivo.");
                return;
            }
            if (cboUtenteDispositivo.SelectedValue == null)
            {
                MessageBox.Show("Seleziona un utente.");
                return;
            }

            try
            {
                using var conn = new SqlConnection(_connString);
                conn.Open();

                string id = GeneraIdUnico(conn, "Dispositivi", "MAC");

                string sql = @"INSERT INTO Dispositivi (Id, Nome, Posizione, IdUtente)
                               VALUES (@id, @nome, @posizione, @idUtente)";
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@nome", txtNomeDispositivo.Text.Trim());
                cmd.Parameters.AddWithValue("@posizione", txtPosizione.Text.Trim());
                cmd.Parameters.AddWithValue("@idUtente", cboUtenteDispositivo.SelectedValue.ToString());
                cmd.ExecuteNonQuery();
                MessageBox.Show($"Dispositivo aggiunto con ID: {id}");
                txtNomeDispositivo.Clear();
                txtPosizione.Clear();
                CaricaDispositivi();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Errore: {ex.Message}");
            }
        }

        private void btnEliminaDispositivo_Click(object sender, EventArgs e)
        {
            if (dgvDispositivi.SelectedRows.Count == 0) return;

            string id = dgvDispositivi.SelectedRows[0].Cells["Id"].Value.ToString();

            if (MessageBox.Show("Sei sicuro di voler eliminare questo dispositivo?", "Elimina",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    using var conn = new SqlConnection(_connString);
                    conn.Open();
                    using var cmd = new SqlCommand("DELETE FROM Dispositivi WHERE Id = @id", conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                    CaricaDispositivi();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Errore: {ex.Message}");
                }
            }
        }

        // ==================== TAB UTENTI ====================

        private void CaricaUtenti()
        {
            try
            {
                using var conn = new SqlConnection(_connString);
                conn.Open();

                // Griglia
                using var adapter = new SqlDataAdapter("SELECT * FROM Utenti", conn);
                var table = new DataTable();
                adapter.Fill(table);
                dgvUtenti.DataSource = table;

                // ComboBox tab Dispositivi
                var cboTable = new DataTable();
                new SqlDataAdapter("SELECT Id, Nome + ' ' + Cognome AS NomeCompleto FROM Utenti", conn).Fill(cboTable);
                cboUtenteDispositivo.DisplayMember = "NomeCompleto";
                cboUtenteDispositivo.ValueMember = "Id";
                cboUtenteDispositivo.DataSource = cboTable;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Errore Utenti: {ex.Message}");
            }
        }

        private void btnSalvaUtente_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text) ||
                string.IsNullOrWhiteSpace(txtCognome.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Compila tutti i campi.");
                return;
            }

            try
            {
                using var conn = new SqlConnection(_connString);
                conn.Open();

                string id = GeneraIdUnico(conn, "Utenti", "UTE");

                string sql = @"INSERT INTO Utenti (Id, Nome, Cognome, Email)
                               VALUES (@id, @nome, @cognome, @email)";
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@nome", txtNome.Text.Trim());
                cmd.Parameters.AddWithValue("@cognome", txtCognome.Text.Trim());
                cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                cmd.ExecuteNonQuery();

                MessageBox.Show($"Utente aggiunto con ID: {id}");
                txtNome.Clear();
                txtCognome.Clear();
                txtEmail.Clear();
                CaricaUtenti();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Errore: {ex.Message}");
            }
        }

        private void btnEliminaUtente_Click(object sender, EventArgs e)
        {
            if (dgvUtenti.SelectedRows.Count == 0) return;

            string id = dgvUtenti.SelectedRows[0].Cells["Id"].Value.ToString();

            if (MessageBox.Show("Sei sicuro di voler eliminare questo utente?", "Elimina",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    using var conn = new SqlConnection(_connString);
                    conn.Open();
                    using var cmd = new SqlCommand("DELETE FROM Utenti WHERE Id = @id", conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                    CaricaUtenti();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Errore: {ex.Message}");
                }
            }
        }

        // ==================== TAB SENSORI ====================

        private void CaricaSensori()
        {
            try
            {
                using var conn = new SqlConnection(_connString);
                conn.Open();

                string sql = @"SELECT s.Id, d.Nome AS Dispositivo, t.Nome AS TipoSensore, 
                                      t.Unita, s.DataAggiunta
                               FROM Sensori s
                               JOIN Dispositivi d  ON s.IdDispositivo  = d.Id
                               JOIN TipiSensore t  ON s.IdTipoSensore  = t.Id";
                using var adapter = new SqlDataAdapter(sql, conn);
                var table = new DataTable();
                adapter.Fill(table);
                dgvSensori.DataSource = table;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Errore Sensori: {ex.Message}");
            }
        }

        private void CaricaTipiSensore()
        {
            try
            {
                using var conn = new SqlConnection(_connString);
                conn.Open();

                var table = new DataTable();
                new SqlDataAdapter("SELECT Id, Nome FROM TipiSensore", conn).Fill(table);
                cboTipoSensore.DisplayMember = "Nome";
                cboTipoSensore.ValueMember = "Id";
                cboTipoSensore.DataSource = table;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Errore TipiSensore: {ex.Message}");
            }
        }

        private void btnSalvaSensore_Click(object sender, EventArgs e)
        {
            if (cboDispositivoSensore.SelectedValue == null || cboTipoSensore.SelectedValue == null)
            {
                MessageBox.Show("Seleziona dispositivo e tipo sensore.");
                return;
            }

            try
            {
                using var conn = new SqlConnection(_connString);
                conn.Open();

                string id = GeneraIdUnico(conn, "Sensori", "SEN");

                string sql = @"INSERT INTO Sensori (Id, IdDispositivo, IdTipoSensore)
                               VALUES (@id, @idDispositivo, @idTipoSensore)";
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@idDispositivo", cboDispositivoSensore.SelectedValue.ToString());
                cmd.Parameters.AddWithValue("@idTipoSensore", cboTipoSensore.SelectedValue);
                cmd.ExecuteNonQuery();

                MessageBox.Show($"Sensore aggiunto con ID: {id}");
                CaricaSensori();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Errore: {ex.Message}");
            }
        }

        private void btnEliminaSensore_Click(object sender, EventArgs e)
        {
            if (dgvSensori.SelectedRows.Count == 0) return;

            string id = dgvSensori.SelectedRows[0].Cells["Id"].Value.ToString();

            if (MessageBox.Show("Sei sicuro di voler eliminare questo sensore?", "Elimina",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    using var conn = new SqlConnection(_connString);
                    conn.Open();
                    using var cmd = new SqlCommand("DELETE FROM Sensori WHERE Id = @id", conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                    CaricaSensori();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Errore: {ex.Message}");
                }
            }
        }
    }
}
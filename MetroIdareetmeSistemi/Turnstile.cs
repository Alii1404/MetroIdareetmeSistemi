using Microsoft.Data.SqlClient;
using System.Data;

namespace MetroIdareetmeSistemi
{
    public class Turnstile : Panel
    {
        string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=MetroDB;Integrated Security=True;TrustServerCertificate=True";

        Color dark = Color.FromArgb(11, 20, 38);
        Color panelColor = Color.FromArgb(27, 41, 64);
        Color blue = Color.FromArgb(37, 99, 235);

        ComboBox cmbCards = new ComboBox();
        ComboBox cmbStations = new ComboBox();

        Label lblCardNumber = new Label();
        Label lblBalance = new Label();
        Label lblCardStatus = new Label();

        Label lblGateStatus = new Label();
        Label lblResult = new Label();

        Label lblTodayCount = new Label();
        Label lblTodayIncome = new Label();

        Panel gateLeft = new Panel();
        Panel gateRight = new Panel();

        Panel lightLeft = new Panel();
        Panel lightRight = new Panel();

        Button btnScan = new Button();

        DataGridView dgvTrips = new DataGridView();

        System.Windows.Forms.Timer timer =
            new System.Windows.Forms.Timer();

        decimal fare = 0.60M;

        int gateWidth = 110;
        int phase = 0;
        int waitTicks = 0;

        public Turnstile()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = dark;
            this.ForeColor = Color.White;
            this.AutoScroll = true;

            DesignTurnstile();

            timer.Interval = 30;
            timer.Tick += Timer_Tick;

            LoadCards();
            LoadStations();
            LoadCardInfo();
            LoadTrips();
            LoadStatistics();
        }

        // TURNIKETIN ESAS DIZAYNI
        private void DesignTurnstile()
        {
            // Sol kart paneli
            Panel cardPanel = new Panel();

            cardPanel.Location = new Point(25, 25);
            cardPanel.Size = new Size(410, 350);
            cardPanel.BackColor = panelColor;

            CreateLabel(
                cardPanel, "Metro kartını seçin", 20, 15);

            DesignComboBox(
                cmbCards, cardPanel, 20, 45, 370);

            CreateLabel(
                cardPanel, "Stansiyanı seçin", 20, 90);

            DesignComboBox(
                cmbStations, cardPanel, 20, 120, 370);

            // Virtual kart
            Panel virtualCard = new Panel();

            virtualCard.Location = new Point(20, 170);
            virtualCard.Size = new Size(370, 105);
            virtualCard.BackColor =
                Color.FromArgb(29, 59, 96);

            lblCardNumber.Text = "Kart seçilməyib";

            lblCardNumber.Font = new Font(
                "Segoe UI", 15, FontStyle.Bold);

            lblCardNumber.Location = new Point(15, 10);
            lblCardNumber.AutoSize = true;

            virtualCard.Controls.Add(lblCardNumber);

            lblBalance.Text = "0.00 ₼";

            lblBalance.Font = new Font(
                "Segoe UI", 25, FontStyle.Bold);

            lblBalance.ForeColor = Color.LightGreen;
            lblBalance.Location = new Point(10, 45);
            lblBalance.AutoSize = true;

            virtualCard.Controls.Add(lblBalance);

            lblCardStatus.Text = "---";
            lblCardStatus.ForeColor = Color.Silver;
            lblCardStatus.Location = new Point(250, 65);
            lblCardStatus.AutoSize = true;

            virtualCard.Controls.Add(lblCardStatus);

            cardPanel.Controls.Add(virtualCard);

            // Kart oxut duymesi
            btnScan.Text =
                "Kartı oxut — " + fare.ToString("0.00") + " ₼";

            btnScan.Location = new Point(20, 290);
            btnScan.Size = new Size(370, 45);
            btnScan.BackColor = blue;
            btnScan.ForeColor = Color.White;

            btnScan.Font = new Font(
                "Segoe UI", 12, FontStyle.Bold);

            btnScan.FlatStyle = FlatStyle.Flat;
            btnScan.FlatAppearance.BorderSize = 0;
            btnScan.Cursor = Cursors.Hand;

            btnScan.Click += BtnScan_Click;

            cardPanel.Controls.Add(btnScan);

            this.Controls.Add(cardPanel);

            // Turniket paneli
            Panel gatePanel = new Panel();

            gatePanel.Location = new Point(455, 25);
            gatePanel.Size = new Size(470, 350);
            gatePanel.BackColor = panelColor;

            lblGateStatus.Text = "TURNİKET BAĞLIDIR";

            lblGateStatus.Font = new Font(
                "Segoe UI", 16, FontStyle.Bold);

            lblGateStatus.ForeColor = Color.LightCoral;
            lblGateStatus.Location = new Point(15, 10);
            lblGateStatus.Size = new Size(440, 45);

            lblGateStatus.TextAlign =
                ContentAlignment.MiddleCenter;

            gatePanel.Controls.Add(lblGateStatus);

            // Sol turniket govdesi
            Panel pillarLeft = new Panel();

            pillarLeft.Location = new Point(50, 75);
            pillarLeft.Size = new Size(70, 175);
            pillarLeft.BackColor = Color.SlateGray;

            gatePanel.Controls.Add(pillarLeft);

            // Sag turniket govdesi
            Panel pillarRight = new Panel();

            pillarRight.Location = new Point(340, 75);
            pillarRight.Size = new Size(70, 175);
            pillarRight.BackColor = Color.SlateGray;

            gatePanel.Controls.Add(pillarRight);

            // Sol qirmizi isiq
            lightLeft.Location = new Point(20, 15);
            lightLeft.Size = new Size(30, 30);
            lightLeft.BackColor = Color.Red;

            pillarLeft.Controls.Add(lightLeft);

            // Sag qirmizi isiq
            lightRight.Location = new Point(20, 15);
            lightRight.Size = new Size(30, 30);
            lightRight.BackColor = Color.Red;

            pillarRight.Controls.Add(lightRight);

            // Sol qapi
            gateLeft.Location = new Point(120, 140);
            gateLeft.Size = new Size(110, 65);
            gateLeft.BackColor = Color.LightSlateGray;
            gateLeft.BorderStyle = BorderStyle.FixedSingle;

            gatePanel.Controls.Add(gateLeft);

            // Sag qapi
            gateRight.Location = new Point(230, 140);
            gateRight.Size = new Size(110, 65);
            gateRight.BackColor = Color.LightSlateGray;
            gateRight.BorderStyle = BorderStyle.FixedSingle;

            gatePanel.Controls.Add(gateRight);

            lblResult.Text =
                "Kart oxudulmasını gözləyir";

            lblResult.ForeColor = Color.Silver;

            lblResult.Font = new Font(
                "Segoe UI", 12, FontStyle.Bold);

            lblResult.Location = new Point(15, 275);
            lblResult.Size = new Size(440, 60);

            lblResult.TextAlign =
                ContentAlignment.MiddleCenter;

            gatePanel.Controls.Add(lblResult);

            this.Controls.Add(gatePanel);

            // Statistik melumatlar
            Panel statsPanel = new Panel();

            statsPanel.Location = new Point(25, 395);
            statsPanel.Size = new Size(900, 80);
            statsPanel.BackColor = panelColor;

            lblTodayCount.Text = "Bugünkü keçid sayı: 0";

            lblTodayCount.Font = new Font(
                "Segoe UI", 14, FontStyle.Bold);

            lblTodayCount.ForeColor = Color.DeepSkyBlue;
            lblTodayCount.Location = new Point(20, 25);
            lblTodayCount.AutoSize = true;

            statsPanel.Controls.Add(lblTodayCount);

            lblTodayIncome.Text = "Bugünkü gəlir: 0.00 ₼";

            lblTodayIncome.Font = new Font(
                "Segoe UI", 14, FontStyle.Bold);

            lblTodayIncome.ForeColor = Color.LightGreen;
            lblTodayIncome.Location = new Point(460, 25);
            lblTodayIncome.AutoSize = true;

            statsPanel.Controls.Add(lblTodayIncome);

            this.Controls.Add(statsPanel);

            // Son kecidler
            CreateLabel(this, "Son metro keçidləri", 25, 495);

            dgvTrips.Location = new Point(25, 530);
            dgvTrips.Size = new Size(900, 300);

            DesignGrid();

            this.Controls.Add(dgvTrips);
        }

        // Label yaratmaq
        private void CreateLabel(
            Panel parent, string text, int x, int y)
        {
            Label lbl = new Label();

            lbl.Text = text;
            lbl.Location = new Point(x, y);
            lbl.ForeColor = Color.Silver;
            lbl.AutoSize = true;

            parent.Controls.Add(lbl);
        }

        // ComboBox dizayni
        private void DesignComboBox(
            ComboBox cmb, Panel parent,
            int x, int y, int width)
        {
            cmb.Location = new Point(x, y);
            cmb.Size = new Size(width, 35);
            cmb.BackColor = dark;
            cmb.ForeColor = Color.White;
            cmb.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb.BindingContext = new BindingContext();

            parent.Controls.Add(cmb);
        }

        // Cedvelin dizayni
        private void DesignGrid()
        {
            dgvTrips.BackgroundColor = panelColor;
            dgvTrips.BorderStyle = BorderStyle.None;

            dgvTrips.GridColor =
                Color.FromArgb(51, 65, 85);

            dgvTrips.ReadOnly = true;
            dgvTrips.AllowUserToAddRows = false;
            dgvTrips.AllowUserToDeleteRows = false;
            dgvTrips.RowHeadersVisible = false;
            dgvTrips.MultiSelect = false;

            dgvTrips.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvTrips.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvTrips.EnableHeadersVisualStyles = false;

            dgvTrips.ColumnHeadersDefaultCellStyle.BackColor =
                blue;

            dgvTrips.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvTrips.DefaultCellStyle.BackColor = panelColor;
            dgvTrips.DefaultCellStyle.ForeColor = Color.White;

            dgvTrips.DefaultCellStyle.SelectionBackColor =
                blue;

            dgvTrips.DefaultCellStyle.SelectionForeColor =
                Color.White;

            dgvTrips.ColumnHeadersHeight = 40;
            dgvTrips.RowTemplate.Height = 35;

            dgvTrips.BindingContext = new BindingContext();
            dgvTrips.AutoGenerateColumns = true;
        }

        // KARTLARIN SQL-DEN OXUNMASI
        private void LoadCards()
        {
            try
            {
                using SqlConnection con =
                    new SqlConnection(connectionString);

                SqlDataAdapter adapter =
                    new SqlDataAdapter(
                        "SELECT Id, CardNumber FROM MetroCards " +
                        "ORDER BY Id DESC", con);

                DataTable dt = new DataTable();

                adapter.Fill(dt);

                cmbCards.DisplayMember = "CardNumber";
                cmbCards.ValueMember = "Id";
                cmbCards.DataSource = dt;

                cmbCards.SelectedIndexChanged +=
                    CmbCards_SelectedIndexChanged;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // STANSIYALARIN SQL-DEN OXUNMASI
        private void LoadStations()
        {
            try
            {
                using SqlConnection con =
                    new SqlConnection(connectionString);

                string query =
                    "SELECT Stations.Id, " +
                    "Stations.Name + N' — ' + Lines.Name AS StationName " +
                    "FROM Stations " +
                    "INNER JOIN Lines ON Stations.LineId = Lines.Id " +
                    "WHERE Stations.Status = N'Aktiv' " +
                    "ORDER BY Stations.Id";

                SqlDataAdapter adapter =
                    new SqlDataAdapter(query, con);

                DataTable dt = new DataTable();

                adapter.Fill(dt);

                cmbStations.DisplayMember = "StationName";
                cmbStations.ValueMember = "Id";
                cmbStations.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Kart secimi deyisende
        private void CmbCards_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            LoadCardInfo();
        }

        // SECILMIS KARTIN MELUMATLARI
        private void LoadCardInfo()
        {
            lblCardNumber.Text = "Kart seçilməyib";
            lblBalance.Text = "0.00 ₼";
            lblCardStatus.Text = "---";
            lblCardStatus.ForeColor = Color.Silver;

            if (cmbCards.SelectedValue == null)
            {
                return;
            }

            try
            {
                using SqlConnection con =
                    new SqlConnection(connectionString);

                con.Open();

                string query =
                    "SELECT CardNumber, Balance, Status " +
                    "FROM MetroCards WHERE Id = @id";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@id", cmbCards.SelectedValue);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    lblCardNumber.Text =
                        reader["CardNumber"].ToString();

                    decimal balance =
                        Convert.ToDecimal(reader["Balance"]);

                    lblBalance.Text =
                        balance.ToString("0.00") + " ₼";

                    lblCardStatus.Text =
                        reader["Status"].ToString();

                    if (lblCardStatus.Text == "Aktiv")
                    {
                        lblCardStatus.ForeColor =
                            Color.LightGreen;
                    }
                    else
                    {
                        lblCardStatus.ForeColor =
                            Color.LightCoral;
                    }
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // KARTI OXUTMAQ VE GEDIS HAQQINI CIXMAQ
        private void BtnScan_Click(object sender, EventArgs e)
        {
            if (phase != 0)
            {
                return;
            }

            if (cmbCards.SelectedValue == null)
            {
                ShowError("Əvvəlcə metro kartı seçin!");
                return;
            }

            if (cmbStations.SelectedValue == null)
            {
                ShowError("Əvvəlcə stansiya seçin!");
                return;
            }

            int cardId =
                Convert.ToInt32(cmbCards.SelectedValue);

            int stationId =
                Convert.ToInt32(cmbStations.SelectedValue);

            try
            {
                using SqlConnection con =
                    new SqlConnection(connectionString);

                con.Open();

                using SqlTransaction transaction =
                    con.BeginTransaction();

                // Kartin balansini ve statusunu yoxlayiriq
                string checkQuery =
                    "SELECT Balance, Status FROM MetroCards " +
                    "WHERE Id = @id";

                SqlCommand checkCmd = new SqlCommand(
                    checkQuery, con, transaction);

                checkCmd.Parameters.AddWithValue(
                    "@id", cardId);

                SqlDataReader reader =
                    checkCmd.ExecuteReader();

                if (!reader.Read())
                {
                    reader.Close();
                    transaction.Rollback();

                    ShowError("Kart tapılmadı!");

                    return;
                }

                decimal balance =
                    Convert.ToDecimal(reader["Balance"]);

                string status =
                    reader["Status"].ToString();

                reader.Close();

                // Kart bloklanibsa kecid etmek olmaz
                if (status != "Aktiv")
                {
                    transaction.Rollback();

                    ShowError("Kart bloklanıb!");

                    return;
                }

                // Balans kifayet etmese kecid yoxdur
                if (balance < fare)
                {
                    transaction.Rollback();

                    ShowError("Balans kifayət etmir!");

                    return;
                }

                // Stansiyanin aktiv olmasini yoxlayiriq
                SqlCommand stationCmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Stations " +
                    "WHERE Id = @station AND Status = N'Aktiv'",
                    con, transaction);

                stationCmd.Parameters.AddWithValue(
                    "@station", stationId);

                int stationCount =
                    Convert.ToInt32(stationCmd.ExecuteScalar());

                if (stationCount == 0)
                {
                    transaction.Rollback();

                    ShowError("Stansiya aktiv deyil!");

                    return;
                }

                // Gedis haqqini balansdan cixiriq
                string updateQuery =
                    "UPDATE MetroCards " +
                    "SET Balance = Balance - @fare " +
                    "WHERE Id = @id " +
                    "AND Balance >= @fare " +
                    "AND Status = N'Aktiv'";

                SqlCommand updateCmd = new SqlCommand(
                    updateQuery, con, transaction);

                updateCmd.Parameters.AddWithValue(
                    "@fare", fare);

                updateCmd.Parameters.AddWithValue(
                    "@id", cardId);

                int result =
                    updateCmd.ExecuteNonQuery();

                if (result == 0)
                {
                    transaction.Rollback();

                    ShowError("Keçid mümkün deyil!");

                    return;
                }

                // Gedisin tarixcesini saxlayiriq
                string insertQuery =
                    "INSERT INTO [Transactions] " +
                    "(CardId, StationId, Amount, TransactionType) " +
                    "VALUES (@card, @station, @amount, N'Gediş')";

                SqlCommand insertCmd = new SqlCommand(
                    insertQuery, con, transaction);

                insertCmd.Parameters.AddWithValue(
                    "@card", cardId);

                insertCmd.Parameters.AddWithValue(
                    "@station", stationId);

                insertCmd.Parameters.AddWithValue(
                    "@amount", fare);

                insertCmd.ExecuteNonQuery();

                // Emeliyyati tesdiq edirik
                transaction.Commit();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
                return;
            }

            // Melumatlari yenileyirik
            LoadCardInfo();
            LoadTrips();
            LoadStatistics();

            // Turniketi aciriq
            OpenGate();
        }

        // Xeta bildirisleri
        private void ShowError(string message)
        {
            lblResult.Text = message;
            lblResult.ForeColor = Color.LightCoral;

            lblGateStatus.Text = "KEÇİDƏ İCAZƏ YOXDUR";
            lblGateStatus.ForeColor = Color.LightCoral;

            lightLeft.BackColor = Color.Red;
            lightRight.BackColor = Color.Red;
        }

        // TURNIKETIN ACILMASI
        private void OpenGate()
        {
            lblResult.Text =
                "Keçid uğurludur! " +
                fare.ToString("0.00") + " ₼ çıxıldı.";

            lblResult.ForeColor = Color.LightGreen;

            lblGateStatus.Text = "TURNİKET AÇILIR";
            lblGateStatus.ForeColor = Color.LightGreen;

            lightLeft.BackColor = Color.LimeGreen;
            lightRight.BackColor = Color.LimeGreen;

            gateLeft.BackColor = Color.SeaGreen;
            gateRight.BackColor = Color.SeaGreen;

            btnScan.Enabled = false;
            cmbCards.Enabled = false;
            cmbStations.Enabled = false;

            phase = 1;
            waitTicks = 0;

            timer.Start();
        }

        // TURNIKETIN ANIMASIYASI
        private void Timer_Tick(object sender, EventArgs e)
        {
            // Qapilar acilir
            if (phase == 1)
            {
                gateWidth -= 5;

                if (gateWidth <= 10)
                {
                    gateWidth = 10;

                    phase = 2;

                    lblGateStatus.Text = "TURNİKET AÇIQDIR";
                }
            }

            // Qapilar bir muddet aciq qalir
            else if (phase == 2)
            {
                waitTicks++;

                if (waitTicks >= 60)
                {
                    phase = 3;

                    lblGateStatus.Text = "TURNİKET BAĞLANIR";
                }
            }

            // Qapilar baglanir
            else if (phase == 3)
            {
                gateWidth += 5;

                if (gateWidth >= 110)
                {
                    gateWidth = 110;

                    CloseGate();
                }
            }

            // Qapilarin olcusunu deyisirik
            gateLeft.Width = gateWidth;

            gateRight.Width = gateWidth;

            gateRight.Left = 340 - gateWidth;
        }

        // TURNIKETIN BAGLANMASI
        private void CloseGate()
        {
            timer.Stop();

            phase = 0;
            waitTicks = 0;

            lblGateStatus.Text = "TURNİKET BAĞLIDIR";
            lblGateStatus.ForeColor = Color.LightCoral;

            lightLeft.BackColor = Color.Red;
            lightRight.BackColor = Color.Red;

            gateLeft.BackColor = Color.LightSlateGray;
            gateRight.BackColor = Color.LightSlateGray;

            btnScan.Enabled = true;
            cmbCards.Enabled = true;
            cmbStations.Enabled = true;
        }

        // SON GEDISLERIN SQL-DEN OXUNMASI
        private void LoadTrips()
        {
            try
            {
                using SqlConnection con =
                    new SqlConnection(connectionString);

                string query =
                    "SELECT TOP 20 MetroCards.CardNumber, " +
                    "Stations.Name AS StationName, " +
                    "[Transactions].Amount, " +
                    "[Transactions].TransactionDate " +
                    "FROM [Transactions] " +
                    "INNER JOIN MetroCards " +
                    "ON [Transactions].CardId = MetroCards.Id " +
                    "LEFT JOIN Stations " +
                    "ON [Transactions].StationId = Stations.Id " +
                    "WHERE [Transactions].TransactionType = N'Gediş' " +
                    "ORDER BY [Transactions].Id DESC";

                SqlDataAdapter adapter =
                    new SqlDataAdapter(query, con);

                DataTable dt = new DataTable();

                adapter.Fill(dt);

                dgvTrips.DataSource = dt;

                dgvTrips.Columns["CardNumber"].HeaderText =
                    "Kart nömrəsi";

                dgvTrips.Columns["StationName"].HeaderText =
                    "Stansiya";

                dgvTrips.Columns["Amount"].HeaderText =
                    "Məbləğ (₼)";

                dgvTrips.Columns["TransactionDate"].HeaderText =
                    "Tarix və saat";

                dgvTrips.Columns["Amount"]
                    .DefaultCellStyle.Format = "0.00";

                dgvTrips.Columns["TransactionDate"]
                    .DefaultCellStyle.Format = "dd.MM.yyyy HH:mm:ss";

                dgvTrips.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // BUGUNKU STATISTIK MELUMATLAR
        private void LoadStatistics()
        {
            try
            {
                using SqlConnection con =
                    new SqlConnection(connectionString);

                con.Open();

                string query =
                    "SELECT COUNT(*) AS TripCount, " +
                    "ISNULL(SUM(Amount), 0) AS Income " +
                    "FROM [Transactions] " +
                    "WHERE TransactionType = N'Gediş' " +
                    "AND CAST(TransactionDate AS DATE) = " +
                    "CAST(GETDATE() AS DATE)";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                SqlDataReader reader =
                    cmd.ExecuteReader();

                if (reader.Read())
                {
                    int count =
                        Convert.ToInt32(reader["TripCount"]);

                    decimal income =
                        Convert.ToDecimal(reader["Income"]);

                    lblTodayCount.Text =
                        "Bugünkü keçid sayı: " + count;

                    lblTodayIncome.Text =
                        "Bugünkü gəlir: " +
                        income.ToString("0.00") + " ₼";
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Bolmeden cixanda turniketi dayandirmaq
        protected override void OnParentChanged(EventArgs e)
        {
            base.OnParentChanged(e);

            if (this.Parent == null &&
                !this.IsDisposed &&
                !this.Disposing)
            {
                this.Dispose();
            }
        }

        // Timer-i temizlemek
        protected override void Dispose(bool disposing)
        {
            if (disposing && !IsDisposed)
            {
                timer.Stop();
                timer.Dispose();
            }

            base.Dispose(disposing);
        }
    }

    // Turniket bolmesini Form2 ile birlesdiririk
    public partial class Form2 : Form
    {
        private void BtnTurnstile_Click(
            object sender, EventArgs e)
        {
            loading = true;

            ClearContent();

            SelectMenu(btnTurnstile);

            lblTitle.Text = "Metro turniket sistemi";

            lblWelcome.Text =
                "Metro kartlarının oxunması və keçid əməliyyatları";

            Turnstile turnstile = new Turnstile();

            content.Controls.Add(turnstile);
        }
    }
}
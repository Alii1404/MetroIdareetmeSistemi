using Microsoft.Data.SqlClient;
using System.Data;
using System.IO;
using System.Text;

namespace MetroIdareetmeSistemi
{
    public class ReportsPanel : Panel
    {
        string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=MetroDB;Integrated Security=True;TrustServerCertificate=True";

        Color dark = Color.FromArgb(11, 20, 38);
        Color panelColor = Color.FromArgb(27, 41, 64);
        Color blue = Color.FromArgb(37, 99, 235);

        DateTimePicker dtpFrom = new DateTimePicker();
        DateTimePicker dtpTo = new DateTimePicker();

        Label lblTrips = new Label();
        Label lblIncome = new Label();
        Label lblTopUp = new Label();
        Label lblTopUpCount = new Label();

        Panel chartPanel = new Panel();

        DataGridView dgvStations = new DataGridView();
        DataGridView dgvDaily = new DataGridView();

        DataTable dailyTable = new DataTable();
        DataTable stationTable = new DataTable();

        public ReportsPanel()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = dark;
            this.ForeColor = Color.White;
            this.AutoScroll = true;

            DesignReports();

            LoadReport();
        }

        // HESABATLAR BOLMESININ DIZAYNI
        private void DesignReports()
        {
            // Tarix secimi paneli
            Panel filterPanel = new Panel();

            filterPanel.Location = new Point(25, 25);
            filterPanel.Size = new Size(900, 130);
            filterPanel.BackColor = panelColor;

            CreateLabel(
                filterPanel, "Başlanğıc tarix", 20, 10);

            dtpFrom.Location = new Point(20, 40);
            dtpFrom.Size = new Size(175, 35);

            dtpFrom.Format =
                DateTimePickerFormat.Short;

            dtpFrom.MaxDate = DateTime.Today;
            dtpFrom.Value = DateTime.Today.AddDays(-6);

            filterPanel.Controls.Add(dtpFrom);

            CreateLabel(
                filterPanel, "Son tarix", 215, 10);

            dtpTo.Location = new Point(215, 40);
            dtpTo.Size = new Size(175, 35);

            dtpTo.Format =
                DateTimePickerFormat.Short;

            dtpTo.MaxDate = DateTime.Today;
            dtpTo.Value = DateTime.Today;

            filterPanel.Controls.Add(dtpTo);

            Button btnShow = CreateButton(
                filterPanel, "Göstər",
                420, 35, 145, Color.RoyalBlue);

            btnShow.Click += BtnShow_Click;

            Button btnSave = CreateButton(
                filterPanel, "Hesabatı yadda saxla",
                585, 35, 295, Color.SeaGreen);

            btnSave.Click += BtnSave_Click;

            // Tez tarix secimi
            Button btnToday = CreateButton(
                filterPanel, "Bu gün",
                20, 85, 115, Color.SlateGray);

            Button btnWeek = CreateButton(
                filterPanel, "Son 7 gün",
                150, 85, 115, Color.SlateGray);

            Button btnMonth = CreateButton(
                filterPanel, "Son 30 gün",
                280, 85, 115, Color.SlateGray);

            btnToday.Height = 32;
            btnWeek.Height = 32;
            btnMonth.Height = 32;

            btnToday.Click += BtnToday_Click;
            btnWeek.Click += BtnWeek_Click;
            btnMonth.Click += BtnMonth_Click;

            this.Controls.Add(filterPanel);

            // Statistik kartlar
            CreateStatCard(
                "Gediş sayı", lblTrips,
                25, 175, Color.DeepSkyBlue);

            CreateStatCard(
                "Gediş gəliri", lblIncome,
                255, 175, Color.LightGreen);

            CreateStatCard(
                "Yüklənən balans", lblTopUp,
                485, 175, Color.Violet);

            CreateStatCard(
                "Balans artırma sayı", lblTopUpCount,
                715, 175, Color.Gold);

            // Qrafik paneli
            chartPanel.Location = new Point(25, 305);
            chartPanel.Size = new Size(900, 290);
            chartPanel.BackColor = panelColor;

            this.Controls.Add(chartPanel);

            // Stansiyalar uzre statistika
            CreateLabel(
                this,
                "Stansiyalar üzrə gediş statistikası",
                25, 615);

            dgvStations.Location = new Point(25, 650);
            dgvStations.Size = new Size(900, 250);

            DesignGrid(dgvStations);

            this.Controls.Add(dgvStations);

            // Gunluk statistika
            CreateLabel(
                this,
                "Günlər üzrə əməliyyat statistikası",
                25, 920);

            dgvDaily.Location = new Point(25, 955);
            dgvDaily.Size = new Size(900, 300);

            DesignGrid(dgvDaily);

            this.Controls.Add(dgvDaily);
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

        // Duymelerin yaradılması
        private Button CreateButton(
            Panel parent, string text,
            int x, int y, int width, Color color)
        {
            Button btn = new Button();

            btn.Text = text;
            btn.Location = new Point(x, y);
            btn.Size = new Size(width, 42);

            btn.BackColor = color;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;

            parent.Controls.Add(btn);

            return btn;
        }

        // Statistik kartlarin yaradılması
        private void CreateStatCard(
            string title, Label value,
            int x, int y, Color color)
        {
            Panel card = new Panel();

            card.Location = new Point(x, y);
            card.Size = new Size(210, 110);
            card.BackColor = panelColor;

            value.Text = "0";

            value.Font = new Font(
                "Segoe UI", 23, FontStyle.Bold);

            value.ForeColor = color;
            value.Location = new Point(15, 10);
            value.AutoSize = true;

            card.Controls.Add(value);

            CreateLabel(card, title, 15, 75);

            this.Controls.Add(card);
        }

        // DataGridView dizayni
        private void DesignGrid(DataGridView dgv)
        {
            dgv.BackgroundColor = panelColor;
            dgv.BorderStyle = BorderStyle.None;

            dgv.GridColor =
                Color.FromArgb(51, 65, 85);

            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.RowHeadersVisible = false;

            dgv.MultiSelect = false;

            dgv.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgv.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgv.EnableHeadersVisualStyles = false;

            dgv.ColumnHeadersDefaultCellStyle.BackColor =
                blue;

            dgv.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgv.DefaultCellStyle.BackColor =
                panelColor;

            dgv.DefaultCellStyle.ForeColor =
                Color.White;

            dgv.DefaultCellStyle.SelectionBackColor =
                blue;

            dgv.DefaultCellStyle.SelectionForeColor =
                Color.White;

            dgv.ColumnHeadersHeight = 45;
            dgv.RowTemplate.Height = 35;

            dgv.BindingContext = new BindingContext();
            dgv.AutoGenerateColumns = true;
        }

        // SQL-den melumat oxumaq ucun umumi metod
        private DataTable ReadTable(
            string query,
            DateTime start,
            DateTime end)
        {
            using SqlConnection con =
                new SqlConnection(connectionString);

            SqlCommand cmd =
                new SqlCommand(query, con);

            cmd.Parameters.AddWithValue(
                "@start", start);

            cmd.Parameters.AddWithValue(
                "@end", end);

            SqlDataAdapter adapter =
                new SqlDataAdapter(cmd);

            DataTable dt = new DataTable();

            adapter.Fill(dt);

            return dt;
        }

        // HESABATLARIN SQL-DEN OXUNMASI
        private bool LoadReport()
        {
            DateTime start = dtpFrom.Value.Date;
            DateTime end = dtpTo.Value.Date.AddDays(1);

            // Tarixlerin yoxlanilmasi
            if (dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                MessageBox.Show(
                    "Başlanğıc tarix son tarixdən böyük ola bilməz!",
                    "Xəta",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            try
            {
                // Umumi statistik melumatlar
                string summaryQuery =
                    "SELECT " +
                    "COUNT(CASE WHEN TransactionType = N'Gediş' " +
                    "THEN 1 END) AS Trips, " +

                    "ISNULL(SUM(CASE WHEN TransactionType = N'Gediş' " +
                    "THEN Amount ELSE 0 END), 0) AS Income, " +

                    "ISNULL(SUM(CASE WHEN TransactionType = " +
                    "N'Balans artırma' THEN Amount ELSE 0 END), 0) " +
                    "AS TopUp, " +

                    "COUNT(CASE WHEN TransactionType = " +
                    "N'Balans artırma' THEN 1 END) AS TopUpCount " +

                    "FROM [Transactions] " +
                    "WHERE TransactionDate >= @start " +
                    "AND TransactionDate < @end";

                DataTable summary =
                    ReadTable(summaryQuery, start, end);

                // Gunler uzre statistika
                string dailyQuery =
                    "SELECT CAST(TransactionDate AS DATE) AS ReportDate, " +

                    "COUNT(CASE WHEN TransactionType = N'Gediş' " +
                    "THEN 1 END) AS Trips, " +

                    "ISNULL(SUM(CASE WHEN TransactionType = N'Gediş' " +
                    "THEN Amount ELSE 0 END), 0) AS Income, " +

                    "ISNULL(SUM(CASE WHEN TransactionType = " +
                    "N'Balans artırma' THEN Amount ELSE 0 END), 0) " +
                    "AS TopUp " +

                    "FROM [Transactions] " +

                    "WHERE TransactionDate >= @start " +
                    "AND TransactionDate < @end " +

                    "GROUP BY CAST(TransactionDate AS DATE) " +
                    "ORDER BY ReportDate";

                dailyTable =
                    ReadTable(dailyQuery, start, end);

                // Stansiyalar uzre statistika
                string stationQuery =
                    "SELECT ISNULL(Stations.Name, N'Naməlum') " +
                    "AS StationName, " +

                    "ISNULL(Lines.Name, N'---') AS LineName, " +

                    "COUNT(*) AS Trips, " +

                    "ISNULL(SUM([Transactions].Amount), 0) AS Income " +

                    "FROM [Transactions] " +

                    "LEFT JOIN Stations " +
                    "ON [Transactions].StationId = Stations.Id " +

                    "LEFT JOIN Lines " +
                    "ON Stations.LineId = Lines.Id " +

                    "WHERE [Transactions].TransactionType = N'Gediş' " +

                    "AND TransactionDate >= @start " +
                    "AND TransactionDate < @end " +

                    "GROUP BY Stations.Id, Stations.Name, Lines.Name " +

                    "ORDER BY Trips DESC";

                stationTable =
                    ReadTable(stationQuery, start, end);

                // Statistik kartlarin yenilenmesi
                DataRow row = summary.Rows[0];

                lblTrips.Text =
                    row["Trips"].ToString();

                decimal income =
                    Convert.ToDecimal(row["Income"]);

                lblIncome.Text =
                    income.ToString("0.00") + " ₼";

                decimal topUp =
                    Convert.ToDecimal(row["TopUp"]);

                lblTopUp.Text =
                    topUp.ToString("0.00") + " ₼";

                lblTopUpCount.Text =
                    row["TopUpCount"].ToString();

                // Cedvellerin yenilenmesi
                ShowStationStatistics();

                ShowDailyStatistics();

                // Qrafikin yenilenmesi
                DrawChart();

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

                return false;
            }
        }

        // STANSIYALAR UZRE STATISTIKA
        private void ShowStationStatistics()
        {
            dgvStations.DataSource = stationTable;

            dgvStations.Columns["StationName"].HeaderText =
                "Stansiya";

            dgvStations.Columns["LineName"].HeaderText =
                "Metro xətti";

            dgvStations.Columns["Trips"].HeaderText =
                "Gediş sayı";

            dgvStations.Columns["Income"].HeaderText =
                "Gediş gəliri (₼)";

            dgvStations.Columns["Income"]
                .DefaultCellStyle.Format = "0.00";

            dgvStations.ClearSelection();
        }

        // GUNLER UZRE STATISTIKA
        private void ShowDailyStatistics()
        {
            dgvDaily.DataSource = dailyTable;

            dgvDaily.Columns["ReportDate"].HeaderText =
                "Tarix";

            dgvDaily.Columns["Trips"].HeaderText =
                "Gediş sayı";

            dgvDaily.Columns["Income"].HeaderText =
                "Gediş gəliri (₼)";

            dgvDaily.Columns["TopUp"].HeaderText =
                "Yüklənən balans (₼)";

            dgvDaily.Columns["ReportDate"]
                .DefaultCellStyle.Format = "dd.MM.yyyy";

            dgvDaily.Columns["Income"]
                .DefaultCellStyle.Format = "0.00";

            dgvDaily.Columns["TopUp"]
                .DefaultCellStyle.Format = "0.00";

            dgvDaily.ClearSelection();
        }

        // Secilmis gunun gedis sayi
        private int GetDayTrips(DateTime date)
        {
            foreach (DataRow row in dailyTable.Rows)
            {
                DateTime day =
                    Convert.ToDateTime(row["ReportDate"]);

                if (day.Date == date.Date)
                {
                    return Convert.ToInt32(row["Trips"]);
                }
            }

            return 0;
        }

        // QRAFIKIN YARADILMASI
        private void DrawChart()
        {
            // Evvelki qrafiki temizleyirik
            while (chartPanel.Controls.Count > 0)
            {
                chartPanel.Controls[0].Dispose();
            }

            Label title = new Label();

            title.Text = "Seçilmiş dövrün son 7 günü üzrə gedişlər";

            title.Font = new Font(
                "Segoe UI", 15, FontStyle.Bold);

            title.ForeColor = Color.White;
            title.Location = new Point(20, 15);
            title.AutoSize = true;

            chartPanel.Controls.Add(title);

            DateTime lastDay = dtpTo.Value.Date;

            DateTime firstDay = lastDay.AddDays(-6);

            // Secilmis dovrden kenara cixmiriq
            if (firstDay < dtpFrom.Value.Date)
            {
                firstDay = dtpFrom.Value.Date;
            }

            int days =
                (lastDay - firstDay).Days + 1;

            int maxTrips = 0;

            // En boyuk gedis sayini tapiriq
            for (int i = 0; i < days; i++)
            {
                DateTime day = firstDay.AddDays(i);

                int count = GetDayTrips(day);

                if (count > maxTrips)
                {
                    maxTrips = count;
                }
            }

            // Sifira bolunmenin qarsisini aliriq
            if (maxTrips == 0)
            {
                maxTrips = 1;
            }

            // Qrafiki yaradir
            for (int i = 0; i < days; i++)
            {
                DateTime day =
                    firstDay.AddDays(i);

                int count =
                    GetDayTrips(day);

                int y = 55 + i * 30;

                // Tarix
                CreateLabel(
                    chartPanel,
                    day.ToString("dd.MM"),
                    20, y);

                // Qrafikin arxa fonu
                Panel backgroundBar = new Panel();

                backgroundBar.Location =
                    new Point(105, y + 3);

                backgroundBar.Size =
                    new Size(620, 18);

                backgroundBar.BackColor =
                    Color.FromArgb(51, 65, 85);

                chartPanel.Controls.Add(backgroundBar);

                // Gedis sayina uygun uzunluq
                int barWidth = (int)(
                    count / (double)maxTrips * 620);

                if (barWidth > 0)
                {
                    Panel bar = new Panel();

                    bar.Location =
                        new Point(105, y + 3);

                    bar.Size =
                        new Size(barWidth, 18);

                    bar.BackColor = blue;

                    chartPanel.Controls.Add(bar);

                    bar.BringToFront();
                }

                // Gedis sayi
                Label lblValue = new Label();

                lblValue.Text = count + " gediş";
                lblValue.ForeColor = Color.DeepSkyBlue;

                lblValue.Location =
                    new Point(745, y);

                lblValue.AutoSize = true;

                chartPanel.Controls.Add(lblValue);
            }
        }

        // Secilmis tarix uzre hesabat
        private void BtnShow_Click(
            object sender, EventArgs e)
        {
            LoadReport();
        }

        // Bugunku hesabat
        private void BtnToday_Click(
            object sender, EventArgs e)
        {
            dtpFrom.Value = DateTime.Today;
            dtpTo.Value = DateTime.Today;

            LoadReport();
        }

        // Son 7 gun
        private void BtnWeek_Click(
            object sender, EventArgs e)
        {
            dtpFrom.Value =
                DateTime.Today.AddDays(-6);

            dtpTo.Value = DateTime.Today;

            LoadReport();
        }

        // Son 30 gun
        private void BtnMonth_Click(
            object sender, EventArgs e)
        {
            dtpFrom.Value =
                DateTime.Today.AddDays(-29);

            dtpTo.Value = DateTime.Today;

            LoadReport();
        }

        // HESABATI TXT FAYLINA YAZMAQ
        private void BtnSave_Click(
            object sender, EventArgs e)
        {
            // En son melumatlari SQL-den oxuyuruq
            if (!LoadReport())
            {
                return;
            }

            StringBuilder report = new StringBuilder();

            report.AppendLine(
                "METRO İDARƏETMƏ SİSTEMİ");

            report.AppendLine(
                "STATİSTİKA VƏ HESABAT");

            report.AppendLine(
                "========================================");

            report.AppendLine(
                "Başlanğıc tarix: " +
                dtpFrom.Value.ToString("dd.MM.yyyy"));

            report.AppendLine(
                "Son tarix: " +
                dtpTo.Value.ToString("dd.MM.yyyy"));

            report.AppendLine(
                "Hazırlanma vaxtı: " +
                DateTime.Now.ToString("dd.MM.yyyy HH:mm"));

            report.AppendLine();

            report.AppendLine("ÜMUMİ STATİSTİKA");

            report.AppendLine(
                "Gediş sayı: " + lblTrips.Text);

            report.AppendLine(
                "Gediş gəliri: " + lblIncome.Text);

            report.AppendLine(
                "Yüklənən balans: " + lblTopUp.Text);

            report.AppendLine(
                "Balans artırma sayı: " + lblTopUpCount.Text);

            report.AppendLine();

            report.AppendLine(
                "STANSİYALAR ÜZRƏ STATİSTİKA");

            report.AppendLine(
                "----------------------------------------");

            foreach (DataRow row in stationTable.Rows)
            {
                report.AppendLine(
                    "Stansiya: " + row["StationName"]);

                report.AppendLine(
                    "Xətt: " + row["LineName"]);

                report.AppendLine(
                    "Gediş sayı: " + row["Trips"]);

                report.AppendLine(
                    "Gəlir: " +
                    Convert.ToDecimal(row["Income"])
                    .ToString("0.00") + " ₼");

                report.AppendLine(
                    "----------------------------------------");
            }

            report.AppendLine();

            report.AppendLine(
                "GÜNLƏR ÜZRƏ STATİSTİKA");

            report.AppendLine(
                "----------------------------------------");

            foreach (DataRow row in dailyTable.Rows)
            {
                DateTime date =
                    Convert.ToDateTime(row["ReportDate"]);

                report.AppendLine(
                    "Tarix: " + date.ToString("dd.MM.yyyy"));

                report.AppendLine(
                    "Gediş sayı: " + row["Trips"]);

                report.AppendLine(
                    "Gediş gəliri: " +
                    Convert.ToDecimal(row["Income"])
                    .ToString("0.00") + " ₼");

                report.AppendLine(
                    "Yüklənən balans: " +
                    Convert.ToDecimal(row["TopUp"])
                    .ToString("0.00") + " ₼");

                report.AppendLine(
                    "----------------------------------------");
            }

            // Fayli yadda saxlamaq
            SaveFileDialog save = new SaveFileDialog();

            save.Filter = "Mətn faylı (*.txt)|*.txt";

            save.FileName =
                "Metro_Hesabat_" +
                DateTime.Now.ToString("dd_MM_yyyy") +
                ".txt";

            if (save.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    File.WriteAllText(
                        save.FileName,
                        report.ToString(),
                        new UTF8Encoding(true));

                    MessageBox.Show(
                        "Hesabat uğurla yadda saxlanıldı!",
                        "Məlumat",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        // Bolmeden cixanda resurslari temizlemek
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
    }

    // HESABATLAR BOLMESINI FORM2 ILE BIRLESDIRMEK
    public partial class Form2 : Form
    {
        private void BtnReports_Click(
            object sender, EventArgs e)
        {
            loading = true;

            ClearContent();

            SelectMenu(btnReports);

            lblTitle.Text = "Statistika və hesabatlar";

            lblWelcome.Text =
                "Metro gedişləri, gəlirlər və əməliyyat statistikası";

            ReportsPanel reports = new ReportsPanel();

            content.Controls.Add(reports);
        }
    }
}
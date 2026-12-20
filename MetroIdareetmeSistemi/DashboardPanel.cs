using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace MetroIdareetmeSistemi
{
    public class DashboardPanel : Panel
    {
        string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=MetroDB;Integrated Security=True;TrustServerCertificate=True";

        Color background = Color.FromArgb(11, 20, 38);
        Color panelColor = Color.FromArgb(27, 41, 64);

        Label lblStations = new Label();
        Label lblLines = new Label();
        Label lblTrains = new Label();
        Label lblRepair = new Label();
        Label lblCards = new Label();
        Label lblEmployees = new Label();
        Label lblPassengers = new Label();
        Label lblIncome = new Label();
        Label lblUpdate = new Label();

        TableLayoutPanel layout = new TableLayoutPanel();

        Panel chartPanel = new Panel();
        Panel historyPanel = new Panel();
        Panel chartRows = new Panel();

        DataGridView dgvHistory = new DataGridView();

        Button btnRefresh = new Button();

        bool attached = false;

        public DashboardPanel()
        {
            DesignPanel();
            LoadData();
        }

        private void DesignPanel()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = background;
            this.ForeColor = Color.White;
            this.Font = new Font("Segoe UI", 11);
            this.AutoScroll = true;

            // Esas duzulush
            layout.Dock = DockStyle.Top;
            layout.Height = 700;
            layout.MinimumSize = new Size(850, 0);
            layout.Padding = new Padding(20);
            layout.ColumnCount = 4;
            layout.RowCount = 4;

            for (int i = 0; i < 4; i++)
            {
                layout.ColumnStyles.Add(
                    new ColumnStyle(SizeType.Percent, 25));
            }

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 135));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 135));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 320));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 60));

            // Statistik kartlar
            CreateCard("Stansiyalar", lblStations,
                Color.DeepSkyBlue, 0, 0);

            CreateCard("Metro xətləri", lblLines,
                Color.LightGreen, 1, 0);

            CreateCard("Aktiv qatarlar", lblTrains,
                Color.MediumPurple, 2, 0);

            CreateCard("Təmirdə olan qatarlar", lblRepair,
                Color.Orange, 3, 0);

            CreateCard("Metro kartları", lblCards,
                Color.Gold, 0, 1);

            CreateCard("İşçilər", lblEmployees,
                Color.LightSkyBlue, 1, 1);

            CreateCard("Bugünkü keçidlər", lblPassengers,
                Color.Cyan, 2, 1);

            CreateCard("Bugünkü gəlir", lblIncome,
                Color.LightGreen, 3, 1);

            // Statistika paneli
            chartPanel.Dock = DockStyle.Fill;
            chartPanel.BackColor = panelColor;
            chartPanel.Margin = new Padding(7);

            Label lblChartTitle = new Label();
            lblChartTitle.Text = "Son 7 günün statistikası";
            lblChartTitle.Font =
                new Font("Segoe UI", 15, FontStyle.Bold);

            lblChartTitle.Location = new Point(15, 15);
            lblChartTitle.AutoSize = true;

            chartRows.Location = new Point(15, 60);
            chartRows.Size = new Size(370, 245);

            chartPanel.Controls.Add(lblChartTitle);
            chartPanel.Controls.Add(chartRows);

            layout.Controls.Add(chartPanel, 0, 2);
            layout.SetColumnSpan(chartPanel, 2);

            // Son emeliyyatlar paneli
            historyPanel.Dock = DockStyle.Fill;
            historyPanel.BackColor = panelColor;
            historyPanel.Margin = new Padding(7);

            Label lblHistoryTitle = new Label();
            lblHistoryTitle.Text = "Son turniket əməliyyatları";
            lblHistoryTitle.Font =
                new Font("Segoe UI", 15, FontStyle.Bold);

            lblHistoryTitle.Height = 55;
            lblHistoryTitle.Dock = DockStyle.Top;
            lblHistoryTitle.TextAlign =
                ContentAlignment.MiddleCenter;

            // DataGridView dizayni
            dgvHistory.Dock = DockStyle.Fill;
            dgvHistory.BackgroundColor = panelColor;
            dgvHistory.BorderStyle = BorderStyle.None;
            dgvHistory.GridColor = Color.FromArgb(45, 60, 80);

            dgvHistory.ReadOnly = true;
            dgvHistory.AllowUserToAddRows = false;
            dgvHistory.AllowUserToDeleteRows = false;
            dgvHistory.RowHeadersVisible = false;
            dgvHistory.AutoGenerateColumns = true;

            dgvHistory.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvHistory.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvHistory.MultiSelect = false;
            dgvHistory.EnableHeadersVisualStyles = false;

            dgvHistory.BindingContext = new BindingContext();

            dgvHistory.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(37, 99, 235);

            dgvHistory.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvHistory.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            dgvHistory.DefaultCellStyle.BackColor =
                panelColor;

            dgvHistory.DefaultCellStyle.ForeColor =
                Color.White;

            dgvHistory.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(37, 99, 235);

            dgvHistory.DefaultCellStyle.SelectionForeColor =
                Color.White;

            dgvHistory.RowTemplate.Height = 32;

            historyPanel.Controls.Add(dgvHistory);
            historyPanel.Controls.Add(lblHistoryTitle);

            layout.Controls.Add(historyPanel, 2, 2);
            layout.SetColumnSpan(historyPanel, 2);

            // Yenile duymesi
            btnRefresh.Text = "Yenilə";
            btnRefresh.Size = new Size(150, 40);
            btnRefresh.BackColor = Color.FromArgb(37, 99, 235);
            btnRefresh.ForeColor = Color.White;

            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Cursor = Cursors.Hand;

            btnRefresh.Margin = new Padding(7, 10, 7, 0);
            btnRefresh.Click += BtnRefresh_Click;

            layout.Controls.Add(btnRefresh, 0, 3);

            // Son yenilenme vaxti
            lblUpdate.ForeColor = Color.Silver;
            lblUpdate.Dock = DockStyle.Fill;
            lblUpdate.TextAlign =
                ContentAlignment.MiddleRight;

            layout.Controls.Add(lblUpdate, 1, 3);
            layout.SetColumnSpan(lblUpdate, 3);

            this.Controls.Add(layout);
        }

        // Statistik kart yaratmaq
        private void CreateCard(string title, Label value,
            Color color, int column, int row)
        {
            Panel card = new Panel();

            card.Dock = DockStyle.Fill;
            card.BackColor = panelColor;
            card.Margin = new Padding(7);

            Panel border = new Panel();
            border.BackColor = color;
            border.Dock = DockStyle.Left;
            border.Width = 4;

            Label lblTitle = new Label();

            lblTitle.Text = title;
            lblTitle.ForeColor = Color.Silver;
            lblTitle.Font = new Font("Segoe UI", 11);
            lblTitle.Location = new Point(15, 15);
            lblTitle.AutoSize = true;

            value.Text = "0";
            value.ForeColor = color;

            value.Font =
                new Font("Segoe UI", 28, FontStyle.Bold);

            value.Location = new Point(15, 45);
            value.AutoSize = true;

            card.Controls.Add(lblTitle);
            card.Controls.Add(value);
            card.Controls.Add(border);

            layout.Controls.Add(card, column, row);
        }

        // SQL sorgusundan bir qiymet almaq
        private string GetValue(SqlConnection con, string query)
        {
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                object result = cmd.ExecuteScalar();

                return Convert.ToString(result);
            }
        }

        // Melumatlarin yuklenmesi
        private void LoadData()
        {
            try
            {
                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    con.Open();

                    // Stansiyalar
                    lblStations.Text = GetValue(con,
                        "SELECT COUNT(*) FROM Stations");

                    // Metro xetleri
                    lblLines.Text = GetValue(con,
                        "SELECT COUNT(*) FROM Lines");

                    // Aktiv qatarlar
                    lblTrains.Text = GetValue(con,
                        "SELECT COUNT(*) FROM Trains " +
                        "WHERE Status = N'Aktiv'");

                    // Temirde olan qatarlar
                    lblRepair.Text = GetValue(con,
                        "SELECT COUNT(*) FROM Trains " +
                        "WHERE Status = N'Təmirdə'");

                    // Metro kartlari
                    lblCards.Text = GetValue(con,
                        "SELECT COUNT(*) FROM MetroCards");

                    // Isciler
                    lblEmployees.Text = GetValue(con,
                        "SELECT COUNT(*) FROM Employees");

                    // Bugunku kecidlerin sayi
                    lblPassengers.Text = GetValue(con,
                        "SELECT COUNT(*) FROM Transactions " +
                        "WHERE TransactionType = N'Gediş' " +
                        "AND CAST(TransactionDate AS DATE) " +
                        "= CAST(GETDATE() AS DATE)");

                    // Bugunku gelir
                    string income = GetValue(con,
                        "SELECT ISNULL(SUM(Amount), 0) " +
                        "FROM Transactions " +
                        "WHERE TransactionType = N'Gediş' " +
                        "AND CAST(TransactionDate AS DATE) " +
                        "= CAST(GETDATE() AS DATE)");

                    lblIncome.Text =
                        Convert.ToDecimal(income).ToString("0.00")
                        + " ₼";

                    LoadChart(con);
                    LoadHistory(con);
                }

                lblUpdate.Text = "Son yenilənmə: " +
                    DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Məlumatlar yüklənmədi:\n" + ex.Message,
                    "Xəta",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Son 7 gunun statistikasi
        private void LoadChart(SqlConnection con)
        {
            while (chartRows.Controls.Count > 0)
            {
                chartRows.Controls[0].Dispose();
            }

            int[] counts = new int[7];

            int max = 1;

            // Her gunun kecid sayini tapiriq
            for (int i = 0; i < 7; i++)
            {
                DateTime date = DateTime.Today.AddDays(i - 6);

                string query =
                    "SELECT COUNT(*) FROM Transactions " +
                    "WHERE TransactionType = N'Gediş' " +
                    "AND CAST(TransactionDate AS DATE) = @date";

                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@date", date);

                    counts[i] =
                        Convert.ToInt32(cmd.ExecuteScalar());
                }

                if (counts[i] > max)
                {
                    max = counts[i];
                }
            }

            // Qrafikin yaradilmasi
            for (int i = 0; i < 7; i++)
            {
                DateTime date = DateTime.Today.AddDays(i - 6);

                int y = i * 33;

                Label lblDate = new Label();

                lblDate.Text = date.ToString("dd.MM");
                lblDate.Location = new Point(0, y);
                lblDate.ForeColor = Color.Silver;
                lblDate.AutoSize = true;

                Panel barBackground = new Panel();

                barBackground.Location = new Point(65, y + 3);
                barBackground.Size = new Size(200, 18);

                barBackground.BackColor =
                    Color.FromArgb(45, 60, 80);

                Panel bar = new Panel();

                bar.BackColor = Color.DeepSkyBlue;
                bar.Height = 18;

                bar.Width =
                    (int)(counts[i] * 200.0 / max);

                barBackground.Controls.Add(bar);

                Label lblCount = new Label();

                lblCount.Text = counts[i].ToString();
                lblCount.Location = new Point(280, y);
                lblCount.ForeColor = Color.White;
                lblCount.AutoSize = true;

                chartRows.Controls.Add(lblDate);
                chartRows.Controls.Add(barBackground);
                chartRows.Controls.Add(lblCount);
            }
        }

        // Son turniket emeliyyatlari
        private void LoadHistory(SqlConnection con)
        {
            string query = @"
                SELECT TOP 10
                    M.CardNumber AS [Kart],
                    S.Name AS [Stansiya],
                    T.Amount AS [Məbləğ],
                    T.TransactionDate AS [Tarix]
                FROM Transactions T
                INNER JOIN MetroCards M
                    ON T.CardId = M.Id
                LEFT JOIN Stations S
                    ON T.StationId = S.Id
                WHERE T.TransactionType = N'Gediş'
                ORDER BY T.TransactionDate DESC, T.Id DESC";

            using (SqlDataAdapter adapter =
                new SqlDataAdapter(query, con))
            {
                DataTable dt = new DataTable();

                adapter.Fill(dt);

                dgvHistory.DataSource = dt;
            }

            if (dgvHistory.Columns["Tarix"] != null)
            {
                dgvHistory.Columns["Tarix"]
                    .DefaultCellStyle.Format = "dd.MM HH:mm";
            }

            if (dgvHistory.Columns["Məbləğ"] != null)
            {
                dgvHistory.Columns["Məbləğ"]
                    .DefaultCellStyle.Format = "0.00";
            }

            dgvHistory.ClearSelection();
        }

        // Yenile duymesi
        private void BtnRefresh_Click(
            object sender, EventArgs e)
        {
            LoadData();
        }

        // Panelden cixanda resurslari temizleyirik
        protected override void OnParentChanged(EventArgs e)
        {
            base.OnParentChanged(e);

            if (Parent != null)
            {
                attached = true;
            }
            else if (attached && !IsDisposed && !Disposing)
            {
                Dispose();
            }
        }
    }

    // Form2 ile elaqelendirme
    public partial class Form2 : Form
    {
        private void ShowDashboard()
        {
            loading = true;

            ClearContent();

            SelectMenu(btnHome);

            lblTitle.Text = "İdarəetmə paneli";

            lblWelcome.Text =
                "Metro sisteminin cari statistikası";

            DashboardPanel dashboard =
                new DashboardPanel();

            content.Controls.Add(dashboard);

            loading = false;
        }
    }
}
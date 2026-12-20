using Microsoft.Data.SqlClient;
using System.Data;
using System.Globalization;

namespace MetroIdareetmeSistemi
{
    public class MetroCards : Panel
    {
        string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=MetroDB;Integrated Security=True;TrustServerCertificate=True";

        Color dark = Color.FromArgb(11, 20, 38);
        Color panelColor = Color.FromArgb(27, 41, 64);
        Color blue = Color.FromArgb(37, 99, 235);

        DataGridView dgvCards = new DataGridView();

        TextBox txtSearch = new TextBox();
        TextBox txtAmount = new TextBox();

        Label lblCardNumber = new Label();
        Label lblBalance = new Label();
        Label lblStatus = new Label();
        Label lblCount = new Label();

        Button btnToggle = new Button();

        Random random = new Random();

        int selectedId = 0;

        public MetroCards()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = dark;
            this.ForeColor = Color.White;
            this.AutoScroll = true;

            DesignCards();
            LoadCards();
        }

        // Metro kartlari bolmesinin dizayni
        private void DesignCards()
        {
            // Virtual metro karti
            Panel card = new Panel();

            card.Location = new Point(25, 25);
            card.Size = new Size(400, 200);
            card.BackColor = Color.FromArgb(29, 59, 96);

            Label lblTitle = new Label();

            lblTitle.Text = "M  METRO CARD";

            lblTitle.Font = new Font(
                "Segoe UI", 20, FontStyle.Bold);

            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(20, 15);
            lblTitle.AutoSize = true;

            card.Controls.Add(lblTitle);

            // Kartin nomresi
            lblCardNumber.Text = "Kart seçilməyib";

            lblCardNumber.Font = new Font(
                "Segoe UI", 17, FontStyle.Bold);

            lblCardNumber.ForeColor = Color.White;
            lblCardNumber.Location = new Point(20, 70);
            lblCardNumber.AutoSize = true;

            card.Controls.Add(lblCardNumber);

            CreateLabel(card, "Cari balans", 20, 115);

            lblBalance.Text = "0.00 ₼";

            lblBalance.Font = new Font(
                "Segoe UI", 25, FontStyle.Bold);

            lblBalance.ForeColor = Color.LightGreen;
            lblBalance.Location = new Point(15, 140);
            lblBalance.AutoSize = true;

            card.Controls.Add(lblBalance);

            lblStatus.Text = "---";

            lblStatus.Font = new Font(
                "Segoe UI", 11, FontStyle.Bold);

            lblStatus.ForeColor = Color.Silver;
            lblStatus.Location = new Point(270, 155);
            lblStatus.AutoSize = true;

            card.Controls.Add(lblStatus);

            this.Controls.Add(card);

            // Emeliyyatlar paneli
            Panel actions = new Panel();

            actions.Location = new Point(445, 25);
            actions.Size = new Size(480, 200);
            actions.BackColor = panelColor;

            CreateLabel(actions, "Kart əməliyyatları", 20, 10);

            Button btnNew = CreateButton(
                actions, "Yeni kart yarat",
                20, 40, 210, Color.SeaGreen);

            btnNew.Click += BtnNew_Click;

            Button btnDelete = CreateButton(
                actions, "Kartı sil",
                250, 40, 210, Color.Firebrick);

            btnDelete.Click += BtnDelete_Click;

            // Balans artirmaq ucun mebleg
            CreateLabel(actions, "Məbləğ (₼)", 20, 95);

            txtAmount.Location = new Point(20, 125);
            txtAmount.Size = new Size(150, 35);
            txtAmount.BackColor = dark;
            txtAmount.ForeColor = Color.White;
            txtAmount.BorderStyle = BorderStyle.FixedSingle;
            txtAmount.Font = new Font("Segoe UI", 13);
            txtAmount.Text = "1.00";
            txtAmount.MaxLength = 15;

            actions.Controls.Add(txtAmount);

            Button btnAddBalance = CreateButton(
                actions, "Balans artır",
                185, 120, 140, Color.RoyalBlue);

            btnAddBalance.Click += BtnAddBalance_Click;

            // Kartin bloklanmasi
            btnToggle.Text = "Blokla";
            btnToggle.Location = new Point(340, 120);
            btnToggle.Size = new Size(120, 42);
            btnToggle.BackColor = Color.DarkGoldenrod;
            btnToggle.ForeColor = Color.White;
            btnToggle.FlatStyle = FlatStyle.Flat;
            btnToggle.FlatAppearance.BorderSize = 0;
            btnToggle.Cursor = Cursors.Hand;

            btnToggle.Click += BtnToggle_Click;

            actions.Controls.Add(btnToggle);

            this.Controls.Add(actions);

            // Axtaris
            CreateLabel(
                this, "Kart nömrəsinə görə axtar:", 25, 245);

            txtSearch.Location = new Point(25, 275);
            txtSearch.Size = new Size(600, 35);
            txtSearch.BackColor = panelColor;
            txtSearch.ForeColor = Color.White;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;

            txtSearch.TextChanged += TxtSearch_TextChanged;

            this.Controls.Add(txtSearch);

            lblCount.Text = "Kart sayı: 0";
            lblCount.ForeColor = Color.DeepSkyBlue;
            lblCount.Location = new Point(650, 278);
            lblCount.AutoSize = true;

            this.Controls.Add(lblCount);

            // Cedvelin dizayni
            dgvCards.Location = new Point(25, 330);
            dgvCards.Size = new Size(900, 400);

            dgvCards.BackgroundColor = panelColor;
            dgvCards.BorderStyle = BorderStyle.None;

            dgvCards.GridColor =
                Color.FromArgb(51, 65, 85);

            dgvCards.ReadOnly = true;
            dgvCards.AllowUserToAddRows = false;
            dgvCards.AllowUserToDeleteRows = false;
            dgvCards.MultiSelect = false;
            dgvCards.RowHeadersVisible = false;

            dgvCards.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvCards.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvCards.EnableHeadersVisualStyles = false;

            dgvCards.ColumnHeadersDefaultCellStyle.BackColor =
                blue;

            dgvCards.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvCards.ColumnHeadersHeight = 40;
            dgvCards.RowTemplate.Height = 35;

            dgvCards.DefaultCellStyle.BackColor = panelColor;
            dgvCards.DefaultCellStyle.ForeColor = Color.White;

            dgvCards.DefaultCellStyle.SelectionBackColor =
                blue;

            dgvCards.DefaultCellStyle.SelectionForeColor =
                Color.White;

            dgvCards.CellClick += DgvCards_CellClick;

            dgvCards.BindingContext = new BindingContext();
            dgvCards.AutoGenerateColumns = true;

            this.Controls.Add(dgvCards);
        }

        // Label yaratmaq
        private void CreateLabel(
            Panel parent, string text, int x, int y)
        {
            Label lbl = new Label();

            lbl.Text = text;
            lbl.ForeColor = Color.Silver;
            lbl.Location = new Point(x, y);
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

        // SQL-den kartlarin oxunmasi
        private void LoadCards(int selectId = 0)
        {
            try
            {
                using SqlConnection con =
                    new SqlConnection(connectionString);

                string query =
                    "SELECT Id, CardNumber, Balance, Status " +
                    "FROM MetroCards " +
                    "WHERE CardNumber LIKE @search " +
                    "ORDER BY Id DESC";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@search", "%" + txtSearch.Text.Trim() + "%");

                SqlDataAdapter adapter =
                    new SqlDataAdapter(cmd);

                DataTable dt = new DataTable();

                adapter.Fill(dt);

                dgvCards.DataSource = dt;

                dgvCards.Columns["Id"].HeaderText = "ID";

                dgvCards.Columns["CardNumber"].HeaderText =
                    "Kart nömrəsi";

                dgvCards.Columns["Balance"].HeaderText =
                    "Balans (₼)";

                dgvCards.Columns["Status"].HeaderText =
                    "Vəziyyəti";

                dgvCards.Columns["Id"].FillWeight = 30;

                dgvCards.Columns["Balance"]
                    .DefaultCellStyle.Format = "0.00";

                dgvCards.ClearSelection();

                lblCount.Text =
                    "Göstərilən kart: " + dt.Rows.Count;

                ClearCard();

                // Emeliyyatdan sonra karti yeniden secirik
                if (selectId != 0)
                {
                    foreach (DataGridViewRow row in dgvCards.Rows)
                    {
                        int id =
                            Convert.ToInt32(row.Cells["Id"].Value);

                        if (id == selectId)
                        {
                            row.Selected = true;

                            ShowCard(row);

                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // YENI METRO KARTI YARATMAQ
        private void BtnNew_Click(object sender, EventArgs e)
        {
            // Tesadufi 12 reqemli kart nomresi
            string cardNumber =
                random.Next(100000, 1000000).ToString() +
                random.Next(100000, 1000000).ToString();

            int newId = 0;

            try
            {
                using SqlConnection con =
                    new SqlConnection(connectionString);

                con.Open();

                string query =
                    "INSERT INTO MetroCards " +
                    "(CardNumber, Balance, Status) " +
                    "OUTPUT INSERTED.Id " +
                    "VALUES (@number, 0, N'Aktiv')";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@number", cardNumber);

                newId = Convert.ToInt32(
                    cmd.ExecuteScalar());

                MessageBox.Show(
                    "Yeni metro kartı yaradıldı!\n" +
                    "Kart nömrəsi: " + cardNumber);
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    MessageBox.Show(
                        "Kart nömrəsi artıq mövcuddur. Yenidən cəhd edin!");
                }
                else
                {
                    MessageBox.Show(ex.Message);
                }

                return;
            }

            txtSearch.Clear();

            LoadCards(newId);
        }

        // Cedvelden kart secmek
        private void DgvCards_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row =
                dgvCards.Rows[e.RowIndex];

            ShowCard(row);
        }

        // Secilmis kartin melumatlari
        private void ShowCard(DataGridViewRow row)
        {
            selectedId =
                Convert.ToInt32(row.Cells["Id"].Value);

            lblCardNumber.Text =
                row.Cells["CardNumber"].Value.ToString();

            decimal balance =
                Convert.ToDecimal(row.Cells["Balance"].Value);

            lblBalance.Text =
                balance.ToString("0.00") + " ₼";

            string status =
                row.Cells["Status"].Value.ToString();

            lblStatus.Text = status;

            if (status == "Aktiv")
            {
                lblStatus.ForeColor = Color.LightGreen;
                btnToggle.Text = "Blokla";
            }
            else
            {
                lblStatus.ForeColor = Color.LightCoral;
                btnToggle.Text = "Aktiv et";
            }
        }

        // KARTIN BALANSINI ARTIRMAQ
        private void BtnAddBalance_Click(
            object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show(
                    "Əvvəlcə cədvəldən kart seçin!");

                return;
            }

            // Meblegi yoxlayiriq
            decimal amount;

            string text =
                txtAmount.Text.Trim().Replace(',', '.');

            if (!decimal.TryParse(
                text,
                NumberStyles.AllowDecimalPoint |
                NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture,
                out amount))
            {
                MessageBox.Show(
                    "Məbləği düzgün daxil edin!",
                    "Xəta",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtAmount.Focus();

                return;
            }

            // Menfi ve sifir meblegin qarsisini aliriq
            if (amount <= 0)
            {
                MessageBox.Show(
                    "Məbləğ sıfırdan böyük olmalıdır!",
                    "Xəta",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtAmount.Focus();

                return;
            }

            // Qepiklerin duzgun daxil edilmesi
            if (amount < 0.01M ||
                decimal.Round(amount, 2) != amount)
            {
                MessageBox.Show(
                    "Məbləği maksimum iki kəsr rəqəmi ilə daxil edin!");

                return;
            }

            if (amount > 10000)
            {
                MessageBox.Show(
                    "Məbləğ 10000 manatdan çox ola bilməz!");

                return;
            }

            // Bloklanmis kartin balansini artirmaq olmaz
            if (lblStatus.Text != "Aktiv")
            {
                MessageBox.Show(
                    "Kart bloklanıb! Əvvəlcə kartı aktivləşdirin!");

                return;
            }

            int cardId = selectedId;

            try
            {
                using SqlConnection con =
                    new SqlConnection(connectionString);

                con.Open();

                using SqlTransaction transaction =
                    con.BeginTransaction();

                string query =
                    "UPDATE MetroCards " +
                    "SET Balance = Balance + @amount " +
                    "WHERE Id = @id AND Status = N'Aktiv'";

                SqlCommand cmd =
                    new SqlCommand(query, con, transaction);

                cmd.Parameters.AddWithValue(
                    "@amount", amount);

                cmd.Parameters.AddWithValue(
                    "@id", cardId);

                int result = cmd.ExecuteNonQuery();

                if (result == 0)
                {
                    transaction.Rollback();

                    MessageBox.Show(
                        "Kart bloklanıb və ya mövcud deyil!");

                    return;
                }

                // Balans artirma tarixcesini saxlayiriq
                string historyQuery =
                    "INSERT INTO [Transactions] " +
                    "(CardId, Amount, TransactionType) " +
                    "VALUES (@id, @amount, N'Balans artırma')";

                SqlCommand historyCmd =
                    new SqlCommand(
                        historyQuery, con, transaction);

                historyCmd.Parameters.AddWithValue(
                    "@id", cardId);

                historyCmd.Parameters.AddWithValue(
                    "@amount", amount);

                historyCmd.ExecuteNonQuery();

                transaction.Commit();

                MessageBox.Show(
                    "Balans " + amount.ToString("0.00") +
                    " ₼ artırıldı!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }

            txtAmount.Clear();

            LoadCards(cardId);
        }

        // KARTI BLOKLAMAQ VE AKTIVLESDIRMEK
        private void BtnToggle_Click(
            object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Əvvəlcə kart seçin!");
                return;
            }

            int cardId = selectedId;

            string newStatus;

            if (lblStatus.Text == "Aktiv")
            {
                newStatus = "Bloklanıb";
            }
            else
            {
                newStatus = "Aktiv";
            }

            try
            {
                using SqlConnection con =
                    new SqlConnection(connectionString);

                con.Open();

                string query =
                    "UPDATE MetroCards SET Status = @status " +
                    "WHERE Id = @id";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@status", newStatus);

                cmd.Parameters.AddWithValue(
                    "@id", cardId);

                int result = cmd.ExecuteNonQuery();

                if (result == 0)
                {
                    MessageBox.Show("Kart tapılmadı!");
                }
                else if (newStatus == "Aktiv")
                {
                    MessageBox.Show("Kart aktivləşdirildi!");
                }
                else
                {
                    MessageBox.Show("Kart bloklandı!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            LoadCards(cardId);
        }

        // KARTI SILMEK
        private void BtnDelete_Click(
            object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Əvvəlcə kart seçin!");
                return;
            }

            // Istifadeciden tesdiq aliriq
            DialogResult result = MessageBox.Show(
                "Seçilmiş metro kartını silmək istəyirsiniz?\n\n" +
                "Kart nömrəsi: " + lblCardNumber.Text +
                "\nCari balans: " + lblBalance.Text +
                "\n\nDiqqət! Kartın bütün balansı və " +
                "əməliyyat tarixçəsi də silinəcək.\n" +
                "Bu əməliyyatı geri qaytarmaq mümkün deyil!",
                "Kartı sil",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (result != DialogResult.Yes)
            {
                return;
            }

            int cardId = selectedId;

            try
            {
                using SqlConnection con =
                    new SqlConnection(connectionString);

                con.Open();

                using SqlTransaction transaction =
                    con.BeginTransaction();

                // Evvelce kartin emeliyyat tarixcesini silirik
                string historyQuery =
                    "DELETE FROM [Transactions] " +
                    "WHERE CardId = @id";

                SqlCommand historyCmd =
                    new SqlCommand(
                        historyQuery, con, transaction);

                historyCmd.Parameters.AddWithValue(
                    "@id", cardId);

                historyCmd.ExecuteNonQuery();

                // Sonra kartin ozunu silirik
                string cardQuery =
                    "DELETE FROM MetroCards WHERE Id = @id";

                SqlCommand cardCmd =
                    new SqlCommand(
                        cardQuery, con, transaction);

                cardCmd.Parameters.AddWithValue(
                    "@id", cardId);

                int deleted = cardCmd.ExecuteNonQuery();

                if (deleted == 0)
                {
                    transaction.Rollback();

                    MessageBox.Show("Kart tapılmadı!");

                    return;
                }

                transaction.Commit();

                MessageBox.Show(
                    "Metro kartı uğurla silindi!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }

            LoadCards();
        }

        // Kart melumatlarini temizlemek
        private void ClearCard()
        {
            selectedId = 0;

            lblCardNumber.Text = "Kart seçilməyib";
            lblBalance.Text = "0.00 ₼";
            lblStatus.Text = "---";
            lblStatus.ForeColor = Color.Silver;

            btnToggle.Text = "Blokla";
        }

        // Kart nomresine gore axtaris
        private void TxtSearch_TextChanged(
            object sender, EventArgs e)
        {
            LoadCards();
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

    // Metro kartlarini Form2 ile birlesdiririk
    public partial class Form2 : Form
    {
        private void BtnCards_Click(
            object sender, EventArgs e)
        {
            loading = true;

            ClearContent();

            SelectMenu(btnCards);

            lblTitle.Text = "Metro kartlarının idarə edilməsi";

            lblWelcome.Text =
                "Metro kartları, balans və ödəniş əməliyyatları";

            MetroCards cards = new MetroCards();

            content.Controls.Add(cards);
        }
    }
}
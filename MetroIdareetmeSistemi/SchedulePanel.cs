using Microsoft.Data.SqlClient;
using System.Data;
using System.Globalization;

namespace MetroIdareetmeSistemi
{
    public class SchedulePanel : Panel
    {
        string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=MetroDB;Integrated Security=True;TrustServerCertificate=True";

        Color dark = Color.FromArgb(11, 20, 38);
        Color panelColor = Color.FromArgb(27, 41, 64);
        Color blue = Color.FromArgb(37, 99, 235);

        ComboBox cmbTrain = new ComboBox();
        ComboBox cmbFrom = new ComboBox();
        ComboBox cmbTo = new ComboBox();

        DateTimePicker dtpTime = new DateTimePicker();

        TextBox txtInterval = new TextBox();
        TextBox txtSearch = new TextBox();

        Label lblCount = new Label();

        DataGridView dgvSchedule = new DataGridView();

        int selectedId = 0;
        bool loading = true;

        public SchedulePanel()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = dark;
            this.ForeColor = Color.White;
            this.AutoScroll = true;

            DesignSchedule();

            LoadTrains();
            LoadStations();

            loading = false;

            LoadSchedule();
        }

        // HEREKET CEDVELININ DIZAYNI
        private void DesignSchedule()
        {
            Panel inputPanel = new Panel();

            inputPanel.Location = new Point(25, 25);
            inputPanel.Size = new Size(900, 245);
            inputPanel.BackColor = panelColor;

            // Qatar secimi
            CreateLabel(
                inputPanel, "Qatarı seçin", 20, 15);

            DesignComboBox(
                cmbTrain, inputPanel, 20, 45, 260);

            cmbTrain.SelectedIndexChanged +=
                CmbTrain_SelectedIndexChanged;

            // Cixis saati
            CreateLabel(
                inputPanel, "Çıxış saatı", 310, 15);

            dtpTime.Location = new Point(310, 45);
            dtpTime.Size = new Size(250, 35);

            dtpTime.Format =
                DateTimePickerFormat.Custom;

            dtpTime.CustomFormat = "HH:mm";
            dtpTime.ShowUpDown = true;

            dtpTime.Value =
                DateTime.Today.AddHours(8);

            inputPanel.Controls.Add(dtpTime);

            // Hereket intervali
            CreateLabel(
                inputPanel, "Hərəkət intervalı (dəq.)",
                590, 15);

            DesignTextBox(
                txtInterval, inputPanel, 590, 45, 280);

            txtInterval.Text = "2.50";
            txtInterval.MaxLength = 10;

            // Baslangic stansiya
            CreateLabel(
                inputPanel, "Başlanğıc stansiya",
                20, 95);

            DesignComboBox(
                cmbFrom, inputPanel, 20, 125, 420);

            // Son stansiya
            CreateLabel(
                inputPanel, "Son stansiya",
                460, 95);

            DesignComboBox(
                cmbTo, inputPanel, 460, 125, 410);

            // Emeliyyat duymeleri
            Button btnAdd = CreateButton(
                inputPanel, "Əlavə et",
                20, 180, Color.SeaGreen);

            Button btnUpdate = CreateButton(
                inputPanel, "Dəyişdir",
                240, 180, Color.RoyalBlue);

            Button btnDelete = CreateButton(
                inputPanel, "Sil",
                460, 180, Color.Firebrick);

            Button btnClear = CreateButton(
                inputPanel, "Təmizlə",
                680, 180, Color.SlateGray);

            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click += BtnClear_Click;

            this.Controls.Add(inputPanel);

            // Axtaris
            CreateLabel(
                this, "Qatar və ya stansiya axtar:",
                25, 285);

            DesignTextBox(
                txtSearch, this, 25, 315, 600);

            txtSearch.TextChanged +=
                TxtSearch_TextChanged;

            lblCount.Text = "Cədvəl sayı: 0";

            lblCount.ForeColor = Color.DeepSkyBlue;
            lblCount.Location = new Point(650, 318);
            lblCount.AutoSize = true;

            this.Controls.Add(lblCount);

            // Hereket cedveli
            dgvSchedule.Location = new Point(25, 365);
            dgvSchedule.Size = new Size(900, 400);

            DesignGrid();

            dgvSchedule.CellClick +=
                DgvSchedule_CellClick;

            this.Controls.Add(dgvSchedule);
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

        // TextBox dizayni
        private void DesignTextBox(
            TextBox txt, Panel parent,
            int x, int y, int width)
        {
            txt.Location = new Point(x, y);
            txt.Size = new Size(width, 35);
            txt.BackColor = dark;
            txt.ForeColor = Color.White;
            txt.BorderStyle = BorderStyle.FixedSingle;

            parent.Controls.Add(txt);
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

            cmb.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmb.BindingContext = new BindingContext();

            parent.Controls.Add(cmb);
        }

        // Duymelerin yaradılması
        private Button CreateButton(
            Panel parent, string text,
            int x, int y, Color color)
        {
            Button btn = new Button();

            btn.Text = text;
            btn.Location = new Point(x, y);
            btn.Size = new Size(190, 45);
            btn.BackColor = color;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;

            parent.Controls.Add(btn);

            return btn;
        }

        // Cedvelin dizayni
        private void DesignGrid()
        {
            dgvSchedule.BackgroundColor = panelColor;
            dgvSchedule.BorderStyle = BorderStyle.None;

            dgvSchedule.GridColor =
                Color.FromArgb(51, 65, 85);

            dgvSchedule.ReadOnly = true;
            dgvSchedule.AllowUserToAddRows = false;
            dgvSchedule.AllowUserToDeleteRows = false;
            dgvSchedule.RowHeadersVisible = false;
            dgvSchedule.MultiSelect = false;

            dgvSchedule.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvSchedule.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvSchedule.EnableHeadersVisualStyles = false;

            dgvSchedule.ColumnHeadersDefaultCellStyle.BackColor =
                blue;

            dgvSchedule.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvSchedule.DefaultCellStyle.BackColor =
                panelColor;

            dgvSchedule.DefaultCellStyle.ForeColor =
                Color.White;

            dgvSchedule.DefaultCellStyle.SelectionBackColor =
                blue;

            dgvSchedule.DefaultCellStyle.SelectionForeColor =
                Color.White;

            dgvSchedule.ColumnHeadersHeight = 45;
            dgvSchedule.RowTemplate.Height = 35;

            dgvSchedule.BindingContext =
                new BindingContext();

            dgvSchedule.AutoGenerateColumns = true;
        }

        // QATARLARIN SQL-DEN OXUNMASI
        private void LoadTrains()
        {
            try
            {
                using SqlConnection con =
                    new SqlConnection(connectionString);

                string query =
                    "SELECT Trains.Id, Trains.LineId, " +
                    "Trains.Status, " +
                    "Trains.TrainNumber + N' — ' + Lines.Name " +
                    "AS TrainName " +
                    "FROM Trains " +
                    "INNER JOIN Lines " +
                    "ON Trains.LineId = Lines.Id " +
                    "ORDER BY Trains.Id";

                SqlDataAdapter adapter =
                    new SqlDataAdapter(query, con);

                DataTable dt = new DataTable();

                adapter.Fill(dt);

                cmbTrain.DisplayMember = "TrainName";
                cmbTrain.ValueMember = "Id";
                cmbTrain.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Qatar secimi deyisende
        private void CmbTrain_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (!loading)
            {
                LoadStations();
            }
        }

        // QATARIN XETTINE UYGUN STANSIYALAR
        private void LoadStations()
        {
            cmbFrom.DataSource = null;
            cmbTo.DataSource = null;

            if (cmbTrain.SelectedItem == null)
            {
                return;
            }

            DataRowView train =
                (DataRowView)cmbTrain.SelectedItem;

            int lineId =
                Convert.ToInt32(train["LineId"]);

            try
            {
                using SqlConnection con =
                    new SqlConnection(connectionString);

                string query =
                    "SELECT Id, Name FROM Stations " +
                    "WHERE LineId = @line " +
                    "AND Status = N'Aktiv' " +
                    "ORDER BY ISNULL(MapOrder, Id), Id";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@line", lineId);

                SqlDataAdapter adapter =
                    new SqlDataAdapter(cmd);

                DataTable dt = new DataTable();

                adapter.Fill(dt);

                // Baslangic stansiyalar
                cmbFrom.DisplayMember = "Name";
                cmbFrom.ValueMember = "Id";
                cmbFrom.DataSource = dt;

                // Son stansiyalar
                cmbTo.DisplayMember = "Name";
                cmbTo.ValueMember = "Id";
                cmbTo.DataSource = dt.Copy();

                if (cmbTo.Items.Count > 1)
                {
                    cmbTo.SelectedIndex =
                        cmbTo.Items.Count - 1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // HEREKET CEDVELININ SQL-DEN OXUNMASI
        private void LoadSchedule()
        {
            if (loading)
            {
                return;
            }

            try
            {
                using SqlConnection con =
                    new SqlConnection(connectionString);

                string query =
                    "SELECT sc.Id, sc.TrainId, " +
                    "t.TrainNumber, l.Name AS LineName, " +
                    "s1.Name AS FromStation, " +
                    "s2.Name AS ToStation, " +
                    "CONVERT(VARCHAR(5), sc.DepartureTime, 108) " +
                    "AS DepartureTime, " +
                    "sc.IntervalMinutes, " +
                    "sc.FromStationId, sc.ToStationId " +
                    "FROM [Schedule] sc " +
                    "LEFT JOIN Trains t ON sc.TrainId = t.Id " +
                    "LEFT JOIN Lines l ON t.LineId = l.Id " +
                    "LEFT JOIN Stations s1 " +
                    "ON sc.FromStationId = s1.Id " +
                    "LEFT JOIN Stations s2 " +
                    "ON sc.ToStationId = s2.Id " +
                    "WHERE ISNULL(t.TrainNumber, '') LIKE @search " +
                    "OR l.Name LIKE @search " +
                    "OR s1.Name LIKE @search " +
                    "OR s2.Name LIKE @search " +
                    "ORDER BY sc.DepartureTime";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@search",
                    "%" + txtSearch.Text.Trim() + "%");

                SqlDataAdapter adapter =
                    new SqlDataAdapter(cmd);

                DataTable dt = new DataTable();

                adapter.Fill(dt);

                dgvSchedule.DataSource = dt;

                dgvSchedule.Columns["Id"].HeaderText =
                    "ID";

                dgvSchedule.Columns["TrainNumber"].HeaderText =
                    "Qatar";

                dgvSchedule.Columns["LineName"].HeaderText =
                    "Metro xətti";

                dgvSchedule.Columns["FromStation"].HeaderText =
                    "Başlanğıc";

                dgvSchedule.Columns["ToStation"].HeaderText =
                    "Son stansiya";

                dgvSchedule.Columns["DepartureTime"].HeaderText =
                    "Çıxış saatı";

                dgvSchedule.Columns["IntervalMinutes"].HeaderText =
                    "İnterval (dəq.)";

                dgvSchedule.Columns["IntervalMinutes"]
                    .DefaultCellStyle.Format = "0.00";

                dgvSchedule.Columns["TrainId"].Visible = false;

                dgvSchedule.Columns["FromStationId"].Visible =
                    false;

                dgvSchedule.Columns["ToStationId"].Visible =
                    false;

                dgvSchedule.Columns["Id"].FillWeight = 30;

                lblCount.Text =
                    "Cədvəl sayı: " + dt.Rows.Count;

                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Yeni cedvel elave etmek
        private void BtnAdd_Click(
            object sender, EventArgs e)
        {
            SaveSchedule(false);
        }

        // Cedveli deyisdirmek
        private void BtnUpdate_Click(
            object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show(
                    "Əvvəlcə cədvəldən məlumat seçin!");

                return;
            }

            SaveSchedule(true);
        }

        // CEDVELI ELAVE ETMEK VE DEYISDIRMEK
        private void SaveSchedule(bool update)
        {
            // Secimlerin yoxlanilmasi
            if (cmbTrain.SelectedValue == null ||
                cmbFrom.SelectedValue == null ||
                cmbTo.SelectedValue == null)
            {
                MessageBox.Show(
                    "Qatarı və stansiyaları seçin!");

                return;
            }

            int trainId =
                Convert.ToInt32(cmbTrain.SelectedValue);

            int fromId =
                Convert.ToInt32(cmbFrom.SelectedValue);

            int toId =
                Convert.ToInt32(cmbTo.SelectedValue);

            // Eyni stansiyani secmek olmaz
            if (fromId == toId)
            {
                MessageBox.Show(
                    "Başlanğıc və son stansiya eyni ola bilməz!");

                return;
            }

            // Qatarin veziyyetini yoxlayiriq
            DataRowView train =
                (DataRowView)cmbTrain.SelectedItem;

            if (train["Status"].ToString() != "Aktiv")
            {
                MessageBox.Show(
                    "Yalnız aktiv qatar üçün hərəkət cədvəli yaradıla bilər!");

                return;
            }

            // Intervalin yoxlanilmasi
            decimal interval;

            string text =
                txtInterval.Text.Trim().Replace(',', '.');

            if (!decimal.TryParse(
                text,
                NumberStyles.AllowDecimalPoint |
                NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture,
                out interval))
            {
                MessageBox.Show(
                    "Hərəkət intervalını düzgün daxil edin!");

                return;
            }

            if (interval <= 0)
            {
                MessageBox.Show(
                    "Hərəkət intervalı sıfırdan böyük olmalıdır!");

                return;
            }

            if (interval > 999.99M ||
                decimal.Round(interval, 2) != interval)
            {
                MessageBox.Show(
                    "İntervalı düzgün daxil edin!");

                return;
            }

            // Secilmis saat
            TimeSpan departure = new TimeSpan(
                dtpTime.Value.Hour,
                dtpTime.Value.Minute,
                0);

            try
            {
                using SqlConnection con =
                    new SqlConnection(connectionString);

                con.Open();

                string query;

                if (update)
                {
                    // Cedveli deyisirik
                    query =
                        "UPDATE [Schedule] SET " +
                        "TrainId = @train, " +
                        "FromStationId = @from, " +
                        "ToStationId = @to, " +
                        "DepartureTime = @time, " +
                        "IntervalMinutes = @interval " +
                        "WHERE Id = @id";
                }
                else
                {
                    // Yeni cedvel elave edirik
                    query =
                        "INSERT INTO [Schedule] " +
                        "(TrainId, FromStationId, ToStationId, " +
                        "DepartureTime, IntervalMinutes) " +
                        "VALUES (@train, @from, @to, " +
                        "@time, @interval)";
                }

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@train", trainId);

                cmd.Parameters.AddWithValue(
                    "@from", fromId);

                cmd.Parameters.AddWithValue(
                    "@to", toId);

                cmd.Parameters.Add(
                    "@time", SqlDbType.Time).Value = departure;

                cmd.Parameters.AddWithValue(
                    "@interval", interval);

                if (update)
                {
                    cmd.Parameters.AddWithValue(
                        "@id", selectedId);
                }

                int result = cmd.ExecuteNonQuery();

                if (result == 0)
                {
                    MessageBox.Show(
                        "Hərəkət cədvəli tapılmadı!");
                }
                else if (update)
                {
                    MessageBox.Show(
                        "Hərəkət cədvəli dəyişdirildi!");
                }
                else
                {
                    MessageBox.Show(
                        "Yeni hərəkət cədvəli əlavə edildi!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }

            LoadSchedule();
        }

        // CEDVELDEN MELUMAT SECMEK
        private void DgvSchedule_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row =
                dgvSchedule.Rows[e.RowIndex];

            selectedId =
                Convert.ToInt32(row.Cells["Id"].Value);

            if (row.Cells["TrainId"].Value != DBNull.Value)
            {
                cmbTrain.SelectedValue =
                    row.Cells["TrainId"].Value;
            }
            else
            {
                cmbTrain.SelectedIndex = -1;
            }

            // Qatarin stansiyalarini yeniden yukleyirik
            LoadStations();

            if (row.Cells["FromStationId"].Value != DBNull.Value)
            {
                cmbFrom.SelectedValue =
                    row.Cells["FromStationId"].Value;
            }
            else
            {
                cmbFrom.SelectedIndex = -1;
            }

            if (row.Cells["ToStationId"].Value != DBNull.Value)
            {
                cmbTo.SelectedValue =
                    row.Cells["ToStationId"].Value;
            }
            else
            {
                cmbTo.SelectedIndex = -1;
            }

            // Cixis vaxtini gosteririk
            TimeSpan departure;

            if (TimeSpan.TryParse(
                row.Cells["DepartureTime"].Value.ToString(),
                out departure))
            {
                dtpTime.Value =
                    DateTime.Today.Add(departure);
            }
            else
            {
                dtpTime.Value =
                    DateTime.Today.AddHours(8);
            }

            txtInterval.Text =
                row.Cells["IntervalMinutes"].Value.ToString();
        }

        // HEREKET CEDVELINI SILMEK
        private void BtnDelete_Click(
            object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show(
                    "Əvvəlcə silinəcək məlumatı seçin!");

                return;
            }

            DialogResult result = MessageBox.Show(
                "Seçilmiş hərəkət cədvəlini silmək istəyirsiniz?",
                "Cədvəli sil",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using SqlConnection con =
                    new SqlConnection(connectionString);

                con.Open();

                string query =
                    "DELETE FROM [Schedule] WHERE Id = @id";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@id", selectedId);

                int deleted = cmd.ExecuteNonQuery();

                if (deleted == 0)
                {
                    MessageBox.Show(
                        "Məlumat tapılmadı!");
                }
                else
                {
                    MessageBox.Show(
                        "Hərəkət cədvəli silindi!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }

            LoadSchedule();
        }

        // Xanalari temizlemek
        private void ClearInputs()
        {
            selectedId = 0;

            if (cmbTrain.Items.Count > 0)
            {
                cmbTrain.SelectedIndex = 0;
            }

            if (cmbFrom.Items.Count > 0)
            {
                cmbFrom.SelectedIndex = 0;
            }

            if (cmbTo.Items.Count > 1)
            {
                cmbTo.SelectedIndex =
                    cmbTo.Items.Count - 1;
            }

            dtpTime.Value =
                DateTime.Today.AddHours(8);

            txtInterval.Text = "2.50";

            dgvSchedule.ClearSelection();
        }

        // Temizle duymesi
        private void BtnClear_Click(
            object sender, EventArgs e)
        {
            ClearInputs();
        }

        // Qatar ve stansiya axtarisi
        private void TxtSearch_TextChanged(
            object sender, EventArgs e)
        {
            LoadSchedule();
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

    // HEREKET CEDVELINI FORM2 ILE BIRLESDIRMEK
    public partial class Form2 : Form
    {
        private void BtnSchedule_Click(
            object sender, EventArgs e)
        {
            loading = true;

            ClearContent();

            SelectMenu(btnSchedule);

            lblTitle.Text = "Qatarların hərəkət cədvəli";

            lblWelcome.Text =
                "Metro qatarlarının marşrut və saatlarının idarə edilməsi";

            SchedulePanel schedule =
                new SchedulePanel();

            content.Controls.Add(schedule);
        }
    }
}
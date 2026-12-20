using Microsoft.Data.SqlClient;
using System.Data;
using System.Globalization;

namespace MetroIdareetmeSistemi
{
    public class EmployeesPanel : Panel
    {
        string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=MetroDB;Integrated Security=True;TrustServerCertificate=True";

        Color dark = Color.FromArgb(11, 20, 38);
        Color panelColor = Color.FromArgb(27, 41, 64);
        Color blue = Color.FromArgb(37, 99, 235);

        DataGridView dgvEmployees = new DataGridView();

        TextBox txtFirstName = new TextBox();
        TextBox txtLastName = new TextBox();
        TextBox txtPosition = new TextBox();
        TextBox txtSalary = new TextBox();
        TextBox txtPhone = new TextBox();
        TextBox txtSearch = new TextBox();

        ComboBox cmbStation = new ComboBox();
        ComboBox cmbShift = new ComboBox();
        ComboBox cmbFilter = new ComboBox();

        Label lblCount = new Label();
        Label lblSalary = new Label();

        int selectedId = 0;
        bool loading = true;

        public EmployeesPanel()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = dark;
            this.ForeColor = Color.White;
            this.AutoScroll = true;

            DesignEmployees();

            LoadStations();

            loading = false;

            LoadEmployees();
            LoadStatistics();
        }

        // ISCILER BOLMESININ DIZAYNI
        private void DesignEmployees()
        {
            // Statistik melumatlar
            Panel statsPanel = new Panel();

            statsPanel.Location = new Point(25, 20);
            statsPanel.Size = new Size(900, 80);
            statsPanel.BackColor = panelColor;

            lblCount.Text = "İşçi sayı: 0";

            lblCount.Font = new Font(
                "Segoe UI", 16, FontStyle.Bold);

            lblCount.ForeColor = Color.DeepSkyBlue;
            lblCount.Location = new Point(20, 20);
            lblCount.AutoSize = true;

            statsPanel.Controls.Add(lblCount);

            lblSalary.Text = "Ümumi aylıq maaş: 0.00 ₼";

            lblSalary.Font = new Font(
                "Segoe UI", 16, FontStyle.Bold);

            lblSalary.ForeColor = Color.LightGreen;
            lblSalary.Location = new Point(400, 20);
            lblSalary.AutoSize = true;

            statsPanel.Controls.Add(lblSalary);

            this.Controls.Add(statsPanel);

            // Melumat daxil etme paneli
            Panel inputPanel = new Panel();

            inputPanel.Location = new Point(25, 120);
            inputPanel.Size = new Size(900, 245);
            inputPanel.BackColor = panelColor;

            // Ad
            CreateLabel(inputPanel, "Ad", 20, 15);

            DesignTextBox(
                txtFirstName, inputPanel, 20, 45, 260);

            txtFirstName.MaxLength = 50;

            // Soyad
            CreateLabel(inputPanel, "Soyad", 310, 15);

            DesignTextBox(
                txtLastName, inputPanel, 310, 45, 260);

            txtLastName.MaxLength = 50;

            // Vezife
            CreateLabel(inputPanel, "Vəzifə", 600, 15);

            DesignTextBox(
                txtPosition, inputPanel, 600, 45, 280);

            txtPosition.MaxLength = 50;

            // Maas
            CreateLabel(inputPanel, "Maaş (₼)", 20, 95);

            DesignTextBox(
                txtSalary, inputPanel, 20, 125, 170);

            txtSalary.MaxLength = 15;

            // Telefon
            CreateLabel(inputPanel, "Telefon", 210, 95);

            DesignTextBox(
                txtPhone, inputPanel, 210, 125, 170);

            txtPhone.MaxLength = 25;

            // Islediyi stansiya
            CreateLabel(
                inputPanel, "İşlədiyi stansiya", 400, 95);

            DesignComboBox(
                cmbStation, inputPanel, 400, 125, 280);

            // Is novbesi
            CreateLabel(
                inputPanel, "İş növbəsi", 700, 95);

            DesignComboBox(
                cmbShift, inputPanel, 700, 125, 180);

            cmbShift.Items.Add("Gündüz");
            cmbShift.Items.Add("Gecə");
            cmbShift.Items.Add("Növbəli");

            cmbShift.SelectedIndex = 0;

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
                this, "İşçi axtar:", 25, 380);

            DesignTextBox(
                txtSearch, this, 25, 410, 420);

            txtSearch.TextChanged += TxtSearch_TextChanged;

            // Stansiyaya gore filtr
            CreateLabel(
                this, "Stansiyaya görə filtr:", 475, 380);

            DesignComboBox(
                cmbFilter, this, 475, 410, 450);

            cmbFilter.SelectedIndexChanged +=
                CmbFilter_SelectedIndexChanged;

            // Cedvel
            dgvEmployees.Location = new Point(25, 465);
            dgvEmployees.Size = new Size(900, 360);

            DesignGrid();

            dgvEmployees.CellClick += DgvEmployees_CellClick;

            this.Controls.Add(dgvEmployees);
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

        // DataGridView dizayni
        private void DesignGrid()
        {
            dgvEmployees.BackgroundColor = panelColor;
            dgvEmployees.BorderStyle = BorderStyle.None;

            dgvEmployees.GridColor =
                Color.FromArgb(51, 65, 85);

            dgvEmployees.ReadOnly = true;
            dgvEmployees.AllowUserToAddRows = false;
            dgvEmployees.AllowUserToDeleteRows = false;
            dgvEmployees.RowHeadersVisible = false;
            dgvEmployees.MultiSelect = false;

            dgvEmployees.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvEmployees.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvEmployees.EnableHeadersVisualStyles = false;

            dgvEmployees.ColumnHeadersDefaultCellStyle.BackColor =
                blue;

            dgvEmployees.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvEmployees.DefaultCellStyle.BackColor =
                panelColor;

            dgvEmployees.DefaultCellStyle.ForeColor =
                Color.White;

            dgvEmployees.DefaultCellStyle.SelectionBackColor =
                blue;

            dgvEmployees.DefaultCellStyle.SelectionForeColor =
                Color.White;

            dgvEmployees.ColumnHeadersHeight = 45;
            dgvEmployees.RowTemplate.Height = 35;

            dgvEmployees.BindingContext = new BindingContext();
            dgvEmployees.AutoGenerateColumns = true;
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
                    "ORDER BY Stations.Id";

                SqlDataAdapter adapter =
                    new SqlDataAdapter(query, con);

                DataTable dt = new DataTable();

                adapter.Fill(dt);

                // Iscinin islediyi stansiya
                cmbStation.DisplayMember = "StationName";
                cmbStation.ValueMember = "Id";
                cmbStation.DataSource = dt;

                // Filtr ucun stansiyalar
                DataTable filterTable = dt.Copy();

                DataRow allStations = filterTable.NewRow();

                allStations["Id"] = 0;

                allStations["StationName"] =
                    "Bütün stansiyalar";

                filterTable.Rows.InsertAt(allStations, 0);

                cmbFilter.DisplayMember = "StationName";
                cmbFilter.ValueMember = "Id";
                cmbFilter.DataSource = filterTable;

                cmbFilter.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // ISCILERIN SQL-DEN OXUNMASI
        private void LoadEmployees()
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
                    "SELECT Employees.Id, " +
                    "Employees.FirstName, Employees.LastName, " +
                    "Employees.[Position], Employees.Salary, " +
                    "Employees.Phone, " +
                    "ISNULL(Stations.Name + N' — ' + Lines.Name, " +
                    "N'---') AS StationName, " +
                    "Employees.WorkShift, Employees.StationId " +
                    "FROM Employees " +
                    "LEFT JOIN Stations " +
                    "ON Employees.StationId = Stations.Id " +
                    "LEFT JOIN Lines " +
                    "ON Stations.LineId = Lines.Id " +
                    "WHERE (Employees.FirstName LIKE @search " +
                    "OR Employees.LastName LIKE @search " +
                    "OR Employees.FirstName + N' ' + " +
                    "Employees.LastName LIKE @search " +
                    "OR Employees.[Position] LIKE @search " +
                    "OR Employees.Phone LIKE @search) " +
                    "AND (@station = 0 OR Employees.StationId = @station) " +
                    "ORDER BY Employees.Id DESC";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@search",
                    "%" + txtSearch.Text.Trim() + "%");

                int stationId = 0;

                if (cmbFilter.SelectedValue != null)
                {
                    stationId = Convert.ToInt32(
                        cmbFilter.SelectedValue);
                }

                cmd.Parameters.AddWithValue(
                    "@station", stationId);

                SqlDataAdapter adapter =
                    new SqlDataAdapter(cmd);

                DataTable dt = new DataTable();

                adapter.Fill(dt);

                dgvEmployees.DataSource = dt;

                dgvEmployees.Columns["Id"].HeaderText = "ID";

                dgvEmployees.Columns["FirstName"].HeaderText =
                    "Ad";

                dgvEmployees.Columns["LastName"].HeaderText =
                    "Soyad";

                dgvEmployees.Columns["Position"].HeaderText =
                    "Vəzifə";

                dgvEmployees.Columns["Salary"].HeaderText =
                    "Maaş (₼)";

                dgvEmployees.Columns["Phone"].HeaderText =
                    "Telefon";

                dgvEmployees.Columns["StationName"].HeaderText =
                    "Stansiya";

                dgvEmployees.Columns["WorkShift"].HeaderText =
                    "İş növbəsi";

                dgvEmployees.Columns["StationId"].Visible =
                    false;

                dgvEmployees.Columns["Id"].FillWeight = 35;

                dgvEmployees.Columns["StationName"].FillWeight =
                    160;

                dgvEmployees.Columns["Salary"]
                    .DefaultCellStyle.Format = "0.00";

                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // ISCILERIN STATISTIK MELUMATLARI
        private void LoadStatistics()
        {
            try
            {
                using SqlConnection con =
                    new SqlConnection(connectionString);

                con.Open();

                string query =
                    "SELECT COUNT(*) AS EmployeeCount, " +
                    "ISNULL(SUM(Salary), 0) AS TotalSalary " +
                    "FROM Employees";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                SqlDataReader reader =
                    cmd.ExecuteReader();

                if (reader.Read())
                {
                    int count =
                        Convert.ToInt32(reader["EmployeeCount"]);

                    decimal salary =
                        Convert.ToDecimal(reader["TotalSalary"]);

                    lblCount.Text =
                        "İşçi sayı: " + count;

                    lblSalary.Text =
                        "Ümumi aylıq maaş: " +
                        salary.ToString("0.00") + " ₼";
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Yeni isci elave etmek
        private void BtnAdd_Click(
            object sender, EventArgs e)
        {
            SaveEmployee(false);
        }

        // Isci melumatlarini deyismek
        private void BtnUpdate_Click(
            object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show(
                    "Əvvəlcə cədvəldən işçi seçin!");

                return;
            }

            SaveEmployee(true);
        }

        // ISCI ELAVE ETMEK VE DEYISDIRMEK
        private void SaveEmployee(bool update)
        {
            // Xanalari yoxlayiriq
            if (txtFirstName.Text.Trim() == "" ||
                txtLastName.Text.Trim() == "" ||
                txtPosition.Text.Trim() == "" ||
                cmbStation.SelectedValue == null ||
                cmbShift.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Bütün vacib xanaları doldurun!");

                return;
            }

            // Maas yoxlanilir
            decimal salary;

            string salaryText =
                txtSalary.Text.Trim().Replace(',', '.');

            if (!decimal.TryParse(
                salaryText,
                NumberStyles.AllowDecimalPoint |
                NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture,
                out salary))
            {
                MessageBox.Show(
                    "Maaşı düzgün daxil edin!");

                txtSalary.Focus();

                return;
            }

            if (salary < 0)
            {
                MessageBox.Show(
                    "Maaş mənfi ola bilməz!");

                txtSalary.Focus();

                return;
            }

            if (salary > 99999999.99M ||
                decimal.Round(salary, 2) != salary)
            {
                MessageBox.Show(
                    "Maaş məbləğini düzgün daxil edin!");

                return;
            }

            try
            {
                using SqlConnection con =
                    new SqlConnection(connectionString);

                con.Open();

                string query;

                if (update)
                {
                    // Isci melumatlarini deyisirik
                    query =
                        "UPDATE Employees SET " +
                        "FirstName = @firstName, " +
                        "LastName = @lastName, " +
                        "[Position] = @position, " +
                        "Salary = @salary, " +
                        "Phone = @phone, " +
                        "StationId = @station, " +
                        "WorkShift = @shift " +
                        "WHERE Id = @id";
                }
                else
                {
                    // Yeni isci elave edirik
                    query =
                        "INSERT INTO Employees " +
                        "(FirstName, LastName, [Position], " +
                        "Salary, Phone, StationId, WorkShift) " +
                        "VALUES (@firstName, @lastName, @position, " +
                        "@salary, @phone, @station, @shift)";
                }

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@firstName", txtFirstName.Text.Trim());

                cmd.Parameters.AddWithValue(
                    "@lastName", txtLastName.Text.Trim());

                cmd.Parameters.AddWithValue(
                    "@position", txtPosition.Text.Trim());

                cmd.Parameters.AddWithValue(
                    "@salary", salary);

                cmd.Parameters.AddWithValue(
                    "@phone", txtPhone.Text.Trim());

                cmd.Parameters.AddWithValue(
                    "@station", cmbStation.SelectedValue);

                cmd.Parameters.AddWithValue(
                    "@shift", cmbShift.Text);

                if (update)
                {
                    cmd.Parameters.AddWithValue(
                        "@id", selectedId);
                }

                int result = cmd.ExecuteNonQuery();

                if (result == 0)
                {
                    MessageBox.Show("İşçi tapılmadı!");
                }
                else if (update)
                {
                    MessageBox.Show(
                        "İşçinin məlumatları dəyişdirildi!");
                }
                else
                {
                    MessageBox.Show(
                        "Yeni işçi uğurla əlavə edildi!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }

            LoadEmployees();
            LoadStatistics();
        }

        // CEDVELDEN ISCI SECMEK
        private void DgvEmployees_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row =
                dgvEmployees.Rows[e.RowIndex];

            selectedId =
                Convert.ToInt32(row.Cells["Id"].Value);

            txtFirstName.Text =
                row.Cells["FirstName"].Value.ToString();

            txtLastName.Text =
                row.Cells["LastName"].Value.ToString();

            txtPosition.Text =
                row.Cells["Position"].Value.ToString();

            txtSalary.Text =
                row.Cells["Salary"].Value.ToString();

            txtPhone.Text =
                row.Cells["Phone"].Value.ToString();

            if (row.Cells["StationId"].Value != DBNull.Value)
            {
                cmbStation.SelectedValue =
                    row.Cells["StationId"].Value;
            }
            else
            {
                cmbStation.SelectedIndex = -1;
            }

            cmbShift.SelectedIndex =
                cmbShift.FindStringExact(
                    row.Cells["WorkShift"].Value.ToString());
        }

        // ISCINI SILMEK
        private void BtnDelete_Click(
            object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show(
                    "Əvvəlcə silinəcək işçini seçin!");

                return;
            }

            DialogResult result = MessageBox.Show(
                "Seçilmiş işçini silmək istəyirsiniz?\n\n" +
                txtFirstName.Text + " " + txtLastName.Text,
                "İşçini sil",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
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
                    "DELETE FROM Employees WHERE Id = @id";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@id", selectedId);

                int deleted = cmd.ExecuteNonQuery();

                if (deleted == 0)
                {
                    MessageBox.Show("İşçi tapılmadı!");
                }
                else
                {
                    MessageBox.Show(
                        "İşçi uğurla silindi!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }

            LoadEmployees();
            LoadStatistics();
        }

        // Xanalari temizlemek
        private void ClearInputs()
        {
            txtFirstName.Clear();
            txtLastName.Clear();
            txtPosition.Clear();
            txtSalary.Clear();
            txtPhone.Clear();

            selectedId = 0;

            if (cmbStation.Items.Count > 0)
            {
                cmbStation.SelectedIndex = 0;
            }

            if (cmbShift.Items.Count > 0)
            {
                cmbShift.SelectedIndex = 0;
            }

            dgvEmployees.ClearSelection();
        }

        // Temizle duymesi
        private void BtnClear_Click(
            object sender, EventArgs e)
        {
            ClearInputs();
        }

        // Isci axtarmaq
        private void TxtSearch_TextChanged(
            object sender, EventArgs e)
        {
            LoadEmployees();
        }

        // Stansiyaya gore filtr
        private void CmbFilter_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            LoadEmployees();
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

    // ISCILER BOLMESINI FORM2 ILE BIRLESDIRMEK
    public partial class Form2 : Form
    {
        private void BtnEmployees_Click(
            object sender, EventArgs e)
        {
            loading = true;

            ClearContent();

            SelectMenu(btnEmployees);

            lblTitle.Text = "İşçilərin idarə edilməsi";

            lblWelcome.Text =
                "Metro işçilərinin məlumat bazası";

            EmployeesPanel employees =
                new EmployeesPanel();

            content.Controls.Add(employees);
        }
    }
}
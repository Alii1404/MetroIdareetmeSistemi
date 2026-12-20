using Microsoft.Data.SqlClient;
using System.Data;

namespace MetroIdareetmeSistemi
{
    public partial class Form2 : Form
    {
        SqlConnection con = new SqlConnection(
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=MetroDB;Integrated Security=True;TrustServerCertificate=True");

        Panel sidebar = new Panel();
        Panel header = new Panel();
        Panel content = new Panel();

        Label lblTitle = new Label();
        Label lblWelcome = new Label();
        Label lblStats = new Label();

        Button btnHome = new Button();
        Button btnMap = new Button();
        Button btnStations = new Button();
        Button btnTrains = new Button();
        Button btnCards = new Button();
        Button btnTurnstile = new Button();
        Button btnEmployees = new Button();
        Button btnSchedule = new Button();
        Button btnReports = new Button();
        Button btnLogout = new Button();

        DataGridView dgv = new DataGridView();

        TextBox txtName = new TextBox();
        TextBox txtWagon = new TextBox();
        TextBox txtSearch = new TextBox();

        ComboBox cmbLine = new ComboBox();
        ComboBox cmbStatus = new ComboBox();
        ComboBox cmbFilter = new ComboBox();

        MetroMap? metroMap = null;

        int selectedId = 0;
        bool isTrain = false;
        bool loading = false;

        Color dark = Color.FromArgb(11, 20, 38);
        Color panelColor = Color.FromArgb(27, 41, 64);
        Color menuColor = Color.FromArgb(17, 30, 50);
        Color blue = Color.FromArgb(37, 99, 235);

        public Form2()
        {
            InitializeComponent();
            DesignForm();
            ShowDashboard();
        }

        // Esas formun dizayni
        private void DesignForm()
        {
            this.Text = "Metro İdarəetmə Sistemi";
            this.ClientSize = new Size(1200, 750);
            this.BackColor = dark;
            this.ForeColor = Color.White;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;
            this.Font = new Font("Segoe UI", 11);

            sidebar.Width = 240;
            sidebar.Dock = DockStyle.Left;
            sidebar.BackColor = menuColor;
            sidebar.AutoScroll = true;

            Label logo = new Label();
            logo.Text = "M METRO";
            logo.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            logo.ForeColor = Color.DeepSkyBlue;
            logo.Location = new Point(20, 20);
            logo.Size = new Size(210, 60);
            sidebar.Controls.Add(logo);

            DesignButton(btnHome, "Ana səhifə", 100);
            DesignButton(btnMap, "Metro xəritəsi", 155);
            DesignButton(btnStations, "Stansiyalar", 210);
            DesignButton(btnTrains, "Qatarlar", 265);
            DesignButton(btnCards, "Metro kartları", 320);
            DesignButton(btnTurnstile, "Turniket", 375);
            DesignButton(btnEmployees, "İşçilər", 430);
            DesignButton(btnSchedule, "Qatar cədvəli", 485);
            DesignButton(btnReports, "Hesabatlar", 540);
            DesignButton(btnLogout, "Çıxış", 610);

            btnLogout.ForeColor = Color.LightCoral;

            btnHome.Click += BtnHome_Click;
            btnMap.Click += BtnMap_Click;
            btnCards.Click += BtnCards_Click;
            btnTurnstile.Click += BtnTurnstile_Click;
            btnEmployees.Click += BtnEmployees_Click;
            btnSchedule.Click += BtnSchedule_Click;
            btnReports.Click += BtnReports_Click;


            btnStations.Click += BtnStations_Click;
            btnTrains.Click += BtnTrains_Click;
            btnLogout.Click += BtnLogout_Click;

            this.FormClosed += Form2_FormClosed;

            header.Height = 105;
            header.Dock = DockStyle.Top;
            header.BackColor = Color.FromArgb(23, 35, 56);

            lblTitle.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            lblTitle.Location = new Point(25, 10);
            lblTitle.AutoSize = true;

            lblWelcome.ForeColor = Color.Silver;
            lblWelcome.Location = new Point(28, 65);
            lblWelcome.AutoSize = true;

            header.Controls.Add(lblTitle);
            header.Controls.Add(lblWelcome);

            content.Dock = DockStyle.Fill;
            content.BackColor = dark;
            content.AutoScroll = true;

            this.Controls.Add(content);
            this.Controls.Add(header);
            this.Controls.Add(sidebar);

            dgv.CellClick += Dgv_CellClick;
            txtSearch.TextChanged += TxtSearch_TextChanged;
            cmbFilter.SelectedIndexChanged += CmbFilter_SelectedIndexChanged;
        }

        // Menyu duymelerinin dizayni
        private void DesignButton(Button btn, string text, int y)
        {
            btn.Text = text;
            btn.Size = new Size(210, 45);
            btn.Location = new Point(15, y);
            btn.BackColor = menuColor;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 11);
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Cursor = Cursors.Hand;

            sidebar.Controls.Add(btn);
        }

        // Secilmis menyunun rengi
        private void SelectMenu(Button selectedButton)
        {
            foreach (Control control in sidebar.Controls)
            {
                if (control is Button)
                {
                    control.BackColor = menuColor;
                }
            }

            selectedButton.BackColor = blue;
        }

        // Metro xeritesini baglamaq
        private void CloseMap()
        {
            if (metroMap != null)
            {
                content.Controls.Remove(metroMap);
                metroMap.Dispose();
                metroMap = null;
            }
        }

        // Esas paneli temizlemek
        private void ClearContent()
        {
            CloseMap();

            content.Controls.Clear();
            content.AutoScrollPosition = new Point(0, 0);
        }

        // Ana sehife
        private void ShowHome()
        {
            loading = true;

            ClearContent();

            SelectMenu(btnHome);

            lblTitle.Text = "İdarəetmə paneli";
            lblWelcome.Text = "Sistemə xoş gəlmisiniz!";

            CreateCard("Stansiyalar", GetCount("Stations"),
                25, 30, Color.DeepSkyBlue);

            CreateCard("Metro xətləri", GetCount("Lines"),
                255, 30, Color.LightGreen);

            CreateCard("Qatarlar", GetCount("Trains"),
                485, 30, Color.Violet);

            CreateCard("Metro kartları", GetCount("MetroCards"),
                715, 30, Color.Gold);

            Panel linesPanel = new Panel();
            linesPanel.Location = new Point(25, 190);
            linesPanel.Size = new Size(900, 300);
            linesPanel.BackColor = panelColor;

            Label lblLines = new Label();
            lblLines.Text = "Metro xətləri";
            lblLines.Font = new Font("Segoe UI", 17, FontStyle.Bold);
            lblLines.Location = new Point(20, 15);
            lblLines.AutoSize = true;

            linesPanel.Controls.Add(lblLines);

            CreateLine(linesPanel, "Qırmızı xətt", Color.Red, 80);
            CreateLine(linesPanel, "Yaşıl xətt", Color.LimeGreen, 150);
            CreateLine(linesPanel, "Bənövşəyi xətt", Color.MediumPurple, 220);

            content.Controls.Add(linesPanel);

            CreateLabel(content,
                "Metro İdarəetmə Sistemi | 2026", 25, 520);
        }

        // Statistik kartlar
        private void CreateCard(string title, string value,
            int x, int y, Color color)
        {
            Panel card = new Panel();
            card.Size = new Size(210, 130);
            card.Location = new Point(x, y);
            card.BackColor = panelColor;

            Label lblValue = new Label();
            lblValue.Text = value;
            lblValue.Font = new Font("Segoe UI", 32, FontStyle.Bold);
            lblValue.ForeColor = color;
            lblValue.Location = new Point(15, 10);
            lblValue.AutoSize = true;

            Label lblName = new Label();
            lblName.Text = title;
            lblName.ForeColor = Color.Silver;
            lblName.Location = new Point(18, 85);
            lblName.AutoSize = true;

            card.Controls.Add(lblValue);
            card.Controls.Add(lblName);

            content.Controls.Add(card);
        }

        // Metro xetlerinin dizayni
        private void CreateLine(Panel parent, string name,
            Color color, int y)
        {
            Label lbl = new Label();
            lbl.Text = name;
            lbl.ForeColor = color;
            lbl.Location = new Point(20, y);
            lbl.AutoSize = true;

            Panel line = new Panel();
            line.BackColor = color;
            line.Location = new Point(200, y + 10);
            line.Size = new Size(650, 6);

            parent.Controls.Add(line);
            parent.Controls.Add(lbl);
        }

        // Cedveldeki melumatlarin sayi
        private string GetCount(string tableName)
        {
            if (tableName != "Stations" &&
                tableName != "Lines" &&
                tableName != "Trains" &&
                tableName != "MetroCards")
            {
                return "?";
            }

            try
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM " + tableName, con);

                return cmd.ExecuteScalar().ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return "?";
            }
            finally
            {
                con.Close();
            }
        }

        // Qatarlarin statusuna gore sayi
        private string GetTrainStatusCount(string status)
        {
            try
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Trains WHERE Status = @status",
                    con);

                cmd.Parameters.AddWithValue("@status", status);

                return cmd.ExecuteScalar().ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return "?";
            }
            finally
            {
                con.Close();
            }
        }

        // Ana sehife duymesi
        private void BtnHome_Click(object sender, EventArgs e)
        {
            ShowDashboard();
        }

        // METRO XERITESI DUYMESI
        private void BtnMap_Click(object sender, EventArgs e)
        {
            loading = true;

            ClearContent();

            SelectMenu(btnMap);

            lblTitle.Text = "Metro xəritəsi";
            lblWelcome.Text = "Metro hərəkətinin simulyasiyası";

            metroMap = new MetroMap();

            content.Controls.Add(metroMap);
        }

        // Stansiyalar duymesi
        private void BtnStations_Click(object sender, EventArgs e)
        {
            isTrain = false;
            ShowManagement();
        }

        // Qatarlar duymesi
        private void BtnTrains_Click(object sender, EventArgs e)
        {
            isTrain = true;
            ShowManagement();
        }

        // Stansiyalar ve qatarlar bolmesi
        private void ShowManagement()
        {
            loading = true;

            ClearContent();

            selectedId = 0;

            int top = 25;

            if (isTrain)
            {
                SelectMenu(btnTrains);

                lblTitle.Text = "Qatarların idarə edilməsi";
                lblWelcome.Text = "Metro qatarlarının məlumat bazası";

                lblStats.Location = new Point(25, 20);
                lblStats.Size = new Size(900, 50);
                lblStats.BackColor = panelColor;
                lblStats.ForeColor = Color.DeepSkyBlue;
                lblStats.Font = new Font("Segoe UI", 15, FontStyle.Bold);
                lblStats.TextAlign = ContentAlignment.MiddleCenter;

                content.Controls.Add(lblStats);

                RefreshTrainStats();

                top = 85;
            }
            else
            {
                SelectMenu(btnStations);

                lblTitle.Text = "Stansiyaların idarə edilməsi";
                lblWelcome.Text = "Metro stansiyalarının məlumat bazası";
            }

            Panel inputPanel = new Panel();
            inputPanel.Location = new Point(25, top);
            inputPanel.Size = new Size(900, 180);
            inputPanel.BackColor = panelColor;

            if (isTrain)
            {
                CreateLabel(inputPanel, "Qatarın nömrəsi", 20, 15);
                DesignTextBox(txtName, inputPanel, 20, 45, 190);
                txtName.MaxLength = 20;

                CreateLabel(inputPanel, "Vaqon sayı", 230, 15);
                DesignTextBox(txtWagon, inputPanel, 230, 45, 140);
                txtWagon.MaxLength = 5;

                CreateLabel(inputPanel, "Metro xətti", 390, 15);
                DesignComboBox(cmbLine, inputPanel, 390, 45, 230);

                CreateLabel(inputPanel, "Vəziyyəti", 640, 15);
                DesignComboBox(cmbStatus, inputPanel, 640, 45, 230);
            }
            else
            {
                CreateLabel(inputPanel, "Stansiyanın adı", 20, 15);
                DesignTextBox(txtName, inputPanel, 20, 45, 260);
                txtName.MaxLength = 50;

                CreateLabel(inputPanel, "Metro xətti", 310, 15);
                DesignComboBox(cmbLine, inputPanel, 310, 45, 250);

                CreateLabel(inputPanel, "Vəziyyəti", 590, 15);
                DesignComboBox(cmbStatus, inputPanel, 590, 45, 280);
            }

            cmbStatus.Items.Clear();
            cmbStatus.Items.Add("Aktiv");
            cmbStatus.Items.Add("Təmirdə");

            if (isTrain)
            {
                cmbStatus.Items.Add("Passiv");
            }
            else
            {
                cmbStatus.Items.Add("Bağlı");
            }

            cmbStatus.SelectedIndex = 0;

            Button btnAdd = CreateActionButton(
                inputPanel, "Əlavə et", 20, 110, Color.SeaGreen);

            Button btnUpdate = CreateActionButton(
                inputPanel, "Dəyişdir", 240, 110, Color.RoyalBlue);

            Button btnDelete = CreateActionButton(
                inputPanel, "Sil", 460, 110, Color.Firebrick);

            Button btnClear = CreateActionButton(
                inputPanel, "Təmizlə", 680, 110, Color.SlateGray);

            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click += BtnClear_Click;

            content.Controls.Add(inputPanel);

            // Axtaris
            if (isTrain)
            {
                CreateLabel(content, "Qatar axtar:", 25, top + 195);
            }
            else
            {
                CreateLabel(content, "Stansiya axtar:", 25, top + 195);
            }

            DesignTextBox(txtSearch, content, 25, top + 225, 420);

            // Xette gore filtr
            CreateLabel(content, "Metro xəttinə görə filtr:",
                475, top + 195);

            DesignComboBox(cmbFilter, content,
                475, top + 225, 450);

            // Cedvel
            dgv.Location = new Point(25, top + 280);
            dgv.Size = new Size(900, 420);

            DesignGrid();

            content.Controls.Add(dgv);

            LoadLines();

            txtSearch.Clear();
            ClearInputs();

            loading = false;

            LoadData();
        }

        // Label dizayni
        private void CreateLabel(Panel parent, string text, int x, int y)
        {
            Label lbl = new Label();
            lbl.Text = text;
            lbl.Location = new Point(x, y);
            lbl.ForeColor = Color.Silver;
            lbl.AutoSize = true;

            parent.Controls.Add(lbl);
        }

        // TextBox dizayni
        private void DesignTextBox(TextBox txt, Panel parent,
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
        private void DesignComboBox(ComboBox cmb, Panel parent,
            int x, int y, int width)
        {
            cmb.Location = new Point(x, y);
            cmb.Size = new Size(width, 35);
            cmb.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb.BackColor = dark;
            cmb.ForeColor = Color.White;

            parent.Controls.Add(cmb);
        }

        // Emeliyyat duymeleri
        private Button CreateActionButton(Panel parent,
            string text, int x, int y, Color color)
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
            dgv.BackgroundColor = panelColor;
            dgv.BorderStyle = BorderStyle.None;
            dgv.GridColor = Color.FromArgb(51, 65, 85);

            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.MultiSelect = false;
            dgv.RowHeadersVisible = false;

            dgv.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgv.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgv.EnableHeadersVisualStyles = false;

            dgv.ColumnHeadersDefaultCellStyle.BackColor = blue;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

            dgv.ColumnHeadersHeight = 40;
            dgv.RowTemplate.Height = 35;

            dgv.DefaultCellStyle.BackColor = panelColor;
            dgv.DefaultCellStyle.ForeColor = Color.White;
            dgv.DefaultCellStyle.SelectionBackColor = blue;
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
        }

        // Metro xetlerinin yuklenmesi
        private void LoadLines()
        {
            try
            {
                SqlDataAdapter adapter = new SqlDataAdapter(
                    "SELECT Id, Name FROM Lines ORDER BY Id", con);

                DataTable dt = new DataTable();

                adapter.Fill(dt);

                cmbLine.DataSource = null;
                cmbLine.DisplayMember = "Name";
                cmbLine.ValueMember = "Id";
                cmbLine.DataSource = dt;

                cmbFilter.Items.Clear();
                cmbFilter.Items.Add("Bütün xətlər");

                foreach (DataRow row in dt.Rows)
                {
                    cmbFilter.Items.Add(row["Name"].ToString());
                }

                cmbFilter.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // SQL-den melumatlarin oxunmasi
        private void LoadData()
        {
            if (loading)
            {
                return;
            }

            try
            {
                string query;

                if (isTrain)
                {
                    query =
                        "SELECT Trains.Id, Trains.TrainNumber, " +
                        "Trains.WagonCount, Lines.Name AS LineName, " +
                        "Trains.Status, Trains.LineId FROM Trains " +
                        "LEFT JOIN Lines ON Trains.LineId = Lines.Id " +
                        "WHERE Trains.TrainNumber LIKE @search " +
                        "AND (@line = N'Bütün xətlər' OR Lines.Name = @line) " +
                        "ORDER BY Trains.Id";
                }
                else
                {
                    query =
                        "SELECT Stations.Id, Stations.Name, " +
                        "Lines.Name AS LineName, Stations.Status, " +
                        "Stations.LineId FROM Stations " +
                        "LEFT JOIN Lines ON Stations.LineId = Lines.Id " +
                        "WHERE Stations.Name LIKE @search " +
                        "AND (@line = N'Bütün xətlər' OR Lines.Name = @line) " +
                        "ORDER BY Stations.Id";
                }

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@search", "%" + txtSearch.Text.Trim() + "%");

                string line = "Bütün xətlər";

                if (cmbFilter.SelectedItem != null)
                {
                    line = cmbFilter.SelectedItem.ToString();
                }

                cmd.Parameters.AddWithValue("@line", line);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);

                DataTable dt = new DataTable();

                adapter.Fill(dt);

                dgv.DataSource = null;
                dgv.Columns.Clear();
                dgv.DataSource = dt;

                dgv.Columns["Id"].HeaderText = "ID";
                dgv.Columns["LineName"].HeaderText = "Metro xətti";
                dgv.Columns["Status"].HeaderText = "Vəziyyəti";

                dgv.Columns["LineId"].Visible = false;
                dgv.Columns["Id"].FillWeight = 30;

                if (isTrain)
                {
                    dgv.Columns["TrainNumber"].HeaderText = "Qatar nömrəsi";
                    dgv.Columns["WagonCount"].HeaderText = "Vaqon sayı";
                }
                else
                {
                    dgv.Columns["Name"].HeaderText = "Stansiya";
                }

                dgv.ClearSelection();
                selectedId = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Yeni melumat elave etmek
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (txtName.Text.Trim() == "" ||
                cmbLine.SelectedValue == null ||
                cmbStatus.SelectedIndex == -1)
            {
                MessageBox.Show("Bütün xanaları doldurun!");
                return;
            }

            int wagon = 0;

            if (isTrain)
            {
                if (!int.TryParse(txtWagon.Text, out wagon) || wagon <= 0)
                {
                    MessageBox.Show("Vaqon sayını düzgün daxil edin!");
                    return;
                }
            }

            try
            {
                con.Open();

                string query;

                if (isTrain)
                {
                    query =
                        "INSERT INTO Trains " +
                        "(TrainNumber, WagonCount, LineId, Status) " +
                        "VALUES (@name, @wagon, @line, @status)";
                }
                else
                {
                    query =
                        "INSERT INTO Stations (Name, LineId, Status) " +
                        "VALUES (@name, @line, @status)";
                }

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                cmd.Parameters.AddWithValue("@line", cmbLine.SelectedValue);
                cmd.Parameters.AddWithValue("@status", cmbStatus.Text);

                if (isTrain)
                {
                    cmd.Parameters.AddWithValue("@wagon", wagon);
                }

                cmd.ExecuteNonQuery();

                MessageBox.Show("Məlumat uğurla əlavə edildi!");
            }
            catch (SqlException ex)
            {
                if (isTrain && (ex.Number == 2627 || ex.Number == 2601))
                {
                    MessageBox.Show("Bu qatar nömrəsi artıq mövcuddur!");
                }
                else
                {
                    MessageBox.Show(ex.Message);
                }

                return;
            }
            finally
            {
                con.Close();
            }

            RefreshManagement();
        }

        // Cedvelden melumat secmek
        private void Dgv_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgv.Rows[e.RowIndex];

            selectedId = Convert.ToInt32(row.Cells["Id"].Value);

            if (isTrain)
            {
                txtName.Text =
                    row.Cells["TrainNumber"].Value.ToString();

                txtWagon.Text =
                    row.Cells["WagonCount"].Value.ToString();
            }
            else
            {
                txtName.Text =
                    row.Cells["Name"].Value.ToString();
            }

            cmbLine.SelectedValue =
                row.Cells["LineId"].Value;

            cmbStatus.SelectedIndex =
                cmbStatus.FindStringExact(
                    row.Cells["Status"].Value.ToString());
        }

        // Melumatlari deyisdirmek
        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Əvvəlcə cədvəldən məlumat seçin!");
                return;
            }

            if (txtName.Text.Trim() == "" ||
                cmbLine.SelectedValue == null ||
                cmbStatus.SelectedIndex == -1)
            {
                MessageBox.Show("Bütün xanaları doldurun!");
                return;
            }

            int wagon = 0;

            if (isTrain)
            {
                if (!int.TryParse(txtWagon.Text, out wagon) || wagon <= 0)
                {
                    MessageBox.Show("Vaqon sayını düzgün daxil edin!");
                    return;
                }
            }

            try
            {
                con.Open();

                string query;

                if (isTrain)
                {
                    query =
                        "UPDATE Trains SET TrainNumber = @name, " +
                        "WagonCount = @wagon, LineId = @line, " +
                        "Status = @status WHERE Id = @id";
                }
                else
                {
                    query =
                        "UPDATE Stations SET Name = @name, " +
                        "LineId = @line, Status = @status " +
                        "WHERE Id = @id";
                }

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                cmd.Parameters.AddWithValue("@line", cmbLine.SelectedValue);
                cmd.Parameters.AddWithValue("@status", cmbStatus.Text);
                cmd.Parameters.AddWithValue("@id", selectedId);

                if (isTrain)
                {
                    cmd.Parameters.AddWithValue("@wagon", wagon);
                }

                cmd.ExecuteNonQuery();

                MessageBox.Show("Məlumat uğurla dəyişdirildi!");
            }
            catch (SqlException ex)
            {
                if (isTrain && (ex.Number == 2627 || ex.Number == 2601))
                {
                    MessageBox.Show("Bu qatar nömrəsi artıq mövcuddur!");
                }
                else
                {
                    MessageBox.Show(ex.Message);
                }

                return;
            }
            finally
            {
                con.Close();
            }

            RefreshManagement();
        }

        // Melumati silmek
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Əvvəlcə cədvəldən məlumat seçin!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Seçilmiş məlumatı silmək istəyirsiniz?",
                "Sil",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                con.Open();

                string query;

                if (isTrain)
                {
                    query = "DELETE FROM Trains WHERE Id = @id";
                }
                else
                {
                    query = "DELETE FROM Stations WHERE Id = @id";
                }

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@id", selectedId);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Məlumat uğurla silindi!");
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                {
                    MessageBox.Show(
                        "Bu məlumat digər cədvəllərlə əlaqəlidir. Silmək mümkün deyil!");
                }
                else
                {
                    MessageBox.Show(ex.Message);
                }

                return;
            }
            finally
            {
                con.Close();
            }

            RefreshManagement();
        }

        // Statistik melumatlarin yenilenmesi
        private void RefreshTrainStats()
        {
            lblStats.Text =
                "Cəmi qatar: " + GetCount("Trains") +
                "     |     Aktiv: " + GetTrainStatusCount("Aktiv") +
                "     |     Təmirdə: " + GetTrainStatusCount("Təmirdə");
        }

        // Emeliyyatdan sonra yenilemek
        private void RefreshManagement()
        {
            LoadData();
            ClearInputs();

            if (isTrain)
            {
                RefreshTrainStats();
            }
        }

        // Xanalari temizlemek
        private void ClearInputs()
        {
            txtName.Clear();
            txtWagon.Clear();

            if (cmbLine.Items.Count > 0)
            {
                cmbLine.SelectedIndex = 0;
            }

            if (cmbStatus.Items.Count > 0)
            {
                cmbStatus.SelectedIndex = 0;
            }

            selectedId = 0;

            dgv.ClearSelection();
        }

        // Temizle duymesi
        private void BtnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        // Axtaris
        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        // Filtr
        private void CmbFilter_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            LoadData();
        }

        // Form baglananda xeriteni temizlemek
        private void Form2_FormClosed(
            object sender, FormClosedEventArgs e)
        {
            CloseMap();
        }

        // Cixis
        private void BtnLogout_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Hesabınızdan çıxış etdiniz!");
            this.Close();
        }
    }
}
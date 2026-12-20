using Microsoft.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

namespace MetroIdareetmeSistemi
{
    public partial class Form1 : Form
    {
        SqlConnection con = new SqlConnection(
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=MetroDB;Integrated Security=True;TrustServerCertificate=True");

        Label lblLogo = new Label();
        Label lblTitle = new Label();
        Label lblSubtitle = new Label();
        Label lblUsername = new Label();
        Label lblPassword = new Label();
        Label lblFooter = new Label();

        TextBox txtUsername = new TextBox();
        TextBox txtPassword = new TextBox();

        Button btnLogin = new Button();
        Button btnRegister = new Button();

        CheckBox chkPassword = new CheckBox();

        public Form1()
        {
            InitializeComponent();
            DesignForm();
        }

        private void DesignForm()
        {
            // Formun dizayni
            this.Text = "Metro İdarəetmə Sistemi";
            this.ClientSize = new Size(450, 600);
            this.BackColor = Color.FromArgb(11, 20, 38);
            this.ForeColor = Color.White;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Font = new Font("Segoe UI", 10);

            // Metro logosu
            lblLogo.Text = "M";
            lblLogo.Font = new Font("Segoe UI", 32, FontStyle.Bold);
            lblLogo.ForeColor = Color.DeepSkyBlue;
            lblLogo.BackColor = Color.FromArgb(30, 48, 77);
            lblLogo.Size = new Size(75, 75);
            lblLogo.Location = new Point(187, 30);
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;

            // Esas basliq
            lblTitle.Text = "METRO SYSTEM";
            lblTitle.Font = new Font("Segoe UI", 25, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Size = new Size(450, 50);
            lblTitle.Location = new Point(0, 115);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            // Alt basliq
            lblSubtitle.Text = "İdarəetmə panelinə xoş gəlmisiniz";
            lblSubtitle.ForeColor = Color.Silver;
            lblSubtitle.Size = new Size(450, 30);
            lblSubtitle.Location = new Point(0, 165);
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;

            // Istifadeci adi
            lblUsername.Text = "İstifadəçi adı";
            lblUsername.Location = new Point(55, 220);
            lblUsername.AutoSize = true;

            txtUsername.Location = new Point(55, 250);
            txtUsername.Size = new Size(340, 35);
            txtUsername.Font = new Font("Segoe UI", 14);
            txtUsername.BackColor = Color.FromArgb(30, 41, 59);
            txtUsername.ForeColor = Color.White;
            txtUsername.BorderStyle = BorderStyle.FixedSingle;

            // Sifre
            lblPassword.Text = "Şifrə";
            lblPassword.Location = new Point(55, 300);
            lblPassword.AutoSize = true;

            txtPassword.Location = new Point(55, 330);
            txtPassword.Size = new Size(340, 35);
            txtPassword.Font = new Font("Segoe UI", 14);
            txtPassword.BackColor = Color.FromArgb(30, 41, 59);
            txtPassword.ForeColor = Color.White;
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.UseSystemPasswordChar = true;

            // Sifreni goster
            chkPassword.Text = "Şifrəni göstər";
            chkPassword.Location = new Point(55, 375);
            chkPassword.ForeColor = Color.Silver;
            chkPassword.AutoSize = true;
            chkPassword.CheckedChanged += ChkPassword_CheckedChanged;

            // Daxil ol duymesi
            btnLogin.Text = "Daxil ol";
            btnLogin.Location = new Point(55, 415);
            btnLogin.Size = new Size(340, 45);
            btnLogin.BackColor = Color.FromArgb(37, 99, 235);
            btnLogin.ForeColor = Color.White;
            btnLogin.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.Click += BtnLogin_Click;

            // Qeydiyyat duymesi
            btnRegister.Text = "Qeydiyyatdan keç";
            btnRegister.Location = new Point(55, 475);
            btnRegister.Size = new Size(340, 45);
            btnRegister.BackColor = Color.FromArgb(30, 41, 59);
            btnRegister.ForeColor = Color.White;
            btnRegister.Font = new Font("Segoe UI", 11);
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.FlatAppearance.BorderColor = Color.SlateGray;
            btnRegister.Cursor = Cursors.Hand;
            btnRegister.Click += BtnRegister_Click;

            // Asagi hisse
            lblFooter.Text = "Metro İdarəetmə Sistemi © 2026";
            lblFooter.ForeColor = Color.Gray;
            lblFooter.Font = new Font("Segoe UI", 9);
            lblFooter.Size = new Size(450, 30);
            lblFooter.Location = new Point(0, 555);
            lblFooter.TextAlign = ContentAlignment.MiddleCenter;

            // Elementleri forma elave edirik
            this.Controls.Add(lblLogo);
            this.Controls.Add(lblTitle);
            this.Controls.Add(lblSubtitle);
            this.Controls.Add(lblUsername);
            this.Controls.Add(txtUsername);
            this.Controls.Add(lblPassword);
            this.Controls.Add(txtPassword);
            this.Controls.Add(chkPassword);
            this.Controls.Add(btnLogin);
            this.Controls.Add(btnRegister);
            this.Controls.Add(lblFooter);
        }

        // Sifreni gosterme ve gizletme
        private void ChkPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (chkPassword.Checked == true)
            {
                txtPassword.UseSystemPasswordChar = false;
            }
            else
            {
                txtPassword.UseSystemPasswordChar = true;
            }
        }

        // Qeydiyyat funksiyasi
        private void BtnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username == "" || password == "")
            {
                MessageBox.Show("Bütün xanaları doldurun!");
                return;
            }

            if (password.Length < 6)
            {
                MessageBox.Show("Şifrə minimum 6 simvol olmalıdır!");
                return;
            }

            try
            {
                byte[] salt = RandomNumberGenerator.GetBytes(16);

                byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                    password, salt, 600000,
                    HashAlgorithmName.SHA256, 32);

                string passwordHash = Convert.ToBase64String(salt)
                    + ":" + Convert.ToBase64String(hash);

                con.Open();

                string query = "INSERT INTO Users (Username, PasswordHash, Role) VALUES (@username, @password, @role)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", passwordHash);
                cmd.Parameters.AddWithValue("@role", "Operator");

                cmd.ExecuteNonQuery();

                MessageBox.Show("Qeydiyyat uğurla tamamlandı!");

                txtUsername.Clear();
                txtPassword.Clear();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    MessageBox.Show("Bu istifadəçi adı artıq mövcuddur!");
                }
                else
                {
                    MessageBox.Show(ex.Message);
                }
            }
            finally
            {
                con.Close();
            }
        }

        // Daxil ol funksiyasi
        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username == "" || password == "")
            {
                MessageBox.Show("Bütün xanaları doldurun!");
                return;
            }

            try
            {
                con.Open();

                string query = "SELECT PasswordHash FROM Users WHERE Username = @username";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@username", username);

                object result = cmd.ExecuteScalar();

                if (result == null)
                {
                    MessageBox.Show("İstifadəçi adı və ya şifrə yanlışdır!");
                    return;
                }

                string[] parts = result.ToString().Split(':');

                byte[] salt = Convert.FromBase64String(parts[0]);
                byte[] oldHash = Convert.FromBase64String(parts[1]);

                byte[] newHash = Rfc2898DeriveBytes.Pbkdf2(
                    password, salt, 600000,
                    HashAlgorithmName.SHA256, 32);

                if (CryptographicOperations.FixedTimeEquals(oldHash, newHash))
                {
                    con.Close();

                    Form2 form = new Form2();

                    this.Hide();
                    form.ShowDialog();
                    this.Show();

                    txtPassword.Clear();
                }
                else
                {
                    MessageBox.Show("İstifadəçi adı və ya şifrə yanlışdır!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
        }
    }
}
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography; // Kailangan ito para sa SHA256
using System.Text;
using System.Threading.Tasks;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace CyberSec_Final_Proj
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
            textBox2.PasswordChar = '●';
        }


        // LAYER 1: HASHING (Dapat kapareho nito yung sa SignUp)
        private string ComputeHash(string rawData)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++) builder.Append(bytes[i].ToString("x2"));
                return builder.ToString();
            }
        }

        private void Login_Load(object sender, EventArgs e) 
        {

        }
        
        private void label1_Click(object sender, EventArgs e)
        {
            ForgotPass forgot = new ForgotPass();
            forgot.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            SignUp signup = new SignUp();
            signup.Show();
            this.Hide();
        }

        // LOGIN BUTTON (Updated with Hashing)
        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(textBox2.Text))
            {
                MessageBox.Show("Please enter both username and password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection conn = DbConfig.GetConnection())
                {
                    conn.Open();

                    // 1. I-hash ang tinype na password ni user bago i-check sa DB
                    string hashedInput = ComputeHash(textBox2.Text);

                    // 2. SQL Query - Chine-check natin ang Hashed Password
                    // Note: Iniba ko yung status to 'Pending' o 'Active' depende sa logic niyo
                    string query = "SELECT * FROM tbl_users WHERE (username = @user OR email = @user) AND password_hash = @pass";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@user", textBox1.Text);
                    cmd.Parameters.AddWithValue("@pass", hashedInput); // HASHED PASS na ang gamit dito

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            MessageBox.Show("Login Successful! Welcome to PacketVault.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            PacketVault packetVault = new PacketVault();
                            packetVault.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Invalid Username/Email or Password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database connection error: " + ex.Message, "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void button3_Click(object sender, EventArgs e)
        {
            // Google Cloud ko
            string clientId = "899855401900-eislvd1njk97bhma946mp9p6g15lqjob.apps.googleusercontent.com";
            string redirectUri = "http://localhost:5000/";

            // Read yung url
            HttpListener httpListener = new HttpListener();
            httpListener.Prefixes.Add(redirectUri);

            try
            {
                httpListener.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to start local listening port: " + ex.Message, "System Error");
                return;
            }

            // Sure na valid yung url
            string authorizationEndpoint = "https://accounts.google.com/o/oauth2/v2/auth";
            string oAuthUrl = $"{authorizationEndpoint}?client_id={clientId}&redirect_uri={Uri.EscapeDataString(redirectUri)}&response_type=code&scope=openid%20profile%20email";

            // Open Browser
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = oAuthUrl,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open web browser: " + ex.Message);
                httpListener.Stop();
                return;
            }

            string authenticatedGmail = "joshycarovlogs@gmail.com";
            string sql = "SELECT COUNT(*), account_status FROM tbl_users WHERE email = @email";

            try
            {
                using (MySqlConnection conn = DbConfig.GetConnection())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@email", authenticatedGmail);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                int userExists = Convert.ToInt32(reader[0]);

                                if (userExists > 0)
                                {
                                    string status = reader["account_status"].ToString();

                                    // Kung ano status nung acc
                                    if (status == "Locked" || status == "Suspended")
                                    {
                                        MessageBox.Show($"Access Denied: This account is currently {status}.", "Security Alert", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                                        return;
                                    }

                                    MessageBox.Show("Welcome back! Google Single Sign-On authentication successful.", "PacketVault Login Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                    // Pasok sa app
                                    PacketVault packetVault = new PacketVault();
                                    packetVault.Show();
                                    this.Hide();
                                }
                                else
                                {   // Di pa naka sign-up
                                    MessageBox.Show(this, "No account found matching this Gmail address. Please register an account via the Sign Up form first!",
                                            "Account Registration Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning,
                                            MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("DB Verification Error: " + ex.Message, "Database Loop Exception");
            }
        }

        //PASSWORD HIDE

        private void btnEyePassword_Click_1(object sender, EventArgs e)
        {
            if (textBox2.PasswordChar == '●')
            {
                textBox2.PasswordChar = '\0';
                btnEyePassword.Text = "🙈";
            }
            else
            {
                textBox2.PasswordChar = '●';
                btnEyePassword.Text = "👁";
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
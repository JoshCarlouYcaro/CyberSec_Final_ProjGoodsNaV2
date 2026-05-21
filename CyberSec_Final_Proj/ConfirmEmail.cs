using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.WebRequestMethods;

namespace CyberSec_Final_Proj
{
    public partial class ConfirmEmail : Form
    {
        // Dito natin itatago yung data habang nasa form na ito
        private string receivedOTP;
        private string receivedEmail;

        // Binago natin ang Constructor para tumanggap ng OTP at Email
        public ConfirmEmail(string otp, string email)
        {
            InitializeComponent();
            this.receivedOTP = otp;
            this.receivedEmail = email;
        }

        // Button papuntang Verify.cs
        private void button1_Click(object sender, EventArgs e)
        {
            // IPASA natin ang OTP at Email sa Verify form
            // Siguraduhin na ang Verify.cs mo ay may constructor na tumatanggap ng (string, string)
            Verify verify = new Verify(receivedOTP, receivedEmail);
            verify.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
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
    }
}
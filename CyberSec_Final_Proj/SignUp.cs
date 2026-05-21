using MySql.Data.MySqlClient;
using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CyberSec_Final_Proj
{
    public partial class SignUp : Form
    {
        public SignUp()
        {
            InitializeComponent();
            txtPassword.PasswordChar = '●';
            txtConfirmPassword.PasswordChar = '●';
        }
        //PASSWORD HIDE
        private void btnEyePassword_Click(object sender, EventArgs e)
        {
            if (txtPassword.PasswordChar == '●')
            {
                txtPassword.PasswordChar = '\0';
                btnEyePassword.Text = "🙈";
            }
            else
            {
                txtPassword.PasswordChar = '●';
                btnEyePassword.Text = "👁";
            }
        }

        private void btnEyeConfirm_Click_Click(object sender, EventArgs e)
        {
            if (txtConfirmPassword.PasswordChar == '●')
            {
                txtConfirmPassword.PasswordChar = '\0';
                btnEyeConfirm.Text = "🙈";
            }
            else
            {
                txtConfirmPassword.PasswordChar = '●';
                btnEyeConfirm.Text = "👁";
            }
        }

        // Password Strength Checker
        private bool IsStrongPassword(string password)
        {
            return password.Length >= 8
                && Regex.IsMatch(password, @"[A-Z]")
                && Regex.IsMatch(password, @"[a-z]")
                && Regex.IsMatch(password, @"[0-9]")
                && Regex.IsMatch(password, @"[!@#$%^&*()_+\-=\[\]{};':""\\|,.<>\/?]");
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            string pass = txtPassword.Text;

            if (string.IsNullOrEmpty(pass))
            {
                lblPasswordStrength.Text = "";
                lblPasswordStrength.ForeColor = Color.Gray;
                return;
            }

            if (IsStrongPassword(pass))
            {
                lblPasswordStrength.Text = "✔ Strong Password";
                lblPasswordStrength.ForeColor = Color.Green;
            }
            else
            {
                lblPasswordStrength.Text = "✘ Weak Password";
                lblPasswordStrength.ForeColor = Color.OrangeRed;
            }

            lblPasswordStrength.BringToFront();
        }


        // Layer 1: Hashing Security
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

        // Layer 2: Email Security (OTP)

        private void SendOTPEmail(string recipientEmail, string firstName, string otp)
        {
            try
            {
                SmtpClient client = new SmtpClient("smtp.gmail.com", 587)
                {
                    Credentials = new NetworkCredential("joshycarovlogs@gmail.com", "dndddcbqnhtvqnye"),
                    EnableSsl = true
                };

                MailMessage mail = new MailMessage();
                mail.From = new MailAddress("joshycarovlogs@gmail.com", "PacketVault Security");
                mail.To.Add(recipientEmail);
                mail.Subject = "PacketVault Verification Code";
                mail.Body = $"Hi {firstName},\n\nWelcome to PacketVault! Your 6-digit verification code is: {otp}\n\nStay secure,\nCyberSec Team";

                client.Send(mail);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Email Error: " + ex.Message);
            }
        }

        // Layer 3: Sign Up Action with Captcha Overlay
        private void button1_Click(object sender, EventArgs e)
        {
            // 1. Validation kung may laman lahat
            if (string.IsNullOrEmpty(txtFirstName.Text) || string.IsNullOrEmpty(txtEmail.Text) || string.IsNullOrEmpty(txtPassword.Text))
            {
                MessageBox.Show("Please fill up all fields!", "System Message");
                return;
            }

            // 2. TATAWAGIN NA NATIN YUNG CaptchaPopup.cs MO
            using (CaptchaPopup captchaForm = new CaptchaPopup())
            {
                // Ipapakita ang popup sa gitna ng SignUp form
                if (captchaForm.ShowDialog() == DialogResult.OK && captchaForm.IsVerified)
                {
                    // 3. PAG TAMA ANG CAPTCHA, PROCEED SA DB AT EMAIL
                    try
                    {
                        using (MySqlConnection conn = DbConfig.GetConnection())
                        {
                            conn.Open();
                            string hashedPass = ComputeHash(txtPassword.Text);

                            string sql = "INSERT INTO tbl_users (username, email, password_hash, first_name, last_name, phone, role, is_verified, account_status) " +
                                         "VALUES (@uname, @email, @hash, @fname, @lname, @phone, 'User', 0, 'Active')";

                            MySqlCommand cmd = new MySqlCommand(sql, conn);
                            cmd.Parameters.AddWithValue("@uname", txtEmail.Text);
                            cmd.Parameters.AddWithValue("@email", txtEmail.Text);
                            cmd.Parameters.AddWithValue("@hash", hashedPass);
                            cmd.Parameters.AddWithValue("@fname", txtFirstName.Text.Trim());
                            cmd.Parameters.AddWithValue("@lname", txtLastName.Text.Trim());

                            //NAGTATANNGAL NG SPACE
                            string cleanPhone = txtPhone.Text.Trim().Replace(" ", "").Replace("-", "").Replace("+", "");
                            cmd.Parameters.AddWithValue("@phone", cleanPhone);

                            int result = cmd.ExecuteNonQuery();

                            if (result > 0)
                            {
                                Random rand = new Random();
                                string myOTP = rand.Next(100000, 999999).ToString();

                                SendOTPEmail(txtEmail.Text, txtFirstName.Text, myOTP);

                                string otpSql = "INSERT INTO tbl_otp_codes (email, code, type, expiry_time, is_used) " +
                                                "VALUES (@otpEmail, @otpCode, 'Registration', @expiry, 0)";

                                using (MySqlCommand otpCmd = new MySqlCommand(otpSql, conn))
                                {
                                    otpCmd.Parameters.AddWithValue("@otpEmail", txtEmail.Text);
                                    otpCmd.Parameters.AddWithValue("@otpCode", myOTP);
                                    otpCmd.Parameters.AddWithValue("@expiry", DateTime.Now.AddMinutes(5));
                                    otpCmd.ExecuteNonQuery();
                                }

                                // Lipat na sa next step
                                ConfirmEmail confirm = new ConfirmEmail(myOTP, txtEmail.Text);
                                confirm.Show();
                                this.Hide();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("DB Error: " + ex.Message);
                    }
                }
                else
                {
                    // Kung kinancel o maling captcha
                    MessageBox.Show("Verification failed or cancelled.");
                }

                if (txtPassword.Text != txtConfirmPassword.Text)
                {
                    MessageBox.Show("Passwords do not match! Please verify your inputs.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 2. Password strength check
                if (!IsStrongPassword(txtPassword.Text))
                {
                    MessageBox.Show(
                        "The password you entered is weak. Please choose a stronger password.\n\n" +
                        "A strong password must contain:\n" +
                        "  • At least 8 characters\n" +
                        "  • At least one uppercase letter (A-Z)\n" +
                        "  • At least one lowercase letter (a-z)\n" +
                        "  • At least one number (0-9)\n" +
                        "  • At least one symbol (!@#$%^&* etc.)",
                        "Weak Password",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }
            }
            }

        private void label1_Click(object sender, EventArgs e)
        {
            Login log = new Login();
            log.Show();
            this.Hide();
        }

        private async void button3_Click(object sender, EventArgs e)
        {
            string clientId = "899855401900-eislvd1njk97bhma946mp9p6g15lqjob.apps.googleusercontent.com";
            string redirectUri = "http://localhost:5000/";

            HttpListener httpListener = new HttpListener();
            httpListener.Prefixes.Add(redirectUri);

            try
            {
                httpListener.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Failed to start local listening port: {ex.Message}", "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Secure Authorization URI String
            string authEndpoint = "https://accounts.google.com/o/oauth2/v2/auth";
            string oAuthUrl = $"{authEndpoint}?client_id={clientId}&redirect_uri={Uri.EscapeDataString(redirectUri)}&response_type=code&scope=openid%20profile%20email";

            try
            {
                Process.Start(new ProcessStartInfo { FileName = oAuthUrl, UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Unable to open web browser: {ex.Message}", "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                httpListener.Stop();
                return;
            }

            // Wait for the Google callback handshake response
            HttpListenerContext context = await httpListener.GetContextAsync();

            // INJECT JAVASCRIPT TO IMMEDIATELY KILL THE BROWSER WINDOW
            HttpListenerResponse response = context.Response;
            string closeScriptHtml = "<html><head><script type='text/javascript'>window.close();</script></head><body></body></html>";

            byte[] buffer = Encoding.UTF8.GetBytes(closeScriptHtml);
            response.ContentLength64 = buffer.Length;
            response.OutputStream.Write(buffer, 0, buffer.Length);
            response.OutputStream.Close();

            httpListener.Stop(); // Cleanly close down background networking port channels

            // FORCE DISPLAY MESSAGEBOX TO FRONT LAYER OF THE OS DESKTOP
            MessageBox.Show(this, "Google Single Sign-On Authenticated Successfully!", "OAuth Handshake Complete",
                            MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);

            Login log = new Login();
            log.Show();
            this.Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
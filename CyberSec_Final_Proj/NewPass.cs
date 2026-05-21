using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography; // Kailangan para sa SHA256 Hashing
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CyberSec_Final_Proj
{
    public partial class NewPass : Form
    {
        private string userEmail;

        public NewPass()
        {
            InitializeComponent();
        }

        public NewPass(string email)
        {
            InitializeComponent();
            this.userEmail = email;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string newPassword = textBox2.Text;
            string confirmPassword = textBox1.Text;

            if (string.IsNullOrEmpty(newPassword) || string.IsNullOrEmpty(confirmPassword))
            {
                MessageBox.Show("Please fill out both password fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (newPassword != confirmPassword)
            {
                MessageBox.Show("Passwords do not match. Please re-enter.", "Match Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!IsStrongPassword(newPassword))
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

            // TAMA AT CYBERSEC-READY: I-hash muna ang password gamit ang SHA256 function sa ibaba
            string hashedResult = ComputeSHA256(newPassword);

            string updateSql = "UPDATE tbl_users SET password_hash = @password WHERE email = @email";

            try
            {
                using (MySqlConnection conn = DbConfig.GetConnection())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(updateSql, conn))
                    {
                        // Isasaksak na natin ang hashed version sa database!
                        cmd.Parameters.AddWithValue("@password", hashedResult);
                        cmd.Parameters.AddWithValue("@email", this.userEmail);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Your password has been reset and SECURELY HASHED! You can now log in.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            string deleteOtpSql = "DELETE FROM tbl_otp_codes WHERE email = @email";
                            using (MySqlCommand delCmd = new MySqlCommand(deleteOtpSql, conn))
                            {
                                delCmd.Parameters.AddWithValue("@email", this.userEmail);
                                delCmd.ExecuteNonQuery();
                            }

                            Login login = new Login();
                            login.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Failed to update password. Account might not exist.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database Error: {ex.Message}", "System Exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }

        private void btnEyePassword_Click(object sender, EventArgs e)
        {
            if (textBox2.PasswordChar == '●')
            {
                textBox2.PasswordChar = '\0';
                btnEyeNew.Text = "🙈";
            }
            else
            {
                textBox2.PasswordChar = '●';
                btnEyeNew.Text = "👁";
            }
        }

        private void btnEyeConfirm_Click(object sender, EventArgs e)
        {
            if (textBox1.PasswordChar == '●')
            {
                textBox1.PasswordChar = '\0';
                btnEyeConfirm.Text = "🙈";
            }
            else
            {
                textBox1.PasswordChar = '●';
                btnEyeConfirm.Text = "👁";
            }
        }

        private bool IsStrongPassword(string password)
        {
            return password.Length >= 8
                && Regex.IsMatch(password, @"[A-Z]")
                && Regex.IsMatch(password, @"[a-z]")
                && Regex.IsMatch(password, @"[0-9]")
                && Regex.IsMatch(password, @"[!@#$%^&*()_+\-=\[\]{};':""\\|,.<>\/?]");
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            string pass = textBox2.Text;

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

        // BAGONG DAGDAG: Ito ang function na magtatransform ng text mo para maging mahabang code (Hash)
        private string ComputeSHA256(string input)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString(); // Magbabalik ng 64-character encrypted string
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e) { }
    }
}
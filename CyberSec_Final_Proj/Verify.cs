using MySql.Data.MySqlClient;
using System;
using System.Windows.Forms;

namespace CyberSec_Final_Proj
{
    public partial class Verify : Form
    {
        private string userEmail;
        private string mode; // Para malaman kung "signup" o "forgot" ang nagmamay-ari

        // Bagong Constructor: Tumatanggap ng Email at kung anong Mode (signup o forgot)
        public Verify(string email, string mode)
        {
            InitializeComponent();
            this.userEmail = email;
            this.mode = mode;
        }

        // Ito ang handler para sa Verify Button
        private void button1_Click(object sender, EventArgs e)
        {
            string enteredCode = txtVerifyCode.Text.Trim();

            if (string.IsNullOrEmpty(enteredCode))
            {
                MessageBox.Show("Please enter the verification code.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Dito natin kukunin at itatama ang code mula sa database table mo (tbl_otp_codes)
            string query = "SELECT COUNT(*) FROM tbl_otp_codes WHERE email = @email AND code = @otp";

            try
            {
                using (MySqlConnection conn = DbConfig.GetConnection())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@email", this.userEmail);
                        cmd.Parameters.AddWithValue("@otp", enteredCode);

                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        if (count > 0)
                        {
                            MessageBox.Show("Email Verified Successfully!", "PacketVault", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // KUNG GALING SA FORGOT PASSWORD: Dalhin sa NewPass Form ngayon
                            if (this.mode == "forgot")
                            {
                                // Ipinapasa ang email sa constructor ng NewPass para alam kung kanino ang ia-update
                                NewPass newPassForm = new NewPass(this.userEmail);
                                newPassForm.Show();
                            }
                            // KUNG GALING SA SIGN UP: Balik sa Login Form
                            else
                            {
                                Login log = new Login();
                                log.Show();
                            }

                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Invalid Code. Check your email or database table.", "Verification Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database Error: {ex.Message}", "System Exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Ito ang handler para sa Back to Login
        private void label1_Click(object sender, EventArgs e)
        {
            Login log = new Login();
            log.Show();
            this.Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e) { }
    }
}
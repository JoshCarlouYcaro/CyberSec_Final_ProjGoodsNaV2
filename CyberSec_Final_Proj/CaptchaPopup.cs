using System;
using System.Drawing;
using System.Windows.Forms;

namespace CyberSec_Final_Proj
{
    public partial class CaptchaPopup : Form
    {
        // Variables para sa logic
        public string CaptchaText = "";
        public bool IsVerified = false; // Dito titingin ang SignUp form kung tama ang sagot

        public CaptchaPopup()
        {
            InitializeComponent();
            CreateCaptcha(); // Gagawa agad ng captcha pagbukas ng window
        }

        // Function para gumawa ng Random Image
        private void CreateCaptcha()
        {
            Random rand = new Random();
            string map = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            CaptchaText = "";

            // Gumawa ng random 5 characters
            for (int i = 0; i < 5; i++)
            {
                CaptchaText += map[rand.Next(map.Length)];
            }

            // Drawing logic para sa PictureBox
            Bitmap bmp = new Bitmap(picCaptcha.Width, picCaptcha.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White); // Background

                // Noise (Lines) para iwas bots
                for (int i = 0; i < 10; i++)
                {
                    Pen pen = new Pen(Color.FromArgb(rand.Next(200), rand.Next(200), rand.Next(200)));
                    g.DrawLine(pen, rand.Next(bmp.Width), rand.Next(bmp.Height), rand.Next(bmp.Width), rand.Next(bmp.Height));
                }

                // Isulat ang Captcha Text
                g.DrawString(CaptchaText, new Font("Consolas", 20, FontStyle.Italic | FontStyle.Strikeout),
                             Brushes.DarkBlue, new PointF(15, 10));
            }
            picCaptcha.Image = bmp;
        }

        // Event para sa Refresh Button
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            CreateCaptcha();
        }

        // Event para sa Submit/Verify Button
        private void btnSubmit_Click(object sender, EventArgs e)
        {
            // I-check kung tama ang input (naka-ToUpper para hindi case-sensitive)
            if (txtCaptchaInput.Text.ToUpper() == CaptchaText)
            {
                IsVerified = true;
                this.DialogResult = DialogResult.OK; // Senyales na tapos na
                this.Close();
            }
            else
            {
                MessageBox.Show("Mali ang code! Pakisubukang muli.", "Security Check");
                CreateCaptcha();
                txtCaptchaInput.Clear();
                txtCaptchaInput.Focus();
            }
        }

        private void CaptchaPopup_Load(object sender, EventArgs e)
        {
            // Pwede itong iwang empty o lagyan ng custom styling
        }
    }
}
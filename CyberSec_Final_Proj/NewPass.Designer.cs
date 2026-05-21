namespace CyberSec_Final_Proj
{
    partial class NewPass
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnEyeNew = new System.Windows.Forms.Button();
            this.btnEyeConfirm = new System.Windows.Forms.Button();
            this.lblPasswordStrength = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // textBox2
            // 
            this.textBox2.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox2.Location = new System.Drawing.Point(120, 377);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(429, 31);
            this.textBox2.TabIndex = 4;
            this.textBox2.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // textBox1
            // 
            this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.Location = new System.Drawing.Point(120, 453);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(429, 31);
            this.textBox1.TabIndex = 5;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.RoyalBlue;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button1.Font = new System.Drawing.Font("Comic Sans MS", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(110, 522);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(479, 44);
            this.button1.TabIndex = 6;
            this.button1.Text = "Set Password";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::CyberSec_Final_Proj.Properties.Resources.setpass;
            this.pictureBox1.Location = new System.Drawing.Point(12, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(691, 699);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 3;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(106, 173);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(134, 20);
            this.label1.TabIndex = 13;
            this.label1.Text = "< Back to Login";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // btnEyeNew
            // 
            this.btnEyeNew.BackColor = System.Drawing.Color.White;
            this.btnEyeNew.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnEyeNew.FlatAppearance.BorderSize = 0;
            this.btnEyeNew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEyeNew.Font = new System.Drawing.Font("Segoe UI Emoji", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEyeNew.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnEyeNew.Location = new System.Drawing.Point(547, 371);
            this.btnEyeNew.Name = "btnEyeNew";
            this.btnEyeNew.Size = new System.Drawing.Size(37, 36);
            this.btnEyeNew.TabIndex = 21;
            this.btnEyeNew.Text = "👁";
            this.btnEyeNew.UseVisualStyleBackColor = true;
            this.btnEyeNew.Click += new System.EventHandler(this.btnEyePassword_Click);
            // 
            // btnEyeConfirm
            // 
            this.btnEyeConfirm.BackColor = System.Drawing.Color.White;
            this.btnEyeConfirm.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnEyeConfirm.FlatAppearance.BorderSize = 0;
            this.btnEyeConfirm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEyeConfirm.Font = new System.Drawing.Font("Segoe UI Emoji", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEyeConfirm.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnEyeConfirm.Location = new System.Drawing.Point(545, 448);
            this.btnEyeConfirm.Name = "btnEyeConfirm";
            this.btnEyeConfirm.Size = new System.Drawing.Size(37, 36);
            this.btnEyeConfirm.TabIndex = 22;
            this.btnEyeConfirm.Text = "👁";
            this.btnEyeConfirm.UseVisualStyleBackColor = true;
            this.btnEyeConfirm.Click += new System.EventHandler(this.btnEyeConfirm_Click);
            // 
            // lblPasswordStrength
            // 
            this.lblPasswordStrength.AutoSize = true;
            this.lblPasswordStrength.BackColor = System.Drawing.Color.Transparent;
            this.lblPasswordStrength.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPasswordStrength.ForeColor = System.Drawing.Color.Gray;
            this.lblPasswordStrength.Location = new System.Drawing.Point(122, 405);
            this.lblPasswordStrength.Name = "lblPasswordStrength";
            this.lblPasswordStrength.Size = new System.Drawing.Size(0, 20);
            this.lblPasswordStrength.TabIndex = 23;
            // 
            // NewPass
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(717, 723);
            this.Controls.Add(this.lblPasswordStrength);
            this.Controls.Add(this.btnEyeConfirm);
            this.Controls.Add(this.btnEyeNew);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.pictureBox1);
            this.Name = "NewPass";
            this.Text = "NewPass";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnEyeNew;
        private System.Windows.Forms.Button btnEyeConfirm;
        private System.Windows.Forms.Label lblPasswordStrength;
    }
}
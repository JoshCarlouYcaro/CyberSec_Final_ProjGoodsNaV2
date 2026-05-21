using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CyberSec_Final_Proj
{
    public partial class PacketVault : Form
    {
        public PacketVault()
        {
            InitializeComponent();
        }
        private void PacketVault_Load(object sender, EventArgs e)
        {
            ConfigureDataGridView();
            LoadSecurityLogs();
        }
        private void ConfigureDataGridView()
        {
            // Assuming your grid control is named dataGridView1 (rename it if needed)
            dgvLogs.ColumnCount = 3;
            dgvLogs.Columns[0].Name = "Date & Time";
            dgvLogs.Columns[1].Name = "Action Type";
            dgvLogs.Columns[2].Name = "Description";

            // Make columns auto-resize to fill the layout cleanly
            dgvLogs.Columns[0].Width = 140;
            dgvLogs.Columns[1].Width = 130;
            dgvLogs.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            // Make it read-only so users can't manually edit log history rows
            dgvLogs.ReadOnly = true;
            dgvLogs.AllowUserToAddRows = false;
            dgvLogs.RowHeadersVisible = false; // Hides the extra blank triangle margin on the left
        }

        // 3. Pull entries from tbl_security_logs into the DataGridView
        public void LoadSecurityLogs()
        {
            dgvLogs.Rows.Clear(); // Empty old rows to prevent duplication

            // Grab the newest 50 events so the latest alerts appear at the very top
            string sql = "SELECT log_date, action_type, description FROM tbl_security_logs ORDER BY log_date DESC LIMIT 50";

            try
            {
                using (MySqlConnection conn = DbConfig.GetConnection())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                // Clean up the date time display presentation
                                string logDate = Convert.ToDateTime(reader["log_date"]).ToString("yyyy-MM-dd HH:mm:ss");
                                string action = reader["action_type"].ToString();
                                string desc = reader["description"].ToString();

                                // Add a completely structured row to your grid
                                dgvLogs.Rows.Add(logDate, action, desc);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading audit logs: " + ex.Message, "System Error");
            }
        }

        // 4. Helper function to record actions dynamically when buttons are clicked
        private void LogSecurityEvent(string actionType, string description)
        {
            string sql = "INSERT INTO tbl_security_logs (action_type, description, ip_address) VALUES (@action, @desc, '127.0.0.1')";

            try
            {
                using (MySqlConnection conn = DbConfig.GetConnection())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@action", actionType);
                        cmd.Parameters.AddWithValue("@desc", description);
                        cmd.ExecuteNonQuery();
                    }
                }

                // REFRESH TRIGGER: Instantly updates the grid view so you see your button action immediately!
                LoadSecurityLogs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to write audit trail: " + ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            txtActive.Text = "Scanning active packet directory routes...";

            LogSecurityEvent("SCAN_STARTED", "User initiated local system vulnerability scanner check thread.");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            txtActive.Text = "Scan halted.";
            LogSecurityEvent("SCAN_STOPPED", "User manually terminated system firewall trace analysis.");
        }
    }
}

using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace AppB
{
    public partial class Form1 : Form
    {
        string connB = @"Data Source=AppB.db;Version=3;";

        public Form1()
        {
            InitializeComponent();
        }

        // LOAD DỮ LIỆU TỪ APPB.DB
        private void btnLoad_Click(object sender, EventArgs e)
        {
            using (var conn = new SQLiteConnection(connB))
            {
                conn.Open();

                string sql = "SELECT Id,Name,Price FROM ProductsB";

                using (var da = new SQLiteDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvB.DataSource = dt;
                }
            }
        }

        private void dgvB_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}
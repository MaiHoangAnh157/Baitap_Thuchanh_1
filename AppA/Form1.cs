using System;
using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;

namespace AppA
{
    public partial class Form1 : Form
    {
        string connA;
        string connB;

        public Form1()
        {
            InitializeComponent();

            string appAPath = Application.StartupPath;

            connA = $@"Data Source={Path.Combine(appAPath, "AppA.db")};Version=3;";

            string appBPath = Path.GetFullPath(
                Path.Combine(appAPath, @"..\..\..\AppB\bin\Debug\AppB.db")
            );

            connB = $@"Data Source={appBPath};Version=3;";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtName.Text == "" || txtPrice.Text == "")
            {
                MessageBox.Show("Nhập thiếu dữ liệu!");
                return;
            }

            using (var conn = new SQLiteConnection(connA))
            {
                conn.Open();

                string sql = "INSERT INTO ProductsA(Name, Price) VALUES(@n, @p)";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@n", txtName.Text);
                    cmd.Parameters.AddWithValue("@p", Convert.ToDouble(txtPrice.Text));
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Đã thêm AppA");
        }

        private void btnSyncToB_Click(object sender, EventArgs e)
        {
            using (var a = new SQLiteConnection(connA))
            using (var b = new SQLiteConnection(connB))
            {
                a.Open();
                b.Open();

                string sql = "SELECT Name, Price FROM ProductsA";

                using (var cmd = new SQLiteCommand(sql, a))
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        string insert = "INSERT INTO ProductsB(Name, Price) VALUES(@n, @p)";

                        using (var ins = new SQLiteCommand(insert, b))
                        {
                            ins.Parameters.AddWithValue("@n", rd["Name"].ToString());
                            ins.Parameters.AddWithValue("@p", Convert.ToDouble(rd["Price"]));
                            ins.ExecuteNonQuery();
                        }
                    }
                }
            }

            MessageBox.Show("Sync AppA → AppB OK");
        }

        private void dgvA_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void txtName_TextChanged(object sender, EventArgs e) { }
        private void txtPrice_TextChanged(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
    }
}
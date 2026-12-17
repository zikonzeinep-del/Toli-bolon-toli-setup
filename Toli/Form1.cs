using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace Toli
{
    public partial class Form1 : Form
    {
        // Program Files-д бичих эрхгүй тул өгөгдлийн санг %LocalAppData%\Toli дотор хадгална.
        string connectionString = "Data Source=" + GetDatabasePath();
        int selectedId = 0;

        private static string GetDatabasePath()
        {
            string dataDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Toli");
            Directory.CreateDirectory(dataDir);

            string dbPath = Path.Combine(dataDir, "Dictionary3Lang.db");
            if (!File.Exists(dbPath))
            {
                // Анх ажиллахад суулгацтай ирсэн өгөгдлийн санг хуулна.
                string bundled = Path.Combine(AppContext.BaseDirectory, "Dictionary3Lang.db");
                if (File.Exists(bundled))
                    File.Copy(bundled, dbPath);
            }
            return dbPath;
        }

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CreateDatabaseAndTable();
            LoadData();
        }

        private void CreateDatabaseAndTable()
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                string query = @"
                    CREATE TABLE IF NOT EXISTS Dictionary (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        English TEXT NOT NULL,
                        Russian TEXT NOT NULL,
                        Mongolian TEXT NOT NULL
                    );";
                using (var cmd = new SqliteCommand(query, connection))
                {
                    cmd.ExecuteNonQuery();
                }

                SeedDefaultWords(connection);
            }
        }

        // Толь хоосон байвал анхны 10 үгийг нэмнэ.
        private static void SeedDefaultWords(SqliteConnection connection)
        {
            using (var countCmd = new SqliteCommand("SELECT COUNT(*) FROM Dictionary", connection))
            {
                if (Convert.ToInt64(countCmd.ExecuteScalar()) > 0)
                    return;
            }

            string[,] words =
            {
                { "Hello",  "Привет",  "Сайн уу" },
                { "Book",   "Книга",   "Ном" },
                { "Water",  "Вода",    "Ус" },
                { "House",  "Дом",     "Байшин" },
                { "Friend", "Друг",    "Найз" },
                { "Sun",    "Солнце",  "Нар" },
                { "School", "Школа",   "Сургууль" },
                { "Mother", "Мама",    "Ээж" },
                { "Horse",  "Лошадь",  "Морь" },
                { "Thank you", "Спасибо", "Баярлалаа" },
            };

            using (var tx = connection.BeginTransaction())
            using (var cmd = new SqliteCommand(
                "INSERT INTO Dictionary (English, Russian, Mongolian) VALUES (@en, @ru, @mn)", connection, tx))
            {
                var en = cmd.Parameters.Add("@en", SqliteType.Text);
                var ru = cmd.Parameters.Add("@ru", SqliteType.Text);
                var mn = cmd.Parameters.Add("@mn", SqliteType.Text);
                for (int i = 0; i < words.GetLength(0); i++)
                {
                    en.Value = words[i, 0];
                    ru.Value = words[i, 1];
                    mn.Value = words[i, 2];
                    cmd.ExecuteNonQuery();
                }
                tx.Commit();
            }
        }

        private void LoadData(string searchQuery = "")
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT Id, English AS 'Англи', Russian AS 'Орос', Mongolian AS 'Монгол' FROM Dictionary";

                if (!string.IsNullOrEmpty(searchQuery))
                {
                    query += " WHERE English LIKE @search OR Russian LIKE @search OR Mongolian LIKE @search";
                }

                using (var command = new SqliteCommand(query, connection))
                {
                    if (!string.IsNullOrEmpty(searchQuery))
                    {
                        command.Parameters.AddWithValue("@search", $"%{searchQuery}%");
                    }

                    using (var reader = command.ExecuteReader())
                    {
                        DataTable dt = new DataTable();
                        dt.Load(reader);
                        dataGridView1.DataSource = dt;
                    }
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEnglish.Text) ||
                string.IsNullOrWhiteSpace(txtRussian.Text) ||
                string.IsNullOrWhiteSpace(txtMongolian.Text))
            {
                MessageBox.Show("Гурван хэлний үгийг бүгдийг нь оруулна уу!");
                return;
            }

            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                string query = "INSERT INTO Dictionary (English, Russian, Mongolian) VALUES (@en, @ru, @mn)";
                using (var cmd = new SqliteCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@en", txtEnglish.Text.Trim());
                    cmd.Parameters.AddWithValue("@ru", txtRussian.Text.Trim());
                    cmd.Parameters.AddWithValue("@mn", txtMongolian.Text.Trim());
                    cmd.ExecuteNonQuery();
                }
            }

            ClearInputs();
            LoadData();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                selectedId = Convert.ToInt32(row.Cells["Id"].Value);
                txtEnglish.Text = row.Cells["Англи"].Value.ToString();
                txtRussian.Text = row.Cells["Орос"].Value.ToString();
                txtMongolian.Text = row.Cells["Монгол"].Value.ToString();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Засах мөрөө хүснэгтээс сонгоно уу!");
                return;
            }

            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                string query = "UPDATE Dictionary SET English = @en, Russian = @ru, Mongolian = @mn WHERE Id = @id";
                using (var cmd = new SqliteCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@en", txtEnglish.Text.Trim());
                    cmd.Parameters.AddWithValue("@ru", txtRussian.Text.Trim());
                    cmd.Parameters.AddWithValue("@mn", txtMongolian.Text.Trim());
                    cmd.Parameters.AddWithValue("@id", selectedId);
                    cmd.ExecuteNonQuery();
                }
            }

            ClearInputs();
            LoadData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Устгах мөрөө хүснэгтээс сонгоно уу!");
                return;
            }

            if (MessageBox.Show("Устгах уу?", "Баталгаажуулах", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    string query = "DELETE FROM Dictionary WHERE Id = @id";
                    using (var cmd = new SqliteCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", selectedId);
                        cmd.ExecuteNonQuery();
                    }
                }

                ClearInputs();
                LoadData();
            }
        }

        private void btnAbout_Click(object sender, EventArgs e)
        {
            using (var about = new AboutForm())
            {
                about.ShowDialog(this);
            }
        }

        // Оюутны код, нэрийг харуулна.
        private void btnStudent_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                $"Оюутны код: {AboutForm.StudentCode}\r\nНэр: {AboutForm.StudentName}",
                "Миний мэдээлэл",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadData(txtSearch.Text.Trim());
        }

        private void ClearInputs()
        {
            txtEnglish.Clear();
            txtRussian.Clear();
            txtMongolian.Clear();
            selectedId = 0;
        }
    }
}
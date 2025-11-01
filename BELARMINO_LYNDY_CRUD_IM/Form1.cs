using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace BELARMINO_LYNDY_CRUD_IM
{
    public partial class Form1 : Form
    {
        string connectionString = "server=localhost;port=3306;database=student_db;uid=root;pwd=root;";

        public Form1()
        {
            InitializeComponent();
            LoadData();
        }
       private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    //Clear all existing data from the table when app starts
                    MySqlCommand clear = new MySqlCommand("TRUNCATE TABLE students;", conn);
                    clear.ExecuteNonQuery();

                    // Reset auto increment numbering
                    MySqlCommand reset = new MySqlCommand("ALTER TABLE students AUTO_INCREMENT = 1;", conn);
                    reset.ExecuteNonQuery();
                }

                cmbSex.Items.Clear();
                cmbSex.Items.Add("Male");
                cmbSex.Items.Add("Female");
                cmbSex.SelectedIndex = -1;

                LoadData(); // reload empty grid
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Database connection failed: " + ex.Message);
            }
        }
      
        // Load data from MySQL into DataGridView
        private void LoadData()
         {
             using (MySqlConnection conn = new MySqlConnection(connectionString))
             {
                 conn.Open();
                 string sql = "SELECT * FROM students";
                 using (MySqlDataAdapter da = new MySqlDataAdapter(sql, conn))
                 {
                     DataTable dt = new DataTable();
                     da.Fill(dt);
                     dataGridView1.AutoGenerateColumns = true;
                     dataGridView1.DataSource = dt;
                   
                }
             }
         }

        private void button1_Click(object sender, EventArgs e)
         {
             if (txtStudId.Text == "" || txtName.Text == "" || txtAge.Text == "" || cmbSex.Text == "" || txtCourse.Text == "")
             {
                 MessageBox.Show(" Please fill in all fields.");
                 return;
             }

             try
             {
                 using (MySqlConnection conn = new MySqlConnection(connectionString))
                 {
                     conn.Open();

                     string sql = "INSERT INTO students (StudId, Name, Age, Sex, Birthday, Course) VALUES (@id, @n, @a, @s, @b, @c)";
                     using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                     {
                         cmd.Parameters.AddWithValue("@id", txtStudId.Text);
                         cmd.Parameters.AddWithValue("@n", txtName.Text);
                         cmd.Parameters.AddWithValue("@a", txtAge.Text);
                         cmd.Parameters.AddWithValue("@s", cmbSex.Text);
                         cmd.Parameters.Add("@b", MySqlDbType.Date).Value = dtpBirthday.Value.Date;
                         cmd.Parameters.AddWithValue("@c", txtCourse.Text);
                         cmd.ExecuteNonQuery();
                     }
                 }

                 MessageBox.Show(" Student added successfully!");
                 ClearFields();
                LoadData();
             }
             catch (Exception ex)
             {
                 MessageBox.Show(" Error adding student: " + ex.Message);                       
             }
         }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    // Get StudentNo (the primary key) from the selected row
                    int studentNo = Convert.ToInt32(dataGridView1.CurrentRow.Cells["StudentNo"].Value);

                    string query = @"UPDATE students 
                             SET StudId=@StudId, 
                                 Name=@Name, 
                                 Age=@Age, 
                                 Sex=@Sex, 
                                 Birthday=@Birthday, 
                                 Course=@Course 
                             WHERE StudentNo=@StudentNo";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@StudId", txtStudId.Text);
                        cmd.Parameters.AddWithValue("@Name", txtName.Text);
                        cmd.Parameters.AddWithValue("@Age", txtAge.Text);
                        cmd.Parameters.AddWithValue("@Sex", cmbSex.Text);
                        cmd.Parameters.Add("@Birthday", MySqlDbType.Date).Value = dtpBirthday.Value.Date;
                        cmd.Parameters.AddWithValue("@Course", txtCourse.Text);
                        cmd.Parameters.AddWithValue("@StudentNo", studentNo);

                        int rows = cmd.ExecuteNonQuery();
                        if (rows > 0)
                            MessageBox.Show("✅ Record updated successfully!");
                        else
                            MessageBox.Show("⚠️ No record updated. Please check your selection.");
                    }
                }

                LoadData();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error updating record: " + ex.Message);
            }
        }


        private void button3_Click(object sender, EventArgs e)
         {
             //  Check if any row is selected
             if (dataGridView1.CurrentRow == null)
             {
                 MessageBox.Show(" Please select a record to delete.");
                 return;
             }

             // Get the selected StudId
             string selectedStudId = dataGridView1.CurrentRow.Cells["StudId"].Value.ToString();

             // Confirm deletion
             DialogResult confirm = MessageBox.Show(
                 " Are you sure you want to delete this record?",
                 "Confirm Delete",
                 MessageBoxButtons.YesNo,
                 MessageBoxIcon.Warning
             );

             if (confirm == DialogResult.No)
                 return;

             // Perform deletion in MySQL
             using (MySqlConnection conn = new MySqlConnection(connectionString))
             {
                 conn.Open();
                 string sql = "DELETE FROM students WHERE StudId = @id";
                 using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                 {
                     cmd.Parameters.AddWithValue("@id", selectedStudId);
                     cmd.ExecuteNonQuery();
                 }
             }

             MessageBox.Show(" Student deleted successfully!");

             // Refresh grid and clear fields
             ClearFields();
             LoadData();
         }
      
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                txtName.Text = row.Cells["Name"].Value.ToString();
                txtAge.Text = row.Cells["Age"].Value.ToString();
                cmbSex.Text = row.Cells["Sex"].Value.ToString();
                txtCourse.Text = row.Cells["Course"].Value.ToString();

                if (DateTime.TryParse(row.Cells["Birthday"].Value.ToString(), out DateTime birthday))
                    dtpBirthday.Value = birthday;
                else
                    dtpBirthday.Value = DateTime.Now;
            }          
        }

        //To Clear Fields
        private void ClearFields()
        {
            txtStudId.Clear();
            txtName.Clear();
            txtAge.Clear();
            cmbSex.SelectedIndex = -1;
            txtCourse.Clear();
            dtpBirthday.Value = DateTime.Now;
        }   
    }
}

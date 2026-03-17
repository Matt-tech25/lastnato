using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JoyyMahalKitaJoyyy
{
    public partial class StudentList : Form
    {
        public StudentList()
        {
            InitializeComponent();
        }

        private void StudentList_Load(object sender, EventArgs e)
        {
            cmdCourse.Items.AddRange(new string[] { "ACT", "BSOA", "HM" });
            cmdSection.Items.AddRange(new string[] { "1A", "1B", "1C", "1D" });
            LoadStudents();
        }
        private void LoadStudents()
        {
            string search = txtSearch.Text.Trim();
            // Create Database connection
            DBConnect db = new DBConnect();
            try
            {
                db.Open();
                string query = "SELECT * FROM students WHERE " +
                    "firstname LIKE @search " +
                    "OR lastname LIKE @search " +
                    "OR course LIKE @search " +
                    "OR section LIKE @search";

                //Create mysql command
                MySql.Data.MySqlClient.MySqlCommand cmd =
                 new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);
                // Add parameters
                cmd.Parameters.AddWithValue("@search", "%" + search + "%");

                //Declare DataAdpater for Data Table with the query result

                MySql.Data.MySqlClient.MySqlDataAdapter adapter = new MySql.Data.MySqlClient.MySqlDataAdapter(cmd);
                // Create a Data Table
                System.Data.DataTable table = new System.Data.DataTable();
                //Fill Table
                adapter.Fill(table);
                dgvStudents.DataSource = table;

                // Change column headers
                dgvStudents.Columns["id"].HeaderText = "Student ID";
                dgvStudents.Columns["firstname"].HeaderText = "First Name";
                dgvStudents.Columns["lastname"].HeaderText = "Last Name";
                dgvStudents.Columns["course"].HeaderText = "Course";
                dgvStudents.Columns["section"].HeaderText = "Section";
                dgvStudents.Columns["age"].HeaderText = "Age";
                adapter.Dispose(); // reset value after used
                cmd.Dispose(); // reset value after used

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                db.Close();
            }

        }

        private void dgvStudents_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void dgvStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvStudents.Rows[e.RowIndex];
                // Transfer data from table to textboxes

                txtId.Text = row.Cells["id"].Value.ToString();
                txtFirstName.Text = row.Cells["firsname"].Value.ToString();
                txtLastName.Text = row.Cells["lastname"].Value.ToString();
                cmdCourse.Text = row.Cells["course"].Value.ToString();
                cmdSection.Text = row.Cells["section"].Value.ToString();
                txtAge.Text = row.Cells["age"].Value.ToString();
            }
        }

        private void btnSaveRecord_Click(object sender, EventArgs e)
        {
            //Declaration inputs
            string firstname = txtFirstName.Text;
            string lastname = txtLastName.Text;
            String course = cmdCourse.SelectedItem.ToString();
            string section = cmdSection.SelectedItem.ToString();
            int age;
            int id;

            // validate inputs if empty
            if (String.IsNullOrEmpty(firstname)
                || String.IsNullOrEmpty(lastname)
                || String.IsNullOrEmpty(course)
                || String.IsNullOrEmpty(section))
            {
                MessageBox.Show("Please fill all fields");
                return; // stop the process
            }
            // validate inputs for age
            if (!int.TryParse(txtAge.Text.Trim(), out age))
            {
                MessageBox.Show("Please enter a valid age");
                return; // stop the process
            }
            if (!int.TryParse(txtId.Text.Trim(), out id))
            {
                MessageBox.Show("Please select record");
                return; // stop the process
            }
            //Call the database connection
            DBConnect db = new DBConnect();
            try
            {
                db.Open();

                string query = @"UPDATE students
                    SET firstname=@firstname, 
                        lastname=@lastname, 
                        course=@course, 
                        section=@section,  
                        age=@age,
                    WHERE id=id";

                MySql.Data.MySqlClient.MySqlCommand cmd =
                  new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);
                //Add parameters
                cmd.Parameters.AddWithValue("@firsname", txtFirstName.Text);
                cmd.Parameters.AddWithValue("@id", txtId.Text);
                cmd.Parameters.AddWithValue("@lastname", txtLastName.Text);
                cmd.Parameters.AddWithValue("@course", cmdCourse.Text);
                cmd.Parameters.AddWithValue("@section", cmdSection.Text);
                cmd.Parameters.AddWithValue("@age", txtAge.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Record Updated Successfully");
                txtAge.Clear();
                txtId.Clear();
                txtFirstName.Clear();
                txtLastName.Clear();
                cmdCourse.SelectedIndex = -1;
                cmdSection.SelectedIndex = -1;
                LoadStudents();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                db.Close();
            }
        }

        private void btnDeleteRecord_Click(object sender, EventArgs e)
        {
            // DELETE
            int ID;
        }
    }
}

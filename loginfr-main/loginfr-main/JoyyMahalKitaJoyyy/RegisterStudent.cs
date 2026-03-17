using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace JoyyMahalKitaJoyyy
{
    public partial class RegisterStudent : Form
    {
        public RegisterStudent()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //Declaration inputs
            string firstname = txtFirstName.Text;
            string lastname = txtLastName.Text;
            String course = cmbCourse.SelectedItem.ToString();
            string section = cmbSection.SelectedItem.ToString();
            int age;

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
            //Call the database connection
            DBConnect db = new DBConnect();

            try
            {
                db.Open();
                string query = "INSERT INTO students (firstname, lastname, course, section, age)" +
                    " VALUES (@firstname ,@lastname, @course, @section, @age)";
                // Create sql command
                MySql.Data.MySqlClient.MySqlCommand cmd =
                  new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);
                //Add parameters
                cmd.Parameters.AddWithValue("@firsname", firstname);
                cmd.Parameters.AddWithValue("@lastname", lastname);
                cmd.Parameters.AddWithValue("@course", course);
                cmd.Parameters.AddWithValue("@section", section);
                cmd.Parameters.AddWithValue("@age", age);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Student added successfully");
                txtFirstName.Clear();
                txtLastName.Clear();    
                txtAge.Clear();
                cmbCourse.SelectedIndex = -1;
                cmbSection.SelectedIndex = -1;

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
    }
}

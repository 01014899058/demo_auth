using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace demo_auth
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
            checkBoxShowPassword.ThreeState = false;
            checkBoxShowPassword.Checked = false;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }





private void buttonRegister_Click(object sender, EventArgs e)
    {
        string connectionString =
            "Data Source=LAPTOP-GOSIG52Q;Initial Catalog=start;Integrated Security=True;TrustServerCertificate=True";

        if (string.IsNullOrWhiteSpace(textUserName.Text) ||
            string.IsNullOrWhiteSpace(textPassword.Text))
        {
            MessageBox.Show("Please fill in all fields");
            return;
        }

        try
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                // Check if username already exists
                string checkQuery = "SELECT COUNT(*) FROM [Login] WHERE username = @username";

                using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                {
                    checkCmd.Parameters.Add("@username", SqlDbType.NVarChar, 100)
                        .Value = textUserName.Text.Trim();

                    int userExists = Convert.ToInt32(checkCmd.ExecuteScalar());

                    if (userExists > 0)
                    {
                        MessageBox.Show("Username already exists!");
                        return;
                    }
                }

                // Insert new user
                string insertQuery =
                    "INSERT INTO [Login] (username, password,name) VALUES (@username, @password,@name)";

                using (SqlCommand cmd = new SqlCommand(insertQuery, con))
                {
                    cmd.Parameters.Add("@username", SqlDbType.NVarChar, 100)
                        .Value = textUserName.Text.Trim();

                    cmd.Parameters.Add("@password", SqlDbType.NVarChar, 100)
                        .Value = textPassword.Text;
                    cmd.Parameters.Add("@name", SqlDbType.NVarChar, 100)
                        .Value = textName.Text;

                        cmd.ExecuteNonQuery();
                }

                MessageBox.Show(
                    "Registration successful!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // Navigate to Login Form
                Login login = new Login();
                login.Show();

                this.Close();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Database Error: " + ex.Message);
        }
    }

    private void buttonReset_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void checkBoxShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            textPassword.PasswordChar = checkBoxShowPassword.Checked ? '\0' : '*';
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void linkLabelLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Close();
        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {

        }
    }
}

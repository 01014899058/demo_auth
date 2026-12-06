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
    public partial class Login : Form
    {
        public Login()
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

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            string connectionString =
                "Data Source=LAPTOP-GOSIG52Q;Initial Catalog=start;Integrated Security=True;TrustServerCertificate=True";

            string query = @"SELECT name, username
                     FROM [Login]
                     WHERE username = @username
                     AND password = @password";

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add("@username", SqlDbType.NVarChar, 100)
                            .Value = textUserName.Text.Trim();

                        cmd.Parameters.Add("@password", SqlDbType.NVarChar, 100)
                            .Value = textPassword.Text;

                        con.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string name = reader["name"].ToString();
                                string username = reader["username"].ToString();

                                MessageBox.Show(
                                    "Login successfully",
                                    "Success",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information
                                );

                                HomeForm dashboard = new HomeForm(name, username);

                                dashboard.Show();

                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show(
                                    "Username or password incorrect",
                                    "Login Failed",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error
                                );
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }
        }


        private void buttonReset_Click(object sender, EventArgs e)
        {
            textUserName.Text = "";
            textPassword.Text = "";
        }

        private void checkBoxShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            textPassword.PasswordChar = checkBoxShowPassword.Checked ? '\0' : '0';
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            RegisterForm form = new RegisterForm();

            form.Show();

            this.Hide();

        }

        private void Login_Load(object sender, EventArgs e)
        {

        }
    }
}

using Microsoft.VisualBasic.Logging;
using Microsoft.Data.SqlClient;
using BCrypt;

namespace ExpenseTrackerSystem1
{
    public partial class ExpenseTrackerSystem : Form
    {
        public ExpenseTrackerSystem()
        {
            InitializeComponent();

            welcome.Dock = DockStyle.Fill;
            Login.Dock = DockStyle.Fill;

            ShowWelcomePanel();




        }
        private void ShowWelcomePanel()
        {
            welcome.Visible = true;
            Login.Visible = false;
            welcome.BringToFront();

        }

        private void ShowLoginPanel()
        {
            Login.Visible = true;
            welcome.Visible = false;
            Login.BringToFront();


        }
        private void ShowCreateAccountPanel()
        {
            welcome.Visible = false;
            Login.Visible = false;
            create.Visible = true;

        }
        private void ShowMainTab()
        {
            welcome.Visible = false;
            Login.Visible = false;
            create.Visible = false;
            MainTab.Visible = true;

        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void CreateAccountBtn_Click(object sender, EventArgs e)
        {
            ShowCreateAccountPanel();


        }

        private void LoginBtn_Click(object sender, EventArgs e)
        {

            ShowLoginPanel();

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void createAccountlink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ShowCreateAccountPanel();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void LoginTotabBtn_Click(object sender, EventArgs e)
        {



            if (string.IsNullOrWhiteSpace(Usernametxt.Text) ||
                string.IsNullOrWhiteSpace(Passwordtxt.Text))
            {
                loginerro.Text = "Please enter username and password!";
                loginerro.ForeColor = Color.Red;

                return;
            }

            try
            {


                //Create the connection object
                using (SqlConnection con = new SqlConnection(
                    @"Data Source=DESKTOP-4C97IJ9\SQLEXPRESS;
              Initial Catalog=ExpenseTrackerSystem;
              Integrated Security=True;
              Encrypt=True;
              TrustServerCertificate=True"))
                //
                {
                    string query = @$"SELECT user_name, password 
                             FROM Users 
                             WHERE user_name = '{Usernametxt.Text}';";


                    // Pass the connection to the command object
                    // connection to execute the command


                    //using use It closes the connection automatically
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    //
                    {
                        // Open the connection
                        con.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                if (BCrypt.Net.BCrypt.EnhancedVerify(Passwordtxt.Text, reader["password"].ToString()))
                                {
                                    // user exists
                                    loginerro.Text = "Login Successful!";

                                    loginerro.ForeColor = Color.Green;

                                    return;
                                    //if ()
                                    //{
                                    //    {
                                    //        ShowMainTab();
                                    //    }
                                    //}




                                }



                                else

                                {
                                    // no matching record
                                    MessageBox.Show("");
                                    loginerro.Text = "Invalid username or password! !";
                                    loginerro.ForeColor = Color.Red;
                                    return;
                                }



                            }


                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }



        private void Passwordtxt_TextChanged(object sender, EventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void finishBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Cfristtxt.Text) ||
       string.IsNullOrWhiteSpace(CLastTxt.Text) ||
       string.IsNullOrWhiteSpace(CEmailTxt.Text) ||
       string.IsNullOrWhiteSpace(CUserIDTxt.Text) ||
       string.IsNullOrWhiteSpace(CpasswordTxt.Text) ||
       string.IsNullOrWhiteSpace(CConfirmTxt.Text))
            {

                errortxt.Text = "Please fill all fields!";
                errortxt.ForeColor = Color.Red;
                return;
            }
            else
            {

            }

            if (CpasswordTxt.Text != CConfirmTxt.Text)
            {
                errortxt.Text = "Passwords do not match!";
                errortxt.ForeColor = Color.Red;
                return;

            }

            try
            {

                //Create the connection object
                SqlConnection con = new SqlConnection("Data Source=DESKTOP-4C97IJ9\\SQLEXPRESS;Initial Catalog=ExpenseTrackerSystem;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");
                string query = @$"INSERT INTO Users 
                        (first_name, last_name, email, user_name, password, age) 
                        VALUES 
                        ('{Cfristtxt.Text}', '{CLastTxt.Text}', '{CEmailTxt.Text}', '{CUserIDTxt.Text}', '{BCrypt.Net.BCrypt.EnhancedHashPassword(CpasswordTxt.Text)}', '{DOB_Picker.Value}')";
                SqlCommand cmd = new SqlCommand(query, con);





                cmd.Parameters.AddWithValue("@fname", Cfristtxt.Text);
                cmd.Parameters.AddWithValue("@lname", CLastTxt.Text);
                cmd.Parameters.AddWithValue("@email", CEmailTxt.Text);
                cmd.Parameters.AddWithValue("@uname", CUserIDTxt.Text);
                cmd.Parameters.AddWithValue("@pass", CpasswordTxt.Text);
                cmd.Parameters.AddWithValue("@age", DOB_Picker.Value);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();


                errortxt.Text = "Account created successfully!!";
                errortxt.ForeColor = Color.Green;
                return;

                // 👉 Go to Login Panel/Form
                // if using panels

                // OR if using forms:
                // Login login = new Login();
                // login.Show();
                // this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void MainTab_DrawItem(object sender, DrawItemEventArgs e)
        {

        }

        private void cmbType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label28_Click(object sender, EventArgs e)
        {

        }

        private void label43_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void label61_Click(object sender, EventArgs e)
        {

        }
    }
}


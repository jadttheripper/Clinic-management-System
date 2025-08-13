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
using System.Web;
using System.Security.Cryptography;
using System.Xml.Linq;

namespace ProjectCSCI370
{
    public partial class AddMember : Form
    {
        public AddMember()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-QR4BNH8\\MSSQLSERVER01;Initial Catalog=HealthDb;Integrated Security=True;");

        private void button2_Click(object sender, EventArgs e)
        {
            if (NameTb.Text == "" || PhoneTb.Text == "" || AgeTb.Text == "")
            {
                MessageBox.Show("Please Fill All Fields!");
            }
            else
            {
                InsertPatientData();
               
                MessageBox.Show("Member Successfully Added");
                con.Close();
                AmountTb.Text = "";
                AgeTb.Text = "";
                NameTb.Text = "";
                PhoneTb.Text = "";
                Gendercb.Text = "";
                Timecb.Text = "";
            }
        }

        private void AddMember_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            AmountTb.Text = "";
            AgeTb.Text = "";
            NameTb.Text = "";
            PhoneTb.Text = "";
            Gendercb.Text = "";
            Timecb.Text = "";
        }

        private void label9_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            MainForm main = new MainForm();
            main.Show();
            this.Hide();
        }
         

public void InsertPatientData()
    {
         

        // Define the SQL query with parameters
        string query = "INSERT INTO PatientTb1 (MId, MName, Mphone, MGen, MAge, MAmount, MTime) " +
                       "VALUES (@MId,@MName, @Mphone, @MGen, @MAge, @MAmount, @MTime)";

        // Create and open the connection
        using (con)
        {
            try
            {
                con.Open();

                // Create the SqlCommand with the query and connection
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    // Add parameters with values
                    cmd.Parameters.AddWithValue("@MId", (key++)); // Replace DBNull.Value with the actual value if needed
                    cmd.Parameters.AddWithValue("@MName", NameTb.Text);
                    cmd.Parameters.AddWithValue("@Mphone", PhoneTb.Text);
                    cmd.Parameters.AddWithValue("@MGen", Gendercb.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@MAge", AgeTb.Text);
                    cmd.Parameters.AddWithValue("@MAmount", AmountTb.Text);
                        cmd.Parameters.AddWithValue("@MTime", Timecb.SelectedItem.ToString().Substring(0, 6));

                    // Execute the query
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                // Handle the exception (e.g., log it or show a message to the user)
                Console.WriteLine("An error occurred: " + ex.Message);
            }
        }
    }

        int key = 0;
    private void button3_Click(object sender, EventArgs e)
        {

        }

        private void Timecb_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}

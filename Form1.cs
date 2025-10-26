using ComponentFactory.Krypton.Toolkit;
using CSharpSQLQueryBuilder;
using MaterialSkin.Controls;
using sql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;



namespace sql
{
    public partial class Form1 : KryptonForm
    {
        public Form1()
        {
            InitializeComponent();
        }

        public void Show(string type, string message)
        {
                BOARDER notif = new BOARDER(type, message);
                notif.Show();
        }

        private void materialFlatButton1_Click(object sender, EventArgs e)
        {
            DelaCruz_Miko_Joshua check = new DelaCruz_Miko_Joshua();
            string message;
            if (check.TestConnection(out message))
            {
                Show("SUCCESS!!", "CONNECTED NA BWAHAHA");

            }
            else
            {
                MessageBox.Show("Connection Failed: " + message);
            }
        }

        public void LoadData()
        {
            DelaCruz_Miko_Joshua db = new DelaCruz_Miko_Joshua();
            SQLQueryBuilder select = new SQLQueryBuilder()
                .Select("*")
                .From("mjadc_users");
            DataTable dt = db.ExecuteReader(select);
            kryptonDataGridView1.DataSource = dt;
        }

        private void kryptonDataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {



        }


        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }


        private void materialFlatButton2_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(STUDENTID.Text) && string.IsNullOrWhiteSpace(FIRSTNAME.Text) && string.IsNullOrWhiteSpace(LASTNAME.Text) &&
                   string.IsNullOrWhiteSpace(GENDER.Text) && string.IsNullOrWhiteSpace(EMAIL.Text) && string.IsNullOrWhiteSpace(ADDRESS.Text))
                {
                    Show("ERROR!!", "Input need");
                    label1.Text = "Student ID * Required";
                    label2.Text = "Last Name * Required";
                    label3.Text = "First Name * Required";
                    label5.Text = "GENDER * Required";
                    label6.Text = "Email * Required";
                    label7.Text = "Address * Required";
                    return;
                }
                if (string.IsNullOrWhiteSpace(STUDENTID.Text))
                {
                    Show("ERROR!!", "Student ID cannot be empty.");
                    label1.Text = "Student ID * Required";
                    return;
                }
                //////////////
                label1.Text = "Student ID";
                if (string.IsNullOrWhiteSpace(LASTNAME.Text))
                {
                    Show("ERROR!!", "Last Name cannot be empty.");
                    label2.Text = "Last Name * Required";
                    return;
                }
                ///////////
                label2.Text = "Last Name";
                if (string.IsNullOrWhiteSpace(FIRSTNAME.Text))
                {
                    Show("ERROR!!", "First Name cannot be empty.");
                    label3.Text = "First Name * Required";
                    return;
                }
                //////////
                label3.Text = "First Name";
                if (string.IsNullOrEmpty(GENDER.Text))
                {
                    Show("ERROR!!", "Sex cannot be empty.");
                    label5.Text = "Sex * Required";
                    return;
                }
                label5.Text = "Sex";

                if (string.IsNullOrWhiteSpace(EMAIL.Text) || !IsValidEmail(EMAIL.Text))
                {
                    Show("ERROR!!", "Invalid email format.");
                    label6.Text = "Email * Required";
                    return;
                }
                label6.Text = "Email";

                if (string.IsNullOrWhiteSpace(ADDRESS.Text))
                {
                    Show("ERROR!!", "Address cannot be empty.");
                    label7.Text = "Address * Required";
                    return;
                }
                // INSERT a new user
                DelaCruz_Miko_Joshua db = new DelaCruz_Miko_Joshua();
                SQLQueryBuilder insert = new SQLQueryBuilder()
                    .InsertInto("mjadc_users")
                    .Value("id", new SqlParameter("@id", STUDENTID.Text))
                    .Value("mjadc_lastname", new SqlParameter("@lastname", LASTNAME.Text))
                    .Value("mjadc_firstname", new SqlParameter("@firstname", FIRSTNAME.Text))
                    .Value("mjadc_email", new SqlParameter("@email", EMAIL.Text))
                    .Value("mjadc_gender", new SqlParameter("@gender", GENDER.Text))
                    .Value("mjadc_address", new SqlParameter("@address", ADDRESS.Text));

                int rows = db.ExecuteNonQuery(insert);
                if (rows > 0)
                {
                    Show("SUCCESS!!", "The information is successfully SAVED!!!");
                    LoadData();
                    STUDENTID.Clear();
                    LASTNAME.Clear();
                    FIRSTNAME.Clear();
                    ADDRESS.ResetText();
                    EMAIL.Clear();
                    GENDER.ResetText();
                    label1.Text = "Student ID";
                    label2.Text = "Last Name";
                    label3.Text = "First Name";
                    label5.Text = "Gender";
                    label6.Text = "Email";
                    label7.Text = "Address";
                }
            }
            catch (Exception ex)
            {
                Show("ERROR!!", "An error occurred while saving: " + ex.Message);
                LoadData();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadData();
           
        }

        private void kryptonDataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                int index = e.RowIndex;
                DataGridViewRow selectedRow = kryptonDataGridView1.Rows[index];
                STUDENTID.Text = selectedRow.Cells[0].Value.ToString();
                LASTNAME.Text = selectedRow.Cells[1].Value.ToString();
                FIRSTNAME.Text = selectedRow.Cells[2].Value.ToString();
                
                EMAIL.Text = selectedRow.Cells[3].Value.ToString();
                GENDER.Text = selectedRow.Cells[4].Value.ToString();
                ADDRESS.Text = selectedRow.Cells[5].Value.ToString();
            }
            catch (Exception)
            {

            }
        }

        private void materialFlatButton3_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(STUDENTID.Text) && string.IsNullOrWhiteSpace(FIRSTNAME.Text) && string.IsNullOrWhiteSpace(LASTNAME.Text) &&
                    string.IsNullOrWhiteSpace(GENDER.Text) && string.IsNullOrWhiteSpace(EMAIL.Text) && string.IsNullOrWhiteSpace(ADDRESS.Text))
                {
                    Show("ERROR!!", "Input need");
                    label1.Text = "Student ID * Required";
                    label2.Text = "Last Name * Required";
                    label3.Text = "First Name * Required";
                    label5.Text = "GENDER * Required";
                    label6.Text = "Email * Required";
                    label7.Text = "Address * Required";
                    return;
                }
                if (string.IsNullOrWhiteSpace(STUDENTID.Text))
                {
                    Show("ERROR!!", "Student ID cannot be empty.");
                    label1.Text = "Student ID * Required";
                    return;
                }
                //////////////
                label1.Text = "Student ID";
                if (string.IsNullOrWhiteSpace(LASTNAME.Text))
                {
                    Show("ERROR!!", "Last Name cannot be empty.");
                    label2.Text = "Last Name * Required";
                    return;
                }
                ///////////
                label2.Text = "Last Name";
                if (string.IsNullOrWhiteSpace(FIRSTNAME.Text))
                {
                    Show("ERROR!!", "First Name cannot be empty.");
                    label3.Text = "First Name * Required";
                    return;
                }
                //////////
                label3.Text = "First Name";
                if (string.IsNullOrEmpty(GENDER.Text))
                {
                    Show("ERROR!!", "Sex cannot be empty.");
                    label5.Text = "Sex * Required";
                    return;
                }
                label5.Text = "Sex";

                if (string.IsNullOrWhiteSpace(EMAIL.Text) || !IsValidEmail(EMAIL.Text))
                {
                    Show("ERROR!!", "Invalid email format.");
                    label6.Text = "Email * Required";
                    return;
                }
                label6.Text = "Email";

                if (string.IsNullOrWhiteSpace(ADDRESS.Text))
                {
                    Show("ERROR!!", "Address cannot be empty.");
                    label7.Text = "Address * Required";
                    return;
                }

                DelaCruz_Miko_Joshua db = new DelaCruz_Miko_Joshua();
                SQLQueryBuilder update = new SQLQueryBuilder()
                    .Update("mjadc_users")
                    .Value("Id", new SqlParameter("@id", STUDENTID.Text))
                    .Value("mjadc_lastname", new SqlParameter("@lastname", LASTNAME.Text))
                    .Value("mjadc_firstname", new SqlParameter("@firstname", FIRSTNAME.Text))
                    .Value("mjadc_gender", new SqlParameter("@gender", GENDER.Text))
                    .Value("mjadc_email", new SqlParameter("@email", EMAIL.Text))
                    .Value("mjadc_address", new SqlParameter("@address", ADDRESS.Text));

                int affected = db.ExecuteNonQuery(update);
                Show("UPDATE!!", $"The {affected} row is successfully UPDATED!!");
                LoadData();
                STUDENTID.Clear();
                LASTNAME.Clear();
                FIRSTNAME.Clear();
                ADDRESS.ResetText();
                EMAIL.Clear();
                GENDER.ResetText();
                label1.Text = "Student ID";
                label2.Text = "Last Name";
                label3.Text = "First Name";
                label5.Text = "Gender";
                label6.Text = "Email";
                label7.Text = "Address";

            }
            catch (Exception ex)
            {
                Show("ERROR!!", "An error occurred while updating: " + ex.Message);
            }
        }

        private void materialFlatButton4_Click(object sender, EventArgs e)
        {
            try
            {
                if  (kryptonDataGridView1.SelectedRows.Count == 0)
                {
                    Show("ERROR!!", "No row selected for deletion.");
                    return;
                }
                // DELETE user
                DelaCruz_Miko_Joshua db = new DelaCruz_Miko_Joshua();
                var del = new SQLQueryBuilder()
                    .DeleteFrom("mjadc_users")
                        .Value("Id", new SqlParameter("@id", STUDENTID.Text))
                        .Value("mjadc_lastname", new SqlParameter("@lastname", LASTNAME.Text))
                        .Value("mjadc_firstname", new SqlParameter("@firstname", FIRSTNAME.Text))
                        .Value("mjadc_gender", new SqlParameter("@gender", GENDER.Text))
                        .Value("mjadc_email", new SqlParameter("@email", EMAIL.Text))
                        .Value("mjadc_address", new SqlParameter("@address", ADDRESS.Text));

                int deleted = db.ExecuteNonQuery(del);
                Show("DELETE!!", "The row is successfully DELETED!!");
                LoadData();
            }
            catch
            {
                Show("ERROR!!", "An error occurred while deleting.");
            }
        }

        private void materialFlatButton5_Click(object sender, EventArgs e)
        {
            //delete all
            DelaCruz_Miko_Joshua db = new DelaCruz_Miko_Joshua();
            var del = new SQLQueryBuilder()
                .DeleteFrom("mjadc_users");
            int deleted = db.ExecuteNonQuery(del);
            Show("DELETE!!", "All data is successfully CLEARED!!");
            LoadData();

        }

        private void STUDENTID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true;
        }

    }
}

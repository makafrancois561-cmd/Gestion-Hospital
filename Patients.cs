using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ooo
{
    public partial class Patients : Form
    {
        //================ CONNEXION =================//
        SqlConnection con = Connexion.con;
        public Patients()
        {
            InitializeComponent();
            // Chargement du formulaire
            this.Load += Patients_Load;

            // Boutons CRUD
            button2.Click += button2_Click; // Ajouter
            button1.Click += button1_Click; // Modifier
            button3.Click += button3_Click; // Supprimer
            button4.Click += button4_Click; // Rechercher

            // DataGridView
            guna2DataGridView1.CellClick += guna2DataGridView1_CellClick;
            textBox5.TextChanged += textBox5_TextChanged;

            // Navigation
            label1.Click += label1_Click;
            label2.Click += label2_Click;
            label3.Click += label3_Click;
            label4.Click += label4_Click;
            label5.Click += label5_Click;
            label6.Click += label6_Click;
            label7.Click += label7_Click;
        }
        private void textBox5_TextChanged(object sender, EventArgs e)
        {
            try
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT * FROM Patients WHERE NomPat LIKE @Nom",
                    con);

                da.SelectCommand.Parameters.AddWithValue("@Nom", "%" + textBox5.Text + "%");

                DataTable dt = new DataTable();

                da.Fill(dt);

                guna2DataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        //================ CHARGEMENT =================//

        private void Patients_Load(object sender, EventArgs e)
        {
            AfficherPatients();

            guna2DataGridView1.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            guna2DataGridView1.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            guna2DataGridView1.MultiSelect = false;

            guna2DataGridView1.ReadOnly = true;

            guna2DataGridView1.AllowUserToAddRows = false;
        }

        //================ AFFICHER =================//

        private void AfficherPatients()
        {
            try
            {
                if (con.State == ConnectionState.Open)
                    con.Close();

                con.Open();

                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT * FROM Patients", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                guna2DataGridView1.DataSource = dt;

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }

        //================ VIDER LES CHAMPS =================//

        private void ViderChamps()
        {
            textBox1.Clear();      // Nom
            dateTimePicker1.Value = DateTime.Today;      // Date
            textBox3.Clear();      // Téléphone
            textBox4.Clear();      // Adresse
            comboBox1.SelectedIndex = -1; // Sexe
            textBox6.Clear();      // Maladie
            textBox5.Clear();      // Recherche

            textBox1.Focus();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //================ AJOUTER =================//
            if (textBox1.Text.Trim() == "" ||
                dateTimePicker1.Text.Trim() == "" ||
                textBox3.Text.Trim() == "" ||
                textBox4.Text.Trim() == "" ||
                comboBox1.Text.Trim() == "" ||
                textBox6.Text.Trim() == "")
            {
                MessageBox.Show("Veuillez remplir tous les champs !");
                return;
            }

            try
            {
                if (con.State == ConnectionState.Open)
                    con.Close();

                con.Open();

                SqlCommand cmd = new SqlCommand(
                "INSERT INTO Patients(NomPat, Date_NaissPat, TelephonePat, AdressPat, SexPat, MaladiePat) " +
                "VALUES(@Nom,@Date,@Tel,@Adresse,@Sexe,@Maladie)", con);

                cmd.Parameters.AddWithValue("@Nom", textBox1.Text);
                cmd.Parameters.AddWithValue("@Date", dateTimePicker1.Value.Date);
                cmd.Parameters.AddWithValue("@Tel", Convert.ToInt32(textBox3.Text));
                cmd.Parameters.AddWithValue("@Adresse", textBox4.Text);
                cmd.Parameters.AddWithValue("@Sexe", comboBox1.Text);
                cmd.Parameters.AddWithValue("@Maladie", textBox6.Text);

                cmd.ExecuteNonQuery();

                con.Close();

                MessageBox.Show("Patient ajouté avec succès.");

                AfficherPatients();

                ViderChamps();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
        //================ MODIFIER =================//


            if (textBox5.Text.Trim() == "")
            {
                MessageBox.Show("Veuillez entrer le Code du Patient.");
                return;
            }

            if (textBox1.Text.Trim() == "" ||
                textBox3.Text.Trim() == "" ||
                textBox4.Text.Trim() == "" ||
                comboBox1.Text.Trim() == "" ||
                textBox6.Text.Trim() == "")
            {
                MessageBox.Show("Veuillez remplir tous les champs.");
                return;
            }

            try
            {
                if (con.State == ConnectionState.Open)
                    con.Close();

                con.Open();

                SqlCommand cmd = new SqlCommand(
                "UPDATE Patients SET " +
                "NomPat=@Nom," +
                "Date_NaissPat=@Date," +
                "TelephonePat=@Tel," +
                "AdressPat=@Adresse," +
                "SexPat=@Sexe," +
                "MaladiePat=@Maladie " +
                "WHERE CodPat=@Code", con);

                cmd.Parameters.AddWithValue("@Code", Convert.ToInt32(textBox5.Text));
                cmd.Parameters.AddWithValue("@Nom", textBox1.Text);
                cmd.Parameters.AddWithValue("@Date", dateTimePicker1.Value.Date);
                cmd.Parameters.AddWithValue("@Tel", Convert.ToInt32(textBox3.Text));
                cmd.Parameters.AddWithValue("@Adresse", textBox4.Text);
                cmd.Parameters.AddWithValue("@Sexe", comboBox1.Text);
                cmd.Parameters.AddWithValue("@Maladie", textBox6.Text);

                int ligne = cmd.ExecuteNonQuery();

                con.Close();

                if (ligne > 0)
                {
                    MessageBox.Show("Modification effectuée avec succès.");

                    AfficherPatients();

                    ViderChamps();
                }
                else
                {
                    MessageBox.Show("Code Patient introuvable.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        
    }

        private void button3_Click(object sender, EventArgs e)
        {
            //================ SUPPRIMER =================//


            if (textBox5.Text.Trim() == "")
            {
                MessageBox.Show("Veuillez entrer le Code du Patient.");
                return;
            }

            DialogResult rep = MessageBox.Show(
                "Voulez-vous vraiment supprimer ce patient ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (rep == DialogResult.No)
                return;

            try
            {
                if (con.State == ConnectionState.Open)
                    con.Close();

                con.Open();

                SqlCommand cmd = new SqlCommand(
                "DELETE FROM Patients WHERE CodPat=@Code", con);

                cmd.Parameters.AddWithValue("@Code",
                    Convert.ToInt32(textBox5.Text));

                int ligne = cmd.ExecuteNonQuery();

                con.Close();

                if (ligne > 0)
                {
                    MessageBox.Show("Suppression effectuée avec succès.");

                    AfficherPatients();

                    ViderChamps();
                }
                else
                {
                    MessageBox.Show("Code Patient introuvable.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        
    }

        private void button4_Click(object sender, EventArgs e)
        {
            //================ RECHERCHER =================//


            if (textBox5.Text.Trim() == "")
            {
                MessageBox.Show("Veuillez entrer le Code du Patient.");
                return;
            }

            try
            {
                if (con.State == ConnectionState.Open)
                    con.Close();

                con.Open();

                SqlCommand cmd = new SqlCommand(
                "SELECT * FROM Patients WHERE CodPat=@Code", con);

                cmd.Parameters.AddWithValue("@Code",
                    Convert.ToInt32(textBox5.Text));

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    textBox1.Text = dr["NomPat"].ToString();

                    dateTimePicker1.Value =
                        Convert.ToDateTime(dr["Date_NaissPat"]);

                    textBox3.Text = dr["TelephonePat"].ToString();
                    textBox4.Text = dr["AdressPat"].ToString();
                    comboBox1.Text = dr["SexPat"].ToString();
                    textBox6.Text = dr["MaladiePat"].ToString();
                }
                else
                {
                    MessageBox.Show("Patient introuvable.");
                    ViderChamps();
                }

                dr.Close();
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        
    }

        private void guna2DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //================ DATAGRIDVIEW =================//


            if (e.RowIndex >= 0)
            {
                DataGridViewRow ligne = guna2DataGridView1.Rows[e.RowIndex];

                textBox5.Text = ligne.Cells["CodPat"].Value.ToString();

                textBox1.Text = ligne.Cells["NomPat"].Value.ToString();

                dateTimePicker1.Value =
                    Convert.ToDateTime(ligne.Cells["Date_NaissPat"].Value);

                textBox3.Text = ligne.Cells["TelephonePat"].Value.ToString();

                textBox4.Text = ligne.Cells["AdressPat"].Value.ToString();

                comboBox1.Text = ligne.Cells["SexPat"].Value.ToString();

                textBox6.Text = ligne.Cells["MaladiePat"].Value.ToString();
            }
        
    }

        private void label4_Click(object sender, EventArgs e)
        {
            Menus ac = new Menus();
            ac.Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Docteurs doc = new Docteurs();
            doc.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Laboratoire lab = new Laboratoire();
            lab.Show();
            this.Hide();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            Receptionistes rec = new Receptionistes();
            rec.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            this.Show();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            Prescriptions pre = new Prescriptions();
            pre.Show();
            this.Hide();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            DialogResult rep = MessageBox.Show(
                "Voulez-vous vraiment quitter l'application ?",
                "Quitter",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (rep == DialogResult.Yes)
            {
                Application.Exit();
            }
        
    }
    }
}

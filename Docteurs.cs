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


    public partial class Docteurs : Form
    {
        //================ CONNEXION SQL =================//
        SqlConnection con = Connexion.con;

        public Docteurs()
        {
            InitializeComponent();

            this.Load += Docteurs_Load;

            // CRUD
            button1.Click += button1_Click;
            button2.Click += button2_Click;
            button3.Click += button3_Click;
            button4.Click += button4_Click;

            guna2DataGridView1.CellClick += guna2DataGridView1_CellClick;
            textBox5.TextChanged += textBox5_TextChanged;

            // Navigation
            label1.Click += label1_Click; // Docteurs
            label2.Click += label2_Click; // Laboratoire
            label3.Click += label3_Click; // Réceptionniste
            label4.Click += label4_Click; // Accueil
            label5.Click += label5_Click; // Patients
            label6.Click += label6_Click; // Prescriptions
            label7.Click += label7_Click; // Déconnexion
        }
        //================ LOAD FORM =================//
        private void Docteurs_Load(object sender, EventArgs e)
        {
            AfficherDocteurs();
        }

        //================ AFFICHER DOCTEURS =================//
        private void AfficherDocteurs()
        {
            try
            {
                if (con.State == ConnectionState.Open)
                    con.Close();

                con.Open();

                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT * FROM Docteurs", con);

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
            textBox1.Clear(); // Nom
            dateTimePicker1.Value = new DateTime(2000, 1, 1); // Date Naissance
            textBox3.Clear(); // Téléphone
            textBox4.Clear(); // Spécialisation
            textBox5.Clear(); // Mot de passe
            textBox6.Clear(); // Recherche

            textBox1.Focus();
        }
        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
        //================ AJOUTER =================//


        
            if (textBox1.Text.Trim() == "" ||
                textBox3.Text.Trim() == "" ||
                textBox4.Text.Trim() == "" ||
                textBox5.Text.Trim() == "")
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
                    "INSERT INTO Docteurs(NomDoc, Date_NaissDoc, TelephoneDoc, SpecialisationDoc, Mot_De_PassDoc) " +
                    "VALUES(@Nom,@Date,@Tel,@Spec,@Pass)", con);

                cmd.Parameters.AddWithValue("@Nom", textBox1.Text);
                cmd.Parameters.AddWithValue("@Date", dateTimePicker1.Value.Date);
                cmd.Parameters.AddWithValue("@Tel", Convert.ToInt32(textBox3.Text));
                cmd.Parameters.AddWithValue("@Spec", textBox4.Text);
                cmd.Parameters.AddWithValue("@Pass", textBox5.Text);

                cmd.ExecuteNonQuery();

                con.Close();

                MessageBox.Show("Docteur ajouté avec succès.");

                AfficherDocteurs();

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


            if (textBox6.Text.Trim() == "")
            {
                MessageBox.Show("Veuillez entrer le Code du Docteur.");
                return;
            }

            try
            {
                if (con.State == ConnectionState.Open)
                    con.Close();

                con.Open();

                SqlCommand cmd = new SqlCommand(
                "UPDATE Docteurs SET " +
                "NomDoc=@Nom," +
                "Date_NaissDoc=@Date," +
                "TelephoneDoc=@Tel," +
                "SpecialisationDoc=@Spec," +
                "Mot_De_PassDoc=@Pass " +
                "WHERE CodeDoc=@Code", con);

                cmd.Parameters.AddWithValue("@Code", Convert.ToInt32(textBox6.Text));
                cmd.Parameters.AddWithValue("@Nom", textBox1.Text);
                cmd.Parameters.AddWithValue("@Date", dateTimePicker1.Value.Date);
                cmd.Parameters.AddWithValue("@Tel", Convert.ToInt32(textBox3.Text));
                cmd.Parameters.AddWithValue("@Spec", textBox4.Text);
                cmd.Parameters.AddWithValue("@Pass", textBox5.Text);

                int ligne = cmd.ExecuteNonQuery();

                con.Close();

                if (ligne > 0)
                {
                    MessageBox.Show("Modification effectuée avec succès.");

                    AfficherDocteurs();

                    ViderChamps();
                }
                else
                {
                    MessageBox.Show("Code introuvable.");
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


            if (textBox6.Text.Trim() == "")
            {
                MessageBox.Show("Veuillez entrer le Code du Docteur.");
                return;
            }

            DialogResult rep = MessageBox.Show(
                "Voulez-vous vraiment supprimer ce Docteur ?",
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
                "DELETE FROM Docteurs WHERE CodeDoc=@Code", con);

                cmd.Parameters.AddWithValue("@Code", Convert.ToInt32(textBox6.Text));

                int ligne = cmd.ExecuteNonQuery();

                con.Close();

                if (ligne > 0)
                {
                    MessageBox.Show("Suppression effectuée.");

                    AfficherDocteurs();

                    ViderChamps();
                }
                else
                {
                    MessageBox.Show("Code introuvable.");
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


            if (textBox6.Text.Trim() == "")
            {
                MessageBox.Show("Entrer le Code du Docteur.");
                return;
            }

            try
            {
                if (con.State == ConnectionState.Open)
                    con.Close();

                con.Open();

                SqlCommand cmd = new SqlCommand(
                "SELECT * FROM Docteurs WHERE CodeDoc=@Code", con);

                cmd.Parameters.AddWithValue("@Code",
                    Convert.ToInt32(textBox6.Text));

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    textBox1.Text = dr["NomDoc"].ToString();

                    dateTimePicker1.Value =
                        Convert.ToDateTime(dr["Date_NaissDoc"]);

                    textBox3.Text = dr["TelephoneDoc"].ToString();

                    textBox4.Text =
                    dr["SpecialisationDoc"].ToString();

                    textBox5.Text =
                    dr["Mot_De_PassDoc"].ToString();
                }
                else
                {
                    MessageBox.Show("Docteur introuvable.");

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

        //================ DATAGRIDVIEW =================//

        private void guna2DataGridView1_CellClick(
        object sender,
        DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow ligne =
                guna2DataGridView1.Rows[e.RowIndex];

                textBox6.Text =
                ligne.Cells["CodeDoc"].Value.ToString();

                textBox1.Text =
                ligne.Cells["NomDoc"].Value.ToString();

                dateTimePicker1.Value =
                    Convert.ToDateTime(ligne.Cells["Date_NaissDoc"].Value);

                textBox3.Text =
                ligne.Cells["TelephoneDoc"].Value.ToString();

                textBox4.Text =
                ligne.Cells["SpecialisationDoc"].Value.ToString();

                textBox5.Text =
                ligne.Cells["Mot_De_PassDoc"].Value.ToString();
            }
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {
            try
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT * FROM Docteurs WHERE NomDoc LIKE @Nom",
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
        private void label4_Click(object sender, EventArgs e)
        {
            Menus ac = new Menus();
            ac.Show();
            this.Hide();

        }

        private void label1_Click(object sender, EventArgs e)
        {
            this.Show();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            Patients p = new Patients();
            p.Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Receptionistes r = new Receptionistes();
            r.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Laboratoire l = new Laboratoire();
            l.Show();
            this.Hide();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            Prescriptions pr = new Prescriptions();
            pr.Show();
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
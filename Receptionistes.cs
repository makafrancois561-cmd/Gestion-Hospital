using Guna.UI2.WinForms;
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
using static System.Runtime.CompilerServices.RuntimeHelpers;

namespace ooo
{
    public partial class Receptionistes : Form
    {
        //================ CONNEXION =================//

        SqlConnection con = Connexion.con;
        public Receptionistes()
        {
            InitializeComponent();
            // Chargement du formulaire
            this.Load += Receptioniste_Load;

            // Boutons CRUD
            AjouterBtn.Click += AjouterBtn_Click;
            button1.Click += button1_Click;
            button3.Click += button3_Click;
            button2.Click += button2_Click;

            // DataGridView
            guna2DataGridView1.CellClick += guna2DataGridView1_CellContentClick;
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
                    "SELECT * FROM Receptionistes WHERE NomRec LIKE @Nom", con);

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
        // affichage de contenu dans base de donnes
        private void AfficherRec()
        {

        }
        // creation d'objet
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }
        //================ CHARGEMENT =================//

        private void Receptioniste_Load(object sender, EventArgs e)
        {
            AfficherReceptionistes();

            guna2DataGridView1.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            guna2DataGridView1.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            guna2DataGridView1.MultiSelect = false;

            guna2DataGridView1.ReadOnly = true;

            guna2DataGridView1.AllowUserToAddRows = false;
        }

        //================ AFFICHER =================//

        private void AfficherReceptionistes()
        {
            try
            {
                if (con.State == ConnectionState.Open)
                    con.Close();

                con.Open();

                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT * FROM Receptionistes", con);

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
            textBox1.Clear();                     // Nom
            dateTimePicker1.Value = new DateTime(2000, 1, 1);
            textBox3.Clear();                     // Téléphone
            textBox4.Clear();                     // Mot de passe
            comboBox1.SelectedIndex = -1;         // Sexe
            textBox5.Clear();                     // Recherche

            textBox1.Focus();
        }
        private void AjouterBtn_Click(object sender, EventArgs e)
        {
            //================ AJOUTER =================//


            if (textBox1.Text.Trim() == "" ||
                textBox3.Text.Trim() == "" ||
                textBox4.Text.Trim() == "" ||
                comboBox1.Text.Trim() == "")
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
                    "INSERT INTO Receptionistes(NomRec, Date_NaissRec, TelephoneRec, Mot_De_PassRec, SexeRec) " +
                    "VALUES(@Nom,@Date,@Tel,@Pass,@Sexe)", con);

                cmd.Parameters.AddWithValue("@Nom", textBox1.Text);
                cmd.Parameters.AddWithValue("@Date", dateTimePicker1.Value.Date);
                cmd.Parameters.AddWithValue("@Tel", Convert.ToInt32(textBox3.Text));
                cmd.Parameters.AddWithValue("@Pass", textBox4.Text);
                cmd.Parameters.AddWithValue("@Sexe", comboBox1.Text);

                cmd.ExecuteNonQuery();

                con.Close();

                MessageBox.Show("Réceptionniste ajouté avec succès.");

                AfficherReceptionistes();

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
                MessageBox.Show("Veuillez entrer le Code du Réceptionniste.");
                return;
            }

            if (textBox1.Text.Trim() == "" ||
                textBox3.Text.Trim() == "" ||
                textBox4.Text.Trim() == "" ||
                comboBox1.Text.Trim() == "")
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
                "UPDATE Receptionistes SET " +
                "NomRec=@Nom," +
                "Date_NaissRec=@Date," +
                "TelephoneRec=@Tel," +
                "Mot_De_PassRec=@Pass," +
                "SexeRec=@Sexe " +
                "WHERE CodeRec=@Code", con);

                cmd.Parameters.AddWithValue("@Code", Convert.ToInt32(textBox5.Text));
                cmd.Parameters.AddWithValue("@Nom", textBox1.Text);
                cmd.Parameters.AddWithValue("@Date", dateTimePicker1.Value.Date);
                cmd.Parameters.AddWithValue("@Tel", Convert.ToInt32(textBox3.Text));
                cmd.Parameters.AddWithValue("@Pass", textBox4.Text);
                cmd.Parameters.AddWithValue("@Sexe", comboBox1.Text);

                int ligne = cmd.ExecuteNonQuery();

                con.Close();

                if (ligne > 0)
                {
                    MessageBox.Show("Modification effectuée avec succès.");

                    AfficherReceptionistes();

                    ViderChamps();
                }
                else
                {
                    MessageBox.Show("Code Réceptionniste introuvable.");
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
                MessageBox.Show("Veuillez entrer le Code du Réceptionniste.");
                return;
            }

            DialogResult rep = MessageBox.Show(
                "Voulez-vous vraiment supprimer ce Réceptionniste ?",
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
                    "DELETE FROM Receptionistes WHERE CodeRec=@Code", con);

                cmd.Parameters.AddWithValue("@Code",
                    Convert.ToInt32(textBox5.Text));

                int ligne = cmd.ExecuteNonQuery();

                con.Close();

                if (ligne > 0)
                {
                    MessageBox.Show("Suppression effectuée avec succès.");

                    AfficherReceptionistes();

                    ViderChamps();
                }
                else
                {
                    MessageBox.Show("Code Réceptionniste introuvable.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        
    }

        private void button2_Click(object sender, EventArgs e)
        {
            //================ RECHERCHER =================//


            if (textBox5.Text.Trim() == "")
            {
                MessageBox.Show("Veuillez entrer le Code du Réceptionniste.");
                return;
            }

            try
            {
                if (con.State == ConnectionState.Open)
                    con.Close();

                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT * FROM Receptionistes WHERE CodeRec=@Code", con);

                cmd.Parameters.AddWithValue("@Code",
                    Convert.ToInt32(textBox5.Text));

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    textBox1.Text = dr["NomRec"].ToString();

                    dateTimePicker1.Value =
                        Convert.ToDateTime(dr["Date_NaissRec"]);

                    textBox3.Text = dr["TelephoneRec"].ToString();

                    textBox4.Text = dr["Mot_De_PassRec"].ToString();

                    comboBox1.Text = dr["SexeRec"].ToString();
                }
                else
                {
                    MessageBox.Show("Réceptionniste introuvable.");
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

        private void guna2DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //================ DATAGRIDVIEW =================//


            if (e.RowIndex >= 0)
            {
                DataGridViewRow ligne = guna2DataGridView1.Rows[e.RowIndex];

                textBox5.Text = ligne.Cells["CodeRec"].Value.ToString();

                textBox1.Text = ligne.Cells["NomRec"].Value.ToString();

                dateTimePicker1.Value =
                    Convert.ToDateTime(ligne.Cells["Date_NaissRec"].Value);

                textBox3.Text =
                    ligne.Cells["TelephoneRec"].Value.ToString();

                textBox4.Text =
                    ligne.Cells["Mot_De_PassRec"].Value.ToString();

                comboBox1.Text =
                    ligne.Cells["SexeRec"].Value.ToString();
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
            Patients p = new Patients();
            p.Show();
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

        private void label1_Click(object sender, EventArgs e)
        {
            this.Show();
        }
    }
}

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
    public partial class Laboratoire : Form
    {
        //================ CONNEXION =================//
        SqlConnection con = Connexion.con;
        public Laboratoire()
        {
            InitializeComponent();
            // Chargement du formulaire
            this.Load += Laboratoire_Load;

            // Boutons CRUD
            button2.Click += button2_Click; // Ajouter
            button1.Click += button1_Click; // Modifier
            button3.Click += button3_Click; // Supprimer
            button4.Click += button4_Click; // Rechercher

            // DataGridView
            guna2DataGridView1.CellContentClick += guna2DataGridView1_CellContentClick;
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

        private void label8_Click(object sender, EventArgs e)
        {

        }
        private void label9_Click(object sender, EventArgs e)
        {

        }
        private void textBox5_TextChanged(object sender, EventArgs e)
        {
            try
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT * FROM Laboratoires WHERE NomLab LIKE @Nom",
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
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        //================ CHARGEMENT =================//
        private void Laboratoire_Load(object sender, EventArgs e)
        {
            AfficherLaboratoire();
            AfficherLaboratoire();

            guna2DataGridView1.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            guna2DataGridView1.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            guna2DataGridView1.MultiSelect = false;

            guna2DataGridView1.ReadOnly = true;

            guna2DataGridView1.AllowUserToAddRows = false;
        }

        //================ AFFICHER =================//
        private void AfficherLaboratoire()
        {
            try
            {
                if (con.State == ConnectionState.Open)
                    con.Close();

                con.Open();

                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT * FROM Laboratoires", con);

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
            textBox1.Clear();   // Nom
            textBox2.Clear();   // Prix
            textBox3.Clear();   // Teste
            textBox5.Clear();   // Recherche

            textBox1.Focus();
        }

        private void button2_Click(object sender, EventArgs e)
        {
        //================ AJOUTER =================//


            if (textBox1.Text.Trim() == "" ||
                textBox2.Text.Trim() == "" ||
                textBox3.Text.Trim() == "")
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
                "INSERT INTO Laboratoires(NomLab, PrixLab, TesteLab) VALUES(@Nom,@Prix,@Teste)", con);

                cmd.Parameters.AddWithValue("@Nom", textBox1.Text);
                cmd.Parameters.AddWithValue("@Prix", Convert.ToDouble(textBox2.Text));
                cmd.Parameters.AddWithValue("@Teste", textBox3.Text);

                cmd.ExecuteNonQuery();

                con.Close();

                MessageBox.Show("Laboratoire ajouté avec succès.");

                AfficherLaboratoire();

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
                MessageBox.Show("Veuillez entrer le Code du Laboratoire.");
                return;
            }

            if (textBox1.Text.Trim() == "" ||
                textBox2.Text.Trim() == "" ||
                textBox3.Text.Trim() == "")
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
                "UPDATE Laboratoires SET " +
                "NomLab=@Nom," +
                "PrixLab=@Prix," +
                "TesteLab=@Teste " +
                "WHERE CodLab=@Code", con);

                cmd.Parameters.AddWithValue("@Code", Convert.ToInt32(textBox5.Text));
                cmd.Parameters.AddWithValue("@Nom", textBox1.Text);
                cmd.Parameters.AddWithValue("@Prix", Convert.ToDouble(textBox2.Text));
                cmd.Parameters.AddWithValue("@Teste", textBox3.Text);

                int ligne = cmd.ExecuteNonQuery();

                con.Close();

                if (ligne > 0)
                {
                    MessageBox.Show("Modification effectuée avec succès.");

                    AfficherLaboratoire();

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


            if (textBox5.Text.Trim() == "")
            {
                MessageBox.Show("Veuillez entrer le Code du Laboratoire.");
                return;
            }

            DialogResult rep = MessageBox.Show(
                "Voulez-vous vraiment supprimer ce laboratoire ?",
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
                "DELETE FROM Laboratoires WHERE CodLab=@Code", con);

                cmd.Parameters.AddWithValue("@Code",
                    Convert.ToInt32(textBox5.Text));

                int ligne = cmd.ExecuteNonQuery();

                con.Close();

                if (ligne > 0)
                {
                    MessageBox.Show("Suppression effectuée avec succès.");

                    AfficherLaboratoire();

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


            if (textBox5.Text.Trim() == "")
            {
                MessageBox.Show("Veuillez entrer le Code du Laboratoire.");
                return;
            }

            try
            {
                if (con.State == ConnectionState.Open)
                    con.Close();

                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT * FROM Laboratoires WHERE CodLab=@Code", con);

                cmd.Parameters.AddWithValue("@Code", Convert.ToInt32(textBox5.Text));

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    textBox1.Text = dr["NomLab"].ToString();
                    textBox2.Text = dr["PrixLab"].ToString();
                    textBox3.Text = dr["TesteLab"].ToString();
                }
                else
                {
                    MessageBox.Show("Laboratoire introuvable.");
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

                textBox5.Text = ligne.Cells["CodLab"].Value.ToString();
                textBox1.Text = ligne.Cells["NomLab"].Value.ToString();
                textBox2.Text = ligne.Cells["PrixLab"].Value.ToString();
                textBox3.Text = ligne.Cells["TesteLab"].Value.ToString();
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
            Docteurs d = new Docteurs();
            d.Show();
            this.Hide();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            Receptionistes r = new Receptionistes();
            r.Show();
            this.Hide();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            Patients p = new Patients();
            p.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Prescriptions pr = new Prescriptions();
            pr.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            this.Show();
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
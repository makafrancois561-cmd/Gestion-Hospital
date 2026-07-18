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
    public partial class Login : Form
    {
        SqlConnection con = Connexion.con;
        public Login()
        {
            InitializeComponent();

            this.Load += Login_Load;

            this.FormClosing += Login_FormClosing;

            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;

            textBox1.KeyDown += textBox1_KeyDown;


        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        //========================
        // CHARGEMENT DU LOGIN
        //========================

        private void Login_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Clear();

            comboBox1.Items.Add("Docteur");
            comboBox1.Items.Add("Réceptionniste");

            comboBox1.SelectedIndex = -1;

            comboBox2.DataSource = null;

            textBox1.Clear();

            textBox1.PasswordChar = '*';

            comboBox1.Focus();
        }

        //========================
        // CHARGER LES DOCTEURS
        //========================

        private void ChargerDocteurs()
        {
            try
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT NomDoc FROM Docteurs ORDER BY NomDoc", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                comboBox2.DataSource = dt;

                comboBox2.DisplayMember = "NomDoc";

                comboBox2.ValueMember = "NomDoc";

                comboBox2.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        //========================
        // CHARGER LES RECEPTIONNISTES
        //========================

        private void ChargerReceptionistes()
        {
            try
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT NomRec FROM Receptionistes ORDER BY NomRec", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                comboBox2.DataSource = dt;

                comboBox2.DisplayMember = "NomRec";

                comboBox2.ValueMember = "NomRec";

                comboBox2.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        //========================
        // TYPE D'UTILISATEUR
        //========================

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == -1)
                return;

            if (comboBox1.Text == "Docteur")
            {
                ChargerDocteurs();
            }
            else if (comboBox1.Text == "Réceptionniste")
            {
                ChargerReceptionistes();
            }

            textBox1.Clear();

            comboBox2.SelectedIndex = -1;

            comboBox2.Focus();
        }
        //========================
        // VIDER LES CHAMPS
        //========================

        private void ViderChamps()
        {
            comboBox1.SelectedIndex = -1;

            comboBox2.DataSource = null;

            textBox1.Clear();

            comboBox1.Focus();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //========================
            // SE CONNECTER
            //========================


            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Veuillez sélectionner le type d'utilisateur.");
                return;
            }

            if (comboBox2.SelectedIndex == -1)
            {
                MessageBox.Show("Veuillez sélectionner le nom d'utilisateur.");
                return;
            }

            if (textBox1.Text.Trim() == "")
            {
                MessageBox.Show("Veuillez entrer le mot de passe.");
                textBox1.Focus();
                return;
            }

            try
            {
                if (con.State == ConnectionState.Open)
                    con.Close();

                con.Open();

                SqlCommand cmd;

                if (comboBox1.Text == "Docteur")
                {
                    cmd = new SqlCommand(
                        "SELECT * FROM Docteurs WHERE NomDoc=@Nom AND Mot_De_PassDoc=@Pass",
                        con);

                    cmd.Parameters.AddWithValue("@Nom", comboBox2.Text);
                    cmd.Parameters.AddWithValue("@Pass", textBox1.Text);
                }
                else
                {
                    cmd = new SqlCommand(
                        "SELECT * FROM Receptionistes WHERE NomRec=@Nom AND Mot_De_PassRec=@Pass",
                        con);

                    cmd.Parameters.AddWithValue("@Nom", comboBox2.Text);
                    cmd.Parameters.AddWithValue("@Pass", textBox1.Text);
                }

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    Session.NomUtilisateur = comboBox2.Text;
                    Session.TypeUtilisateur = comboBox1.Text;

                    dr.Close();
                    con.Close();

                    MessageBox.Show("Connexion réussie.");

                    Menus ac = new Menus();
                    ac.Show();

                    this.Hide();
                }
                else
                {
                    dr.Close();
                    con.Close();

                    MessageBox.Show("Nom d'utilisateur ou mot de passe incorrect.");

                    textBox1.Clear();
                    textBox1.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        
        }
        //========================
        // APPUYER SUR ENTREE
        //========================

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                button1.PerformClick();
            }
        }

        //========================
        // QUITTER LE LOGIN
        //========================

        private void Login_FormClosing(object sender, FormClosingEventArgs e)
        {
            // vide eto
        }

        //========================
        // ANNULER / VIDER
        //========================

        private void Vider()
        {
            comboBox1.SelectedIndex = -1;

            comboBox2.DataSource = null;

            textBox1.Clear();

            comboBox1.Focus();
        }

    }
}

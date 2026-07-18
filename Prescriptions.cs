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
    public partial class Prescriptions : Form
    {
        //================ CONNEXION =================//

        SqlConnection con = Connexion.con;
        public Prescriptions()
        {
            InitializeComponent();
            // Chargement
            this.Load += Prescriptions_Load;

            // Boutons CRUD
            button2.Click += button2_Click; // Ajouter
            button1.Click += button1_Click; // Modifier
            button3.Click += button3_Click; // Supprimer
            button4.Click += button4_Click; // Rechercher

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
                SqlDataAdapter da = new SqlDataAdapter(@"
            SELECT
                P.CodePresc,
                Pa.NomPat AS Patient,
                D.NomDoc AS Docteur,
                L.NomLab AS Teste
            FROM Prescriptions P
            INNER JOIN Patients Pa
                ON P.Patient = Pa.CodPat
            INNER JOIN Docteurs D
                ON P.Docteur = D.CodeDoc
            INNER JOIN Laboratoires L
                ON P.Teste = L.CodLab
            WHERE
                Pa.NomPat LIKE @Recherche
                OR D.NomDoc LIKE @Recherche
                OR L.NomLab LIKE @Recherche",
                    con);

                da.SelectCommand.Parameters.AddWithValue(
                    "@Recherche",
                    "%" + textBox5.Text + "%");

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
        private void label8_Click(object sender, EventArgs e)
        {

        }
        //================ LOAD =================//

        private void Prescriptions_Load(object sender, EventArgs e)
        {
            ChargerPatients();
            ChargerDocteurs();
            ChargerLaboratoires();

            AfficherPrescriptions();

            guna2DataGridView1.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            guna2DataGridView1.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            guna2DataGridView1.MultiSelect = false;

            guna2DataGridView1.ReadOnly = true;

            guna2DataGridView1.AllowUserToAddRows = false;
        }

        //================ CHARGER PATIENTS =================//

        private void ChargerPatients()
        {
            try
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT CodPat, NomPat FROM Patients", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                comboBox1.DataSource = dt;
                comboBox1.DisplayMember = "NomPat";
                comboBox1.ValueMember = "CodPat";
                comboBox1.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        //================ CHARGER DOCTEURS =================//

        private void ChargerDocteurs()
        {
            try
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT CodeDoc, NomDoc FROM Docteurs", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                comboBox2.DataSource = dt;
                comboBox2.DisplayMember = "NomDoc";
                comboBox2.ValueMember = "CodeDoc";
                comboBox2.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        //================ CHARGER LABORATOIRES =================//

        private void ChargerLaboratoires()
        {
            try
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT CodLab, TesteLab FROM Laboratoires", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                comboBox3.DataSource = dt;
                comboBox3.DisplayMember = "TesteLab";
                comboBox3.ValueMember = "CodLab";
                comboBox3.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        //================ AFFICHER =================//

        //================ AFFICHER =================//

        private void AfficherPrescriptions()
        {
            try
            {
                if (con.State == ConnectionState.Open)
                    con.Close();

                con.Open();

                SqlDataAdapter da = new SqlDataAdapter(@"
                SELECT
                    P.CodePresc,

                    P.Patient AS CodPat,
                    Pa.NomPat AS Patient,

                    P.Docteur AS CodeDoc,
                    D.NomDoc AS Docteur,

                    P.Teste AS CodLab,
                    L.TesteLab  AS Teste

                FROM Prescriptions P

                INNER JOIN Patients Pa
                    ON P.Patient = Pa.CodPat

                INNER JOIN Docteurs D
                    ON P.Docteur = D.CodeDoc

                INNER JOIN Laboratoires L
                    ON P.Teste = L.CodLab", con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                guna2DataGridView1.DataSource = dt;

                // Afenina ireo Code
                guna2DataGridView1.Columns["CodPat"].Visible = false;
                guna2DataGridView1.Columns["CodeDoc"].Visible = false;
                guna2DataGridView1.Columns["CodLab"].Visible = false;

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }

        //================ VIDER =================//

        private void ViderChamps()
        {
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;
            comboBox3.SelectedIndex = -1;

            textBox5.Clear();

            comboBox1.Focus();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //================ AJOUTER =================//


            if (comboBox1.SelectedIndex == -1 ||
                comboBox2.SelectedIndex == -1 ||
                comboBox3.SelectedIndex == -1)
            {
                MessageBox.Show("Veuillez sélectionner le Patient, le Docteur et le Test.");
                return;
            }

            try
            {
                if (con.State == ConnectionState.Open)
                    con.Close();

                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Prescriptions(Patient,Docteur,Teste) " +
                    "VALUES(@Patient,@Docteur,@Teste)", con);

                cmd.Parameters.AddWithValue("@Patient",
                    Convert.ToInt32(comboBox1.SelectedValue));

                cmd.Parameters.AddWithValue("@Docteur",
                    Convert.ToInt32(comboBox2.SelectedValue));

                cmd.Parameters.AddWithValue("@Teste",
                    Convert.ToInt32(comboBox3.SelectedValue));

                cmd.ExecuteNonQuery();

                con.Close();

                MessageBox.Show("Prescription ajoutée avec succès.");

                AfficherPrescriptions();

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
                MessageBox.Show("Veuillez rechercher une prescription.");
                return;
            }

            if (comboBox1.SelectedIndex == -1 ||
                comboBox2.SelectedIndex == -1 ||
                comboBox3.SelectedIndex == -1)
            {
                MessageBox.Show("Veuillez sélectionner le Patient, le Docteur et le Test.");
                return;
            }

            try
            {
                if (con.State == ConnectionState.Open)
                    con.Close();

                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "UPDATE Prescriptions SET " +
                    "Patient=@Patient, " +
                    "Docteur=@Docteur, " +
                    "Teste=@Teste " +
                    "WHERE CodePresc=@Code", con);

                cmd.Parameters.AddWithValue("@Code",
                    Convert.ToInt32(textBox5.Text));

                cmd.Parameters.AddWithValue("@Patient",
                    Convert.ToInt32(comboBox1.SelectedValue));

                cmd.Parameters.AddWithValue("@Docteur",
                    Convert.ToInt32(comboBox2.SelectedValue));

                cmd.Parameters.AddWithValue("@Teste",
                    Convert.ToInt32(comboBox3.SelectedValue));

                int ligne = cmd.ExecuteNonQuery();

                con.Close();

                if (ligne > 0)
                {
                    MessageBox.Show("Modification effectuée avec succès.");

                    AfficherPrescriptions();

                    ViderChamps();
                }
                else
                {
                    MessageBox.Show("Prescription introuvable.");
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
                MessageBox.Show("Veuillez rechercher une prescription.");
                return;
            }

            DialogResult rep = MessageBox.Show(
                "Voulez-vous vraiment supprimer cette prescription ?",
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
                    "DELETE FROM Prescriptions WHERE CodePresc=@Code", con);

                cmd.Parameters.AddWithValue("@Code",
                    Convert.ToInt32(textBox5.Text));

                int ligne = cmd.ExecuteNonQuery();

                con.Close();

                if (ligne > 0)
                {
                    MessageBox.Show("Suppression effectuée avec succès.");

                    AfficherPrescriptions();

                    ViderChamps();
                }
                else
                {
                    MessageBox.Show("Prescription introuvable.");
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
                MessageBox.Show("Veuillez entrer le Code de la Prescription.");
                return;
            }

            try
            {
                if (con.State == ConnectionState.Open)
                    con.Close();

                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT * FROM Prescriptions WHERE CodePresc=@Code", con);

                cmd.Parameters.AddWithValue("@Code",
                    Convert.ToInt32(textBox5.Text));

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    comboBox1.SelectedValue =
                        Convert.ToInt32(dr["Patient"]);

                    comboBox2.SelectedValue =
                        Convert.ToInt32(dr["Docteur"]);

                    comboBox3.SelectedValue =
                        Convert.ToInt32(dr["Teste"]);
                }
                else
                {
                    MessageBox.Show("Prescription introuvable.");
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

                textBox5.Text =
                    ligne.Cells["CodePresc"].Value.ToString();

                comboBox1.SelectedValue =
                    Convert.ToInt32(ligne.Cells["CodPat"].Value);

                comboBox2.SelectedValue =
                    Convert.ToInt32(ligne.Cells["CodeDoc"].Value);

                comboBox3.SelectedValue =
                    Convert.ToInt32(ligne.Cells["CodLab"].Value);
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

        private void label6_Click(object sender, EventArgs e)
        {
            Patients pat = new Patients();
            pat.Show();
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

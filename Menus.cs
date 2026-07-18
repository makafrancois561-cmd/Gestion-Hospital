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
    public partial class Menus : Form
    {
        SqlConnection con = Connexion.con;
        public Menus()
        {
            InitializeComponent();

            this.Load += Menus_Load;

            timer1.Tick += timer1_Tick;
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {
            this.Show();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Menus_Load(object sender, EventArgs e)
        {
            ChargerStatistiques();

            AfficherBienvenue();

            label13.Text = "Date : " + DateTime.Now.ToString("dd/MM/yyyy");
            label14.Text = "Heure : " + DateTime.Now.ToString("HH:mm:ss");

            timer1.Start();
        }
        private void AfficherBienvenue()
        {
            label16.Text = "Bienvenue " +
                           Session.TypeUtilisateur +
                           " : " +
                           Session.NomUtilisateur;

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }
        //==========================
        // STATISTIQUES
        //==========================

        private void ChargerStatistiques()
        {
            try
            {
                if (con.State == ConnectionState.Open)
                    con.Close();

                con.Open();

                // Docteurs
                SqlCommand cmdDoc =
                    new SqlCommand("SELECT COUNT(*) FROM Docteurs", con);

                label9.Text = cmdDoc.ExecuteScalar().ToString();


                // Patients
                SqlCommand cmdPat =
                    new SqlCommand("SELECT COUNT(*) FROM Patients", con);

                label15.Text = cmdPat.ExecuteScalar().ToString();


                // Réceptionnistes
                SqlCommand cmdRec =
                    new SqlCommand("SELECT COUNT(*) FROM Receptionistes", con);

                label11.Text = cmdRec.ExecuteScalar().ToString();


                // Laboratoires
                SqlCommand cmdLab =
                    new SqlCommand("SELECT COUNT(*) FROM Laboratoires", con);

                label12.Text = cmdLab.ExecuteScalar().ToString();


                // Prescriptions
                SqlCommand cmdPre =
                    new SqlCommand("SELECT COUNT(*) FROM Prescriptions", con);

                label10.Text = cmdPre.ExecuteScalar().ToString();

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

                if (con.State == ConnectionState.Open)
                    con.Close();
            }

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            //==========================
            // TIMER
            //==========================
            label13.Text = "Date : " + DateTime.Now.ToString("dd/MM/yyyy");
            label14.Text = "Heure : " + DateTime.Now.ToString("HH:mm:ss");
        
        }



        private void label3_Click(object sender, EventArgs e)
        {
            Receptionistes rec = new Receptionistes();
            rec.Show();
            this.Hide();
        }
        private void label4_Click(object sender, EventArgs e)
        {
            Docteurs doc = new Docteurs();
            doc.Show();
            this.Hide();
        }
        private void label2_Click_1(object sender, EventArgs e)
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

        private void label10_Click(object sender, EventArgs e)
        {

        }
    }
}

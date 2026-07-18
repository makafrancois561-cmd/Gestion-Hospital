using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;

namespace ooo
{
    internal class Fonctions
    {
        //declaration variable
        private SqlConnection Con;
        private SqlCommand Cmd;
        private DataTable dt;
        private SqlDataAdapter sda;
        private string ConStr;

        //construction
        public Fonctions()
        {
            ConStr = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\Users\MAKA François\Documents\HospitalBD.mdf"";Integrated Security=True;Connect Timeout=30;Encrypt=True";
            Con = new SqlConnection(ConStr);
            Cmd = new SqlCommand();
            Cmd.Connection = Con;
        }

        // Recupere les donnees
        public DataTable RecuperData(string Req)
        {
            dt = new DataTable();
            sda = new SqlDataAdapter(Req, ConStr);
            sda.Fill(dt);
            return dt;
        }

        // prends des information et des envoye vers base de donnees
        public int EnvoyerData(string Req) 
        {
            int Cnt = 0;
            if(Con.State == ConnectionState.Closed) 
            {
                Con.Open();
            }
            Cmd.CommandText = Req;
            Cnt = Cmd.ExecuteNonQuery();
            Con.Close();
            return Cnt;
        }
    }
}

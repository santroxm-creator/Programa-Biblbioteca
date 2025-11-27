using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySqlConnector;

namespace Programa_Biblbioteca
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CagarTabla();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string cadenaConexion = "Server=localhost;Port=3306;Database=biblioteca;Uid=root;Pwd=admin;";
            MySqlConnection con = new MySqlConnection(cadenaConexion);

            con.Open();

            MessageBox.Show(con.State.ToString());
            con.Close();
            


        }

        private void btnCargar_Click(object sender, EventArgs e)
        {
                 




        }

        private void CagarTabla()
        {
            string cadenaConexion = "Server=localhost;Port=3306;Database=biblioteca;Uid=root;Pwd=admin;";
            MySqlConnection con = new MySqlConnection(cadenaConexion);

            MySqlCommand comando = new MySqlCommand("sp_Libros_Listar", con);
            comando.CommandType = CommandType.StoredProcedure;

            MySqlDataReader puntero = null;
            con.Open();
            puntero = comando.ExecuteReader();

            // dataGridLibro.DataSource = puntero;
            while (puntero.Read())
            {
                int id = puntero.GetInt16(0);
                string titulo = puntero.GetString(1);
                string autor = puntero.GetString(2);
                string genero = puntero.GetString(3);
                int anoPublicacion = puntero.GetInt16(4);
                bool disponible = puntero.GetBoolean(5);
                bool estado = puntero.GetBoolean(6);

                dataGridLibro.Rows.Add(id, titulo, autor, genero, anoPublicacion, disponible, estado);

            }

            con.Close();

        }

        private void button1_Click_1(object sender, EventArgs e)
        

        }


    }
    }
}

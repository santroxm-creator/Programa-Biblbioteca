using System;
using System.Data;
using System.Windows.Forms;
using MySqlConnector;

namespace Programa_Biblbioteca
{
    public partial class Form1 : Form
    {
        // Variable para alternar entre tablas
        private bool mostrandoTabla1 = true;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CargarTabla();
        }

        private void btnCargar_Click(object sender, EventArgs e)
        {
            // Cambiar de tabla
            mostrandoTabla1 = !mostrandoTabla1;

            // Limpiar grilla antes de recargar
            dataGridLibro.Rows.Clear();

            CargarTabla();
        }

        private void CargarTabla()
        {
            string cadenaConexion = "Server=localhost;Port=3306;Database=biblioteca;Uid=root;Pwd=admin;";
            MySqlConnection con = new MySqlConnection(cadenaConexion);

            // Elegir SP según qué tabla mostrar
            string procedimiento = mostrandoTabla1
                ? "sp_Libros_Listar"
                : "sp_prestamos_Listar";   // Cambiá por tu segundo SP real

            MySqlCommand comando = new MySqlCommand(procedimiento, con);
            comando.CommandType = CommandType.StoredProcedure;

            con.Open();
            MySqlDataReader puntero = comando.ExecuteReader();

            while (puntero.Read())
            {
                // Ajustá esto si la segunda tabla tiene columnas distintas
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

        private void button1_C(object sender, EventArgs e)
        {
            string cadenaConexion = "Server=localhost;Port=3306;Database=biblioteca;Uid=root;Pwd=admin;";
            MySqlConnection con = new MySqlConnection(cadenaConexion);

            con.Open();
            MessageBox.Show(con.State.ToString());
            con.Close();
        }
    }
}


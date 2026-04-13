using MySql.Data.MySqlClient;
using System.Data;
namespace Atividade02
{
    public partial class Form1 : Form
    {
        string conexao = "server=localhost;user=root;passaword=;database=sistema_cadastro;";
        public Form1()
        {
            InitializeComponent();

        }

        private void Salvar_Click(object sender, EventArgs e)
        {

            try
            {

                MySqlConnection con = new MySqlConnection(conexao);
                con.Open();

                string sql = "Insert into alunos (nome_aluno,email) Values (@nome,@email)";

                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@nome", txtnomedoaluno.Text);
                cmd.Parameters.AddWithValue("email", txtemail.Text);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Aluno cadastrado com sucesso");


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MySqlConnection con = new MySqlConnection(conexao);
            try
            {

                con.Open();

                string sqlmostrar = "SELECT * FROM alunos";
                MySqlDataAdapter adp = new MySqlDataAdapter(sqlmostrar, con);

                DataTable dt = new DataTable();
                adp.Fill(dt);

                dgvalunos.DataSource = dt;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message);
            }
        }
    }
}

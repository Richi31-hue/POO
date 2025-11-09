using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace POO
{
    public partial class FormRegistro : Form
    {

        string connectionString = "Data Source=RICHI\\SQLEXPRESS;Initial Catalog=Login;Integrated Security=True;TrustServerCertificate=True";


        public FormRegistro()
        {
            InitializeComponent();
        }

       
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            string usuario = Usuario.Text.Trim();
            string contraseña = Contraseña.Text.Trim();

            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(contraseña))
            {
                MessageBox.Show("Por favor llena todos los campos.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                
                string checkQuery = "SELECT COUNT(*) FROM Usuarios WHERE Nombre = @usuario";
                using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                {
                    checkCmd.Parameters.AddWithValue("@usuario", usuario);
                    int existe = (int)checkCmd.ExecuteScalar();

                    if (existe > 0)
                    {
                        MessageBox.Show("El usuario ya existe. Elige otro nombre.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                
                string insertQuery = "INSERT INTO Usuarios (Nombre, Contraseña) VALUES (@usuario, @contraseña)";
                using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@usuario", usuario);
                    cmd.Parameters.AddWithValue("@contraseña", contraseña);

                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        MessageBox.Show("Usuario registrado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close(); 
                    }
                    else
                    {
                        MessageBox.Show("Error al registrar el usuario.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}

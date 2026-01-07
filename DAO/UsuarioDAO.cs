using MySql.Data.MySqlClient;
using System;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using TechPCStore.Data;
using TechPCStore.Models;

namespace TechPCStore.DAO
{
    public class UsuarioDAO
    {
        public Usuario ValidarLogin(string usuario, string contrasena)
        {
            MySqlConnection conn = null;

            try
            {
                conn = DatabaseConnection.GetConnection();

                if (conn == null)
                {
                    MessageBox.Show(
                        "No se pudo establecer conexión con la base de datos.\n\n" +
                        "Verifique:\n" +
                        "1. MySQL está corriendo\n" +
                        "2. La configuración en DatabaseConnection.cs es correcta",
                        "Error de Conexión",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return null;
                }

                conn.Open();

                string query = @"SELECT * FROM Usuario 
                       WHERE nombre_usuario = @usuario 
                       AND contrasena = @pass 
                       AND estado = 'Activo'";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@usuario", usuario);
                cmd.Parameters.AddWithValue("@pass", contrasena);

                MySqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    Usuario user = new Usuario
                    {
                        IdUsuario = reader.GetInt32("id_usuario"),
                        NombreUsuario = reader.GetString("nombre_usuario"),
                        NombreCompleto = reader.GetString("nombre_completo"),
                        Rol = reader.GetString("rol"),
                        Estado = reader.GetString("estado")
                    };

                    reader.Close();
                    return user;
                }

                reader.Close();
                return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al validar login:\n\n" + ex.Message +
                    "\n\nDetalles técnicos:\n" + ex.StackTrace,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return null;
            }
            finally
            {
                if (conn != null && conn.State == System.Data.ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }
        public bool ActualizarUltimoAcceso(int idUsuario)
        {
            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = "UPDATE Usuario SET ultimo_acceso = NOW() WHERE id_usuario = @id";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", idUsuario);

                    int result = cmd.ExecuteNonQuery();
                    return result > 0;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
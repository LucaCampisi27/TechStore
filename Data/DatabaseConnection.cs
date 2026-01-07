using System;
using MySql.Data.MySqlClient;
using System.Windows.Forms;

namespace TechPCStore.Data
{
    public class DatabaseConnection
    {
        private static string connectionString = "Server=localhost;Database=TechPCStore;Uid=root;Pwd=123456;";

        public static MySqlConnection GetConnection()
        {
            try
            {
                MySqlConnection conn = new MySqlConnection(connectionString);
                return conn;
            }
            catch (MySqlException ex)
            {
                string mensaje = "";

                switch (ex.Number)
                {
                    case 0:
                        mensaje = "❌ MySQL no está corriendo.\n\nInicia el servicio MySQL.";
                        break;
                    case 1045:
                        mensaje = "❌ CONTRASEÑA INCORRECTA\n\n" +
                                "La contraseña en DatabaseConnection.cs no es correcta.\n\n" +
                                "Contraseña actual en código: [" + GetPasswordFromConnectionString() + "]\n\n" +
                                "Solución:\n" +
                                "1. Abre DatabaseConnection.cs\n" +
                                "2. Cambia Pwd= con tu contraseña real\n" +
                                "3. Vuelve a compilar";
                        break;
                    case 1049:
                        mensaje = "❌ La base de datos 'TechPCStore' no existe.\n\nEjecuta el script SQL.";
                        break;
                    default:
                        mensaje = "❌ Error MySQL #" + ex.Number + "\n\n" + ex.Message;
                        break;
                }

                MessageBox.Show(mensaje, "Error de Conexión MySQL",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);

                return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error inesperado:\n\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        private static string GetPasswordFromConnectionString()
        {
            try
            {
                int startIndex = connectionString.IndexOf("Pwd=") + 4;
                int endIndex = connectionString.IndexOf(";", startIndex);
                string pwd = connectionString.Substring(startIndex, endIndex - startIndex);
                return string.IsNullOrEmpty(pwd) ? "(VACÍA)" : pwd;
            }
            catch
            {
                return "(no se pudo leer)";
            }
        }

        public static bool TestConnection()
        {
            try
            {
                MySqlConnection conn = GetConnection();

                if (conn == null)
                {
                    return false;
                }

                conn.Open();

                MessageBox.Show(
                    "✅ CONEXIÓN EXITOSA\n\n" +
                    "✓ Servidor: localhost\n" +
                    "✓ Base de datos: TechPCStore\n" +
                    "✓ Usuario: root\n" +
                    "✓ Contraseña: " + GetPasswordFromConnectionString(),
                    "Éxito",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                conn.Close();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al probar:\n\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}
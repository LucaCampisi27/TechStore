using System;
using System.Collections.Generic;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using TechPCStore.Data;
using TechPCStore.Models;

namespace TechPCStore.DAO
{
    public class ProveedorDAO
    {
        public List<Proveedor> ObtenerTodos()
        {
            List<Proveedor> lista = new List<Proveedor>();

            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT * FROM Proveedor 
                                   WHERE estado = 'Activo' 
                                   ORDER BY nombre";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    MySqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        Proveedor proveedor = new Proveedor
                        {
                            IdProveedor = reader.GetInt32("id_proveedor"),
                            Nombre = reader.GetString("nombre"),
                            Contacto = reader.IsDBNull(reader.GetOrdinal("contacto")) ? "" : reader.GetString("contacto"),
                            Telefono = reader.IsDBNull(reader.GetOrdinal("telefono")) ? "" : reader.GetString("telefono"),
                            Email = reader.IsDBNull(reader.GetOrdinal("email")) ? "" : reader.GetString("email"),
                            Direccion = reader.IsDBNull(reader.GetOrdinal("direccion")) ? "" : reader.GetString("direccion"),
                            Estado = reader.GetString("estado")
                        };
                        lista.Add(proveedor);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener proveedores: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return lista;
        }
    }
}
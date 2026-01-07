using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using TechPCStore.Data;
using TechPCStore.Models;

namespace TechPCStore.DAO
{
    public class PedidoDAO
    {
        public List<Pedido> ObtenerTodos()
        {
            List<Pedido> lista = new List<Pedido>();

            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT p.*, c.nombre AS nombre_cliente 
                                   FROM Pedido p 
                                   INNER JOIN Cliente c ON p.id_cliente = c.id_cliente
                                   ORDER BY p.fecha DESC";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    MySqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        Pedido pedido = new Pedido
                        {
                            IdPedido = reader.GetInt32("id_pedido"),
                            Fecha = reader.GetDateTime("fecha"),
                            IdCliente = reader.GetInt32("id_cliente"),
                            NombreCliente = reader.GetString("nombre_cliente"),
                            Total = reader.GetDecimal("total"),
                            Estado = reader.GetString("estado"),
                            Observaciones = reader.IsDBNull(reader.GetOrdinal("observaciones")) ? "" : reader.GetString("observaciones")
                        };
                        lista.Add(pedido);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener pedidos: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return lista;
        }

        public int InsertarPedido(Pedido pedido)
        {
            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"INSERT INTO Pedido (fecha, id_cliente, estado, observaciones) 
                                   VALUES (@fecha, @cliente, @estado, @obs);
                                   SELECT LAST_INSERT_ID();";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@fecha", pedido.Fecha);
                    cmd.Parameters.AddWithValue("@cliente", pedido.IdCliente);
                    cmd.Parameters.AddWithValue("@estado", pedido.Estado);
                    cmd.Parameters.AddWithValue("@obs", pedido.Observaciones ?? "");

                    int idPedido = Convert.ToInt32(cmd.ExecuteScalar());
                    return idPedido;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al insertar pedido: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
        }
        public bool ActualizarEstado(int idPedido, string nuevoEstado)
        {
            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = "UPDATE Pedido SET estado = @estado WHERE id_pedido = @id";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", idPedido);
                    cmd.Parameters.AddWithValue("@estado", nuevoEstado);

                    int result = cmd.ExecuteNonQuery();
                    return result > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar estado: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        public bool InsertarDetalle(DetallePedido detalle)
        {
            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"INSERT INTO DetallePedido (id_pedido, id_producto, cantidad, precio_unitario) 
                                   VALUES (@pedido, @producto, @cantidad, @precio)";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@pedido", detalle.IdPedido);
                    cmd.Parameters.AddWithValue("@producto", detalle.IdProducto);
                    cmd.Parameters.AddWithValue("@cantidad", detalle.Cantidad);
                    cmd.Parameters.AddWithValue("@precio", detalle.PrecioUnitario);

                    int result = cmd.ExecuteNonQuery();
                    return result > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al insertar detalle: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public List<DetallePedido> ObtenerDetalle(int idPedido)
        {
            List<DetallePedido> lista = new List<DetallePedido>();

            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT dp.*, p.nombre AS nombre_producto 
                           FROM DetallePedido dp 
                           INNER JOIN Producto p ON dp.id_producto = p.id_producto
                           WHERE dp.id_pedido = @id
                           ORDER BY dp.id_detalle";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", idPedido);
                    MySqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        DetallePedido detalle = new DetallePedido
                        {
                            IdDetalle = reader.GetInt32("id_detalle"),
                            IdPedido = reader.GetInt32("id_pedido"),
                            IdProducto = reader.GetInt32("id_producto"),
                            NombreProducto = reader.GetString("nombre_producto"),
                            Cantidad = reader.GetInt32("cantidad"),
                            PrecioUnitario = reader.GetDecimal("precio_unitario"),
                            Subtotal = reader.GetDecimal("subtotal")
                        };
                        lista.Add(detalle);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener detalle: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return lista;
        }
    }
}
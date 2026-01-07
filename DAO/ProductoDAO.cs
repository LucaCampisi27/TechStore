using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using TechPCStore.Data;
using TechPCStore.Models;

namespace TechPCStore.DAO
{
    public class ProductoDAO
    {
        public List<Producto> ObtenerTodos()
        {
            List<Producto> lista = new List<Producto>();

            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT p.*, pr.nombre AS nombre_proveedor 
                                   FROM Producto p 
                                   INNER JOIN Proveedor pr ON p.id_proveedor = pr.id_proveedor
                                   WHERE p.estado = 'Disponible'
                                   ORDER BY p.nombre";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    MySqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        Producto producto = new Producto
                        {
                            IdProducto = reader.GetInt32("id_producto"),
                            Nombre = reader.GetString("nombre"),
                            Descripcion = reader.IsDBNull(reader.GetOrdinal("descripcion")) ? "" : reader.GetString("descripcion"),
                            Categoria = reader.GetString("categoria"),
                            Precio = reader.GetDecimal("precio"),
                            Stock = reader.GetInt32("stock"),
                            StockMinimo = reader.GetInt32("stock_minimo"),
                            IdProveedor = reader.GetInt32("id_proveedor"),
                            NombreProveedor = reader.GetString("nombre_proveedor"),
                            Estado = reader.GetString("estado")
                        };
                        lista.Add(producto);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener productos: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return lista;
        }

        public bool Insertar(Producto producto)
        {
            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"INSERT INTO Producto 
                                   (nombre, descripcion, categoria, precio, stock, stock_minimo, id_proveedor) 
                                   VALUES (@nombre, @descripcion, @categoria, @precio, @stock, @stockMin, @proveedor)";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@nombre", producto.Nombre);
                    cmd.Parameters.AddWithValue("@descripcion", producto.Descripcion ?? "");
                    cmd.Parameters.AddWithValue("@categoria", producto.Categoria);
                    cmd.Parameters.AddWithValue("@precio", producto.Precio);
                    cmd.Parameters.AddWithValue("@stock", producto.Stock);
                    cmd.Parameters.AddWithValue("@stockMin", producto.StockMinimo);
                    cmd.Parameters.AddWithValue("@proveedor", producto.IdProveedor);

                    int result = cmd.ExecuteNonQuery();
                    return result > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al insertar producto: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public bool Actualizar(Producto producto)
        {
            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"UPDATE Producto SET 
                                   nombre = @nombre, descripcion = @descripcion, 
                                   categoria = @categoria, precio = @precio, 
                                   stock = @stock, stock_minimo = @stockMin, 
                                   id_proveedor = @proveedor 
                                   WHERE id_producto = @id";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", producto.IdProducto);
                    cmd.Parameters.AddWithValue("@nombre", producto.Nombre);
                    cmd.Parameters.AddWithValue("@descripcion", producto.Descripcion ?? "");
                    cmd.Parameters.AddWithValue("@categoria", producto.Categoria);
                    cmd.Parameters.AddWithValue("@precio", producto.Precio);
                    cmd.Parameters.AddWithValue("@stock", producto.Stock);
                    cmd.Parameters.AddWithValue("@stockMin", producto.StockMinimo);
                    cmd.Parameters.AddWithValue("@proveedor", producto.IdProveedor);

                    int result = cmd.ExecuteNonQuery();
                    return result > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar producto: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public List<Producto> ObtenerBajoStock()
        {
            List<Producto> lista = new List<Producto>();

            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT p.*, pr.nombre AS nombre_proveedor 
                                   FROM Producto p 
                                   INNER JOIN Proveedor pr ON p.id_proveedor = pr.id_proveedor
                                   WHERE p.stock <= p.stock_minimo AND p.estado = 'Disponible'
                                   ORDER BY p.stock ASC";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    MySqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        Producto producto = new Producto
                        {
                            IdProducto = reader.GetInt32("id_producto"),
                            Nombre = reader.GetString("nombre"),
                            Stock = reader.GetInt32("stock"),
                            StockMinimo = reader.GetInt32("stock_minimo"),
                            NombreProveedor = reader.GetString("nombre_proveedor")
                        };
                        lista.Add(producto);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener productos bajo stock: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return lista;
        }
    
    public bool ActualizarStock(int idProducto, int cantidadVendida)
        {
            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"UPDATE Producto 
                           SET stock = stock - @cantidad 
                           WHERE id_producto = @id AND stock >= @cantidad";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", idProducto);
                    cmd.Parameters.AddWithValue("@cantidad", cantidadVendida);

                    int result = cmd.ExecuteNonQuery();
                    return result > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar stock: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public bool VerificarStock(int idProducto, int cantidadRequerida)
        {
            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT stock FROM Producto WHERE id_producto = @id";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", idProducto);

                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        int stockActual = Convert.ToInt32(result);
                        return stockActual >= cantidadRequerida;
                    }
                    return false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al verificar stock: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public int ObtenerStock(int idProducto)
        {
            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT stock FROM Producto WHERE id_producto = @id";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", idProducto);

                    object result = cmd.ExecuteScalar();
                    return result != null ? Convert.ToInt32(result) : 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener stock: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
        }

        public Producto ObtenerPorId(int idProducto)
        {
            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT p.*, pr.nombre AS nombre_proveedor 
                           FROM Producto p 
                           INNER JOIN Proveedor pr ON p.id_proveedor = pr.id_proveedor
                           WHERE p.id_producto = @id";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", idProducto);
                    MySqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        return new Producto
                        {
                            IdProducto = reader.GetInt32("id_producto"),
                            Nombre = reader.GetString("nombre"),
                            Descripcion = reader.IsDBNull(reader.GetOrdinal("descripcion")) ? "" : reader.GetString("descripcion"),
                            Categoria = reader.GetString("categoria"),
                            Precio = reader.GetDecimal("precio"),
                            Stock = reader.GetInt32("stock"),
                            StockMinimo = reader.GetInt32("stock_minimo"),
                            IdProveedor = reader.GetInt32("id_proveedor"),
                            NombreProveedor = reader.GetString("nombre_proveedor"),
                            Estado = reader.GetString("estado")
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener producto: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return null;
        }

        public bool Eliminar(int id)
        {
            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    // Soft delete - cambiar estado a Descontinuado
                    string query = "UPDATE Producto SET estado = 'Descontinuado' WHERE id_producto = @id";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);

                    int result = cmd.ExecuteNonQuery();
                    return result > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar producto: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}

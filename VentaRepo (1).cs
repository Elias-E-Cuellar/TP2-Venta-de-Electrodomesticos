using System;
using MySql.Data.MySqlClient;
 
namespace tienda
{
    public static class VentaRepo
    {
        /// <summary>
        /// Registra la venta completa en una sola transacción SQL.
        /// Si algo falla en cualquier paso → Rollback (nada queda guardado).
        /// </summary>
        public static int RegistrarVenta(int sucursalId, int productoId,
                                         int cantidad, double precioUnitario)
        {
            double total = precioUnitario * cantidad;
 
            using var conn = DB.ObtenerConexion();
            using var tran = conn.BeginTransaction();
 
            try
            {
                // 1) Verificar stock actualizado en BD (evita problemas de concurrencia)
                var cmdStock = new MySqlCommand(
                    "SELECT Stock FROM Producto WHERE Id = @pid",
                    conn, tran);
                cmdStock.Parameters.AddWithValue("@pid", productoId);
                int stockActual = Convert.ToInt32(cmdStock.ExecuteScalar());
 
                if (stockActual < cantidad)
                    throw new Exception(
                        $"Stock insuficiente. Disponible: {stockActual}, solicitado: {cantidad}.");
 
                // 2) Insertar cabecera Venta → obtenemos el Id generado
                var cmdVenta = new MySqlCommand(@"
                    INSERT INTO Venta (SucursalId, Fecha, Total)
                    VALUES (@sid, NOW(), @tot);
                    SELECT LAST_INSERT_ID();", conn, tran);
 
                cmdVenta.Parameters.AddWithValue("@sid", sucursalId);
                cmdVenta.Parameters.AddWithValue("@tot", total);
 
                int ventaId = Convert.ToInt32(cmdVenta.ExecuteScalar());
 
                // 3) Insertar DetalleVenta
                var cmdDetalle = new MySqlCommand(@"
                    INSERT INTO DetalleVenta (VentaId, ProductoId, Cantidad, PrecioUnitario)
                    VALUES (@vid, @pid, @cant, @punit)", conn, tran);
 
                cmdDetalle.Parameters.AddWithValue("@vid",   ventaId);
                cmdDetalle.Parameters.AddWithValue("@pid",   productoId);
                cmdDetalle.Parameters.AddWithValue("@cant",  cantidad);
                cmdDetalle.Parameters.AddWithValue("@punit", precioUnitario);
                cmdDetalle.ExecuteNonQuery();
 
                // 4) Descontar stock en Producto
                var cmdUpdate = new MySqlCommand(@"
                    UPDATE Producto
                    SET Stock = Stock - @cant
                    WHERE Id = @pid", conn, tran);
 
                cmdUpdate.Parameters.AddWithValue("@cant", cantidad);
                cmdUpdate.Parameters.AddWithValue("@pid",  productoId);
                cmdUpdate.ExecuteNonQuery();
 
                tran.Commit();
                return ventaId;
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }
    }
}
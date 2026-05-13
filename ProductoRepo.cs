using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace tienda
{
    public static class ProductoRepo
    {
        // ── Alta ──────────────────────────────────────────────
        public static void Insertar(Producto p, int sucursalId)
        {
            using var conn = DB.ObtenerConexion();
            using var tran = conn.BeginTransaction();

            try
            {
                string tipo = p switch
                {
                    Televisores => "Televisor",
                    Heladeras   => "Heladera",
                    Lavarropas  => "Lavarropas",
                    _           => throw new Exception("Tipo de producto desconocido.")
                };

                var cmd = new MySqlCommand(@"
                    INSERT INTO Producto (Codigo, Nombre, Precio, Stock, Tipo, SucursalId)
                    VALUES (@cod, @nom, @pre, @sto, @tip, @sid);
                    SELECT LAST_INSERT_ID();", conn, tran);

                cmd.Parameters.AddWithValue("@cod", p.Codigo);
                cmd.Parameters.AddWithValue("@nom", p.Nombre);
                cmd.Parameters.AddWithValue("@pre", p.Precio);
                cmd.Parameters.AddWithValue("@sto", p.StockDisponible);
                cmd.Parameters.AddWithValue("@tip", tipo);
                cmd.Parameters.AddWithValue("@sid", sucursalId);

                int productoId = Convert.ToInt32(cmd.ExecuteScalar());

                InsertarEspecifico(p, productoId, conn, tran);

                tran.Commit();
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }

        private static void InsertarEspecifico(
            Producto p, int productoId,
            MySqlConnection conn, MySqlTransaction tran)
        {
            MySqlCommand cmd;

            if (p is Televisores tv)
            {
                cmd = new MySqlCommand(@"
                    INSERT INTO Televisor (ProductoId, Pulgadas, TipoPantalla)
                    VALUES (@id, @pul, @tip)", conn, tran);
                cmd.Parameters.AddWithValue("@id",  productoId);
                cmd.Parameters.AddWithValue("@pul", tv.Pulgadas);
                cmd.Parameters.AddWithValue("@tip", tv.TipoPantalla);
            }
            else if (p is Heladeras h)
            {
                cmd = new MySqlCommand(@"
                    INSERT INTO Heladera (ProductoId, CapacidadL, Tipo)
                    VALUES (@id, @cap, @tip)", conn, tran);
                cmd.Parameters.AddWithValue("@id",  productoId);
                cmd.Parameters.AddWithValue("@cap", h.CapacidadL);
                cmd.Parameters.AddWithValue("@tip", h.Tipo);
            }
            else if (p is Lavarropas l)
            {
                cmd = new MySqlCommand(@"
                    INSERT INTO Lavarropas (ProductoId, Carga, Tipo)
                    VALUES (@id, @car, @tip)", conn, tran);
                cmd.Parameters.AddWithValue("@id",  productoId);
                cmd.Parameters.AddWithValue("@car", l.Carga);
                cmd.Parameters.AddWithValue("@tip", l.Tipo);
            }
            else return;

            cmd.ExecuteNonQuery();
        }

        // ── Listado por sucursal ──────────────────────────────
        public static List<Producto> ObtenerPorSucursal(int sucursalId)
        {
            var lista = new List<Producto>();

            using var conn = DB.ObtenerConexion();

            var cmd = new MySqlCommand(@"
                SELECT p.Id, p.Codigo, p.Nombre, p.Precio, p.Stock, p.Tipo,
                       t.Pulgadas, t.TipoPantalla,
                       h.CapacidadL, h.Tipo AS TipoHel,
                       l.Carga,      l.Tipo AS TipoLav
                FROM Producto p
                LEFT JOIN Televisor  t ON t.ProductoId = p.Id
                LEFT JOIN Heladera   h ON h.ProductoId = p.Id
                LEFT JOIN Lavarropas l ON l.ProductoId = p.Id
                WHERE p.SucursalId = @sid
                ORDER BY p.Codigo", conn);

            cmd.Parameters.AddWithValue("@sid", sucursalId);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                Producto p;
                string tipo = reader["Tipo"].ToString();

                switch (tipo)
                {
                    case "Televisor":
                        p = new Televisores
                        {
                            Pulgadas     = Convert.ToInt32(reader["Pulgadas"]),
                            TipoPantalla = reader["TipoPantalla"].ToString()
                        };
                        break;
                    case "Heladera":
                        p = new Heladeras
                        {
                            CapacidadL = Convert.ToInt32(reader["CapacidadL"]),
                            Tipo       = reader["TipoHel"].ToString()
                        };
                        break;
                    default: // Lavarropas
                        p = new Lavarropas
                        {
                            Carga = Convert.ToInt32(reader["Carga"]),
                            Tipo  = reader["TipoLav"].ToString()
                        };
                        break;
                }

                p.Codigo          = Convert.ToInt32(reader["Codigo"]);
                p.Nombre          = reader["Nombre"].ToString();
                p.Precio          = Convert.ToDouble(reader["Precio"]);
                p.StockDisponible = Convert.ToInt32(reader["Stock"]);

                lista.Add(p);
            }

            return lista;
        }

        // ── Modificar ─────────────────────────────────────────
        public static bool Modificar(int codigo, int sucursalId,
                                     string nuevoNombre, double nuevoPrecio, int nuevoStock)
        {
            using var conn = DB.ObtenerConexion();

            var cmd = new MySqlCommand(@"
                UPDATE Producto
                SET Nombre = @nom, Precio = @pre, Stock = @sto
                WHERE Codigo = @cod AND SucursalId = @sid", conn);

            cmd.Parameters.AddWithValue("@nom", nuevoNombre);
            cmd.Parameters.AddWithValue("@pre", nuevoPrecio);
            cmd.Parameters.AddWithValue("@sto", nuevoStock);
            cmd.Parameters.AddWithValue("@cod", codigo);
            cmd.Parameters.AddWithValue("@sid", sucursalId);

            return cmd.ExecuteNonQuery() > 0;
        }

        // ── Eliminar ──────────────────────────────────────────
        public static bool Eliminar(int codigo, int sucursalId)
        {
            using var conn = DB.ObtenerConexion();
            using var tran = conn.BeginTransaction();

            try
            {
                // Verificar si el producto existe
                var cmdBuscar = new MySqlCommand(@"
                    SELECT Id FROM Producto
                    WHERE Codigo = @cod AND SucursalId = @sid", conn, tran);

                cmdBuscar.Parameters.AddWithValue("@cod", codigo);
                cmdBuscar.Parameters.AddWithValue("@sid", sucursalId);

                var resultado = cmdBuscar.ExecuteScalar();

                // Si no existe, salir limpio sin romper nada
                if (resultado == null)
                {
                    tran.Rollback();
                    return false;
                }

                int productoId = Convert.ToInt32(resultado);

                // Eliminar primero en las subtablas (por las FK)
                foreach (var tabla in new[] { "Televisor", "Heladera", "Lavarropas" })
                {
                    var cmdSub = new MySqlCommand(
                        $"DELETE FROM {tabla} WHERE ProductoId = @id", conn, tran);
                    cmdSub.Parameters.AddWithValue("@id", productoId);
                    cmdSub.ExecuteNonQuery();
                }

                // Eliminar de la tabla padre
                var cmdProd = new MySqlCommand(@"
                    DELETE FROM Producto WHERE Id = @id", conn, tran);
                cmdProd.Parameters.AddWithValue("@id", productoId);
                cmdProd.ExecuteNonQuery();

                tran.Commit();
                return true;
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }

        // ── Buscar Id interno y stock por código ──────────────
        public static (int productoId, int stock) BuscarIdYStock(int codigo, int sucursalId)
        {
            using var conn = DB.ObtenerConexion();

            var cmd = new MySqlCommand(@"
                SELECT Id, Stock FROM Producto
                WHERE Codigo = @cod AND SucursalId = @sid", conn);

            cmd.Parameters.AddWithValue("@cod", codigo);
            cmd.Parameters.AddWithValue("@sid", sucursalId);

            using var r = cmd.ExecuteReader();
            if (r.Read())
                return (Convert.ToInt32(r["Id"]), Convert.ToInt32(r["Stock"]));

            return (-1, 0);
        }

        // ── Verificar si un código ya existe ─────────────────
        public static bool ExisteCodigo(int codigo, int sucursalId)
        {
            var (id, _) = BuscarIdYStock(codigo, sucursalId);
            return id != -1;
        }
    }
}
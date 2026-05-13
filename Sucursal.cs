using System;
using System.Collections.Generic;
 
namespace tienda
{
    public class Sucursal
    {
        public int    Id       { get; set; }   // Id en la BD (1 = Centro, 2 = Norte)
        public string Nombre   { get; set; }
        public List<Producto> Productos { get; set; } = new List<Producto>();
 
        // ── Agregar: guarda en BD y también en la lista local ─
        public void AgregarProducto(Producto p)
        {
            ProductoRepo.Insertar(p, Id);
            Productos.Add(p);
        }
 
        // ── Listar: siempre lee desde BD para mostrar datos frescos ──
        public void ListarProductos()
        {
            Productos = ProductoRepo.ObtenerPorSucursal(Id);
 
            Console.WriteLine($"\nProductos en sucursal {Nombre}");
            Console.WriteLine($"Total: {Productos.Count}");
 
            if (Productos.Count == 0)
            {
                Console.WriteLine("No hay productos cargados en esta sucursal.");
                Console.ReadKey();
                return;
            }
 
            foreach (var p in Productos)
            {
                Console.WriteLine("-------------------");
                p.Mostrar();
            }
 
            Console.ReadKey();
        }
 
        // ── Modificar ─────────────────────────────────────────
        public void ModificarProducto()
        {
            Console.Write("Código del producto a modificar: ");
            if (!int.TryParse(Console.ReadLine(), out int codigo))
            {
                Console.WriteLine("Entrada inválida.");
                Console.ReadKey();
                return;
            }
 
            if (!ProductoRepo.ExisteCodigo(codigo, Id))
            {
                Console.WriteLine($"No se encontró ningún producto con código {codigo}.");
                Console.ReadKey();
                return;
            }
 
            Console.WriteLine("Ingrese los nuevos datos:");
 
            Console.Write("Nuevo nombre: ");
            string nuevoNombre = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(nuevoNombre))
            {
                Console.WriteLine("El nombre no puede estar vacío.");
                Console.ReadKey();
                return;
            }
 
            Console.Write("Nuevo precio base ($): ");
            if (!double.TryParse(Console.ReadLine()?.Replace(',', '.'),
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out double nuevoPrecio) || nuevoPrecio <= 0)
            {
                Console.WriteLine("Precio inválido.");
                Console.ReadKey();
                return;
            }
 
            Console.Write("Nuevo stock: ");
            if (!int.TryParse(Console.ReadLine(), out int nuevoStock) || nuevoStock < 0)
            {
                Console.WriteLine("Stock inválido.");
                Console.ReadKey();
                return;
            }
 
            bool ok = ProductoRepo.Modificar(codigo, Id, nuevoNombre, nuevoPrecio, nuevoStock);
 
            Console.WriteLine(ok
                ? "✔ Producto modificado correctamente."
                : "✖ No se pudo modificar el producto.");
            Console.ReadKey();
        }
 
        // ── Eliminar ──────────────────────────────────────────
        public void EliminarProducto()
        {
            Console.Write("Código del producto a eliminar: ");
            if (!int.TryParse(Console.ReadLine(), out int codigo))
            {
                Console.WriteLine("Entrada inválida.");
                Console.ReadKey();
                return;
            }
 
            if (!ProductoRepo.ExisteCodigo(codigo, Id))
            {
                Console.WriteLine($"No se encontró ningún producto con código {codigo}.");
                Console.ReadKey();
                return;
            }
 
            Console.Write("¿Confirma la eliminación? (s/n): ");
            string confirm = Console.ReadLine()?.Trim().ToLower();
            if (confirm != "s")
            {
                Console.WriteLine("Operación cancelada.");
                Console.ReadKey();
                return;
            }
 
            bool ok = ProductoRepo.Eliminar(codigo, Id);
 
            Console.WriteLine(ok
                ? "✔ Producto eliminado."
                : "✖ No se pudo eliminar el producto.");
            Console.ReadKey();
        }
 
        // ── Registrar venta ───────────────────────────────────
        public void RegistrarVenta()
        {
            // Sincronizar lista desde BD antes de vender
            Productos = ProductoRepo.ObtenerPorSucursal(Id);
 
            if (Productos.Count == 0)
            {
                Console.WriteLine("No hay productos en esta sucursal para vender.");
                Console.ReadKey();
                return;
            }
 
            Console.Write("Ingrese código del producto: ");
            if (!int.TryParse(Console.ReadLine(), out int codigo))
            {
                Console.WriteLine("Entrada inválida.");
                Console.ReadKey();
                return;
            }
 
            Producto producto = Productos.Find(p => p.Codigo == codigo);
            if (producto == null)
            {
                Console.WriteLine("Producto no encontrado.");
                Console.ReadKey();
                return;
            }
 
            if (producto.StockDisponible == 0)
            {
                Console.WriteLine($"\"{producto.Nombre}\" no tiene stock disponible.");
                Console.ReadKey();
                return;
            }
 
            Console.Write($"Cantidad a vender (máx. {producto.StockDisponible}): ");
            if (!int.TryParse(Console.ReadLine(), out int cantidad)
                || cantidad <= 0
                || cantidad > producto.StockDisponible)
            {
                Console.WriteLine("Cantidad inválida.");
                Console.ReadKey();
                return;
            }
 
            try
            {
                var (productoId, _) = ProductoRepo.BuscarIdYStock(codigo, Id);
                double precioFinal  = producto.CalcularPrecioFinal();
                int    ventaId      = VentaRepo.RegistrarVenta(Id, productoId, cantidad, precioFinal);
 
                producto.StockDisponible -= cantidad;
                double total = precioFinal * cantidad;
 
                Console.WriteLine("\n✔ Venta realizada con éxito.");
                Console.WriteLine($"Nro. de venta   : {ventaId}");
                Console.WriteLine($"Producto        : {producto.Nombre}");
                Console.WriteLine($"Cantidad        : {cantidad}");
                Console.WriteLine($"Precio unitario : ${precioFinal:F2}");
                Console.WriteLine($"Total           : ${total:F2}");
                Console.WriteLine($"Stock restante  : {producto.StockDisponible} unidades");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n✖ Error en la venta: {ex.Message}");
            }
 
            Console.ReadKey();
        }
    }
}
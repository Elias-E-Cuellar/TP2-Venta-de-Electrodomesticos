using System;

namespace tienda
{
    class Program
    {
        static void Main(string[] args)
        {
            // Id coincide con el IDENTITY generado en el INSERT del script SQL
            Sucursal centro = new Sucursal { Id = 1, Nombre = "Centro" };
            Sucursal norte = new Sucursal { Id = 2, Nombre = "Norte" };

            int opcionPrincipal;

            do
            {
                Console.Clear();
                Console.WriteLine("=== SISTEMA DE GESTIÓN - ELECTROHOGAR ===");
                Console.WriteLine("1 - Sucursal Centro");
                Console.WriteLine("2 - Sucursal Norte");
                Console.WriteLine("0 - Salir");

                if (!int.TryParse(Console.ReadLine(), out opcionPrincipal))
                {
                    Console.WriteLine("Entrada inválida.");
                    Console.WriteLine("------------------------------------");
                    Console.WriteLine("Presione una tecla para continuar...");
                    Console.ReadKey();
                    continue;
                }

                Sucursal sucursalSeleccionada = null;

                if (opcionPrincipal == 1)
                    sucursalSeleccionada = centro;
                else if (opcionPrincipal == 2)
                    sucursalSeleccionada = norte;

                if (sucursalSeleccionada != null)
                    MenuSucursal(sucursalSeleccionada);

            } while (opcionPrincipal != 0);

            Console.WriteLine("\nHasta luego.");
        }

        static void MenuSucursal(Sucursal sucursal)
        {
            int opcion;

            do
            {
                Console.Clear();
                Console.WriteLine($"=== Sucursal {sucursal.Nombre} ===");
                Console.WriteLine("1 - Agregar producto");
                Console.WriteLine("2 - Listar productos");
                Console.WriteLine("3 - Modificar producto");
                Console.WriteLine("4 - Eliminar producto");
                Console.WriteLine("5 - Registrar venta");
                Console.WriteLine("0 - Volver al menú principal");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("Entrada inválida.");
                    Console.WriteLine("------------------------------------");
                    Console.WriteLine("Presione una tecla para continuar...");
                    Console.ReadKey();
                    continue;
                }

                switch (opcion)
                {
                    case 1: AgregarProducto(sucursal); break;
                    case 2: sucursal.ListarProductos(); break;
                    case 3: sucursal.ModificarProducto(); break;
                    case 4: sucursal.EliminarProducto(); break;
                    case 5: sucursal.RegistrarVenta(); break;
                    case 0: break;
                    default:
                        Console.WriteLine("Opción inválida.");
                        Console.ReadKey();
                        break;
                }

            } while (opcion != 0);
        }

        static void AgregarProducto(Sucursal sucursal)
        {
            Console.Clear();
            Console.WriteLine("Seleccione tipo de producto:");
            Console.WriteLine("1 - Televisor");
            Console.WriteLine("2 - Heladera");
            Console.WriteLine("3 - Lavarropas");

            if (!int.TryParse(Console.ReadLine(), out int tipo) || tipo < 1 || tipo > 3)
            {
                Console.WriteLine("Tipo inválido.");
                Console.WriteLine("------------------------------------");
                Console.WriteLine("Presione una tecla para continuar...");
                Console.ReadKey();
                return;
            }

            Producto p = tipo switch
            {
                1 => new Televisores(),
                2 => new Heladeras(),
                3 => new Lavarropas(),
                _ => null
            };

            // ── Código (único por sucursal, validado contra BD) ──
            Console.Write("Código: ");
            if (!int.TryParse(Console.ReadLine(), out int codigo) || codigo <= 0)
            {
                Console.WriteLine("Código inválido.");
                Console.ReadKey();
                return;
            }
            if (ProductoRepo.ExisteCodigo(codigo, sucursal.Id))
            {
                Console.WriteLine($"Ya existe un producto con el código {codigo} en esta sucursal.");
                Console.ReadKey();
                return;
            }
            p.Codigo = codigo;

            // ── Nombre ──
            Console.Write("Nombre: ");
            string nombre = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(nombre))
            {
                Console.WriteLine("El nombre no puede estar vacío.");
                Console.ReadKey();
                return;
            }
            p.Nombre = nombre;

            // ── Precio ──
            Console.Write("Precio base ($): ");
            if (!double.TryParse(Console.ReadLine()?.Replace(',', '.'),
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out double precio) || precio <= 0)
            {
                Console.WriteLine("Precio inválido.");
                Console.ReadKey();
                return;
            }
            p.Precio = precio;

            // ── Stock ──
            Console.Write("Stock inicial: ");
            if (!int.TryParse(Console.ReadLine(), out int stock) || stock < 0)
            {
                Console.WriteLine("Stock inválido.");
                Console.ReadKey();
                return;
            }
            p.StockDisponible = stock;

            // ── Datos específicos por tipo ──
            if (p is Televisores tv)
            {
                Console.Write("Pulgadas: ");
                if (!int.TryParse(Console.ReadLine(), out int pulgadas) || pulgadas <= 0)
                {
                    Console.WriteLine("Pulgadas inválidas.");
                    Console.ReadKey();
                    return;
                }
                tv.Pulgadas = pulgadas;

                Console.WriteLine("Tipo de pantalla:");
                for (int i = 0; i < Tipos.TiposPantalla.Length; i++)
                    Console.WriteLine($"{i + 1} - {Tipos.TiposPantalla[i]}");

                if (!int.TryParse(Console.ReadLine(), out int opPantalla)
                    || opPantalla < 1 || opPantalla > Tipos.TiposPantalla.Length)
                {
                    Console.WriteLine("Opción inválida.");
                    Console.ReadKey();
                    return;
                }
                tv.TipoPantalla = Tipos.TiposPantalla[opPantalla - 1];
            }
            else if (p is Heladeras h)
            {
                Console.Write("Capacidad (L): ");
                if (!int.TryParse(Console.ReadLine(), out int cap) || cap <= 0)
                {
                    Console.WriteLine("Capacidad inválida.");
                    Console.ReadKey();
                    return;
                }
                h.CapacidadL = cap;

                Console.WriteLine("Tipo de heladera:");
                for (int i = 0; i < Tipos.TiposHeladera.Length; i++)
                    Console.WriteLine($"{i + 1} - {Tipos.TiposHeladera[i]}");

                if (!int.TryParse(Console.ReadLine(), out int opHel)
                    || opHel < 1 || opHel > Tipos.TiposHeladera.Length)
                {
                    Console.WriteLine("Opción inválida.");
                    Console.ReadKey();
                    return;
                }
                h.Tipo = Tipos.TiposHeladera[opHel - 1];
            }
            else if (p is Lavarropas l)
            {
                Console.Write("Carga (kg): ");
                if (!int.TryParse(Console.ReadLine(), out int carga) || carga <= 0)
                {
                    Console.WriteLine("Carga inválida.");
                    Console.ReadKey();
                    return;
                }
                l.Carga = carga;

                Console.WriteLine("Tipo de lavarropas:");
                for (int i = 0; i < Tipos.TiposLavarropas.Length; i++)
                    Console.WriteLine($"{i + 1} - {Tipos.TiposLavarropas[i]}");

                if (!int.TryParse(Console.ReadLine(), out int opLav)
                    || opLav < 1 || opLav > Tipos.TiposLavarropas.Length)
                {
                    Console.WriteLine("Opción inválida.");
                    Console.ReadKey();
                    return;
                }
                l.Tipo = Tipos.TiposLavarropas[opLav - 1];
            }

            try
            {
                sucursal.AgregarProducto(p);
                Console.WriteLine($"\n✔ \"{p.Nombre}\" agregado a la sucursal {sucursal.Nombre}.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n✖ Error al guardar: {ex.Message}");
            }

            Console.ReadKey();
        }
    }
}

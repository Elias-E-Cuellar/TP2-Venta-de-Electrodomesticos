using System;

namespace tienda
{
    public static class Tipos
    {
        public static readonly string[] TiposHeladera = { "Freezer", "NoFrost" };
        public static readonly string[] TiposLavarropas = { "Automatico", "SemiAutomatico" };
        public static readonly string[] TiposPantalla = { "LED", "LCD", "OLED" };
    }

    public abstract class Producto
    {
        public int Codigo { get; set; }
        public string Nombre { get; set; }
        public double Precio { get; set; }
        public int StockDisponible { get; set; }

        public abstract double CalcularPrecioFinal();

        public virtual void Mostrar()
        {
            Console.WriteLine($"Código: {Codigo}");
            Console.WriteLine($"Nombre: {Nombre}");
            Console.WriteLine($"Precio base: ${Precio:F2}");
            Console.WriteLine($"Precio final: ${CalcularPrecioFinal():F2}");
            Console.WriteLine($"Stock: {StockDisponible}");
        }
    }

    public class Televisores : Producto
    {
        public int Pulgadas { get; set; }
        public string TipoPantalla { get; set; }

        public override double CalcularPrecioFinal() => Precio * 1.21;

        public override void Mostrar()
        {
            base.Mostrar();
            Console.WriteLine($"Pulgadas: {Pulgadas}\"");
            Console.WriteLine($"Tipo pantalla: {TipoPantalla}");
        }
    }

    public class Heladeras : Producto
    {
        public int CapacidadL { get; set; }
        public string Tipo { get; set; }

        public override double CalcularPrecioFinal() => Precio * 1.18;

        public override void Mostrar()
        {
            base.Mostrar();
            Console.WriteLine($"Capacidad: {CapacidadL}L");
            Console.WriteLine($"Tipo: {Tipo}");
        }
    }

    public class Lavarropas : Producto
    {
        public int Carga { get; set; }
        public string Tipo { get; set; }

        public override double CalcularPrecioFinal() => Precio * 1.15;

        public override void Mostrar()
        {
            base.Mostrar();
            Console.WriteLine($"Carga: {Carga}kg");
            Console.WriteLine($"Tipo: {Tipo}");
        }
    }
}
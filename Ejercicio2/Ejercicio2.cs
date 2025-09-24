using System;
using System.Collections.Generic;

class Program
{
    struct Producto
    {
        public string Nombre;
        public double Precio;
        public int Cantidad;
    }

    static void Main(string[] args)
    {
        List<Producto> productos = new List<Producto>();
        double subtotal = 0;
        double impuesto = 0;
        double total = 0;

        IngresarProductos(productos);
        subtotal = CalcularSubtotal(productos);
        impuesto = AplicarImpuestos(subtotal);
        total = subtotal + impuesto;
        ImprimirFactura(productos, subtotal, impuesto, total);
    }

    static void IngresarProductos(List<Producto> productos)
    {
        Console.WriteLine("=== Ingreso de productos ===");
        Console.Write("Ingrese la cantidad de productos: ");
        int cantidad = int.Parse(Console.ReadLine());

        for (int i = 0; i < cantidad; i++)
        {
            Producto producto = new Producto();
            Console.Write($"Ingrese el nombre del producto {i + 1}: ");
            producto.Nombre = Console.ReadLine();
            Console.Write("Ingrese el precio unitario: ");
            producto.Precio = double.Parse(Console.ReadLine());
            Console.Write("Ingrese la cantidad: ");
            producto.Cantidad = int.Parse(Console.ReadLine());
            productos.Add(producto);
        }
    }

    static double CalcularSubtotal(List<Producto> productos)
    {
        double subtotal = 0;
        foreach (var producto in productos)
        {
            subtotal += producto.Precio * producto.Cantidad;
        }
        return subtotal;
    }

    static double AplicarImpuestos(double subtotal)
    {
        Console.Write("Ingrese el porcentaje de impuesto (ej. 16 para 16%): ");
        double porcentaje = double.Parse(Console.ReadLine());
        return subtotal * (porcentaje / 100);
    }

    static void ImprimirFactura(List<Producto> productos, double subtotal, double impuesto, double total)
    {
        Console.WriteLine("\n=== Factura ===");
        Console.WriteLine("Productos:");
        foreach (var producto in productos)
        {
            Console.WriteLine($"{producto.Nombre}: {producto.Cantidad} x ${producto.Precio:F2} = ${producto.Precio * producto.Cantidad:F2}");
        }
        Console.WriteLine($"Subtotal: ${subtotal:F2}");
        Console.WriteLine($"Impuesto: ${impuesto:F2}");
        Console.WriteLine($"Total: ${total:F2}");
        Console.WriteLine("-------------------");
    }
}
using System;

class Ejercicio3
{
    static double saldo = 1000.00; // Saldo inicial simulado

    static void Main(string[] args)
    {
        if (IniciarSesion())
        {
            bool continuar = true;
            while (continuar)
            {
                MostrarMenu();
                int opcion = int.Parse(Console.ReadLine());
                switch (opcion)
                {
                    case 1:
                        ConsultarSaldo();
                        break;
                    case 2:
                        RealizarRetiro();
                        break;
                    case 3:
                        RealizarDeposito();
                        break;
                    case 4:
                        continuar = false;
                        CerrarSesion();
                        break;
                    default:
                        Console.WriteLine("Opción inválida. Intente de nuevo.");
                        break;
                }
            }
        }
        else
        {
            Console.WriteLine("Inicio de sesión fallido. Programa terminado.");
        }
    }

    static bool IniciarSesion()
    {
        Console.WriteLine("=== Inicio de sesión ===");
        Console.Write("Ingrese su PIN (simulado, use 1234): ");
        string pin = Console.ReadLine();
        return pin == "1234"; // PIN simulado
    }

    static void ConsultarSaldo()
    {
        Console.WriteLine($"\n=== Consulta de saldo ===\nSu saldo actual es: ${saldo:F2}");
    }

    static void RealizarRetiro()
    {
        Console.WriteLine("\n=== Retiro ===");
        Console.Write("Ingrese la cantidad a retirar: ");
        double cantidad = double.Parse(Console.ReadLine());
        if (cantidad <= saldo && cantidad > 0)
        {
            saldo -= cantidad;
            Console.WriteLine($"Retiro exitoso. Nuevo saldo: ${saldo:F2}");
        }
        else
        {
            Console.WriteLine("Cantidad inválida o saldo insuficiente.");
        }
    }

    static void RealizarDeposito()
    {
        Console.WriteLine("\n=== Depósito ===");
        Console.Write("Ingrese la cantidad a depositar: ");
        double cantidad = double.Parse(Console.ReadLine());
        if (cantidad > 0)
        {
            saldo += cantidad;
            Console.WriteLine($"Depósito exitoso. Nuevo saldo: ${saldo:F2}");
        }
        else
        {
            Console.WriteLine("Cantidad inválida.");
        }
    }

    static void CerrarSesion()
    {
        Console.WriteLine("\n=== Cierre de sesión ===\nSesión cerrada. Gracias por usar el cajero.");
    }

    static void MostrarMenu()
    {
        Console.WriteLine("\n=== Menú ===\n1. Consultar saldo\n2. Retiro\n3. Depósito\n4. Salir");
        Console.Write("Seleccione una opción: ");
    }
}
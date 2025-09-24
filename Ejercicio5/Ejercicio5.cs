using System;
using System.Collections.Generic;

class Program
{
    struct Vehiculo
    {
        public string Placa;
        public DateTime HoraEntrada;
        public int Espacio;
    }

    static List<Vehiculo> parqueados = new List<Vehiculo>();
    static int totalEspacios = 10;
    static double tarifaPorHora = 5.00;

    static void Main(string[] args)
    {
        bool continuar = true;

        while (continuar)
        {
            MostrarMenu();
            int opcion = int.Parse(Console.ReadLine());
            switch (opcion)
            {
                case 1:
                    EntradaVehiculo();
                    break;
                case 2:
                    SalidaVehiculo();
                    break;
                case 3:
                    continuar = false;
                    break;
                default:
                    Console.WriteLine("Opción inválida. Intente de nuevo.");
                    break;
            }
        }
    }

    static void MostrarMenu()
    {
        Console.WriteLine("\n=== Sistema de Parqueo ===\n1. Entrada de vehículo\n2. Salida de vehículo\n3. Salir");
        Console.Write("Seleccione una opción: ");
    }

    static void EntradaVehiculo()
    {
        Console.WriteLine("\n=== Entrada de vehículo ===");
        Console.Write("Ingrese la placa del vehículo: ");
        string placa = Console.ReadLine();

        int espacio = AsignarEspacio();
        if (espacio != -1)
        {
            Vehiculo vehiculo = new Vehiculo
            {
                Placa = placa,
                HoraEntrada = DateTime.Now,
                Espacio = espacio
            };
            parqueados.Add(vehiculo);
            Console.WriteLine($"Vehículo ingresado en espacio {espacio}. Hora de entrada: {vehiculo.HoraEntrada}");
        }
        else
        {
            Console.WriteLine("No hay espacios disponibles.");
        }
    }

    static int AsignarEspacio()
    {
        HashSet<int> espaciosOcupados = new HashSet<int>();
        foreach (var vehiculo in parqueados)
        {
            espaciosOcupados.Add(vehiculo.Espacio);
        }

        for (int i = 1; i <= totalEspacios; i++)
        {
            if (!espaciosOcupados.Contains(i))
            {
                return i;
            }
        }
        return -1;
    }

    static void SalidaVehiculo()
    {
        Console.WriteLine("\n=== Salida de vehículo ===");
        Console.Write("Ingrese la placa del vehículo: ");
        string placa = Console.ReadLine();
        int index = -1;

        for (int i = 0; i < parqueados.Count; i++)
        {
            if (parqueados[i].Placa == placa)
            {
                index = i;
                break;
            }
        }

        if (index != -1)
        {
            Vehiculo vehiculo = parqueados[index];
            DateTime horaSalida = DateTime.Now;
            double cobro = CalcularCobro(vehiculo.HoraEntrada, horaSalida);
            Console.WriteLine($"Vehículo en espacio {vehiculo.Espacio}. Hora de salida: {horaSalida}");
            Console.WriteLine($"Tiempo estacionado: {(horaSalida - vehiculo.HoraEntrada).TotalHours:F2} horas");
            Console.WriteLine($"Cobro total: ${cobro:F2}");
            parqueados.RemoveAt(index);
        }
        else
        {
            Console.WriteLine("Vehículo no encontrado.");
        }
    }

    static double CalcularCobro(DateTime entrada, DateTime salida)
    {
        double horas = (salida - entrada).TotalHours;
        return Math.Ceiling(horas) * tarifaPorHora;
    }
}
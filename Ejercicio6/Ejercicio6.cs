using System;

class Program
{
    struct Empleado
    {
        public string Nombre;
        public double TarifaPorHora;
        public double HorasTrabajadas;
        public double SalarioBruto;
        public double Deducciones;
        public double SalarioNeto;
    }

    static void Main(string[] args)
    {
        Empleado empleado = new Empleado();
        IngresarDatos(ref empleado);
        CalcularHorasTrabajadas(ref empleado);
        CalcularSalarioBruto(ref empleado);
        CalcularDeducciones(ref empleado);
        CalcularSalarioNeto(ref empleado);
        MostrarResultados(empleado);
    }

    static void IngresarDatos(ref Empleado empleado)
    {
        Console.WriteLine("=== Ingreso de datos ===");
        Console.Write("Ingrese el nombre del empleado: ");
        empleado.Nombre = Console.ReadLine();
        Console.Write("Ingrese la tarifa por hora: ");
        empleado.TarifaPorHora = double.Parse(Console.ReadLine());
    }

    static void CalcularHorasTrabajadas(ref Empleado empleado)
    {
        Console.Write("Ingrese las horas trabajadas: ");
        empleado.HorasTrabajadas = double.Parse(Console.ReadLine());
    }

    static void CalcularSalarioBruto(ref Empleado empleado)
    {
        empleado.SalarioBruto = empleado.TarifaPorHora * empleado.HorasTrabajadas;
    }

    static void CalcularDeducciones(ref Empleado empleado)
    {
        Console.Write("Ingrese el porcentaje de deducciones (ej. 10 para 10%): ");
        double porcentaje = double.Parse(Console.ReadLine());
        empleado.Deducciones = empleado.SalarioBruto * (porcentaje / 100);
    }

    static void CalcularSalarioNeto(ref Empleado empleado)
    {
        empleado.SalarioNeto = empleado.SalarioBruto - empleado.Deducciones;
    }

    static void MostrarResultados(Empleado empleado)
    {
        Console.WriteLine("\n=== Resultados de la nómina ===");
        Console.WriteLine($"Empleado: {empleado.Nombre}");
        Console.WriteLine($"Tarifa por hora: ${empleado.TarifaPorHora:F2}");
        Console.WriteLine($"Horas trabajadas: {empleado.HorasTrabajadas:F2}");
        Console.WriteLine($"Salario bruto: ${empleado.SalarioBruto:F2}");
        Console.WriteLine($"Deducciones: ${empleado.Deducciones:F2}");
        Console.WriteLine($"Salario neto: ${empleado.SalarioNeto:F2}");
    }
}
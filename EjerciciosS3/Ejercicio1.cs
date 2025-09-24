using System;
using System.Collections.Generic;

class Ejercicio1
{
    struct Estudiante
    {
        public string Nombre;
        public double[] Calificaciones;
        public double Promedio;
        public string Estado;
    }

    static void Main(string[] args)
    {
        List<Estudiante> estudiantes = new List<Estudiante>();
        IngresarDatos(estudiantes);
        CalcularPromedios(estudiantes);
        DeterminarEstado(estudiantes);
        MostrarResultados(estudiantes);
    }

    static void IngresarDatos(List<Estudiante> estudiantes)
    {
        Console.WriteLine("=== Ingreso de datos ===");
        Console.Write("Ingrese la cantidad de estudiantes: ");
        int cantidad = int.Parse(Console.ReadLine());

        for (int i = 0; i < cantidad; i++)
        {
            Estudiante estudiante = new Estudiante();
            Console.Write($"Ingrese el nombre del estudiante {i + 1}: ");
            estudiante.Nombre = Console.ReadLine();
            Console.Write("Ingrese la cantidad de calificaciones: ");
            int numCalificaciones = int.Parse(Console.ReadLine());
            estudiante.Calificaciones = new double[numCalificaciones];

            for (int j = 0; j < numCalificaciones; j++)
            {
                Console.Write($"Ingrese la calificación {j + 1}: ");
                estudiante.Calificaciones[j] = double.Parse(Console.ReadLine());
            }

            estudiantes.Add(estudiante);
        }
    }

    static void CalcularPromedios(List<Estudiante> estudiantes)
    {
        for (int i = 0; i < estudiantes.Count; i++)
        {
            Estudiante estudiante = estudiantes[i];
            double suma = 0;
            foreach (double calificacion in estudiante.Calificaciones)
            {
                suma += calificacion;
            }
            estudiante.Promedio = suma / estudiante.Calificaciones.Length;
            estudiantes[i] = estudiante;
        }
    }

    static void DeterminarEstado(List<Estudiante> estudiantes)
    {
        for (int i = 0; i < estudiantes.Count; i++)
        {
            Estudiante estudiante = estudiantes[i];
            estudiante.Estado = estudiante.Promedio >= 60 ? "Aprobado" : "Reprobado";
            estudiantes[i] = estudiante;
        }
    }

    static void MostrarResultados(List<Estudiante> estudiantes)
    {
        Console.WriteLine("\n=== Resultados ===");
        foreach (var estudiante in estudiantes)
        {
            Console.WriteLine($"Estudiante: {estudiante.Nombre}");
            Console.WriteLine($"Promedio: {estudiante.Promedio:F2}");
            Console.WriteLine($"Estado: {estudiante.Estado}");
            Console.WriteLine("-------------------");
        }
    }
}
using System;
using System.Collections.Generic;

class Ejercicio4
{
    struct Libro
    {
        public string Titulo;
        public string Autor;
        public string ISBN;
        public int Anio;
    }

    static void Main(string[] args)
    {
        List<Libro> inventario = new List<Libro>();
        bool continuar = true;

        while (continuar)
        {
            MostrarMenu();
            int opcion = int.Parse(Console.ReadLine());
            switch (opcion)
            {
                case 1:
                    RegistrarLibro(inventario);
                    break;
                case 2:
                    BuscarLibro(inventario);
                    break;
                case 3:
                    ActualizarLibro(inventario);
                    break;
                case 4:
                    EliminarLibro(inventario);
                    break;
                case 5:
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
        Console.WriteLine("\n=== Gestión de Inventario de Libros ===\n1. Registrar libro\n2. Buscar libro\n3. Actualizar libro\n4. Eliminar libro\n5. Salir");
        Console.Write("Seleccione una opción: ");
    }

    static void RegistrarLibro(List<Libro> inventario)
    {
        Console.WriteLine("\n=== Registro de libro ===");
        Libro libro = new Libro();
        Console.Write("Ingrese el título: ");
        libro.Titulo = Console.ReadLine();
        Console.Write("Ingrese el autor: ");
        libro.Autor = Console.ReadLine();
        Console.Write("Ingrese el ISBN: ");
        libro.ISBN = Console.ReadLine();
        Console.Write("Ingrese el año de publicación: ");
        libro.Anio = int.Parse(Console.ReadLine());
        inventario.Add(libro);
        Console.WriteLine("Libro registrado exitosamente.");
    }

    static void BuscarLibro(List<Libro> inventario)
    {
        Console.WriteLine("\n=== Búsqueda de libro ===");
        Console.Write("Ingrese el ISBN o título a buscar: ");
        string busqueda = Console.ReadLine().ToLower();
        bool encontrado = false;

        foreach (var libro in inventario)
        {
            if (libro.ISBN.ToLower().Contains(busqueda) || libro.Titulo.ToLower().Contains(busqueda))
            {
                Console.WriteLine($"Título: {libro.Titulo}, Autor: {libro.Autor}, ISBN: {libro.ISBN}, Año: {libro.Anio}");
                encontrado = true;
            }
        }

        if (!encontrado)
        {
            Console.WriteLine("Libro no encontrado.");
        }
    }

    static void ActualizarLibro(List<Libro> inventario)
    {
        Console.WriteLine("\n=== Actualización de libro ===");
        Console.Write("Ingrese el ISBN del libro a actualizar: ");
        string isbn = Console.ReadLine();
        int index = -1;

        for (int i = 0; i < inventario.Count; i++)
        {
            if (inventario[i].ISBN == isbn)
            {
                index = i;
                break;
            }
        }

        if (index != -1)
        {
            Libro libro = inventario[index];
            Console.Write("Nuevo título (deje vacío para mantener): ");
            string nuevoTitulo = Console.ReadLine();
            if (!string.IsNullOrEmpty(nuevoTitulo)) libro.Titulo = nuevoTitulo;

            Console.Write("Nuevo autor (deje vacío para mantener): ");
            string nuevoAutor = Console.ReadLine();
            if (!string.IsNullOrEmpty(nuevoAutor)) libro.Autor = nuevoAutor;

            Console.Write("Nuevo año (deje vacío para mantener): ");
            string nuevoAnioStr = Console.ReadLine();
            if (!string.IsNullOrEmpty(nuevoAnioStr)) libro.Anio = int.Parse(nuevoAnioStr);

            inventario[index] = libro;
            Console.WriteLine("Libro actualizado exitosamente.");
        }
        else
        {
            Console.WriteLine("Libro no encontrado.");
        }
    }

    static void EliminarLibro(List<Libro> inventario)
    {
        Console.WriteLine("\n=== Eliminación de libro ===");
        Console.Write("Ingrese el ISBN del libro a eliminar: ");
        string isbn = Console.ReadLine();
        int index = -1;

        for (int i = 0; i < inventario.Count; i++)
        {
            if (inventario[i].ISBN == isbn)
            {
                index = i;
                break;
            }
        }

        if (index != -1)
        {
            inventario.RemoveAt(index);
            Console.WriteLine("Libro eliminado exitosamente.");
        }
        else
        {
            Console.WriteLine("Libro no encontrado.");
        }
    }
}
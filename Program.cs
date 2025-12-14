using System;

class Program
{
    static void Main(string[] args)
    {
        Estudiante est = new Estudiante();

        Console.Write("Ingrese ID: ");
        est.Id = int.Parse(Console.ReadLine());

        Console.Write("Ingrese nombres: ");
        est.Nombres = Console.ReadLine();

        Console.Write("Ingrese apellidos: ");
        est.Apellidos = Console.ReadLine();

        Console.Write("Ingrese dirección: ");
        est.Direccion = Console.ReadLine();

        for (int i = 0; i < 3; i++)
        {
            Console.Write($"Ingrese teléfono {i + 1}: ");
            est.Telefonos[i] = Console.ReadLine();
        }

        Console.WriteLine("\n--- DATOS DEL ESTUDIANTE ---");
        Console.WriteLine("ID: " + est.Id);
        Console.WriteLine("Nombre: " + est.Nombres + " " + est.Apellidos);
        Console.WriteLine("Dirección: " + est.Direccion);

        Console.WriteLine("Teléfonos:");
        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine("- " + est.Telefonos[i]);
        }
    }
}
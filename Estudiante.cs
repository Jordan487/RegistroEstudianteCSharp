using System;

public class Estudiante
{
    // Atributos
    public int Id;
    public string Nombres;
    public string Apellidos;
    public string Direccion;

    // Array para los teléfonos
    public string[] Telefonos;

    // Constructor
    public Estudiante()
    {
        Telefonos = new string[3];
    }
}

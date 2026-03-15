using System;
using MyApp.File;
using MyApp.Personas;
using MyApp.File;

partial class Program
{
    public static void Main(string[] args)
    {
        // llamar a los metodos de cada clase para mostrar su funcionalidad
        Console.WriteLine("Ingrese el nombre:");
        string name = Console.ReadLine() ?? "";
        Console.WriteLine("Ingrese la edad:");
        string age = Console.ReadLine() ?? "";
        Console.WriteLine("Ingrese el genero:");
        string gender = Console.ReadLine() ?? "";
        Console.WriteLine("Ingrese la ocupacion:");
        string occupation = Console.ReadLine() ?? "";
        Persona persona1 = new Persona(name, age, gender, occupation);
        string information = persona1.GetInfo();
        string path = Directory.GetCurrentDirectory();
        string filePath = Path.Combine(path, "Archivos");
        FilesGestor fileGestor = new FilesGestor(filePath) { path = filePath };
        fileGestor.CreateAndSAveFile(information, DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".txt");
        string content = fileGestor.ShowAllTextFile(filePath + $"\\{DateTime.Now.ToString("yyyyMMdd_HHmmss")}.txt");
        Console.WriteLine(content);
    }
}
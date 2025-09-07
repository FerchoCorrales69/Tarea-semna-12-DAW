using System;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Text;

class Program
{
    // Rutas de archivos y base de datos
    private static readonly string dataDirectory = "Datos";
    private static readonly string estudiantesTxtPath = Path.Combine(dataDirectory, "estudiantes.txt");
    private static readonly string calificacionesJsonPath = Path.Combine(dataDirectory, "calificaciones.json");
    private static readonly string asistenciaCsvPath = Path.Combine(dataDirectory, "asistencia.csv");
    private static readonly string dbPath = Path.Combine(dataDirectory, "estudiantes.db");

    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("Unidad Educativa \"Aída Gallegos de Moncayo\"");
        Console.WriteLine("Sistema de gestión de datos escolares - Versión Consola C#");

        // Crear el directorio de datos si no existe
        Directory.CreateDirectory(dataDirectory);

        // Inicializar la base de datos
        InitializeDatabase();

        while (true)
        {
            Console.WriteLine("\n--- Menú de Opciones ---");
            Console.WriteLine("1. Registrar nuevo estudiante");
            Console.WriteLine("2. Ver lista de estudiantes");
            Console.WriteLine("3. Ver calificaciones (JSON)");
            Console.WriteLine("4. Ver asistencia (CSV)");
            Console.WriteLine("5. Salir");
            Console.Write("Seleccione una opción: ");

            string opcion = Console.ReadLine();
            switch (opcion)
            {
                case "1":
                    RegistrarEstudiante();
                    break;
                case "2":
                    VerEstudiantesDB();
                    break;
                case "3":
                    VerCalificacionesJson();
                    break;
                case "4":
                    VerAsistenciaCsv();
                    break;
                case "5":
                    return;
                default:
                    Console.WriteLine("Opción no válida. Intente de nuevo.");
                    break;
            }
        }
    }

    // ----------------------------------------------------
    // --- Lógica para registrar y ver datos ---
    // ----------------------------------------------------

    static void RegistrarEstudiante()
    {
        Console.WriteLine("\n--- Registrar Nuevo Estudiante ---");
        Console.Write("Nombre: ");
        string nombre = Console.ReadLine();
        Console.Write("Grado: ");
        string grado = Console.ReadLine();

        // Guardar en TXT
        File.AppendAllText(estudiantesTxtPath, $"{nombre},{grado}\n");
        Console.WriteLine("Estudiante guardado en estudiantes.txt.");

        // Guardar en JSON (ejemplo de calificación)
        var calificacion = new { Estudiante = nombre, Materia = "Matemáticas", Nota = 9.5 };
        string json = JsonSerializer.Serialize(calificacion);
        File.AppendAllText(calificacionesJsonPath, json + Environment.NewLine);
        Console.WriteLine("Calificación guardada en calificaciones.json.");

        // Guardar en CSV (ejemplo de asistencia)
        string csvLine = $"{nombre},{DateTime.Now.ToShortDateString()},Presente";
        File.AppendAllText(asistenciaCsvPath, csvLine + Environment.NewLine);
        Console.WriteLine("Asistencia guardada en asistencia.csv.");

        // Guardar en la base de datos SQLite
        using (var connection = new SQLiteConnection($"Data Source={dbPath};Version=3;"))
        {
            connection.Open();
            string sql = "INSERT INTO Estudiantes (Nombre, Grado) VALUES (@nombre, @grado)";
            using (var command = new SQLiteCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@nombre", nombre);
                command.Parameters.AddWithValue("@grado", grado);
                command.ExecuteNonQuery();
            }
        }
        Console.WriteLine("Estudiante guardado en la base de datos.");
    }

    static void VerEstudiantesDB()
    {
        Console.WriteLine("\n--- Estudiantes Registrados (Desde DB) ---");
        using (var connection = new SQLiteConnection($"Data Source={dbPath};Version=3;"))
        {
            connection.Open();
            string sql = "SELECT * FROM Estudiantes";
            using (var command = new SQLiteCommand(sql, connection))
            {
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Console.WriteLine($"ID: {reader["Id"]}, Nombre: {reader["Nombre"]}, Grado: {reader["Grado"]}");
                    }
                }
            }
        }
    }

    static void VerCalificacionesJson()
    {
        Console.WriteLine("\n--- Calificaciones (Desde JSON) ---");
        if (!File.Exists(calificacionesJsonPath))
        {
            Console.WriteLine("No se encontraron calificaciones.");
            return;
        }
        string[] lines = File.ReadAllLines(calificacionesJsonPath);
        foreach (string line in lines)
        {
            Console.WriteLine(line);
        }
    }

    static void VerAsistenciaCsv()
    {
        Console.WriteLine("\n--- Asistencia (Desde CSV) ---");
        if (!File.Exists(asistenciaCsvPath))
        {
            Console.WriteLine("No se encontró registro de asistencia.");
            return;
        }
        string[] lines = File.ReadAllLines(asistenciaCsvPath);
        foreach (string line in lines)
        {
            Console.WriteLine(line);
        }
    }

    // ----------------------------------------------------
    // --- Lógica de la Base de Datos SQLite ---
    // ----------------------------------------------------

    static void InitializeDatabase()
    {
        if (!File.Exists(dbPath))
        {
            SQLiteConnection.CreateFile(dbPath);
            using (var connection = new SQLiteConnection($"Data Source={dbPath};Version=3;"))
            {
                connection.Open();
                string sql = "CREATE TABLE Estudiantes (Id INTEGER PRIMARY KEY, Nombre TEXT, Grado TEXT)";
                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
            Console.WriteLine("Base de datos creada y lista.");
        }
    }
}


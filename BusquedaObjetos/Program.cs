namespace BusquedaObjetos
{
    class Estudiante
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<Estudiante> estudiantes = new List<Estudiante>
            {
                new Estudiante{Id=101, Nombre="Ana"},
                new Estudiante{Id=102, Nombre="Luis"},
                new Estudiante{Id=103, Nombre="Carla"},
                new Estudiante{Id=104, Nombre="Pedro"},
                new Estudiante{Id=105, Nombre="Sofía"},
                new Estudiante{Id=106, Nombre="Miguel"},
                new Estudiante{Id=107, Nombre="Valeria"},
                new Estudiante{Id=108, Nombre="Andrés"},
                new Estudiante{Id=109, Nombre="Lucía"},
                new Estudiante{Id=110, Nombre="Jorge"}
            };

            Console.WriteLine("=== Búsqueda de Estudiantes ===");
            Console.WriteLine("1. Buscar por ID (lineal)");
            Console.WriteLine("2. Buscar por Nombre (binaria)");
            Console.Write("Seleccione una opción: ");
            string opcion = Console.ReadLine()!;

            switch (opcion)
            {
                case "1":
                    // Búsqueda lineal por ID
                    Console.Write("Ingrese el ID del estudiante: ");
                    if (!int.TryParse(Console.ReadLine(), out int idBuscado))
                    {
                        Console.WriteLine("ID inválido.");
                        return;
                    }

                    Estudiante encontradoId = null;
                    foreach (var estudiante in estudiantes)
                    {
                        if (estudiante.Id == idBuscado)
                        {
                            encontradoId = estudiante;
                            break;
                        }
                    }

                    if (encontradoId != null)
                        Console.WriteLine($"Estudiante encontrado: {encontradoId.Nombre} (ID {encontradoId.Id})");
                    else
                        Console.WriteLine("Estudiante no encontrado.");
                    break;

                case "2":
                    // Búsqueda binaria por Nombre
                    // Primero ordenar la lista alfabéticamente por Nombre
                    estudiantes.Sort((a, b) => string.Compare(a.Nombre, b.Nombre, StringComparison.OrdinalIgnoreCase));

                    Console.Write("Ingrese el nombre del estudiante: ");
                    string nombreBuscado = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(nombreBuscado))
                    {
                        Console.WriteLine("Nombre inválido.");
                        return;
                    }

                    int izquierda = 0;
                    int derecha = estudiantes.Count - 1;
                    Estudiante encontradoNombre = null;

                    while (izquierda <= derecha)
                    {
                        int medio = (izquierda + derecha) / 2;
                        int comparacion = string.Compare(estudiantes[medio].Nombre, nombreBuscado, StringComparison.OrdinalIgnoreCase);

                        if (comparacion == 0)
                        {
                            encontradoNombre = estudiantes[medio];
                            break;
                        }
                        else if (comparacion < 0)
                            izquierda = medio + 1;
                        else
                            derecha = medio - 1;
                    }

                    if (encontradoNombre != null)
                        Console.WriteLine($"Estudiante encontrado: {encontradoNombre.Nombre} (ID {encontradoNombre.Id})");
                    else
                        Console.WriteLine("Estudiante no encontrado.");
                    break;

                default:
                    Console.WriteLine("Opción no válida.");
                    break;
            }

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}
namespace BusquedaTexto
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese un párrafo:");
            string parrafo = Console.ReadLine()!;

            Console.WriteLine("Ingrese la palabra a buscar:");
            string palabra = Console.ReadLine()!;

            int cantidad = ContarOcurrencias(parrafo, palabra);

            Console.WriteLine($"\nLa palabra \"{palabra}\" aparece {cantidad} vez/veces en el párrafo.");
        }

        // Búsqueda manual carácter por carácter
        static int ContarOcurrencias(string texto, string palabra)
        {
            if (string.IsNullOrEmpty(texto) || string.IsNullOrEmpty(palabra))
                return 0;

            // Convertir todo a minúsculas para evitar diferencias entre mayúsculas y minúsculas
            string t = texto.ToLower();
            string p = palabra.ToLower();

            int contador = 0;

            // Recorrer el texto manualmente
            for (int i = 0; i <= t.Length - p.Length; i++)
            {
                bool coincide = true;

                // Comparar cada carácter con la palabra buscada
                for (int j = 0; j < p.Length; j++)
                {
                    if (t[i + j] != p[j])
                    {
                        coincide = false;
                        break;
                    }
                }

                if (coincide)
                    contador++;
            }

            return contador;
        }
    }
}

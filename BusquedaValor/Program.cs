namespace BusquedaValor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> numeros = new List<int> { 12, 45, 7, 89, 34, 23, 90, 2, 56, 17 };

            EncontrarMaxMin(numeros, out int maximo, out int minimo, out int iteraciones);

            Console.WriteLine($"Lista: {string.Join(", ", numeros)}");
            Console.WriteLine($"Valor máximo: {maximo}");
            Console.WriteLine($"Valor mínimo: {minimo}");
            Console.WriteLine($"Cantidad de iteraciones: {iteraciones}");

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }

        static void EncontrarMaxMin(List<int> lista, out int maximo, out int minimo, out int iteraciones)
        {
            if (lista == null || lista.Count == 0)
            {
                maximo = minimo = 0;
                iteraciones = 0;
                Console.WriteLine("La lista está vacía.");
                return;
            }

            maximo = lista[0];
            minimo = lista[0];
            iteraciones = 0;

            foreach (int num in lista)
            {
                iteraciones++;
                if (num > maximo)
                    maximo = num;
                if (num < minimo)
                    minimo = num;
            }
        }
    }
}
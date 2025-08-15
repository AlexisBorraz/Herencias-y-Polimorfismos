using System;

class PuertaMagica
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Bienvenido a las Puertas Mágicas ===");

        // ====== Puerta 1 ======
        Console.WriteLine("\n--- Puerta 1 ---");
        Console.Write("Ingresa la palabra secreta, pista _br_c_d_br_: ");
        string palabra = Console.ReadLine();

        if (palabra == "abracadabra")
        {
            Console.WriteLine("La Puerta 1 se abre...");
        }
        else
        {
            Console.WriteLine("La Puerta 1 permanece cerrada.");
        }

        // ====== Puerta 2 ======
        Console.WriteLine("\n--- Puerta 2 ---");
        Console.Write("Ingresa tu edad: ");
        int edad = int.Parse(Console.ReadLine());

        if (edad >= 18 && edad <= 40)
        {
            Console.WriteLine("La Puerta 2 se abre...");
        }
        else
        {
            Console.WriteLine("La Puerta 2 no se abre.");
        }

        // ====== Puerta 3 ======
        Console.WriteLine("\n--- Puerta 3 ---");
        Console.Write("Ingresa un número mágico: ");
        int numero = int.Parse(Console.ReadLine());

        if (numero % 2 == 0 && numero % 5 == 0)
        {
            Console.WriteLine("La Puerta 3 se abre...");
        }
        else
        {
            Console.WriteLine("La Puerta 3 sigue cerrada.");
        }
    }
}

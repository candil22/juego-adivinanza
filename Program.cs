using System;

class JuegoAdivinaNumero
{
    static void Main()
    {
        Console.Title = "Juego: Adivina el Número";
        bool jugarDeNuevo = true;

        while (jugarDeNuevo)
        {
            int maxNumero = PedirNumeroMaximo();
            int intentosMaximos = PedirIntentosMaximos();

            int numeroSecreto = GenerarNumeroAleatorio(maxNumero);
            int intentosUsados = 0;
            bool adivinado = false;

            Console.WriteLine($"\nHe elegido un número entre 0 y {maxNumero}. ¡Intenta adivinarlo!");
            Console.WriteLine($"Tienes {intentosMaximos} intentos.\n");

            while (intentosUsados < intentosMaximos && !adivinado)
            {
                int intento = PedirIntento(maxNumero);
                intentosUsados++;

                if (intento == numeroSecreto)
                {
                    adivinado = true;
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"¡Felicidades! Has adivinado el número en {intentosUsados} intento(s).");
                    Console.ResetColor();
                }
                else if (intento < numeroSecreto)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("El número es mayor. Intenta de nuevo.");
                    Console.ResetColor();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("El número es menor. Intenta de nuevo.");
                    Console.ResetColor();
                }

                Console.WriteLine($"Intentos restantes: {intentosMaximos - intentosUsados}\n");
            }

            if (!adivinado)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Lo siento, has agotado tus intentos. El número era {numeroSecreto}.");
                Console.ResetColor();
            }

            jugarDeNuevo = PreguntarJugarDeNuevo();
            Console.Clear();
        }

        Console.WriteLine("Gracias por jugar. ¡Hasta luego!");
    }

    static int PedirNumeroMaximo()
    {
        int maxNumero;
        while (true)
        {
            Console.Write("Ingresa el número máximo (mayor que 0): ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out maxNumero) && maxNumero > 0)
            {
                return maxNumero;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Entrada inválida. Debes ingresar un número entero mayor que cero.");
                Console.ResetColor();
            }
        }
    }

    static int PedirIntentosMaximos()
    {
        int intentos;
        while (true)
        {
            Console.Write("¿Cuántos intentos quieres tener? (por ejemplo, 5): ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out intentos) && intentos > 0)
            {
                return intentos;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Entrada inválida. Debes ingresar un número entero mayor que cero.");
                Console.ResetColor();
            }
        }
    }

    static int GenerarNumeroAleatorio(int max)
    {
        Random rnd = new Random();
        return rnd.Next(0, max + 1);
    }

    static int PedirIntento(int maxNumero)
    {
        int intento;
        while (true)
        {
            Console.Write($"Ingresa tu intento (entre 0 y {maxNumero}): ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out intento) && intento >= 0 && intento <= maxNumero)
            {
                return intento;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Entrada inválida. Debes ingresar un número entre 0 y {maxNumero}.");
                Console.ResetColor();
            }
        }
    }




    static bool PreguntarJugarDeNuevo()
    {
        while (true)
        {
            Console.Write("¿Quieres jugar de nuevo? (S/N): ");
            string respuesta = Console.ReadLine().Trim().ToUpper();

            if (respuesta == "S" || respuesta == "SI")
            {
                return true;
            }
            else if (respuesta == "N" || respuesta == "NO")
            {
                return false;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Por favor, responde con 'S' o 'N'.");
                Console.ResetColor();
            }
        }
    }
}

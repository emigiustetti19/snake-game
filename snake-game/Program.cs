using System;
using System.Collections.Generic;
using System.Threading;

class Posicion
{
    public int X { get; set; }
    public int Y { get; set; }

    public Posicion(int x, int y)
    {
        X = x;
        Y = y;
    }
}

class Program
{
    void MenuPrincipal()
    {
        Console.SetCursorPosition(18, 8);
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("╔════════════════╗");
        Console.SetCursorPosition(18, 9);
        Console.WriteLine("║   SNAKE GAME   ║");
        Console.SetCursorPosition(18, 10);
        Console.WriteLine("║================║");
        Console.SetCursorPosition(18, 11);
        Console.WriteLine("║    1. Jugar    ║");
        Console.SetCursorPosition(18, 12);
        Console.WriteLine("║    2. Salir    ║");
        Console.SetCursorPosition(18, 13);
        Console.WriteLine("╚════════════════╝");

        while (true)
        {
            if (Console.KeyAvailable)
            {
                ConsoleKeyInfo tecla = Console.ReadKey(true);
                if (tecla.Key == ConsoleKey.D1)
                {
                    Console.Clear();
                    break; // Salimos del menú y comenzamos el juego
                }
                else if (tecla.Key == ConsoleKey.D2)
                {
                    Environment.Exit(0); // Cerramos la aplicación
                }
            }
        }
    }

    void StartGame()
    {
        // Dibujar bordes
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.SetCursorPosition(1, 1);
        Console.Write("╔");
        for (int i = 0; i < 48; i++) Console.Write("═");
        Console.Write("╗");

        Console.SetCursorPosition(1, 20);
        Console.Write("╚");
        for (int i = 0; i < 48; i++) Console.Write("═");
        Console.Write("╝");

        for (int i = 2; i < 20; i++)
        {
            Console.SetCursorPosition(1, i); Console.Write("║");
            Console.SetCursorPosition(50, i); Console.Write("║");
        }

        // Serpiente
        List<Posicion> cuerpo = new List<Posicion>();
        Posicion cabezaInicial = new Posicion(12, 10);
        cuerpo.Add(cabezaInicial);

        int dirX = 1;
        int dirY = 0;
        int puntos = 0;
        int manzanasComidas = 0;
        int velocidad = 120;
        int velocidadExtra = 0;
        int velocidadExtraLimite = 30;
        bool juegoTerminado = false;

        Random rnd = new Random();

        // Manzanas
        List<Posicion> manzanas = new List<Posicion>();

        for (int i = 0; i < 1; i++)
            manzanas.Add(GenerarManzanaSegura(cuerpo, manzanas, rnd));

        Console.ForegroundColor = ConsoleColor.Red;
        foreach (Posicion m in manzanas)
        {
            Console.SetCursorPosition(m.X * 2, m.Y);
            Console.Write("██");
        }

        // Cabeza de la serpiente
        Console.SetCursorPosition(cabezaInicial.X * 2, cabezaInicial.Y);
        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write("██");

        Console.SetCursorPosition(1, 0);
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write($"Puntos: {puntos}");

        // Bucle principal del juego
        while (!juegoTerminado)
        {
            if (Console.KeyAvailable)
            {
                ConsoleKeyInfo tecla = Console.ReadKey(true);
                if (tecla.Key == ConsoleKey.UpArrow && dirY != 1) { dirX = 0; dirY = -1; }
                else if (tecla.Key == ConsoleKey.DownArrow && dirY != -1) { dirX = 0; dirY = 1; }
                else if (tecla.Key == ConsoleKey.LeftArrow && dirX != 1) { dirX = -1; dirY = 0; }
                else if (tecla.Key == ConsoleKey.RightArrow && dirX != -1) { dirX = 1; dirY = 0; }
            }

            Posicion nuevaCabeza = new Posicion(cuerpo[0].X + dirX, cuerpo[0].Y + dirY);

            // Colisiones con los bordes
            if (nuevaCabeza.X < 1 || nuevaCabeza.X > 24 || nuevaCabeza.Y < 2 || nuevaCabeza.Y > 19)
            {
                juegoTerminado = true;
                break;
            }

            // Colisiones con el cuerpo
            bool chocoCuerpo = false;
            foreach (Posicion parte in cuerpo)
            {
                if (nuevaCabeza.X == parte.X && nuevaCabeza.Y == parte.Y)
                {
                    chocoCuerpo = true;
                    break;
                }
            }
            if (chocoCuerpo)
            {
                juegoTerminado = true;
                break;
            }

            cuerpo.Insert(0, nuevaCabeza);

            Console.SetCursorPosition(nuevaCabeza.X * 2, nuevaCabeza.Y);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("██");

            // Comer manzana
            int indiceManzanaComida = -1;

            // Verificar si la nueva cabeza está en la misma posición que alguna manzana
            for (int i = 0; i < manzanas.Count; i++)
            {
                if (nuevaCabeza.X == manzanas[i].X && nuevaCabeza.Y == manzanas[i].Y)
                {
                    indiceManzanaComida = i;
                    break;
                }
            }

            if (indiceManzanaComida != -1) // Si es distinto a -1, significa que comió
            {
                puntos += 10;
                manzanasComidas++;
                Console.SetCursorPosition(1, 0);
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write($"Puntos: {puntos}");

                // Borrar manzana comida
                manzanas.RemoveAt(indiceManzanaComida);

                // Crear nueva manzana
                Posicion nuevaManzana = GenerarManzanaSegura(cuerpo, manzanas, rnd);
                manzanas.Add(nuevaManzana);

                Console.SetCursorPosition(nuevaManzana.X * 2, nuevaManzana.Y);
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("██");
            }
            else
            {
                // Borrar la cola
                Posicion puntaCola = cuerpo[cuerpo.Count - 1];
                Console.SetCursorPosition(puntaCola.X * 2, puntaCola.Y);
                Console.Write("  ");
                cuerpo.RemoveAt(cuerpo.Count - 1);
            }

            if (velocidadExtra < velocidadExtraLimite)
                velocidadExtra = (manzanasComidas / 5) * 5;

            Thread.Sleep(velocidad - velocidadExtra);
        }
        GameOver(puntos);
    }

    void GameOver(int puntaje)
    {
        //Mensaje de final del juego
        Console.SetCursorPosition(13, 7);
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("╔═══════════════════════╗");
        Console.SetCursorPosition(13, 8);
        Console.WriteLine("║    ¡FIN DEL JUEGO!    ║");
        Console.SetCursorPosition(13, 9);
        Console.WriteLine("║=======================║");
        Console.SetCursorPosition(13, 10);
        Console.WriteLine($"║  Puntaje total: {puntaje.ToString().PadRight(4)}  ║");
        Console.SetCursorPosition(13, 11);
        Console.WriteLine("║=======================║");
        Console.SetCursorPosition(13, 12);
        Console.WriteLine("║  1. Volver a jugar    ║");
        Console.SetCursorPosition(13, 13);
        Console.WriteLine("║  2. Salir             ║");
        Console.SetCursorPosition(13, 14);
        Console.WriteLine("╚═══════════════════════╝");

        while (true)
        {
            if (Console.KeyAvailable)
            {
                ConsoleKeyInfo tecla = Console.ReadKey(true);
                if (tecla.Key == ConsoleKey.D1)
                {
                    Console.Clear();
                    break; // Salimos del menú y comenzamos el juego
                }
                else if (tecla.Key == ConsoleKey.D2)
                {
                    Environment.Exit(0); // Cerramos la aplicación
                }
            }
        }
    }
    
    static Posicion GenerarManzanaSegura(List<Posicion> cuerpo, List<Posicion> otrasManzanas, Random rnd)
    {
        Posicion nuevaManzana = new Posicion(0, 0);
        bool posicionValida = false;

        while (!posicionValida)
        {
            nuevaManzana.X = rnd.Next(1, 25);
            nuevaManzana.Y = rnd.Next(2, 20);
            posicionValida = true;

            // Verificar que no caiga adentro de la serpiente
            foreach (Posicion parte in cuerpo)
            {
                if (nuevaManzana.X == parte.X && nuevaManzana.Y == parte.Y)
                {
                    posicionValida = false;
                    break;
                }
            }

            // Verificar que no caiga justo arriba de otra manzana
            if (posicionValida)
            {
                foreach (Posicion m in otrasManzanas)
                {
                    if (nuevaManzana.X == m.X && nuevaManzana.Y == m.Y)
                    {
                        posicionValida = false;
                        break;
                    }
                }
            }
        }

        return nuevaManzana; // Devolvemos la manzana 100% segura
    }

    static void Main()
    {
        Program juego = new Program();
        Console.Title = "Snake Game";

        // Definir tamaño de la consola y ocultar el cursor
        Console.WindowHeight = 22;
        Console.WindowWidth = 52;
        Console.BufferHeight = 22;
        Console.BufferWidth = 52;
        Console.CursorVisible = false;
        Console.Clear();

        juego.MenuPrincipal();
        while (true)
            juego.StartGame();
    }
}
using System;
using System.Collections.Generic;
using System.Threading;

class EpicFancySnake
{
    static void Main()
    {
        Console.CursorVisible = false;
        Console.Title = "🐍 Epic Fancy Snake 9000 🐍";

        int width = 40;
        int height = 20;
        int x = width / 2, y = height / 2;
        int foodX, foodY;
        Random rnd = new Random();
        int score = 0;
        int speed = 120;

        List<(int, int)> snake = new List<(int, int)>() { (x, y) };
        int dx = 1, dy = 0;
        bool alive = true;

        SpawnFood();

        ConsoleColor[] gradient = new ConsoleColor[] {
            ConsoleColor.Green, ConsoleColor.Yellow, ConsoleColor.DarkGreen, ConsoleColor.Cyan
        };

        bool foodPulse = false;

        while (alive)
        {
            Draw();

            if (Console.KeyAvailable)
            {
                var key = Console.ReadKey(true).Key;
                if (key == ConsoleKey.UpArrow && dy != 1) { dx = 0; dy = -1; }
                else if (key == ConsoleKey.DownArrow && dy != -1) { dx = 0; dy = 1; }
                else if (key == ConsoleKey.LeftArrow && dx != 1) { dx = -1; dy = 0; }
                else if (key == ConsoleKey.RightArrow && dx != -1) { dx = 1; dy = 0; }
            }

            x += dx;
            y += dy;

            if (x < 0 || x >= width || y < 0 || y >= height)
                alive = false;

            foreach (var segment in snake)
                if (segment.Item1 == x && segment.Item2 == y)
                    alive = false;

            snake.Insert(0, (x, y));

            if (x == foodX && y == foodY)
            {
                score++;
                if (speed > 40) speed -= 3;
                SpawnFood();
                Console.Beep(800 + rnd.Next(200), 80); // zvuk
            }
            else
                snake.RemoveAt(snake.Count - 1);

            foodPulse = !foodPulse;
            Thread.Sleep(speed);
        }

        // EPIC EXPLOSION
        ExplodeSnake(snake);

        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("██████   █████  ███    ██ ███████ ");
        Console.WriteLine("██   ██ ██   ██ ████   ██ ██      ");
        Console.WriteLine("██████  ███████ ██ ██  ██ █████   ");
        Console.WriteLine("██      ██   ██ ██  ██ ██ ██      ");
        Console.WriteLine("██      ██   ██ ██   ████ ███████ ");
        Console.WriteLine($"\nGame Over! Skóre: {score}");
        Console.ResetColor();
        Console.WriteLine("\nStiskni ENTER...");
        Console.ReadLine();

        void SpawnFood()
        {
            do
            {
                foodX = rnd.Next(0, width);
                foodY = rnd.Next(0, height);
            } while (snake.Contains((foodX, foodY)));
        }

        void Draw()
        {
            Console.SetCursorPosition(0, 0);
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("+" + new string('-', width) + "+");

            for (int j = 0; j < height; j++)
            {
                Console.Write("|");
                for (int i = 0; i < width; i++)
                {
                    if (i == foodX && j == foodY)
                    {
                        Console.ForegroundColor = foodPulse ? ConsoleColor.Magenta : ConsoleColor.Yellow;
                        Console.Write("★");
                    }
                    else if (snake.Contains((i, j)))
                    {
                        int index = snake.IndexOf((i, j));
                        if (index == 0) Console.ForegroundColor = ConsoleColor.Red; // hlava
                        else if (index == snake.Count - 1) Console.ForegroundColor = ConsoleColor.DarkYellow; // ocas
                        else Console.ForegroundColor = gradient[index % gradient.Length];
                        Console.Write("■");
                    }
                    else
                        Console.Write(" ");
                }
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("|");
            }

            Console.WriteLine("+" + new string('-', width) + "+");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"Score: {score}  Speed: {120 - speed + 20}");
            Console.ResetColor();
        }

        void ExplodeSnake(List<(int, int)> snake)
        {
            ConsoleColor[] colors = {
                ConsoleColor.Red, ConsoleColor.Yellow, ConsoleColor.Magenta, ConsoleColor.Cyan, ConsoleColor.Green
            };

            for (int frame = 0; frame < 6; frame++)
            {
                Console.Clear();
                foreach (var segment in snake)
                {
                    Console.SetCursorPosition(segment.Item1, segment.Item2);
                    Console.ForegroundColor = colors[rnd.Next(colors.Length)];
                    Console.Write("*");
                }
                Thread.Sleep(150);
            }
        }
    }
}

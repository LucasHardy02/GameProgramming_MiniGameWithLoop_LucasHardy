using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameProgramming_MiniGameWithLoop_LucasHardy
{
    internal class Program
    {
        static bool gameOver = false;
        static int x = 0;
        static int y = 0;

        static int height = 20;
        static int width = 20;

        
        
        static void Main(string[] args)
        {
            

            while (gameOver == false)
            {
                PlayerDraw();
                PlayerUpdate();
            }
          

        }

        static void PlayerDraw()
        {
            

            Console.SetCursorPosition(x, y);
            Console.WriteLine("O");
            
            



        }

        static void PlayerUpdate()
        {
            ConsoleKeyInfo PlayerInput = Console.ReadKey(true);
            if (PlayerInput.Key == ConsoleKey.D)
            {
                x = x + 1;
            }
            else if (PlayerInput.Key == ConsoleKey.A)
            {
                x = x - 1;
            }
            else if (PlayerInput.Key == ConsoleKey.S)
            {
                y = y + 1;
            }
            else if (PlayerInput.Key == ConsoleKey.W)
            {
                y = y - 1;
            }
            else if (PlayerInput.Key == ConsoleKey.Escape)
            {
                gameOver = true;
            }

            if (x > width)
            {
                x = width;
                
            }
            else if (y > height)
            {

                y = height;

            }

            if (x < 0)
            {
                x = 0;
            }
            else if (y < 0)
            {
                y = 0;
            }

           
        }
    }
}

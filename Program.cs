using System;
using System.ComponentModel.Design;

class Program
{
    static void Main()
    {
        Console.WriteLine(" Введіть годину");
        string input = Console.ReadLine();
        int hour = int.Parse(input);

        if (hour >= 0 && hour <= 6)
        {
            Console.WriteLine("Ніч");
        }
        else if (hour >= 7 && hour <= 12)
        {
            Console.WriteLine("Ранок");
        }
        else if (hour >= 13 && hour <= 18)
        {
            Console.WriteLine("День");
        }
        else if (hour >= 19 && hour <= 23)
        {
            Console.WriteLine("Вечір");
          }   
        else
        {
            Console.WriteLine("Помилка");
            }
         }
    }
using System;

namespace BeginnerTasks
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введи номер задания (1-9):");
            int task = int.Parse(Console.ReadLine());

            if (task == 1)
            {
                Console.WriteLine("Введи число от 1 до 100:");
                int n = int.Parse(Console.ReadLine());

                if (n < 1 || n > 100)
                {
                    Console.WriteLine("Ошибка: число не в диапазоне от 1 до 100");
                }
                else if (n % 3 == 0 && n % 5 == 0)
                {
                    Console.WriteLine("Fizz Buzz");
                }
                else if (n % 3 == 0)
                {
                    Console.WriteLine("Fizz");
                }
                else if (n % 5 == 0)
                {
                    Console.WriteLine("Buzz");
                }
                else
                {
                    Console.WriteLine(n);
                }
            }
            else if (task == 2)
            {
                Console.WriteLine("Введи число:");
                double value = double.Parse(Console.ReadLine());
                Console.WriteLine("Введи процент:");
                double percent = double.Parse(Console.ReadLine());

                double res = value * percent / 100;
                Console.WriteLine("Результат: " + res);
            }
            else if (task == 3)
            {
                Console.WriteLine("Введи 4 цифры по очереди:");
                int a = int.Parse(Console.ReadLine());
                int b = int.Parse(Console.ReadLine());
                int c = int.Parse(Console.ReadLine());
                int d = int.Parse(Console.ReadLine());

                int num = a * 1000 + b * 100 + c * 10 + d;
                Console.WriteLine("Число: " + num);
            }
            else if (task == 4)
            {
                Console.WriteLine("Введи шестизначное число:");
                string s = Console.ReadLine();

                if (s.Length != 6)
                {
                    Console.WriteLine("Ошибка: нужно шестизначное число");
                }
                else
                {
                    Console.WriteLine("Первый разряд (1-6):");
                    int p1 = int.Parse(Console.ReadLine()) - 1;
                    Console.WriteLine("Второй разряд (1-6):");
                    int p2 = int.Parse(Console.ReadLine()) - 1;

                    char[] arr = s.ToCharArray();
                    char temp = arr[p1];
                    arr[p1] = arr[p2];
                    arr[p2] = temp;

                    string res = new string(arr);
                    Console.WriteLine("Результат: " + res);
                }
            }
            else if (task == 5)
            {
                Console.WriteLine("Введи дату (например 22.12.2021):");
                DateTime date = DateTime.Parse(Console.ReadLine());

                string season = "";
                if (date.Month == 12 || date.Month == 1 || date.Month == 2)
                    season = "Winter";
                else if (date.Month >= 3 && date.Month <= 5)
                    season = "Spring";
                else if (date.Month >= 6 && date.Month <= 8)
                    season = "Summer";
                else
                    season = "Autumn";

                Console.WriteLine(season + " " + date.DayOfWeek);
            }
            else if (task == 6)
            {
                Console.WriteLine("Введи температуру:");
                double t = double.Parse(Console.ReadLine());
                Console.WriteLine("1 - из Фаренгейта в Цельсий, 2 - из Цельсия в Фаренгейт:");
                int mode = int.Parse(Console.ReadLine());

                if (mode == 1)
                {
                    double c = (t - 32) * 5 / 9;
                    Console.WriteLine("Цельсий: " + c);
                }
                else if (mode == 2)
                {
                    double f = t * 9 / 5 + 32;
                    Console.WriteLine("Фаренгейт: " + f);
                }
                else
                {
                    Console.WriteLine("Неверный выбор");
                }
            }
            else if (task == 7)
            {
                Console.WriteLine("Первое число:");
                int start = int.Parse(Console.ReadLine());
                Console.WriteLine("Второе число:");
                int end = int.Parse(Console.ReadLine());

                if (start > end)
                {
                    int temp = start;
                    start = end;
                    end = temp;
                }

                for (int i = start; i <= end; i++)
                {
                    if (i % 2 == 0)
                    {
                        Console.Write(i + " ");
                    }
                }
                Console.WriteLine();
            }
            else if (task == 8)
            {
                Console.WriteLine("Введи число:");
                string s = Console.ReadLine();
                int n = int.Parse(s);
                int len = s.Length;
                int sum = 0;

                for (int i = 0; i < len; i++)
                {
                    int digit = int.Parse(s[i].ToString());
                    sum += (int)Math.Pow(digit, len);
                }

                if (sum == n)
                    Console.WriteLine("Число Армстронга");
                else
                    Console.WriteLine("Не число Армстронга");
            }
            else if (task == 9)
            {
                Console.WriteLine("Введи число:");
                int n = int.Parse(Console.ReadLine());
                int sum = 0;

                for (int i = 1; i < n; i++)
                {
                    if (n % i == 0)
                    {
                        sum += i;
                    }
                }

                if (sum == n)
                    Console.WriteLine("Совершенное число");
                else
                    Console.WriteLine("Не совершенное число");
            }
            else
            {
                Console.WriteLine("Нет такого задания");
            }

            Console.ReadLine();
        }
    }
}
using System;

namespace PracticalWork
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Калькулятор чаевых и разделения счёта ===");
            Console.Write("Введите сумму счета: ");
            decimal bill = Convert.ToDecimal(Console.ReadLine());
            Console.Write("введите количество человек: ");
            int people = Convert.ToInt32(Console.ReadLine());
            Console.Write("введите процент чаевых (0-50): ");
            double tipPercent = Convert.ToDouble(Console.ReadLine());
            if (bill <= 0)
            {
                Console.WriteLine("Ошибка, сумма счета дожна быть больше 0");
                return;
            }
            if (people <= 0)
            {
                Console.WriteLine("Ошибка, количество человек должно быть > 0 ");
                return;
            }
            if (tipPercent < 0 || tipPercent > 50)
            {
                Console.WriteLine("Ошибка, процент чаевых должен быть от 0 до 50");
                return;
            }
            decimal tip = bill * (decimal)tipPercent / 100m;
            decimal total = bill + tip;
            decimal perPerson = total / people;
            string tipLabel = $"Чаевые ({tipPercent}%):";
            string personLabel = $"С каждого ({people}):";
            Console.WriteLine();
            Console.WriteLine($"{"Счёт:",-20}{bill,10:F2} ₽");
            Console.WriteLine($"{tipLabel,-20}{tip,10:F2} ₽");
            Console.WriteLine($"{"Итого:",-20}{total,10:F2} ₽");
            Console.WriteLine($"{personLabel,-20}{perPerson,10:F2} ₽");

            Console.WriteLine("\nНажмите любую клавишу...");
            Console.ReadKey();
        }
    }
}
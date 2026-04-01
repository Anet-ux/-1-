using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarTask
{
  


namespace CarApplication
    {
    
    // 1. Описание класса Car
    class Car
        {
            // Открытые поля для хранения данных
            public string Make;       // Марка
            public string Plate;      // Гос. номер
            public int Mileage;       // Пробег

            // Метод Show() – показать на экране данные об автомобиле
            public void Show()
            {
                Console.WriteLine("Информация об автомобиле:");
                Console.WriteLine($"Марка: {Make}");
                Console.WriteLine($"Гос. номер: {Plate}");
                Console.WriteLine($"Пробег: {Mileage} км");
                Console.WriteLine("-------------------------");
            }

            // Метод расчета среднего пробега для заданного возраста
            // Возвращает тип double, так как средний пробег может быть дробным
            public double CalculateAverageMileage(int age)
            {
                if (age <= 0)
                {
                    Console.WriteLine("Ошибка: Возраст автомобиля должен быть больше 0.");
                    return 0;
                }

                return (double)Mileage / age;
            }
        }

        class Program
        {
            static void Main(string[] args)
            {
                // 2. Создать объект класса Car
                Car myCar = new Car();

                // 3. Задать свойствам объекта следующие значения
                myCar.Make = "Жигули";
                myCar.Plate = "Т144ТО";
                myCar.Mileage = 10350;

                // 4. Вывести на экран значения свойств объекта (через метод Show)
                myCar.Show();

                // 5. Метод расчета средне годового пробега (возраст 2 года) и вывод на печать
                int carAge = 2;
                double averageMileage = myCar.CalculateAverageMileage(carAge);

                Console.WriteLine($"Возраст автомобиля: {carAge} года");
                Console.WriteLine($"Среднегодовой пробег: {averageMileage} км/год");

                // Чтобы консоль не закрывалась сразу
                Console.WriteLine("\nНажмите любую клавишу для выхода...");
                Console.ReadKey();
            }
        }
    }
}
    

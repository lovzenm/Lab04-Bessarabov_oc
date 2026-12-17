// {
//     Console.WriteLine("=== Шаг 1 ===");
//     int age = 20;
//     if (age >= 21)
//     {
//         Console.WriteLine("Доступ разрешён");
//     }
//     Console.WriteLine("Программа продолжает работу");
// }
// {
//     Console.WriteLine();
//     Console.WriteLine("=== Шаг 2 ===");
//     int age = 15;
//     if (age >= 18)
//     {
//         Console.WriteLine("Доступ разрешён");
//     }
//     else
//     {
//         Console.WriteLine("Доступ запрещён");
//         Console.WriteLine($"До совершеннолетия осталось ждать: {18 - age} г.");
//     }
// }

// {
//     Console.WriteLine();
//     Console.WriteLine("=== Шаг 3 ===");
//     int age = 14;
//     if (age < 13)
//     {
//         Console.WriteLine("Ребёнок");
//     }
//     else if (age < 18)
//     {
//         Console.WriteLine("Подросток");
//     }
//     else if (age < 60)
//     {
//         Console.WriteLine("Взрослый");
//     }
//     else
//     {
//         Console.WriteLine("Пенсионер");
//     }
// }
// {
//     Console.WriteLine();
//     Console.WriteLine("=== Шаг 4 ===");
//     int age = 16;
//     double height = 1.4;
//     bool withAdult = true;
//     if (age >= 14 && (height >= 1.5 || withAdult))
//     {
//         Console.WriteLine("Можно кататься");
//     }
//     else
//     {
//         Console.WriteLine("Пока нельзя");
//     }
// }

// {
//     Console.WriteLine();
//     Console.WriteLine("=== Шаг 5 ===");
//     int day = 1;
//     string dayName;
//     switch (day)
//     {
//         case 1:
//             dayName = "Понедельник";
//             break;
//         case 2:
//             dayName = "Вторник";
//             break;
//         default:
//             dayName = "Другой день";
//             break;
//     }
//     Console.WriteLine($"День {day}: {dayName}");

//     int number = 7;
//     string result = (number % 2 == 0) ? "чётное" : "нечётное";
//     Console.WriteLine($"Число {number}: {result}");
// }


// {
//     Console.WriteLine();
//     Console.WriteLine("=== Задача А: Чётное или нечётное ===");
//     Console.Write("Введите целое число: ");
//     int num = int.Parse(Console.ReadLine()!);
//     if (num % 2 == 0)
//         Console.WriteLine("Чётное");
//     else
//         Console.WriteLine("Нечётное");
// }


// {
//     Console.WriteLine();
//     Console.WriteLine("=== Задача Б: Оценка словами ===");
//     Console.Write("Введите оценку (2-5): ");
//     int grade = int.Parse(Console.ReadLine()!);
//     switch (grade)
//     {
//         case 5:
//             Console.WriteLine("Отлично");
//             break;
//         case 4:
//             Console.WriteLine("Хорошо");
//             break;
//         case 3:
//             Console.WriteLine("Удовлетворительно");
//             break;
//         case 2:
//             Console.WriteLine("Неудовлетворительно");
//             break;
//         default:
//             Console.WriteLine("Неверная оценка");
//             break;
//     }
// }

// {
//     Console.WriteLine();
//     Console.WriteLine("=== Задача В: Наибольшее из трёх ===");
//     Console.Write("Введите первое число: ");
//     double a = double.Parse(Console.ReadLine()!);
//     Console.Write("Введите второе число: ");
//     double b = double.Parse(Console.ReadLine()!);
//     Console.Write("Введите третье число: ");
//     double c = double.Parse(Console.ReadLine()!);
//     double max = a;
//     if (b > max) max = b;
//     if (c > max) max = c;
//     Console.WriteLine($"Наибольшее число: {max}");
// }


// {
//     Console.WriteLine();
//     Console.WriteLine("=== Задача Г: Високосный год ===");
//     Console.Write("Введите год: ");
//     int year = int.Parse(Console.ReadLine()!);
//     if ((year % 4 == 0 && year % 100 != 0) || (year % 400 == 0))
//         Console.WriteLine($"{year} — високосный год");
//     else
//         Console.WriteLine($"{year} — не високосный год");
// }

// Console.Write("Бессарабов: ");
// string surname = Console.ReadLine()!.Trim();
// if (string.IsNullOrEmpty(surname))
// {
//     Console.WriteLine("Фамилия не введена. Завершение работы.");
//     return;
// }
// Random rnd = new(surname.GetHashCode() + DateTime.Now.DayOfYear);
// var assigned = Enumerable.Range(1, 10)
//     .OrderBy(_ => rnd.Next())
//     .Take(2)
//     .OrderBy(x => x)
//     .ToList();
// Console.WriteLine($"Задачи: №{assigned[0]} и №{assigned[1]}");


// 4
// Console.Write("Введите целое число: ");
// int number = int.Parse(Console.ReadLine());

// if (number % 2 == 0)
// {
//     if (number > 0)
//     {
//         Console.WriteLine("Чётное положительное");
//     }
//     else
//     {
//         Console.WriteLine("Чётное не положительное");
//     }
// }
// else
// {
//     if (number > 0)
//     {
//         Console.WriteLine("Нечётное положительное");
//     }
//     else
//     {
//         Console.WriteLine("Нечётное не положительное");
//     }
// }

// 7
// Console.Write("Введите первую сторону: ");
// double side1 = double.Parse(Console.ReadLine());

// Console.Write("Введите вторую сторону: ");
// double side2 = double.Parse(Console.ReadLine());

// Console.Write("Введите третью сторону: ");
// double side3 = double.Parse(Console.ReadLine());

// if (side1 + side2 > side3 && side1 + side3 > side2 && side2 + side3 > side1)
// {
//     if (side1 == side2 && side2 == side3)
//     {
//         Console.WriteLine("Треугольник равносторонний");
//     }
//     else if (side1 == side2 || side1 == side3 || side2 == side3)
//     {
//         Console.WriteLine("Треугольник равнобедренный");
//     }
//     else
//     {
//         Console.WriteLine("Треугольник разносторонний");
//     }
// }
// else
// {
//     Console.WriteLine("Треугольник не существует");
// }
//Основная часть — «Надёжный ввод результатов»
using System;
using System.Collections.Generic;

// int count = ReadCount();
// List<int> scores = new List<int>();
// int errors = 0;

// while (scores.Count < count)
// {
//     try
//     {
//         Console.Write($"Результат {scores.Count + 1}: ");
//         int score = int.Parse(Console.ReadLine() ?? "");
//         AddScore(scores, score);
//         Console.WriteLine("Результат сохранён");
//     }
//     catch (FormatException)
//     {
//         errors++;
//         Console.WriteLine("Ошибка: введите целое число");
//     }
//     catch (OverflowException)
//     {
//         errors++;
//         Console.WriteLine("Ошибка: число вне диапазона int");
//     }
//     catch (ArgumentOutOfRangeException)
//     {
//         errors++;
//         Console.WriteLine("Ошибка: результат должен быть от 0 до 100");
//     }
//     finally
//     {
//         Console.WriteLine("Попытка ввода завершена");
//     }
// }

// Console.WriteLine();
// Console.WriteLine(">>> Итоги ввода <<<");
// Console.WriteLine();
// Console.WriteLine($"Сохранено результатов: {scores.Count}");
// Console.WriteLine($"Ошибок ввода результатов: {errors}");
// Console.WriteLine("Результаты:");

// if (scores.Count == 0)
// {
//     Console.WriteLine("Список пуст");
//     Console.WriteLine("Сумма: 0");
//     Console.WriteLine("Среднее не вычисляется: список пуст");
// }
// else
// {
//     for (int i = 0; i < scores.Count; i++)
//     {
//         Console.WriteLine($"{i}: {scores[i]}");
//     }

//     int sum = SumScores(scores);
//     double average = (double)sum / scores.Count;
//     Console.WriteLine($"Сумма: {sum}");
//     Console.WriteLine($"Среднее: {average}");
// }

// int ReadCount()
// {
//     while (true)
//     {
//         Console.Write("Сколько результатов сохранить (0–10): ");
//         string input = Console.ReadLine() ?? "";

//         if (int.TryParse(input, out int count) && count >= 0 && count <= 10)
//         {
//             return count;
//         }

//         Console.WriteLine("Введите целое число от 0 до 10");
//     }
// }

// void AddScore(List<int> scores, int score)
// {
//     if (score < 0 || score > 100)
//     {
//         throw new ArgumentOutOfRangeException(
//             nameof(score), "Результат должен быть от 0 до 100");
//     }

//     scores.Add(score);
// }

// int SumScores(List<int> scores)
// {
//     int sum = 0;
//     for (int i = 0; i < scores.Count; i++)
//     {
//         sum += scores[i];
//     }
//     return sum;
// }

//Найдите ошибку: преобразование вне try
// try
// {
//     Console.Write("Введите целое число: ");
//     int number = int.Parse(Console.ReadLine() ?? "");
//     Console.WriteLine(number);
// }
// catch (FormatException)
// {
//     Console.WriteLine("Ошибка: введите целое число");
// }

//Найдите ошибку: изменение до проверки
// List<int> testScores = new List<int>();

// try
// {
//     AddScore(testScores, 0);
//     AddScore(testScores, 100);
//     AddScore(testScores, -1);
//     AddScore(testScores, 101);
// }
// catch (ArgumentOutOfRangeException)
// {
//     Console.WriteLine("Ошибка: результат должен быть от 0 до 100");
// }

// Console.WriteLine($"Сохранено результатов: {testScores.Count}");

// void AddScore(List<int> scores, int score)
// {
//     if (score < 0 || score > 100)
//     {
//         throw new ArgumentOutOfRangeException(nameof(score));
//     }

//     scores.Add(score);
// }

//Найдите ошибку: результат TryParse() проигнорирован
// string input = "0";

// if (int.TryParse(input, out int number))
// {
//     Console.WriteLine($"Принято число: {number}");
// }
// else
// {
//     Console.WriteLine("Не удалось прочитать целое число");
// }

//самостоятельное задание(вар 1)
// try
// {
//     int test = ReadIntInRange("Введите число: ", 10, 0);
// }
// catch (ArgumentException ex)
// {
//     Console.WriteLine($"Перехвачена ошибка границ: {ex.Message}");
// }

// int ReadIntInRange(string prompt, int min, int max)
// {
//     if (min > max)
//     {
//         throw new ArgumentException("Минимальная граница не может быть больше максимальной");
//     }

//     while (true)
//     {
//         Console.Write(prompt);
//         string input = Console.ReadLine() ?? "";

//         if (int.TryParse(input, out int number) && number >= min && number <= max)
//         {
//             return number;
//         }

//         Console.WriteLine($"Введите целое число от {min} до {max}");
//     }
// }

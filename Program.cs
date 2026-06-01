using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Lab1_6
{
    class Program
    {
        static Random random =
            new Random();

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine(
                "=== ЛР 1.6 ===");
            Console.WriteLine(
                "Дослідження часу сортування\n");

            int[] sizes =
            {
                100,      // N
                10000,    // N²
                1000000   // N³
            };

            foreach (int size in sizes)
            {
                List<Student> students =
                    GenerateStudents(size);

                Stopwatch stopwatch =
                    new Stopwatch();

                stopwatch.Start();

                CountingSort(students);

                stopwatch.Stop();

                Console.WriteLine(
                    $"Кількість елементів: {size}");

                Console.WriteLine(
                    $"Час виконання: " +
                    $"{stopwatch.ElapsedMilliseconds} мс");

                Console.WriteLine(
                    new string('-', 40));
            }

            Console.WriteLine(
                "\nНатисніть будь-яку клавішу...");
            Console.ReadKey();
        }

        static List<Student>
            GenerateStudents(int count)
        {
            List<Student> students =
                new List<Student>();

            for (int i = 0;
                 i < count;
                 i++)
            {
                students.Add(
                    new Student(
                        $"Student{i}",
                        random.Next(0, 20)
                    ));
            }

            return students;
        }

        // Сортування розподіленого підрахунку
        static void CountingSort(
            List<Student> students)
        {
            if (students.Count == 0)
                return;

            int maxDebts =
                students[0].DebtsCount;

            foreach (var student
                     in students)
            {
                if (student.DebtsCount >
                    maxDebts)
                {
                    maxDebts =
                        student.DebtsCount;
                }
            }

            List<Student>[] buckets =
                new List<Student>
                [maxDebts + 1];

            for (int i = 0;
                 i <= maxDebts;
                 i++)
            {
                buckets[i] =
                    new List<Student>();
            }

            foreach (var student
                     in students)
            {
                buckets[
                    student.DebtsCount]
                    .Add(student);
            }

            students.Clear();

            // спадання
            for (int i = maxDebts;
                 i >= 0;
                 i--)
            {
                foreach (var student
                         in buckets[i])
                {
                    students.Add(
                        student);
                }
            }
        }
    }
}
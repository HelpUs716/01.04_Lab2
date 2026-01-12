using System;
using System.Collections.Generic;
using System.Threading;

namespace EventBasedAnalysisApp
{
    class DataGenerator
    {
        public event Action<List<int>> GenerationCompleted;
        public void GenerateData()
        {
            Console.WriteLine("Генерация данных началась...");
            var random = new Random();
            var numbers = new List<int>();

            for (int i = 0; i < 1000; i++)
            {
                numbers.Add(random.Next(0, 5001));
            }
            Console.WriteLine("Генерация данных завершена.");
            GenerationCompleted?.Invoke(numbers);
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            var generator = new DataGenerator();

            List<int> sharedData = null;

            int completedWorkers = 0;
            object lockObj = new object(); 
            Thread maxThread = new Thread(() =>
            {
                int max = int.MinValue;
                foreach (int n in sharedData)
                {
                    if (n > max) max = n;
                }
                Console.WriteLine($"Максимум: {max}");
                lock (lockObj) completedWorkers++;
            });
            Thread minThread = new Thread(() =>
            {
                int min = int.MaxValue;
                foreach (int n in sharedData)
                {
                    if (n < min) min = n;
                }
                Console.WriteLine($"Минимум: {min}");
                lock (lockObj) completedWorkers++;
            });
            Thread avgThread = new Thread(() =>
            {
                long sum = 0;
                foreach (int n in sharedData)
                {
                    sum += n;
                }
                double avg = (double)sum / sharedData.Count;
                Console.WriteLine($"Среднее арифметическое: {avg:F2}");
                lock (lockObj) completedWorkers++;
            });
            generator.GenerationCompleted += (data) =>
            {
                sharedData = data; 
                maxThread.Start();
                minThread.Start();
                avgThread.Start();
            };
            Thread generateThread = new Thread(generator.GenerateData);
            generateThread.Start();

            while (completedWorkers < 3)
            {
                Thread.Sleep(10);
            }
            Console.WriteLine("\nАнализ завершён. Нажмите любую клавишу...");
            Console.ReadKey();
        }
    }
}
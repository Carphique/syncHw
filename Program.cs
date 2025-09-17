namespace ConsoleApp7
{
    public class Program
    {
        // створюємо масив на 1000 чисел рандомних
        static int[] numbers = new int[1000];
        // ManualResetEvent - подія, false - подія в стані очікування, пока генератор не дасть сигнал інші потоки чекають
        static ManualResetEvent generationDone = new ManualResetEvent(false);

        static void Main(string[] args)
        {
            // поток generator виповняє метод GenerateNumbers
            Thread generator = new Thread(GenerateNumbers);

            // максімум
            Thread maxThread = new Thread(FindMax);
            // мінімум
            Thread minThread = new Thread(FindMin);
            // середнє
            Thread avgThread = new Thread(FindAverage);

            generator.Start();

            maxThread.Start();
            minThread.Start();
            avgThread.Start();

            // заставляє основний мейн чекати поки указаний потік зробиться, тоді програма не закінчиться раніше ніж потоки закінчать роботу
            generator.Join();
            maxThread.Join();
            minThread.Join();
            avgThread.Join();

            Console.WriteLine("Всі потоки завершили работу");
        }
        // сама наша генерація чисел, не знаю що ще сказати
        static void GenerateNumbers()
        {
            Random rnd = new Random();
            for (int i = 0; i < numbers.Length; i++) 
            {
                // число від 0 до 5000
                numbers[i] = rnd.Next(0, 5001);
            }
            Console.WriteLine("Генерація чисел завершена");
            // сигнал, що дані готові, три потока почнуть работу
            generationDone.Set();
        }
        static void FindMax()
        {
            // блокирує потік, поки генерація не овер
            generationDone.WaitOne();
            // найді максімум
            int max = numbers.Max();
            Console.WriteLine($"Максимум: {max}");
        }
        static void FindMin()
        {
            // блокирує потік, поки генерація не овер
            generationDone.WaitOne();
            // найді мінімум
            int min = numbers.Min();
            Console.WriteLine($"Мінімум: {min}");
        }
        static void FindAverage()
        {
            // блокирує потік, поки генерація не овер
            generationDone.WaitOne();
            // найді середнє
            double avg = numbers.Average();
            Console.WriteLine($"Мінімум: {avg}");
        }
    }
}

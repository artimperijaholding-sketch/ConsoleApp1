namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }

//    Завдання 1
//Створіть інтерфейс IOutput.У ньому має бути два методи:
//void Show() — відображає інформацію;
//    void Show(string info) — відображає інформацію та інформаційне повідомлення, яке було вказано в параметрі info.
//    Створіть клас Array (масив цілого типу) з необхідними методами.Цей клас має імплементувати інтерфейс IOutput.
//    Метод Show() — відображає на екран елементи масиву.
//    Метод Show(string info) — відображає на екран елементи масиву та інформаційне повідомлення, зазначене в параметрі info.
//    Напишіть код для тестування отриманої функціональності.


     interface IOutpuyt
    {
        void Show();
        void Show(string info);
    }
     class Array: IOutpuyt
    {
        int[] array;
        int count = 0;
        public Array(int count) 
        {
            this.count = count;
            array = new int[count];
            Random rand = new Random();
            for(int i=0;i<count;i++)
            {
                array[i] = rand.Next(1, 50);
            }
        
        }

        public void Show()
        {
            foreach (var item in array)
            {
                Console.Write($"{item}  ");
            }
            Console.WriteLine();

        }

        public void Show(string info)
        {
            Console.WriteLine($"{info}");

            foreach (var item in array)
            {
                Console.Write($"{item}  ");
            }
            Console.WriteLine();
        }
    }
}

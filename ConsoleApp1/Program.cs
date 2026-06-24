namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Array array= new Array(5);
            array.Show("Hello!");
            Console.WriteLine("----------------------------------------");
            array.Show();
            Console.WriteLine(($"max={array.Max()}"));
            Console.WriteLine(($"max={array.Min()}"));
            Console.WriteLine(($"max={array.Avg()}"));
            Console.WriteLine(($"max={array.Search(1)}"));
            array.SortAsc();
            array.Show();
            array.SortDesc();
            array.Show();
            array.SortByParam(5<4);
            array.Show();
            Console.WriteLine("----------------------------------------");
            IShape Circle=new Circle(5);
            IShape Rectangle=new Rectangle(5,4);
            IShape Triangle=new Triangle(5,4,3);
            Console.WriteLine(Circle.CalculateArea());
            Console.WriteLine(Circle.CalculatePerimeter());
            Console.WriteLine(Rectangle.CalculateArea());
            Console.WriteLine(Rectangle.CalculatePerimeter());
            Console.WriteLine(Triangle.CalculateArea());
            Console.WriteLine(Triangle.CalculatePerimeter());
            Console.WriteLine("----------------------------------------");
            Car car=new Car();
            Motorcycle motorcycle=new Motorcycle();
            car.StartEngine();
            motorcycle.StartEngine();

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


   
//===================================================================
    interface IShape
    {
        double CalculateArea();
        double CalculatePerimeter();
    }
   


    class Circle : IShape
    {
        public double Radius { get; set; }
        public Circle(double radius)=> Radius = radius;
        public double CalculateArea()
        {
            return Math.PI * Math.Pow(Radius, 2);
        }
        public double CalculatePerimeter()
        {
            return 2 * Math.PI * Radius;
        }
    }

    class Rectangle : IShape
    {
        public double Width { get; set; }
        public double Height { get; set; }
        public Rectangle(double width, double height) => (Width, Height) = (width, height);
        public double CalculateArea()
        {
            return Width * Height;
        }
        public double CalculatePerimeter()
        {
            return 2 * (Width + Height);
        }
    }

    class Triangle : IShape
    {
        public double SideA { get; set; }
        public double SideB { get; set; }
        public double SideC { get; set; }
        public Triangle(double sideA, double sideB, double sideC) => (SideA, SideB, SideC) = (sideA, sideB, sideC);
        public double CalculateArea()
        {
            double p = (SideA + SideB + SideC) / 2;
            return Math.Sqrt(p * (p - SideA) * (p - SideB) * (p - SideC));
        }
        public double CalculatePerimeter()
        {
            return SideA + SideB + SideC;
        }
    }



    //=======================================================================
    interface IDrivable
    {
        void StartEngine();
        void StopEngine();
        void Drive();
    }


    class Car : IDrivable
    {
        public void StartEngine() => Console.WriteLine("Start engine");
        public void StopEngine() => Console.WriteLine("Stop engine");
        public void Drive() => Console.WriteLine("Drive car for 4 kolesa");
    }

    class Motorcycle : IDrivable
    {
        public void StartEngine() => Console.WriteLine("Start engine");
        public void StopEngine() => Console.WriteLine("Stop engine");
        public void Drive() => Console.WriteLine("Drive motorcycle for 2 kolesa");
    }



    //===========================================================================================
    interface IOutpuyt
    {
        void Show();
        void Show(string info);
    }

    interface IMath
    {
        int Max();
        int Min();
        float Avg();
        bool Search(int valueToSearch);
    }

    interface ISort
    {
        void SortAsc();
        void SortDesc();
        void SortByParam(bool isAsc);
    }




    class Array : IOutpuyt, IMath, ISort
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
        public float Avg()
        {
            float avg = 0;
            for (int i=0;i<count; i++)
            {
                avg += array[i];
            }
            avg = avg / count;
            return avg;
        }

        public int Max()
        {
            return array.Max();
        }

        public int Min()
        {
            return array.Min();
        }

        public bool Search(int valueToSearch)
        {
            if (!(array.IndexOf(valueToSearch) == -1))
            {
                return true;
            }
            return false;
        }
        public void SortDesc()
        {
            for (int i=0;i<count; i++)
            {
                for (int j=0;j<count-1-i;j++)
                {
                    if (array[j] > array[j + 1])
                    {
                        int item = array[j];
                        array[j] = array[j + 1]; 
                        array[j+1] = item;
                    }
                }
                   
                        

            }
        }
        public void SortAsc()
        {
            for (int i=0;i<count; i++)
            {
                for (int j=0;j<count-1-i;j++)
                {
                    if (array[j] < array[j + 1])
                    {
                        int item = array[j];
                        array[j] = array[j + 1]; 
                        array[j+1] = item;
                    }
                }
                   
                        

            }
        }
        public void SortByParam(bool isAsc)
        {
            for (int i = 0; i < count; i++)
            {
                for (int j = 0; j < count - 1 - i; j++)
                {
                    if (isAsc? (array[j] > array[j + 1]): (array[j] < array[j + 1]))
                    {
                        int item = array[j];
                        array[j] = array[j + 1];
                        array[j + 1] = item;
                    }
                }



            }
        }
    }
}

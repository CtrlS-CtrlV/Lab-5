using System.Text;

Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("=== Завдання 1: Транспортна мережа ");
Vehicle myBus = new Bus();
myBus.Board(25); // Посадка пасажирів
myBus.Move();    // Поліморфний виклик методу
myBus.Alight(10); // Висадка

Console.WriteLine("\n=== Завдання 2: Перевантаження методів ");
MathOperations math = new MathOperations();

double sumNumbers = math.Add(10.5, 20.3);
Console.WriteLine($"Сума чисел: {sumNumbers}");

double[] arr1 = { 1.2, 2.3, 3.4 };
double[] arr2 = { 4.5, 5.6, 6.7 };
double[] sumArrays = math.Add(arr1, arr2);
Console.WriteLine($"Сума масивів: {string.Join(" | ", sumArrays)}");

Console.WriteLine("\nНатисніть будь-яку клавішу, щоб закрити...");
Console.ReadKey();
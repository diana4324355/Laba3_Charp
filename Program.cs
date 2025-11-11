Console.ForegroundColor =
    ConsoleColor.DarkRed;


//namespace app1
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//for (int i=0; i <10; i++)
//{
//    Console.WriteLine(i);
//}
//int a = 0;
//for (int i = 0;i<11 ; i++)
//{
//    a += i;
//}
//Console.WriteLine(a);


//for (int i = 0,j = 0; i <= 10; i++,j++)
//{
//    Console.WriteLine(j*i);
//}


//int k = 10;
//do
//{
//    Console.WriteLine(k);
//    k--;
//}
//while (k > 0);


//int k = -1;
//do
//{
//    Console.WriteLine(k);
//    k--;
//}
//while (k > 0);

//for (int i = 1; i < 10; i++)
//{
//    Console.WriteLine(i);
//}


//int i = 10;
//while(i > 0)
//{
//    Console.WriteLine(i);
//    i--;
//}


//string text = "salam alek!";
//foreach (char symbol in text)
//{
//    Console.WriteLine(symbol);

//}

//for(int i = 0; i < 10; i++)
//{
//    if (i == 6) break;
//    Console.WriteLine(i);
//}


//Tabliza ymnoshenia
//for (int i = 1; i < 10; i++)
//{
//    for (int j = 1; j < 10; j++)
//    {
//        Console.WriteLine($"{i * j}\t");
//    }
//    Console.WriteLine();
//}

//var times = Enum.GetValues(typeof(TimeOfDay));
//var heroes = Enum.GetValues(typeof(Hero));
//for (int i = 0; i < times.Length; i++) 
//{
//  TimeOfDay time = (TimeOfDay)times.GetValue(i);
//    Console.WriteLine($"\nВремя ща: {time}");

//    for (int j = 0; j < heroes.Length; j++)
//    {
//        Hero h = (Hero)heroes.GetValue(j);
//        Console.Write($"{h}-");
//        switch (time)
//        {
//            case TimeOfDay.утро:
//                Console.WriteLine(h switch
//                {
//                    Hero.воин => "делает зарядку с мечом",
//                    Hero.маг => "заваривает зелья",
//                    Hero.вор => "крадется по базару",
//                    _ => "ничо не делает"
//                });
//                break;
//            case TimeOfDay.день:
//                Console.WriteLine(h switch
//                {
//                    Hero.воин => "тренируетсяч на арене",
//                    Hero.маг => "изучает дервниме книги",
//                    Hero.вор => "прячется втенях",
//                    _ => ""
//                });
//                break;
//            case TimeOfDay.вечер:
//                Console.WriteLine(h switch
//                {
//                    Hero.воин => "ест мясо",
//                    Hero.маг => "создает щит",
//                    Hero.вор => "планирует налет",
//                    _ => ""
//                });
//                break;
//            case TimeOfDay.ночь:
//                Console.WriteLine(h switch
//                {
//                    Hero.воин => "спит",
//                    Hero.маг => "медитрирует",
//                    Hero.вор => "лезет в дом чужоойййй",
//                    _ => ""
//                });
//                break;
//        }

//    }
//}
//enum Hero { воин, маг, вор }
//enum TimeOfDay { утро, день, вечер, ночь }

//№1
//do
//{
//    Console.Write(": ");
//    Console.WriteLine(Console.ReadLine());
//}
//while (1 == 1);

//Console.WriteLine("Добро пожаловать! Введите что-то в консоль (для выхода введите 'выход')");
//while(true)
//{
//    Console.WriteLine("< ");
//    var input = Console.ReadLine();
//    if (input.ToLower() == "выход") break;
//    Console.WriteLine($"Вы ввели:{input}");
//} 









//Дз лаб 3


//Задание 1
//var light = Enum.GetValues(typeof(TrafficLigh));
//            for(int i = 0;i < light.Length; i++)
//{
//    TrafficLigh timelight = (TrafficLigh)light.GetValue(i);
//    Console.WriteLine($"\nСледущее состояние светофора: {timelight}");
//}
//            enum TrafficLigh
//        {
//            Red, 
//            Yellow, 
//            Green
//        }

//Задание 2
//public enum OrderStatus
//{
//    New,
//    Processing,
//    Shipped,
//    Delivered
//}
//public class OrderService
//{

//    public static bool CanCancelOrder(OrderStatus status)
//    {
//        return status == OrderStatus.New || status == OrderStatus.Processing;
//    }

//}


//Задание 3
//int i = 10;
//while (i > 0)
//{
//    Console.WriteLine(i);
//    i--;
//}


//Задание 4
//for (int i = 1; i <= 10; i++)
//{
//    Console.WriteLine($"5 x {i} = {5 * i}");

//}

//Задание 5
//string message = "Запомни: всего одна ошибка и ты ошибся";
//for (int i = 0; i <= 10; i++)
//{
//    Console.WriteLine(message);
//}

//Задание 6
//Console.Write("Введите натуральное число: ");
//int a = int.Parse(Console.ReadLine());
//for (int i = 0; i <= a; i++)
//{
//    Console.Write($"Квадрат числа  {i} равен {i * i}");
//}

//Задание 7
//Console.WriteLine("Напишите предложение и сколько раз его нужно повторить: ");
//string  predloshenie= Console.ReadLine();
//int count = int.Parse(Console.ReadLine());
//for (int i = 0; i < count; i++)
//        {
//            Console.WriteLine(predloshenie);
//        }

//Задание 8
//Console.WriteLine("Введите 10 целых чисел: ");
//int num1 = int.Parse(Console.ReadLine());
//int num2 = int.Parse(Console.ReadLine());
//int num3 = int.Parse(Console.ReadLine());
//int num4 = int.Parse(Console.ReadLine());
//int num5 = int.Parse(Console.ReadLine());
//int num6 = int.Parse(Console.ReadLine());
//int num7 = int.Parse(Console.ReadLine());
//int num8 = int.Parse(Console.ReadLine());
//int num9 = int.Parse(Console.ReadLine());
//int num10 = int.Parse(Console.ReadLine());
//int num11 = 2;
//if (num1 % num11 == 0 & num2 % num11 == 0 & num3 % num11 == 0 & num4 % num11 == 0 & num5 % num11 == 0 & num6 % num11 == 0 & num7 % num11 == 0 & num8 % num11 == 0 & num9 % num11 == 0 & num10 % num11 == 0)
//{
//    Console.WriteLine("Yes");
//}else  {
//    Console.WriteLine("No");
//}

//Задание 9
//Console.WriteLine("Добро пожаловать на стрельбище!");
//Console.WriteLine("Введите 'Стоп' чтобы завершить стрельбу.");
//int vistrel = 0;

//for (; ; ) 
//{
//    Console.WriteLine("Нажмите Enter для выстрела:");
//    string input = Console.ReadLine();

//    if (input == "Стоп" | input == "стоп") 
//    {
//        break;
//    }
//    else if (string.IsNullOrEmpty(input)) 
//    {
//        vistrel++;
//        Console.WriteLine("Выстрел совершен.");
//    }
//}
//Console.WriteLine("Стрельба завершена.");
//Console.WriteLine($"Израсходовано боеприпасов: {vistrel}");


//        }
//    }
//}
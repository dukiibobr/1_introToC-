using System.Text;

namespace _01_Intro
{
    class Program
    {
        //static void kiuhg()
        //{
        //    Console.WriteLine(10.GetType());
        //    Console.WriteLine(1000l.GetType());
        //    Console.WriteLine(10.2f.GetType());
        //    Console.WriteLine(15.55.GetType());
        //    Console.WriteLine(55.444m.GetType());
        //    Console.WriteLine(10000000000000ul.GetType());
        //}
        //static void consoleMethods()
        //{
        //    Console.Title = "my program1";
        //    Console.BackgroundColor = ConsoleColor.Green;
        //    Console.ForegroundColor = ConsoleColor.White;
        //    Console.WriteLine("iug");
        //    int length = "iuyhgwdcdjhjdwgcicdwugkwdcljhkgwdlicug".Length;

        //    Console.SetWindowSize(length+2, 8);
        //    Console.WriteLine("iuyhgwdcdjhjdwgcicdwugkwdcljhkgwdlicug");
        //    Console.WriteLine($"input encoding: {Console.InputEncoding.ToString()}");
        //    Console.WriteLine($"input encoding: {Console.OutputEncoding.ToString()}");

        //    Console.WriteLine($"is num lock is on: {Console.NumberLock.ToString()}");
        //    Console.WriteLine($"is caps lock is on: {Console.CapsLock.ToString()}");

        //    string message = Console.ReadLine()!;//! щоб гарантувати що не буде пусте
        //    Console.WriteLine("entered message: "+message);

        //    Console.Beep(500,20);
        //    Console.Clear();
        //}


        static void task1()
        {
            Console.WriteLine("It's easy to win forgiveness for being wrong;");
            Console.WriteLine("being right is what gets you into real trouble.");
            Console.WriteLine("Bjarne Stroustrup");
        }

        static void task2()
        {
            Console.WriteLine("enter 5 numbers: ");
            string num1= Console.ReadLine();
            string num2= Console.ReadLine();
            string num3= Console.ReadLine();
            string num4= Console.ReadLine();
            string num5= Console.ReadLine();

            int n1 = int.Parse(num1);
            int n2 = int.Parse(num2);
            int n3 = int.Parse(num3);
            int n4 = int.Parse(num4);
            int n5 = int.Parse(num5);

            int suma = n1 + n2 + n3 + n4 + n5;

            int dobutok = n1 * n2 * n3 * n4 * n5;
            Console.WriteLine($"suma: {suma}");
            Console.WriteLine($"dobutok: {dobutok}");

            int min = n1;

            if (n2 < min) min = n2;
            if (n3 < min) min = n3;
            if (n4 < min) min = n4;
            if (n5 < min) min = n5;

            int max = n1;

            if (n2 > max) max = n2;
            if (n3 > max) max = n3;
            if (n4 > max) max = n4;
            if (n5 > max) max = n5;

            Console.WriteLine($"min: {min}");
            Console.WriteLine($"max: {max}");
        }

        static void task3()
        {
            Console.WriteLine("enter 6 figures long item: ");
            string enter= Console.ReadLine();

            int num=int.Parse(enter);
            if (num < 100000 || num > 999999)
            {

                Console.WriteLine("wrong num");
            }
            else
            {
                int reversed = 0;
                while (num > 0)
                {
                    reversed = reversed * 10 + num % 10;
                    num /= 10;
                }
                Console.WriteLine($"reversed: {reversed}");
            }
        }



        static void task4()
        {
            Console.WriteLine("enter start of range: ");
           string r= Console.ReadLine();
            Console.WriteLine("enter end of range: ");
            string r2 = Console.ReadLine();

            int n1=int.Parse(r);
            int n2=int.Parse(r2);

            int a = 0;
            int b = 1;

            while (a<=n2)
            {
                if (a >= n1)
                {
                    Console.Write(a+" ");
                }
                int temp = a + b;
                a = b;
                b = temp;
            }
        }

        static void task5()
        {
            Console.WriteLine("enter num1: ");
            string r = Console.ReadLine();
            Console.WriteLine("enter num2: ");
            string r2 = Console.ReadLine();
            Console.WriteLine();
            int n1 = int.Parse(r);
            int n2 = int.Parse(r2);

            for (int i = n1; i <= n2; i++) {
                for (int j = 0; j <i; j++) {
                    Console.Write(i+" ");
                }
                Console.WriteLine();
            }
        }

        static void task6()
        {
            Console.WriteLine("enter length: ");
            string r = Console.ReadLine();

            Console.WriteLine("enter symbol: ");
            string symbol = Console.ReadLine();

            Console.WriteLine("enter way[1-horizontal,2-vertical]: ");
            string w = Console.ReadLine();
            Console.WriteLine();

            int length = int.Parse(r);
            int way = int.Parse(w);

            if (way < 0 || way > 2)
            {
                Console.WriteLine("way must be 1 or 2");
                return;
            }
            else if (way == 1)
            {
                for (int i = 0; i < length; i++)
                {
                    Console.Write(symbol + " ");
                }
            }
            else if (way == 2) {
                for (int i = 0; i < length; i++)
                {
                    Console.WriteLine(symbol);
                }
            }
           
        }

        static void Main(string[] args)
        {

            //task1();

            //task2();

            //task3();

            //task4();

            //task5();

            task6();

            //consoleMethods();
            //kiuhg();
            //Console.WriteLine("Hello, World!");

            ////Console console = new Console();
            ////console.Write();

            //Console.WriteLine("Hello");
            //Console.Write("Hello\n");
            //Console.Write("\tHello");
            //Console.Write("\"Hello\"\n");
            //Console.Write("\'Hello\'\n");
            //Console.Write("\\Hello\\");

            /////object obj = new object();


            ////cw + TAB
            //Console.WriteLine("\nEnter number : ");
            ////string str = Console.ReadLine();

            ////int number = int.Parse(str);
            ////float num = float.Parse(str);
            ////Console.WriteLine(str);
            ////Console.WriteLine(str + "!!!");
            ////Console.WriteLine(str + 500);
            ////Console.WriteLine("You entered : " + number + "!!!");
            ////Console.WriteLine("You entered : " + number + 500);
            ////Console.WriteLine("You entered : " + (number + 500));
            ////Console.WriteLine($"You entered : {number + 500}");

            //DateTime now = DateTime.Now;
            //Console.WriteLine(now);
            //Console.WriteLine(now.ToShortDateString());
            //Console.WriteLine(now.ToLongDateString());
            //Console.WriteLine(now.ToShortTimeString());
            //Console.WriteLine(now.ToLongTimeString());
            //Console.WriteLine(now.ToString("yyyy-MM-dd"));

            //bool myBool = true;
            //short myShort = 6;
            //int myInt = 7;
            //float myFloat = 3.14f;
            //double b = 5.77d;
            //decimal d = 2.5875554m;

            //int g = (int)8.5;//explicit
            //Console.WriteLine($"{myBool} {myShort} {myInt} {myFloat}");


            ////Console.BackgroundColor = ConsoleColor.Green;
            //Console.ForegroundColor = ConsoleColor.Green;
            //Console.OutputEncoding = Encoding.UTF8;
            //Console.WriteLine("Українські символи в консолі....");
            //Console.WriteLine("Українські символи в консолі....");
            //Console.ResetColor();
            //Console.WriteLine("Українські символи в консолі....");
            //Console.WriteLine("Українські символи в консолі....");

            //int a = 5;//stac
            //          //Nullable<int>b = null;

            ////int c = null;
            //int? digit = null;

            ////int * ptr = nullptr;
            ////Nullable<int> k = null;
            //int? k = null;

            //int A = 4;
            ////Int32 B = 65;
            //int B = 65;
            ////----------------- 1 ------------
            //string res = "";
            //if (digit == null)
            //{
            //    res = "Empty";
            //}
            //else
            //    res = "Full";
            ////------------------- 2--------------
            //res = (digit == null) ? "Empty" : "Full";
            //// ------------- 3 ------------- null conditional operator
            //res = res ?? "Empty";



          //  Random random = new Random();
          //  Console.WriteLine(random.NextDouble());
          //  Console.WriteLine(Math.Round(random.NextDouble(),2));
          //  Console.WriteLine(random.Next(100));
          //  Console.WriteLine(random.Next(100,500));

          //  for (int i = 0; i < 10; i++)
          //  {
          //      Console.WriteLine(random.Next(10, 61));
          //  }


          //ConsoleKeyInfo key=Console.ReadKey();
          //  if (key.Key==ConsoleKey.A)
          //  {
          //      Console.WriteLine("a");
          //  }


























        }
    }
}
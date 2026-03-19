using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace Giraffe
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Printing Shape:
            //Console.WriteLine("   /|");
            //Console.WriteLine("  / |");
            //Console.WriteLine(" /  |");
            //Console.WriteLine("/___|");
            //Console.ReadLine();

            //Variables and datatypes:
            string Name = "Nandni";
            int Age = 21;
            char Gender = 'F';
            double GPA = 3.93;
            //Console.WriteLine("Giraffe\nAcedemy");
            //Console.WriteLine("Name is = " + Name);
            //Console.WriteLine("Age is = " + Age);
            //Console.WriteLine("Gender is = " + Gender);
            //Console.WriteLine("Gpa is = " + GPA);
            //Console.WriteLine(Name.Length);
            //Console.WriteLine(Name.ToUpper());
            //Console.WriteLine(Name.Contains("Acedemy"));
            //Console.WriteLine(Name.Contains("Nandni"));
            //Console.WriteLine(Name.ToLower());
            //Console.WriteLine(Name[0]);
            //Console.WriteLine(Name.IndexOf('a'));
            //Console.WriteLine(Name.Substring(3, 2));
            int num = 6;
            num++;
            //Console.WriteLine(num);
            //Console.WriteLine(Math.Abs(-34));
            //Console.WriteLine(Math.Pow(3, 2));
            //Console.WriteLine(Math.Sqrt(49));
            //Console.WriteLine(Math.Max(3, 40));
            //Console.WriteLine(Math.Round(3.4));

            ////User Input
            //Console.Write("Enter your name : ");
            //string name = Console.ReadLine();
            //Console.WriteLine("Hello " + name);
            //Console.ReadLine();

            //String to number conversion
            int num2 = Convert.ToInt32("34");
            //Console.WriteLine(num2 + 4);
            //Console.Write("Enter the number : ");
            //int Number1 = Convert.ToInt32(Console.ReadLine());
            //Console.Write("Enter another number : ");
            //int Number2 = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine(Number1 + Number2);

            ////Decimal
            //Console.Write("Enter the number : ");
            //double Numb1 = Convert.ToDouble(Console.ReadLine());
            //Console.Write("Enter another number : ");
            //double Numb2 = Convert.ToDouble(Console.ReadLine());
            //Console.WriteLine(Numb1 + Numb2);
            //Console.ReadLine();

            //Mad Lib Game 
            //string color, pluarlNoun, celebrity;
            //Console.Write("Enter the Color : ");
            //color = Console.ReadLine();

            //Console.Write("Enter the plural Noun: ");
            //pluarlNoun = Console.ReadLine();

            //Console.Write("Enter the Celebrity : ");
            //celebrity = Console.ReadLine();

            //Console.WriteLine("Roses are " + color);
            //Console.WriteLine(pluarlNoun + " are blue");
            //Console.WriteLine("We like " + celebrity);


            //Arrays:
            int[] luckyNumbers = { 4, 5, 12, 15, 20 };
            luckyNumbers[2] = 17;
            //Console.WriteLine(luckyNumbers[2]);
            //Another way to initiate array:
            string[] friends = new string[6];
            friends[0] = "Jim";
            friends[1] = "Kelly";
            //Console.WriteLine(friends[1]);
            //Greetings1();
            //Greetings2("Mike");
            //Console.WriteLine(Cube(4));
            //or 
            int CubeResults = Cube(4);
            //Console.WriteLine(CubeResults);

            //If_Else statements:
            bool ismale = false;
            bool istall = true;
            //And
            //if (ismale && istall)
            //{
            //    Console.WriteLine("You are a tall male");
            //}else if (!ismale && istall)
            //{
            //    Console.WriteLine("You are tall but not a male");
            //}else if (ismale && !istall)
            //{
            //    Console.WriteLine("You are a short male");
            //}
            //else
            //{
            //    Console.WriteLine("You are not a tall male");
            //}
            //OR 
            bool isMale = false;
            bool isTall = true;
            //if (isMale || isTall)
            //{
            //    Console.WriteLine("You are a tall male");
            //}
            //else
            //{
            //    Console.WriteLine("You are not either tall or male or not both");
            //}

            int MaxNum = GetMax(9, 6);
            //Console.WriteLine(MaxNum);
            //Console.ReadLine();

            //Building a better calculator:
            //Console.Write("Enter the number : ");
            //double N1 = Convert.ToDouble(Console.ReadLine());

            //Console.Write("Enter operator : ");
            //string op = Console.ReadLine();

            //Console.Write("Enter the number : ");
            //double N2 = Convert.ToDouble(Console.ReadLine());
            //if (op == "+")
            //{
            //    Console.WriteLine(N1 + N2);   
            //}
            //else if (op == "-")
            //{
            //    Console.WriteLine(N1 - N2);
            //}
            //else if (op == "*")
            //{
            //    Console.WriteLine(N1 * N2);
            //}
            //else if (op == "/")
            //{
            //    Console.WriteLine(N1 / N2);
            //}
            //else
            //{
            //    Console.WriteLine("Invalid Operator!");
            //}
            //Console.WriteLine(GetDay(3));

            //while loop:
            int index = 1;
            while (index <= 5)
            {
                //Console.WriteLine(index);
                index++;
            }

            int index2 = 6;
            do
            {
                //Console.WriteLine(index2);
                index++;
            } while (index <= 5);

            //Building a Guessing Game :
            //string SecretWord = "Giraffe";
            //string Guess = "";
            //int GuessCount = 0;
            //int GuessLimit = 3;
            //bool OutOfGuess = false;

            //while (Guess != SecretWord && !OutOfGuess)
            //{
            //    if (GuessCount < GuessLimit) { 
            //    Console.Write("Enter the Guess : ");
            //    Guess = Console.ReadLine(); 
            //    GuessCount++;
            //    }
            //    else
            //    {
            //        OutOfGuess = true;
            //    }
            //}
            //if (OutOfGuess)
            //{
            //    Console.WriteLine("You Lose!");
            //}
            //else
            //{
            //    Console.WriteLine("You Win!");
            //}

            //for Loop:
            for (int i = 0; i <= 5; i++)
            {
                //Console.WriteLine(i);
            }

            //int[] luckyNum = { 4, 5, 12, 23,44,22};
            //for (int i = 0; i < luckyNum.Length; i++)
            //{
            //    Console.WriteLine(luckyNum[i]);
            //}
            //Console.WriteLine(GetPow(2, 3));

            //2d Array:
            int[,] NumberGrid =
            {
                {1,2},
                {3,4},
                {5,6}
            };
            //Console.WriteLine(NumberGrid[0, 0]);
            //2nd method of array declaration:
            int[,] MyArray = new int[2, 3];

            //Exception Handlings:
            //Console.Write("Enter the number : ");
            //int m1 = Convert.ToInt32(Console.ReadLine());
            //Console.Write("Enter the number : ");
            //int m2 = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine(m1 / m2);
            //Console.ReadLine();

            //try and Ctach Bloacks:
            //try
            //{
            //    Console.Write("Enter the number : ");
            //    int m1 = Convert.ToInt32(Console.ReadLine());
            //    Console.Write("Enter the number : ");
            //    int m2 = Convert.ToInt32(Console.ReadLine());
            //    Console.WriteLine(m1 / m2);
            //}
            //catch (Exception e)
            //{
            //    {
            //        Console.WriteLine(e.Message);
            //    }

            //Classes and Objects:
            Book book1 = new Book("Harry Potter", "Jk Rowling", 400);
            //book1.title = "Harry Potter";
            //book1.author = "Jk Rowling";
            //book1.pages = 400;

            //Console.Write(book1.title);

            Book book2 = new Book("Not to Give Up","JK Rowling",500);
            //book2.title = "Not to Give Up";
            //book2.author = "Jk Rowling";
            //book2.pages = 500;

            //Console.WriteLine(book1.title);
            //Console.Write(book2.author);

            Student student1 = new Student("Jiya", 12, 2.3);
            Student student2 = new Student("Ganga", 10, 3.6);

            //Console.WriteLine(student1.isHonours());
            //Console.WriteLine(student2.isHonours());

            //Getters and setters
            Movie Avengers = new Movie("Avngers", "Joss Whedon", "Dog");
            Movie Shrek = new Movie("Shrek", "Adam Adamson", "PG");
            //rating must be: G, PG,PG-13,R,NR
            //Shrek.Rating = "Cat";
            //Console.WriteLine(Shrek.Rating);
            //Console.WriteLine(Avengers.Rating);

            //static Class Attribute:
            Book bollywood = new Book("bollywood","XYZ",500);
            //Console.WriteLine(Book.BookCount);
            Book Hollywood = new Book("Hollywood","ABC",1000);
            //Console.WriteLine(Book.BookCount);

            //Console.WriteLine(Hollywood.GetBookCount());

            //static Methods:
            //Console.WriteLine(Math.Sqrt(144));
            //UsefulTools.SayHi("Nandni");

            //Note: Just keep it in mind that if we craete a static class then we didnot creat its object
            //because they directly related to the class ..

        //Inheritance:
        Chef chef = new Chef();
        //chef.makeSpecialDish();

            ItalianChef italianchef = new ItalianChef();
            //italianchef.makeSpecialDish();
            Console.ReadLine();
            }

        //Methods or functions:
        static void Greetings1()
        {
            Console.WriteLine("Hello Users!");
        }
        static void Greetings2(string name)
        {
            Console.WriteLine("Hello " + name);
        }

        //Return Statement:
        static int Cube(int numb)
        {
            int results = numb * numb * numb;
            return results;
        }

        //If statement continued:
        static int GetMax(int n1, int n2)
        {
            int result;
            if (n1 > n2) {
                result = n1;
            }
            else
            {
                result = n2;
            }
            return result;
    }
        //Switch-Cases:
        static string GetDay(int DayNum)
        {
            string DayName;
            switch (DayNum)
            {
                case 0:
                    DayName = "Sunday";
                    break;
                case 1:
                    DayName = "Monday";
                    break;
                case 2:
                    DayName = "Tuesday";
                    break;
                case 3:
                    DayName = "Wednesday";
                    break;
                case 4:
                    DayName = "Thursday";
                    break;
                case 5:
                    DayName = "Friday";
                    break;
                case 6:
                    DayName = "Saturday";
                    break;
                default:
                    DayName = "Invalid Day Number!";
                    break;
            }
                    return DayName;
            }
        //Exponent Building method:
        static int GetPow(int baseNum, int powNum)
        {
            int result = 1;

            for(int i = 0; i < powNum; i++)
            {
                result *= baseNum;
            }
            return result;
        }
    }
    }

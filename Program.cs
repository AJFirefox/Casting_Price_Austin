using System;
using System.Transactions;

namespace Casting_Price_Austin
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //ask the user for their favorite whole number
            Console.WriteLine("Enter your favorite whole number: ");

            //get user input and convert string to intiger
            int favoriteNumber = int.Parse(Console.ReadLine());

            //print the users answer
            Console.WriteLine($"Your favorite whole number is " + favoriteNumber + "!");

            //ask the user a question
            Console.WriteLine("Do you like games? (True or False): ");

            //get and convert users response to a boolean
            bool isTrue = bool.Parse(Console.ReadLine());

            // Print out their answer using the boolean variable
            Console.WriteLine("It is " + isTrue + " that I like video games!");

        }
    }
}

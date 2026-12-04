using System.ComponentModel;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace C50_GSat_Basics04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //PrintWelcomeMessage();

            //PrintBookTitle("Clean Code");

            //int pages = 400;

            //AddBonusPages(pages);

            //Console.WriteLine(pages);
            //double[] prices = { 25.5, 40.0 };

            //ApplyDiscount(prices);

            //Console.WriteLine(prices[0]);
            int pages = 400;

            AddBonusPagesByRef(ref pages);

            Console.WriteLine(pages);
            #region question1
            //double[] prices = { 25.5, 40.0, 33.75 };

            //Console.WriteLine(prices[1]);
            #endregion

            #region question2
            //int[,] shelfCopies =
            //        {
            //         { 3, 5 },
            //         { 1, 4 }
            //        };

            //Console.WriteLine(shelfCopies[1, 0]);
            #endregion

            #region question3
            //static void PrintWelcomeMessage()
            //{
            //    Console.WriteLine("Welcome to the Library!");
            //}
            #endregion

            #region question4
            //static void PrintBookTitle(string title)
            //{
            //    Console.WriteLine("Book title: " + title);
            //}

            #endregion

            #region question5
            //static void AddBonusPages(int pages)
            //{
            //    pages += 50;

            //}
            //  In C#, int is a value type, so it is passed by value.
            //pages in Main() contains 400.
            // When calling AddBonusPages(pages), a copy of the value is passed to the method.
            // Inside the method, the copy becomes 450.
            //The original variable in Main() remains 400.
            // The original variable does not change because the method receives a copy, not the original variable.
            #endregion

            #region question6
            //static void ApplyDiscount(double[] prices)
            //{
            //    prices[0] -= 5;
            //}

            //Arrays are reference types in C#.
            //The method receives a copy of the reference to the same array.
            //Therefore, changes inside the method affect the original array.
            //prices[0] changes from 25.5 to 20.5.

            #endregion

            #region question7
            static void AddBonusPagesByRef(ref int pages)
            {
                pages += 50;
            }

            //Difference between Question 5 and Question 6:

            //Question 5                   Question 6(ref)
            //Pass by value                Pass by reference
            //Original value unchanged     Original value changes
            //Output: 400                  Output: 450
            #endregion


        }
    }
}

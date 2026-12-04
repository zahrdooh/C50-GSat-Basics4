namespace C50_GSat_Basics04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //PrintWelcomeMessage();

            PrintBookTitle("Clean Code");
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
        }
        #region question4
        static void PrintBookTitle(string title)
        {
            Console.WriteLine("Book title: " + title);
        }

        #endregion
    }
}

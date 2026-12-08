namespace Task1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(" ======= Welcome to Islam's Carpet Cleaning Services ======\n");

            Console.WriteLine(" Our services price will be  25$ of small carpet and 35$ of large carpet \n");


            Console.WriteLine(" Please enter the number of small carpet you want to clean \n");

            string x = Console.ReadLine();
            float X = float.Parse(x);

            Console.WriteLine(" Please enter the number of large carpet you want to clean \n");

            string y = Console.ReadLine();
            float Y = float.Parse(y);

            Console.WriteLine($"\n Coast =  {(X * 25) + (Y * 35)} \n ");

            Console.WriteLine(" Their will be 6% tax rate \n");

            Console.WriteLine("=========================================================\n");
            Console.WriteLine($"Total estimate = {(((X*25)+(Y*35))*(6))/(100) + ((X*25) + (Y*35))} \n ");
            Console.WriteLine("\n This estimate is valid for 30 days\n");
        }
    }
}

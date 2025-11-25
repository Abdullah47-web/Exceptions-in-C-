namespace ConsoleApp26
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Exception Handling
            //Error Handling
            //MultipleCantchBlock
            //Exception Classes
            //try
            //Cantch
            //finally


            string[] cars = { "Bmw", "Ferrari", "Ford", "Lamborgini" };
            try
            {
                Console.Write("Enter Num 1 :");
                int num1 = int.Parse(Console.ReadLine());

                Console.Write("Enter Num 2 :");
                int num2 = int.Parse(Console.ReadLine());

                Console.WriteLine(num1 / num2);

                Console.Write("Enter Car Index Number :");
                Console.WriteLine(cars[int.Parse(Console.ReadLine())]);

                Console.Write("Enter your Numbers");
                
                int num = int.Parse(Console.ReadLine());
            }
            catch
            (FormatException ex)
            {
                Console.WriteLine(ex.Message);
                Console.WriteLine("FormatException");

            }
            catch
        (IndexOutOfRangeException ex)
            {
                Console.WriteLine(ex.Message);
                Console.WriteLine("IndexOutOfRangeException");

            }
            catch
(DivideByZeroException ex)
            {
                Console.WriteLine(ex.Message);
                Console.WriteLine("DivideByZeroException");

            }
            catch
(OverflowException ex)
            {
                Console.WriteLine(ex.Message);
                Console.WriteLine("OverflowException");

            }

            catch
(Exception ex)
            {
                Console.WriteLine(ex.Message);
                Console.WriteLine("Exception");

            }

            finally
            {
                Console.WriteLine("Thank you for using our system");
            }
            //FormatException
            //IndexOutOfRangeException
            //DivideByZeroException
            //OverflowException
            //Exception




        }
    }
}

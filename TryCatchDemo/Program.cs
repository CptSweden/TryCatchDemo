namespace TryCatchDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int x;
            int y;
            int result;

            try
            {

                Console.WriteLine("Enter first number");
                x = int.Parse(Console.ReadLine());

                Console.WriteLine("Enter second number");
                y = int.Parse(Console.ReadLine());

                result = x / y;

                Console.WriteLine($"the result is {result}");
            }
            catch (FormatException ex)
            {
                Console.WriteLine("Come on! It's numbers only stupid!");
                Console.WriteLine(ex);
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine("Dividing by zero? Really?");
                Console.WriteLine(ex);
            }

            Console.ReadKey();

            List<string> list = new List<string>() { "Potatis", "Lök", "Svamp", "Snickers", "Hubba Bubba" };

            Console.WriteLine("Välj produkt nedan: ");

            for (int i = 0, i < list.Count; i++)
            {
                Console.WriteLine($"{i + 1}.{list[i]}");
            }

            try
            {
                int choice = int.Parse(Console.ReadLine());
                Console.WriteLine($"Du valde produkten {list[choice - 1]}");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }






        }
    }
}

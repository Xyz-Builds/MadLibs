namespace MadLibs_C_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string food, place, houseRoom, kitchenDevice, techCompany, color;

            Console.Write("Enter a food: ");
            food = Console.ReadLine();

            Console.Write("Enter a place: ");
            place = Console.ReadLine();

            Console.Write("Enter a room in a house: ");
            houseRoom = Console.ReadLine();

            Console.Write("Enter a kitchen device: ");
            kitchenDevice = Console.ReadLine();

            Console.Write("Enter a tech company: ");
            techCompany = Console.ReadLine();

            Console.Write("Enter a color: ");
            color = Console.ReadLine();

            Console.WriteLine($"\nThere was once a man who loved {food}");
            Console.WriteLine($"He would always buy them from a {place}");
            Console.WriteLine($"And eat them in his {houseRoom}");
            Console.WriteLine($"But then his {kitchenDevice} stopped working!");
            Console.WriteLine($"So he rushed to buy one made by {techCompany}!");
            Console.WriteLine($"And got one with the color {color}!");
        }
    }
}

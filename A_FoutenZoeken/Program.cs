namespace A_FoutenZoeken
{
    internal class Program
    {
        static double BerekenGemiddelde(int a, int b, int c)
        {
            double gemiddelde = (a + b + c) / 3;
            return gemiddelde;
        }

        static string GeefBeoordeling(double punten)
        {
            if (punten >= 10)
            {
                string tekst = "Geslaagd";
            }
            else
            {
                string tekst = "Niet geslaagd";
            }
            return tekst;
        }

        static void Main()
        {
            Console.Write("Punt 1: ");
            int punt1 = int.Parse(Console.ReadLine());
            Console.Write("Punt 2: ");
            int punt2 = Console.ReadLine();
            Console.Write("Punt 3: ");
            int punt3 = int.Parse(Console.ReadLine());

            double gem = BerekenGemiddelde(punt1, punt2, punt3);
            Console.WriteLine($"Gemiddelde: {gem}");
            Console.WriteLine(GeefBeoordeling(gem));
        }
    }
}

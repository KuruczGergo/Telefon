namespace Telefon
{
    internal class Program
    {
        static void Main(string[] args)
        {
            NormalTelefon t1 = new NormalTelefon(5500, 100_000, 1000);
            Console.WriteLine($"Nromál telefon ára: {t1.ar}Ft");
            Console.WriteLine($"Meddig bírja: {t1.meddigBirja()}");
            Console.WriteLine($"Tud seglyhívást? {t1.tud("Segélyhívas")}");

            Console.WriteLine("------------------------------------------");

            List<String> tudas = new List<string>();
            tudas.Add("FaceID");
            tudas.Add("Ujjlenyomatolvasó");
            tudas.Add("SMS");
            OkosTelefon t2 = new OkosTelefon(5800, 150_000, 2400, tudas);
            Console.WriteLine($"Nromál telefon ára: {t2.ar}Ft");
            Console.WriteLine($"Meddig bírja: {t2.meddigBirja()}");
            Console.WriteLine($"Tud seglyhívást? {t2.tud("SOS")}");
        }
    }
}

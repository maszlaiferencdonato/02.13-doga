namespace _02._13
{
    internal class Program
    {
        static void Main(string[] args)
        {
           List<string> hegyekSorok = new List<string>();
            StreamReader sr = new StreamReader("hegyekMo.txt");
            sr.ReadLine();
            while (!sr.EndOfStream)
            {
                string line = sr.ReadLine();
                hegyekSorok.Add(line);
            }
            sr.Close();

            //3.feladat
            Console.WriteLine($"3. feladat: Hegycsúcsok száma: {hegyekSorok.Count} db");

            //4.feladat
            int hegyekSzama = hegyekSorok.Count;
            double osszMagassag = 0;
            for (int i = 0; i < hegyekSorok.Count; i++)
            {
                string[] sorok = hegyekSorok[i].Split(";");
                double jelenlegiMagassag = double.Parse(sorok[2]);
                osszMagassag += jelenlegiMagassag;
            }
            Console.WriteLine($"4. feladat: Hegycsúcsok átlagos magassága: {osszMagassag/hegyekSzama}m");

            //5.feladat
            int legmagasabb = 0;
           
            for (int i = 0; i < hegyekSorok.Count; i++)
            {
                string[] sorok = hegyekSorok[i].Split(";");
                int jelenlegi = int.Parse(sorok[2]);
                if (jelenlegi>legmagasabb)
                {
                    legmagasabb = jelenlegi;
                }

            }
            Console.WriteLine($"5. feladat: A legmagasabb hegycsúcs adatai:\n \tNév: \n\tHegység: \n\t Magasság:{legmagasabb} ");

            //6. feladat
            bool letezik = false;
            while (!letezik)
            {
                try
                {
                    for (int i=0;  i < hegyekSorok.Count; i++)
                    {
                        string[] sorok = hegyekSorok[i].Split(";");
                        string osszHegyseg = Convert.ToString(sorok[1]);
                        Console.WriteLine("Kérem adjon meg egy hegységet! : ");
                       string vizsgaltHegyseg = Console.ReadLine();
                      if (vizsgaltHegyseg.Contains(osszHegyseg))
                        {
                           letezik =true;
                           break;
                       }
                   }  
               }
                catch(Exception) 
               {
                   Console.WriteLine("Nincs ilyen hegység!");
               }
            }

            //7. feladat

            string hegyseg = "Mátra";
            for (int i = 0; i < hegyekSorok.Count; i++)
            {
                string[] sorok = hegyekSorok[i].Split(";");
                string jelenlegiCsucs = Convert.ToString(sorok[i]);
                if (jelenlegiCsucs[1] == "Mátra")
                {
                    Console.WriteLine($"7. feladat:\n\t{hegyekSorok[0]} - {hegyekSorok[2]}m");
                } 
            }

        }
    }
}

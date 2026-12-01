using System;
using System.Collections.Generic;
using System.Text;

namespace BoardGameDesktop
{
    internal class Statisztika
    {
        private static List<BoardGame> boardgames = new List<BoardGame>();
        public static void Run()
        {
            try
            {
                boardgames = Database.GetBoardGames();

                // a feladatokat megvalósító fv-ek meghívásai
                TarsasJatekokSzama();
                LegtobbJatekos();
                LegalabbNegyJatekos();
                KeresesKategpriaAlapjan();

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Nem sikerült kapcsolódni az adatbázishoz!");
                Console.WriteLine(ex.Message);

                Environment.Exit(1);
            }
        }
        private static void TarsasJatekokSzama()
        {
            // int db = boardgames.Count();
            // Console.WriteLine($"A táblás játékok száma: {db}");
            Console.WriteLine($"A társasjátékok száma: {boardgames.Count}");
        }
        private static void LegtobbJatekos()
        {
            //for ciklussal is lehet; LINQ alatta
            int max = boardgames.Max(bg => bg.Players);
            BoardGame jatek = boardgames.First(bg => bg.Players == max);

            Console.WriteLine($"A legtöbb játékossal játszható társasjáték: {jatek.Name}");
            Console.WriteLine($"Kategória: {jatek.Category}");
            Console.WriteLine($"Játékosok száma: {jatek.Players}");
        }
        private static void LegalabbNegyJatekos()
        {
            int db = boardgames.Count(bg => bg.Players >= 4);
            Console.WriteLine($"A legalább 4 játékossal játszható társasjátékok száma: {db}");
        }
        private static void KeresesKategpriaAlapjan()
        {
            Console.Write("Add meg a keresett katergóriát: ");
            string kategoria = Console.ReadLine();

            var talalatok = boardgames.Where(bg => bg.Category.ToLower() == kategoria.ToLower()).ToList();

            if (talalatok.Count == 0)
            {
                Console.WriteLine("Nincs ilyen kategóriájú társasjáték.");
            }
            else
            {
                foreach (var jatek in talalatok)
                {
                    Console.WriteLine($"{jatek.Name} - {jatek.Players} játékos");
                }
            }
        }
    }
}

namespace Games
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using AppDbContext context = new AppDbContext();

            //context.Database.EnsureCreated();

            //List<Game> games = Data.gamesList;

            //context.Games.AddRange(games);

            //context.SaveChanges();

            foreach (var item in context.Games)
            {
                Console.WriteLine(item);
            }
        }
    }
}

namespace Games
{
    public static class Data
    {
        public static List<Game> gamesList = new List<Game>
        {
            new Game
            {
                Name = "The Witcher 3: Wild Hunt",
                Producer = "CD Projekt RED",
                Genre = "RPG",
                releaseDate = new DateTime(2015, 5, 19),
                GameMode = "single-user",
                numOfSoldCopies = 50000000
            },
            new Game
            {
                Name = "Grand Theft Auto V",
                Producer = "Rockstar Games",
                Genre = "Action-adventure",
                releaseDate = new DateTime(2013, 9, 17),
                GameMode = "multi-user",
                numOfSoldCopies = 200000000
            },
            new Game
            {
                Name = "Cyberpunk 2077",
                Producer = "CD Projekt RED",
                Genre = "Action RPG",
                releaseDate = new DateTime(2020, 12, 10),
                GameMode = "single-user",
                numOfSoldCopies = 25000000
            },
            new Game
            {
                Name = "Elden Ring",
                Producer = "FromSoftware",
                Genre = "Action RPG",
                releaseDate = new DateTime(2022, 2, 25),
                GameMode = "multi-user",
                numOfSoldCopies = 25000000
            },
            new Game
            {
                Name = "Red Dead Redemption 2",
                Producer = "Rockstar Games",
                Genre = "Action-adventure",
                releaseDate = new DateTime(2018, 10, 26),
                GameMode = "multi-user",
                numOfSoldCopies = 64000000
            },
            new Game
            {
                Name = "Hades",
                Producer = "Supergiant Games",
                Genre = "Roguelike",
                releaseDate = new DateTime(2020, 9, 17),
                GameMode = "single-user",
                numOfSoldCopies = 10000000
            },
            new Game
            {
                Name = "Minecraft",
                Producer = "Mojang Studios",
                Genre = "Sandbox",
                releaseDate = new DateTime(2011, 11, 18),
                GameMode = "multi-user",
                numOfSoldCopies = 300000000
            }
        };
    }
}

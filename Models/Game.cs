namespace Games
{
    public class Game
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Producer { get; set; }
        public string? Genre { get; set; }
        public DateTime releaseDate { get; set; }
        public string? GameMode { get; set; }
        public int numOfSoldCopies { get; set; }

        public override string ToString()
        {
            return $"{Id} - {Name}, Producer: {Producer}, Genre: {Genre}, " +
                $"ReleaseDate: {releaseDate.ToString("dd.MM.yyyy")}, Game mode: {GameMode}," +
                $" Number of sold copies: {numOfSoldCopies}";
        }
    }
}

namespace LibraryManagement
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public int Year { get; set; }
        public int AvailableCopies { get; set; }

        public Book(int id, string title, string author, int year, int availableCopies)
        {
            Id = id;
            Title = title;
            Author = author;
            Year = year;
            AvailableCopies = availableCopies;
        }

        public override string ToString()
        {
            return $"{Id,-5} {Title,-30} {Author,-22} {Year,6} {AvailableCopies,10}";
        }
    }
}

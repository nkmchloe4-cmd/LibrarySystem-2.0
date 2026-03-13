
namespace LibrarySystem.Core.Models
{
    public class Book : ISearchable
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string ISBN { get; set; } = string.Empty;
        public int PublishedYear { get; set; }
        public bool IsAvailable { get; set; } = true;


        public ICollection<Loan> Loans { get; set; } = new List<Loan>();

        public Book() { }

        //Constructor that runs when a new Book is created
        public Book(string title, string author, string isbn, int publishedYear)
        {

            Title = title;
            Author = author;
            ISBN = isbn;
            PublishedYear = publishedYear;
            IsAvailable = true;
        }


        //Method to display book info
        public string GetInfo()
        {
            return $"{Title} by {Author}, year: {PublishedYear}, ISBN: {ISBN}, Available: {IsAvailable} ";
        }


        public bool Matches(string searchTerm) // search method from ISearchable
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return false;

            searchTerm = searchTerm.ToLower();

            return Title.ToLower().Contains(searchTerm)
                || Author.ToLower().Contains(searchTerm)
                || ISBN.ToLower().Contains(searchTerm);
        }
    }
}

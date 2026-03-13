

namespace LibrarySystem.Core.Models
{
    public class Member : ISearchable
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;
        public string MemberId { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime MemberSince { get; set; } = DateTime.Now;

        public ICollection<Loan> Loans { get; set; } = new List<Loan>();

        public Member() { }

        public Member(string name, string memberId, string email)
        {
            Name = name;
            MemberId = memberId;
            Email = email;
            MemberSince = DateTime.Now;

        }

        public void AddLoan(Loan loan) //Method that adds a loan to the member
        {
            Loans.Add(loan);
        }

        public string GetInfo()
        {
            return $"ID: {MemberId}, Name: {Name}, Email: {Email}, Member Since: {MemberSince:yyyy-MM-dd}, Active Loans: {Loans.Count(l => !l.IsReturned)}";
        }

        public bool Matches(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return false;

            searchTerm = searchTerm.ToLower();

            return Name.ToLower().Contains(searchTerm)
                || Email.ToLower().Contains(searchTerm)
                || MemberId.ToLower().Contains(searchTerm);
        }
    }
}

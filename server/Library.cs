// Автор: Каменнова Софья Игоревна | Группа: ИСП-242 | Дата: 04.12.2026
public class Library {
    private readonly List<Book> _books = new List<Book>();
    private readonly List<Loan> _loans = new List<Loan>();

    public string Name { get; private set; }
    public int BooksCount => _books.Count;

    public Library(string name) {
        Name = name;
    }

    public bool AddBook(Book book) {
        if (FindBookByTitle(book.Title) != null) return false;
        _books.Add(book);
        return true;
    }

    public Book? FindBookByTitle(string title) {
        if (string.IsNullOrWhiteSpace(title)) return null;
        string search = title.Trim();
        foreach (Book book in _books) {
            if (string.Equals(book.Title, search, StringComparison.OrdinalIgnoreCase)) {
                return book;
            }
        }
        return null;
    }

    public List<Book> GetBooks() {
        return new List<Book>(_books);
    }

    public bool IsBookBusy(Book book) {
        foreach (Loan loan in _loans) {
            if (loan.Status == LoanStatus.Active && loan.TargetBook == book) return true;
        }
        return false;
    }

    public bool TryIssueBook(Loan loan, string bookTitle) {
        Book? book = FindBookByTitle(bookTitle);
        if (book == null || IsBookBusy(book)) return false;
        if (loan.TryStart(book)) {
            _loans.Add(loan);
            return true;
        }
        return false;
    }
}

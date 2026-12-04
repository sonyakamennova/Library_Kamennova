// Автор: Каменнова Софья Игоревна | Группа: ИСП-242 | Дата: 04.12.2026
Library library = new Library("Городская библиотека им. А.С. Пушкина");
library.AddBook(new Book("Мастер и Маргарита", "Михаил Булгаков", 1967, 480));
library.AddBook(new Book("1984", "Джордж Оруэлл", 1949, 328));
library.AddBook(new Book("Война и мир", "Лев Толстой", 1869, 1300));

Console.WriteLine("==============================================");
Console.WriteLine("Добро пожаловать в систему «Библиотека»!");
Console.WriteLine("ФИО: Каменнова Софья Игоревна");
Console.WriteLine("Группа: ИСП-242");
Console.WriteLine($"Текущая дата и время: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
Console.WriteLine("==============================================");

bool isRunning = true;
while (isRunning) {
    Console.WriteLine("\nМеню:");
    Console.WriteLine("1 — Показать ФИО");
    Console.WriteLine("2 — Показать группу");
    Console.WriteLine("3 — Показать дату и время");
    Console.WriteLine("4 — Показать каталог книг и тест выдачи");
    Console.WriteLine("5 — Выход");
    Console.Write("Выберите пункт меню: ");

    string? choice = Console.ReadLine();

    switch (choice) {
        case "1":
            Console.WriteLine("ФИО: Каменнова Софья Игоревна");
            break;
        case "2":
            Console.WriteLine("Группа: ИСП-242");
            break;
        case "3":
            Console.WriteLine($"Дата и время: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
            break;
        case "4":
            Console.WriteLine($"\n>>> {library.Name} (книг: {library.BooksCount}) <<<");
            foreach (Book b in library.GetBooks()) {
                Console.WriteLine(b.GetBookInfo());
            }
            Loan loan = new Loan(101, "Иван Петров");
            Console.WriteLine($"Выдача книги «1984»: {library.TryIssueBook(loan, "1984")}");
            Console.WriteLine($"Повторная выдача «1984»: {library.TryIssueBook(new Loan(102, "Анна"), "1984")}");
            loan.TryFinish();
            Console.WriteLine("Книга «1984» возвращена в библиотеку.");
            break;
        case "5":
            Console.WriteLine("Завершение работы программы...");
            isRunning = false;
            break;
        default:
            Console.WriteLine("Ошибка: введите число от 1 до 5.");
            break;
    }
}

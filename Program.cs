class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("\nЗадание 1\n");
        Book book = new Book();
        book.title = "Мастер и Маргарита";
        book.author = "Михаил Булгаков";
        book.year = 1967;

        book.DisplayInfo();

        Console.WriteLine($"Название: {book.title}");
        Console.WriteLine($"Автор: {book.author}");
        Console.WriteLine($"Год: {book.year}");

        Console.WriteLine("\nЗадание 2\n");

        BankAccount account = new BankAccount();
        account.accountNumber = "123456789";

        account.Deposit(500);
        account.Withdraw(200);
        account.Withdraw(400);

        Console.WriteLine("\nЗадание 3\n");

        Point p1 = new Point();
        p1.X = 10;
        p1.Y = 20;
        Console.WriteLine("Точка p1:");
        p1.PrintCoordinates();

        Point p2;
        p2.X = 5;
        p2.Y = 8;
        Console.WriteLine("Точка p2:");
        p2.PrintCoordinates();

        p1.Move(5, -3);
        Console.WriteLine("Точка p1 после перемещения:");
        p1.PrintCoordinates();
    }
}
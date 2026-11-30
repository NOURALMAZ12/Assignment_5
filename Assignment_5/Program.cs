using System;

// ===================== Genre enum (Q4) =====================
// Declare an enum Genre { Fiction, NonFiction, Science }.
enum Genre
{
    Fiction,      // 0
    NonFiction,   // 1
    Science       // 2
}

class Book
{
    // Q1: private field, accessible ONLY inside the Book class
    private string password = "secret";

    // Q2: internal field, accessible anywhere inside the same project (assembly)
    internal int copiesInStock = 5;

    // Q3: public field, accessible from anywhere
    public string Title;

    // Q4: a Genre property
    public Genre Genre { get; set; }
}

class Program
{
    static void Main()
    {
        // ===================== Q1 =====================
        // Add a private string password = "secret"; field to a Book class.
        // Try to print it from Main (outside the class). What happens, and why?
        {
            Book book = new Book();
            // Console.WriteLine(book.password);
            // Answer: Compile-time error CS0122: 'Book.password' is inaccessible due to its protection level.
            // Why: private members can only be used inside the class that declares them.
            // (The line is commented out so the rest of the file can compile and run.)
        }

        // ===================== Q2 =====================
        // Add an internal int copiesInStock = 5; field to Book. Print it from Main.
        // Does it compile? Why?
        {
            Book book = new Book();
            Console.WriteLine(book.copiesInStock);   // 5
            // Answer: Yes, it compiles.
            // Why: internal means "accessible anywhere inside the same assembly (project)",
            // and Main and Book are in the same project.
        }

        // ===================== Q3 =====================
        // Add a public string Title; field to Book. Set it and print it from Main.
        {
            Book book = new Book();
            book.Title = "Clean Code";
            Console.WriteLine(book.Title);   // Clean Code
        }

        // ===================== Q4 =====================
        // Declare an enum Genre { Fiction, NonFiction, Science }. Add a Genre property to Book,
        // assign it Genre.Science, and print it.
        {
            Book book = new Book();
            book.Genre = Genre.Science;
            Console.WriteLine(book.Genre);   // Science
        }

        // ===================== Q5 =====================
        // Using the Genre enum above, print the underlying int value of
        // Genre.Fiction, Genre.NonFiction, and Genre.Science by casting each to int.
        {
            Console.WriteLine((int)Genre.Fiction);      // 0
            Console.WriteLine((int)Genre.NonFiction);   // 1
            Console.WriteLine((int)Genre.Science);      // 2
        }

        // ===================== Q6 =====================
        // Given int genreNumber = 1;, cast it into a Genre value and print the result.
        {
            int genreNumber = 1;
            Genre genre = (Genre)genreNumber;
            Console.WriteLine(genre);   // NonFiction
        }

        // ===================== Q7 =====================
        // Given Genre genre = Genre.Fiction;, convert it into a string using ToString()
        // and print it.
        {
            Genre genre = Genre.Fiction;
            string genreString = genre.ToString();
            Console.WriteLine(genreString);   // Fiction
        }

        // ===================== Q8 =====================
        // Given string genreText = "Science";, convert it into a Genre value using
        // Enum.Parse() and print the result.
        {
            string genreText = "Science";
            Genre genre = (Genre)Enum.Parse(typeof(Genre), genreText);
            Console.WriteLine(genre);   // Science
        }

        // ===================== Q9 =====================
        // Given string genreText = "Mystery"; (not a valid Genre value), use Enum.TryParse()
        // to attempt the conversion. Print "Unknown genre" if it fails.
        {
            string genreText = "Mystery";
            if (!Enum.TryParse(genreText, out Genre genre))
            {
                Console.WriteLine("Unknown genre");   // printed, because "Mystery" is not in the enum
            }
            else
            {
                Console.WriteLine(genre);
            }
        }
    }
}

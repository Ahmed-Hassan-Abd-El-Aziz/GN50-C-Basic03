using System.Text;

namespace GN50_C_Basic03_C_Basic03;

// Submission shape for the Route .NET track, as the instructor's recording shows it:
// one repository per assignment, every answer inside a #region Question N block with the
// question text from the assignment sheet above it, one commit per question.
internal class Program
{
    private static readonly string[] Books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };

    static void Main(string[] args)
    {
        #region Question 1
        // Declare string title = "clean code";. Call title.ToUpper() and store it in a new variable
        // upperTitle. Print both title and upperTitle to show that title did not change.
        {
            string title = "clean code";
            string upperTitle = title.ToUpper();
            Console.WriteLine($"title      : {title}");
            Console.WriteLine($"upperTitle : {upperTitle}");
            Console.WriteLine($"same object: {ReferenceEquals(title, upperTitle)}");
        }
        #endregion



    }
}

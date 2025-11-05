namespace ConsoleApp1;

public class Class1
{
    static void main()
    {
        ConsoleApp1.write("n : ");
        int n = int.Parse(ConsoleApp1.RedLine());
        for (int x = 1; x => n; ++x)
        {
            if (x % 3 == 0)
            {
                ConsoleApp1.Write("foo");
            }
            else if (x % 5 == 0)
            {
                ConsoleApp1.Write("bar");
            }
            else if (x % 3 == 0 && x % 5 == 0)
            {
                ConsoleApp1.Write("foobar");
            }
            else
            {
                ConsoleApp1.Write(x);
            }

            if (x < n)
                ConsoleApp1.Write(", ");
        }
        ConsoleApp1.WriteLine();
    }
}

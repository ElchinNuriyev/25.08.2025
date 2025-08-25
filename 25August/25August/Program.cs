using _25August.Models;

namespace _25August
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Pair<int, string> paircollection = new Pair<int, string>();
            paircollection.Add(new Pair<int, string>(1, "a"));
            paircollection.Add(new Pair<int, string>(2, "b"));
            paircollection.Add(new Pair<int, string>(1, "c"));

            paircollection.PrintAll();
        }
    }
}

namespace Student_Registry_Generic
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Registry<Student> registry = new Registry<Student>();
            registry.Add(new Student("Saba", 20, 3.45));
            registry.Add(new Student("Giorgi", 25, 3.31));
            registry.Add(new Student("Lasha", 23, 2.55));

            foreach (var t in registry.GetAll())
            {
                Console.WriteLine(t); 
            }

            try
            {
                // Intentionally wrong index — testing exception handling
                registry.GetByIndex(10);
            }
            
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            try
            {
                // Student doesn't exist in registry — should throw InvalidOperationException
                registry.Remove(new Student("Nobody", 0 , 0));
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}

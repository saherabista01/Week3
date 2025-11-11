using System;



    public class NullOperations
    {
        public void PerformNullChecks()
        {
            string username = null;

            string message = (username == null) ? "Username is not available" : username;
            Console.WriteLine(message);

            Console.WriteLine(username ?? "Username is not available (checked using ??)");

            username ??= "User";

            Console.WriteLine("Updated Username: " + username);
        }
    }

    public class class1
    {
        public static void Main(string[] args)
        {
            NullOperations n = new NullOperations();
            n.PerformNullChecks();
        }
    }


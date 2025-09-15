namespace CRUD
{
    internal class Program
    {
        static void Main(string[] args)
        
        
          {

            var user = new User();
            var users = new List<User>();
            while (true)
            {

                Console.WriteLine("===============================   ===============================");
                Console.WriteLine("options: ");
                Console.WriteLine("1. Create User");
                Console.WriteLine("2. Read User");
                Console.WriteLine("3. Update User");
                Console.WriteLine("4. Delete User");
                Console.WriteLine("5. Exit");

                Console.Write(" Enter your option: ");

                var i = Console.ReadLine();
               
                switch (i)
                {
                    case "1":
                        user.CreateUser(users);
                        break;
                    case "2":
                        Console.WriteLine("Enter User Id to Read: ");
                       // string readId = Console.ReadLine();
                        user.ReadUser(users);
                        break;
                    case "3":
                        Console.WriteLine("Enter User Id to Update: ");
                       // string updateId = Console.ReadLine();
                        user.UpdateUser(users );
                        break;
                    case "4":
                        Console.WriteLine("Enter User Id to Delete: ");
                        //string deleteId = Console.ReadLine();
                        user.DeleteUser(users);
                        break;

                     case "5":
                            Environment.Exit(0);
                            break;
                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
               
                //Console.ReadKey();
            }
        }
    }
}
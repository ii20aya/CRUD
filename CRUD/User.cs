using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRUD
{
    public class User
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Age { get; set; }

        public void CreateUser(List<User> users)
        {
            Console.WriteLine("===============================ADD User===============================");

            Console.WriteLine("Enter Your Id: ");
            string id = Console.ReadLine();

            Console.WriteLine("Enter Your Name: ");
            string name = Console.ReadLine();

            Console.WriteLine("Enter Your Email: ");
            string email = Console.ReadLine();

            Console.WriteLine("Enter Your Age: ");
            string age = Console.ReadLine();

            var newUser = new User
            {

                Id = id,
                Name = name,
                Email = email,
                Age = age
            };

            users.Add(newUser);

            Console.WriteLine("===============================Enterd INFO===============================");
            Console.WriteLine($"Id: {newUser.Id}");
            Console.WriteLine($"Name: {newUser.Name}");
            Console.WriteLine($"Email: {newUser.Email}");
            Console.WriteLine($"Age: {newUser.Age}");




        }

        //read specific user by id
        // search by id
        public void ReadUser(List<User> users)
        {
           string enteredid = Console.ReadLine();

            User foundeduser = users.FirstOrDefault(u => u.Id == enteredid); // lamda expression ? mean u is each user in the list

            if (foundeduser != null)
            {
                Console.WriteLine("===============================User INFO===============================");
                Console.WriteLine($"Id: {foundeduser.Id}");
                Console.WriteLine($"Name: {foundeduser.Name}");
                Console.WriteLine($"Email: {foundeduser.Email}");
                Console.WriteLine($"Age: {foundeduser.Age}");
            }
            else
            {
                Console.WriteLine("User not found.");
            }
        }

        // update user by id
        public void UpdateUser(List<User> users)
        {
            string enteredid = Console.ReadLine();
            var user = users.FirstOrDefault(u => u.Id == enteredid); // lamda expression ? mean u is each user in the list
            if (user != null)
            {
                Console.WriteLine("===============================Update User===============================");
                Console.WriteLine("Enter Your New Name: ");
                string name = Console.ReadLine();
                Console.WriteLine("Enter Your New Email: ");
                string email = Console.ReadLine();
                Console.WriteLine("Enter Your New Age: ");
                string age = Console.ReadLine();
                user.Name = name;
                user.Email = email;
                user.Age = age;
                Console.WriteLine("===============================Updated INFO===============================");
                Console.WriteLine($"Id: {user.Id}");
                Console.WriteLine($"Name: {user.Name}");
                Console.WriteLine($"Email: {user.Email}");
                Console.WriteLine($"Age: {user.Age}");
            }
            else
            {
                Console.WriteLine("User not found.");
            }
        }



        // delete user by id
        public void DeleteUser(List<User> users)
        {
            String  enteredid = Console.ReadLine();
            var user = users.FirstOrDefault(u => u.Id == enteredid); //first or default return the first match or null if not found , help to avoid exception
            if (user != null)
            {
                users.Remove(user);
                Console.WriteLine("User deleted successfully.");
            }
            else
            {
                Console.WriteLine("User not found.");
            }


        }
    }
}

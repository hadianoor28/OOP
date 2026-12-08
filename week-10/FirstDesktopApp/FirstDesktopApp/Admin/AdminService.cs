using System;

namespace DMS.Admin
{
    public class AdminService
    {
        public AdminRepository repository;

        // Constructor
        public AdminService()
        {
            repository = new AdminRepository();
        }

        // Check Username
        public bool CheckUsername(string username)
        {
            if (username == null || username == "")
            {
                Console.WriteLine("Username cannot be empty!");
                return false;
            }

            return true;
        }

        // Check Password
        public bool CheckPassword(string password)
        {
            if (password == null || password == "")
            {
                Console.WriteLine("Password cannot be empty!");
                return false;
            }

            if (password.Length < 6 || password.Length > 30)
            {
                Console.WriteLine("Password must be 6-30 characters!");
                return false;
            }

            return true;
        }

        // Register Admin
        public bool RegisterAdmin(string username, string password)
        {
            if (repository.AdminExists())
            {
                Console.WriteLine("Admin is already registered!");
                return false;
            }

            if (CheckUsername(username) == false)
            {
                return false;
            }

            if (CheckPassword(password) == false)
            {
                return false;
            }

            AdminModel admin = new AdminModel(username, password);

            return repository.SaveAdmin(admin);
        }

        // Admin Login
        public bool Login(string username, string password)
        {
            AdminModel admin = repository.GetAdmin();

            if (admin == null)
            {
                Console.WriteLine("No admin registered yet!");
                return false;
            }

            if (admin.Username == username && admin.Password == password)
            {
                return true;
            }
            else
            {
                Console.WriteLine("Incorrect username or password!");
                return false;
            }
        }
    }
}
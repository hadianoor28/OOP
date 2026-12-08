using System;
using System.Collections.Generic;

namespace DMS.Donor
{
    public class DonorService
    {
        public DonorRepository repository;

        // Constructor
        public DonorService()
        {
            repository = new DonorRepository();
        }

        // Check Donor Name
        public bool CheckName(string name)
        {
            if (name == null || name == "")
            {
                Console.WriteLine("Please enter your name.");
                return false;
            }

            return true;
        }

        // Check Contact Number
        public bool CheckContact(string contact)
        {
            if (contact == null || contact == "")
            {
                Console.WriteLine("Please enter your contact number.");
                return false;
            }

            if (contact.Length != 11)
            {
                Console.WriteLine("Contact number must contain 11 characters.");
                return false;
            }

            return true;
        }

        // Check Blood Group
        public bool CheckBloodGroup(string blood)
        {
            if (blood == "A+" || blood == "A-" ||blood == "B+" || blood == "B-" ||blood == "AB+" || blood == "AB-" ||blood == "O+" || blood == "O-")
            {
                return true;
            }

            Console.WriteLine("Please select a valid blood group.");
            return false;
        }

        // Check Password
        public bool CheckPassword(string password)
        {
            if (password == null || password == "")
            {
                Console.WriteLine("Please enter your password.");
                return false;
            }

            if (password.Length < 6 || password.Length > 30)
            {
                Console.WriteLine("Password must be between 6 and 30 characters.");
                return false;
            }

            return true;
        }

        // Check All Donor Information
        public bool CheckDonorData(string name, int age,string blood, string contact)
        {
            if (CheckName(name) == false)
            {
                return false;
            }

            if (CheckBloodGroup(blood) == false)
            {
                return false;
            }

            if (CheckContact(contact) == false)
            {
                return false;
            }

            return true;
        }

        // Register New Donor
        public bool RegisterDonor(string name, int age,string blood, string contact,string password)
        {
            if (CheckDonorData(name, age, blood, contact) == false)
            {
                return false;
            }

            if (CheckPassword(password) == false)
            {
                return false;
            }

            if (repository.ContactExists(contact, 0))
            {
                Console.WriteLine("This contact number is already registered.");
                return false;
            }

            DonorModel donor = new DonorModel(0, name, age, blood, contact, password);

            return repository.AddDonor(donor);
        }

        // Donor Login
        public DonorModel Login(string contact, string password)
        {
            DonorModel donor = repository.Login(contact, password);

            if (donor == null)
            {
                Console.WriteLine("Incorrect contact number or password.");
            }

            return donor;
        }

        // View All Donors
        public List<DonorModel> GetAllDonors()
        {
            return repository.GetAllDonors();
        }

        // Search Donor By ID
        public DonorModel SearchDonor(int id)
        {
            return repository.SearchDonor(id);
        }

        // Update Donor
        public bool UpdateDonor(int id, string name, int age,string blood, string contact)
        {
            DonorModel donor = SearchDonor(id);

            if (donor == null)
            {
                Console.WriteLine("Donor not found. Please enter a valid ID.");
                return false;
            }

            if (CheckDonorData(name, age, blood, contact) == false)
            {
                return false;
            }

            if (repository.ContactExists(contact, id))
            {
                Console.WriteLine("This contact number belongs to another donor.");
                return false;
            }

            donor.Name = name;
            donor.Age = age;
            donor.BloodGroup = blood;
            donor.Contact = contact;

            return repository.UpdateDonor(donor);
        }

        // Delete Donor
        public bool DeleteDonor(int id)
        {
            bool result = repository.DeleteDonor(id);

            if (result == false)
            {
                Console.WriteLine("Unable to delete donor.");
            }

            return result;
        }

        // Sort Donors By Age
        public List<DonorModel> SortDonorsByAge()
        {
            return repository.SortDonorsByAge();
        }

        // Filter Donors
        public List<DonorModel> Filter(int choice, string word,int min, int max, string bloodgroup)
        {
            return repository.Filter(choice, word, min, max, bloodgroup);
        }
    }
}
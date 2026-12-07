using System;
using System.Collections.Generic;
using System.Text;

namespace Route_course
{
    internal class Driver
    {
        private string name;
        private string phoneNumber;

        public string Name
        {
            get { return name; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    name = value;
            }
        }

        public string PhoneNumber
        {
            get { return phoneNumber; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    phoneNumber = value;
            }
        }

        public Driver(string name, string phoneNumber)
        {
            this.name = "Unknown";
            this.phoneNumber = "Unknown";

            Name = name;
            PhoneNumber = phoneNumber;
        }

        public void PrintDriverInfo()
        {
            Console.WriteLine($"Driver: {Name} | Phone: {PhoneNumber}");
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

  using System;

    namespace Assignment_4
    {
        public enum Genre { Fiction, NonFiction, Science }

        // Kept from the supplied Assignment 04 files so existing Book examples remain available.
        public class Book
        {
            private string password = "secret";
            internal int copiesInStock = 5;
            public string Title;
            public Genre Genre { get; set; }
        }

        public sealed class DeliveryAddress
        {
            public string City { get; set; }

            public DeliveryAddress(string city)
            {
                City = city;
            }
        }

        public static class DeliveryUtilities
        {
            public static void PrintSeparator()
            {
                Console.WriteLine("------------------------------------------");
            }

            public static void PrintSystemTitle()
            {
                Console.WriteLine("Smart Delivery Management System");
            }
        }
    }



using System;
using EKontakt.Models;
using EKontakt.Services;

namespace EKontakt.Tests
{
    internal static class Program
    {
        private static void Check(bool condition, string name)
        {
            if (!condition) throw new Exception("FAIL: " + name);
            Console.WriteLine("PASS: " + name);
        }

        private static Contact Example()
        {
            return new Contact { FirstName = "Demo", LastName = "Contact", Phone = "+381 60 000 0000", Address = "Test address", Gender = "", CategoryId = 1 };
        }

        private static int Main()
        {
            try
            {
                Check(ContactValidator.Validate(Example()) == null, "valid contact");
                Check(ContactValidator.Validate(null) != null, "missing contact");
                var contact = Example(); contact.FirstName = " ";
                Check(ContactValidator.Validate(contact) != null, "blank first name");
                contact = Example(); contact.LastName = new string('x', 101);
                Check(ContactValidator.Validate(contact) != null, "overlong last name");
                contact = Example(); contact.Phone = "abc";
                Check(ContactValidator.Validate(contact) != null, "invalid phone");
                contact = Example(); contact.Phone = new string('1', 33);
                Check(ContactValidator.Validate(contact) != null, "overlong phone");
                contact = Example(); contact.CategoryId = 0;
                Check(ContactValidator.Validate(contact) != null, "category required");
                contact = Example(); contact.Address = new string('x', 256);
                Check(ContactValidator.Validate(contact) != null, "overlong address");
                contact = Example(); contact.Gender = "other input";
                Check(ContactValidator.Validate(contact) != null, "invalid gender option");
                Check(SearchPattern.Contains("  Demo ") == "%Demo%", "trim search term");
                Check(SearchPattern.Contains("%_[~") == "%~%~_~[~~%", "escape SQL LIKE wildcards");
                Check(SearchPattern.Contains("O'Neil") == "%O'Neil%", "apostrophe retained for parameter binding");
                Check(SearchPattern.Contains(null) == "%%", "empty search term");
                Console.WriteLine("All checks passed.");
                return 0;
            }
            catch (Exception e) { Console.Error.WriteLine(e.Message); return 1; }
        }
    }
}

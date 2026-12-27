using System;
using System.Text.RegularExpressions;
using EKontakt.Models;

namespace EKontakt.Services
{
    public static class ContactValidator
    {
        public static string Validate(Contact contact)
        {
            if (contact == null) return "Kontakt nije izabran.";
            if (string.IsNullOrWhiteSpace(contact.FirstName) || contact.FirstName.Length > 100)
                return "Unesite ime (najviše 100 karaktera).";
            if (string.IsNullOrWhiteSpace(contact.LastName) || contact.LastName.Length > 100)
                return "Unesite prezime (najviše 100 karaktera).";
            if (string.IsNullOrWhiteSpace(contact.Phone) || contact.Phone.Length > 32 ||
                !Regex.IsMatch(contact.Phone, @"\d") || !Regex.IsMatch(contact.Phone, @"^[+\d\s().-]+$"))
                return "Unesite ispravan broj telefona (najviše 32 karaktera).";
            if ((contact.Address ?? "").Length > 255) return "Adresa ne sme biti duža od 255 karaktera.";
            if (!string.IsNullOrEmpty(contact.Gender) && contact.Gender != "Muško" && contact.Gender != "Žensko")
                return "Izaberite pol iz liste.";
            if (contact.CategoryId <= 0) return "Izaberite kategoriju kontakta.";
            return null;
        }
    }
}

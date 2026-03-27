using System;

namespace RefactorizacionEjemplos
{
    class Ejercicio2
    {
        public static void Run()
        {
            // ================= PRUEBA VERSION ORIGINAL (ANTES)

            UserOld userOld = new UserOld();

            userOld.Name = "Carlos";
            userOld.Email = "carlos@gmail.com";
            userOld.City = "Cali";
            userOld.Country = "Valle Del Cauaca";

            Console.WriteLine("Version sin Extract Class: " + userOld.GetFullAddress());


            // ================= PRUEBA VERSION REFACTORIZADA (DESPUES)

            User user = new User("andru", "andriu@gmail.com");

            user.Address = new Address("Medellin", "Colombia");

            Console.WriteLine("Version con Extract Class: " + user.Address.GetFullAddress());
        }
    }


    // ================= VERSION ORIGINAL (ANTES)

    // PROBLEMA:
    // La clase UserOld contiene demasiadas responsabilidades:
    // maneja datos personales y también la dirección.
    // Esto dificulta mantenimiento y reutilización.

    class UserOld
    {
        public string Name;
        public string Email;
        public string City;
        public string Country;

        public string GetFullAddress()
        {
            return City + ", " + Country;
        }
    }


    // ================= VERSION REFACTORIZADA (DESPUES)

    // SOLUCION:
    // Se separa la dirección en la clase Address.
    // Ahora cada clase tiene una única responsabilidad.

    class Address
    {
        public string City;
        public string Country;

        public Address(string city, string country)
        {
            City = city;
            Country = country;
        }

        public string GetFullAddress()
        {
            return City + ", " + Country;
        }
    }

    class User
    {
        public string Name;
        public string Email;
        public Address Address;

        public User(string name, string email)
        {
            Name = name;
            Email = email;
        }
    }
}


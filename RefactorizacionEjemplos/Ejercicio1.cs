using System;

namespace RefactorizacionEjemplos
{
    // ================= VERSION ORIGINAL (ANTES)

    class EmployeeOld
    {
        public string Type;

        public double CalculateBonus()
        {
            // PROBLEMA:
            // El uso de múltiples condicionales hace el código difícil de mantener

            if (Type == "Manager")
                return 1000;

            else if (Type == "Developer")
                return 500;

            else
                return 200;
        }
    }


    // ================= VERSION REFACTORIZADA (DESPUES)

    abstract class Employee
    {
        // SOLUCIÓN:
        // Se usa polimorfismo para que cada tipo de empleado tenga su propia lógica

        public abstract double CalculateBonus();
    }


    class Manager : Employee
    {
        public override double CalculateBonus()
        {
            return 1000;
        }
    }


    class Developer : Employee
    {
        public override double CalculateBonus()
        {
            return 500;
        }
    }


    class Intern : Employee
    {
        public override double CalculateBonus()
        {
            return 200;
        }
    }


    // ================= CLASE PRINCIPAL DEL EJERCICIO (AL FINAL COMO QUIERES)

    internal class Ejercicio1
    {
        public static void Run()
        {
            // PRUEBA VERSION REFACTORIZADA

            Employee empNew = new Developer();

            Console.WriteLine("Version con Polimorfismo: " + empNew.CalculateBonus());


            // PRUEBA VERSION ANTIGUA

            EmployeeOld empOld = new EmployeeOld();
            empOld.Type = "Developer";

            Console.WriteLine("Version con IF: " + empOld.CalculateBonus());
        }
    }
}
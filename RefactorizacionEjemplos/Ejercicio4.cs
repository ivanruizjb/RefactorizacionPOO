 using System;

    namespace RefactorizacionEjemplos
    {
        class Ejercicio4
        {
            public static void Run()
            {
                // ================= PRUEBA VERSION ORIGINAL (ANTES)

                OrderOldMove orderOld = new OrderOldMove();

                orderOld.Customer = new Customer("Laura");

                Console.WriteLine("Version sin Move Method: " + orderOld.GetCustomerName());


                // ================= PRUEBA VERSION REFACTORIZADA (DESPUES)

                Customer customer = new Customer("Laura");

                Console.WriteLine("Version con Move Method: " + customer.GetCustomerName());
            }
        }


        // ================= VERSION ORIGINAL (ANTES)

        // PROBLEMA:
        // El método GetCustomerName() estaba en la clase OrderOldMove,
        // aunque realmente utiliza datos propios de la clase Customer.
        // Esto reduce la cohesión porque el método está en la clase incorrecta.

        class OrderOldMove
        {
            public Customer Customer;

            public string GetCustomerName()
            {
                return Customer.Name;
            }
        }


        // ================= VERSION REFACTORIZADA (DESPUES)

        // SOLUCION:
        // El método se mueve a la clase Customer, que es donde pertenece.
        // Esto mejora la organización del código y respeta el principio
        // de responsabilidad única.

        class Customer
        {
            public string Name;

            public Customer(string name)
            {
                Name = name;
            }

            public string GetCustomerName()
            {
                return Name;
            }
        }
    }

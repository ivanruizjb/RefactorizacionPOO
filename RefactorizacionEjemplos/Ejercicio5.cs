namespace RefactorizacionEjemplos
{
    
        class Ejercicio5
        {
            public static void Run()
            {
                // ================= PRUEBA VERSION ORIGINAL (ANTES)

                OrderOldQuery orderOld = new OrderOldQuery();

                double totalOld = orderOld.CalculateTotal(200, 3);

                Console.WriteLine("Version sin Replace Temp with Query: " + totalOld);


                // ================= PRUEBA VERSION REFACTORIZADA (DESPUES)

                OrderQuery orderNew = new OrderQuery();

                double totalNew = orderNew.CalculateTotal(200, 3);

                Console.WriteLine("Version con Replace Temp with Query: " + totalNew);
            }
        }


        // ================= VERSION ORIGINAL (ANTES)

        // PROBLEMA:
        // Se usa una variable temporal (basePrice) que solo sirve dentro del método.
        // Esto dificulta reutilizar el cálculo en otras partes del programa.

        class OrderOldQuery
        {
            public double CalculateTotal(double price, int quantity)
            {
                double basePrice = price * quantity;

                return basePrice * 0.9;
            }
        }


        // ================= VERSION REFACTORIZADA (DESPUES)

        // SOLUCION:
        // Se reemplaza la variable temporal por un método llamado BasePrice().
        // Esto permite reutilizar el cálculo y mejora la claridad del código.

        class OrderQuery
        {
            public double CalculateTotal(double price, int quantity)
            {
                return BasePrice(price, quantity) * 0.9;
            }

            private double BasePrice(double price, int quantity)
            {
                return price * quantity;
            }
        }
    }

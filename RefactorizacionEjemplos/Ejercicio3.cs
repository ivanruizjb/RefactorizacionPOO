using System;

namespace RefactorizacionEjemplos
{
    class Ejercicio3
    {
        public static void Run()
        {
            // ================= PRUEBA VERSION ORIGINAL (ANTES)

            OrderOld orderOld = new OrderOld();

            double totalOld = orderOld.CalculateTotal(100, 2, 19);

            Console.WriteLine("Version sin Introduce Parameter Object: " + totalOld);


            // ================= PRUEBA VERSION REFACTORIZADA (DESPUES)

            OrderData data = new OrderData(100, 2, 19);

            Order order = new Order();

            double totalNew = order.CalculateTotal(data);

            Console.WriteLine("Version con Introduce Parameter Object: " + totalNew);
        }
    }


    // ================= VERSION ORIGINAL (ANTES)

    // PROBLEMA:
    // El método recibe varios parámetros separados (price, quantity, tax),
    // lo que puede dificultar la lectura del código y aumentar errores
    // al enviar valores incorrectos o en orden equivocado.

    class OrderOld
    {
        public double CalculateTotal(double price, int quantity, double tax)
        {
            return price * quantity + tax;
        }
    }


    // ================= VERSION REFACTORIZADA (DESPUES)

    // SOLUCION:
    // Se agrupan los parámetros en una sola clase llamada OrderData.
    // Esto mejora la organización del código y facilita su mantenimiento.

    class OrderData
    {
        public double Price;
        public int Quantity;
        public double Tax;

        public OrderData(double price, int quantity, double tax)
        {
            Price = price;
            Quantity = quantity;
            Tax = tax;
        }
    }

    class Order
    {
        public double CalculateTotal(OrderData data)
        {
            return data.Price * data.Quantity + data.Tax;
        }
    }
}
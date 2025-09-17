using System;

namespace OperadoresLogicos {

    class Program {


        static void Main(string[] args)
        {
            int Edad = 61;

            //TODO Vamos a trabajar con el Operador Logico Negación

            if (Edad < 18) {
                Console.WriteLine("La persona es mayor de edad");
            
            }
            //TODO Vamos a trabajar con el Operador Logico Y
            if (Edad >= 18 && Edad<=30) {
                Console.WriteLine("La persona está en el rango de 18 a 30");
            
            }

            //TODO Vamos a trabajar con el Operador Logico O
            if (Edad < 18 || Edad > 60)
            {
                Console.WriteLine("La persona tiene descuento especial");

            }

            Console.ReadKey();

        }
    
    }


}
using System;

//class Program
//{
//    static void Main()
//    {
//        Console.Write("Ingrese la altura del árbol: ");
//        int altura = int.Parse(Console.ReadLine());
//        for (int i = 0; i < altura; i++)
//        {
//            // Imprimir espacios
//            for (int j = 0; j < altura - i - 1; j++)
//            {
//                Console.Write(" ");
//            }
//            // Imprimir asteriscos
//            for (int k = 0; k < (2 * i + 1); k++)
//            {
//                Console.Write("*");
//            }
//            Console.WriteLine();
//        }
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Console.Write("Ingresa el número de niveles del árbol: ");
//        int niveles = int.Parse(Console.ReadLine());

//        for (int nivel = 1; nivel <= niveles; nivel++)
//        {
//            int espacios = niveles - nivel;
//            int asteriscos = (2 * nivel) - 1;

//            Console.Write(new string(' ', espacios));
//            Console.WriteLine(new string('*', asteriscos));
//        }

//        Console.ReadKey();
//    }
//}

//Ejercicio 1

//Pide un número al usuario e indica si es positivo, negativo o cero.

//Ejercicio 2

//Pide dos números y muestra cuál es el mayor.

//Ejercicio 3

//Pide la edad del usuario y muestra:

//"Eres menor"

//"Eres adulto"

//"Eres adulto mayor"(65 +)

//Ejercicio 4

//Pide un número y determina si es par o impar.

//Ejercicio 5

//Pide una contraseña al usuario y valida si coincide con "1234abcd".

class Program
{
    static void Main()
    {
        //Ejercicio 1
        //Console.Write("Ingresa un numero: ");
        //int numero = int.Parse(Console.ReadLine());
        //if (numero == 0)
        //{
        //    Console.WriteLine("El numero es cero");
        //}
        //else if (numero > 0)
        //{
        //    Console.WriteLine("El numero es positivo");
        //}
        //else
        //{
        //    Console.WriteLine("El numero es negativo");
        //}
        //Ejercicio 2
        //Console.Write("Ingresa un numero: ");
        //int numero1 = int.Parse(Console.ReadLine());
        //Console.Write("Ingresa otro numero: ");
        //int numero2 = int.Parse(Console.ReadLine());
        //if (numero1 > numero2)
        //{
        //    Console.WriteLine("El numero mayor es: " + numero1);
        //}
        //else if (numero2 > numero1)
        //{
        //    Console.WriteLine("El numero mayor es: " + numero2);
        //}
        //else
        //{
        //    Console.WriteLine("Los numeros son iguales");
        //}
        //Ejercicio 3
        //Console.Write("Ingresa tu edad: ");
        //int edad = int.Parse(Console.ReadLine());
        //if (edad < 18)
        //{
        //    Console.WriteLine("Eres menor");
        //}
        //else if (edad >= 18 && edad < 65)
        //{
        //    Console.WriteLine("Eres adulto");
        //}
        //else
        //{
        //    Console.WriteLine("Eres adulto mayor");
        //}
        //Ejercicio 4
        //Console.Write("Ingresa un numero: ");
        //int numero = int.Parse(Console.ReadLine());
        //if (numero % 2 == 0)
        //{
        //    Console.WriteLine("El numero es par");
        //}
        //else
        //{
        //    Console.WriteLine("El numero es impar");
        //}
        //Ejercicio 5
        string contraseñaCorrecta = "1234abcd";
        Console.Write("Ingresa la contraseña: ");
        string contraseñaUsuario = Console.ReadLine();
        if (contraseñaUsuario == contraseñaCorrecta)
        {
            Console.WriteLine("Contraseña correcta");
        }
        else
        {
            Console.WriteLine("Contraseña incorrecta");
        }
    }
}
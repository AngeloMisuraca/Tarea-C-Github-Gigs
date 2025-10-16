
// internal class Program                           //Ejercicio 1 de Github Gist
// {
//     private static void Main(string[] args)
//     {

//         int numero;

//         Console.WriteLine("Dame un numero entero");
//         numero = Convert.ToInt32(Console.ReadLine());

//         if (numero <0)
//         {
//             Console.WriteLine("El número es negativo");
//         }

//         else if (numero == 0)
//         {
//             Console.WriteLine("El número es 0");
//         }

//         else if (numero >=1)
//         {
//             Console.WriteLine("El número es positivo");
//         }
//     }
// }


// internal class Program
// {
//     private static void Main(string[] args)              //Ejercicio 2 de Github Gist
//     {

//         int numeroA = 0;
//         int numeroB = 0;

//         Console.WriteLine("Dame un primer número");
//         numeroA = Convert.ToInt32(Console.ReadLine());

//         Console.WriteLine("Dame un segundo número");
//         numeroB = Convert.ToInt32(Console.ReadLine());


//         if (numeroA == numeroB)
//         {
//             Console.WriteLine("Ambos números son iguales");
//         }

//         else if (numeroA > numeroB)
//         {
//             Console.WriteLine("El primer número es el mayor");
//         }

//         else if (numeroA < numeroB)
//         {
//             Console.WriteLine("El segundo número es el mayor");
//         }
//     }
// }

// internal class Program
// {
//     private static void Main(string[] args)       //ejercicio 3 de Github Gigs
//     {

//         int edad;

//         Console.WriteLine("¿Cual es tu edad?");
//         edad = Convert.ToInt32(Console.ReadLine());

//         if (edad <= 12)
//         {
//             Console.WriteLine("niño");
//         }

//         else if ((edad >= 13) && (edad <= 17))
//         {
//             Console.WriteLine("Adolescente");
//         }

//         else if ((edad >= 18) && (edad <= 64))
//         {
//             Console.WriteLine("Adulto");
//         }

//         else if (edad >= 65)
//         {
//             Console.WriteLine("Mayor");
//         }
//     }
// }


// internal class Program
// {
//     private static void Main(string[] args)        //ejercicio 4  de Github Gigs
//     {

//         int usuario;
//         int contraseña;
        

//         Console.WriteLine("Introduce usuario");
//         usuario = Convert.ToInt32(Console.ReadLine());

//         Console.WriteLine("Introduce tu contraseña");
//         contraseña = Convert.ToInt32(Console.ReadLine());


//         if (usuario != 1)
//         {
//             Console.WriteLine("Usuario no reconocido");
//         }

//         else if (contraseña != 1234)
//         {
//             Console.WriteLine("Contraseña incorrecta");
//         }

//         else if ((usuario == 1) && (contraseña == 1234))
//         {
//             Console.WriteLine("Acceso permitido"); 

//         }
//     }
// }


// internal class Program
// {
//     private static void Main(string[] args)            //ejercicio de 5 Github Gigs
//     {

//         int año;

//         Console.WriteLine("¿Que año es?");
//         año = Convert.ToInt32(Console.ReadLine());

//         string resultado = (año % 400 == 0) ? "bisiesto" : "No bisiesto";
        
//         Console.WriteLine("El año es " + resultado);
//     }
// }
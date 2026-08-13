using System;

/*
 * 20 EJERCICIOS DE ESTRUCTURAS DE CONTROL EN C# (if / else / switch)
 * Cada ejercicio esta en su propio metodo. El menu permite correrlos uno por uno.
 */

class Program
{
    static void Main()
    {
        bool salir = false;

        while (!salir)
        {
            Console.WriteLine("\n========= MENU (20 EJERCICIOS) =========");
            Console.WriteLine("1. Positivo, negativo o cero    11. Calculo de impuestos");
            Console.WriteLine("2. Par o impar                  12. Clasificacion de numeros");
            Console.WriteLine("3. Mayor de edad                13. Ano bisiesto");
            Console.WriteLine("4. Multiplo de 5                14. Calificacion a letra");
            Console.WriteLine("5. Descuento por edad           15. Puede formar triangulo");
            Console.WriteLine("6. Calificacion aprobatoria     16. Descuento por precio");
            Console.WriteLine("7. Dia de la semana             17. Tipo de triangulo");
            Console.WriteLine("8. Mayor entre dos              18. Evaluacion de temperatura");
            Console.WriteLine("9. Mayor entre tres             19. Hora a turno");
            Console.WriteLine("10. Clasificacion de angulos    20. Clasificacion de IMC");
            Console.WriteLine("0. Salir");
            Console.Write("Elige una opcion: ");

            string op = Console.ReadLine();
            Console.WriteLine();

            switch (op)
            {
                case "1": Ej1(); break;
                case "2": Ej2(); break;
                case "3": Ej3(); break;
                case "4": Ej4(); break;
                case "5": Ej5(); break;
                case "6": Ej6(); break;
                case "7": Ej7(); break;
                case "8": Ej8(); break;
                case "9": Ej9(); break;
                case "10": Ej10(); break;
                case "11": Ej11(); break;
                case "12": Ej12(); break;
                case "13": Ej13(); break;
                case "14": Ej14(); break;
                case "15": Ej15(); break;
                case "16": Ej16(); break;
                case "17": Ej17(); break;
                case "18": Ej18(); break;
                case "19": Ej19(); break;
                case "20": Ej20(); break;
                case "0": salir = true; break;
                default: Console.WriteLine("Opcion no valida."); break;
            }
        }
        Console.WriteLine("Programa finalizado.");
    }

    // 1. Positivo, negativo o cero
    static void Ej1()
    {
        Console.Write("Ingrese un numero: ");
        double n = double.Parse(Console.ReadLine());

        if (n > 0)
            Console.WriteLine("El numero es Positivo.");
        else if (n < 0)
            Console.WriteLine("El numero es Negativo.");
        else
            Console.WriteLine("El numero es Cero.");
    }

    // 2. Par o impar
    static void Ej2()
    {
        Console.Write("Ingrese un numero entero: ");
        int n = int.Parse(Console.ReadLine());

        if (n % 2 == 0)
            Console.WriteLine("El numero es Par.");
        else
            Console.WriteLine("El numero es Impar.");
    }

    // 3. Mayor de edad
    static void Ej3()
    {
        Console.Write("Ingrese la edad: ");
        int edad = int.Parse(Console.ReadLine());

        if (edad >= 18)
            Console.WriteLine("Es mayor de edad.");
        else
            Console.WriteLine("Es menor de edad.");
    }

    // 4. Multiplo de 5
    static void Ej4()
    {
        Console.Write("Ingrese un numero: ");
        int n = int.Parse(Console.ReadLine());

        if (n % 5 == 0)
            Console.WriteLine("El numero SI es multiplo de 5.");
        else
            Console.WriteLine("El numero NO es multiplo de 5.");
    }

    // 5. Descuento por edad (mayores de 60 -> 50%)
    static void Ej5()
    {
        Console.Write("Ingrese la edad: ");
        int edad = int.Parse(Console.ReadLine());

        if (edad >= 60)
            Console.WriteLine("Aplica para el descuento del 50%.");
        else
            Console.WriteLine("No aplica para el descuento.");
    }

    // 6. Calificacion aprobatoria (minimo 60)
    static void Ej6()
    {
        Console.Write("Ingrese la calificacion (0-100): ");
        double nota = double.Parse(Console.ReadLine());

        if (nota >= 60)
            Console.WriteLine("Aprobado.");
        else
            Console.WriteLine("Reprobado.");
    }

    // 7. Dia de la semana (1-7)
    static void Ej7()
    {
        Console.Write("Ingrese un numero del 1 al 7: ");
        int dia = int.Parse(Console.ReadLine());

        switch (dia)
        {
            case 1: Console.WriteLine("Lunes"); break;
            case 2: Console.WriteLine("Martes"); break;
            case 3: Console.WriteLine("Miercoles"); break;
            case 4: Console.WriteLine("Jueves"); break;
            case 5: Console.WriteLine("Viernes"); break;
            case 6: Console.WriteLine("Sabado"); break;
            case 7: Console.WriteLine("Domingo"); break;
            default: Console.WriteLine("Numero fuera de rango (1-7)."); break;
        }
    }

    // 8. Mayor entre dos
    static void Ej8()
    {
        Console.Write("Ingrese el primer numero: ");
        double a = double.Parse(Console.ReadLine());
        Console.Write("Ingrese el segundo numero: ");
        double b = double.Parse(Console.ReadLine());

        if (a > b)
            Console.WriteLine("El mayor es: " + a);
        else if (b > a)
            Console.WriteLine("El mayor es: " + b);
        else
            Console.WriteLine("Los numeros son iguales.");
    }

    // 9. Mayor entre tres
    static void Ej9()
    {
        Console.Write("Numero 1: ");
        double a = double.Parse(Console.ReadLine());
        Console.Write("Numero 2: ");
        double b = double.Parse(Console.ReadLine());
        Console.Write("Numero 3: ");
        double c = double.Parse(Console.ReadLine());

        double mayor = a;
        if (b > mayor) mayor = b;
        if (c > mayor) mayor = c;

        Console.WriteLine("El mayor es: " + mayor);
    }

    // 10. Clasificacion de angulos
    static void Ej10()
    {
        Console.Write("Ingrese el angulo en grados: ");
        double ang = double.Parse(Console.ReadLine());

        if (ang < 90)
            Console.WriteLine("Angulo Agudo.");
        else if (ang == 90)
            Console.WriteLine("Angulo Recto.");
        else if (ang < 180)
            Console.WriteLine("Angulo Obtuso.");
        else if (ang == 180)
            Console.WriteLine("Angulo Llano.");
        else
            Console.WriteLine("Angulo mayor a 180 grados.");
    }

    // 11. Calculo de impuestos
    static void Ej11()
    {
        Console.Write("Ingrese su salario mensual: ");
        double salario = double.Parse(Console.ReadLine());
        double impuesto;

        if (salario < 10000)
            impuesto = 0;
        else if (salario <= 30000)
            impuesto = salario * 0.10;
        else
            impuesto = salario * 0.20;

        Console.WriteLine("Impuesto a pagar: " + impuesto);
        Console.WriteLine("Salario neto: " + (salario - impuesto));
    }

    // 12. Clasificacion de numeros
    static void Ej12()
    {
        Console.Write("Numero 1: ");
        double a = double.Parse(Console.ReadLine());
        Console.Write("Numero 2: ");
        double b = double.Parse(Console.ReadLine());
        Console.Write("Numero 3: ");
        double c = double.Parse(Console.ReadLine());

        if (a == 0 || b == 0 || c == 0)
            Console.WriteLine("Hay ceros.");
        else if (a > 0 && b > 0 && c > 0)
            Console.WriteLine("Todos son positivos.");
        else if (a < 0 && b < 0 && c < 0)
            Console.WriteLine("Todos son negativos.");
        else
            Console.WriteLine("Son mixtos (positivos y negativos).");
    }

    // 13. Ano bisiesto
    static void Ej13()
    {
        Console.Write("Ingrese un ano: ");
        int anio = int.Parse(Console.ReadLine());

        if ((anio % 4 == 0 && anio % 100 != 0) || anio % 400 == 0)
            Console.WriteLine("El ano es Bisiesto.");
        else
            Console.WriteLine("El ano NO es Bisiesto.");
    }

    // 14. Conversion de calificaciones a letra
    static void Ej14()
    {
        Console.Write("Ingrese la calificacion (0-100): ");
        double nota = double.Parse(Console.ReadLine());

        if (nota >= 90)
            Console.WriteLine("Letra: A");
        else if (nota >= 80)
            Console.WriteLine("Letra: B");
        else if (nota >= 70)
            Console.WriteLine("Letra: C");
        else if (nota >= 60)
            Console.WriteLine("Letra: D");
        else
            Console.WriteLine("Letra: F");
    }

    // 15. Puede formar un triangulo
    static void Ej15()
    {
        Console.Write("Lado 1: ");
        double a = double.Parse(Console.ReadLine());
        Console.Write("Lado 2: ");
        double b = double.Parse(Console.ReadLine());
        Console.Write("Lado 3: ");
        double c = double.Parse(Console.ReadLine());

        // La suma de dos lados debe ser mayor que el tercero
        if (a + b > c && a + c > b && b + c > a)
            Console.WriteLine("SI pueden formar un triangulo.");
        else
            Console.WriteLine("NO pueden formar un triangulo.");
    }

    // 16. Calculadora de descuentos por precio
    static void Ej16()
    {
        Console.Write("Ingrese el precio del producto: ");
        double precio = double.Parse(Console.ReadLine());
        double descuento;

        if (precio < 50)
            descuento = 0;
        else if (precio <= 100)
            descuento = precio * 0.05;
        else
            descuento = precio * 0.10;

        Console.WriteLine("Descuento: " + descuento);
        Console.WriteLine("Precio final: " + (precio - descuento));
    }

    // 17. Tipo de triangulo
    static void Ej17()
    {
        Console.Write("Lado 1: ");
        double a = double.Parse(Console.ReadLine());
        Console.Write("Lado 2: ");
        double b = double.Parse(Console.ReadLine());
        Console.Write("Lado 3: ");
        double c = double.Parse(Console.ReadLine());

        if (a == b && b == c)
            Console.WriteLine("Triangulo Equilatero (3 lados iguales).");
        else if (a == b || b == c || a == c)
            Console.WriteLine("Triangulo Isosceles (2 lados iguales).");
        else
            Console.WriteLine("Triangulo Escaleno (todos distintos).");
    }

    // 18. Evaluacion de temperatura
    static void Ej18()
    {
        Console.Write("Ingrese la temperatura en grados Celsius: ");
        double temp = double.Parse(Console.ReadLine());

        if (temp < 0)
            Console.WriteLine("Hace mucho frio.");
        else if (temp <= 20)
            Console.WriteLine("Clima fresco.");
        else if (temp <= 30)
            Console.WriteLine("Clima agradable.");
        else
            Console.WriteLine("Hace mucho calor.");
    }

    // 19. Conversion de horas a turnos
    static void Ej19()
    {
        Console.Write("Ingrese la hora (0-23): ");
        int hora = int.Parse(Console.ReadLine());

        if (hora >= 0 && hora <= 5)
            Console.WriteLine("Madrugada");
        else if (hora >= 6 && hora <= 11)
            Console.WriteLine("Manana");
        else if (hora >= 12 && hora <= 17)
            Console.WriteLine("Tarde");
        else if (hora >= 18 && hora <= 23)
            Console.WriteLine("Noche");
        else
            Console.WriteLine("Hora invalida (debe ser 0-23).");
    }

    // 20. Clasificacion de IMC
    static void Ej20()
    {
        Console.Write("Ingrese el peso (kg): ");
        double peso = double.Parse(Console.ReadLine());
        Console.Write("Ingrese la altura (m): ");
        double altura = double.Parse(Console.ReadLine());

        double imc = peso / (altura * altura);
        Console.WriteLine("Su IMC es: " + imc);

        if (imc < 18.5)
            Console.WriteLine("Clasificacion: Bajo peso.");
        else if (imc < 25)
            Console.WriteLine("Clasificacion: Normal.");
        else if (imc < 30)
            Console.WriteLine("Clasificacion: Sobrepeso.");
        else
            Console.WriteLine("Clasificacion: Obesidad.");
    }
}

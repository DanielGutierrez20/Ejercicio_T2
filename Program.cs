using System;
using System.Diagnostics.CodeAnalysis;
public class Program
{
    //PARAMETRO
   static void CalcularEstadisticas(double suma, double totalNotas, ref double prom, ref double max, ref double min)
   {
       prom = suma / totalNotas;
   }
   //FUNCION
   static bool EsAprobado(double nota)
   {
       if (nota >= 12)
       {
           return true;
       }
       else
       {
           return false;
       }
   }
	public static void Main()
	{
        //PEDIMOS LA CANTIDAD DE NOTAS
		System.Console.Write("¿CUÁNTAS NOTAS DESEA INGRESAR?: ");
        int cantNotas = int.Parse(Console.ReadLine());
        // VALIDAMOS QUE LAS NOTAS TENGAN NUMERO VALIDO
        while (cantNotas <= 0)
        {
            Console.Write("Cantidad inválida. Ingresa un número mayor a 0: ");
            cantNotas = int.Parse(Console.ReadLine());
        }
        //acumuladores
        double sumaNotas = 0;
        double notaMaxima = -1;
        double notaMinima = 21;
        double aprobados = 0;
        string listaNotas = "";
        //bucle para pedir notas
        for (int i = 0; i < cantNotas; i++)
        {
            double notaValida = 0;

            while (true) //un bucle infinito que lo paramos con el break;
            {
                Console.Write($"Ingresa la nota {i + 1}: ");
                notaValida = int.Parse(Console.ReadLine());

                if (notaValida >= 0 && notaValida <= 20)
                {
                    break; // Nota correcta, sale del bucle de validación
                }
                else
                {
                    Console.WriteLine("Nota inválida, ingresa entre 0 y 20.");
                }
            }       
        //ACUMULAMOS LA SUMA
        sumaNotas += notaValida;
                    //COMPARAMOS LAS NOTAS MAXIMAS Y MINIMAS
            if (notaValida > notaMaxima)
            {
                notaMaxima = notaValida;
            }
            if (notaValida < notaMinima)
            {
                notaMinima = notaValida;
            }

            //VALIDAMOS CON LA FUNCION PARA VER SI ESTÁ APROBADO
            if (EsAprobado(notaValida))
            {
                aprobados++;
            }

            //GUARDAMOS LA NOTA EN EL STRING
            listaNotas += notaValida;
            if (i < cantNotas)
            {
                listaNotas += ", ";
            }
        }  
        //CALCULAMOS EL PROMEDIO
        double promedio = 0.0;
        CalcularEstadisticas(sumaNotas, cantNotas, ref promedio, ref notaMaxima, ref notaMinima);
        double desaprobados = cantNotas - aprobados;
        double pctAprobados = (aprobados / cantNotas) * 100;
        double pctDesaprobados = (desaprobados / cantNotas) * 100;

        //Imprimimos el reporte del Salón
        Console.WriteLine("\n--- Reporte del Salón ---");
        Console.WriteLine($"Notas ingresadas: [{listaNotas}]");
        Console.WriteLine($"Promedio      : {promedio:F2}");
        Console.WriteLine($"Nota máxima   : {notaMaxima}");
        Console.WriteLine($"Nota mínima   : {notaMinima}");
        Console.WriteLine();
        Console.WriteLine($"Aprobados     : {aprobados} ({pctAprobados:F2}%)");
        Console.WriteLine($"Desaprobados  : {desaprobados} ({pctDesaprobados:F2}%)");

        // Alerta si los desaprobados superan el 75%
        if (pctDesaprobados > 75.0)
        {
            Console.WriteLine("\n¡ALERTA!: Más del 75% del salón ha desaprobado.");
        }
    }  
}
using System;
using System.Diagnostics.CodeAnalysis;
public class Program
{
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
        }  
    }  
}
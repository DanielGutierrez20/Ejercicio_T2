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
    }    
}
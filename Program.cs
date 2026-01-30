using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Queue<string> colaAsientos = new Queue<string>();
        const int capacidadMaxima = 30;

        Console.WriteLine("Sistema de asignación de asientos (FIFO)");
        Console.WriteLine("Escriba 'fin' para terminar el registro.\n");

        // Registro de asistentes
        while (colaAsientos.Count < capacidadMaxima)
        {
            Console.Write("Ingrese el nombre del asistente: ");
            string nombre = Console.ReadLine();

            if (nombre.ToLower() == "fin")
                break;

            colaAsientos.Enqueue(nombre);
            Console.WriteLine("Asistente agregado a la cola.\n");
        }

        // Guardamos cuántos asistentes entraron REALMENTE
        int totalAsistentes = colaAsientos.Count;

        Console.WriteLine("\n--- Asignación de Asientos ---\n");

        int numeroAsiento = 1;

        // Asignación correcta de asientos
        while (colaAsientos.Count > 0)
        {
            string asistente = colaAsientos.Dequeue();
            Console.WriteLine($"Asiento {numeroAsiento}: {asistente}");
            numeroAsiento++;
        }

        // Cálculo correcto de asientos vacíos
        int asientosVacios = capacidadMaxima - totalAsistentes;

        Console.WriteLine($"\nAsientos vacíos: {asientosVacios}");
        Console.WriteLine("\nProceso finalizado.");
    }
}

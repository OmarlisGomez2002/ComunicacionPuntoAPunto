// ================================================================
//  SimulacionMPI.cs
//  Simulación de Comunicación Punto a Punto estilo MPI en C#
//  usando canales (Channel<T>) y Tasks como equivalentes de
//  procesos MPI.
//
//  Replica exactamente la lógica de comunicacion_mpi_extendido.c:
//  - Canal = paso de mensajes entre "procesos"
//  - Task  = proceso MPI independiente
//  - Send  = canal.Writer.WriteAsync()
//  - Recv  = canal.Reader.ReadAsync()
//
//  Programación Paralela y Distribuida — UNIBE
//  Semana 4: Comunicación Punto a Punto
// ================================================================

using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;

public class SimulacionMPI
{
    // ─── Canales de comunicación (equivalentes a MPI Send/Recv) ──
    // Canal unidireccional Proceso0 → Proceso1
    public static readonly Channel<int> canalEntero = Channel.CreateUnbounded<int>();
    public static readonly Channel<string> canalCadena = Channel.CreateUnbounded<string>();
    public static readonly Channel<int[]> canalArreglo = Channel.CreateUnbounded<int[]>();

    // Canal bidireccional para Ping-Pong
    public static readonly Channel<int> canalPingDe0a1 = Channel.CreateUnbounded<int>();
    public static readonly Channel<int> canalPongDe1a0 = Channel.CreateUnbounded<int>();

    // ─────────────────────────────────────────────────────────────
    //  DEMO 1: Envío de un entero
    //  Proceso 0 → MPI_Send → Proceso 1 → MPI_Recv
    // ─────────────────────────────────────────────────────────────
    public static async Task Proceso0_Demo1()
    {
        int valorEntero = 100;
        Console.WriteLine($"\n[Demo 1 — Proceso 0] Enviando entero {valorEntero} al Proceso 1");
        await canalEntero.Writer.WriteAsync(valorEntero);   // MPI_Send
        Console.WriteLine("[Demo 1 — Proceso 0] Envío de entero completado.");
    }

    public static async Task Proceso1_Demo1()
    {
        Console.WriteLine("[Demo 1 — Proceso 1] Esperando entero del Proceso 0...");
        int valorRecibido = await canalEntero.Reader.ReadAsync();  // MPI_Recv
        Console.WriteLine($"[Demo 1 — Proceso 1] Valor recibido: {valorRecibido}  (origen: Proceso 0)");
    }

    // ─────────────────────────────────────────────────────────────
    //  DEMO 2: Envío de una cadena de texto
    // ─────────────────────────────────────────────────────────────
    public static async Task Proceso0_Demo2()
    {
        string mensajeTexto = "Hola desde el Proceso 0 - UNIBE";
        Console.WriteLine($"\n[Demo 2 — Proceso 0] Enviando cadena: \"{mensajeTexto}\"");
        await canalCadena.Writer.WriteAsync(mensajeTexto);  // MPI_Send con MPI_CHAR
        Console.WriteLine("[Demo 2 — Proceso 0] Envío de cadena completado.");
    }

    public static async Task Proceso1_Demo2()
    {
        string mensajeRecibido = await canalCadena.Reader.ReadAsync(); // MPI_Recv
        Console.WriteLine($"[Demo 2 — Proceso 1] Cadena recibida: \"{mensajeRecibido}\"");
    }

    // ─────────────────────────────────────────────────────────────
    //  DEMO 3: Envío de un arreglo de enteros
    // ─────────────────────────────────────────────────────────────
    public static async Task Proceso0_Demo3()
    {
        int[] arregloNumeros = { 10, 20, 30, 40, 50 };
        Console.WriteLine($"\n[Demo 3 — Proceso 0] Enviando arreglo: [{string.Join(", ", arregloNumeros)}]");
        await canalArreglo.Writer.WriteAsync(arregloNumeros); // MPI_Send con MPI_INT * 5
        Console.WriteLine("[Demo 3 — Proceso 0] Envío de arreglo completado.");
    }

    public static async Task Proceso1_Demo3()
    {
        int[] arregloRecibido = await canalArreglo.Reader.ReadAsync(); // MPI_Recv
        Console.WriteLine($"[Demo 3 — Proceso 1] Arreglo recibido: [{string.Join(", ", arregloRecibido)}]");
    }

    // ─────────────────────────────────────────────────────────────
    //  DEMO 4: Ping-Pong bidireccional con medición de latencia
    // ─────────────────────────────────────────────────────────────
    public static async Task Proceso0_PingPong(int totalRebotes)
    {
        Console.WriteLine($"\n[Demo 4 — Proceso 0] Iniciando Ping-Pong ({totalRebotes} rebotes)");
        var cronometro = Stopwatch.StartNew();

        for (int rebote = 0; rebote < totalRebotes; rebote++)
        {
            // PING: Proceso 0 envía
            await canalPingDe0a1.Writer.WriteAsync(rebote);
            Console.WriteLine($"  [Proceso 0] PING enviado  (rebote {rebote})");

            // Espera el PONG de regreso
            int respuesta = await canalPongDe1a0.Reader.ReadAsync();
            Console.WriteLine($"  [Proceso 0] PONG recibido (rebote {respuesta})");
        }

        cronometro.Stop();
        Console.WriteLine($"[Demo 4 — Proceso 0] Tiempo total: {cronometro.Elapsed.TotalMilliseconds:F3} ms");
        Console.WriteLine($"[Demo 4 — Proceso 0] Latencia promedio por rebote: " +
                          $"{cronometro.Elapsed.TotalMilliseconds / totalRebotes:F4} ms");
    }

    public static async Task Proceso1_PingPong(int totalRebotes)
    {
        Console.WriteLine($"[Demo 4 — Proceso 1] Iniciando Ping-Pong ({totalRebotes} rebotes)");

        for (int rebote = 0; rebote < totalRebotes; rebote++)
        {
            // Espera el PING
            int pingRecibido = await canalPingDe0a1.Reader.ReadAsync();
            Console.WriteLine($"  [Proceso 1] PING recibido (rebote {pingRecibido})");

            // PONG: Proceso 1 responde
            await canalPongDe1a0.Writer.WriteAsync(pingRecibido);
            Console.WriteLine($"  [Proceso 1] PONG enviado  (rebote {pingRecibido})");
        }
    }

    
}
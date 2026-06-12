// ─────────────────────────────────────────────────────────────
//  MAIN — Orquesta los "procesos" MPI como Tasks paralelas
// ─────────────────────────────────────────────────────────────
//public static async Task Main()
//{
    const int TOTAL_PROCESOS = 2;
    const int TOTAL_REBOTES = 6;

    Console.WriteLine("========================================================");
    Console.WriteLine("  Simulación: Comunicación Punto a Punto estilo MPI");
    Console.WriteLine("  Programación Paralela y Distribuida — UNIBE");
    Console.WriteLine($"  Procesos simulados: {TOTAL_PROCESOS}");
    Console.WriteLine("========================================================");

    // ── Demo 1: envío de entero ──────────────────────────────
    Console.WriteLine("\n━━━ Demo 1: Envío de entero (MPI_Send / MPI_Recv) ━━━");
    await Task.WhenAll(SimulacionMPI.Proceso0_Demo1(), SimulacionMPI.Proceso1_Demo1());

    // ── Demo 2: envío de cadena ──────────────────────────────
    Console.WriteLine("\n━━━ Demo 2: Envío de cadena (MPI_CHAR) ━━━");
    await Task.WhenAll(SimulacionMPI.Proceso0_Demo2(), SimulacionMPI.Proceso1_Demo2());

    // ── Demo 3: envío de arreglo ─────────────────────────────
    Console.WriteLine("\n━━━ Demo 3: Envío de arreglo (MPI_INT * N) ━━━");
    await Task.WhenAll(SimulacionMPI.Proceso0_Demo3(), SimulacionMPI.Proceso1_Demo3());

    // ── Demo 4: ping-pong bidireccional ──────────────────────
    Console.WriteLine("\n━━━ Demo 4: Ping-Pong bidireccional ━━━");
    await Task.WhenAll(
        SimulacionMPI.Proceso0_PingPong(TOTAL_REBOTES),
        SimulacionMPI.Proceso1_PingPong(TOTAL_REBOTES)
    );

    Console.WriteLine("\n========================================================");
    Console.WriteLine("  Todos los demos completados exitosamente.");
    Console.WriteLine("========================================================");
//}
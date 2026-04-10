using System.Diagnostics;
using System.Text;
using System.Text.Json;

Console.WriteLine("=== Iniciando Prueba de Carga ===");

// 1. Parámetros configurables (Requisito del laboratorio)
string apiUrl = "http://localhost:5132/api/Auth/login";
int totalRequests = 100000; // Cantidad total de disparos
int maxDegreeOfParallelism = 1500; // Cuántos disparos concurrentes (al mismo tiempo)

using var httpClient = new HttpClient();
var loginData = new { email = "test@universidad.edu.co", password = "SuperPassword123!" };
string jsonContent = JsonSerializer.Serialize(loginData);

int successCount = 0;
int failCount = 0;

Console.WriteLine($"Objetivo: {apiUrl}");
Console.WriteLine($"Total de peticiones a enviar: {totalRequests}");
Console.WriteLine($"Concurrencia (hilos al mismo tiempo): {maxDegreeOfParallelism}");
Console.WriteLine("Disparando...\n");

// 2. Iniciamos el cronómetro
var stopwatch = Stopwatch.StartNew();

// 3. Ejecutamos las peticiones en paralelo
var parallelOptions = new ParallelOptions { MaxDegreeOfParallelism = maxDegreeOfParallelism };

await Parallel.ForEachAsync(Enumerable.Range(0, totalRequests), parallelOptions, async (i, token) =>
{
    var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
    try
    {
        var response = await httpClient.PostAsync(apiUrl, content, token);

        // Contamos si fue exitoso (200-299) o fallido (400, 500, etc.)
        if (response.IsSuccessStatusCode)
        {
            Interlocked.Increment(ref successCount);
        }
        else
        {
            Interlocked.Increment(ref failCount);
        }
    }
    catch
    {
        Interlocked.Increment(ref failCount);
    }
});

stopwatch.Stop();

// 4. Mostramos los resultados (Requisito del laboratorio)
Console.WriteLine("=== Resultados de la Prueba ===");
Console.WriteLine($"Tiempo total transcurrido: {stopwatch.ElapsedMilliseconds} ms");
Console.WriteLine($"Peticiones Exitosas: {successCount}");
Console.WriteLine($"Peticiones Fallidas: {failCount}");
Console.WriteLine($"Promedio: {totalRequests / stopwatch.Elapsed.TotalSeconds:F2} peticiones por segundo");
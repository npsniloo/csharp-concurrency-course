

using System.Diagnostics;

var sw = Stopwatch.StartNew();

Console.WriteLine("=== Sequential ===");
await ProcessOrderAsync(1);
await ProcessOrderAsync(2);
await ProcessOrderAsync(3);
Console.WriteLine($"Sequential took: {sw.ElapsedMilliseconds} ms\n");   // ~3000

sw.Restart();

Console.WriteLine("=== Concurrent ===");
var t1 = ProcessOrderAsync(1);
var t2 = ProcessOrderAsync(2);
var t3 = ProcessOrderAsync(3);
await Task.WhenAll(t1, t2, t3);
Console.WriteLine($"Concurrent took: {sw.ElapsedMilliseconds} ms");     // ~1000

async Task ProcessOrderAsync(int orderId)
{
    Console.WriteLine($"Order {orderId} started  (thread {Environment.CurrentManagedThreadId})");
    await Task.Delay(1000);   // simulates a DB call or payment API
    Console.WriteLine($"Order {orderId} finished (thread {Environment.CurrentManagedThreadId})");
}


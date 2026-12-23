

using System.Diagnostics;

/*----------------------------------------------------Lesson 1----------------------------------------------------------------*/
/*----------------------------------------------------------------------------------------------------------------------------*/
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

/*----------------------------------------------------Lesson 2----------------------------------------------------------------*/
/*----------------------------------------------------------------------------------------------------------------------------*/
var threads = new List<Thread>();
for (int i = 0; i < 500; i++)
{
    var thread1 = new Thread(() => Thread.Sleep(30000)) { IsBackground = true };
    thread1.Start();
    threads.Add(thread1);
}
Console.WriteLine("500 threads started. Check Task Manager, then press Enter.");
Console.ReadLine();

/*----------------------------------------------------------------------------------------------------------------------------*/


Console.WriteLine($"Main: {Environment.CurrentManagedThreadId}");

var thread2 = new Thread(() =>
    Console.WriteLine($"Worker: {Environment.CurrentManagedThreadId}"));
thread2.Start();
thread2.Join();   // wait for it to finish

Console.WriteLine("Main continues");


/*----------------------------------------------------------------------------------------------------------------------------*/
try
{
    var thread3  = new Thread(() => throw new InvalidOperationException("Something failed"));
    thread3.Start();
    thread3.Join();
}
catch (Exception ex)
{
    Console.WriteLine("Caught: " + ex.Message);   // never runs
}

/*----------------------------------------------------------------------------------------------------------------------------*/


Exception? error = null;

var thread4 = new Thread(() =>
{
    try { throw new InvalidOperationException("Something failed"); }
    catch (Exception ex) { error = ex; }   // you must store it manually
});
thread4.Start();
thread4.Join();

if (error != null) Console.WriteLine("Worker failed: " + error.Message);


/*----------------------------------------------------------------------------------------------------------------------------*/
int result = 0;

var threadWithResult = new Thread(() =>
{
    result = Enumerable.Range(1, 100).Sum();
});
threadWithResult.Start();
threadWithResult.Join();   // must wait before reading

Console.WriteLine(result);   // 5050



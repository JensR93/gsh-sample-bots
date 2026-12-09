// Beispiel-Bot: läuft endlos, braucht keinen Token.
// .NET 10 baut diese einzelne Datei direkt, ohne Projektdatei.
// Ersetze diesen Code durch deinen eigenen Bot (z. B. Discord.Net).
using System.Diagnostics;
using System.Runtime.InteropServices;

var startedAt = Stopwatch.StartNew();
var stop = new CancellationTokenSource();
AppDomain.CurrentDomain.ProcessExit += (_, _) => stop.Cancel();
Console.CancelKeyPress += (_, e) => { e.Cancel = true; stop.Cancel(); };

void Tick() => Console.WriteLine($"[gsh-sample-bot] {RuntimeInformation.FrameworkDescription} läuft seit {(int)startedAt.Elapsed.TotalSeconds}s");

Console.WriteLine("[gsh-sample-bot] gestartet");
Tick();
try
{
    while (true)
    {
        await Task.Delay(TimeSpan.FromSeconds(30), stop.Token);
        Tick();
    }
}
catch (TaskCanceledException)
{
    Console.WriteLine("[gsh-sample-bot] beendet");
}

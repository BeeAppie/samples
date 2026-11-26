using BeeAppie.Desktop;
using BeeAppieSamples;

// Your app's test key: pasted at the first run (kept on this machine), or built in with -p:BeeAppieAppKey=bak_test_…
// BeeAppie's production API, unless the build names another (SampleSettings.ApiAddress).
if (args is ["forget-key", ..])
{
    SampleKey.Forget();
    Console.WriteLine("Forgotten: the next run asks for the key again.");
    return 0;
}
if (SampleSettings.AppKey == null)
{
    Console.WriteLine(SampleKey.Title);
    Console.WriteLine(SampleKey.Message);
    while (true)
    {
        Console.Write("Test key: ");
        var typed = Console.ReadLine();
        if (typed == null)
            return 1; // no console to type in
        if (SampleKey.Save(typed) is not { } problem)
            break;
        Console.WriteLine(problem);
    }
}

var beeAppie = BeeAppieDesktop.Start(SampleSettings.AppKey!, o =>
{
    if (SampleSettings.ApiAddress() is { } api)
        o.BaseAddress = api;
});

if (!await beeAppie.EnsureStartedAsync())
{
    Console.WriteLine(SampleLocal.NotConnected);
    return 1;
}
Console.WriteLine($"User {beeAppie.CurrentUser?.Id}");
// Which app key the sample uses, in case you don't remember; a pasted one can be swapped.
Console.WriteLine(SampleKey.InUse + (SampleKey.CanChange ? " (another key: run with forget-key)" : ""));

if (args is ["crash", ..] || SampleSettings.Crash)
{
    SampleCrashes.Crash(beeAppie, args is ["crash", var kind, ..] ? kind : SampleSettings.CrashKind);
    Thread.Sleep(Timeout.Infinite);
}

if (args is ["send", ..])
{
    // Only sends what an earlier run left (e.g. its crash report), without the self test.
    await beeAppie.FlushAsync();
    Console.WriteLine("Sent.");
    return 0;
}

var failed = await SampleSelfTest.RunAsync(beeAppie, "desktop", Console.WriteLine);
Console.WriteLine("Quitting closes the session.");
return failed == 0 ? 0 : 1;

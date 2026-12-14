using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;

Console.OutputEncoding = Encoding.UTF8;

const string Student = "Літвін Віталій, група bc2025-2";
const string Domain = "Склад (товари, партії, залишки, переміщення)";

if (args.Contains("--json"))
{
    var info = new
    {
        Project = "CrossApp",
        Student,
        OSDescription = RuntimeInformation.OSDescription,
        OSEnvironment = Environment.OSVersion.ToString(),
        ProcessArchitecture = RuntimeInformation.ProcessArchitecture.ToString(),
        ClrVersion = Environment.Version.ToString(),
        Runtime = RuntimeInformation.FrameworkDescription,
        BaseDirectory = AppContext.BaseDirectory,
        CurrentDirectory = Environment.CurrentDirectory,
        Domain
    };

    Console.WriteLine(JsonSerializer.Serialize(info));
    return;
}

Console.WriteLine("CrossApp – практикум з крос-платформного програмування");
Console.WriteLine($"Студент: {Student}");
Console.WriteLine(new string('-', 52));
Console.WriteLine($"ОС (OSDescription)  : {RuntimeInformation.OSDescription}");
Console.WriteLine($"ОС (Environment)    : {Environment.OSVersion}");
Console.WriteLine($"Архітектура процесу : {RuntimeInformation.ProcessArchitecture}");
Console.WriteLine($"Версія .NET (CLR)   : {Environment.Version}");
Console.WriteLine($"Runtime             : {RuntimeInformation.FrameworkDescription}");
Console.WriteLine($"Каталог застосунку  : {AppContext.BaseDirectory}");
Console.WriteLine($"Поточний каталог    : {Environment.CurrentDirectory}");
Console.WriteLine(new string('-', 52));
Console.WriteLine($"Предметна область: {Domain}");

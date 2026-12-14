using System.Text;
using System.Text.Json;
using Core;

Console.OutputEncoding = Encoding.UTF8;

const string Student = "Літвін Віталій, група ФЕІ-31";
const string Domain = "Склад (товари, партії, залишки, переміщення)";

var env = EnvironmentInfo.Collect();

if (args.Contains("--json"))
{
    var info = new
    {
        Project = "CrossApp",
        Student,
        env.OSDescription,
        env.OSEnvironment,
        env.ProcessArchitecture,
        env.ClrVersion,
        env.Runtime,
        env.BaseDirectory,
        env.CurrentDirectory,
        Domain
    };

    Console.WriteLine(JsonSerializer.Serialize(info));
    return;
}

Console.WriteLine("CrossApp – практикум з крос-платформного програмування");
Console.WriteLine($"Студент: {Student}");
Console.WriteLine(new string('-', 52));
Console.WriteLine($"ОС (OSDescription)  : {env.OSDescription}");
Console.WriteLine($"ОС (Environment)    : {env.OSEnvironment}");
Console.WriteLine($"Архітектура процесу : {env.ProcessArchitecture}");
Console.WriteLine($"Версія .NET (CLR)   : {env.ClrVersion}");
Console.WriteLine($"Runtime             : {env.Runtime}");
Console.WriteLine($"Каталог застосунку  : {env.BaseDirectory}");
Console.WriteLine($"Поточний каталог    : {env.CurrentDirectory}");
Console.WriteLine(new string('-', 52));
Console.WriteLine($"Предметна область: {Domain}");

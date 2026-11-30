using System.Globalization;
using System.Text;
using OnlineStore.App.Demos;

Console.OutputEncoding = Encoding.UTF8;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

// Запуск: dotnet run --project src/OnlineStore.App -- <номер лабораторної>
switch (args.FirstOrDefault() ?? "1")
{
    case "1": CourseInfo.Print(); break;
    case "2": Lab02Demo.Run(); break;
    case "3": Lab03Demo.Run(); break;
    case "4": Lab04Demo.Run(); break;
    case "5": Lab05Demo.Run(); break;
    case "6": Lab06Demo.Run(); break;
    case "7": await Lab07Demo.RunAsync(); break;
    case "8": await Lab08Demo.RunAsync(); break;
    case "10": await Lab10Demo.RunAsync(); break;
    default: Console.WriteLine("Unknown lab number."); break;
}

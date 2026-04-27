using ConsoleLogicAppsEmail.Services;

Console.WriteLine("Probando Logic Apps");
Console.WriteLine("Introduzca email");
string email = Console.ReadLine();
Console.WriteLine("Introduzca asunto");
string asunto = Console.ReadLine();
Console.WriteLine("Introduzca mensaje");
string mensaje = Console.ReadLine();

ServiceEmail service = new ServiceEmail();
await service.SendEmailAsync(email, asunto, mensaje);
Console.WriteLine("Email enviado correctamente. Pulse ENTER para finalizar.");
Console.ReadLine();

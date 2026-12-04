Console.WriteLine("Hello, File Import Validator");

string? name = null;
int? unknownAge = null;

string displayName = name ?? "Unknown";

Console.WriteLine(displayName);


Console.WriteLine(name?.Length ?? 0);
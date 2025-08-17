


using System.Text.Json;
using Console_Boy;

var person = new Person
{
    Id = 1,
    Name = "John Doe",
    Email = "john.doe@example.com",
    Age = 30,
    IsActive = true,
    JoinDate = DateTime.Now
};

string jsonString = JsonSerializer.Serialize(person);   

Console.WriteLine($"Serialize Person Object: {jsonString}");




Person p = JsonSerializer.Deserialize<Person>(jsonString);




Console.WriteLine($"Deseriazlie Person Name and Email {p.Name} {p.Email}");


//AND (&&) and OR (||) logical operators

string username, password;

Console.WriteLine("Enter username:");
username = Console.ReadLine();

Console.WriteLine("Enter password:");
password = Console.ReadLine();




if (username != "admin" || password != "password1234")
{
    Console.WriteLine("Wrong password or username");
}
else
{
    Console.WriteLine("Welcome");
}

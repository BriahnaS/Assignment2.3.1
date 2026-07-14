using System.IO;
using System.Reflection.PortableExecutable;
string data;
try
{
    StreamWriter writer = new StreamWriter("C:\\BasicData.txt");

    writer.WriteLine("Name: Bri Stoots");

    writer.WriteLine("Age: 24");

    writer.WriteLine("Address: 123 Drewery Lane, Velaris, Night Court");

    writer.Close();

    StreamReader reader = new StreamReader("C:\\BasicData.txt"); 
    data = reader.ReadLine();

    while (data != null)
    {
        Console.WriteLine(data);

        data = reader.ReadLine();
    }

    reader.Close();
    Console.ReadLine();

}

catch(Exception exc)
{
    Console.WriteLine("Exception: " + exc.Message);
}

finally
{
    Console.WriteLine("Excuting the finally block.");
}
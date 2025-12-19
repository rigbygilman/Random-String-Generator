using System;
using System.Text;

public class Program
{
    static string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYWabcdefhijklmnopqrstuvwxyz1234567890{[}]|:;<,>.?/+=_-~`";

    public static void Main(string[] args)
    {
        Console.Write("how long do you want the string to be? ");
        int length = int.Parse(Console.ReadLine());
        Random r = new Random();
        StringBuilder sb = new StringBuilder(length);

        for (int i = 0; i < length; i++)
            sb.Append(chars[r.Next(chars.Length)]);

        Console.WriteLine(sb.ToString());
    }
}

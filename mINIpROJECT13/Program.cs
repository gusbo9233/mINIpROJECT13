using System;
using WeeklyMiniProject13;

class Program
{
    static async Task Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        var program = new AssetProgram();
        await program.Run();
        program.SortProducts();
    }
}
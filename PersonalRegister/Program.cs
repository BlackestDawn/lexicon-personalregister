// See https://aka.ms/new-console-template for more information
using PersonalRegister.Models;
using PersonalRegister.Helpers;

namespace PersonalRegister;

public class Program
{
  static void Main()
  {
    var running = true;
    while (running) {
    EnumHelpers.PrintAsMenu<MenuOptions>();
    var choice = Console.ReadLine().ParseToEnum<MenuOptions>();

    switch (choice)
      {
        case MenuOptions.quit:
          running = false;
          break;
        default:
          Console.WriteLine(choice);
          break;
      }
    }
    Console.WriteLine("Shutting down");
  }
}

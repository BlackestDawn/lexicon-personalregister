// See https://aka.ms/new-console-template for more information
using PersonalRegister.Models;
using PersonalRegister.Helpers;

namespace PersonalRegister;

public class Program
{
  static void Main()
  {
    EnumHelpers.PrintAsMenu<MenuOptions>();
    var input = Console.ReadLine();
    var choice = input.ParseToEnum<MenuOptions>();

    Console.WriteLine(choice);
  }
}

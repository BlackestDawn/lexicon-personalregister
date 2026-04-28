// See https://aka.ms/new-console-template for more information
using PersonalRegister.Models;
using PersonalRegister.Helpers;
using PersonalRegister.Employees;

namespace PersonalRegister;

public class Program
{
  static void Main()
  {
    var employees = new EmployeeList();

    while (true) {
    EnumHelpers.PrintAsMenu<MenuOptions>();
    Console.Write("Enter your choice: ");
    var choice = Console.ReadLine().ParseToEnum<MenuOptions>();

    switch (choice)
      {
        case MenuOptions.quit:
          Console.WriteLine("Shutting down");
          return;
        case MenuOptions.display:
          employees.List();
          break;
        case MenuOptions.add:
          employees.Add();
          break;
        case MenuOptions.remove:
          employees.Remove();
          break;
        default:
          Console.WriteLine(choice);
          break;
      }
    }
  }
}

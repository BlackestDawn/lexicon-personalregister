// See https://aka.ms/new-console-template for more information
using PersonalRegister.Models;
using PersonalRegister.Helpers;
using PersonalRegister.Employees;

namespace PersonalRegister;

public class Program
{
  static void Main()
  {
    var employees = new List<Employee>();
    var running = true;

    while (running) {
    EnumHelpers.PrintAsMenu<MenuOptions>();
    var choice = Console.ReadLine().ParseToEnum<MenuOptions>();

    switch (choice)
      {
        case MenuOptions.quit:
          running = false;
          break;
        case MenuOptions.display:
          DisplayEmployees(employees);
          break;
        case MenuOptions.add:
          var newEmployee = NewEmployee();
          employees.Add(newEmployee);
          break;
        case MenuOptions.remove:
          RemoveEmployee(employees);
          break;
        default:
          Console.WriteLine(choice);
          break;
      }
    }
    Console.WriteLine("Shutting down");
  }

  private static void DisplayEmployees(List<Employee> employees)
  {
    foreach (var item in employees)
    {
      item.PrettyPrint();
    }
  }

  private static Employee NewEmployee()
  {
    Console.Write("Enter their first name: ");
    var firstName = Console.ReadLine() ?? "";
    Console.Write("Enter their last name: ");
    var lastName = Console.ReadLine() ?? "";
    Console.Write("Enter their age: ");
    var age = Convert.ToInt32(Console.ReadLine());
    Console.Write("Enter their salary: ");
    var salary = Convert.ToInt32(Console.ReadLine());

    return new Employee(firstName, lastName, age, salary);
  }

  private static void RemoveEmployee(List<Employee> employees)
  {
    Console.Write("Enter name of employee to remove: ");
    var name = Console.ReadLine();
    employees.RemoveAll(e => e.FullName().ToLower().Contains(name.ToLower()));
  }
}

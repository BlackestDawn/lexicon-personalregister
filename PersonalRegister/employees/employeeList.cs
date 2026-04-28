namespace PersonalRegister.Employees;

internal class EmployeeList
{
  protected static List<Employee> Employees { get; set; }

  static EmployeeList()
  {
    Employees = new List<Employee>();
  }

  public void Add()
  {
    Console.Write("Enter their first name: ");
    var firstName = Console.ReadLine() ?? "";
    if (string.IsNullOrEmpty(firstName))
    {
      Console.WriteLine("No first name supplied");
      return;
    }
    Console.Write("Enter their last name: ");
    var lastName = Console.ReadLine() ?? "";
    if (string.IsNullOrEmpty(lastName))
    {
      Console.WriteLine("No last name supplied");
      return;
    }
    Console.Write("Enter their age: ");
    var age = Convert.ToInt32(Console.ReadLine());
    Console.Write("Enter their salary: ");
    var salary = Convert.ToInt32(Console.ReadLine());

    Employees.Add(new Employee(firstName, lastName, age, salary));
  }

  public void List()
  {
    if (Employees.Count() == 0)
    {
      Console.WriteLine("No employees to display.");
      return;
    }
    foreach (var employee in Employees)
    {
      employee.PrettyPrint();
    }
  }

  public void Remove()
  {
    Console.Write("Enter full name of employee to remove: ");
    var name = Console.ReadLine();
    if (string.IsNullOrEmpty(name))
    {
      Console.WriteLine("No name supplied");
      return;
    }
    Employees.RemoveAll(e => e.FullName().ToLower().Equals(name.ToLower()));
  }
}

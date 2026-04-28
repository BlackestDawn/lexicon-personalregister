namespace PersonalRegister.Employees;

internal class Employee(string firstName, string lastName, int age, int salary)
{
  protected string FirstName { get; set; } = firstName;
  protected string LastName { get; set; } = lastName;
  protected int Age { get; set; } = age;
  protected int Salary { get; set; } = salary;

  public void PrettyPrint()
  {
    Console.WriteLine($"Name: {this.FirstName} {this.LastName}");
    Console.WriteLine($"Age: {this.Age}");
    Console.WriteLine($"Salary: {this.Salary}");
  }

  public string FullName()
  {
    return this.FirstName + " " + this.LastName;
  }
}

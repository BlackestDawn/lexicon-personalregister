namespace PersonalRegister.Helpers;

public static class EnumHelpers {
  public static void PrintAsMenu<T>(Func<T, string>? extrainfo = null) where T: struct, Enum
  {
    foreach (var value in Enum.GetValues<T>())
    {
      var line = $"{Convert.ToInt32(value)}. {value.ToString().Capitalize()}";

      if (extrainfo != null)
      {
        line += extrainfo(value);
      }

      Console.WriteLine(line);
    }
    Console.WriteLine();
  }
}

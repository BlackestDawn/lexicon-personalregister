using System.ComponentModel.DataAnnotations;

namespace PersonalRegister.Helpers;

public static class StringHelpers
{
  public static T ParseToEnum<T>(this string input) where T : struct, Enum
  {
    if (Enum.TryParse<T>(input, true, out var result) && Enum.IsDefined(typeof(T), result))
    {
      return result;
    }

    throw new ValidationException($"Invalid input: '{input}' for enum {typeof(T).Name}");
  }
}

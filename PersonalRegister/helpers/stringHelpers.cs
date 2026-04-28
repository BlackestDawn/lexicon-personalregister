using System.ComponentModel.DataAnnotations;

namespace PersonalRegister.Helpers;

public static class StringHelpers
{
  public static T ParseToEnum<T>(this string input) where T : struct, Enum
  {
    if (string.IsNullOrEmpty(input))
    {
      throw new ArgumentException($"{nameof(input)} cannot be null or empty.");
    }

    if (Enum.TryParse<T>(input, true, out var result) && Enum.IsDefined(typeof(T), result))
    {
      return result;
    }

    throw new ValidationException($"Invalid input: '{input}' for enum {typeof(T).Name}");
  }

  public static string Capitalize(this string input) =>
    input switch
    {
      null => throw new ArgumentNullException(nameof(input)),
      "" => throw new ArgumentException($"{nameof(input)} cannot be empty."),
      _ => input[0].ToString().ToUpper() + input[1..].ToLower()
    };
}

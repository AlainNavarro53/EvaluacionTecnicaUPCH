using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;
using Infrastructure.CrossCutting.Constants;
using Microsoft.AspNetCore.Http;
using WarningException = Infrastructure.CrossCutting.Exceptions.WarningException;

namespace Infrastructure.CrossCutting.Helpers;

public static class CoreHelper
{
    public static string? GetHeader(this HttpRequest request, string key)
    {
        return request.Headers.TryGetValue(key, out var value) ? value.First() : null;
    }

    public static T ConvertTo<T>(this object @this)
    {
        return (T)Convert.ChangeType(@this, typeof(T));
    }

    public static string GetPropertyName(PropertyInfo propertyInfo)
    {
        var displayNameAttribute = propertyInfo.GetCustomAttributes(typeof(DisplayNameAttribute), true)
            .Cast<DisplayNameAttribute>().SingleOrDefault();
        return displayNameAttribute is not null ? displayNameAttribute.DisplayName : propertyInfo.Name;
    }

    public static int GetMaxLengthProperty(PropertyInfo propertyInfo)
    {
        var maxLengthAttribute = propertyInfo.GetCustomAttributes(typeof(MaxLengthAttribute), true)
            .Cast<MaxLengthAttribute>().SingleOrDefault();
        return maxLengthAttribute?.Length ?? 0;
    }

    public static bool IsRequiredProperty(PropertyInfo propertyInfo)
    {
        return propertyInfo.GetCustomAttributes(typeof(RequiredAttribute), true)
            .Cast<RequiredAttribute>().Any();
    }

    public static bool EqualInvariantCulture(this string value1, string? valueToCompare)
    {
        return string.Compare(value1, valueToCompare,
            CultureInfo.CurrentCulture,
            CompareOptions.IgnoreNonSpace | CompareOptions.IgnoreCase) == 0;
    }

    public static bool CaseContains(this string baseString, string textToSearch)
    {
        return !string.IsNullOrWhiteSpace(baseString) && !string.IsNullOrWhiteSpace(textToSearch) &&
               CultureInfo.InvariantCulture.CompareInfo.IndexOf
                   (baseString, textToSearch, CompareOptions.IgnoreNonSpace | CompareOptions.IgnoreCase) != -1;
    }

    public static void CreateDirectory(string path)
    {
        if (!Directory.Exists(path)) Directory.CreateDirectory(path);
    }

    public static string GenerateNameGuidFile(string fileName)
    {
        return Guid.NewGuid() + Path.GetExtension(fileName);
    }

    public static DateTime GetDateTimePeru()
    {
        return TimeZoneInfo.ConvertTime(DateTime.Now, GetTimeZonePeru());
    }

    public static TimeZoneInfo GetTimeZonePeru()
    {
        const string displayName = "(GMT-05:00) Peru Time";
        const string standardName = "Peru Time";
        var offset = new TimeSpan(-5, 0, 0);
        return TimeZoneInfo.CreateCustomTimeZone(standardName, offset, displayName, standardName);
    }

    public static async Task<byte[]> GetFileInBytes(string filePath)
    {
        if (!File.Exists(filePath))
            throw new WarningException(MessageConst.FileNotFound);

        return await File.ReadAllBytesAsync(filePath);
    }

    public static byte[] ReadAllBytes(this Stream instream)
    {
        if (instream is MemoryStream stream)
            return stream.ToArray();

        using var memoryStream = new MemoryStream();
        instream.CopyTo(memoryStream);
        return memoryStream.ToArray();
    }

    public static string ExtractNumbers(this string source)
    {
        if (string.IsNullOrWhiteSpace(source))
            return string.Empty;

        var number = Regex.Match(source, @"\d+");
        return number.Value;
    }

    public static string PropertyNameValidator(this string self, string propertyName)
    {
        return string.IsNullOrWhiteSpace(self) ? self : self.Replace("{PropertyName}", propertyName);
    }

    public static string Right(string cadena, int numeroCaracteres)
    {
        if (string.IsNullOrWhiteSpace(cadena))
            return cadena;

        if (cadena.Length < numeroCaracteres)
            return cadena;

        var tam_cadena = cadena.Length;
        return cadena.Substring(tam_cadena - numeroCaracteres, numeroCaracteres);
    }

    public static string Left(string cadena, int numeroCaracteres)
    {
        if (string.IsNullOrWhiteSpace(cadena))
            return cadena;

        if (cadena.Length < numeroCaracteres)
            return cadena;

        return cadena.Substring(0, numeroCaracteres);
    }

    public static string? ConvertToIsoDateFormatWithTimeZone(string inputDate)
    {
        try
        {
            // Parsear la fecha en formato "dd/MM/yyyy"
            if (DateTime.TryParseExact(inputDate, "dd/MM/yyyy", null, DateTimeStyles.None, out var parsedDate))
            {
                // Configurar la zona horaria de Perú (UTC-5)
                var peruTimeZone = InternationalTimeHelper.GetTimeZoneInfoBySpecificCountry("PE");
                var peruTime = TimeZoneInfo.ConvertTime(parsedDate, peruTimeZone);

                // Convertirla al formato "yyyy-MM-dd"
                return peruTime.ToString("yyyy-MM-dd");
            }
        }
        catch
        {
            // Ignorar errores y devolver null
        }

        return null;
    }

    public static string? RemoveAmPmWithTimeZone(string inputTime)
    {
        try
        {
            // Parsear la hora en formato "hh:mm:ss tt"
            if (DateTime.TryParseExact(inputTime, "hh:mm:ss tt",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out var parsedTime))
            {
                // Configurar la zona horaria de Perú (UTC-5)
                var peruTimeZone = InternationalTimeHelper.GetTimeZoneInfoBySpecificCountry("PE");
                var peruTime = TimeZoneInfo.ConvertTime(parsedTime, peruTimeZone);

                // Retornar la hora en formato de 24 horas (sin AM/PM)
                return peruTime.ToString("HH:mm:ss");
            }
        }
        catch
        {
            // Ignorar errores y devolver null
        }

        return null;
    }

    //Asumir que es 11:31:00.10 por corrección de la hora
    public static double TimeStringToSecond(string inputTime)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(inputTime)) return 0;

            if (inputTime == "0") return 0;

            if (!inputTime.Contains(":")) return 0;

            var timeParts = inputTime.Split(':'); // Separamos la hora, los minutos y los segundos del formato dado

            int hours = 0, minutes = 0, seconds = 0;
            var milliseconds = 0.0;


            if (timeParts.Count() > 0)
                hours = int.Parse(timeParts[0]);

            if (timeParts.Count() > 1)
                minutes = int.Parse(timeParts[1]);

            if (timeParts.Count() > 2)
                if (timeParts[2].Contains("."))
                {
                    var secondsParts = timeParts[2].Split('.');
                    seconds = int.Parse(secondsParts[0]);
                    milliseconds = double.Parse("0." + secondsParts[1]);
                }

            var totalSeconds = hours * 3600 + minutes * 60 + seconds + milliseconds; // Convertimos todo a segundos

            return totalSeconds;
        }
        catch (Exception ex)
        {
        }

        return 0;
    }

    public static string GetExtensionFileName(string fileName)
    {
        return Path.GetExtension(fileName).Replace(".", "").Trim();
    }

    public static string RouteBase64(string route)
    {
        var readBytes = File.ReadAllBytes(route);
        return Convert.ToBase64String(readBytes);
    }

    public static bool ExistFile(string path)
    {
        if (File.Exists(path)) return true;

        return false;
    }

    public static string GetHorasMinutos(double totalMinutos)
    {
        var timeSpan = TimeSpan.FromMinutes(totalMinutos);
        var formato = string.Concat(timeSpan.Hours > 0 ? timeSpan.Hours + "h " : "",
            timeSpan.Minutes > 0 ? timeSpan.Minutes + "m" : "");
        /* Otra Forma
        int horas = 0;
        while (toaltiempoEnReuniones >= 60)
        {
            horas = horas + 1;
            toaltiempoEnReuniones = toaltiempoEnReuniones - 60;
        }
        tiempoEnReunion = string.Concat(horas, " h ", toaltiempoEnReuniones, " min");
      */

        return formato;
    }
}
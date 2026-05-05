using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        var culture = new CultureInfo("es-ES");

        Console.Write("Introduce tu nombre completo: ");
        string fullName = (Console.ReadLine() ?? string.Empty).Trim();

        string firstName;
        string lastNames;
        int firstSpace = fullName.IndexOf(' ');
        if (firstSpace > 0)
        {
            firstName = fullName.Substring(0, firstSpace);
            lastNames = fullName.Substring(firstSpace + 1).Trim();
        }
        else
        {
            firstName = fullName;
            lastNames = string.Empty;
        }

        DateTime birth;
        while (true)
        {
            Console.Write("Fecha de nacimiento (dd/MM/yyyy): ");
            string input = (Console.ReadLine() ?? string.Empty).Trim();

            if (!DateTime.TryParse(input, culture, System.Globalization.DateTimeStyles.None, out birth))
            {
                Console.WriteLine("Formato de fecha no válido. Usa dd/MM/yyyy. Inténtalo de nuevo.");
                continue;
            }

            if (birth > DateTime.Today)
            {
                Console.WriteLine("La fecha de nacimiento no puede estar en el futuro. Inténtalo de nuevo.");
                continue;
            }

            break;
        }

        DateTime today = DateTime.Today;

        int age = today.Year - birth.Year;
        DateTime birthdayThisYear;
        try
        {
            birthdayThisYear = new DateTime(today.Year, birth.Month, birth.Day);
        }
        catch
        {
            birthdayThisYear = new DateTime(today.Year, 2, 28);
        }

        if (today < birthdayThisYear) age--;

        int nextYear = today.Year;
        int nextMonth = birth.Month;
        int nextDay = birth.Day;

        if (nextMonth == 2 && nextDay == 29 && !DateTime.IsLeapYear(nextYear))
        {
            nextDay = 28;
        }

        DateTime nextBirthday = new DateTime(nextYear, nextMonth, nextDay);
        if (nextBirthday < today)
        {
            nextYear++;
            if (nextMonth == 2 && nextDay == 29 && !DateTime.IsLeapYear(nextYear))
            {
                nextDay = 28;
            }
            nextBirthday = new DateTime(nextYear, nextMonth, nextDay);
        }

        int daysUntil = (nextBirthday - today).Days;

        string birthLong = birth.ToString("D", culture);

        string zodiac = GetZodiac(birth);

        Console.WriteLine();
        Console.WriteLine($"Hola, {firstName}!");
        Console.WriteLine($"Nombre: {firstName}");
        Console.WriteLine($"Apellidos: {lastNames}");
        Console.WriteLine($"Tienes {age} años.");
        Console.WriteLine($"Tu cumpleaños es {birthLong}.");
        Console.WriteLine($"Tu signo del zodiaco es {zodiac}.");

        if (daysUntil == 0)
        {
            Console.WriteLine("¡Feliz cumpleaños! Hoy es tu cumpleaños.");
        }
        else if (daysUntil == 1)
        {
            Console.WriteLine("Falta 1 día para tu próximo cumpleaños.");
        }
        else
        {
            Console.WriteLine($"Faltan {daysUntil} días para tu próximo cumpleaños.");
        }
    }

    static string GetZodiac(DateTime d)
    {
        int m = d.Month;
        int day = d.Day;

        if ((m == 1 && day >= 20) || (m == 2 && day <= 18)) return "Acuario";
        if ((m == 2 && day >= 19) || (m == 3 && day <= 20)) return "Piscis";
        if ((m == 3 && day >= 21) || (m == 4 && day <= 19)) return "Aries";
        if ((m == 4 && day >= 20) || (m == 5 && day <= 20)) return "Tauro";
        if ((m == 5 && day >= 21) || (m == 6 && day <= 20)) return "Géminis";
        if ((m == 6 && day >= 21) || (m == 7 && day <= 22)) return "Cáncer";
        if ((m == 7 && day >= 23) || (m == 8 && day <= 22)) return "Leo";
        if ((m == 8 && day >= 23) || (m == 9 && day <= 22)) return "Virgo";
        if ((m == 9 && day >= 23) || (m == 10 && day <= 22)) return "Libra";
        if ((m == 10 && day >= 23) || (m == 11 && day <= 21)) return "Escorpio";
        if ((m == 11 && day >= 22) || (m == 12 && day <= 21)) return "Sagitario";
        return "Capricornio";
    }
}
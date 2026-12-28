using System.Globalization;
using System.Text;

string acceptanceShFormat = "";



    //    // 01 REGISTRATION DESK
    while(true)
    {
        Console.WriteLine("Shipment reference: ");
        string? shipmentReferenceInput = Console.ReadLine();
      
        if (shipmentReferenceInput is not null)
        {

            if (!shipmentReferenceInput.ToLower().Contains("sh-"))
            {
                Console.WriteLine("Invalid reference. Use SH- and 4 digits.");

            }
            else
            {
                string[] shipReferenceAndDigit = shipmentReferenceInput.Split('-');

                if (shipReferenceAndDigit.Length!=2||!shipReferenceAndDigit[1].All(char.IsDigit) || shipReferenceAndDigit[1].Length != 4)
                {
                    Console.WriteLine("Invalid reference. Use SH- and 4 digits.");
                }
                else
                {
                    string makeShCaptial = shipReferenceAndDigit[0].ToUpper();
                    acceptanceShFormat = makeShCaptial + '-' + shipReferenceAndDigit[1];
                break;

                   

                }
            }

        }
        else
        {
            Console.WriteLine("shipmentReference  Can't be Null");
        }
    }

    // 02 CUSTOMER SERVICE
    var customerNameFormat = new StringBuilder();
    while (true)
    {
        Console.WriteLine("Customer name:");
        string? customerNameInput = Console.ReadLine()?.Trim();
        bool isValidCustomer = !String.IsNullOrWhiteSpace(customerNameInput) && customerNameInput.All(c => char.IsLetter(c) || c == ' ');
       

        if (!isValidCustomer)
        {
            Console.WriteLine(" Invalid name. Use letters and spaces only.");
        }
        else
        {
            string removeCenterSpaces = String.Join(" ", customerNameInput!.Split(' ', StringSplitOptions.RemoveEmptyEntries));
            customerNameFormat.Append(CultureInfo.CurrentCulture.TextInfo.ToTitleCase(removeCenterSpaces!.ToLower()));
        break;
        }
    }


    //03 Every shipment has a route and a category

    // origin
    string formatOrigin = "";

    while (true)
    {
        Console.WriteLine("Origin:");

        string? originInput = Console.ReadLine();
      

        bool isValidOrigin = !string.IsNullOrWhiteSpace(originInput);

        if (!isValidOrigin)
        {
            Console.WriteLine("Unknown center. Enter Berlin, Cairo or Dubai.");
        }
        else
        {
            originInput = originInput!.ToLower();
            if (originInput != "berlin" && originInput != "cairo" && originInput != "dubai")
            {
                Console.WriteLine("Unknown center. Enter Berlin, Cairo or Dubai.");

            }
            else
            {
                formatOrigin = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(originInput);
                break;


            }

        }
    }

    //  destination

    string? destinationInputFormat;
    while (true)
    {
        Console.WriteLine("Destination: ");

        destinationInputFormat = Console.ReadLine();

        bool isValidDetinaton = !string.IsNullOrWhiteSpace(destinationInputFormat);
        if (!isValidDetinaton)
        {
            Console.WriteLine("the destination is Required");
        }
        else
        {
            destinationInputFormat = destinationInputFormat!.ToLower();
            if (destinationInputFormat == formatOrigin.ToLower())
            {
                Console.WriteLine("Destination must be different from origin.");
                continue;
            }
            break;
        }
    }

    //// CATEGORY
    ///
    string? categoryInputFormat;
  while (true)
    {
        Console.WriteLine("Category (Express / Standard / Heavy Cargo):");

      categoryInputFormat = Console.ReadLine();

        bool isValidcategory = !string.IsNullOrWhiteSpace(categoryInputFormat);

        if (!isValidcategory)
        {
            Console.WriteLine("the category  is Required");
        }
        else
        {
            categoryInputFormat = categoryInputFormat!.ToLower();
            if (categoryInputFormat != "express" && categoryInputFormat != "standard" && categoryInputFormat != "heavy cargo")
            {
                Console.WriteLine("Unknown category");
                continue;

            }
            break;


        }
    }

    // 04 The registration time is the local time of the origin center

    // Date

    DateOnly dateFormat;
    TimeOnly timeFormat;
DateTime datetime;

    while (true)
    {
        Console.WriteLine("Registration date (yyyy-MM-dd):");
        string? dateinput = Console.ReadLine();

        Console.WriteLine("Registration time (HH:mm):");
        string? hourinput = Console.ReadLine();

        bool isValidDate = DateOnly.TryParseExact(
            dateinput,
            "yyyy-MM-dd",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out DateOnly registrationDate
        );

        bool isValidTime = TimeOnly.TryParseExact(
            hourinput,
            "HH:mm",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out TimeOnly registrationTime
        );

        if (!isValidDate || !isValidTime)
        {
            Console.WriteLine("Invalid date or time. Enter both again.");
            continue;
        }

        dateFormat = registrationDate;
        timeFormat = registrationTime;

    string zoneId = getZoneId(formatOrigin);
        TimeZoneInfo timeZoneInfo =
            TimeZoneInfo.FindSystemTimeZoneById(zoneId);

   datetime   = dateFormat.ToDateTime(timeFormat);

        if (timeZoneInfo.IsInvalidTime(datetime))
        {
            Console.WriteLine("This time does not exist. Enter another time.");
            continue;
        }
        else if (timeZoneInfo.IsAmbiguousTime(datetime))
        {
            Console.WriteLine("This time happens twice. Enter another time.");
            continue;
        }

        break;
    }


DateTime dispatchTime= CalculateDispatchTime(
formatOrigin,
dateFormat,
timeFormat
);

DateTime deadline = CalculateDeliveryDeadline(
formatOrigin,
categoryInputFormat,
datetime
);

Console.WriteLine(deadline);


DateTime CalculateDispatchTime(
string centerName,
DateOnly registrationDate,
TimeOnly registrationTime)
{
    TimeOnly openingTime = GetOpeningTime(centerName);
    TimeOnly cutoffTime = GetCutoffTime(centerName);


    if (!IsWorkingDay(centerName, registrationDate))
    {
        DateOnly nextWorkingDay =
            GetNextWorkingDay(centerName, registrationDate);

        return nextWorkingDay.ToDateTime(openingTime);
    }

 
    if (registrationTime < openingTime)
    {
        return registrationDate.ToDateTime(openingTime);
    }


    if (registrationTime <= cutoffTime)
    {
        return registrationDate.ToDateTime(registrationTime);
    }

  
    DateOnly nextDay =
        GetNextWorkingDay(centerName, registrationDate);

    return nextDay.ToDateTime(openingTime);
}










string getZoneId(string formatOrigin)
{
    return formatOrigin switch
    {
        "Berlin" => "Europe/Berlin",
        "Cairo" => " Africa/Cairo",
        "Dubai" => "Asia/Dubai",
        _ => throw new ArgumentException("Unknown origin")
    };

}

bool IsWorkingDay(string centerName, DateOnly date)
{
    DayOfWeek day = date.DayOfWeek;

    return centerName switch
    {
        "Berlin" => day != DayOfWeek.Saturday &&
                    day != DayOfWeek.Sunday,

        "Cairo" => day != DayOfWeek.Friday &&
                   day != DayOfWeek.Saturday,

        "Dubai" => day != DayOfWeek.Sunday,

        _ => throw new ArgumentException("Unknown center")
    };
}


TimeOnly GetOpeningTime(string centerName)
{
    return centerName switch
    {
        "Berlin" => new TimeOnly(8, 0),
        "Cairo" => new TimeOnly(9, 0),
        "Dubai" => new TimeOnly(8, 0),
        _ => throw new ArgumentException("Unknown center")
    };
}

TimeOnly GetCutoffTime(string centerName)
{
    return centerName switch
    {
        "Berlin" => new TimeOnly(15, 0),
        "Cairo" => new TimeOnly(14, 0),
        "Dubai" => new TimeOnly(16, 0),
        _ => throw new ArgumentException("Unknown center")
    };
}


DateOnly GetNextWorkingDay(string centerName, DateOnly registrationDate)
{
    DateOnly nextDay = registrationDate.AddDays(1);

    while (!IsWorkingDay(centerName, nextDay))
    {
        nextDay = nextDay.AddDays(1);
    }

    return nextDay;
}


int GetDeliveryDays(string category)
{
    return category switch
    {
        "Express" => 1,
        "Standard" => 3,
        "Heavy Cargo" => 5,
        _ => throw new ArgumentException("Unknown category")
    };
}

TimeOnly GetClosingTime(string centerName)
{
    return centerName switch
    {
        "Berlin" => new TimeOnly(17, 0),
        "Cairo" => new TimeOnly(16, 0),
        "Dubai" => new TimeOnly(18, 0),
        _ => throw new ArgumentException("Unknown center")
    };
}

DateTime CalculateDeliveryDeadline(
    string destinationCenter,
    string category,
    DateTime dispatchDestinationTime)
{
    int deliveryDays = GetDeliveryDays(category);

    DateOnly currentDate =
        DateOnly.FromDateTime(dispatchDestinationTime);

    int countedDays = 0;

    while (countedDays < deliveryDays)
    {
        currentDate = currentDate.AddDays(1);

        if (IsWorkingDay(destinationCenter, currentDate))
        {
            countedDays++;
        }
    }

    TimeOnly closingTime = GetClosingTime(destinationCenter);

    return currentDate.ToDateTime(closingTime);
}



























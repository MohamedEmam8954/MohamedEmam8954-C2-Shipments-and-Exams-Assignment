
using System.Globalization;
using System.Text;

DateTime currentUtc = new DateTime(
    2026, 12, 24, 15, 0, 0,
    DateTimeKind.Utc
);


// 09 GENERAL MANAGER - DAILY DATA

StringBuilder shipmentsList = new StringBuilder();

int shipmentCount = 0;

int scheduledCount = 0;
int inTransitCount = 0;
int overdueCount = 0;
int deliveredOnTimeCount = 0;
int deliveredLateCount = 0;

TimeSpan totalTripTime = TimeSpan.Zero;
int deliveredCount = 0;


// PROCESS MULTIPLE SHIPMENTS

while (true)
{
    // 01 REGISTRATION DESK

    string acceptanceShFormat = "";

    while (true)
    {
        Console.WriteLine("Shipment reference:");
        string? shipmentReferenceInput = Console.ReadLine()?.Trim();

        if (shipmentReferenceInput is null ||
            !shipmentReferenceInput.StartsWith(
                "SH-",
                StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Invalid reference. Use SH- and 4 digits.");
            continue;
        }

        string[] shipReferenceAndDigit = shipmentReferenceInput.Split('-');

        if (shipReferenceAndDigit.Length != 2 ||
            shipReferenceAndDigit[1].Length != 4 ||
            !shipReferenceAndDigit[1].All(char.IsDigit))
        {
            Console.WriteLine("Invalid reference. Use SH- and 4 digits.");
            continue;
        }

        acceptanceShFormat =
            "SH-" + shipReferenceAndDigit[1];

        break;
    }


    // 02 CUSTOMER SERVICE

    string customerNameFormat = "";

    while (true)
    {
        Console.WriteLine("Customer name:");
        string? customerNameInput = Console.ReadLine()?.Trim();

        bool isValidCustomer =
            !string.IsNullOrWhiteSpace(customerNameInput) &&
            customerNameInput.All(c => char.IsLetter(c) || c == ' ');

        if (!isValidCustomer)
        {
            Console.WriteLine("Invalid name. Use letters and spaces only.");
            continue;
        }

        string removeCenterSpaces = string.Join(
            " ",
            customerNameInput!.Split(
                ' ',
                StringSplitOptions.RemoveEmptyEntries
            )
        );

        customerNameFormat =
            CultureInfo.CurrentCulture.TextInfo.ToTitleCase(
                removeCenterSpaces.ToLower()
            );

        break;
    }


    // 03 ORIGIN

    string formatOrigin = "";

    while (true)
    {
        Console.WriteLine("Origin (Berlin / Cairo / Dubai):");
        string? originInput = Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(originInput))
        {
            Console.WriteLine("Unknown center. Enter Berlin, Cairo or Dubai.");
            continue;
        }

        originInput = originInput.ToLower();

        if (originInput != "berlin" &&
            originInput != "cairo" &&
            originInput != "dubai")
        {
            Console.WriteLine("Unknown center. Enter Berlin, Cairo or Dubai.");
            continue;
        }

        formatOrigin =
            CultureInfo.CurrentCulture.TextInfo.ToTitleCase(originInput);

        break;
    }


    // DESTINATION

    string destinationFormat = "";

    while (true)
    {
        Console.WriteLine("Destination (Berlin / Cairo / Dubai):");
        string? destinationInput = Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(destinationInput))
        {
            Console.WriteLine("Destination is required.");
            continue;
        }

        destinationInput = destinationInput.ToLower();

        if (destinationInput != "berlin" &&
            destinationInput != "cairo" &&
            destinationInput != "dubai")
        {
            Console.WriteLine("Unknown center. Enter Berlin, Cairo or Dubai.");
            continue;
        }

        destinationFormat =
            CultureInfo.CurrentCulture.TextInfo.ToTitleCase(destinationInput);

        if (destinationFormat == formatOrigin)
        {
            Console.WriteLine("Destination must be different from origin.");
            continue;
        }

        break;
    }


    // CATEGORY

    string categoryFormat = "";

    while (true)
    {
        Console.WriteLine("Category (Express / Standard / Heavy Cargo):");
        string? categoryInput = Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(categoryInput))
        {
            Console.WriteLine("Category is required.");
            continue;
        }

        categoryInput = categoryInput.ToLower();

        if (categoryInput != "express" &&
            categoryInput != "standard" &&
            categoryInput != "heavy cargo")
        {
            Console.WriteLine("Unknown category.");
            continue;
        }

        categoryFormat =
            CultureInfo.CurrentCulture.TextInfo.ToTitleCase(categoryInput);

        break;
    }


    // 04 REGISTRATION DATE AND TIME

    DateOnly dateFormat;
    TimeOnly timeFormat;
    DateTime registrationDateTime;

    TimeZoneInfo originTimeZone =
        TimeZoneInfo.FindSystemTimeZoneById(GetZoneId(formatOrigin));

    while (true)
    {
        Console.WriteLine("Registration date (yyyy-MM-dd):");
        string? dateInput = Console.ReadLine();

        Console.WriteLine("Registration time (HH:mm):");
        string? timeInput = Console.ReadLine();

        bool isValidDate = DateOnly.TryParseExact(
            dateInput,
            "yyyy-MM-dd",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out DateOnly registrationDate
        );

        bool isValidTime = TimeOnly.TryParseExact(
            timeInput,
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

        registrationDateTime =
            registrationDate.ToDateTime(registrationTime);

        if (originTimeZone.IsInvalidTime(registrationDateTime))
        {
            Console.WriteLine("This time does not exist. Enter another time.");
            continue;
        }

        if (originTimeZone.IsAmbiguousTime(registrationDateTime))
        {
            Console.WriteLine("This time happens twice. Enter another time.");
            continue;
        }

        dateFormat = registrationDate;
        timeFormat = registrationTime;

        break;
    }


    // 05 OPERATIONS MANAGER

    // Calculate dispatch time in origin local time
    DateTime dispatchTime = CalculateDispatchTime(
        formatOrigin,
        dateFormat,
        timeFormat
    );

    // Convert dispatch time to UTC
    DateTime dispatchUtc = TimeZoneInfo.ConvertTimeToUtc(
        dispatchTime,
        originTimeZone
    );

    // Destination time zone
    TimeZoneInfo destinationTimeZone =
        TimeZoneInfo.FindSystemTimeZoneById(
            GetZoneId(destinationFormat)
        );

    // Convert dispatch UTC to destination local time
    DateTime dispatchDestinationTime =
        TimeZoneInfo.ConvertTimeFromUtc(
            dispatchUtc,
            destinationTimeZone
        );


    // 06 CUSTOMER SERVICE

    // Calculate deadline using destination working days
    DateTime deadline = CalculateDeliveryDeadline(
        destinationFormat,
        categoryFormat,
        dispatchDestinationTime
    );

    // Convert deadline to UTC
    DateTime deadlineUtc = TimeZoneInfo.ConvertTimeToUtc(
        deadline,
        destinationTimeZone
    );


    // 07 TRACKING TEAM

    bool isDelivered;

    while (true)
    {
        Console.WriteLine("Has the shipment been delivered? (yes/no)");
        string? deliveredInput = Console.ReadLine()?.Trim().ToLower();

        if (deliveredInput == "yes")
        {
            isDelivered = true;
            break;
        }

        if (deliveredInput == "no")
        {
            isDelivered = false;
            break;
        }

        Console.WriteLine("Please enter yes or no.");
    }


    DateTime? deliveryUtc = null;
    DateTime? deliveryLocalTime = null;

    if (isDelivered)
    {
        while (true)
        {
            Console.WriteLine("Delivery date (yyyy-MM-dd):");
            string? deliveryDateInput = Console.ReadLine();

            Console.WriteLine("Delivery time (HH:mm):");
            string? deliveryTimeInput = Console.ReadLine();

            bool isValidDeliveryDate = DateOnly.TryParseExact(
                deliveryDateInput,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateOnly deliveryDate
            );

            bool isValidDeliveryTime = TimeOnly.TryParseExact(
                deliveryTimeInput,
                "HH:mm",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out TimeOnly deliveryTime
            );

            if (!isValidDeliveryDate || !isValidDeliveryTime)
            {
                Console.WriteLine("Invalid date or time.");
                continue;
            }

            DateTime localDeliveryDateTime =
                deliveryDate.ToDateTime(deliveryTime);

            if (destinationTimeZone.IsInvalidTime(localDeliveryDateTime) ||
                destinationTimeZone.IsAmbiguousTime(localDeliveryDateTime))
            {
                Console.WriteLine("Invalid date or time.");
                continue;
            }

            DateTime convertedDeliveryUtc =
                TimeZoneInfo.ConvertTimeToUtc(
                    localDeliveryDateTime,
                    destinationTimeZone
                );

            if (convertedDeliveryUtc < dispatchUtc ||
                convertedDeliveryUtc > currentUtc)
            {
                Console.WriteLine("Delivery time is not possible.");
                continue;
            }

            deliveryLocalTime = localDeliveryDateTime;
            deliveryUtc = convertedDeliveryUtc;

            break;
        }
    }


    // Calculate shipment status

    string shipmentStatus = GetShipmentStatus(
        isDelivered,
        dispatchUtc,
        deadlineUtc,
        currentUtc,
        deliveryUtc
    );


    // Calculate trip duration if delivered

    TimeSpan? tripTime = null;

    if (isDelivered && deliveryUtc.HasValue)
    {
        tripTime = CalculateTripTime(
            dispatchUtc,
            deliveryUtc.Value
        );
    }


    // 08 OPERATIONS MANAGER - SHIPMENT REPORT

    StringBuilder report = new StringBuilder();

    report.AppendLine("========================================");
    report.AppendLine("SHIPMENT REPORT");
    report.AppendLine("========================================");

    report.Append("Reference".PadRight(17))
        .Append(": ")
        .AppendLine(acceptanceShFormat);

    report.Append("Customer".PadRight(17))
        .Append(": ")
        .AppendLine(customerNameFormat);

    report.Append("Route".PadRight(17))
        .Append(": ")
        .AppendLine($"{formatOrigin} to {destinationFormat}");

    report.Append("Category".PadRight(17))
        .Append(": ")
        .AppendLine(categoryFormat);

    report.Append("Registered".PadRight(17))
        .Append(": ")
        .AppendLine($"{registrationDateTime:yyyy-MM-dd HH:mm} ({formatOrigin})");

    report.Append("Dispatch".PadRight(17))
        .Append(": ")
        .AppendLine($"{dispatchTime:yyyy-MM-dd HH:mm} ({formatOrigin})");

    report.Append("Dispatch UTC".PadRight(17))
        .Append(": ")
        .AppendLine($"{dispatchUtc:yyyy-MM-dd HH:mm} UTC");

    report.Append("Destination Time".PadRight(17))
        .Append(": ")
        .AppendLine($"{dispatchDestinationTime:yyyy-MM-dd HH:mm} ({destinationFormat})");

    report.Append("Deadline".PadRight(17))
        .Append(": ")
        .AppendLine($"{deadline:yyyy-MM-dd HH:mm} ({destinationFormat})");


    // Delivered information

    report.Append("Delivered".PadRight(17))
        .Append(": ");

    if (isDelivered && deliveryLocalTime.HasValue)
    {
        report.AppendLine(
            $"{deliveryLocalTime.Value:yyyy-MM-dd HH:mm} ({destinationFormat})"
        );

        // Trip Time

        if (tripTime.HasValue)
        {
            int days = tripTime.Value.Days;
            int hours = tripTime.Value.Hours;
            int minutes = tripTime.Value.Minutes;

            string dayText = days == 1 ? "day" : "days";
            string hourText = hours == 1 ? "hour" : "hours";
            string minuteText = minutes == 1 ? "minute" : "minutes";

            report.Append("Trip Time".PadRight(17))
                .Append(": ")
                .AppendLine(
                    $"{days} {dayText}, {hours} {hourText}, {minutes} {minuteText}"
                );
        }
    }
    else
    {
        report.AppendLine("not delivered yet");
    }


    // Status

    report.Append("Status".PadRight(17))
        .Append(": ")
        .AppendLine(shipmentStatus);

    report.AppendLine("========================================");


    // Print shipment report one time

    Console.WriteLine(report.ToString());


    // 09 GENERAL MANAGER - ADD SHIPMENT TO DAILY LIST

    shipmentCount++;

    shipmentsList.AppendLine(
        $"{shipmentCount}. {acceptanceShFormat} | " +
        $"{customerNameFormat} | " +
        $"{formatOrigin} to {destinationFormat} | " +
        $"{shipmentStatus}"
    );


    // Count shipment status

    switch (shipmentStatus)
    {
        case "Scheduled":
            scheduledCount++;
            break;

        case "In Transit":
            inTransitCount++;
            break;

        case "Overdue":
            overdueCount++;
            break;

        case "Delivered on Time":
            deliveredOnTimeCount++;
            break;

        case "Delivered Late":
            deliveredLateCount++;
            break;
    }


    // Calculate total trip time for delivered shipments

    if (isDelivered && tripTime.HasValue)
    {
        totalTripTime += tripTime.Value;
        deliveredCount++;
    }


    // Ask for another shipment

    Console.WriteLine();
    Console.Write("Add another shipment? (yes/no): ");

    string? answer = Console.ReadLine()?.Trim().ToLower();

    while (answer != "yes" && answer != "no")
    {
        Console.Write("Please enter yes or no: ");
        answer = Console.ReadLine()?.Trim().ToLower();
    }

    if (answer == "no")
    {
        break;
    }
}


// 09 GENERAL MANAGER - DAILY SUMMARY

shipmentsList.Insert(
    0,
    $"SHIPMENTS TODAY: {shipmentCount}{Environment.NewLine}"
);


// Status counts

shipmentsList.AppendLine(
    "Scheduled".PadRight(17) + ": " + scheduledCount
);

shipmentsList.AppendLine(
    "In Transit".PadRight(17) + ": " + inTransitCount
);

shipmentsList.AppendLine(
    "Overdue".PadRight(17) + ": " + overdueCount
);

shipmentsList.AppendLine(
    "Delivered on Time".PadRight(17) + ": " + deliveredOnTimeCount
);

shipmentsList.AppendLine(
    "Delivered Late".PadRight(17) + ": " + deliveredLateCount
);


// Average trip time

if (deliveredCount > 0)
{
    TimeSpan averageTripTime = TimeSpan.FromTicks(
        totalTripTime.Ticks / deliveredCount
    );

    int days = averageTripTime.Days;
    int hours = averageTripTime.Hours;
    int minutes = averageTripTime.Minutes;

    string dayText = days == 1 ? "day" : "days";
    string hourText = hours == 1 ? "hour" : "hours";
    string minuteText = minutes == 1 ? "minute" : "minutes";

    shipmentsList.AppendLine(
        "Average trip time".PadRight(17) +
        $": {days} {dayText}, {hours} {hourText}, " +
        $"{minutes} {minuteText}"
    );
}
else
{
    shipmentsList.AppendLine(
        "Average trip time".PadRight(17) + ": N/A"
    );
}


// Print daily summary one time

Console.WriteLine();
Console.WriteLine(shipmentsList.ToString());


// METHODS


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


string GetZoneId(string centerName)
{
    return centerName switch
    {
        "Berlin" => "Europe/Berlin",
        "Cairo" => "Africa/Cairo",
        "Dubai" => "Asia/Dubai",
        _ => throw new ArgumentException("Unknown center")
    };
}


bool IsWorkingDay(string centerName, DateOnly date)
{
    DayOfWeek day = date.DayOfWeek;

    return centerName switch
    {
        "Berlin" =>
            day != DayOfWeek.Saturday &&
            day != DayOfWeek.Sunday,

        "Cairo" =>
            day != DayOfWeek.Friday &&
            day != DayOfWeek.Saturday,

        "Dubai" =>
            day != DayOfWeek.Sunday,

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


DateOnly GetNextWorkingDay(string centerName, DateOnly currentDate)
{
    DateOnly nextDay = currentDate.AddDays(1);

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


string GetShipmentStatus(
    bool isDelivered,
    DateTime dispatchUtc,
    DateTime deadlineUtc,
    DateTime currentUtc,
    DateTime? deliveryUtc)
{
    if (isDelivered)
    {
        if (!deliveryUtc.HasValue)
        {
            throw new ArgumentException("Delivery time is required.");
        }

        return deliveryUtc.Value <= deadlineUtc
            ? "Delivered on Time"
            : "Delivered Late";
    }

    if (currentUtc < dispatchUtc)
    {
        return "Scheduled";
    }

    if (currentUtc <= deadlineUtc)
    {
        return "In Transit";
    }

    return "Overdue";
}


TimeSpan CalculateTripTime(
    DateTime dispatchUtc,
    DateTime deliveryUtc)
{
    return deliveryUtc - dispatchUtc;
}

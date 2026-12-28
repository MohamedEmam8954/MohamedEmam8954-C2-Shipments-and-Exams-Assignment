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
    TimeOnly hourFormat;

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
        hourFormat = registrationTime;

        string zoneId = formatOrigin switch
        {
            "Berlin" => "W. Europe Standard Time",
            "Cairo" => "Egypt Standard Time",
            "Dubai" => "Arabian Standard Time",
            _ => throw new ArgumentException("Unknown origin")
        };

        TimeZoneInfo timeZoneInfo =
            TimeZoneInfo.FindSystemTimeZoneById(zoneId);

        DateTime datetime = dateFormat.ToDateTime(hourFormat);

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







































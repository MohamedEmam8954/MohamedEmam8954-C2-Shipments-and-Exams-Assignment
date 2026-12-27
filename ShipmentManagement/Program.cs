using System.Globalization;
using System.Text;

while (true)
{

    //    // 01 REGISTRATION DESK
    //    Console.WriteLine("Shipment reference: ");
    //    string? shipmentReferenceInput = Console.ReadLine();
    //    string acceptanceShFormat = "";
    //    if (shipmentReferenceInput is not null)
    //    {

    //        if (!shipmentReferenceInput.ToLower().Contains("sh-"))
    //        {
    //            Console.WriteLine("Invalid reference. Use SH- and 4 digits.");

    //        }
    //        else
    //        {
    //            string[] shipReferenceAndDigit = shipmentReferenceInput.Split('-');

    //            if (!shipReferenceAndDigit[1].All(char.IsDigit) || shipReferenceAndDigit[1].Length != 4)
    //            {
    //                Console.WriteLine("Invalid reference. Use SH- and 4 digits.");
    //            }
    //            else
    //            {
    //                string makeShCaptial = shipReferenceAndDigit[0].ToUpper();
    //                acceptanceShFormat = makeShCaptial + '-' + shipReferenceAndDigit[1];

    //                Console.WriteLine(acceptanceShFormat);

    //            }         
    //        }

    //}
    //    else
    //    {
    //        Console.WriteLine("shipmentReference  Can't be Null");
    //    }

    // 02 CUSTOMER SERVICE

    //   Console.WriteLine("Customer name:");
    //   string?customerNameInput = Console.ReadLine()?.Trim();
    //   bool isValidCustomer = !String.IsNullOrWhiteSpace(customerNameInput)&& customerNameInput.All(c=>char.IsLetter(c)||c==' ');
    //var customerNameFormat = new StringBuilder();

    //   if(!isValidCustomer)
    //   {
    //       Console.WriteLine(" Invalid name. Use letters and spaces only.");
    //   }
    //   else
    //   {
    //       string removeCenterSpaces = String.Join(" ", customerNameInput!.Split(' ', StringSplitOptions.RemoveEmptyEntries));
    //       customerNameFormat.Append(CultureInfo.CurrentCulture.TextInfo.ToTitleCase(removeCenterSpaces!.ToLower()));
    //   }


    //03 Every shipment has a route and a category

    // origin

    Console.WriteLine("Origin:");

    string? originInput = Console.ReadLine();
    string formatOrigin = "";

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


        }

    }

    //  destination
    Console.WriteLine("Destination: ");

    string? destinationInputFormat = Console.ReadLine();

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
        }
    }

    // CATEGORY
    Console.WriteLine("Category (Express / Standard / Heavy Cargo):");

    string? categoryInputFormat = Console.ReadLine();

    bool isValidcategory = !string.IsNullOrWhiteSpace(categoryInputFormat);

    if(!isValidcategory)
    {
        Console.WriteLine("the category  is Required");
    }
    else
    {
        categoryInputFormat = categoryInputFormat!.ToLower();
        if(categoryInputFormat!="express"&&categoryInputFormat!="standard"&&categoryInputFormat!="heavy cargo")
        {
            Console.WriteLine("Unknown category");

        }
        

    }





























}
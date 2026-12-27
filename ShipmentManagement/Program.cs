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

    Console.WriteLine("Customer name:");
    string?customerNameInput = Console.ReadLine()?.Trim();
    bool isValid = !String.IsNullOrWhiteSpace(customerNameInput)&& customerNameInput.All(c=>char.IsLetter(c)||c==' ');
 var customerNameFormat = new StringBuilder();

    if(!isValid)
    {
        Console.WriteLine(" Invalid name. Use letters and spaces only.");
    }
    else
    {
        string removeCenterSpaces = String.Join(" ", customerNameInput.Split(' ', StringSplitOptions.RemoveEmptyEntries));
        customerNameFormat.Append(CultureInfo.CurrentCulture.TextInfo.ToTitleCase(removeCenterSpaces!.ToLower()));
      

        
    }

    


   










}
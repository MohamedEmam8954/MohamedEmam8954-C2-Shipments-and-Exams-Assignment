while(true)
{
    Console.WriteLine("Shipment reference: ");
    string? shipmentReferenceInput = Console.ReadLine();

    string acceptanceShFormat = "";

    if (shipmentReferenceInput is not null)
    {
       
        if (!shipmentReferenceInput.ToLower().Contains("sh-"))
        {
            Console.WriteLine("Invalid reference. Use SH- and 4 digits.");
           
        }
        else
        {
            string[] shipReferenceAndDigit = shipmentReferenceInput.Split('-');

            if (!shipReferenceAndDigit[1].Any(char.IsDigit) || shipReferenceAndDigit[1].Length != 4)
            {
                Console.WriteLine("Invalid reference. Use SH- and 4 digits.");
            }
            string makeShCaptial = shipReferenceAndDigit[0].ToUpper();
            acceptanceShFormat = makeShCaptial + '-' + shipReferenceAndDigit[1];

            Console.WriteLine(acceptanceShFormat);

         
        }
     
}
    else
    {
        Console.WriteLine("shipmentReference  Can't be Null");
    }








}
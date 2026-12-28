
using System.Globalization;

string? ExamInput;
DateOnly? examDate;
TimeOnly? examTime;
TimeSpan duration;
string? answerKey;
String answerWithUpperCase="";
DateTime? dateTime;
DateTime? startUtc;
DateTime? endUtc;
int numberOfQuestions ;
string locationZone = "";
DateTime localtimeStart,localTimeEnd;


TimeZoneInfo timeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Berlin");


while (true)
{

    Console.WriteLine("Exam title: ");
     ExamInput = Console.ReadLine();
    bool isValid = !string.IsNullOrWhiteSpace(ExamInput);
    if(!isValid)
    {
        Console.WriteLine("Title cannot be empty.");
        continue;
    }

    break;

}



while (true)
{
    // exam date
    Console.WriteLine("Exam date in Germany (yyyy-MM-dd):");
    string examDateInput = Console.ReadLine();
    bool isValidDate = DateOnly.TryParseExact(examDateInput, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly assignExamDate);
    Console.WriteLine("Exam time in Germany (HH:mm):");
    string? examTimeInput = Console.ReadLine();
    bool isValidTime = TimeOnly.TryParseExact(examTimeInput, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out TimeOnly assignExamTime);

    if (!isValidDate||!isValidTime)
    {
        Console.WriteLine("Invalid date or time.");
        continue;

    }

    examDate = assignExamDate;
    examTime = assignExamTime;
    dateTime = examDate.Value.ToDateTime(examTime.Value);
 
    if(timeZone.IsInvalidTime(dateTime.Value))
    {
        Console.WriteLine("This time does not exist. Enter another time.");
        continue;
    }

    if(timeZone.IsAmbiguousTime(dateTime.Value))
    {
        Console.WriteLine("This time happens twice. Enter another time..");
        continue;
    }    

    break;

}
        



while(true)
{
    // duration 
    Console.WriteLine("Duration in minutes (1-480):");
    string? durationInput = Console.ReadLine();
    bool isValid = int.TryParse(
     durationInput,
     out int convertDuration
 );

    
    if(isValid&&convertDuration>=1&&convertDuration<=480)
    {
      duration  = TimeSpan.FromMinutes(convertDuration);
        break;

    }
    else
    {
        Console.WriteLine(" Invalid duration.");

    }
    
}
while (true)
{
    int ck = 0;

    Console.WriteLine("Answer key:");
    answerKey = Console.ReadLine();

    bool isValid = !string.IsNullOrWhiteSpace(answerKey);

    if (!isValid)
    {
        Console.WriteLine("Invalid answer key. Use the letters A to D only.");
        continue;
    }

    answerKey = answerKey.Replace(" ", "").ToUpper();
  

    for (int answer = 0; answer < answerKey.Length; answer++)
    {
        char toUpper = char.ToUpper(answerKey[answer]);

        if (toUpper != 'A' &&
            toUpper != 'B' &&
            toUpper != 'C' &&
            toUpper != 'D')
        {
            ck = 1;
            break;
        }
        else
        {
            answerWithUpperCase += toUpper;
        }
    }

    if (ck == 1)
    {
        Console.WriteLine("Invalid answer key. Use the letters A to D only.");
        continue;
    }

    numberOfQuestions = answerWithUpperCase.Length;

    break;
}

startUtc = TimeZoneInfo.ConvertTimeToUtc(dateTime.Value, timeZone);
endUtc = startUtc.Value.Add(duration);
DateTime startlogin= startUtc.Value.AddMinutes(-30);
DateTime endLogin = startUtc.Value.AddMinutes(15);

DateTime germanyStart = dateTime.Value;
DateTime germanyEnd = TimeZoneInfo.ConvertTimeFromUtc(endUtc.Value, timeZone);



Console.WriteLine();

Console.WriteLine($"Exam          : {ExamInput}");

Console.WriteLine(
    $"Germany       : {germanyStart.ToString("yyyy-MM-dd HH:mm")} to {germanyEnd.ToString("yyyy-MM-dd HH:mm")}"
);

Console.WriteLine(
    $"UTC           : {startUtc.Value.ToString("yyyy-MM-dd HH:mm")} to {endUtc.Value.ToString("yyyy-MM-dd HH:mm")}"
);

Console.WriteLine(
    $"Login opens   : {startlogin.ToString("yyyy-MM-dd HH:mm")} UTC"
);

Console.WriteLine(
    $"Login closes  : {endLogin.ToString("yyyy-MM-dd HH:mm")} UTC"
);

string customerNameFormat = "";

while (true)
{
    Console.WriteLine("Candidate full name:");
    string? customerNameInput = Console.ReadLine()?.Trim();

    bool isValidCustomer =
        !string.IsNullOrWhiteSpace(customerNameInput) &&
        customerNameInput.All(c => char.IsLetter(c) || c == ' ');

    if (!isValidCustomer)
    {
        Console.WriteLine("Invalid name. Enter first and last name, letters only.");
        continue;
    }

    string removeCenterSpaces = string.Join(
        " ",
        customerNameInput!.Split(
            ' ',
            StringSplitOptions.RemoveEmptyEntries
        )
    );

    string[] nameParts = removeCenterSpaces.Split(' ');

    if (nameParts.Length < 2)
    {
        Console.WriteLine("Invalid name. Enter first and last name, letters only.");
        continue;
    }

    customerNameFormat =
        CultureInfo.CurrentCulture.TextInfo.ToTitleCase(
            removeCenterSpaces.ToLower()
        );

    break;
}


while (true)
{
    Console.WriteLine("Location (1 Germany, 2 Egypt, 3 UAE, 4 New York):");
    string locationInput = Console.ReadLine();
    bool isValid = int.TryParse(locationInput,out int locationNumber);
    if(isValid&&locationNumber>=1&&locationNumber<=4)
    {
        locationZone = GetZoneId(locationNumber);
        TimeZoneInfo timeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById(locationZone);

        localtimeStart = TimeZoneInfo.ConvertTimeFromUtc(startUtc.Value, timeZoneInfo);

        localTimeEnd = TimeZoneInfo.ConvertTimeFromUtc(endUtc.Value, timeZoneInfo);



        break;


    }
    else
    {
        Console.WriteLine("Invalid location. Enter a number from 1 to 4.");
    }

   
}

Console.WriteLine(
    $"Local exam start: {localtimeStart.ToString("yyyy-MM-dd HH:mm zzz")}");

Console.WriteLine(
    $"Local exam end  : {localTimeEnd.ToString("yyyy-MM-dd HH:mm zzz")}");


string GetZoneId(int locationNumber)
{
    return locationNumber switch
    {
        1 => "Europe/Berlin",
        2 => "Africa/Cairo",
        3 => "Asia/Dubai",
        4 => "America/New_York",
        _ => throw new ArgumentException("Unknown location")
    };
}









using System;
using System.Globalization;
using System.Text;

// ==========================================
// EXAM SETUP
// ==========================================

string? examInput;
DateOnly examDate;
TimeOnly examTime;
TimeSpan duration;
string answerKey = "";
int numberOfQuestions;
string locationZone = "";

DateTime examDateTime;

TimeZoneInfo germanyZone =
    TimeZoneInfo.FindSystemTimeZoneById("Europe/Berlin");

// ==========================================
// TASK 01 - EXAM TITLE
// ==========================================

while (true)
{
    Console.WriteLine("Exam title:");
    examInput = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(examInput))
    {
        Console.WriteLine("Title cannot be empty.");
        continue;
    }

    examInput = examInput.Trim();
    break;
}

// ==========================================
// TASK 02 - EXAM DATE AND TIME
// ==========================================

while (true)
{
    Console.WriteLine("Exam date in Germany (yyyy-MM-dd):");
    string? examDateInput = Console.ReadLine();

    bool isValidDate = DateOnly.TryParseExact(
        examDateInput,
        "yyyy-MM-dd",
        CultureInfo.InvariantCulture,
        DateTimeStyles.None,
        out DateOnly convertedDate
    );

    Console.WriteLine("Exam time in Germany (HH:mm):");
    string? examTimeInput = Console.ReadLine();

    bool isValidTime = TimeOnly.TryParseExact(
        examTimeInput,
        "HH:mm",
        CultureInfo.InvariantCulture,
        DateTimeStyles.None,
        out TimeOnly convertedTime
    );

    if (!isValidDate || !isValidTime)
    {
        Console.WriteLine("Invalid date or time.");
        continue;
    }

    examDateTime = convertedDate.ToDateTime(convertedTime);

    if (germanyZone.IsInvalidTime(examDateTime))
    {
        Console.WriteLine("This time does not exist. Enter another time.");
        continue;
    }

    if (germanyZone.IsAmbiguousTime(examDateTime))
    {
        Console.WriteLine("This time happens twice. Enter another time.");
        continue;
    }

    examDate = convertedDate;
    examTime = convertedTime;

    break;
}

// ==========================================
// TASK 03 - EXAM DURATION
// ==========================================

while (true)
{
    Console.WriteLine("Duration in minutes (1-480):");

    string? durationInput = Console.ReadLine();

    bool isValid = int.TryParse(
        durationInput,
        out int convertedDuration
    );

    if (isValid && convertedDuration >= 1 && convertedDuration <= 480)
    {
        duration = TimeSpan.FromMinutes(convertedDuration);
        break;
    }

    Console.WriteLine("Invalid duration.");
}

// ==========================================
// TASK 04 - ANSWER KEY
// ==========================================

while (true)
{
    Console.WriteLine("Answer key:");

    string? answerInput = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(answerInput))
    {
        Console.WriteLine("Invalid answer key. Use the letters A to D only.");
        continue;
    }

    string cleanedAnswer = answerInput
        .Replace(" ", "")
        .ToUpperInvariant();

    bool isValid = true;

    for (int i = 0; i < cleanedAnswer.Length; i++)
    {
        if (cleanedAnswer[i] != 'A' &&
            cleanedAnswer[i] != 'B' &&
            cleanedAnswer[i] != 'C' &&
            cleanedAnswer[i] != 'D')
        {
            isValid = false;
            break;
        }
    }

    if (!isValid)
    {
        Console.WriteLine("Invalid answer key. Use the letters A to D only.");
        continue;
    }

    answerKey = cleanedAnswer;
    numberOfQuestions = answerKey.Length;

    break;
}

// ==========================================
// TASK 05 - EXAM TIME CONVERSION
// ==========================================

DateTime startUtc =
    TimeZoneInfo.ConvertTimeToUtc(examDateTime, germanyZone);

DateTime endUtc = startUtc.Add(duration);

DateTime loginOpensUtc = startUtc.AddMinutes(-30);
DateTime loginClosesUtc = startUtc.AddMinutes(15);

DateTime germanyStart = examDateTime;

DateTime germanyEnd =
    TimeZoneInfo.ConvertTimeFromUtc(endUtc, germanyZone);

Console.WriteLine();

Console.WriteLine($"Exam          : {examInput}");

Console.WriteLine(
    $"Germany       : {germanyStart:yyyy-MM-dd HH:mm} to {germanyEnd:yyyy-MM-dd HH:mm}"
);

Console.WriteLine(
    $"UTC           : {startUtc:yyyy-MM-dd HH:mm} to {endUtc:yyyy-MM-dd HH:mm}"
);

Console.WriteLine(
    $"Login opens   : {loginOpensUtc:yyyy-MM-dd HH:mm} UTC"
);

Console.WriteLine(
    $"Login closes  : {loginClosesUtc:yyyy-MM-dd HH:mm} UTC"
);

// ==========================================
// TASK 12 - CANDIDATE SUPPORT
// ==========================================

StringBuilder candidatesList = new StringBuilder();

int totalCandidates = 0;
int acceptedCandidates = 0;
int rejectedCandidates = 0;
int passedCandidates = 0;
int failedCandidates = 0;
int invalidSubmissions = 0;

int certificateCounter = 0;

double totalScore = 0;
double highestScore = 0;

while (true)
{
    totalCandidates++;

    Console.WriteLine();
    Console.WriteLine("========================================");
    Console.WriteLine($"CANDIDATE {totalCandidates}");
    Console.WriteLine("========================================");

    // --------------------------------------
    // Candidate name
    // --------------------------------------

    string candidateName = "";

    while (true)
    {
        Console.WriteLine("Candidate full name:");

        string? customerNameInput = Console.ReadLine()?.Trim();

        bool isValidCustomer =
            !string.IsNullOrWhiteSpace(customerNameInput) &&
            customerNameInput.All(
                c => char.IsLetter(c) || c == ' '
            );

        if (!isValidCustomer)
        {
            Console.WriteLine(
                "Invalid name. Enter first and last name, letters only."
            );

            continue;
        }

        string cleanedName = string.Join(
            " ",
            customerNameInput!.Split(
                ' ',
                StringSplitOptions.RemoveEmptyEntries
            )
        );

        string[] nameParts = cleanedName.Split(' ');

        if (nameParts.Length < 2)
        {
            Console.WriteLine(
                "Invalid name. Enter first and last name, letters only."
            );

            continue;
        }

        candidateName =
            CultureInfo.CurrentCulture.TextInfo.ToTitleCase(
                cleanedName.ToLower()
            );

        break;
    }

    // --------------------------------------
    // Candidate location
    // --------------------------------------

    TimeZoneInfo candidateZone;

    string candidateLocation = "";

    while (true)
    {
        Console.WriteLine(
            "Location (1 Germany, 2 Egypt, 3 UAE, 4 New York):"
        );

        string? locationInput = Console.ReadLine();

        bool isValid = int.TryParse(
            locationInput,
            out int locationNumber
        );

        if (isValid && locationNumber >= 1 && locationNumber <= 4)
        {
            locationZone = GetZoneId(locationNumber);

            candidateZone =
                TimeZoneInfo.FindSystemTimeZoneById(locationZone);

            candidateLocation = GetLocationName(locationNumber);

            break;
        }

        Console.WriteLine(
            "Invalid location. Enter a number from 1 to 4."
        );
    }

    DateTime localtimeStart =
        TimeZoneInfo.ConvertTimeFromUtc(startUtc, candidateZone);

    DateTime localTimeEnd =
        TimeZoneInfo.ConvertTimeFromUtc(endUtc, candidateZone);

    Console.WriteLine(
        $"Local exam start: {FormatLocalTime(startUtc, candidateZone)}"
    );

    Console.WriteLine(
        $"Local exam end  : {FormatLocalTime(endUtc, candidateZone)}"
    );

    // ======================================
    // TASK 13 - EXAM SUPERVISOR
    // ======================================

    Console.WriteLine();
    Console.WriteLine("Login time in your local time (yyyy-MM-dd HH:mm):");

    DateTime loginLocalTime;

    while (true)
    {
        string? loginInput = Console.ReadLine();

        if (!TryConvertLocalTime(
            loginInput,
            candidateZone,
            out loginLocalTime))
        {
            Console.WriteLine("Invalid date or time.");
            continue;
        }

        break;
    }

    DateTime loginUtc =
        TimeZoneInfo.ConvertTimeToUtc(loginLocalTime, candidateZone);

    DateTime candidateStartUtc=startUtc;

    bool isAccepted = true;

    if (loginUtc < loginOpensUtc)
    {
        Console.WriteLine("Rejected: too early");

        isAccepted = false;
    }
    else if (loginUtc < startUtc)
    {
        int waitMinutes = (int)(startUtc - loginUtc).TotalMinutes;

        Console.WriteLine($"Accepted, wait {waitMinutes} minutes");

        candidateStartUtc = startUtc;
    }
    else if (loginUtc == startUtc)
    {
        Console.WriteLine("Accepted on time");

        candidateStartUtc = startUtc;
    }
    else if (loginUtc <= loginClosesUtc && loginUtc <= endUtc)
    {
        int lateMinutes = (int)(loginUtc - startUtc).TotalMinutes;

        Console.WriteLine($"Accepted late by {lateMinutes} minutes");

        candidateStartUtc = loginUtc;
    }
    else
    {
        Console.WriteLine("Rejected: too late");

        isAccepted = false;
    }

    if (!isAccepted)
    {
        rejectedCandidates++;

        candidatesList.AppendLine(
            $"{totalCandidates}. {candidateName} | {candidateLocation} | Rejected"
        );
    }
    else
    {
        acceptedCandidates++;

        TimeSpan availableTime = endUtc - candidateStartUtc;

        Console.WriteLine(
            $"Available exam time: {(int)availableTime.TotalMinutes} minutes"
        );

        // ==================================
        // TASK 14 - SUBMISSION
        // ==================================

        Console.WriteLine();
        Console.WriteLine(
            "Submission time in your local time (yyyy-MM-dd HH:mm):"
        );

        DateTime submissionLocalTime;

        while (true)
        {
            string? submissionInput = Console.ReadLine();

            if (!TryConvertLocalTime(
                submissionInput,
                candidateZone,
                out submissionLocalTime))
            {
                Console.WriteLine("Invalid date or time.");
                continue;
            }

            break;
        }

        DateTime submissionUtc =
            TimeZoneInfo.ConvertTimeToUtc(
                submissionLocalTime,
                candidateZone
            );

        if (submissionUtc < candidateStartUtc || submissionUtc > endUtc)
        {
            Console.WriteLine(
                "Submission rejected: outside the allowed time."
            );

            invalidSubmissions++;

            candidatesList.AppendLine(
                $"{totalCandidates}. {candidateName} | {candidateLocation} | Invalid submission"
            );
        }
        else
        {
            // ----------------------------------
            // Candidate answers
            // ----------------------------------

            string candidateAnswers = "";

            while (true)
            {
                Console.WriteLine("Your answers:");

                string? answersInput = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(answersInput))
                {
                    Console.WriteLine(
                        "Invalid answers. Use A to D, or - for a blank."
                    );

                    continue;
                }

                string cleanedAnswers = answersInput
                    .Replace(" ", "")
                    .ToUpperInvariant();

                bool isValidAnswers = true;

                for (int i = 0; i < cleanedAnswers.Length; i++)
                {
                    char answer = cleanedAnswers[i];

                    if (answer != 'A' &&
                        answer != 'B' &&
                        answer != 'C' &&
                        answer != 'D' &&
                        answer != '-')
                    {
                        isValidAnswers = false;
                        break;
                    }
                }

                if (!isValidAnswers ||
                    cleanedAnswers.Length != numberOfQuestions)
                {
                    Console.WriteLine(
                        "Invalid answers. Use A to D, or - for a blank."
                    );

                    continue;
                }

                candidateAnswers = cleanedAnswers;

                break;
            }

            // ==================================
            // TASK 15 - TEACHING TEAM
            // ==================================

            int correctAnswers = 0;

            StringBuilder markingLine = new StringBuilder();

            for (int i = 0; i < numberOfQuestions; i++)
            {
                if (candidateAnswers[i] == '-')
                {
                    markingLine.Append('-');
                }
                else if (candidateAnswers[i] == answerKey[i])
                {
                    markingLine.Append('+');
                    correctAnswers++;
                }
                else
                {
                    markingLine.Append('x');
                }
            }

            double score =
                (double)correctAnswers / numberOfQuestions * 100;

            string grade = GetGrade(score);

            Console.WriteLine();
            Console.WriteLine($"Marking: {markingLine}");
            Console.WriteLine(
                $"Correct: {correctAnswers} of {numberOfQuestions}"
            );
            Console.WriteLine($"Score: {score:F2}%");
            Console.WriteLine($"Grade: {grade}");

            totalScore += score;

            if (score > highestScore)
            {
                highestScore = score;
            }

            bool passed = grade != "Fail";

            if (passed)
            {
                passedCandidates++;

                // ==================================
                // TASK 17 - CERTIFICATION OFFICE
                // ==================================

                certificateCounter++;

                DateTime submissionGermany =
                    TimeZoneInfo.ConvertTimeFromUtc(
                        submissionUtc,
                        germanyZone
                    );

                string certificateDate =
                    submissionGermany.ToString("yyyyMMdd");

                string expiryDate =
                    submissionGermany.AddYears(2).ToString("yyyy-MM-dd");

                string initials =
                    GetInitials(candidateName);

                string certificateNumber =
                    $"CERT-{certificateDate}-{initials}-{certificateCounter:D4}";

                StringBuilder certificate = new StringBuilder();

                certificate.AppendLine("Certificate {NUMBER}");
                certificate.Append(
                    "This certifies that {NAME} passed {EXAM} "
                );
                certificate.AppendLine(
                    "with grade {GRADE} on {DATE}. Valid until {EXPIRY}."
                );

                certificate.Replace("{NUMBER}", certificateNumber);
                certificate.Replace("{NAME}", candidateName);
                certificate.Replace("{EXAM}", examInput);
                certificate.Replace("{GRADE}", grade);
                certificate.Replace(
                    "{DATE}",
                    submissionGermany.ToString("yyyy-MM-dd")
                );
                certificate.Replace("{EXPIRY}", expiryDate);

                Console.WriteLine();
                Console.WriteLine(certificate);
            }
            else
            {
                failedCandidates++;
            }

            // ==================================
            // TASK 16 - RESULTS OFFICE
            // ==================================

            TimeSpan usedTime = submissionUtc - candidateStartUtc;

            StringBuilder result = new StringBuilder();

            result.AppendLine("========================================");
            result.AppendLine("EXAM RESULT");
            result.AppendLine("========================================");

            result.AppendLine($"{"Candidate",-15}: {candidateName}");
            result.AppendLine($"{"Exam",-15}: {examInput}");
            result.AppendLine($"{"Location",-15}: {candidateLocation}");
            result.AppendLine($"{"Used time",-15}: {(int)usedTime.TotalMinutes} minutes");
            result.AppendLine($"{"Answer key",-15}: {answerKey}");
            result.AppendLine($"{"Your answers",-15}: {candidateAnswers}");
            result.AppendLine($"{"Marking",-15}: {markingLine}");
            result.AppendLine($"{"Correct",-15}: {correctAnswers} of {numberOfQuestions}");
            result.AppendLine($"{"Score",-15}: {score:F2}%");
            result.AppendLine($"{"Grade",-15}: {grade}");

            result.AppendLine("========================================");

            Console.WriteLine();
            Console.WriteLine(result);

            // ==================================
            // TASK 18 - HEAD OF CERTIFICATION
            // ==================================

            candidatesList.AppendLine(
                $"{totalCandidates}. {candidateName} | {candidateLocation} | {grade} {score:F2}%"
            );
        }
    }

    // --------------------------------------
    // Register another candidate
    // --------------------------------------

    Console.WriteLine();
    Console.WriteLine("Add another candidate? (Y/N)");

    string? anotherCandidate = Console.ReadLine();

    if (!string.Equals(
        anotherCandidate?.Trim(),
        "Y",
        StringComparison.OrdinalIgnoreCase))
    {
        break;
    }
}

// ==========================================
// TASK 18 - DAILY REPORT
// ==========================================

Console.WriteLine();
Console.WriteLine("========================================");

StringBuilder dailyReport = new StringBuilder();

dailyReport.AppendLine(
    $"CANDIDATES TODAY: {totalCandidates}"
);

dailyReport.Append(candidatesList);

dailyReport.AppendLine();

dailyReport.AppendLine(
    $"{"Accepted",-20}: {acceptedCandidates}"
);

dailyReport.AppendLine(
    $"{"Rejected",-20}: {rejectedCandidates}"
);

dailyReport.AppendLine(
    $"{"Passed",-20}: {passedCandidates}"
);

dailyReport.AppendLine(
    $"{"Failed",-20}: {failedCandidates}"
);

dailyReport.AppendLine(
    $"{"Invalid submission",-20}: {invalidSubmissions}"
);

if (passedCandidates + failedCandidates > 0)
{
    double averageScore =
        totalScore / (passedCandidates + failedCandidates);

    dailyReport.AppendLine(
        $"{"Average score",-20}: {averageScore:F2}%"
    );

    dailyReport.AppendLine(
        $"{"Highest score",-20}: {highestScore:F2}%"
    );
}
else
{
    dailyReport.AppendLine(
        $"{"Average score",-20}: N/A"
    );

    dailyReport.AppendLine(
        $"{"Highest score",-20}: N/A"
    );
}

Console.WriteLine(dailyReport);

// ==========================================
// METHODS
// ==========================================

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

string GetLocationName(int locationNumber)
{
    return locationNumber switch
    {
        1 => "Germany",
        2 => "Egypt",
        3 => "UAE",
        4 => "New York",
        _ => throw new ArgumentException("Unknown location")
    };
}

string FormatLocalTime(DateTime utc, TimeZoneInfo zone)
{
    DateTimeOffset local =
        TimeZoneInfo.ConvertTime(
            new DateTimeOffset(utc, TimeSpan.Zero),
            zone
        );

    return local.ToString("yyyy-MM-dd HH:mm zzz");
}

bool TryConvertLocalTime(
    string? input,
    TimeZoneInfo zone,
    out DateTime utc)
{
    utc = default;

    bool isValid = DateTime.TryParseExact(
        input,
        "yyyy-MM-dd HH:mm",
        CultureInfo.InvariantCulture,
        DateTimeStyles.None,
        out DateTime localTime
    );

    if (!isValid)
    {
        return false;
    }

    if (zone.IsInvalidTime(localTime) ||
        zone.IsAmbiguousTime(localTime))
    {
        return false;
    }

    utc = TimeZoneInfo.ConvertTimeToUtc(localTime, zone);

    return true;
}

string GetInitials(string name)
{
    string[] parts = name.Split(
        ' ',
        StringSplitOptions.RemoveEmptyEntries
    );

    return $"{char.ToUpperInvariant(parts[0][0])}{char.ToUpperInvariant(parts[^1][0])}";
}

string GetGrade(double score)
{
    if (score >= 90)
        return "Excellent";

    if (score >= 80)
        return "Very Good";

    if (score >= 70)
        return "Good";

    if (score >= 60)
        return "Pass";

    return "Fail";
}

Console.Write("Enter a date (yyyy-MM-dd): ");
string? input = Console.ReadLine();

DateTime enteredDate = DateTime.Parse(input);

Console.WriteLine("You entered: " + enteredDate.ToString("yyyy-MM-dd"));

TimeSpan timeDifference = DateTime.Now - enteredDate;
Console.WriteLine("Time difference: " + timeDifference.Days + " days");    
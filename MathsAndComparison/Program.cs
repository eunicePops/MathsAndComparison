// See https://aka.ms/new-console-template for more information

// Anonymous Income Comparison Program
Console.WriteLine("Anonymous Income Comparison program");
//ask for person 1's hourly rate and hours worked per week
Console.Write("Person 1\nWhat is your hourly rate? ");
//handle null input by using null-coalescing operator to default to "0"
string person1HourlyRateInput = Console.ReadLine() ?? "0";
//convert input to double
double person1HourlyRate = Convert.ToDouble(person1HourlyRateInput);
//ask for hours worked per week
Console.Write("How many hours do you work per week? ");
//handle null input by using null-coalescing operator to default to "0"
string person1HoursPerWeekInput = Console.ReadLine() ?? "0";
//convert input to double
double person1HoursPerWeek = Convert.ToDouble(person1HoursPerWeekInput);
//ask for person 2's hourly rate and hours worked per week
Console.Write("Person 2\nWhat is your hourly rate? ");
//handle null input by using null-coalescing operator to default to "0"
string person2HourlyRateInput = Console.ReadLine() ?? "0";
//convert input to double
double person2HourlyRate = Convert.ToDouble(person2HourlyRateInput);
//ask for hours worked per week
Console.Write("How many hours do you work per week? ");
//handle null input by using null-coalescing operator to default to "0"
string person2HoursPerWeekInput = Console.ReadLine() ?? "0";
//convert input to double
double person2HoursPerWeek = Convert.ToDouble(person2HoursPerWeekInput);

//calculate annual salary for each person and compare
Console.WriteLine("Annual salary of Person 1 is:\n " + (person1HourlyRate * person1HoursPerWeek * 52));
//52 weeks in a year
Console.WriteLine("Annual salary of Person 2 is:\n " + (person2HourlyRate * person2HoursPerWeek * 52));
//compare if person 1 makes more money than person 2
Console.WriteLine("Person 1 makes more money than Person 2?\n " + ((person1HourlyRate * person1HoursPerWeek * 52) > (person2HourlyRate * person2HoursPerWeek * 52)));
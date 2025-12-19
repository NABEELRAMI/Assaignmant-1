Console.Write("PlZ Enter Your Name: ");
string Name= Console.ReadLine();
Console.Write("PLZ Enter Your Age : ");
double Age = Convert.ToDouble(Console.ReadLine());
Console.Write("PlZ Enter Your Monthly Salary : ");
double Monthly_Salary = Convert.ToDouble(Console.ReadLine());
Console.Write("Number of Daily Working Hours : ");
double Hours= Convert.ToDouble(Console.ReadLine());

double Yearly_Salary = Monthly_Salary * 12;
Console.WriteLine($"The Yearly_Salary is {Yearly_Salary}");

double HoursOFYears = Hours * 7 * 52;
Console.WriteLine($"The Hours OF Year is {HoursOFYears}");

double HoursOFMonth = Hours * 30;
Console.WriteLine($"The Hours OF Month is {HoursOFMonth}");

double Daily_income = Hours * 1.15;
Console.WriteLine($"The Daily income is {Daily_income}");

double AAFY = Age + 4;
Console.WriteLine($"Age After 4 Year : {AAFY}");




using Models;
Console.WriteLine("Enter name:");
string name = Console.ReadLine();
Console.WriteLine("Is he successful? write true or false:");
bool isSuccessfull = bool.Parse(Console.ReadLine());
Console.WriteLine("write initial salary: ");
double initialSalary = double.Parse(Console.ReadLine());
Employee employee = new Employee(name, isSuccessfull, initialSalary);
Console.WriteLine("U got new employee!");

Assistant Ass = new Assistant();
string AboutSalary = Ass.GetFeedBack(employee);
Console.WriteLine(AboutSalary);

//muellim exceptionlari handle elemeye axot yox idi uzrlu sayin 
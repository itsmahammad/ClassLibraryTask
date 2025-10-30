
namespace Models
{
    public class Employee
    {

        public string Name { get; set; }
        public bool IsSuccessfull { get; set; }

        internal double Salary { get; set; }

        public Employee(string name, bool isSuccessfull, double salary)
        {
            Name = name;
            IsSuccessfull = isSuccessfull;
            Salary = salary;
        }
        

    }

   
}

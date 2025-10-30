using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class Assistant: Manager
    {
        public string GetFeedBack(Employee employee)
        {
            
            if (employee.IsSuccessfull == true)
            {
                double newSalary = GetPromotion(employee);
                return $"Employee is successfull so new salary is {newSalary}";
            }
            else { return $"Employee is not successfull so new salary is {employee.Salary}"; }
        }
    }
}

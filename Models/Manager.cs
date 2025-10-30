using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class Manager 
    {
        protected double GetPromotion(Employee employee)
        {
            return employee.Salary += 100;
        }
    }
}

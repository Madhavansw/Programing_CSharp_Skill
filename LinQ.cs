using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Programing_CSharp_Skill
{

    public class Employee
    {
        public int EmployeeId { get; set; }
        public string Name { get; set; }
        public int DepartmentId { get; set; }
    }

    public class Department
    {
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
    }
    public class LinQ
    {

        
        static void Main()
        {

             var employees = new List<Employee>
            {
                new Employee { EmployeeId = 1, Name = "John", DepartmentId = 10 },
                new Employee { EmployeeId = 2, Name = "David", DepartmentId = 20 },
                new Employee { EmployeeId = 3, Name = "Smith", DepartmentId = 30 },
                new Employee { EmployeeId = 4, Name = "Peter", DepartmentId = 40 }
            };
          

             var departments = new List<Department>
            {
                new Department { DepartmentId = 10, DepartmentName = "IT" },
                new Department { DepartmentId = 20, DepartmentName = "HR" },
                new Department { DepartmentId = 50, DepartmentName = "Finance" }
            };
            
         /// <summary>
         /// This is LinQ query which we are trying to join Query!
         /// </summary>
         
           


        }

    }
}

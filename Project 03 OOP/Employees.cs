using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_03_OOP
{
    #region 01
    public enum security_privileges
    {
        Guest,
        Developer, 
        Secretary,
        DBA
    }
 
    internal class Employees
    {
        #region 
        private string?gender;//تقييد مجال النوع الاجتماعي ليكون فقط M أو F [ذكر أو أنثى] 
        public int Id { get; set; }
        public string? Name { get; set; }
        public security_privileges security_Privileges { get; set; }
        public decimal Salary { get; set; }
        public DateTime Hiredate { get; set; }
        public string Gender {
            get => gender;
            set 
                {
                if (value != "M" || value != "F")
                Console.WriteLine("Gander must be M or F only");
               gender = value;  
            }
        }
        public Employees(int Id , string Name , security_privileges security_Privileges, decimal Salary,DateTime Hiredate,string Gender)
        {
            this.Id = Id;
            this.Name = Name;
            this.security_Privileges = security_Privileges;
            this.Salary = Salary;
            this.Hiredate = Hiredate;
            this.Gender = Gender;
        }

        public override string ToString()
        {
            return $"Employee Data : \n" +
                $"ID :{Id}\n"+
                $"Name :{Name}\n"+
                $"security_privileges :{security_Privileges}\n" +
                $"Salary :{string.Format(CultureInfo.CurrentCulture,"{0:C}",Salary)}\n" +//Search
                $"Hiredate : {Hiredate.ToShortDateString()}\n"+
                $"Gender : {(Gender == "M" ?"Male":"Female")}";
        }
        #endregion

         
    }
    #endregion
}

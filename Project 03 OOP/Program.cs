using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Reflection.Emit;
using System.Security.Claims;
using System.Security.Cryptography;
using System.ComponentModel;
using System.Diagnostics.Metrics;
using System.Diagnostics;

namespace Project_03_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Assignment 03, Part 01");
            #region 01
            //1.Design and implement a Class for the employees in a company:
            //Notes:
            //Employee is identified by an ID, Name, security level, salary, hire date and Gender.
            //We need to restrict the Gender field to be only M or F[Male or Female]
            //Assign the following security privileges to the employee(guest, Developer, secretary and DBA) in a form of Enum.
            //We want to provide the Employee Class to represent Employee data in a string Form(override ToString()),
            //display employee salary in a currency format. [Use String.Format() Function].

            Employees emp1 =new Employees(Id: 1,Name: "Yassen", security_privileges.Developer, Salary: 10000.00m, new DateTime(1993, 07, 25),Gender: "M");
            Console.WriteLine(emp1.ToString());
            #endregion

            Console.WriteLine("-----------------------------------------");
            #region 02
            //3.Develop a Class to represent the Hiring Date Data:
            //Consisting of fields to hold the day, month and Years.

            // Hiring_Date hiring_Date = new Hiring_Date(66,08,2025); This line will trigger the validation and print "Invalid date provided."
            Hiring_Date hiring_Date = new Hiring_Date(5, 08, 2025);
            Console.WriteLine($"Hiring Date:{ hiring_Date.ToString()}");
            #endregion

            Console.WriteLine("-----------------------------------------");
            #region 03
            //3.reate an array of Employees with size three a DBA, Guest and the third one is security officer who have full permissions. (Employee [] EmpArr;)
            //Notes:
            // Implement All the Necessary Member Functions on the Class(Getters, Setters)
            //Define all the Necessary Constructors for the Class
            //Allow NO RUNTIME errors if the user inputs any data
            //Write down all the necessary Properties(Instead of setters and getters)
            Employees[] EmpArr = new Employees[3];
            EmpArr[0] = new Employees(Id: 1, Name: "Yassen", security_privileges.Developer, Salary: 10000.00m, new DateTime(1993, 07, 25), Gender: "M");
            EmpArr[1] = new Employees(Id: 2, Name: "Ali", security_privileges.Developer, Salary: 5000.00m, new DateTime(1995, 03, 15), Gender: "M");
            EmpArr[2] = new Employees(Id: 3, Name: "Sara", security_privileges.Secretary, Salary: 2000.00m, new DateTime(2000, 01, 5), Gender: "F");
            Console.WriteLine(EmpArr[0].ToString());
            Console.WriteLine("-----------------------------------------");
            Console.WriteLine(EmpArr[1].ToString());
            Console.WriteLine("-----------------------------------------");
            Console.WriteLine(EmpArr[2].ToString());
            #endregion

            Console.WriteLine("-----------------------------------------");
            #region 04
            //4.Sort the employees based on their hire date then Print the sorted array.
            //While sorting(how many times Boxing and Unboxing process has occurred)
            int boxingCount = 0; // Counter for boxing operations
            Employees[] sortedEmpArr = EmpArr.OrderBy(emp => emp.Hiredate).ToArray();
            Console.WriteLine("Sorted Employees by Hire Date:");
            foreach (var employee in sortedEmpArr)
            {
                Console.WriteLine(employee);

            }
            //Boxing and Unboxing occurs when we convert a value type to an object type and vice versa.
            Array.Sort(EmpArr,(emp1,emp2)=>
            {
                // Boxing occurs when we assign a value type to an object type.
                object boxed1 = emp1.Hiredate; //1 DateTime value is boxed into an object type.
                object boxed2 = emp2.Hiredate;//1 DateTime value is boxed into an object type.
                                              // Totle = 2 DateTime values are boxed into object types.
                // Unboxing occurs when we retrieve the value from the object type back to its original value type.
                DateTime unboxed1 = (DateTime)boxed1;//1 DateTime value is unboxed from the object type.
                DateTime unboxed2 = (DateTime)boxed2;//1 DateTime value is unboxed from the object type.
                                                     // Totle = 2 DateTime values are unboxed from object types.
                                                     // Total Boxing/Unboxing = 4 operations
                boxingCount += 4; 
                return unboxed1.CompareTo(unboxed2); 
            });
            Console.WriteLine($"Total Boxing/Unboxing :{ boxingCount}");




            #endregion

            Console.WriteLine("-----------------------------------------");
            #region 05
            //Design a program for a library management system where:
            //Book is a base class with properties like Title, Author, and ISBN.
            //EBook and PrintedBook are derived classes with additional properties like FileSize for EBook and PageCount for PrintedBook.
            //Demonstrate how inheritance simplifies the design.
            Library library = new Library();
            Library.Book book1 = new Library.Book("C# Programming", "John Doe", "1234567890");
            Library.EBook ebook1 = new Library.EBook("Learning C#", "Jane Smith", "0987654321", 2.5);
            Library.PrintedBook printedBook1 = new Library.PrintedBook("C# in Depth", "Michael Brown", "1122334455", 350);
            Console.WriteLine("Library Books:");
            foreach (var book in new Library.Book[] { book1, ebook1, printedBook1 })
            {
                book.DisplayInfo();
                Console.WriteLine();
            }






            #endregion
        }
    }
}

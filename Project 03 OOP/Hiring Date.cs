using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Project_03_OOP
{
    internal class Hiring_Date
    {
        public int Day { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        /// Method to validate the date
        /// قابلة للتغير اكثر من مرة  Value بمعني ان  User ان ممكن القيمة تتغير في اي لحظة واكثر من مره من قبل  validate الهدف من 
        private bool IsVolatile(int day, int month, int year)
        {
            if (year < 1 || month < 1 || month > 12 || day < 1 || day > DateTime.DaysInMonth(year, month))
            {
                return false;
            }
            return true;
        }

        public Hiring_Date(int day, int month, int year)
        {
            if (!IsVolatile(day,month,year))
            {
                Console.WriteLine("Invalid date provided."); 
            }
                Day = day;
            Month = month;
            Year = year;
        }
      
        public override string ToString()
        {
            return $"{Day}/{Month}/{Year}";
        }
    }
}

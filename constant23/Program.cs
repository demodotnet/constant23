using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace constant23
{
    /*
     * To declare a constant we have to use const keyword
     * by default const is staitc.
     * constant should be initialized at the time of declaration that is in
     * design time and the value will be never changes.
     * 
     * Constant                                 Static variable
     * For using constant we use                For using static varibale we use static keyword.
     * const keyword
     * Const can be used when a field value     Static value can also be fixed value but that value can be 
     * is not to be changed forever             changed by static method
     * constant should be initalized            Static can be initalized using construtor or during declaration.
     * while declaration
     * by default it is static                  static keyword should be declared explicitly
     * whenever we want to have                 Whenever we want to represent common value for all objects
     * some value to all                         but required to change in future.
     * the object but not required to change
     * forever
     * Declared during desing time              Declared during run time.
     */
    class Employee
    {
        const int MinWorkhrs = 9;
        internal static void Display()
        {
            Console.WriteLine("Minimum working hours is "+MinWorkhrs);
            Console.WriteLine("Min value of short " + short.MinValue);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Employee.Display();
        }
    }
}

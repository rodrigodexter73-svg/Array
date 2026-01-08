using ACTIVITY_2_Single_Dimensional_Array_of_Objects_in_OOP_;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ACTIVITY_2_Single_Dimensional_Array_of_Objects_in_OOP_
{
    //Name: Dexter V. Rodrigo
    //Activity: ACTIVITY 2 – Single Dimensional Array of Objects
    //Description:
    //This program demonstrates the application of array of
    // objects in OOP using encapsulation and inheritance.
    
    internal class Place
    {
        public string name;

        public Place(string name)
        {
            this.name = name;
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine("Place: " + name);
        }



    }
} 

 //DERIVED CLASS
class Country : Place
{
    public Country(string name) : base(name)
    {
    }

    public override void DisplayInfo()
    {
        Console.WriteLine("Country: " + name);
    }
}

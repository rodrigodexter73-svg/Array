using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ACTIVITY_2_Single_Dimensional_Array_of_Objects_in_OOP_
{
    internal class Program
    {
        static void Main(string[] args)
        {


            //create an array of place objects
            Place[] places = new Place[5];

          
            places[0] = new Country("Philippines");
            places[1] = new Country("Japan");
            places[2] = new Country("Canada");
            places[3] = new Country("Australia");
            places[4] = new Country("India");

            //display information for each place
            foreach (Place place in places)
            {
                place.DisplayInfo();
            }

           
            Console.ReadKey();


        }
    }
}

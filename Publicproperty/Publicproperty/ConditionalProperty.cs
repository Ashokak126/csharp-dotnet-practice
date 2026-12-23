using System;
using System.Collections.Generic;
using System.Text;

namespace Publicproperty
{
    internal class ConditionalProperty
    {
        int _Marks = 0;
        
        public int Marks
        {
            get { return _Marks; }
            set
            {
                if (value >= 0 && value <= 100)
                {
                    _Marks = value;
                }
                else
                {
                    Console.WriteLine("Invalid marks !");
                }
                               
                
            }
        }
        static void Main()
        {
            ConditionalProperty r1 = new ConditionalProperty();
            r1.Marks = 85;

            Console.WriteLine($"Marks: {r1.Marks}");
            r1.Marks = 105;
            Console.WriteLine($"Marks: {r1.Marks}");
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace CommerceFlow.HotelExamples
{
    public class Recepsionist : HotelEmployee
    {
        public void ShowRoom()
        {
            Console.WriteLine("Personel: " + FullName);
            Console.WriteLine("Oda Numarası: " + StaffRoom);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace OOPTrain.HotelRoomsExamples_abstract
{
    public abstract class Room
    {
        public int RoomNumber { get; set; }
        public int FloorNumber { get; set; }
        public decimal PricePerNight { get; set; }
        public int Capacity { get; set; }
        public bool IsAvaible { get; set; } = true;

        public void ShowRoomInformation()
        {
            Console.WriteLine("Oda no: " + RoomNumber);
            Console.WriteLine("Kat: " + FloorNumber);
            Console.WriteLine("Gecelik Fİyat: " + PricePerNight);
            Console.WriteLine("Kapasite: " + Capacity);
            Console.WriteLine("Durum: " + (IsAvaible ? "Müsait" : "Dolu"));
        }

        public void ReserveRoom()
        {
            if (IsAvaible)
            {
                IsAvaible = false;
                Console.WriteLine("Oda Rezervasyonu Oluşturuldu.");
            }
            else
            {
                Console.WriteLine("Oda Müsait Değil.");
            }
        }

        public abstract void ProvideRoomService();
    }
    
}

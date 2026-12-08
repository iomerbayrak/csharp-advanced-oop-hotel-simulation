using System;
using System.Collections.Generic;
using System.Text;

namespace OOPTrain.HotelRoomsExamples_abstract
{
    public class StandartRoom: Room
    {
        public bool HasTv { get; set; }
        public bool HasMiniBar { get; set; }

        public override void ProvideRoomService()
        {
            Console.WriteLine("standart oda hizmetyleri hazırlanıyor");
            Console.WriteLine("günlük ttemizlik gerçekleştiriliyor.");
            Console.WriteLine("temel oda ihtiyaçları kontrol ediliyor.");
        }

        public void ShowStandartRoomFeatures()
        {
            Console.WriteLine("Oda Türü: Standart Room");
            Console.WriteLine("Televizyon: " + HasTv);
            Console.WriteLine("Mini Bar: " + HasMiniBar);

        }
    }
}

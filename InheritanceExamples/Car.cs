using System;
using System.Collections.Generic;
using System.Text;

namespace CommerceFlow.InheritanceExamples
{
    public class Car : Vehicle
    {
        public int DoorCount { get; set; }
        public int TrunkCapacity { get; set; }
        public bool HasSunroof { get; set; }
    
        public void OpenTrunk()
        {
            Console.WriteLine($"{Brand} {Model} bagajı açıldı.");
        }
        public void ActivateAirConditioner()
        {
            Console.WriteLine("Klima açıldı");
        }
        public void ShowCarInformation()
        {
            ShowVehicleInformation();
            Console.WriteLine($"Kapı Sayısı: {DoorCount}");
            Console.WriteLine($"Bagaj Kapasitesi: {TrunkCapacity} litre");
            Console.WriteLine($"Sunroof: {(HasSunroof ? "Yar" : "Yok" )}");
            
        }
    }
}

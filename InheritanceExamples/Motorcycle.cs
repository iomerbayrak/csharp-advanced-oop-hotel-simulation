using System;
using System.Collections.Generic;
using System.Text;

namespace CommerceFlow.InheritanceExamples
{
    public class Motorcycle : Vehicle
    {
        public int EngineCapacity { get; set; }
        public bool HasSideCase { get; set; }

        public void ActivateHeadLights()
        {
            Console.WriteLine("Motorsiklet farı açıldı.");
        }

        public void ShowMotorcycleInformation()
        {
            ShowVehicleInformation();
            Console.WriteLine($"Motor Hacmi: {EngineCapacity}");
            Console.WriteLine($"Yan Çanta: {(HasSideCase ? "Var" : "Yok") }");

        }
    }
}

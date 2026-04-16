using System;

namespace ParkVisionAI.Shared.Models
{
    public class ParkingSession
    {
        public int Id { get; set; }
        public string VehicleToken { get; set; } = string.Empty;
        public int SlotId { get; set; }
        public DateTime ArrivalTime { get; set; }
    }
}

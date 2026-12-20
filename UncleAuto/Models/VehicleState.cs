namespace UncleAuto.Models
{
    /// <summary>The parts of a vehicle row the edit form must not take from the browser.</summary>
    public class VehicleState
    {
        public string MainPhoto { get; set; }
        public bool IsSold { get; set; }
        public TransmissionType TransmissionType { get; set; }
    }

    /// <summary>What the shared add/edit vehicle form needs to render.</summary>
    public class VehicleFormModel
    {
        public string Kind { get; set; }          // "car" or "motorcycle"
        public Vehicle Vehicle { get; set; }      // null when adding
        public bool IsEdit => Vehicle != null;
        public bool IsCar => Kind == "car";
        public bool Hidden { get; set; }          // add page: the form that is not selected yet
    }
}

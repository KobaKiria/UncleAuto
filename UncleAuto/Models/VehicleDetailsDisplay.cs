namespace UncleAuto.Models
{
    /// <summary>What the shared details page shows for a car or a motorcycle.</summary>
    public class VehicleDetailsDisplay
    {
        public Vehicle Vehicle { get; set; }
        public List<SpecItem> Specs { get; set; } = new List<SpecItem>();
        public List<FeatureGroup> Features { get; set; } = new List<FeatureGroup>();
    }

    public record SpecItem(string Icon, string Label, string Value);

    public class FeatureGroup
    {
        public string Name { get; set; }
        public List<string> Items { get; set; } = new List<string>();

        public FeatureGroup Add(bool hasFeature, string name)
        {
            if (hasFeature)
                Items.Add(name);
            return this;
        }
    }
}

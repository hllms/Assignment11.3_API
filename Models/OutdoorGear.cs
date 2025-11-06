

namespace Assignment11._3_API.Models
{
    public class OutdoorGear
    {
        public Guid Id { get; set; } = Guid.NewGuid();          
        public string Name { get; set; }                        
        public GearType Type { get; set; }    
        public int Quantity { get; set; } = 1;
        public SeasonType Season { get; set; }                  
        public ConditionType Condition { get; set; }            
        public bool IsDurable { get; set; }                     
        public decimal Price { get; set; }                     
        public double WeightInPounds { get; set; }              
        public string Notes { get; set; }

        public int PurchaseYear { get; set; }

        public string? SerialNumber { get; set; }

        public OutdoorGear() { }

        public OutdoorGear(string name, GearType type, int quantity, SeasonType season,
                           ConditionType condition, bool isDurable, decimal price,
                           double weightInPounds = 0, string notes = "", 
                           int purchaseYear = 0, string? serialNumber = null)
        {
            Name = name;
            Type = type;
            Quantity = quantity;
            Season = season;
            Condition = condition;
            IsDurable = isDurable;
            Price = price;
            WeightInPounds = weightInPounds;
            Notes = notes;
            PurchaseYear = purchaseYear;
            SerialNumber = serialNumber;
        }
    }

    public enum SeasonType
    {
        Dry,
        Wet,
        Hot,
        Cold,
        All
    }

    public enum ConditionType
    {
        Good,
        Fair,
        Poor,
        Nonfunctional
    }

    public enum GearType
    {
        Shelter,
        Sleeping,
        Clothing,
        Food,
        Water,
        Pack,
        Tools,
        Medical,
        Navigation,
        Lighting,
        Fire,
        Hygiene
    }
}

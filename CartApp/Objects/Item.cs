namespace CartApp.Models
{
    public class Item
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public bool IsFragile { get; set; }

        public Item(string itemName, decimal itemPrice, bool fragileFlag)
        {
            Name = string.IsNullOrWhiteSpace(itemName) ? "UNKNOWN" : itemName;
            Price = itemPrice;
            IsFragile = fragileFlag;
        }
    }
}

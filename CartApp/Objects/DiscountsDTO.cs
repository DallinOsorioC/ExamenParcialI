namespace CartApp.Models
{
    public class DiscountsDTO
    {
        public List<Item> CartItems { get; }
        public string? CouponCode { get; }
        public bool VipStatus { get; }

        public DiscountsDTO(List<Item> cartItems, string? couponCode, bool isVip)
        {
            CartItems = cartItems;
            CouponCode = couponCode;
            VipStatus = isVip;
        }
    }
}

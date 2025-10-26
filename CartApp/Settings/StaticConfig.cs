namespace CartApp.Settings
{
    public static class StaticConfig
    {
        public static decimal TaxRate = 0.12m;
        public static decimal FreeShippingMinAmount = 200m;
        public static decimal ShippingFeeBelowThreshold = 30m;
        public static decimal ShippingFeeAtOrAboveThreshold = 0m;
        public static decimal PromoDiscountRate10 = 0.10m;
        public static decimal VipBonusRate = 0.05m;
        public static decimal FragileItemFee = 15m;
        public static string EmailRecipient = "cliente@example.com";
        public static string EmailSubjectLine = "Recibo de compra";
    }
}

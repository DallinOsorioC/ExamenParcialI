using CartApp.Settings.interfaces;

namespace CartApp.Settings
{
    public class ConfigsReader : IConfigsDTO
    {
        public decimal PromoDiscountAmount => StaticConfig.PromoDiscountRate10;
        public decimal VipBonusRate => StaticConfig.VipBonusRate;
        public decimal FreeShippingMinAmount => StaticConfig.FreeShippingMinAmount;
        public decimal ShippingFeeBelowThreshold => StaticConfig.ShippingFeeBelowThreshold;
        public decimal ShippingFeeAtOrAboveThreshold => StaticConfig.ShippingFeeAtOrAboveThreshold;
        public decimal FragileItemFee => StaticConfig.FragileItemFee;
        public decimal TaxRate => StaticConfig.TaxRate;
        public string EmailRecipient => StaticConfig.EmailRecipient;
        public string EmailSubjectLine => StaticConfig.EmailSubjectLine;
    }
}

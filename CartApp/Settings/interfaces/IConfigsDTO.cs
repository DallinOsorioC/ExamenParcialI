using System;

namespace CartApp.Settings.interfaces
{
    public interface IConfigsDTO
    {
        decimal PromoDiscountAmount { get; }
        decimal VipBonusRate { get; }
        decimal FreeShippingMinAmount { get; }
        decimal ShippingFeeBelowThreshold { get; }
        decimal ShippingFeeAtOrAboveThreshold { get; }
        decimal FragileItemFee { get; }
        decimal TaxRate { get; }
        string EmailRecipient { get; }
        string EmailSubjectLine { get; }
    }
}

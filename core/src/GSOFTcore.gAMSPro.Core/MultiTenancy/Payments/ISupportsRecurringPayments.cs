using Abp.Events.Bus.Handlers;

namespace GSOFTcore.gAMSPro.MultiTenancy.Payments
{
    public interface ISupportsRecurringPayments :
        IEventHandler<RecurringPaymentsDisabledEventData>,
        IEventHandler<RecurringPaymentsEnabledEventData>,
        IEventHandler<TenantEditionChangedEventData>
    {

    }
}

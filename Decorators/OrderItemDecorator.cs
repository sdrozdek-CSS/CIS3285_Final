// Decorators/OrderItemDecorator.cs
namespace RetroGameStore.Decorators
{
    public abstract class OrderItemDecorator : IOrderItem
    {
        protected readonly IOrderItem _innerItem;

        protected OrderItemDecorator(IOrderItem innerItem)
        {
            _innerItem = innerItem;
        }

        public virtual string GetDescription() => _innerItem.GetDescription();
        public virtual decimal GetPrice() => _innerItem.GetPrice();
    }
}
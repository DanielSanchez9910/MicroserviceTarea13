namespace ProductsMicroservice.Messaging;

public interface IProductEventsPublisher
{
    void PublishDeleted(ProductDeletionMessage message);
}

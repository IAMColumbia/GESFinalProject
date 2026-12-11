namespace Greed.Containers
/// <summary>
/// Interface for an object that HAS a container, like a chest or player inventory. 
/// Does not represent the container itself.
/// </summary>
{
    public interface IContainerSource
    {
        ItemContainer Container { get; }
        string DisplayName { get; }
    }
}
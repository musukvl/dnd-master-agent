namespace AiRpg.Engine;

public interface IGameEngine
{
    Task RunAsync(CancellationToken cancellationToken = default);
}

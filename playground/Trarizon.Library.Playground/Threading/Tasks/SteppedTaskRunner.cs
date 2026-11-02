using System.Runtime.CompilerServices;

namespace Trarizon.Library.Playground.Threading.Tasks;

internal interface ISteppedTaskRunner
{
    Action MoveNext { get; }
    SteppedTask Task { get; }
    bool TrySetException(Exception exception);
    bool TrySetResult();
}

internal sealed class SteppedTaskRunner<TStateMachine> : SteppedTask, ISteppedTaskRunner
    where TStateMachine : IAsyncStateMachine
{
    internal TStateMachine _stateMachine = default!;
    public Action MoveNext { get; }

    public SteppedTask Task => this;

    public SteppedTaskRunner(TStateMachine stateMachine)
    {
        _stateMachine = stateMachine;
        MoveNext = MoveNextStateMachine;
    }

    private void MoveNextStateMachine() => _stateMachine.MoveNext();
    public bool TrySetException(Exception exception) { return false; }
    public bool TrySetResult() { return false; }
}
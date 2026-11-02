using System.Runtime.CompilerServices;

namespace Trarizon.Library.Playground.Threading.Tasks;

public struct AsyncSteppedTaskMethodBuilder
{
    private ISteppedTaskRunner _runner;
    private SteppedTask _task;

    public static AsyncSteppedTaskMethodBuilder Create() => default;
    public SteppedTask Task => _task ?? _runner.Task;
    public void SetException(Exception exception)
    {
        if (_runner is null)
        {
            _task = SteppedTask.FromException(exception);
            return;
        }
        _runner.TrySetException(exception);
    }
    public void SetResult()
    {
        if (_runner is null)
        {
            _task = SteppedTask.CompletedTask;
            return;
        }
        _runner.TrySetResult();
    }
    public void AwaitOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine)
        where TAwaiter : INotifyCompletion
        where TStateMachine : IAsyncStateMachine
    {
        if (_task == null)
        {
            var task = new SteppedTaskRunner<TStateMachine>(stateMachine);
            _runner = task;
        }
        awaiter.OnCompleted(_runner.MoveNext);
    }
    public void AwaitUnsafeOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine)
        where TAwaiter : ICriticalNotifyCompletion
        where TStateMachine : IAsyncStateMachine
    {
        if (_task == null)
        {
            var task = new SteppedTaskRunner<TStateMachine>(stateMachine);
            _runner = task;
        }
        awaiter.UnsafeOnCompleted(_runner.MoveNext);
    }
    public void Start<TStateMachine>(ref TStateMachine stateMachine)
        where TStateMachine : IAsyncStateMachine
    {
        stateMachine.MoveNext();
    }
    
    // deprecated
    public void SetStateMachine(IAsyncStateMachine stateMachine) { }
}
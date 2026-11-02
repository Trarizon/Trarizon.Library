using System.Runtime.CompilerServices;
using Trarizon.Library.Playground.Threading.Tasks;

namespace Trarizon.Library.Playground.Threading;

[AsyncMethodBuilder(typeof(AsyncSteppedTaskMethodBuilder))]
public class SteppedTask
{
    internal TaskCompletionSource _tcs = new TaskCompletionSource();


    private static async SteppedTask RunAsync()
    {
        await Step(1);

        await Task.Yield();
    }

    public Awaiter GetAwaiter() => new(this);

    public struct Awaiter(SteppedTask task) : INotifyCompletion
    {
        public bool IsCompleted => false;
        public void GetResult() { }
        public void OnCompleted(Action continuation) => continuation();
    }

    public static ISteppedTaskStep<Awaiter> Step<T>(T value) { return default; }

    public class StepTask : ISteppedTaskStep<StepTask.Awaiter>
    {
        public Awaiter GetAwaiter() => new(this);

        public struct Awaiter(StepTask task) : INotifyCompletion
        {
            public void OnCompleted(Action continuation)
            {

            }
        }
    }

    public static SteppedTask FromException(Exception exception) { return default; }
    public static SteppedTask CompletedTask { get; }
}


interface ISteppedTaskStep<TAwaiter>
{
    TAwaiter GetAwaiter();
}

interface ISteppedTaskStepAwaiter<TSelf> : INotifyCompletion
{
    ISteppedTaskStep<TSelf> Task { get; }
}


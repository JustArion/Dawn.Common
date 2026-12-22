namespace Dawn.Common.Extensions;

public static class TaskEx
{
    extension<T>(Task<T?> task)
    {
        [StackTraceHidden, DebuggerStepThrough]
        public T? GetResult() => task.GetAwaiter().GetResult();
        
        public Task<T?> Catch(Action<Exception> handler)
        {
            return task.ContinueWith(completeTask =>
            {
                if (completeTask is not { IsFaulted: true, Exception: { } ex }) 
                    return completeTask.Result;
                
                handler(ex);
                return default;
            });
        }
        
        public Task<T?> Catch()
        {
            return task.ContinueWith(completeTask => completeTask is not { IsFaulted: true, Exception: not null } 
                ? completeTask.Result 
                : default);
        }
    }

    extension(Task task)
    {
        public Task Catch(Action<Exception> handler)
        {
            return task.ContinueWith(completeTask =>
            {
                if (completeTask is not { IsFaulted: true, Exception: { } ex })
                    return Task.CompletedTask;
                
                handler(ex);
                return Task.CompletedTask;
            });
        }
        public Task Catch()
        {
            return task.ContinueWith(_ => Task.CompletedTask);
        }
    }
}
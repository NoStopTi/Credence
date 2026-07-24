namespace Credence.Application.SharedContext.Models;

public class ExceptionWrapper
{

    private ExceptionWrapper(int statuscode, string message, string trace)
    {
        StatusCode = statuscode;
        Message = message;
        Trace = trace;
    }

    public int StatusCode { get; private set; }
    public string Message { get; private set; } = string.Empty;
    public string Trace { get; private set; } = string.Empty;

    public static ExceptionWrapper Create(int statuscode, string message, string trace) => new(statuscode, message, trace);


    // public override string ToString()
    // {
    //     return JsonContent.SerializeObject(this);
    // }

}
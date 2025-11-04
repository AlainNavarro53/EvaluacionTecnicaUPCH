namespace Infrastructure.CrossCutting.Wrapper;

public class JsonSuccessResult<TData>
{
    public JsonSuccessResult()
    {
    }

    public JsonSuccessResult(TData data)
    {
        Data = data;
    }

    public JsonSuccessResult(TData data, string message)
    {
        Data = data;
        Message = message;
    }

    public string Message { get; set; }
    public TData Data { get; set; }
}
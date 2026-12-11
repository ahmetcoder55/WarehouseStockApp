namespace WarehouseStockApp.Entities.Results;

public class Result : IResult
{
    public Result(bool success,string message)
    {
        Success=success;
        Message=message;
    }
    public bool Success {get;}

    public string Message {get;}

    public static Result Ok(string message = "İşlem başarılı.") => new(true, message);
    public static Result Fail(string message) => new(false, message);
}
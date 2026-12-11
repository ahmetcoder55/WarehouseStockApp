namespace WarehouseStockApp.Entities.Results;
public class DataResult<T> : Result, IDataResult<T>
{
    public DataResult(T? data, bool success, string message = "") : base(success, message)
    {
        Data = data;
    }

    public T? Data { get; }

    public static DataResult<T> Ok(T data, string message = "İşlem başarılı.") => new(data, true, message);
    public static DataResult<T> Fail(string message) => new(default, false, message);
}
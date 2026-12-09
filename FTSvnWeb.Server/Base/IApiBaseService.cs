namespace FTSvnWeb.Server.Base
{
    public interface IApiBaseService
    {
        Task<object?> ExecuteReadAsync(string endpoint, object id, Type returnType)
        {
            throw new NotImplementedException();
        }

        Task<object?> ExecuteUpdateAsync(string endpoint, object dataToSave)
        {
            throw new NotImplementedException();
        }
    }
}

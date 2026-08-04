using Paysafe.Zeus3DE.Data;

namespace Paysafe.Zeus3DE.Zeus3DEResponses
{
    public interface IZeus3DEResponseRepository<T3DEResponse> : IRepository<T3DEResponse, object> where T3DEResponse : IZeus3DEResponse, new()
    {
    }
}

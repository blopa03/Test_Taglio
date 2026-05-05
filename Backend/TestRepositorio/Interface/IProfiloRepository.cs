using TestModel;

namespace TestRepositorio
{
    public interface IProfiloRepository
    {
        Task<RootModel> Get();
    }
}
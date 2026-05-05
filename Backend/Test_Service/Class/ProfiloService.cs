using Microsoft.Extensions.Logging;
using System.Text.Json;
using System.Text.Json.Nodes;
using TestModel;
using TestRepositorio;

namespace Test_Service
{
    public class ProfiloService(ILogger<ProfiloService> logger, IProfiloRepository _profiloRepository) : IProfiloService
    {
        private readonly ILogger<ProfiloService> _logger = logger;
        private readonly IProfiloRepository _profiloRepository = _profiloRepository;
     

        public async Task<string> Get()
        {
            try
            {
                var res = await _profiloRepository.Get();
                return JsonSerializer.Serialize(res);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error {ex.Message}");
                return null;
            }
        }

    }
}

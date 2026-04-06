using ContractFlowAPI.FrontServices.DTOs;

namespace ContractFlowAPI.FrontServices.Interfaces
{
    public interface IContratService
    {
        Task<IEnumerable<ContratDto>> GetAllContratsAsync();
        Task<ContratDto?> GetContratByIdAsync(int id);
        Task<IEnumerable<ContratDto>> GetContratsByClientAsync(int clientId);
        Task<IEnumerable<ContratDto>> GetContratsActifsAsync();
        Task<ContratDto> CreateContratAsync(CreateContratDto createDto);
        Task<ContratDto?> UpdateContratAsync(int id, UpdateContratDto updateDto);
        Task<bool> ResilierContratAsync(int id, string motif);
        Task<bool> DeleteContratAsync(int id);
        Task<object> CalculerPrimesClientAsync(int clientId);
    }
}

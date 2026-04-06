namespace ContractFlowAPI.FrontServices.Interfaces
{
    public interface IBatchService
    {
        Task TraiterEcheancesAsync();
        Task EnvoyerRelancesAsync();
    }
}

using ContractFlowAPI.FrontServices.DTOs;
using ContractFlowAPI.Models;

namespace ContractFlowAPI.FrontServices.Interfaces
{
    public interface IAuthService
    {
        Task<Utilisateur?> Authentifier(string email, string password);
        string GenererTokenJwt(Utilisateur utilisateur);
        Task<Utilisateur?> CreerUtilisateur(RegisterDto registerDto);
        Task<Utilisateur?> GetUtilisateurByEmail(string email);
        Task<bool> ChangerMotDePasse(int utilisateurId, string ancienMotDePasse, string nouveauMotDePasse);
    }
}

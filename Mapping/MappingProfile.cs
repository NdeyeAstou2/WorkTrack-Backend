using AutoMapper;
using WorkTrackAPI.Models;
using WorkTrackAPI.Dtos;

namespace WorkTrackAPI.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Filiere, FiliereDto>().ReverseMap();
            CreateMap<Seance, SeanceDto>().ReverseMap();
            CreateMap<Apprenant, ApprenantDto>().ReverseMap();
            CreateMap<Enseignant, EnseignantDto>().ReverseMap();
            CreateMap<Presence, PresenceDto>().ReverseMap();
            CreateMap<Parent, ParentDto>().ReverseMap();
            CreateMap<ResponsablePedagogique, ResponsablePedagogiqueDto>().ReverseMap();
            CreateMap<Administration, AdministrationDto>().ReverseMap();
            CreateMap<Notification, NotificationDto>().ReverseMap();
            CreateMap<Utilisateur, UtilisateurDto>().ReverseMap();

            // ✅ Ajouts pour sécuriser et authentifier
            CreateMap<Utilisateur, UtilisateurReadDto>();
            CreateMap<LoginWithRoleDto, Utilisateur>();
        }
    }
}

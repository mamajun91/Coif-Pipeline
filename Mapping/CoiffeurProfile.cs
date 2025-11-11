using AutoMapper;
using coif.Dtos;
using coif.Entities;

public class CoiffeurProfile : Profile
{
    public CoiffeurProfile()
    {
        CreateMap<Coiffeur, CoiffeurDto>().ReverseMap();

        CreateMap<CreateCoiffeurDto, Coiffeur>()
            .ForMember(dest => dest.Id, opt => opt.Ignore());

        CreateMap<UpdatedCoiffeurDto, Coiffeur>()
            .ForMember(dest => dest.Id, opt => opt.Ignore());
    }
}

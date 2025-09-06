using KianApiProject22.Contracts.DTOs;
using KianApiProject22.Entities;
using Mapster;

namespace KianApiProject22.Mapping;

public class MappingConfigurations : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Student, ReadStudentDto>()
            .Map(dest => dest.FullName, src => $"{src.FirstName} {src.LastName}",srcCond=>srcCond.Email=="")
            .Map(dest => dest.Age, src => (DateTime.Now.Year - src.DateOfBirth.Year), srcCond => srcCond.DateOfBirth <= DateTime.Now)
            .Ignore(dest => dest.Email)
            ;
    }
}

using CarServiceTracker.DTO;
using CarServiceTracker.Models;
using Mapster;

namespace CarServiceTracker.Configurations;

public class MappingRegister : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<CarEntity, CarDTO>()
            .Map(c => c.Mark, src => src.Mark.ToString());

        config.NewConfig<CarDTO, CarEntity>()
            .Map(c => c.Mark, src => Enum.Parse<Mark>(src.Mark));

        config.NewConfig<ServiceRecordDTO, ServiceRecordEntity>()
            .Map(s => s.ServiceDate, src => DateTime.UtcNow);
    }
}
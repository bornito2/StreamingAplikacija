using AdministrativniModul.ViewModeli;
using IntegracijskiModul.BLModels;
using AutoMapper;

namespace AdministrativniModul.Mapper
{
    public class AutoMapper : Profile
    {
        public AutoMapper()
        {
            CreateMap<IntegracijskiModul.BLModels.BLCountry, VMCountry>();
            CreateMap<IntegracijskiModul.BLModels.BLGenre, VMGenre>();
            CreateMap<IntegracijskiModul.BLModels.BLImage, VMImage>();
            CreateMap<IntegracijskiModul.BLModels.BLNotification, VMNotification>();
            CreateMap<IntegracijskiModul.BLModels.BLTag, VMTag>();
            CreateMap<IntegracijskiModul.BLModels.BLUser, VMUser>();
            CreateMap<IntegracijskiModul.BLModels.BLVideo, VMVideo>();
            CreateMap<IntegracijskiModul.BLModels.BLVideoTag, VMVideoTag>();

            CreateMap<VMCountry, IntegracijskiModul.BLModels.BLCountry>();
            CreateMap<VMGenre, IntegracijskiModul.BLModels.BLGenre>();
            CreateMap<VMImage, IntegracijskiModul.BLModels.BLImage>();
            CreateMap<VMNotification, IntegracijskiModul.BLModels.BLNotification>();
            CreateMap<VMTag, IntegracijskiModul.BLModels.BLTag>();
            CreateMap<VMUser, IntegracijskiModul.BLModels.BLUser>();
            CreateMap<VMVideo, IntegracijskiModul.BLModels.BLVideo>();
            CreateMap<VMVideoTag, IntegracijskiModul.BLModels.BLVideoTag>();
        }
    }
}

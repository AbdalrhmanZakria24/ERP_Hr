namespace Attendance.Application.Mapping
{
    public class AttendanceMappingConfig : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<Attendances, GetOne>()
                .Map(dest => dest.ShiftPublicId, src => src.Shift.PublicId);
        }
    }
}

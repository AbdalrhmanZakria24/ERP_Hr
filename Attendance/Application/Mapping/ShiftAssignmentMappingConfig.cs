namespace Attendance.Application.Mapping
{
    public class ShiftAssignmentMappingConfig : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<ShiftAssignment, GetOneShiftAssignment>()
              .Map(dest => dest.ShiftAssignmentPublicId, src => src.PublicId)
              .Map(dest => dest.ShiftId, src => src.Shift.PublicId);
        }
    }
}

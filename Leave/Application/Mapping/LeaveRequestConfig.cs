namespace Leave.Application.Mapping
{
    public class LeaveRequestConfig : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<LeaveRequest, GetLeaveRequest>()
                .Map(dest => dest.PublicLeaveTypeId,
                src => src.LeaveType.PublicId);
        }
    }
}

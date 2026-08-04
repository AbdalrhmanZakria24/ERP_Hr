namespace Leave.Application.Mapping
{
    public class LeaveApprovaConfig : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<LeaveApprovalHistory, GetLeaveApprova>()
                .Map(dest => dest.PublicLeaveRequestId,
                scr => scr.LeaveRequest.PublicId);
        }
    }
}

namespace Leave.Application.Mapping
{
    public class LeaveBalanceConfig : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<LeaveBalance, GetLeaveBalance>()
                .Map(dest => dest.PublicLeaveTypeId, scr => scr.LeaveType.PublicId);
                
        }
    }
}

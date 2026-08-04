namespace Attendance.Application.CQRS.Command.HolidayCommand.UpdateHoliday
{
    public sealed record UpdateHolidayCommand(Guid HolidayId,
        string? name,
        DateOnly? date,
        bool? isRecurring,
        bool? IsPaid) : IRequest<ResultT<Guid>>;
}

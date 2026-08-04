using Attendance.Application.Comman;

namespace Attendance.Application.CQRS.Query.AttendanceQuey.FilterAndPaginationAttendance
{
    public sealed record FilterAttendanceQuery(
    Guid? EmployeeId,
    Guid? ShiftId,

    DateOnly? attendanceDate,
    DateOnly? FromDate,
    DateOnly? ToDate,

    AttendanceStatus? Status,

    bool? IsManual,

    int? MinWorkedMinutes,
    int? MaxWorkedMinutes,

    int? MinLateMinutes,
    int? MaxLateMinutes,

    int? MinOvertimeMinutes,
    int? MaxOvertimeMinutes,

    int? MinEarlyLeaveMinutes,
    int? MaxEarlyLeaveMinutes,

    int PageNumber = 1,
    int PageSize = 10
) : IRequest<ResultT<PagedResult<GetOne>>>;
}

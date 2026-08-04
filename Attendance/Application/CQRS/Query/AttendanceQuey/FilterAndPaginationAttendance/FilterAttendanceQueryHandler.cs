using Attendance.Application.Comman;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Attendance.Application.CQRS.Query.AttendanceQuey.FilterAndPaginationAttendance
{
    public class FilterAttendanceQueryHandler : BaseHandler, IRequestHandler<FilterAttendanceQuery, ResultT<PagedResult<GetOne>>>
    {
        public FilterAttendanceQueryHandler(ICurrentUser currentUser,IUnitOfWork unitOfWork):base(currentUser,unitOfWork)
        {  
        }
        public async Task<ResultT<PagedResult<GetOne>>> Handle(FilterAttendanceQuery request, CancellationToken cancellationToken)
        {
            var attendance =  _unitOfWork.Attendancesreposatory
                .GetAsQueryable(x=>x.TenantId == TenantId,include: new System.Linq.Expressions.Expression<Func<Attendances, object>>[]
                {
                    x=>x.Shift
                },Tracking: false);

            #region Search
            if (request.EmployeeId is not null)
            {
                attendance = attendance
                    .Where(x => x.EmployeeId == request.EmployeeId);
            }

            if (request.ShiftId is not null)
            {
                attendance = attendance
                    .Where(x => x.Shift.PublicId == request.ShiftId);
            }

            if (request.attendanceDate is not null)
            {
                attendance = attendance
                    .Where(x => x.AttendanceDate == request.attendanceDate);
            }

            if (request.FromDate is not null)
            {
                attendance = attendance
                    .Where(x => x.AttendanceDate >= request.FromDate);
            }

            if (request.ToDate is not null)
            {
                attendance = attendance
                    .Where(x => x.AttendanceDate <= request.ToDate);
            }

            if (request.Status is not null)
            {
                attendance = attendance
                    .Where(x => x.Status == request.Status);
            }

            if (request.IsManual is not null)
            {
                attendance = attendance
                    .Where(x => x.IsManual == request.IsManual.Value);
            }

            if (request.MinWorkedMinutes is not null)
            {
                attendance = attendance
                    .Where(x => x.WorkedMinutes >= request.MinWorkedMinutes);
            }
            if (request.MaxWorkedMinutes is not null)
            {
                attendance = attendance
                    .Where(x => x.WorkedMinutes <= request.MaxWorkedMinutes);
            }

            if (request.MaxLateMinutes is not null)
            {
                attendance = attendance
                    .Where(x => x.LateMinutes <= request.MaxLateMinutes);
            }
            if (request.MinLateMinutes is not null)
            {
                attendance = attendance
                    .Where(x => x.LateMinutes >= request.MinLateMinutes);
            }

            if (request.MinOvertimeMinutes is not null)
            {
                attendance = attendance
                    .Where(x => x.OvertimeMinutes >= request.MinOvertimeMinutes);
            }

            if (request.MaxOvertimeMinutes is not null)
            {
                attendance = attendance
                    .Where(x => x.OvertimeMinutes <= request.MaxOvertimeMinutes);
            }

            if (request.MaxEarlyLeaveMinutes is not null)
            {
                attendance = attendance
                    .Where(x => x.EarlyLeaveMinutes <= request.MaxEarlyLeaveMinutes);
            }

            if (request.MinEarlyLeaveMinutes is not null)
            {
                attendance = attendance
                    .Where(x => x.EarlyLeaveMinutes >= request.MinEarlyLeaveMinutes);
            }

            #endregion
            #region Pagination
            attendance = attendance.OrderByDescending(x => x.AttendanceDate);
            var count = await attendance.CountAsync(cancellationToken);
            var PagesNumbers =(int)Math.Ceiling((double)count/request.PageSize);
            var result = await attendance
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync(cancellationToken);
            #endregion

            var date = result.Adapt<IList<GetOne>>();

            var response = new PagedResult<GetOne>
            {
                Data = date,
                TotalCount = count,
                TotalPages = PagesNumbers,
                PageSize = request.PageSize,
                CurrentPage = request.PageNumber
            };


            return ResultT<PagedResult<GetOne>>.Success(response);
        }
    }
}

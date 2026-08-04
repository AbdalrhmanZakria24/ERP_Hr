namespace Attendance.Application.CQRS.Query.AttendanceQuey.GetOneAttendance
{
    public class GetByIdAttendanceQueryValidator :AbstractValidator<GetByIdAttendanceQuery>
    {
        public GetByIdAttendanceQueryValidator()
        {
            RuleFor(x => x.attendanceId)
                .NotEmpty()
                .WithMessage("Attendance Id is required.");
        }
    }
}

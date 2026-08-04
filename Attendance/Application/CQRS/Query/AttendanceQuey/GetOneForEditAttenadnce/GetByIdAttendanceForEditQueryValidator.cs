namespace Attendance.Application.CQRS.Query.AttendanceQuey.GetOneForEditAttenadnce
{
    public class GetByIdAttendanceForEditQueryValidator :AbstractValidator<GetByIdAttendanceForEditQuery>
    {
        public GetByIdAttendanceForEditQueryValidator()
        {
            RuleFor(x => x.attendanceId)
                .NotEmpty()
                .WithMessage("Attendance Id is required.");
        }
    }
}

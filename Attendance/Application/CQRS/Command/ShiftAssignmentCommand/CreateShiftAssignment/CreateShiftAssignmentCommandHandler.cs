namespace Attendance.Application.CQRS.Command.ShiftAssignmentCommand.CreateShiftAssignment
{
    public class UpdateShiftAssignmentCommandHandler : BaseHandler,IRequestHandler<CreateShiftAssignmentCommand, ResultT<Guid>>
    {
        public UpdateShiftAssignmentCommandHandler(ICurrentUser currentUser, IUnitOfWork unitOfWork) : base(currentUser, unitOfWork)
        {
        }

        public async Task<ResultT<Guid>> Handle(CreateShiftAssignmentCommand request, CancellationToken cancellationToken)
        {
            var sift = await _unitOfWork.ShiftReposatory.GetOne(x => x.PublicId == request.shiftId);
            if (sift is null)
                return ResultT<Guid>.Failure(new Error("Shift.notFound", "shift is not found", ErrorType.NotFound));

            var shifAssignment = await _unitOfWork.ShiftAssignmentReposatory
                .GetAsEnumerable(x=>x.TenantId == TenantId &&
                x.EmployeeId == request.employeeId &&
                x.ShiftId == sift.Id&&
                x.FromDate == request.fromDate);

            if (shifAssignment.Any())
                return ResultT<Guid>.Failure(new Error(
            "ShiftAssignment.AlreadyExists",
            "Employee is already assigned to this shift.",
            ErrorType.Conflict));

            var create = new ShiftAssignment(request.employeeId, sift.Id, request.fromDate,request.toDate,TenantId);

            await _unitOfWork.ShiftAssignmentReposatory.Create(create);
            await _unitOfWork.CommiteAsync(cancellationToken);

            return ResultT<Guid>.Success(create.PublicId);

        }
    }
}

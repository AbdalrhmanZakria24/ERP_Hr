namespace Attendance.Application.CQRS.Command.ShiftAssignmentCommand.UpdateShiftAssignment
{
    public class UpdateShiftAssignmentCommandHandler : BaseHandler, IRequestHandler<UpdateShiftAssignmentCommand, ResultT<Guid>>
    {
        public UpdateShiftAssignmentCommandHandler(ICurrentUser currentUser, IUnitOfWork unitOfWork) : base(currentUser, unitOfWork)
        {
        }

        public async Task<ResultT<Guid>> Handle(UpdateShiftAssignmentCommand request, CancellationToken cancellationToken)
        {
            int? shiftId = null;

            if (request.shiftId.HasValue)
            {
                var shift = await _unitOfWork.ShiftReposatory
                    .GetOne(x => x.PublicId == request.shiftId.Value);

                if (shift is null)
                    return ResultT<Guid>.Failure(new Error("Shift.NotFound", "Shift not found..", ErrorType.Conflict));

                shiftId = shift.Id;
            }

            var shifAssignment = await _unitOfWork.ShiftAssignmentReposatory
                .GetOne(x => x.TenantId == TenantId && x.PublicId == request.ShiftAssignmentId);

            if (shifAssignment is null)
                return ResultT<Guid>.Failure(new Error(
            "ShiftAssignment.NotFound",
            "Shift assignment not found..",
            ErrorType.Conflict));

            shifAssignment.Update(request.employeeId, shiftId, request.fromDate, request.toDate);

            await _unitOfWork.CommiteAsync(cancellationToken);

            return ResultT<Guid>.Success(shifAssignment.PublicId);

        }
    }
}

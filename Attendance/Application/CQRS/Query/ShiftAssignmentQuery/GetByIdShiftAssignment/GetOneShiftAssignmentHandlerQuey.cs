namespace Attendance.Application.CQRS.Query.ShiftAssignmentQuery.GetByIdShiftAssignment
{
    public class GetOneShiftAssignmentHandlerQuey : BaseHandler,IRequestHandler<GetOneShiftAssignmentQuey, ResultT<GetOneShiftAssignment>>
    {
        public GetOneShiftAssignmentHandlerQuey(ICurrentUser currentUser,IUnitOfWork unitOfWork):base(currentUser,unitOfWork)
        {
        }
        public async Task<ResultT<GetOneShiftAssignment>> Handle(GetOneShiftAssignmentQuey request, CancellationToken cancellationToken)
        {
            var shiftAss = await _unitOfWork.ShiftAssignmentReposatory
                .GetOne(x=>x.TenantId ==TenantId && 
                x.PublicId == request.shiftAssignmentId ,
                include: new System.Linq.Expressions.Expression<Func<ShiftAssignment, object>>[]
                {
                    x=>x.Shift
                });

            if (shiftAss is null)
                return ResultT<GetOneShiftAssignment>
                    .Failure(new Error("ShiftAssignment.notfound", "Shift Assignment is not found",ErrorType.NotFound));

            var result = shiftAss.Adapt<GetOneShiftAssignment>();

            return ResultT<GetOneShiftAssignment>.Success(result);
        }
    }
}

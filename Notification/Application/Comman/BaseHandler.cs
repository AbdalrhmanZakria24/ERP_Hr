namespace Notification.Application.Comman
{
    public class BaseHandler
    {
        protected readonly ICurrentUser _currentUser;
        protected readonly IUnitOfWork _unitOfWork;

        public BaseHandler(ICurrentUser currentUser,IUnitOfWork unitOfWork)
        {
            _currentUser = currentUser;
            _unitOfWork = unitOfWork;
        }

        protected Guid TenantId => _currentUser.TenantId;
        protected string UserId => _currentUser.UserId;
    }
}

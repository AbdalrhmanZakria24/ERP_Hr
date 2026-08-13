namespace Identity.Applications.Interfaces
{
    public interface IUnitOfWork
    {
        public IReposatory<RefreshToken> RefreshTokenreposatory { get; }
        public IReposatory<ApplicationUserOtp> ApplicationUserOtpreposatory { get; }
        public IReposatory<TenantReference> TenantReferenceReposatory { get; }
        public Task CommaitAsync();
        public void Dispose();
    }
}

namespace Identity.Infrastructure.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly IdentityDBcontext _dBcontext;

        public UnitOfWork(IReposatory<RefreshToken> RefreshTokenreposatory,
            IReposatory<ApplicationUserOtp> ApplicationUserOtpreposatory,
            IReposatory<TenantReference> TenantReferenceReposatory,
            IdentityDBcontext dBcontext)
        {
            this.RefreshTokenreposatory = RefreshTokenreposatory;
            this.ApplicationUserOtpreposatory = ApplicationUserOtpreposatory;
            this.TenantReferenceReposatory = TenantReferenceReposatory;
            _dBcontext = dBcontext;
        }

        public IReposatory<RefreshToken> RefreshTokenreposatory { get; }
        public IReposatory<ApplicationUserOtp> ApplicationUserOtpreposatory { get; }
        public IReposatory<TenantReference> TenantReferenceReposatory { get; }

        public void Dispose()
        {
            _dBcontext.Dispose();
        }

        public async Task CommaitAsync()
        {
            await _dBcontext.SaveChangesAsync();
        }
    }
}

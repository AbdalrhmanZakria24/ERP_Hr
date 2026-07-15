namespace Identity.Infrastructure.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly IdentityDBcontext _dBcontext;

        public UnitOfWork(IReposatory<RefreshToken> RefreshTokenreposatory,
            IReposatory<ApplicationUserOtp> ApplicationUserOtpreposatory,
            IdentityDBcontext dBcontext)
        {
            this.RefreshTokenreposatory = RefreshTokenreposatory;
            this.ApplicationUserOtpreposatory = ApplicationUserOtpreposatory;
            _dBcontext = dBcontext;
        }

        public IReposatory<RefreshToken> RefreshTokenreposatory { get; }
        public IReposatory<ApplicationUserOtp> ApplicationUserOtpreposatory { get; }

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

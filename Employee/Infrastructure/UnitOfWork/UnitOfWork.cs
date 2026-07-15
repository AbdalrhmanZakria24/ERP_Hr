
using Employee.Domain.Entities;

namespace Employee.Infrastructure.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly EmployeeDBContext _employeeDB;

        public UnitOfWork(EmployeeDBContext employeeDB,
            IReposatory<Domain.Entities.Employee> Employeereposatory,
            IReposatory<Department> Departmentreposatory,
            IReposatory<Branch> Branchreposatory,
            IReposatory<Position> Positionreposatory
            )
        {
            _employeeDB = employeeDB;
            this.Employeereposatory = Employeereposatory;
            this.Departmentreposatory = Departmentreposatory;
            this.Branchreposatory = Branchreposatory;
            this.Positionreposatory = Positionreposatory;
        }

        public IReposatory<Domain.Entities.Employee> Employeereposatory { get; }
        public IReposatory<Department> Departmentreposatory { get; }
        public IReposatory<Branch> Branchreposatory { get; }
        public IReposatory<Position> Positionreposatory { get; }

        public void Dispose() => _employeeDB.Dispose();

        public async Task CommmiteAsync() => await _employeeDB.SaveChangesAsync();
    }
}

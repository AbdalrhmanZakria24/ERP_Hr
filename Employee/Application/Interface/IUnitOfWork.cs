using Employee.Domain.Entities;

namespace Employee.Application.Interface
{
    public interface IUnitOfWork
    {
        public IReposatory<Domain.Entities.Employee> Employeereposatory { get; }
        public IReposatory<Department> Departmentreposatory { get; }
        public IReposatory<Branch> Branchreposatory { get; }
        public IReposatory<Position> Positionreposatory { get; }

        public void Dispose();
        public  Task CommmiteAsync();
    }
}

using Blazor_CRUD_day2.Data;
using Blazor_CRUD_day2.Interface;
using Blazor_CRUD_day2.Models;

namespace Blazor_CRUD_day2.Services
{
    public class Employee : IEmployee
    {
        private readonly EmpDbContext _context;
        public Employee(EmpDbContext x)
        {
            _context = x;
        }
        public List<Models.Employee> GetAllEmployees()
        {
            var emplist = _context.Employees.ToList();
            return emplist;
        }

        public int AddEmployee(Models.Employee employee)
        {
            _context.Add(employee);
            return _context.SaveChanges();
            
        }

        public int DeleteEmployee(int id)
        {
            throw new NotImplementedException();
        }

        public int UpdateEmployee(Models.Employee employee)
        {
            _context.Update(employee);
            int i = _context.SaveChanges();
            return i;
        }
    }
}

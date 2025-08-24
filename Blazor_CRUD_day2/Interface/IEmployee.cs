using Blazor_CRUD_day2.Models;

namespace Blazor_CRUD_day2.Interface
{
    public interface IEmployee
    {
        List<Employee> GetAllEmployees();
        int AddEmployee(Employee employee);
        int UpdateEmployee(Employee employee);
        int DeleteEmployee(int id);
    }
}

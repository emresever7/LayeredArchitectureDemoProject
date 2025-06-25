using Project.DataAccess;
using Project.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Business;

public class EmployeeManager : IEmployeeService
{
    IEmployeeDal _employeeDal;

    public EmployeeManager(IEmployeeDal employeeDal)
    {
        _employeeDal = employeeDal;
    }

    public List<Employee> GetAll()
    {
        return _employeeDal.GetAll();
    }
}

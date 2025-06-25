using Microsoft.EntityFrameworkCore;
using Project.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.DataAccess
{
    public class EFEmployeeDal : IEmployeeDal
    {
        public void Add(Employee entity)
        {
            using (NorthwindContext context = new NorthwindContext())
            {
                context.Employees.Add(entity);
                context.SaveChanges();
            }
        }

        public async Task AddAsync(Employee entity)
        {
            NorthwindContext context = new NorthwindContext();
            await context.Employees.AddAsync(entity);
            await context.SaveChangesAsync();
        }

        public void Delete(Employee entity)
        {
            using (NorthwindContext context = new NorthwindContext())
            {
                context.Employees.Remove(context.Employees.SingleOrDefault(e => e.EmployeeId == entity.EmployeeId));
                context.SaveChanges();
            }
        }

        public async Task DeleteAsync(Employee entity)
        {
            NorthwindContext context = new NorthwindContext();
            var toDelete = await context.Employees.SingleOrDefaultAsync(e => e.EmployeeId == entity.EmployeeId);
            if (toDelete != null)
            {
                context.Employees.Remove(toDelete);
                await context.SaveChangesAsync();
            }
        }

        public List<Employee> GetAll()
        {
            using (NorthwindContext context = new NorthwindContext())
            {
                return context.Employees.ToList();
            }
        }

        public Task<List<Employee>> GetAllAsync()
        {
            NorthwindContext context = new NorthwindContext();
            return context.Employees.ToListAsync();
        }

        public Employee GetById(int id)
        {
            using (NorthwindContext context = new NorthwindContext())
            {
                return context.Employees.SingleOrDefault(e => e.EmployeeId == id);
            }
        }

        public Task<Employee> GetByIdAsync(int id)
        {
            NorthwindContext context = new NorthwindContext();
            return context.Employees.SingleOrDefaultAsync(e => e.EmployeeId == id);
        }

        public void Update(Employee entity)
        {
            using (NorthwindContext context = new NorthwindContext())
            {
                var employeeToUpdate = context.Employees.SingleOrDefault(e => e.EmployeeId == entity.EmployeeId);
                if (employeeToUpdate == null) return;

                employeeToUpdate.FirstName = entity.FirstName;
                employeeToUpdate.LastName = entity.LastName;
                employeeToUpdate.Title = entity.Title;
                employeeToUpdate.TitleOfCourtesy = entity.TitleOfCourtesy;
                employeeToUpdate.BirthDate = entity.BirthDate;
                employeeToUpdate.HireDate = entity.HireDate;
                employeeToUpdate.Address = entity.Address;
                employeeToUpdate.City = entity.City;
                employeeToUpdate.Region = entity.Region;
                employeeToUpdate.PostalCode = entity.PostalCode;
                employeeToUpdate.Country = entity.Country;
                employeeToUpdate.HomePhone = entity.HomePhone;
                employeeToUpdate.Extension = entity.Extension;
                employeeToUpdate.Photo = entity.Photo;
                employeeToUpdate.Notes = entity.Notes;
                employeeToUpdate.ReportsTo = entity.ReportsTo;
                employeeToUpdate.PhotoPath = entity.PhotoPath;

                context.SaveChanges();
            }
        }

        public async Task UpdateAsync(Employee entity)
        {
            NorthwindContext context = new NorthwindContext();
            var employeeToUpdate = await context.Employees.SingleOrDefaultAsync(e => e.EmployeeId == entity.EmployeeId);
            if (employeeToUpdate == null) return;

            employeeToUpdate.FirstName = entity.FirstName;
            employeeToUpdate.LastName = entity.LastName;
            employeeToUpdate.Title = entity.Title;
            employeeToUpdate.TitleOfCourtesy = entity.TitleOfCourtesy;
            employeeToUpdate.BirthDate = entity.BirthDate;
            employeeToUpdate.HireDate = entity.HireDate;
            employeeToUpdate.Address = entity.Address;
            employeeToUpdate.City = entity.City;
            employeeToUpdate.Region = entity.Region;
            employeeToUpdate.PostalCode = entity.PostalCode;
            employeeToUpdate.Country = entity.Country;
            employeeToUpdate.HomePhone = entity.HomePhone;
            employeeToUpdate.Extension = entity.Extension;
            employeeToUpdate.Photo = entity.Photo;
            employeeToUpdate.Notes = entity.Notes;
            employeeToUpdate.ReportsTo = entity.ReportsTo;
            employeeToUpdate.PhotoPath = entity.PhotoPath;

            await context.SaveChangesAsync();
        }
    }
}

using Microsoft.EntityFrameworkCore;
using Project.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.DataAccess
{
    public class EFCustomerDal : ICustomerDal
    {
        public void Add(Customer entity)
        {
            using (NorthwindContext context = new NorthwindContext())
            {
                context.Customers.Add(entity);
                context.SaveChanges();
            }
        }

        public async Task AddAsync(Customer entity)
        {
            NorthwindContext context = new NorthwindContext();
            await context.Customers.AddAsync(entity);
            await context.SaveChangesAsync();
        }

        public void Delete(Customer entity)
        {
            using (NorthwindContext context = new NorthwindContext())
            {
                context.Customers.Remove(context.Customers.SingleOrDefault(c => c.CustomerId == entity.CustomerId));
                context.SaveChanges();
            }
        }

        public async Task DeleteAsync(Customer entity)
        {
            NorthwindContext context = new NorthwindContext();
            var toDelete = await context.Customers.SingleOrDefaultAsync(c => c.CustomerId == entity.CustomerId);
            if (toDelete != null)
            {
                context.Customers.Remove(toDelete);
                await context.SaveChangesAsync();
            }
        }

        public List<Customer> GetAll()
        {
            using (NorthwindContext context = new NorthwindContext())
            {
                return context.Customers.ToList();
            }
        }

        public Task<List<Customer>> GetAllAsync()
        {
            NorthwindContext context = new NorthwindContext();
            return context.Customers.ToListAsync();
        }

        public Customer GetById(int id)
        {
            using (NorthwindContext context = new NorthwindContext())
            {
                return context.Customers.SingleOrDefault(c => c.CustomerId == id.ToString());
            }
        }

        public Task<Customer> GetByIdAsync(int id)
        {
            NorthwindContext context = new NorthwindContext();
            return context.Customers.SingleOrDefaultAsync(c => c.CustomerId == id.ToString());
        }

        public void Update(Customer entity)
        {
            using (NorthwindContext context = new NorthwindContext())
            {
                var customerToUpdate = context.Customers.SingleOrDefault(c => c.CustomerId == entity.CustomerId);

                if (customerToUpdate == null) return;

                customerToUpdate.CompanyName = entity.CompanyName;
                customerToUpdate.ContactName = entity.ContactName;
                customerToUpdate.ContactTitle = entity.ContactTitle;
                customerToUpdate.Address = entity.Address;
                customerToUpdate.City = entity.City;
                customerToUpdate.Region = entity.Region;
                customerToUpdate.PostalCode = entity.PostalCode;
                customerToUpdate.Country = entity.Country;
                customerToUpdate.Phone = entity.Phone;
                customerToUpdate.Fax = entity.Fax;

                context.SaveChanges();
            }
        }

        public async Task UpdateAsync(Customer entity)
        {
            NorthwindContext context = new NorthwindContext();
            var customerToUpdate = await context.Customers.SingleOrDefaultAsync(c => c.CustomerId == entity.CustomerId);
            if (customerToUpdate == null) return;

            customerToUpdate.CompanyName = entity.CompanyName;
            customerToUpdate.ContactName = entity.ContactName;
            customerToUpdate.ContactTitle = entity.ContactTitle;
            customerToUpdate.Address = entity.Address;
            customerToUpdate.City = entity.City;
            customerToUpdate.Region = entity.Region;
            customerToUpdate.PostalCode = entity.PostalCode;
            customerToUpdate.Country = entity.Country;
            customerToUpdate.Phone = entity.Phone;
            customerToUpdate.Fax = entity.Fax;

            await context.SaveChangesAsync();
        }
    }
}

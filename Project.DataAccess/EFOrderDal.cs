using Microsoft.EntityFrameworkCore;
using Project.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.DataAccess;

public class EFOrderDal : IOrderDal
{
    public void Add(Order entity)
    {
        // using ifadesi, IDisposable arayüzünü uygulayan nesnelerin kullanımını kolaylaştırmak için kullanılan bir yapıdır. Bu ifade, belirli bir kod bloğunun sonunda nesnenin otomatik olarak dispose edilmesini sağlar. Bu, özellikle veritabanı bağlantıları gibi kaynakları yönetirken önemlidir, çünkü bu tür kaynaklar kullanıldıktan sonra serbest bırakılmalıdır.
        using (NorthwindContext context = new NorthwindContext())
        {
            context.Orders.Add(entity);
            context.SaveChanges();
        }
    }

    public async Task AddAsync(Order entity)
    {
        NorthwindContext context = new NorthwindContext();
        await context.Orders.AddAsync(entity);
        await context.SaveChangesAsync();
    }

    public void Delete(Order entity)
    {
        using (NorthwindContext context = new NorthwindContext())
        {
            context.Orders.Remove(context.Orders.SingleOrDefault(o => o.OrderId == entity.OrderId));
            context.SaveChanges();
        }
    }

    public Task DeleteAsync(Order entity)
    {
        NorthwindContext context = new NorthwindContext();
        var toDelete = context.Orders.SingleOrDefault(o => o.OrderId == entity.OrderId);
        if (toDelete != null)
        {
            context.Orders.Remove(toDelete);
            return context.SaveChangesAsync();
        }

        return Task.CompletedTask;
    }

    public List<Order> GetAll()
    {
        using (NorthwindContext context = new NorthwindContext())
        {
            return context.Orders.ToList();
        }
        //Dispose
    }

    public Task<List<Order>> GetAllAsync()
    {
        NorthwindContext context = new NorthwindContext();
        return context.Orders.ToListAsync();
    }

    public Order GetById(int id)
    {
        using (NorthwindContext context = new NorthwindContext())
        {
            return context.Orders.SingleOrDefault(p => p.OrderId == id);
        }
    }

    public Task<Order> GetByIdAsync(int id)
    {
        NorthwindContext context = new NorthwindContext();
        return context.Orders.SingleOrDefaultAsync(p => p.OrderId == id);
    }

    public void Update(Order entity)
    {
        using (NorthwindContext context = new NorthwindContext())
        {
            var orderToUpdate = context.Orders.SingleOrDefault(o => o.OrderId == entity.OrderId);
            if (orderToUpdate == null) return;

            orderToUpdate.CustomerId = entity.CustomerId;
            orderToUpdate.EmployeeId = entity.EmployeeId;
            orderToUpdate.OrderDate = entity.OrderDate;
            orderToUpdate.RequiredDate = entity.RequiredDate;
            orderToUpdate.ShippedDate = entity.ShippedDate;
            orderToUpdate.ShipVia = entity.ShipVia;
            orderToUpdate.Freight = entity.Freight;
            orderToUpdate.ShipName = entity.ShipName;
            orderToUpdate.ShipAddress = entity.ShipAddress;
            orderToUpdate.ShipCity = entity.ShipCity;
            orderToUpdate.ShipRegion = entity.ShipRegion;
            orderToUpdate.ShipPostalCode = entity.ShipPostalCode;
            orderToUpdate.ShipCountry = entity.ShipCountry;

            context.SaveChanges();
        }
    }

    public Task UpdateAsync(Order entity)
    {
        NorthwindContext context = new NorthwindContext();
        var orderToUpdate = context.Orders.SingleOrDefault(o => o.OrderId == entity.OrderId);
        if (orderToUpdate == null) return Task.CompletedTask;

        orderToUpdate.CustomerId = entity.CustomerId;
        orderToUpdate.EmployeeId = entity.EmployeeId;
        orderToUpdate.OrderDate = entity.OrderDate;
        orderToUpdate.RequiredDate = entity.RequiredDate;
        orderToUpdate.ShippedDate = entity.ShippedDate;
        orderToUpdate.ShipVia = entity.ShipVia;
        orderToUpdate.Freight = entity.Freight;
        orderToUpdate.ShipName = entity.ShipName;
        orderToUpdate.ShipAddress = entity.ShipAddress;
        orderToUpdate.ShipCity = entity.ShipCity;
        orderToUpdate.ShipRegion = entity.ShipRegion;
        orderToUpdate.ShipPostalCode = entity.ShipPostalCode;
        orderToUpdate.ShipCountry = entity.ShipCountry;

        return context.SaveChangesAsync();
    }
}

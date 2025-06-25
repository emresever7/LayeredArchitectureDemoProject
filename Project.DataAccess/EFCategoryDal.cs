using Microsoft.EntityFrameworkCore;
using Project.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.DataAccess;

public class EFCategoryDal : ICategoryDal
{
    public void Add(Category entity)
    {
        using (NorthwindContext context = new NorthwindContext())
        {
            context.Categories.Add(entity);
            context.SaveChanges();
        }
    }

    public async Task AddAsync(Category entity)
    {
        NorthwindContext context = new NorthwindContext();
        await context.Categories.AddAsync(entity);
        await context.SaveChangesAsync();
    }

    public void Delete(Category entity)
    {
        using (NorthwindContext context = new NorthwindContext())
        {
            context.Categories.Remove(context.Categories.SingleOrDefault(c => c.CategoryId == entity.CategoryId));
            context.SaveChanges();
        }
    }

    public async Task DeleteAsync(Category entity)
    {
        NorthwindContext context = new NorthwindContext();
        context.Categories.Remove(await context.Categories.SingleOrDefaultAsync(c => c.CategoryId == entity.CategoryId));
        await context.SaveChangesAsync();
    }

    public List<Category> GetAll()
    {
        using (NorthwindContext context = new NorthwindContext())
        {
            return context.Categories.ToList();
        }
    }

    public Task<List<Category>> GetAllAsync()
    {
        NorthwindContext context = new NorthwindContext();
        return context.Categories.ToListAsync();
    }

    public Category GetById(int id)
    {
        using (NorthwindContext context = new NorthwindContext())
        {
            return context.Categories.SingleOrDefault(c => c.CategoryId == id);
        }
    }

    public Task<Category> GetByIdAsync(int id)
    {
        NorthwindContext context = new NorthwindContext();
        return context.Categories.SingleOrDefaultAsync(c => c.CategoryId == id);
    }

    public void Update(Category entity)
    {
        using (NorthwindContext context = new NorthwindContext())
        {
            var categoryToUpdate = context.Categories.SingleOrDefault(c => c.CategoryId == entity.CategoryId);

            categoryToUpdate.CategoryName = entity.CategoryName;
            categoryToUpdate.Description = entity.Description;
            categoryToUpdate.Picture = entity.Picture;

            context.SaveChanges();
        }
    }

    public async Task UpdateAsync(Category entity)
    {
        NorthwindContext context = new NorthwindContext();
        var categoryToUpdate = await context.Categories.SingleOrDefaultAsync(c => c.CategoryId == entity.CategoryId);

        categoryToUpdate.CategoryName = entity.CategoryName;
        categoryToUpdate.Description = entity.Description;
        categoryToUpdate.Picture = entity.Picture;

        await context.SaveChangesAsync();
    }
}

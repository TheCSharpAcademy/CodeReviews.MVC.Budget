using Budget.MVC.NathanJenner.Models;
using Microsoft.EntityFrameworkCore;

namespace Budget.MVC.NathanJenner.Data;

public class CategoryRepository
{
    private readonly ApplicationDbContext _context;
    public CategoryRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<CategoryModel>> GetAll()
    {
        return await _context.Set<CategoryModel>().ToListAsync();
    }

    public async Task<CategoryModel?> GetById(int id)
    {
        return await _context.Set<CategoryModel>().FindAsync(id);
    }

    public async Task Add(CategoryModel entity)
    {
        await _context.Set<CategoryModel>().AddAsync(entity);
        await _context.SaveChangesAsync();
    }

    public async Task Update(CategoryModel entity)
    {
        _context.Entry(entity).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    public async Task Delete(int id)
    {
        var entity = await _context.Set<CategoryModel>().FindAsync(id);
        if (entity != null)
        {
            _context.Set<CategoryModel>().Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}

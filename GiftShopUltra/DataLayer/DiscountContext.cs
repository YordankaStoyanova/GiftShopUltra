using BusinessLayer;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer
{
    public class DiscountContext : IDb<Discount, int>
    {
        private readonly GiftShopUltraDbContext dbContext;

        public DiscountContext(GiftShopUltraDbContext context)
        {
            dbContext = context;
        }

        public async Task Create(Discount item)
        {
            dbContext.Discounts.Add(item);
            await dbContext.SaveChangesAsync();
        }

        public async Task<Discount> Read(int key, bool useNavigationalProperties = false, bool isReadOnly = false)
        {
            IQueryable<Discount> query = dbContext.Discounts;
            if (isReadOnly) query = query.AsNoTrackingWithIdentityResolution();
            if (useNavigationalProperties) query = query.Include(d => d.Orders);
            var discount = await query.FirstOrDefaultAsync(d => d.Id == key);
            if (discount is null) throw new KeyNotFoundException();
            return discount;
        }

        public async Task<List<Discount>> ReadAll( bool useNavigationalProperties = false, bool isReadOnly = false)
        {
            IQueryable<Discount> query = dbContext.Discounts;
            if (isReadOnly) query = query.AsNoTrackingWithIdentityResolution();
            if (useNavigationalProperties) query = query.Include(d => d.Orders);
            return await query.ToListAsync();
        }

        public async Task Update(Discount item, bool useNavigationalProperties = false)
        {
            var discount = await Read(item.Id, useNavigationalProperties);
            dbContext.Entry(discount).CurrentValues.SetValues(item);
            await dbContext.SaveChangesAsync();
        }


        public async Task Delete(int key)
        {
            var discount = await Read(key);
            dbContext.Discounts.Remove(discount);
            await dbContext.SaveChangesAsync();
        }
    }
}

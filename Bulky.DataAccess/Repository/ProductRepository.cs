using Bulky.DataAccess.Data;
using Bulky.DataAccess.Repository.IRepository;
using Bulky.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bulky.DataAccess.Repository
{
    public class ProductRepository: Repository<Product>, IProductRepostory
    {
        private readonly ApplicationDbContext _db;
        public ProductRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }
        public void Update(Product obj)
        {
            var objprod = _db.products.FirstOrDefault(x => x.Id == obj.Id);
            if (objprod != null)
            {
                objprod.Title = obj.Title;
                objprod.Description = obj.Description;
                objprod.ISBN = obj.ISBN;
                objprod.Author = obj.Author;
                objprod.ListPrice = obj.ListPrice;
                objprod.Price = obj.Price;
                objprod.Price50 = obj.Price50;
                objprod.Price100 = obj.Price100;
                objprod.CategoryId = obj.CategoryId;
                if (obj.ImageUrl != null)
                {
                    objprod.ImageUrl = obj.ImageUrl;
                }
            }

        }
    }

    
}

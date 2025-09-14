using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bulky.DataAccess.Repository.IRepository
{
    public interface IUnitOfWork
    {
        ICategoryRepository Category { get; }
        IProductRepostory Product { get; }  
        ICompanyRepository Company { get; }  

        void Save(); // Method to save changes to the database
    }
}

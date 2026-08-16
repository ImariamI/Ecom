using Ecom.Core.DTO;
using Ecom.Core.Entities.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Core.Interfaces
{
    public interface IproductRepositry:IGenericRepositry<Product>
    {
        Task<bool>AddAsync(AddProductDTO productDTO);
        Task<bool>UpdateAsync(UpdateProductDTO updateProductDTO);
        Task DeleteAsync(Product product);
        Task<IEnumerable<ProductDTO>> GetAllProductsAsync(string sort, int? CategoryID, int pageSize, int pageNumber);
    }
}

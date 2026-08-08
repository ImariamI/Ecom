using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Core.Interfaces
{
    public interface IUnitOfWork
    {
        public IcategoryRepositry categoryRepositry {  get; }
        public IphotoRepositry photoRepositry {  get; }
        public IproductRepositry productRepositry {  get; }
    }
}

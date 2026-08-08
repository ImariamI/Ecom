using Ecom.Core.Entities.Product;
using Ecom.infrastructure.Date;
using Ecom.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.infrastructure.Repositries
{
    public class PhotoRepositry : GenericRepositries<Photo>, IphotoRepositry
    {
        public PhotoRepositry(AppDbcontext context) : base(context)
        {
        }
    }
}

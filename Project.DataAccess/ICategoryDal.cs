using Project.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.DataAccess;

internal interface ICategoryDal:IEntityRepository<Category>, IAsyncEntityRepository<Category>
{
}

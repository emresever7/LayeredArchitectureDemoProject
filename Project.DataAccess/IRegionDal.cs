using Project.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.DataAccess;

internal interface IRegionDal:IEntityRepository<Region>, IAsyncEntityRepository<Region>
{
}

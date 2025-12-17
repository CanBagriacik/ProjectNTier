using Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Map.Options
{
    public class SupplierMap:BaseMap<Supplier>
    {
        public SupplierMap()
        {
            ToTable("Tedarikçiler");
            Property(x => x.CompanyName).HasColumnName("Şirket Ismi");

        }
    }
}

using Entities.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration.Conventions;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Map.Options
{
    public class OrderDetailMap:BaseMap<OrderDetail>
    {
        public OrderDetailMap()
        {
            ToTable("Satışlar");
            Ignore(x => x.ID);
            HasKey(x => new
            {
             x.OrderID,
             x.ProductID

            });
        }
    }
}

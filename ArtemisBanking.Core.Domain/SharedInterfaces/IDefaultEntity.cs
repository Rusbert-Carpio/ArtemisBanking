using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArtemisBanking.Core.Domain.SharedInterfaces
{
    public interface IDefaultEntity
    {
        public bool IsDeleted { get; set; }
        public String CreatedById { get; set; }
        public DateTime CreatedDate { get; set; } 
    }
}

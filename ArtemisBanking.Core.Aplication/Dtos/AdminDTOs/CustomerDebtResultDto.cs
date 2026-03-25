using ArtemisBanking.Core.Aplication.Dtos.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArtemisBanking.Core.Aplication.Dtos.AdminDTOs
{
    public class CustomerDebtResultDto
    {
        public List<ApplicationUserDto>? Customers { get; set; }
        public Dictionary<string, decimal>? CustomerDebts { get; set; }
        public decimal SystemAverage { get; set; }
    }
}

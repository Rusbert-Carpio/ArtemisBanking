using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArtemisBanking.Core.Aplication.Dtos.User
{
    public class ApplicationUserDto
    {
        public string? Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName => $"{FirstName} {LastName}";
        public string Identification { get; set; }
        public string Email { get; set; }
        public string UserName { get; set; }
        public string? Password { get; set; }
        public string? ConfirmPassword { get; set; }
        public string? UserType { get; set; }
        public decimal InitialAmount { get; set; }
        public decimal AdditionalAmount { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public string? CreatedById { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? ParentApplicationUserId { get; set; }

        public bool HasError { get; set; }
        public List<string> Errors { get; set; }
    }
}

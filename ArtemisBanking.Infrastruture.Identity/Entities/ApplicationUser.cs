using ArtemisBanking.Core.Domain.SharedInterfaces;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Collections.Specialized.BitVector32;

namespace ArtemisBanking.Core.Domain.Entities
{
    public class ApplicationUser : IdentityUser, IDefaultEntity
    {
        public string FirstName { get; set; }
        public  string LastName { get; set; }
        public string Identification { get; set; }
        public string? ParentApplicationUserId { get; set; }

        public string? ActivationToken { get; set; }
        public string? PasswordResetToken { get; set; }
        public DateTime? PasswordResetTokenExpiry { get; set; }

        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public required string CreatedById { get; set; }
        public DateTime CreatedDate { get; set; }

    }
}

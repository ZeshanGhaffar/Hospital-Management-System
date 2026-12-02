using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Shared.Models
{
    public class User
    {
        public int Id { get; set; }
        public int? StaffId { get; set; }
        public int? DoctorId { get; set; }
        public int? PatientId { get; set; }
        public string UserLoginName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string? ResetToken { get; set; }
        public DateTime? ResetTokenExpiry { get; set; }
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiry { get; set; }
        public bool IsActive { get; set; }
        public DateTime LastLoginAt { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string? Role { get; set; }
    }
}

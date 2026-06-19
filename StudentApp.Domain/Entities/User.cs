using System;
using System.Collections.Generic;
using System.Text;

namespace StudentApp.Domain.Entities
{
    public class User
    {
        public Guid Id { get; set; }
        public Guid StudentId { get; set; } // FK hacia Student
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime? LastLogin { get; set; }
        public string? RefreshToken { get; set; }
        public DateTime? TokenExpires { get; set; }
        public DateTime? RefreshTokenExpiryTime { get; set; }
        public Student Student { get; set; }
    }
}

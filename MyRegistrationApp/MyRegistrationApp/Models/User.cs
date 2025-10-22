using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyRegistrationApp.Models;

[Index("Email", Name = "UQ__Users__A9D1053413DC25CD", IsUnique = true)]
[Index("UserName", Name = "UQ__Users__C9F284565F764FDE", IsUnique = true)]
public partial class User
{
    [Key]
    public Guid Id { get; set; }

    [StringLength(100)]
    public string FirstName { get; set; } = null!;

    [StringLength(100)]
    public string LastName { get; set; } = null!;

    [StringLength(100)]
    public string UserName { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string Password { get; set; } = null!;

    [StringLength(150)]
    [Unicode(false)]
    public string Email { get; set; } = null!;

    public DateOnly? DateOfBirth { get; set; }

    public bool IsActive { get; set; }

    public bool IsEmailVerified { get; set; }

    [StringLength(6)]
    [Unicode(false)]
    public string VerificationCode { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime CreatedAt { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? VerifiedAt { get; set; }
}

using System;
using System.Collections.Generic;

namespace LoginApp.API;

public partial class User
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? Email { get; set; }
}

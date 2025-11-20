using System;
using System.Collections.Generic;

namespace srez2.Data;

public partial class Category
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<Device> Devices { get; set; } = new List<Device>();
}

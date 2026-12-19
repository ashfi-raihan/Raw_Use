using System;
using System.Collections.Generic;

namespace Lab.Data.Entities;

public partial class Department
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public virtual ICollection<Major> Majors { get; set; } = new List<Major>();
}

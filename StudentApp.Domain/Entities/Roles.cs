using System;
using System.Collections.Generic;
using System.Text;

namespace StudentApp.Domain.Entities
{
    public class Role
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }
}

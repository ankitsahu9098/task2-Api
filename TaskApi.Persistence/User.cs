using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskApi.Persistence
{
    public sealed class User
    {
        public int Id { get; set; } 
        public string Userid { get; set; }
        public string Password { get; set; }
        public string Name { get; set; }
    }
}

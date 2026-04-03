using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskApi.Persistence
{
    public sealed class Question
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public int UserId { get; set; }
        public DateTime Created_On { get; set; }
    }
}

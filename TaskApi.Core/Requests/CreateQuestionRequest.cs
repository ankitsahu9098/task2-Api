using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskApi.Core.Requests
{
    public sealed class CreateQuestionRequest
    {
        public string Title { get; set; }
        public DateTime CreatedOn { get; set; }
    }
}

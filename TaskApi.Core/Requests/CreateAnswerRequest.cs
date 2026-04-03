using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskApi.Core.Requests
{
    public sealed class CreateAnswerRequest
    {
        public string Title { get; set; }
        public int QuestionId { get; set; }
        public int UserId { get; set; }
    }
}

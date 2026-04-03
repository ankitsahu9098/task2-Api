using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskApi.Core.Dtos
{
    public sealed class QuestionDto(int Id, string Title, int Userid, DateTime Created_On)
    {
        public int Id { get; set; } = Id;
        public string Title { get; set; } = Title;
        public int Userid { get; set; } = Userid;
        public DateTime Created_On { get; set; } = Created_On;
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskApi.Core.Dtos
{
    public sealed class AnswerDto(int id, string title, int questionId, int userId, DateTime createdOn)
    {
        public int Id { get; set; } = id;
        public string Title { get; set; } = title;
        public int QuestionId { get; set; } = questionId;
        public int UserId { get; set; } = userId;
        public DateTime CreatedOn { get; set; } = createdOn;


    }
}

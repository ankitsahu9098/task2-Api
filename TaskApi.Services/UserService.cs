using Microsoft.Extensions.Logging;
using TaskApi.Core.Dtos;
using TaskApi.Core.Requests;
using TaskApi.Persistence;

namespace TaskApi.Services
{
    public sealed class UserService
    {
        private readonly AppDbContext _dbContext;
        private readonly ILogger<UserService> _logger;
        public UserService(AppDbContext dbContext, ILogger<UserService> logger)
        {
            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
            _logger = logger;
        }

        public User Login(string username, string password)
        {
            User? user = _dbContext.Users
                .Where(user => user.Userid == username && user.Password == password)
                .FirstOrDefault();
            return user;
        }

        public bool isUserExist(string username)
        {
            User? user = _dbContext.Users
                .Where(user => user.Userid == username)
                .FirstOrDefault();
            return false;

        }

        public IEnumerable<QuestionDto> GetQuestions()
        {
            IList<QuestionDto> questions = _dbContext.Questions
                        .Select(questions => new QuestionDto(questions.Id, questions.Title, questions.UserId, questions.Created_On))
                        //.OrderByDescending(q => q.Created_on)
                        .ToList();
            return questions;
        }

        public bool AddQuestion(CreateQuestionRequest request, string username)
        {
            if (isUserExist(username))
            {
                Question question = new Question
                {
                    Title = request.Title,
                    Created_On = DateTime.Now
                };
                _dbContext.Questions.Add(question);
                _dbContext.SaveChanges();
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool AddAnswer(CreateAnswerRequest request, string username)
        {
            if (isUserExist(username))
            {
                Answer answer = new Answer
                {
                    Title = request.Title,
                    QuestionId = request.QuestionId,
                    UserId = request.UserId,
                    CreatedOn = DateTime.Now
                };
                _dbContext.Answers.Add(answer);
                _dbContext.SaveChanges();
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool DeleteQuestion(int questionId, int userid)
        {
          
                Question? question = _dbContext.Questions
                    .Where(question => question.Id == questionId)
                    .FirstOrDefault();
                if (question == null || question.UserId != userid)
                {
                    return false;
                
                }
                 _dbContext.Questions.Remove(question);
                 _dbContext.SaveChanges();
                  return true;
        }
          
    
    }
 }


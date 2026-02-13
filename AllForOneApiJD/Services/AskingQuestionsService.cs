using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AllForOneApiJD.Services
{
    public class AskingQuestionsService
    {
        public string AskQuestion(string name, string wakeUpTime)
        {
            return $"Hello, {name}! You Woke up at {wakeUpTime}.";
        }
    }
}
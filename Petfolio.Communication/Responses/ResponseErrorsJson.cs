using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Petfolio.Communication.Responses
{
    public class ResponseErrorsJson { 
        //lista vazia, evita erro por ser nulo
        public List<string> Errors { get; set; } = new List<string>();
    }
}

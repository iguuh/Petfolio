using Petfolio.Communication.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Petfolio.Application.UseCases.Pets.GetById
{
    public class GetPetByIdUseCase
    {
        public ResponsePetJson Execute(int id) {
            return new ResponsePetJson
            {
                Id = id,
                Name = "pipoca",
                Type = Communication.Enums.PetType.Dog,
                Birthday = new DateTime(year:2021, month:01, day:01),
            };
                
        }
    }
}

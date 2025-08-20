using Petfolio.Communication.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Petfolio.Application.UseCases.Pets.GetAll
{
    public class GetAllPetsUseCase
    {
        public ResponseAllPetJson Execute() {
            return new ResponseAllPetJson {
               Pets = new List<ResponseShortPetJson> { 
                    new ResponseShortPetJson {

                        Id = 1,
                        Name = "Charlie",
                        Type = Communication.Enums.PetType.Dog,
                    } 
                                       
                }
            };
        }

    }
}

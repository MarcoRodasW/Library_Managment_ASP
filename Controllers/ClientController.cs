using AutoMapper;
using library_managment.Models.Dtos.Client;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace library_managment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientController : ControllerBase
    {
        private readonly IClientRepository _clientRepository;
        private readonly IMapper _mapper;

        public ClientController(IClientRepository clientRepository, IMapper mapper)
        {
            _clientRepository = clientRepository;
            _mapper = mapper;
        }
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult GetClients()
        {
            var clients = _clientRepository.GetAllClients();
            var clientsDto = new List<ListClientDto>();
            foreach (var client in clients)
            {
                clientsDto.Add(_mapper.Map<ListClientDto>(client));
            }
            return Ok(clientsDto);
        }

        [HttpGet("{id:int}", Name = "GetClient")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult GetClient(int id)
        {
            var client = _clientRepository.GetClientById(id);
            if (client == null)
            {
                return NotFound("El cliente no existe");
            }
            var clientDto = _mapper.Map<ListClientDto>(client);
            return Ok(clientDto);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public IActionResult CreateClient([FromBody] CreateClientDto createClientDto)
        {
            if (createClientDto == null)
            {
                return BadRequest(ModelState);
            }

            if (_clientRepository.ClientExists(createClientDto.Name))
            {
                ModelState.AddModelError("CustomError", $"El cliente {createClientDto.Name} ya se encuentra registrado");
                return StatusCode(400, ModelState);
            }

            var client = _mapper.Map<Client>(createClientDto);

            if (!_clientRepository.CreateClient(client))
            {
                ModelState.AddModelError("", $"Algo salió mal guardando el cliente {client.Name}");
                return StatusCode(500, ModelState);
            }

            return CreatedAtRoute("GetClient", new { id = client.Id }, client);
        }
    }
}

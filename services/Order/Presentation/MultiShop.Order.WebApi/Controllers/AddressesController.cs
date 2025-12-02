using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MultiShop.Order.Application.Features.CQRS.Commands.AddressCommands;
using MultiShop.Order.Application.Features.CQRS.Handlers.AddressHandlers;
using MultiShop.Order.Application.Features.CQRS.Queries.AddressQueries;
using System.Threading.Tasks;

namespace MultiShop.Order.WebApi.Controllers
{
   
    [Route("api/[controller]")]
    [ApiController]
    public class AddressesController : ControllerBase
    {

        private readonly GetAddressCommandHandler _getAddressCommandHandler;
        private readonly GetAddressByIdCommandHandler _getAddressByIdCommandHandler;
        private readonly CreateAddressCommandHandler _createAddressCommandHandler;
        private readonly UpdateAddressCommandHandler _updateAddressCommandHandler;
        private readonly RemoveAddressCommandHandler _removeAddressCommandHandler;

        public AddressesController(GetAddressCommandHandler getAddressCommandHandler, GetAddressByIdCommandHandler getAddressByIdCommandHandler = null, CreateAddressCommandHandler createAddressCommandHandler = null, UpdateAddressCommandHandler updateAddressCommandHandler = null, RemoveAddressCommandHandler removeAddressCommandHandler = null)
        {
            _getAddressCommandHandler = getAddressCommandHandler;
            _getAddressByIdCommandHandler = getAddressByIdCommandHandler;
            _createAddressCommandHandler = createAddressCommandHandler;
            _updateAddressCommandHandler = updateAddressCommandHandler;
            _removeAddressCommandHandler = removeAddressCommandHandler;
        }

        [HttpGet]
        public async Task<IActionResult> AddressList()
        {
            var result = await _getAddressCommandHandler.Handle();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderByIdAddressList(int id)
        {
            var result = await _getAddressByIdCommandHandler.Handle(new GetAddressByIdQuery(id));
            return Ok(result);

        }

        [HttpPost]
        public async Task<IActionResult> CreateAddress(CreateAddressCommand command)
        {
            await _createAddressCommandHandler.Handle(command);
            return Ok("Adres bilgisi başarıyla eklendi.");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateAddress(UpdateAddressCommand command)
        {
            await _updateAddressCommandHandler.Handle(command);
            return Ok("Adres bilgisi başarıyla güncellendi.");
        }

        [HttpDelete]

        public async Task<IActionResult> RemoveAddress(int id)
        {
           await _removeAddressCommandHandler.Handle(new RemoveAddressCommand(id));
            return Ok("Adres bilgisi başarıyla silindi.");


        }
    }
}

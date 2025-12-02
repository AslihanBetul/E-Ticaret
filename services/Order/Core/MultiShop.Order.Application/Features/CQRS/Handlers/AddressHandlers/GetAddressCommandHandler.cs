using MultiShop.Order.Application.Features.CQRS.Results.AddressResults;
using MultiShop.Order.Application.Interfaces;
using MultiShop.Order.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiShop.Order.Application.Features.CQRS.Handlers.AddressHandlers
{
    public class GetAddressCommandHandler
    {
        private readonly IRepository<Address> _repository;

        public GetAddressCommandHandler(IRepository<Address> repository)
        {
            _repository = repository;
        }

        public async Task<List<GetAddressQueryResult>> Handle()
        {
           var values = await _repository.GetAllAsync();
            return values.Select(address => new GetAddressQueryResult
            {
                AddressId = address.AddressId,
                UserId = address.UserId,
                District = address.District,
                City = address.City,
                Detail = address.Detail
            }).ToList();
        }
    }
}

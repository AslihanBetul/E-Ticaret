using MultiShop.Order.Application.Features.CQRS.Results.OrderDetailResults;
using MultiShop.Order.Application.Interfaces;
using MultiShop.Order.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiShop.Order.Application.Features.CQRS.Handlers.OrderDetailCommands
{
    public class GetOrderDetailCommandHandler
    {

        private readonly IRepository<OrderDetail> _repository;

        public GetOrderDetailCommandHandler(IRepository<OrderDetail> repository)
        {
            _repository = repository;
        }

        public async Task<List<GetOrderDetailByIdQueryResult>> Handle()
        {
            var orderDetails = await _repository.GetAllAsync();
            return  orderDetails.Select(od => new GetOrderDetailByIdQueryResult
            {
                OrderDetailId = od.OrderDetailId,
                ProductId = od.ProductId,
                ProductName = od.ProductName,
                ProductPrice = od.ProductPrice,
                ProductTotalPrice = od.ProductTotalPrice,
                OrderingId = od.OrderingId
            }).ToList();
            
        }


    }
}

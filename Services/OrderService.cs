using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using DTO_s;
using Entities;
using Microsoft.EntityFrameworkCore;
using Repositories;

namespace Services
{
    public class OrderService: IOrderService
    {
        IOrderRepository orderRepository;
        IMapper mapper;
        public OrderService(IOrderRepository orderRepository,IMapper mapper)
        {
            this.orderRepository = orderRepository;
            this.mapper = mapper;
        }
        public async Task<OrderDTOResponse> PostOrder(Order order)
        {
            var createdOrder = await orderRepository.PostOrder(order);
            return  mapper.Map<Order,OrderDTOResponse>(createdOrder);
        }
        public async Task<OrderDTOResponse> GetOrderById(int id)
        {
            var order = await orderRepository.GetOrderById(id);
            return mapper.Map<OrderDTOResponse>(order);
        }
    }
}

using AutoMapper;
using DTO_s;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly IMapper _mapper;

        public OrdersController(IOrderService orderService, IMapper mapper)
        {
            _orderService = orderService;
            _mapper = mapper;
        }

        // GET api/Orders/5
        [HttpGet("{id}")]
        public async Task<ActionResult<OrderDTOResponse>> GetOrderById(int id)
        {
            var order = await _orderService.GetOrderById(id);
            if (order == null)
                return NotFound();
            return Ok(order);
        }

        // POST api/Orders
        [HttpPost]
        public async Task<ActionResult<OrderDTOResponse>> Post([FromBody] OrderDTORequest request)
        {
            if (request.OrderItems == null || request.OrderItems.Count == 0)
                return BadRequest(new { message = "ההזמנה חייבת לכלול לפחות מוצר אחד." });

            if (request.OrderItems.Any(i => i.Quantity <= 0))
                return BadRequest(new { message = "הכמות של כל מוצר חייבת להיות גדולה מאפס." });

            var order = _mapper.Map<Order>(request);

            var created = await _orderService.PostOrder(order);
            if (created == null)
                return BadRequest(new { message = "אחד המוצרים בהזמנה לא קיים." });

            return CreatedAtAction(nameof(GetOrderById), new { id = created.Id }, created);
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MigraziiRabotaitePj.Data;

namespace MigraziiRabotaitePj.Controllers
{
    [ApiController]
    [Route("api/orders")]
    public class OrderController : ControllerBase
    {
        private readonly DataBase _db;

        public OrderController(DataBase db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var orders = await _db.Orders
                .Include(o => o.Items)
                .ToListAsync();

            return Ok(orders);
        }
    }
}

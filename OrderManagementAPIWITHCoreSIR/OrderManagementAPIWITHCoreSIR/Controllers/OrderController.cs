using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using OrderManagementAPIWITHCoreSIR.Ebtities;
using OrderManagementAPIWITHCoreSIR.Services;

namespace OrderManagementAPIWITHCoreSIR.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {

        private readonly IOrderService sr;
        public OrderController(IOrderService _sr)
        {
            sr= _sr;
        }
        [HttpGet]
        public async Task<IActionResult> Get()
        {
          var data= await sr.GetAll();
            return Ok(data);
        }
        [
            HttpGet("{id}")
            ]
        public async Task<IActionResult>GetById(int id)
        {
            var data = await sr.GetAllById(id);
            return Ok(data);
        }
        [HttpPost]
        public async Task<IActionResult> Create(OrderMaster om)
        {
            var create =await sr.CreateAsync(om);
            return CreatedAtAction(nameof(GetById),new {id=create.Id},create);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, OrderMaster om)
        {
            await sr.UpdateAsync(id, om);
            return Ok(om);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult>Delete(int id)
        {
            await sr.DeleteAsync(id);
            return Ok($"{id} is delete successfully");
        }
    }
}

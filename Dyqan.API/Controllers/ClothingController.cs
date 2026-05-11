using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace Dyqan.API.Controllers;

[ApiController]
[Route("[controller]")]
[EnableCors("AllowAll")]
public class ClothingController : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<Clothing>> GetAll()
    {
        return Ok(ClothingStore.GetAll());
    }

    [HttpGet("{id:int}")]
    public ActionResult<Clothing> GetById(int id)
    {
        var clothing = ClothingStore.GetById(id);
        if (clothing is null) return NotFound();
        return Ok(clothing);
    }

    [HttpPost]
    public ActionResult<Clothing> Create([FromBody] Clothing clothing)
    {
        var created = ClothingStore.Add(clothing);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, [FromBody] Clothing clothing)
    {
        if (!ClothingStore.Update(id, clothing)) return NotFound();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        if (!ClothingStore.Delete(id)) return NotFound();
        return NoContent();
    }
}

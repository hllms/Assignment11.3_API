using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Assignment11._3_API.Data;
using Assignment11._3_API.Models;

namespace Assignment11._3_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OutdoorGearsController : ControllerBase
    {
        private readonly OutdoorGearContext _context;

        public OutdoorGearsController(OutdoorGearContext context)
        {
            _context = context;
        }

        // GET: api/OutdoorGears
        [HttpGet]
        public async Task<ActionResult<IEnumerable<OutdoorGear>>> GetOutdoorGears()
        {
            return await _context.OutdoorGears.ToListAsync();
        }

        // GET: api/OutdoorGears/5
        [HttpGet("{id}")]
        public async Task<ActionResult<OutdoorGear>> GetOutdoorGear(Guid id)
        {
            var outdoorGear = await _context.OutdoorGears.FindAsync(id);

            if (outdoorGear == null)
            {
                return NotFound();
            }

            return outdoorGear;
        }

        // PUT: api/OutdoorGears/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutOutdoorGear(Guid id, OutdoorGear outdoorGear)
        {
            if (id != outdoorGear.Id)
            {
                return BadRequest();
            }

            _context.Entry(outdoorGear).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!OutdoorGearExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/OutdoorGears
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<OutdoorGear>> PostOutdoorGear(OutdoorGear outdoorGear)
        {
            _context.OutdoorGears.Add(outdoorGear);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetOutdoorGear", new { id = outdoorGear.Id }, outdoorGear);
        }

        // DELETE: api/OutdoorGears/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOutdoorGear(Guid id)
        {
            var outdoorGear = await _context.OutdoorGears.FindAsync(id);
            if (outdoorGear == null)
            {
                return NotFound();
            }

            _context.OutdoorGears.Remove(outdoorGear);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool OutdoorGearExists(Guid id)
        {
            return _context.OutdoorGears.Any(e => e.Id == id);
        }
    }
}

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using WebApplicationTest.Context;
using WebApplicationTest.Models;

namespace WebApplicationTest.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    
    public class VilleFranceController : ControllerBase
    {
        private readonly VilleContaxt _context;

        public VilleFranceController(VilleContaxt context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            List<VillesFranceFree> test = await _context.VillesFranceFrees.ToListAsync();
            return new JsonResult(test);
        }
    }
}

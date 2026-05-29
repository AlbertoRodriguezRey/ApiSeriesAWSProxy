using ApiSeriesAWSCRUD.Repositories;
using ApiSeriesAWSProxy.Models;
using Microsoft.AspNetCore.Mvc;

namespace ApiSeriesAWSProxy.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SeriesController : ControllerBase
    {
        private RepositorySeries repo;
        public SeriesController(RepositorySeries repo)
        {
            this.repo = repo;
        }

        [HttpGet]
        public async Task<ActionResult<List<Serie>>> GetSeriesAsync()
        {
            return await this.repo.GetSeriesAsync();
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Serie>> FindSerieAsync(int id)
        {
            return await this.repo.FindSerieAsync(id);
        }
        [HttpPost]
        public async Task<ActionResult<Serie>> CreateSerieAsync(Serie serie)
        {
            await this.repo.CreateSerieAsync(serie.Nombre, serie.Imagen, serie.Anyo);
            return Ok();
        }
        [HttpPut]
        public async Task<ActionResult<Serie>> UpdateSerieAsync(Serie serie)
        {
            await this.repo.UpdateSerieAsync(serie.IdSerie, serie.Nombre, serie.Imagen, serie.Anyo);
            return Ok();
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult<Serie>> DeleteSerieAsync(int id)
        {
            await this.repo.DeleteSerieAsync(id);
            return Ok();
        }
    }
}

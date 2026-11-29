using GiphyAPIService.Configurations;
using GiphyAPIService.GiphyAPI;
using GiphyAPIService.Logic;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace GiphyAPIService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GiphyController : ControllerBase
    {
        private readonly IGiphyHandler _giphyHandler;

        public GiphyController(IGiphyHandler giphyHandler)
        {
            _giphyHandler = giphyHandler;          
        }

        [Route("TrendingGifs")]
        [HttpGet]
        public async Task<IActionResult> GetTrendingGifs()
        {
            try
            {
                var result = await _giphyHandler.GetTrendingGifs();
                return Ok(result);
            }
            catch (Exception ex)
            {
                System.Console.WriteLine(ex); // log error
                throw;
            }
        }
        
        [Route("SearchAndFetch")]
        [HttpGet]
        public async Task<IActionResult> GetGiphies([FromQuery(Name = "term")] string term)
        {
            try
            {
                var result = await _giphyHandler.SearchGifs(term);
                return Ok(result);
            }
            catch (Exception ex)
            {
                System.Console.WriteLine(ex); // log error
                throw;
            }
        }
    }
}
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReaderController : ControllerBase
    {
        // Route 1: GET api/Reader
        [HttpGet]
        public IActionResult GetAllReaders()
        {
            return Ok("Here is the list of all readers.");
        }

        // Route 2: GET api/Reader/5
        [HttpGet("{id}")]
        public IActionResult GetReaderById(int id)
        {
            return Ok($"Here are the details for the reader with ID: {id}");
        }

        // Route 3: POST api/Reader
        [HttpPost]
        public IActionResult AddReader()
        {
            return Ok("A new reader has been successfully registered.");
        }

        // Route 4: PUT api/Reader/5
        [HttpPut("{id}")]
        public IActionResult UpdateReader(int id)
        {
            return Ok($"The reader with ID: {id} has been updated.");
        }

        // Route 5: DELETE api/Reader/5
        [HttpDelete("{id}")]
        public IActionResult DeleteReader(int id)
        {
            return Ok($"The reader with ID: {id} has been deleted.");
        }
    }
}

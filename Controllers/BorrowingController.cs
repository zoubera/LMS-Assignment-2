using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BorrowingController : ControllerBase
    {
        // Route 1: GET api/Borrowing
        [HttpGet]
        public IActionResult GetAllBorrowings()
        {
            return Ok("Here is the list of all borrowing records.");
        }

        // Route 2: GET api/Borrowing/5
        [HttpGet("{id}")]
        public IActionResult GetBorrowingById(int id)
        {
            return Ok($"Here are the details for the borrowing record with ID: {id}");
        }

        // Route 3: POST api/Borrowing
        [HttpPost]
        public IActionResult CreateBorrowing()
        {
            return Ok("A new borrowing record has been successfully created.");
        }

        // Route 4: PUT api/Borrowing/5
        [HttpPut("{id}")]
        public IActionResult UpdateBorrowing(int id)
        {
            return Ok($"The borrowing record with ID: {id} has been updated.");
        }

        // Route 5: DELETE api/Borrowing/5
        [HttpDelete("{id}")]
        public IActionResult CancelBorrowing(int id)
        {
            return Ok($"The borrowing record with ID: {id} has been cancelled/deleted.");
        }
    }
}
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementAPI.Controllers
{
    // This sets the base route for this controller to "api/Book"
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        // Route 1: GET api/Book (Get all books)
        [HttpGet]
        public IActionResult GetAllBooks()
        {
            // Returning simple information, no business logic
            return Ok("Here is the list of all books.");
        }

        // Route 2: GET api/Book/5 (Get a specific book by ID)
        [HttpGet("{id}")]
        public IActionResult GetBookById(int id)
        {
            return Ok($"Here are the details for the book with ID: {id}");
        }

        // Route 3: POST api/Book (Create a new book)
        [HttpPost]
        public IActionResult AddBook()
        {
            return Ok("A new book has been successfully added to the system.");
        }

        // Route 4: PUT api/Book/5 (Update an existing book)
        [HttpPut("{id}")]
        public IActionResult UpdateBook(int id)
        {
            return Ok($"The book with ID: {id} has been updated.");
        }

        // Route 5: DELETE api/Book/5 (Delete a book)
        [HttpDelete("{id}")]
        public IActionResult DeleteBook(int id)
        {
            return Ok($"The book with ID: {id} has been deleted.");
        }
    }
}
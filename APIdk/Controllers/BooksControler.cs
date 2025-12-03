using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using APIdk.Repositories;
using APIdk.Models;
using Microsoft.AspNetCore.Authorization;

namespace APIdk.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {

        private readonly IBookRepository _repository;
        public BooksController(IBookRepository bookRepository)
        {
            _repository = bookRepository;
        }

        [Authorize]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Book>>> GetAllBooks()
        {
            var books = await _repository.GetAllBooksAsync();
            return Ok(books);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Book>> GetBook(int id)
        {
            var book = await _repository.GetBookByIdAsync(id);

            if(book == null)
            {
                return NotFound();
            }

            return Ok(book);
        }

        [HttpPost]
        public async Task<ActionResult> CreateBook(Book book)
        {
            await _repository.CreateBookAsync(book);
            return CreatedAtAction(nameof(GetBook), new { id = book.ID }, book);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateBook(int id, Book book)
        {
            if (id != book.ID)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            await _repository.UpdateBookAsync(book);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteBook (int id)
        {
            var book = await _repository.GetBookByIdAsync(id);

            if (book == null)
            {
                return NotFound();
            }

            await _repository.DeleteBookAsync(id);
            return NoContent();
        }



        //[HttpGet]
        //public IActionResult GetAllBooks()
        //{
        //    return Ok(new string[] { "Book 1", "Book 2", "Book 3" });
        //}
    }
}

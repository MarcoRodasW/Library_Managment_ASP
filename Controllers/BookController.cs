using AutoMapper;
using library_managment.Models.Dtos.Book;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace library_managment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly IBookRepository _bookRepository;
        private readonly IMapper _mapper;

        public BookController(IBookRepository bookRepository, IMapper mapper)
        {
            _bookRepository = bookRepository;
            _mapper = mapper;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult GetBooks()
        {
            var books = _bookRepository.GetAllBooks();
            var booksDto = new List<ListBookDto>();
            foreach (var book in books)
            {
                booksDto.Add(_mapper.Map<ListBookDto>(book));
            }
            return Ok(booksDto);
        }

        [HttpGet("{id:int}", Name = "GetBook")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetBook(int id)
        {
            var book = _bookRepository.GetBookById(id);
            if (book == null)
            {
                return NotFound("El libro no existe");
            }
            var bookDto = _mapper.Map<ListBookDto>(book);
            return Ok(bookDto);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult CreateBook([FromBody] CreateBookDto createBookDto)
        {
            if (createBookDto == null)
            {
                return BadRequest(ModelState);
            }

            if (_bookRepository.BookExists(createBookDto.Title))
            {
                ModelState.AddModelError("CustomError", $"El libro {createBookDto.Title} ya se encuentra registrado");
                return StatusCode(400, ModelState);
            }
            var book = _mapper.Map<Book>(createBookDto);
            if (!_bookRepository.CreateBook(book))
            {
                ModelState.AddModelError("CustomError", $"Ocurrió un error al guardar el libro {createBookDto.Title}");
                return StatusCode(500, ModelState);
            }
            return CreatedAtRoute("GetBook", new { id = book.Id }, book);
        }

        [HttpDelete("{bookId:int}", Name = "DeleteBook")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult DeleteBook(int bookId)
        {
            if (!_bookRepository.BookExists(bookId))
            {
                return NotFound("El libro no existe");
            }
            if (!_bookRepository.DeleteBook(bookId))
            {
                ModelState.AddModelError("CustomError", $"Ocurrió un error al eliminar el libro con Id {bookId}");
                return StatusCode(500, ModelState);
            }
            return NoContent();
        }

    }
}

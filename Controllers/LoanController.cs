using AutoMapper;
using library_managment.Models.Dtos.Loan;
using Microsoft.AspNetCore.Mvc;

namespace library_managment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoanController : ControllerBase
    {
        private readonly ILoanRepository _loanRepository;
        private readonly IBookRepository _bookRepository;
        private readonly IClientRepository _clientRepository;
        private readonly IMapper _mapper;

        public LoanController(
            ILoanRepository loanRepository,
            IBookRepository bookRepository,
            IClientRepository clientRepository,
            IMapper mapper)
        {
            _loanRepository = loanRepository;
            _bookRepository = bookRepository;
            _clientRepository = clientRepository;
            _mapper = mapper;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult GetLoans()
        {
            var loans = _loanRepository.GetAllLoans();
            var loansDto = loans.Select(l => _mapper.Map<ListLoanDto>(l)).ToList();
            return Ok(loansDto);
        }

        [HttpGet("{loanId:int}", Name = "GetLoan")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetLoan(int loanId)
        {
            var loan = _loanRepository.GetLoanById(loanId);
            if (loan == null)
            {
                return NotFound("El préstamo no existe");
            }
            var loanDto = _mapper.Map<ListLoanDto>(loan);
            return Ok(loanDto);
        }

        [HttpGet("client/{clientId:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetLoansByClient(int clientId)
        {
            if (!_clientRepository.ClientExists(clientId))
            {
                return NotFound("El cliente no existe");
            }
            var loans = _loanRepository.GetLoansByClientId(clientId);
            var loansDto = loans.Select(l => _mapper.Map<ListLoanDto>(l)).ToList();
            return Ok(loansDto);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult CreateLoan([FromBody] CreateLoanDto createLoanDto)
        {
            if (createLoanDto == null)
            {
                return BadRequest(ModelState);
            }

            if (!_clientRepository.ClientExists(createLoanDto.ClientId))
            {
                return NotFound("El cliente no existe");
            }

            if (createLoanDto.BookIds == null || createLoanDto.BookIds.Count == 0)
            {
                ModelState.AddModelError("CustomError", "Debe seleccionar al menos un libro");
                return BadRequest(ModelState);
            }


            // Validate all books exist
            foreach (var bookId in createLoanDto.BookIds)
            {
                if (!_bookRepository.BookExists(bookId))
                {
                    ModelState.AddModelError("CustomError", $"El libro con Id {bookId} no existe");
                    return NotFound(ModelState);
                }
            }

            // Validate all books are available (not in an active loan)
            var unavailableBooks = _loanRepository.GetUnavailableBookIds(createLoanDto.BookIds);
            if (unavailableBooks.Count > 0)
            {
                var bookIds = string.Join(", ", unavailableBooks);
                ModelState.AddModelError("CustomError", $"Los siguientes libros no están disponibles: {bookIds}");
                return BadRequest(ModelState);
            }

            var loan = _mapper.Map<Loan>(createLoanDto);

            // Set loan date if provided, otherwise use current date
            if (createLoanDto.Loan_date.HasValue)
            {
                loan.Loan_date = createLoanDto.Loan_date.Value;
            }
            // Calculate due date as 5 days after loan date
            loan.Due_date = loan.Loan_date.AddDays(5);

            // Create loan details for each book
            foreach (var bookId in createLoanDto.BookIds)
            {
                loan.LoanDetails.Add(new LoanDetails
                {
                    BookId = bookId,
                    Book = _bookRepository.GetBookById(bookId)!,
                    Loan = loan
                });
            }

            if (!_loanRepository.CreateLoan(loan))
            {
                ModelState.AddModelError("CustomError", "Ocurrió un error al crear el préstamo");
                return StatusCode(500, ModelState);
            }

            return CreatedAtRoute("GetLoan", new { loanId = loan.Id }, _mapper.Map<ListLoanDto>(loan));
        }

        [HttpPatch("{loanId:int}/status")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult UpdateLoanStatus(int loanId, [FromBody] LoanStatus status)
        {
            var loan = _loanRepository.GetLoanById(loanId);
            if (loan == null)
            {
                return NotFound("El préstamo no existe");
            }

            loan.LoanStatus = status;
            if (!_loanRepository.UpdateLoan(loan))
            {
                ModelState.AddModelError("CustomError", "Ocurrió un error al actualizar el préstamo");
                return StatusCode(500, ModelState);
            }

            return Ok(_mapper.Map<ListLoanDto>(loan));
        }

        [HttpDelete("{loanId:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult DeleteLoan(int loanId)
        {
            if (!_loanRepository.LoanExists(loanId))
            {
                return NotFound("El préstamo no existe");
            }

            if (!_loanRepository.DeleteLoan(loanId))
            {
                ModelState.AddModelError("CustomError", $"Ocurrió un error al eliminar el préstamo con Id {loanId}");
                return StatusCode(500, ModelState);
            }

            return NoContent();
        }
    }
}

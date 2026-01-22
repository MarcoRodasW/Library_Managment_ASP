using AutoMapper;
using library_managment.Models.Dtos.Payment;
using Microsoft.AspNetCore.Mvc;

namespace library_managment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentRepository _paymentRepository;
        private readonly ILoanRepository _loanRepository;
        private readonly IMapper _mapper;

        public PaymentController(
            IPaymentRepository paymentRepository,
            ILoanRepository loanRepository,
            IMapper mapper)
        {
            _paymentRepository = paymentRepository;
            _loanRepository = loanRepository;
            _mapper = mapper;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult GetPayments()
        {
            var payments = _paymentRepository.GetAllPayments();
            var paymentsDto = payments.Select(p => _mapper.Map<ListPaymentDto>(p)).ToList();
            return Ok(paymentsDto);
        }

        [HttpGet("{paymentId:int}", Name = "GetPayment")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetPayment(int paymentId)
        {
            var payment = _paymentRepository.GetPaymentById(paymentId);
            if (payment == null)
            {
                return NotFound("El pago no existe");
            }
            return Ok(_mapper.Map<ListPaymentDto>(payment));
        }

        [HttpGet("loan/{loanId:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetPaymentByLoan(int loanId)
        {
            if (!_loanRepository.LoanExists(loanId))
            {
                return NotFound("El préstamo no existe");
            }

            var payment = _paymentRepository.GetPaymentByLoanId(loanId);
            if (payment == null)
            {
                return NotFound("No existe pago para este préstamo");
            }
            return Ok(_mapper.Map<ListPaymentDto>(payment));
        }

        [HttpGet("calculate/{loanId:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult CalculatePayment(int loanId)
        {
            var loan = _loanRepository.GetLoanById(loanId);
            if (loan == null)
            {
                return NotFound("El préstamo no existe");
            }

            if (loan.LoanStatus == LoanStatus.Completed)
            {
                ModelState.AddModelError("CustomError", "Este préstamo ya fue pagado");
                return BadRequest(ModelState);
            }

            var daysLate = _paymentRepository.CalculateDaysLate(loan);
            var totalAmount = _paymentRepository.CalculatePaymentAmount(loan);

            var calculation = new PaymentCalculationDto
            {
                LoanId = loanId,
                BaseCost = 20m,
                DaysLate = daysLate,
                LateFee = daysLate * 2m,
                TotalAmount = totalAmount
            };

            return Ok(calculation);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult CreatePayment([FromBody] CreatePaymentDto createPaymentDto)
        {
            if (createPaymentDto == null)
            {
                return BadRequest(ModelState);
            }

            var loan = _loanRepository.GetLoanById(createPaymentDto.LoanId);
            if (loan == null)
            {
                return NotFound("El préstamo no existe");
            }

            if (loan.LoanStatus == LoanStatus.Completed)
            {
                ModelState.AddModelError("CustomError", "Este préstamo ya fue pagado");
                return BadRequest(ModelState);
            }

            if (_paymentRepository.PaymentExistsForLoan(createPaymentDto.LoanId))
            {
                ModelState.AddModelError("CustomError", "Ya existe un pago para este préstamo");
                return BadRequest(ModelState);
            }

            var daysLate = _paymentRepository.CalculateDaysLate(loan);
            if (daysLate > 0 && loan.LoanStatus == LoanStatus.Pending)
            {
                loan.LoanStatus = LoanStatus.Late;
            }

            var amount = _paymentRepository.CalculatePaymentAmount(loan);

            var payment = new Payment
            {
                LoanId = loan.Id,
                Loan = loan,
                Amount = amount,
                PaymentDate = DateTime.UtcNow
            };

            if (!_paymentRepository.CreatePayment(payment))
            {
                ModelState.AddModelError("CustomError", "Ocurrió un error al crear el pago");
                return StatusCode(500, ModelState);
            }

            loan.LoanStatus = LoanStatus.Completed;
            if (!_loanRepository.UpdateLoan(loan))
            {
                ModelState.AddModelError("CustomError", "Ocurrió un error al actualizar el préstamo");
                return StatusCode(500, ModelState);
            }

            return CreatedAtRoute("GetPayment", new { paymentId = payment.Id }, _mapper.Map<ListPaymentDto>(payment));
        }
    }
}

using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CompanyAPI.Controllers
{
    [ApiController]
    [Route("api")]
    public class CompanyController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;
        private readonly ICustomerService _customerService;
        private readonly IOrderService _orderService;
        private readonly ISalaryService _salaryService;

        public CompanyController(
            IEmployeeService employeeService,
            ICustomerService customerService,
            IOrderService orderService,
            ISalaryService salaryService)
        {
            _employeeService = employeeService;
            _customerService = customerService;
            _orderService = orderService;
            _salaryService = salaryService;
        }

        // ===== GET =====

        [HttpGet("employees")]
        public IActionResult GetEmployees()
            => Ok(_employeeService.GetAllEmployees());

        [HttpGet("customers")]
        public IActionResult GetCustomers()
            => Ok(_customerService.GetAllCustomersWithOrders());

        [HttpGet("orders")]
        public IActionResult GetOrders()
            => Ok(_orderService.GetAllOrdersWithProducts());

        [HttpGet("salary-sum")]
        public IActionResult GetSalarySum()
            => Ok(_salaryService.GetSalarySumByDepartment());

        // ===== POST =====

        [HttpPost("employees")]
        public IActionResult CreateEmployee([FromBody] CreateEmployeeDto dto)
        {
            _employeeService.CreateEmployee(dto);
            return Created("", "Employee created successfully");
        }

        [HttpPost("customers")]
        public IActionResult CreateCustomer([FromBody] CreateCustomerDto dto)
        {
            _customerService.CreateCustomer(dto);
            return Created("", "Customer created successfully");
        }

        [HttpPost("orders")]
        public IActionResult CreateOrder([FromBody] CreateOrderDto dto)
        {
            _orderService.CreateOrder(dto);
            return Created("", "Order created successfully");
        }
    }


}

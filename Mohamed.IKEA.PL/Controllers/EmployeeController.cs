using AspNetCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using Mohamed.IKEA.BLL.Models.Departments;
using Mohamed.IKEA.BLL.Services.Departments;
using Mohamed.IKEA.BLL.Services.Employees;
using Mohamed.IKEA.DAL.Common.Enums;
using Mohamed.IKEA.DAL.Entities.Employees;
using System;

namespace Mohamed.IKEA.PL.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeService employeeService;
        private readonly ILogger<EmployeeController> logger;
        private readonly IHostEnvironment hostEnvironment;

        public EmployeeController(IEmployeeService employeeService,
            ILogger<EmployeeController> logger,
            IHostEnvironment hostEnvironment)
        {
            this.employeeService = employeeService;
            this.logger = logger;
            this.hostEnvironment = hostEnvironment;
        }
        [HttpGet]
        public IActionResult Index()
        {
            var employees = employeeService.GetAllEmployee();
            return View(employees);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        //[HttpPost]
        //public IActionResult Create(CreateEmployeeDto employeeDto)
        //{
        //    var errMsg = string.Empty;
        //    if (!ModelState.IsValid)
        //        return View(employeeDto);
        //    try
        //    {
        //        var res = employeeService.CreateEmployee(employeeDto);
        //        if (res > 0)
        //        {
        //            return RedirectToAction("Index");
        //        }
        //        else
        //        {
        //            ModelState.AddModelError("", errMsg);
        //            return View(employeeDto);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        //log exception
        //        logger.LogError(ex, ex.Message);
        //        // set message to show in the view
        //        if (hostEnvironment.IsDevelopment())
        //        {
        //            errMsg = ex.Message;
        //            return View(employeeDto);
        //        }
        //        else
        //            errMsg = "An error occurred while creating the department.";
        //        return View("Error", errMsg);
        //    }
        //}

        //[HttpGet]
        //public IActionResult Details(int? id)
        //{
        //    if (id is null)
        //        return BadRequest();
        //    var employee = employeeService.GetEmployeeById(id.Value);
        //    if (employee is null)
        //        return NotFound();
        //    return View(employee);
        //}
        //[HttpGet]
        //public IActionResult Delete(int? id)
        //{
        //    if (id is null) return BadRequest();//400
        //    try
        //    {
        //        var isDeleted = employeeService.DeleteEmployee(id.Value);
        //        if (isDeleted)
        //        {
        //            return RedirectToAction("Index");
        //        }
        //        else
        //        {
        //            return View("Error", "An error occurred while deleting the department.");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        //log exception
        //        logger.LogError(ex, ex.Message);
        //        // set message to show in the view
        //        var errMsg = string.Empty;
        //        if (hostEnvironment.IsDevelopment())
        //        {
        //            errMsg = ex.Message;
        //            return View("Error", errMsg);
        //        }
        //        else
        //            errMsg = "An error occurred while deleting the department.";
        //        return View("Error", errMsg);
        //    }
        //}




        //[HttpGet]
        //public IActionResult Edit(int? id)
        //{
        //    if (id is null)
        //        return BadRequest();
        //    var employee = employeeService.GetEmployeeById(id.Value);
        //    if (employee is null)
        //        return NotFound();
        //    var employeeDto = new UpdateEmployeeDto()
        //    {
        //        Id = employee.Id,
        //        Name = employee.Name,
        //        Email = employee.Email,
        //        Address = employee.Address,
        //        Age = employee.Age,
        //        PhoneNumber = employee.PhoneNumber,
        //        Salary = employee.Salary,
        //        IsActive = employee.IsActive,
        //        HiringDate = employee.HiringDate

        //    };
        //    return View(employee);

        //}
    }
}

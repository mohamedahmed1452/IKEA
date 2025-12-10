using Microsoft.AspNetCore.Mvc;
using Mohamed.IKEA.BLL.Models.Departments;
using Mohamed.IKEA.BLL.Services.Departments;

namespace Mohamed.IKEA.PL.Controllers
{
    //departmentController is a Controller => Inheritance
    //DepartmentController has a DepartmentService => Association Composition
    public class DepartmentController : Controller
    {
        private readonly IDepartmentService departmentService;
        private readonly ILogger<DepartmentController> logger;
        private readonly IWebHostEnvironment environment;

        public DepartmentController(IDepartmentService departmentService,
            ILogger<DepartmentController> logger,
            IWebHostEnvironment environment)
        {
            this.departmentService = departmentService;
            this.logger = logger;
            this.environment = environment;
        }
        [HttpGet] //Get:baseUrl/Department/index
        public IActionResult Index()
        {
            var department = departmentService.GetAllDepartment();
            return View(department);
        }
        [HttpGet]
        public IActionResult Create()
        {

            return View();
        }
        [HttpPost]
        public IActionResult Create(CreateDepartmentDto departmentDto)
        {
            var errMsg = string.Empty;
            if (!ModelState.IsValid)
                return View(departmentDto);
            try
            {
                var res = departmentService.CreateDepartment(departmentDto);
                if (res > 0)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    ModelState.AddModelError("", errMsg);
                    return View(departmentDto);
                }
            }
            catch (Exception ex)
            {
                //log exception
                logger.LogError(ex, ex.Message);
                // set message to show in the view
                if (environment.IsDevelopment())
                {
                    errMsg = ex.Message;
                    return View(departmentDto);
                }
                else
                    errMsg = "An error occurred while creating the department.";
                return View("Error", errMsg);
            }

        }

        [HttpGet]
        public IActionResult Details(int? id)
        {
            if (id is null)
                return BadRequest();
            var departments = departmentService.GetDepartmentById(id.Value);
            if (departments is null) return NotFound();
            return View(departments);
        }

        [HttpGet]
        public IActionResult Edit(int? id)
        {
            if (id is null) return BadRequest();//400
            var department = departmentService.GetDepartmentById(id.Value);
            if (department is null) return NotFound();//404
            var updateDepartmentDto = new UpdateDepartmentDto()
            {
                Id = department.Id,
                Name = department.Name,
                Code = department.Code,
                Description = department.Description,
                CreationData = department.CreationData
            };
            return View(updateDepartmentDto);

        }
        [HttpPost]
        public IActionResult Edit(UpdateDepartmentDto departmentDto)
        {
            var errMsg = string.Empty;
            if (!ModelState.IsValid)
                return View(departmentDto);
            try
            {
                var res = departmentService.UpdateDepartment(departmentDto);
                if (res > 0)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    ModelState.AddModelError("", errMsg);
                    return View(departmentDto);
                }
            }
            catch (Exception ex)
            {
                //log exception
                logger.LogError(ex, ex.Message);
                // set message to show in the view
                if (environment.IsDevelopment())
                {
                    errMsg = ex.Message;
                    return View(departmentDto);
                }
                else
                    errMsg = "An error occurred while updating the department.";
                return View("Error", errMsg);
            }
        }

        [HttpGet]
        public IActionResult Delete(int? id)
        {
            if (id is null) return BadRequest();//400
            try
            {
                var isDeleted = departmentService.DeleteDepartment(id.Value);
                if (isDeleted)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    return View("Error", "An error occurred while deleting the department.");
                }
            }
            catch (Exception ex)
            {
                //log exception
                logger.LogError(ex, ex.Message);
                // set message to show in the view
                var errMsg = string.Empty;
                if (environment.IsDevelopment())
                {
                    errMsg = ex.Message;
                    return View("Error", errMsg);
                }
                else
                    errMsg = "An error occurred while deleting the department.";
                return View("Error", errMsg);
            }

        }
    }
}

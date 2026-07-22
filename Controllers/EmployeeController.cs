using EmployeeSkillsManagement.Data;
using EmployeeSkillsManagement.Models;
using EmployeeSkillsManagement.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EmployeeSkillsManagement.Controllers;

public class EmployeeController : Controller
{
    private readonly ApplicationDbContext _context;

    public EmployeeController(ApplicationDbContext context)
    {
        _context = context;
    }


    public async Task<IActionResult> Index()
    {
        var employees = await _context.Employees
            .Include(x => x.EmployeeSkills)
            .ThenInclude(x => x.Skill)
            .ToListAsync();

        return View(employees);
    }


    public IActionResult Create()
    {
        var model = new EmployeeViewModel
        {
            Skills = _context.Skills
            .Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.Name
            }).ToList()
        };

        return View(model);
    }


    [HttpPost]
    public async Task<IActionResult> Create(EmployeeViewModel model)
    {
        if(ModelState.IsValid)
        {
            var employee = new Employee
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                DateOfBirth = model.DateOfBirth,
                Phone = model.Phone
            };

            foreach(var skillId in model.SelectedSkillIds)
            {
                employee.EmployeeSkills.Add(new EmployeeSkill
                {
                    SkillId = skillId
                });
            }


            _context.Employees.Add(employee);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }


        model.Skills = _context.Skills
        .Select(x => new SelectListItem
        {
            Value=x.Id.ToString(),
            Text=x.Name
        }).ToList();


        return View(model);
    }

public async Task<IActionResult> Edit(int id)
{
    var employee = await _context.Employees
        .Include(x => x.EmployeeSkills)
        .FirstOrDefaultAsync(x => x.Id == id);

    if (employee == null)
        return NotFound();


    var model = new EmployeeViewModel
    {
        Id = employee.Id,
        FirstName = employee.FirstName,
        LastName = employee.LastName,
        DateOfBirth = employee.DateOfBirth,
        Phone = employee.Phone,

        SelectedSkillIds = employee.EmployeeSkills
            .Select(x => x.SkillId)
            .ToList(),

        Skills = _context.Skills.Select(x => new SelectListItem
        {
            Value = x.Id.ToString(),
            Text = x.Name
        }).ToList()
    };


    return View(model);
}



[HttpPost]
public async Task<IActionResult> Edit(EmployeeViewModel model)
{
    if(ModelState.IsValid)
    {
        var employee = await _context.Employees
            .Include(x => x.EmployeeSkills)
            .FirstOrDefaultAsync(x => x.Id == model.Id);


        employee.FirstName = model.FirstName;
        employee.LastName = model.LastName;
        employee.DateOfBirth = model.DateOfBirth;
        employee.Phone = model.Phone;


        employee.EmployeeSkills.Clear();


        foreach(var skillId in model.SelectedSkillIds)
        {
            employee.EmployeeSkills.Add(new EmployeeSkill
            {
                EmployeeId = employee.Id,
                SkillId = skillId
            });
        }


        await _context.SaveChangesAsync();


        return RedirectToAction(nameof(Index));
    }


    model.Skills = _context.Skills.Select(x => new SelectListItem
    {
        Value = x.Id.ToString(),
        Text = x.Name
    }).ToList();


    return View(model);
}

   public async Task<IActionResult> Delete(int? id)
{
    var employee = await _context.Employees
        .FirstOrDefaultAsync(x => x.Id == id);

    return View(employee);
}


[HttpPost]
public async Task<IActionResult> DeleteConfirmed(int id)
{
    var employee = await _context.Employees.FindAsync(id);

    if(employee != null)
    {
        _context.Employees.Remove(employee);
        await _context.SaveChangesAsync();
    }

    return RedirectToAction(nameof(Index));
}
}
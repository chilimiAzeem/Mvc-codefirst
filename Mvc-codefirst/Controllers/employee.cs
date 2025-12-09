using Microsoft.AspNetCore.Mvc;
using Mvc_codefirst.data;
using Mvc_codefirst.Models;
using System.Collections.Generic;

namespace Mvc_codefirst.Controllers
{
    public class EmployeeController : Controller
    {
        public readonly employeecontext _context;
        public EmployeeController(employeecontext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {

            var employees = _context.Employees.ToList(); // Fetch all records
            return View(employees);


        }

        [HttpGet]
        public IActionResult create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Employee employee)
        {
            if (ModelState.IsValid)
            {
                _context.Employees.Add(employee);  // Add data to DbSet
                _context.SaveChanges();            // Save to database
                return RedirectToAction("Index");  // After saving go to list page
            }
            return View(employee); // If validation fails same page will load
        }



   
        // GET
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var emp = _context.Employees.Find(id);
            if (emp == null) return NotFound();
            return View(emp);
        }

        // POST
        [HttpPost]
        public IActionResult Edit(Employee employee)
        {
            if (ModelState.IsValid)
            {
                _context.Employees.Update(employee);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(employee);
        }
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var emp = _context.Employees.Find(id);
            if (emp == null) return NotFound();

            return View(emp);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var emp = _context.Employees.Find(id);
            if (emp == null) return NotFound();

            _context.Employees.Remove(emp);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

    }
}
using B08C05_w01.Data;
using B08C05_w01.Models;
using Microsoft.AspNetCore.Mvc;

namespace B08C05_w01.Controllers
{
    public class StudentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public StudentsController(ApplicationDbContext db)
        {
            _context = db;
            
        }
        public IActionResult Index()
        {
            var model = _context.Students.OrderBy(o => o.Name);
            return View(model);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Student student)
        {
            _context.Students.Add(student);
          if(  _context.SaveChanges()>0)
            {
                return RedirectToAction("Index");
            }
            ModelState.AddModelError("", "Save failed");
            return View(student);
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var model = _context.Students.Where(i => i.ID.Equals(id)).FirstOrDefault();
            return View(model);
        }
        [HttpPost]
        public IActionResult Edit(Student student)
        {
            var model = _context.Students.Find(student.StdID);
            var model1 = _context.Students.Where(i => i.ID.Equals(student.ID)).FirstOrDefault();
            //_context.Update(student);
            model.Email = student.Email;
            model.Address = student.Address;
            model.Contact = student.Contact;
            model.StdID = student.StdID;
            
          //  _context.Entry(model).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
   // _context.Update(student);
            if (_context.SaveChanges() > 0)
            {
                return RedirectToAction("Index");
            }
            ModelState.AddModelError("", "Update failed");

            return View();
        }
        public IActionResult Delete(int id)
        {
            var model = _context.Students.Where(i => i.ID.Equals(id)).FirstOrDefault();
            _context.Students.Remove(model);
            if (_context.SaveChanges()== 0)
            {
                ModelState.AddModelError("", "Save failed");
            }
            
            return RedirectToAction("Index");
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class PersonasController : Controller
    {
        Persona db = new Persona();
        //private static List<Persona> personas = new List<Persona>();

        // GET: Personas
        public ActionResult Index()
        {
            return View(db.Personas.ToList());  //personas
        }

        public ActionResult AddPerson()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Crear(Persona persona)
        {
            if (ModelState.IsValid)
            {
                //persona.Id = personas.Count > 0 ? personas.Max(p => p.Id) + 1 : 1;
                //personas.Add(persona);
                db.Personas.Add(persona);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(persona);
        }

        // GET: Personas/Editar/5
        public ActionResult Editar(int id)
        {
            var persona = db.Personas.Find(id); //personas.FirstOrDefault(p => p.Id == id);
            if (persona == null) return HttpNotFound();
            return View(persona);
        }

        // POST: Personas/Editar/5
        [HttpPost]
        public ActionResult Editar(Persona persona)
        {
            if (ModelState.IsValid)
            {
                //var original = personas.FirstOrDefault(p => p.Id == persona.Id);
                //if (original != null)
                //{
                //    original.Nombre = persona.Nombre;
                //    original.Edad = persona.Edad;
                //    original.Sexo = persona.Sexo;
                //    original.CURP = persona.CURP;
                //}
                db.Entry(persona).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(persona);
        }

        // GET: Personas/Eliminar/5
        public ActionResult Eliminar(int id)
        {
            var persona = db.Personas.Find(id); //personas.FirstOrDefault(p => p.Id == id);
            if (persona == null) return HttpNotFound();
            return View(persona);
        }

        // POST: Personas/Eliminar/5
        [HttpPost, ActionName("Eliminar")]
        public ActionResult ConfirmarEliminar(int id)
        {
            var persona = db.Personas.Find(id); //personas.FirstOrDefault(p => p.Id == id);
            if (persona != null)
            {
                //personas.Remove(persona);
                db.Personas.Remove(persona);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}
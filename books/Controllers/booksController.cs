using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using books.Models;
using System.Security.Cryptography.X509Certificates;
namespace books.Controllers
{
    public class booksController : Controller
    {
        Book myBook = new Book("El general y su laberinto", "Gabriel Garcia Marquez", 1995);
        private List<Book> booksList = new List<Book>();

        // GET: booksController
        public ActionResult Index()
        {
            booksList.Add(myBook);
            booksList.Add(new Book("Tebas Las cien puertas", "Desconocido", 2000));
            booksList.Add(new Book("Nunca Pares", "Phil Knight", 2010));
            return View(booksList);
        }

        public ActionResult Detalle()
        {
           
            return View();
        }

        // GET: booksController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: booksController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: booksController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: booksController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: booksController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: booksController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: booksController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}

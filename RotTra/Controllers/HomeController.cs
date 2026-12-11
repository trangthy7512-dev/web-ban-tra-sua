using System.Linq;
using System.Web.Mvc;
using RotTra.Models;

namespace RotTra.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            using (var store = new Store())
                return View(store.Drinks.AsNoTracking().OrderBy(d => d.Id).Take(3).ToList());
        }

        public ActionResult Menu(string q, string group)
        {
            q = (q ?? "").Trim();
            using (var store = new Store())
            {
                IQueryable<Drink> drinks = store.Drinks.AsNoTracking();
                if (q.Length > 0) drinks = drinks.Where(d => d.Name.Contains(q));
                if (group == "milk" || group == "matcha" || group == "fruit")
                    drinks = drinks.Where(d => d.Group == group);

                ViewBag.Search = q;
                ViewBag.Group = group;
                return View(drinks.OrderBy(d => d.Id).ToList());
            }
        }

        public ActionResult Detail(int id)
        {
            using (var store = new Store())
            {
                var drink = store.Drinks.AsNoTracking().SingleOrDefault(d => d.Id == id);
                if (drink == null) return HttpNotFound();
                return View(new Storefront {
                    Drinks = new System.Collections.Generic.List<Drink> { drink },
                    Toppings = store.Toppings.AsNoTracking().OrderBy(t => t.Id).ToList()
                });
            }
        }

        public ActionResult About() => View();
    }
}

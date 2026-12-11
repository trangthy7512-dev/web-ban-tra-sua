using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using RotTra.Models;

namespace RotTra.Controllers
{
    public sealed class CartItem
    {
        public int id { get; set; }
        public int quantity { get; set; }
        public string[] toppings { get; set; }
    }

    public sealed class InvoiceTopping
    {
        public string name { get; set; }
        public int price { get; set; }
    }

    public class OrdersController : Controller
    {
        private int? CustomerId(Store store) => User.Identity.IsAuthenticated
            ? store.Customers.Where(c => c.Email == User.Identity.Name).Select(c => (int?)c.Id).SingleOrDefault()
            : null;

        private ActionResult LoginRequired()
        {
            Response.SuppressFormsAuthenticationRedirect = true;
            return new HttpStatusCodeResult(401);
        }

        [Authorize, HttpGet]
        public ActionResult Confirm() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Checkout(string requestKey, string items)
        {
            using (var store = new Store())
            {
                var customer = CustomerId(store);
                if (!customer.HasValue) return LoginRequired();
                if (!Guid.TryParse(requestKey, out var key) || key == Guid.Empty || items == null || items.Length > 12000)
                    return new HttpStatusCodeResult(400);

                var previous = store.Orders.SingleOrDefault(o => o.CustomerId == customer.Value && o.RequestKey == key);
                if (previous != null) return Json(new { id = previous.Id });

                var json = new JavaScriptSerializer();
                CartItem[] cart;
                try { cart = json.Deserialize<CartItem[]>(items); }
                catch (ArgumentException) { return new HttpStatusCodeResult(400); }
                catch (InvalidOperationException) { return new HttpStatusCodeResult(400); }
                if (cart == null || cart.Length == 0 || cart.Length > 50 ||
                    cart.Any(i => i == null || i.quantity < 1 || i.quantity > 20 || (i.toppings != null && i.toppings.Length > 6)))
                    return new HttpStatusCodeResult(400);

                var ids = cart.Select(i => i.id).Distinct().ToArray();
                var drinks = store.Drinks.AsNoTracking().Where(d => ids.Contains(d.Id)).ToDictionary(d => d.Id);
                var toppings = store.Toppings.AsNoTracking().ToDictionary(t => t.Code, StringComparer.Ordinal);
                var order = new Order { CustomerId = customer.Value, RequestKey = key, CreatedUtc = DateTime.UtcNow };

                foreach (var item in cart)
                {
                    var codes = (item.toppings ?? new string[0]).Distinct().ToArray();
                    if (!drinks.TryGetValue(item.id, out var drink) || codes.Any(code => code == null || !toppings.ContainsKey(code)))
                        return new HttpStatusCodeResult(400);
                    var extras = codes.Select(code => new InvoiceTopping { name = toppings[code].Name, price = toppings[code].Price }).ToArray();
                    order.Lines.Add(new OrderLine
                    {
                        DrinkId = drink.Id, Name = drink.Name, Quantity = item.quantity,
                        UnitPrice = drink.Price + extras.Sum(t => t.price),
                        ToppingsJson = json.Serialize(extras)
                    });
                }
                order.Total = order.Lines.Sum(line => line.UnitPrice * line.Quantity);
                store.Orders.Add(order);
                try { store.SaveChanges(); }
                catch (DbUpdateException ex) when (ex.GetBaseException() is SqlException sql && (sql.Number == 2601 || sql.Number == 2627))
                {
                    var invoice = store.Orders.AsNoTracking().Single(o => o.CustomerId == customer.Value && o.RequestKey == key);
                    return Json(new { id = invoice.Id });
                }
                return Json(new { id = order.Id });
            }
        }

        [HttpGet]
        public ActionResult Invoice(int id)
        {
            Response.Cache.SetNoStore();
            using (var store = new Store())
            {
                var customer = CustomerId(store);
                if (!customer.HasValue) return RedirectToAction("Login", "Account", new { returnUrl = Request.RawUrl });
                var order = store.Orders.AsNoTracking().Include(o => o.Lines)
                    .SingleOrDefault(o => o.Id == id && o.CustomerId == customer.Value);
                if (order == null) return HttpNotFound();
                return View(order);
            }
        }

        [Authorize, HttpGet]
        public ActionResult History()
        {
            using (var store = new Store())
            {
                var customer = CustomerId(store);
                if (!customer.HasValue) return RedirectToAction("Login", "Account", new { returnUrl = Request.RawUrl });
                var orders = store.Orders.AsNoTracking().Where(o => o.CustomerId == customer.Value)
                    .OrderByDescending(o => o.Id).ToList();
                using (var connection = new SqlConnection(store.Database.Connection.ConnectionString))
                using (var command = new SqlCommand("SELECT COALESCE(SUM(CONVERT(bigint, Total)), 0) FROM dbo.Orders WHERE CustomerId=@customer", connection))
                {
                    command.Parameters.Add("@customer", SqlDbType.Int).Value = customer.Value;
                    connection.Open();
                    ViewBag.Total = (long)command.ExecuteScalar();
                }
                return View(orders);
            }
        }
    }
}
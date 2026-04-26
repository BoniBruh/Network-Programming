using System.Linq;
using System.Text;
using MiniHTTP.App.Models;
using MiniHTTP.HTTP.Enums;
using MiniHTTP.HTTP.Requests;
using MiniHTTP.HTTP.Responses;
using MiniHTTP.WebServer.Results;

namespace MiniHTTP.App.Controllers
{
    public class HomeController : BaseController
    {

        public IHttpResponse Index(IHttpRequest request)
        {
            using var db = new DatabaseContext();
            db.Database.EnsureCreated(); 

            var students = db.Students.OrderBy(s => s.Id).ToList();

            var rows = new StringBuilder();

            foreach (var s in students)
            {
                rows.AppendLine($@"
<tr>
    <td>{s.Id}</td>
    <td>{s.FacultyNumber}</td>
    <td>{s.FirstName}</td>
    <td>{s.LastName}</td>
    <td>{s.Age}</td>
    <td>
        <a href=""/home/update?id={s.Id}"">Edit</a> |
        <a href=""/home/delete?id={s.Id}"">Delete</a>
    </td>
</tr>");
            }

            return View("Home/Index.html", "<!--ROWS-->", rows.ToString());
        }


        public IHttpResponse Create(IHttpRequest request)
        {
            if (request.RequestMethod != HttpRequestMethod.Post)
            {

                return new RedirectResult("/");
            }

            var form = request.FormData;

            var student = new Student
            {
                FacultyNumber = form["FacultyNumber"],
                FirstName = form["FirstName"],
                LastName = form["LastName"],
                Age = int.Parse(form["Age"])
            };

            using (var db = new DatabaseContext())
            {
                db.Students.Add(student);
                db.SaveChanges();
            }

            return new RedirectResult("/");
        }


        public IHttpResponse Update(IHttpRequest request)
        {
            using var db = new DatabaseContext();

            if (request.RequestMethod == HttpRequestMethod.Get)
            {
                if (!request.QueryData.ContainsKey("id"))
                {
                    return new RedirectResult("/");
                }

                var id = int.Parse(request.QueryData["id"]);
                var student = db.Students.FirstOrDefault(s => s.Id == id);

                if (student == null)
                {
                    return new RedirectResult("/");
                }

                var html = System.IO.File.ReadAllText("Views/Home/Update.html");
                html = html.Replace("{{Id}}", student.Id.ToString())
                           .Replace("{{FacultyNumber}}", student.FacultyNumber)
                           .Replace("{{FirstName}}", student.FirstName)
                           .Replace("{{LastName}}", student.LastName)
                           .Replace("{{Age}}", student.Age.ToString());

                return new HtmlResult(html);
            }
            else if (request.RequestMethod == HttpRequestMethod.Post)
            {
                var form = request.FormData;
                var id = int.Parse(form["Id"]);

                var student = db.Students.FirstOrDefault(s => s.Id == id);
                if (student != null)
                {
                    student.FacultyNumber = form["FacultyNumber"];
                    student.FirstName = form["FirstName"];
                    student.LastName = form["LastName"];
                    student.Age = int.Parse(form["Age"]);

                    db.SaveChanges();
                }

                return new RedirectResult("/");
            }

            return new RedirectResult("/");
        }


        public IHttpResponse Delete(IHttpRequest request)
        {
            if (!request.QueryData.ContainsKey("id"))
                return new RedirectResult("/");

            var id = int.Parse(request.QueryData["id"]);

            using (var db = new DatabaseContext())
            {
                var student = db.Students.FirstOrDefault(s => s.Id == id);
                if (student != null)
                {
                    db.Students.Remove(student);
                    db.SaveChanges();
                }
            }

            return new RedirectResult("/");
        }
    }
}

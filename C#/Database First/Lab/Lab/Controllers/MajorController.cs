using Microsoft.AspNetCore.Mvc;
using Lab.Data.Entities;
using Lab.Data;
using Microsoft.EntityFrameworkCore;
using AspNetCoreGeneratedDocument;

namespace Lab.Controllers
{
    public class MajorController(Fall2627DbContext _context) : Controller
    {
        public IActionResult Index()
        {
            //var majors = _context.Majors.ToList(); // shb data anar jonno
            // var majors = _context.Majors.Where(e => e.TotalTuitionFee/e.TotalCredit > 5500 && e.TotalCredit > 125).ToList(); // data filter kore hoyeche, "Where" diye. eta database e jei where use kori oitar motoi.
            // e holo shb gulo column k represent kore tai e diye shb column access kora jay.


            // percredit fee create er por
            //var majors = _context.Majors.Where(e => e.PerCreditFee > 5500).ToList(); //Error:  PerCreditFee database e nei, so tolist sheshe call korle query teo PerCreditFee diyei khujbe. 
           // var majors = _context.Majors.ToList().Where(e => e.PerCreditFee > 5500).ToList(); //where er agei tolist call kore shb data fetch kora holo. thn second tolist diye program thekei data neya holo.
                                                                                              // evabe call korle shb data ekbr fetch hbe thn oikhny theke ami olpo kichu data nibo. data onk bshi hole amr program e load bshi pore jbe.
            
            // relationship stable er pore
            var majors = _context.Majors.Include(e => e.Department).ToList();

            return View(majors);
        }

        public IActionResult DifferentResults(int type)
        {
            switch (type)
            {
                case 1:
                    var m1 = _context.Majors.ToList(); // shb data list e ashlo
                    var c1 = m1.Where(e => e.TotalCredit > 140).ToList(); // m1 e tolist use koray data already programme e eshe porse. So new dataload holeo r ashbe na.
                    return Json(m1);

                case 2:
                    var m2 = _context.Majors; // shudhu query ta load holo
                    var c2 = m2.Where(e => e.TotalCredit > 140).ToList(); // m2 tolist use na koray data programme e ashe nai. So new dataload hole ta ei row te ashbe bcz eikhny m2 te tolist apply hoyeche..
                    return Json(m2); // jkhn e show korano lagbe tkhn e .toList() auto execute hoye query execute hbe.
                
                case 3: // find only primery key te kaj kore bt FirstOrDefault() shb column ei kaj korbe. 
                    //var m3 = _context.Majors.FirstOrDefault(); // table er first row ta retun korbe.
                    //var m3 = _context.Majors.FirstOrDefault(e=> e.Id == 2); // table er id=2 er row ta retun korbe.
                    var m3 = _context.Majors.FirstOrDefault(e=> e.Title == "CSE"); // table er title = cse er first row ta retun korbe.
                    return Json(m3);

                case 4: // FirstOrDefault() data na pele null dibe bt First() data na pele program crash korbe.
                    var m4 = _context.Majors.First(e => e.Title == "CSE"); // table er title = cse er first row ta retun korbe.
                    return Json(m4);

                case 5: // SingleOrDefault() single ekta data na holei program crash korbe.
                    var m5 = _context.Majors.SingleOrDefault(e => e.TotalCredit > 140); // table er totalcredit > 140 ekta data thaklei retun korebe.
                    return Json(m5);

                case 6: 
                    var m6 = _context.Majors.Count(e => e.TotalCredit > 140); // table er totalcredit > 140 koto gulo ache ta retun korebe.
                    return Json(m6);

                case 7:
                    var m7 = _context.Majors.Sum(e => e.TotalTuitionFee); // table er total tuiton fee return korbe.
                    return Json(m7);

                case 8:
                    //var m8 = _context.Majors.Where(e => e.TotalCredit > 140).Sum(e => e.TotalTuitionFee);
                    var m8 = _context.Majors.Where(e => e.TotalCredit > 140).Select(e => new { e.Title , e.TotalCredit});

                    return Json(m8);

                default:
                    return Content("Default msg");
            }

        }

        public IActionResult DataNoChange()
        {
            var major = _context.Majors.AsNoTracking().FirstOrDefault(e => e.Id == 1); // AsNoTracking() er jonno database e change hbe na only amr saved data thekei change hbe.
            if (major != null)
            {
                major.TotalCredit = major.TotalCredit + 5;
                major.Title = "Test";
            }
            _context.SaveChanges();
            return Json("Success");
        }
    }
}

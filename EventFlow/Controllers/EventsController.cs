using Common.Interfaces;
using EventFlow.Services.DocumentGeneration;
using Microsoft.AspNetCore.Mvc;
using Common.Models;

namespace EventFlow.Controllers
{
    public class EventsController : Controller
    {
        private IEventRepository _repo;
        private DocumentGenerationService _docService;

        public EventsController(IEventRepository repo,DocumentGenerationService docService)
        {
            _repo = repo;
            _docService = docService;
        }

        public IActionResult Index()
        {
            var list = _repo.GetEvents();
            return View(list);
        }

        [HttpPost]
        public IActionResult GenerateDocument(int eventId, string docType, string? layout = null)
        {
            var eventItem = _repo.GetEvent(eventId);

            if(eventItem == null)
            {
                return NotFound();
            }

            byte[] pdfBytes = _docService.GenerateDocument(eventItem, docType, layout);

            string fileName = docType + "-" + eventId + "-" + Guid.NewGuid() + ".pdf";

            string result = _docService.SaveDocument(pdfBytes, fileName);

            if (result.StartsWith("/documents/"))
            {
                TempData["DocumentUrl"] = result;

                return RedirectToAction("Index");
            }
            byte[] document = Convert.FromBase64String(result);

            return File(document, "application/pdf", fileName);
        }

        [HttpPost]
        public IActionResult Create(Event e)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    e.Id = 0;
                    _repo.CreateEvent(e);

                    TempData["message"] = "Event Added Successfully";

                    return RedirectToAction("Index");
                }
            }
            catch (Exception ex)
            {
                TempData["error"] = "Event was not added.";
            }
            return View(e);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpGet]
        public IActionResult AddSession(int eventId)
        {
            var eventItem = _repo.GetEvent(eventId);

            if(eventItem == null)
            {
                TempData["error"] = "Event doesn't exist";
                return RedirectToAction("Index");
            }

            ViewBag.EventTitle = eventItem.Title;

            return View(new Session { EventId = eventId });
        }

        [HttpPost]
        public IActionResult AddSession(Session session)
        {
            var eventItem = _repo.GetEvent(session.EventId);

            if (eventItem == null)
            {
                TempData["error"] = "Event doesn't exist";
                return RedirectToAction("Index");
            }

            ModelState.Remove("Event");

            if(session.EndTime <= session.StartTime)
            {
                ModelState.AddModelError("EndTime", "Error occured in End Time");
            }

            try
            {
                if (ModelState.IsValid)
                {
                    session.Id = 0;
                    _repo.AddSession(session);
                    TempData["message"] = "Session successfully added";

                    return RedirectToAction("Details", new { id = session.EventId });
                }
            }
            catch(Exception ex)
            {
                TempData["error"] = "Session was not added.";
            }

            ViewBag.EventTitle = eventItem.Title;

            return View(session);
        }

        public IActionResult Details(int id)
        {
            var eventItem = _repo.GetEvent(id);

            if(eventItem == null)
            {
                TempData["error"] = "Event doesn't exist";
                return RedirectToAction("Index");
            }
            else
            {
                ViewBag.Sessions = _repo.GetSessions(id).OrderBy(s => s.StartTime).ToList();

                return View(eventItem);
            }
        }
    }
}

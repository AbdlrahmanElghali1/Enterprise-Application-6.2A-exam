using Abdlrahman_Elghali_6._2A.Services.DocumentGeneration;
using Domain;
using Microsoft.AspNetCore.Mvc;

namespace Abdlrahman_Elghali_6._2A.Controllers
{
    public class EventsController : Controller
    {
        private readonly IEventRepository _eventRepository;

        
        public EventsController(IEventRepository eventRepository)
        {
            _eventRepository = eventRepository;
        }

       
        public IActionResult Index()
        {
            var events = _eventRepository.GetAllEvents();
            return View(events);
        }

       
        public IActionResult Details(int id, [FromServices] IWebHostEnvironment environment)
        {
            var eventItem = _eventRepository.GetEventById(id);
            if (eventItem == null)
            {
                return NotFound();
            }

            var safeTitle = string.Concat(eventItem.Title.Split(Path.GetInvalidFileNameChars())).Replace(" ", "_");
            var webRoot = environment.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            var docsFolder = Path.Combine(webRoot, "documents");

            var hostedFiles = new List<string>();
            if (Directory.Exists(docsFolder))
            {
                hostedFiles = Directory.GetFiles(docsFolder, $"{safeTitle}_*.pdf")
                    .Select(Path.GetFileName)
                    .Where(name => name != null)
                    .Cast<string>()
                    .OrderBy(name => name)
                    .ToList();
            }

            ViewBag.HostedDocuments = hostedFiles;
            return View(eventItem);
        }

      
        public IActionResult Create()
        {
            return View();
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Event newEvent)
        {
            if (ModelState.IsValid)
            {
                _eventRepository.AddEvent(newEvent);
                return RedirectToAction(nameof(Index));
            }

            return View(newEvent);
        }

        
        public IActionResult AddSession(int eventId)
        {
            var eventItem = _eventRepository.GetEventById(eventId);
            if (eventItem == null)
            {
                return NotFound();
            }

            ViewBag.EventTitle = eventItem.Title;
            var session = new Session { EventId = eventId };
            return View(session);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddSession(Session newSession)
        {
            if (ModelState.IsValid)
            {
                _eventRepository.AddSession(newSession);
                return RedirectToAction(nameof(Details), new { id = newSession.EventId });
            }

            return View(newSession);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult GenerateDocument(
            int eventId,
            string documentType,
            string? layout,
            [FromServices] DocumentGenerationService documentGenerationService)
        {
            var eventItem = _eventRepository.GetEventById(eventId);
            if (eventItem == null)
            {
                return NotFound();
            }

            var pdfBytes = documentGenerationService.GenerateDocument(eventItem, documentType, layout);

            var safeTitle = string.Concat(eventItem.Title.Split(Path.GetInvalidFileNameChars())).Replace(" ", "_");
            var suffix = documentType.Equals("poster", StringComparison.OrdinalIgnoreCase)
                ? $"poster_{(layout ?? "professional").ToLowerInvariant()}"
                : "programme";
            var fileName = $"{safeTitle}_{suffix}.pdf";

            var storageResult = documentGenerationService.SaveDocument(pdfBytes, fileName);

            
            if (storageResult.StartsWith("http", StringComparison.OrdinalIgnoreCase) || storageResult.StartsWith("/"))
            {
                TempData["DocumentUrl"] = storageResult;
                TempData["DocumentName"] = fileName;
                return RedirectToAction(nameof(Details), new { id = eventId });
            }

            var downloadBytes = Convert.FromBase64String(storageResult);
            return File(downloadBytes, "application/pdf", fileName);
        }
    }
}
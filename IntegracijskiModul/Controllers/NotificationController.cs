using AutoMapper;
using IntegracijskiModul.BLModels;
using IntegracijskiModul.Models;
using IntegracijskiModul.Repozitoriji;
using IntegracijskiModul.RequsetModeli;
using IntegracijskiModul.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IntegracijskiModul.Controllers
{
    [Route("api/notification")]
    [ApiController]
    public class NotificationController : ControllerBase
    {
        private readonly INotificationRepo _inr;

        private readonly IMapper _mpr;

        private readonly INotificationService _nts;

        private readonly ILogger<NotificationController> _lgr;


        public NotificationController(INotificationRepo inr, IMapper mpr, INotificationService nts, ILogger<NotificationController> lgr)
        {
            _inr = inr;
            _mpr = mpr;
            _nts = nts;
            _lgr = lgr;
        }

        // GET bez parametra

        [HttpGet]
        public ActionResult<IEnumerable<Notification>> GetAllNotifications()
        {
            _lgr.LogInformation($"NotificationController GetAllNotifications action");

            var bln = _inr.GetAllNotifications();

            var n = _mpr.Map<IEnumerable<BLNotification>>(bln);

            try
            {
                return Ok(n);
            }

            catch (Exception exc)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Greška dohvaćanja podatka: {exc}");
            }
        }

        // GET sa id

        [HttpGet("{id}")]
        public ActionResult<Notification> GetNotificationById(int idN)
        {
            _lgr.LogInformation($"NotificationController GetNotificationById action za id {idN}");

            var bln = _inr.GetNotificationById(idN);

            if (bln == null)
            {
                return NotFound($"Nema notifikacije za id: {idN}");
            }

            var n = _mpr.Map<BLNotification>(bln);

            try
            {
                return Ok(n);
            }

            catch (Exception exc)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Greška dohvaćanja podatka: {exc}");
            }
        }

        // PUT sa id

        [HttpPut("{id}")]
        public IActionResult EditNotification(int idN, RequestNotification req)
        {
            _lgr.LogInformation($"NotificationController EditNotification action za id {idN} i RequestNotification {req}");

            var bln = _inr.GetNotificationById(idN);

            if (bln == null)
            {
                return NotFound($"Nema notifikacije za id: {idN}");
            }

            var blNova = _mpr.Map<BLNotification>(req);

            blNova.Id = idN;

            try
            {
                _inr.EditNotification(idN, bln);

                return Ok();
            }

            catch (Exception exc)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Greška ažuriranja podatka: {exc}");
            }
        }

        // POST notifikacija

        [HttpPost]
        public IActionResult CreateNotification(RequestNotification req)
        {
            _lgr.LogInformation($"NotificationController CreateNotification action za RequestNotification {req}");

            var bln = _mpr.Map<BLNotification>(req);

            try
            {
                _inr.AddNotification(bln);

                return Ok();
            }

            catch (Exception exc)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Greška izrade podatka: {exc}");
            }
        }

        // DELETE sa id

        [HttpDelete("{id}")]
        public IActionResult Delete(int idN)
        {
            _lgr.LogInformation($"NotificationController Delete action za id {idN}");

            var bln = _inr.GetNotificationById(idN);

            if (bln == null)
            {
                return NotFound($"Nema notifikacije za id: {idN}");
            }

            try
            {
                _inr.DeleteNotification(idN);

                return Ok();
            }
            catch (Exception exc)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Greška brisanja podatka: {exc}");
            }
        }
    }
}


using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.IO;
using System.Web.UI.WebControls;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using MvcSuperheroes.Web.Areas.Admin.Models;
using MvcSuperheroes.BL;
using MvcSuperheroes.Models;
using MvcSuperheroes.Models.Interface;
using MvcSuperheroes.Repository;

namespace MvcSuperheroes.Web.Areas.Admin.Controllers
{

    public class TelerikMvcAttributeController : AdminBaseObjectController
    {
        private IAttributeBL bl;

        public TelerikMvcAttributeController()
        {
            bl = new AdminAttributeBL(new AdminAttributeXmlRepository());
        }

        // GET: TelerikMvcGrid
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult EditingPopup_Read([DataSourceRequest] DataSourceRequest request)
        {

            if (request == null)
            {
                return RedirectToAction("NotFound", "Error", new { area = "" });
            }

            List<AttributeViewModel> attributeViewModels = new List<AttributeViewModel>();
            IEnumerable<MvcSuperheroes.Models.Attribute> attributes = bl.GetAttributes();
            foreach (var attribute in attributes)
            {
                attributeViewModels.Add(new AttributeViewModel()
                {
                    AttributeId = attribute.AttributeId,
                    AttributeName = attribute.AttributeName,
                    AttributeActiveYesNo = attribute.AttributeActiveYesNo
                });
            }
            return Json(attributeViewModels.ToDataSourceResult(request));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [ValidateAntiForgeryToken]
        public ActionResult EditingPopup_Create([DataSourceRequest] DataSourceRequest request, AttributeViewModel attributeViewModel)
        {
            try
            {
                if (request == null)
                {
                    return RedirectToAction("NotFound", "Error", new { area = "" });
                }

                if (attributeViewModel == null)
                {
                    return RedirectToAction("NotFound", "Error", new { area = "" });
                }

                if (ModelState.IsValid)
                {
                    MvcSuperheroes.Models.Attribute attribute = new MvcSuperheroes.Models.Attribute()
                    {
                        AttributeId = 1,
                        AttributeName = attributeViewModel.AttributeName,
                        AttributeActiveYesNo = attributeViewModel.AttributeActiveYesNo
                    };

                    if (bl.InsertAttribute(attribute))
                    {
                        if (attribute.ErrID != 0)
                        {
                            DisplayAlert(attribute.ErrText);
                        }
                        else
                        {
                            attributeViewModel.AttributeId = attribute.AttributeId;
                        }
                    }
                    else
                    {
                        DisplayAlert(MsgText(attribute));
                    }
                }

            }
            catch (DataException exception)
            {
                //Log the error (uncomment dex variable name and add a line here to write a log.
                DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
                Log4ExceptionConnDb.Ex(exception);
            }

            return Json(new[] { attributeViewModel }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [ValidateAntiForgeryToken]
        public ActionResult EditingPopup_Update([DataSourceRequest] DataSourceRequest request, AttributeViewModel attributeViewModel)
        {
            try
            {

                if (request == null)
                {
                    return RedirectToAction("NotFound", "Error", new { area = "" });
                }

                if (attributeViewModel == null)
                {
                    return RedirectToAction("NotFound", "Error", new { area = "" });
                }

                if (ModelState.IsValid)
                {
                    MvcSuperheroes.Models.Attribute attribute = new MvcSuperheroes.Models.Attribute()
                    {
                        AttributeId = attributeViewModel.AttributeId,
                        AttributeName = attributeViewModel.AttributeName,
                        AttributeActiveYesNo = attributeViewModel.AttributeActiveYesNo
                    };

                    if (bl.UpdateAttribute(attribute))
                    {
                        if (attribute.ErrID != 0)
                        {
                            DisplayAlert(attribute.ErrText);
                        }
                    }
                    else
                    {
                        DisplayAlert(MsgText(attribute));
                    }
                }

            }
            catch (DataException exception)
            {
                //Log the error (uncomment dex variable name and add a line here to write a log.
                DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
                Log4ExceptionConnDb.Ex(exception);
            }

            return Json(new[] { attributeViewModel }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [ValidateAntiForgeryToken]
        public ActionResult EditingPopup_Destroy([DataSourceRequest] DataSourceRequest request, AttributeViewModel attributeViewModel)
        {
            try
            {

                if (request == null)
                {
                    return RedirectToAction("NotFound", "Error", new { area = "" });
                }

                if (attributeViewModel == null)
                {
                    return RedirectToAction("NotFound", "Error", new { area = "" });
                }

                if (ModelState.IsValid)
                {

                    MvcSuperheroes.Models.Attribute attribute = bl.GetAttributeById(attributeViewModel.AttributeId);

                    if (bl.DeleteAttribute(attribute.AttributeId, attribute))
                    {
                        if (attribute.ErrID != 0)
                        {
                            DisplayAlert(attribute.ErrText);
                        }
                    }
                    else
                    {
                        DisplayAlert("AttributeId cannot be zero.");
                    }
                }

            }
            catch (DataException exception)
            {
                //Log the error (uncomment dex variable name and add a line here to write a log.
                DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
                Log4ExceptionConnDb.Ex(exception);
            }

            return Json(new[] { attributeViewModel }.ToDataSourceResult(request, ModelState));
        }

        protected string MsgText(MvcSuperheroes.Models.Attribute attribute)
        {
            string msg = string.Empty;

            if (attribute != null)
            {

                Dictionary<string, string>
                isVal = bl.AttributeIsValid(attribute);


                foreach (var kvp in isVal)
                    msg += "*\t" + kvp.Value + "\n";

            }
            else
            {
                msg = "Attribute cannot be null.";
            }

            return msg;
        }

    }

}

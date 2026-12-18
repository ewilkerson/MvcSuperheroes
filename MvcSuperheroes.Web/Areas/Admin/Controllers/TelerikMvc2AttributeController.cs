
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.IO;
using System.Web.UI.WebControls;
using MvcSuperheroes.Web.Areas.Admin.Models;
using MvcSuperheroes.BL;
using MvcSuperheroes.Models;
using MvcSuperheroes.Models.Interface;
using MvcSuperheroes.Repository;

namespace MvcSuperheroes.Web.Areas.Admin.Controllers
{

    public class TelerikMvc2AttributeController : AdminBaseObjectController
    {
        // GET: Attribute
        private IAttributeBL bl;

        public TelerikMvc2AttributeController()
        {
            bl = new AdminAttributeBL(new AdminAttributeXmlRepository());
        }

        public ActionResult Index()
        {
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


            return View(attributeViewModels);
        }

        // GET: Attribute/Details
        public ActionResult Details(int? id)
        {
            if (!id.HasValue)
            {
                return RedirectToAction("BadRequest", "Error", new { area = "" });
            }

            MvcSuperheroes.Models.Attribute attribute = bl.GetAttributeById((int)id);
            if (attribute == null)
            {
                return RedirectToAction("NotFound", "Error", new { area = "" });
            }

            AttributeViewModel attributeViewModel = new AttributeViewModel()
            {
                AttributeId = attribute.AttributeId,
                AttributeName = attribute.AttributeName,
                AttributeActiveYesNo = attribute.AttributeActiveYesNo
            };

            return View(attributeViewModel);

        }


        // GET: Attribute/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Attribute/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(AttributeViewModel attributeViewModel)
        {
            try
            {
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
                        if (attribute.ErrID == 0)
                        {
                            return RedirectToAction("Edit", "TelerikMvc2Attribute", new { id = attribute.AttributeId, area = "Admin" });
                        }
                        else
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
            return View(attributeViewModel);
        }

        // GET: Attribute/Edit/5
        public ActionResult Edit(int? id)
        {
            if (!id.HasValue)
            {
                return RedirectToAction("BadRequest", "Error", new { area = "" });
            }

            MvcSuperheroes.Models.Attribute attribute = bl.GetAttributeById((int)id);
            if (attribute == null)
            {
                return RedirectToAction("NotFound", "Error", new { area = "" });
            }

            AttributeViewModel attributeViewModel = new AttributeViewModel()
            {
                AttributeId = attribute.AttributeId,
                AttributeName = attribute.AttributeName,
                AttributeActiveYesNo = attribute.AttributeActiveYesNo
            };

            return View(attributeViewModel);

        }

        // POST: Attribute/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int? id, AttributeViewModel attributeViewModel)
        {
            try
            {

                if (!id.HasValue)
                {
                    return RedirectToAction("BadRequest", "Error", new { area = "" });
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
                        if (attribute.ErrID == 0)
                        {
                            return RedirectToAction("Edit", "TelerikMvc2Attribute", new { id = attribute.AttributeId, area = "Admin" });
                        }
                        else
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
            return View(attributeViewModel);
        }


        // POST: Attribute/Delete/5
        [HttpPost]
        public JsonResult Delete(int id)
        {
            string msg = string.Empty;

            try
            {
                if (id != 0)
                {
                    MvcSuperheroes.Models.Attribute attribute = bl.GetAttributeById(id);
                    if (attribute != null)
                    {

                        if (bl.DeleteAttribute(id, attribute))
                        {
                            if (attribute.ErrID != 0)
                            {
                                msg = attribute.ErrText;
                            }
                            else
                            {
                                return Json(new { success = true, message = "Delete Successfully" }, JsonRequestBehavior.AllowGet);
                            }
                        }
                        else
                        {
                            msg = "AttributeId cannot be zero.";
                        }
                    }
                    else
                    {
                        msg = "Attribute is null.";
                    }

                }
                else
                {
                    msg = "id cannot be zero.";
                }

            }
            catch (DataException exception)
            {
                //Log the error (uncomment dex variable name and add a line here to write a log.
                DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
                Log4ExceptionConnDb.Ex(exception);
            }

            return Json(new { success = false, message = msg }, JsonRequestBehavior.AllowGet);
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

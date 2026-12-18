
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;
using System.IO;
using System.Web;
using System.Xml.Serialization;
using System.Linq;
using MvcSuperheroes.Models;
using MvcSuperheroes.Models.Interface;

namespace MvcSuperheroes.Repository
{


    public partial class AdminAttributeXmlRepository : SerializeDeserializeXmlRepository, IAttributeRepository
    {

        #region AdminAttributeXmlRepository

        private readonly string urlMapPath = HttpContext.Current.Server.MapPath("~");
        private string xmlAttribute;

        public AdminAttributeXmlRepository()
        {
            string xmlFolder = urlMapPath + "\\Xml";
            xmlAttribute = xmlFolder + "\\AttributeXml.xml";

            if (!Directory.Exists(xmlFolder))
                Directory.CreateDirectory(xmlFolder);

            if (!File.Exists(xmlAttribute))
            {
                File.WriteAllText(xmlAttribute, "<?xml version=\"1.0\" encoding=\"utf-8\"?><AttributeXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><AttributeLists></AttributeLists></AttributeXml>");
            }


        }

        public IEnumerable<Models.Attribute> GetAttributes()
        {
            List<Models.Attribute> attributeLists = new List<Models.Attribute>();

            try
            {
                AttributeXml attributeXml = XmlDeserialize<AttributeXml>(xmlAttribute);
                attributeLists = attributeXml.AttributeLists;
                attributeLists.Sort((u1, u2) => u1.AttributeId.CompareTo(u2.AttributeId));
            }
            catch (Exception exception)
            {
                Log4ExceptionConnDb.ExXml(exception);
            }

            return attributeLists;
        }

        public Models.Attribute GetAttributeById(int attributeId)
        {
            Models.Attribute attribute = new Models.Attribute();

            try
            {

                if (attributeId != 0)
                {

                    List<Models.Attribute> attributeLists = new List<Models.Attribute>();

                    AttributeXml attributeXml = XmlDeserialize<AttributeXml>(xmlAttribute);
                    attributeLists = attributeXml.AttributeLists.Where(a => a.AttributeId == attributeId).ToList();
                    attributeLists.Sort((u1, u2) => u1.AttributeId.CompareTo(u2.AttributeId));
                    attribute = attributeLists.FirstOrDefault();

                }
                else
                {
                    attribute.ErrID = 1;
                    attribute.ErrText = "attributeId cannot be zero.";
                }

            }
            catch (Exception exception)
            {
                XmlErrors(attribute);
                Log4ExceptionConnDb.ExXml(exception);
            }

            return attribute;
        }

        public Models.Attribute InsertAttribute(Models.Attribute attribute)
        {

            try
            {
                if (attribute != null)
                {
                    if (attribute.AttributeId != 0)
                    {

                        AttributeXml attributeXml = XmlDeserialize<AttributeXml>(xmlAttribute);

                        if (attributeXml.AttributeLists == null)
                        {
                            attributeXml.AttributeLists = new List<Models.Attribute>();
                        }

                        attributeXml.AttributeLists.Sort((u1, u2) => u1.AttributeId.CompareTo(u2.AttributeId));
                        attribute.AttributeId = attributeXml.AttributeLists.Count == 0 ? 1 : attributeXml.AttributeLists.Max(x => x.AttributeId) + 1;
                        attributeXml.AttributeLists.Add(attribute);
                        XmlSerialize(attributeXml, xmlAttribute);

                    }
                    else
                    {
                        attribute.ErrID = 1;
                        attribute.ErrText = "AttributeId cannot be zero.";
                    }

                }
                else
                {
                    attribute = new Models.Attribute()
                    {
                        ErrID = 1,
                        ErrText = "Attribute cannot be null."
                    };
                }

            }
            catch (Exception exception)
            {
                XmlErrors(attribute);
                Log4ExceptionConnDb.ExXml(exception);
            }

            return attribute;
        }

        public Models.Attribute UpdateAttribute(Models.Attribute attribute)
        {

            try
            {
                if (attribute != null)
                {
                    if (attribute.AttributeId != 0)
                    {

                        AttributeXml attributeXml = XmlDeserialize<AttributeXml>(xmlAttribute);

                        if (attributeXml.AttributeLists == null)
                        {
                            attributeXml.AttributeLists = new List<Models.Attribute>();
                        }

                        foreach (Models.Attribute _attribute in attributeXml.AttributeLists)
                        {
                            if (_attribute.AttributeId == attribute.AttributeId)
                            {
                                _attribute.AttributeName = attribute.AttributeName;
                                _attribute.AttributeActiveYesNo = attribute.AttributeActiveYesNo;

                                _attribute.UpdateUserName = attribute.UpdateUserName;
                                _attribute.UpdateFullName = attribute.UpdateFullName;
                                _attribute.UpdateDate = attribute.UpdateDate;
                                XmlSerialize(attributeXml, xmlAttribute);
                                break;
                            }
                        }

                    }
                    else
                    {
                        attribute.ErrID = 1;
                        attribute.ErrText = "AttributeId cannot be zero.";
                    }

                }
                else
                {
                    attribute = new Models.Attribute()
                    {
                        ErrID = 1,
                        ErrText = "Attribute cannot be null."
                    };
                }


            }
            catch (Exception exception)
            {
                XmlErrors(attribute);
                Log4ExceptionConnDb.ExXml(exception);
            }

            return attribute;
        }

        public Models.Attribute DeleteAttribute(int attributeId, Models.Attribute attribute)
        {

            try
            {

                if (attribute != null)
                {
                    if (attributeId != 0)
                    {

                        AttributeXml attributeXml = XmlDeserialize<AttributeXml>(xmlAttribute);

                        if (attributeXml.AttributeLists == null)
                        {
                            attributeXml.AttributeLists = new List<Models.Attribute>();
                        }

                        attributeXml.AttributeLists.RemoveAll(x => x.AttributeId == attributeId);
                        XmlSerialize(attributeXml, xmlAttribute);

                        attribute.DeleteTrueFalse = true;

                    }
                    else
                    {
                        attribute.ErrID = 1;
                        attribute.ErrText = "attributeId cannot be zero.";
                    }
                }
                else
                {
                    attribute = new Models.Attribute()
                    {
                        ErrID = 1,
                        ErrText = "Attribute cannot be null."
                    };
                }

            }
            catch (Exception exception)
            {
                XmlErrors(attribute);
                Log4ExceptionConnDb.ExXml(exception);
            }

            return attribute;
        }

        private void XmlErrors(Models.Attribute attribute)
        {
            attribute.ErrID = 1;
            attribute.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
        }
        #endregion
    }


}

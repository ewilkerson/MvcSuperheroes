
using System;
using System.Collections.Generic;
using MvcSuperheroes.Models;
using MvcSuperheroes.Models.Interface;

namespace MvcSuperheroes.BL
{


    public partial class AdminAttributeBL : IAttributeBL
    {

        #region AdminAttributeBL

        private readonly IAttributeRepository _context;

        public AdminAttributeBL(IAttributeRepository context)
        {
            this._context = context;
        }

        public IEnumerable<Models.Attribute>
        GetAttributes()
        {
            return this._context.GetAttributes();
        }

        public Models.Attribute GetAttributeById(int attributeId)
        {
            return this._context.GetAttributeById(attributeId);
        }

        public bool InsertAttribute(Models.Attribute attribute)
        {

            Dictionary<string, string> isVal = AttributeIsValid(attribute);
            bool val = isVal.Count == 0;
            if (val)
            {
                this._context.InsertAttribute(attribute);
            }
            return val;
        }

        public bool UpdateAttribute(Models.Attribute attribute)
        {
            Dictionary<string, string> isVal = AttributeIsValid(attribute);
            bool val = isVal.Count == 0;

            if (val)
            {
                this._context.UpdateAttribute(attribute);
            }
            return val;
        }

        public bool DeleteAttribute(int attributeId, Models.Attribute attribute)
        {

            bool val = attributeId != 0;

            if (val)
            {
                this._context.DeleteAttribute(attributeId, attribute);
            }
            return val;
        }

        public Dictionary<string, string> AttributeIsValid(Models.Attribute attribute)
        {
            Dictionary<string, string> isVal = new Dictionary<string, string>();


            if (attribute != null)
            {

                if (attribute.AttributeId == 0)
                {
                    isVal.Add("AttributeId", "Attribute Id cannot be zero.");
                }


                if (string.IsNullOrWhiteSpace(attribute.AttributeName))
                {
                    isVal.Add("AttributeName", "Attribute Name cannot be null or empty or only have white space.");
                }



            }
            else
            {
                isVal.Add("attribute", "attribute cannot be null.");
            }


            return isVal;
        }

        #endregion

    }


}

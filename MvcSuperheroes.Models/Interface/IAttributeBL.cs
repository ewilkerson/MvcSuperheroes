
    using System;
    using System.Collections.Generic;

    namespace MvcSuperheroes.Models.Interface
    {

    
    public interface IAttributeBL
    {

    #region IAttributeBL

    IEnumerable<Attribute>GetAttributes();

    Attribute GetAttributeById(int attributeId);

    bool InsertAttribute(Attribute attribute);

    bool UpdateAttribute(Attribute attribute);

    bool DeleteAttribute(int attributeId,Attribute attribute);

    Dictionary<string,string> AttributeIsValid(Attribute attribute);

    #endregion
    }
  

    }
  
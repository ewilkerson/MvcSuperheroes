
    using System;
    using System.Collections.Generic;

    namespace MvcSuperheroes.Models.Interface
    {

    
    public interface IAttributeRepository
    {

    #region IAttributeRepository

    IEnumerable<Attribute>GetAttributes();

    Attribute GetAttributeById(int attributeId);

    Attribute InsertAttribute(Attribute attribute);

    Attribute UpdateAttribute(Attribute attribute);

    Attribute DeleteAttribute(int attributeId,Attribute attribute);

    #endregion
    }
  

    }
  
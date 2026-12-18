
    using System;
    using System.Collections.Generic;

    namespace MvcSuperheroes.Models.Interface
    {

    
    public interface IAlignmentBL
    {

    #region IAlignmentBL

    IEnumerable<Alignment>GetAlignments();

    Alignment GetAlignmentById(int alignmentId);

    bool InsertAlignment(Alignment alignment);

    bool UpdateAlignment(Alignment alignment);

    bool DeleteAlignment(int alignmentId,Alignment alignment);

    Dictionary<string,string> AlignmentIsValid(Alignment alignment);

    #endregion
    }
  

    }
  
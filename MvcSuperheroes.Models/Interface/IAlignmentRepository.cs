
    using System;
    using System.Collections.Generic;

    namespace MvcSuperheroes.Models.Interface
    {

    
    public interface IAlignmentRepository
    {

    #region IAlignmentRepository

    IEnumerable<Alignment>GetAlignments();

    Alignment GetAlignmentById(int alignmentId);

    Alignment InsertAlignment(Alignment alignment);

    Alignment UpdateAlignment(Alignment alignment);

    Alignment DeleteAlignment(int alignmentId,Alignment alignment);

    #endregion
    }
  

    }
  
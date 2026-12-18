
    using System;
    using System.Collections.Generic;
    using MvcSuperheroes.Models;
    using MvcSuperheroes.Models.Interface;

    namespace MvcSuperheroes.BL
    {

    
    public partial class AdminAlignmentBL:IAlignmentBL
    {

    #region AdminAlignmentBL

    private readonly IAlignmentRepository _context;

    public AdminAlignmentBL(IAlignmentRepository context)
    {
    this._context = context;
    }

    public IEnumerable<Alignment>
    GetAlignments()
    {
    return this._context.GetAlignments();
    }

    public Alignment GetAlignmentById(int alignmentId)
    {
    return this._context.GetAlignmentById(alignmentId);
    }

    public bool InsertAlignment(Alignment alignment)
    {

    Dictionary<string, string> isVal = AlignmentIsValid(alignment);
    bool val = isVal.Count == 0;
    if(val)
    {
    this._context.InsertAlignment(alignment);
    }
    return val;
    }

    public bool UpdateAlignment(Alignment alignment)
    {
    Dictionary<string, string> isVal = AlignmentIsValid(alignment);
    bool val = isVal.Count == 0;

    if(val)
    {
    this._context.UpdateAlignment(alignment);
    }
    return val;
    }

    public bool DeleteAlignment(int alignmentId, Alignment alignment)
    {

    bool val = alignmentId != 0;

    if(val)
    {
    this._context.DeleteAlignment(alignmentId, alignment);
    }
    return val;
    }

    public Dictionary<string,string>AlignmentIsValid(Alignment alignment)
    {
    Dictionary<string,string> isVal = new Dictionary<string, string>();

    
    if (alignment != null){
    
    if (alignment.AlignmentId == 0)
    {
    isVal.Add("AlignmentId", "Alignment Id cannot be zero.");
    }
  

    if (string.IsNullOrWhiteSpace(alignment.AlignmentName))
    {
    isVal.Add("AlignmentName", "Alignment Name cannot be null or empty or only have white space.");
    }
  


    } else
    {
    isVal.Add("alignment", "alignment cannot be null.");
    }
  

    return isVal;
    }

    #endregion

    }
  

    }
  
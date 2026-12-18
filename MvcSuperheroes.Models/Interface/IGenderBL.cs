
    using System;
    using System.Collections.Generic;

    namespace MvcSuperheroes.Models.Interface
    {

    
    public interface IGenderBL
    {

    #region IGenderBL

    IEnumerable<Gender>GetGenders();

    Gender GetGenderById(int genderId);

    bool InsertGender(Gender gender);

    bool UpdateGender(Gender gender);

    bool DeleteGender(int genderId,Gender gender);

    Dictionary<string,string> GenderIsValid(Gender gender);

    #endregion
    }
  

    }
  
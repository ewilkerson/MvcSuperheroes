
    using System;
    using System.Collections.Generic;

    namespace MvcSuperheroes.Models.Interface
    {

    
    public interface IGenderRepository
    {

    #region IGenderRepository

    IEnumerable<Gender>GetGenders();

    Gender GetGenderById(int genderId);

    Gender InsertGender(Gender gender);

    Gender UpdateGender(Gender gender);

    Gender DeleteGender(int genderId,Gender gender);

    #endregion
    }
  

    }
  
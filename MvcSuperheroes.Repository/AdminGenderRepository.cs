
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

    
    public partial class AdminGenderRepository : IGenderRepository
    {

    #region AdminGenderRepository

    public IEnumerable<Gender> GetGenders()
    {
    List <Gender> genderLists = new List<Gender>();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {
    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetGenders]"))
    {

    while (reader.Read())
    {
    Gender gender = new Gender();
    			if(reader["GenderId"] != DBNull.Value)
				gender.GenderId = int.Parse(reader["GenderId"].ToString());
			gender.GenderName = reader["GenderName"].ToString();
			if(reader["GenderActiveYesNo"] != DBNull.Value)
				gender.GenderActiveYesNo = bool.Parse(reader["GenderActiveYesNo"].ToString());

    genderLists.Add(gender);
    }
    }
    }
    catch (Exception exception)
    {
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return genderLists;

    }

    public Gender GetGenderById(int genderId)
    {

    Gender gender = new Gender();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if (genderId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@GenderId", genderId);


    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetGenderById]", param: parameters, transaction: null, commandTimeout: null, CommandType.StoredProcedure))
    {
    if (reader.Read())
    {
    			if(reader["GenderId"] != DBNull.Value)
				gender.GenderId = int.Parse(reader["GenderId"].ToString());
			gender.GenderName = reader["GenderName"].ToString();
			if(reader["GenderActiveYesNo"] != DBNull.Value)
				gender.GenderActiveYesNo = bool.Parse(reader["GenderActiveYesNo"].ToString());

    }
    }
    }
    else
    {
    gender.ErrID = 1;
    gender.ErrText = "genderId cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    Errors(gender);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return gender;

    }

    public Gender InsertGender(Gender gender)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(gender != null)
    {
    if(gender.GenderId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@GenderId", dbType: DbType.Int32, direction: ParameterDirection.Output);
parameters.Add(name:"@GenderName", gender.GenderName);
parameters.Add(name:"@GenderActiveYesNo", gender.GenderActiveYesNo);

    parameters.Add(name: "@UpdateUserName", gender.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",gender.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminInsertGenderById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    gender.ErrID = errID;
    gender.ErrText = errText;

    }
    else
    {
    			int genderId = parameters.Get<int>("@GenderId");
gender.GenderId = genderId;
    }

    }
    else
    {
    gender.ErrID = 1;
    gender.ErrText = "GenderId cannot be zero.";
    }

    }
    else
    {
    gender = new Gender(){
    ErrID = 1,
    ErrText = "Gender cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(gender);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }
    return gender;
    }

    public Gender UpdateGender(Gender gender)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(gender != null)
    {

    if(gender.GenderId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@GenderId", gender.GenderId);
parameters.Add(name:"@GenderName", gender.GenderName);
parameters.Add(name:"@GenderActiveYesNo", gender.GenderActiveYesNo);

    parameters.Add(name: "@UpdateUserName", gender.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",gender.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminUpdateGenderById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    gender.ErrID = errID;
    gender.ErrText = errText;

    }

    }
    else
    {
    gender.ErrID = 1;
    gender.ErrText = "GenderId cannot be zero.";
    }

    }
    else
    {
    gender = new Gender(){
    ErrID = 1,
    ErrText = "Gender cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(gender);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return gender;
    }

    public Gender DeleteGender(int genderId,Gender gender)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(gender != null)
    {

    if(genderId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@GenderId", genderId);

    parameters.Add(name: "@UpdateUserName", gender.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",gender.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminDeleteGenderById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    gender.ErrID = errID;
    gender.ErrText = errText;
    }
    else
    {
    gender.DeleteTrueFalse = true;
    }

    }
    else
    {
    gender.ErrID = 1;
    gender.ErrText = "genderId cannot be zero.";
    }
    }
    else
    {
    gender = new Gender(){
    ErrID = 1,
    ErrText = "Gender cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(gender);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return gender;
    }

    private void Errors(Gender gender)
    {
    gender.ErrID = 1;
    gender.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion

    }
  

    }
  
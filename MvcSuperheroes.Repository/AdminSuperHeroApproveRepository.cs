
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

    
    public partial class AdminSuperHeroApproveRepository : ISuperHeroApproveRepository
    {

    #region AdminSuperHeroApproveRepository

    public IEnumerable<SuperHeroApprove> GetSuperHeroApproves()
    {
    List <SuperHeroApprove> superHeroApproveLists = new List<SuperHeroApprove>();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {
    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetSuperHeroApproves]"))
    {

    while (reader.Read())
    {
    SuperHeroApprove superHeroApprove = new SuperHeroApprove();
    			if(reader["SuperHeroApproveID"] != DBNull.Value)
				superHeroApprove.SuperHeroApproveID = int.Parse(reader["SuperHeroApproveID"].ToString());
			if(reader["SuperHeroId"] != DBNull.Value)
				superHeroApprove.SuperHeroId = int.Parse(reader["SuperHeroId"].ToString());
			if(reader["UserInfoID"] != DBNull.Value)
				superHeroApprove.UserInfoID = int.Parse(reader["UserInfoID"].ToString());
			superHeroApprove.UserInfoJobTitle = reader["UserInfoJobTitle"].ToString();

    superHeroApproveLists.Add(superHeroApprove);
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

    return superHeroApproveLists;

    }

    public SuperHeroApprove GetSuperHeroApproveById(int superHeroApproveID)
    {

    SuperHeroApprove superHeroApprove = new SuperHeroApprove();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if (superHeroApproveID != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@SuperHeroApproveID", superHeroApproveID);


    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetSuperHeroApproveById]", param: parameters, transaction: null, commandTimeout: null, CommandType.StoredProcedure))
    {
    if (reader.Read())
    {
    			if(reader["SuperHeroApproveID"] != DBNull.Value)
				superHeroApprove.SuperHeroApproveID = int.Parse(reader["SuperHeroApproveID"].ToString());
			if(reader["SuperHeroId"] != DBNull.Value)
				superHeroApprove.SuperHeroId = int.Parse(reader["SuperHeroId"].ToString());
			if(reader["UserInfoID"] != DBNull.Value)
				superHeroApprove.UserInfoID = int.Parse(reader["UserInfoID"].ToString());
			superHeroApprove.UserInfoJobTitle = reader["UserInfoJobTitle"].ToString();

    }
    }
    }
    else
    {
    superHeroApprove.ErrID = 1;
    superHeroApprove.ErrText = "superHeroApproveID cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    Errors(superHeroApprove);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return superHeroApprove;

    }

    public SuperHeroApprove InsertSuperHeroApprove(SuperHeroApprove superHeroApprove)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(superHeroApprove != null)
    {
    if(superHeroApprove.SuperHeroApproveID != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@SuperHeroApproveID", dbType: DbType.Int32, direction: ParameterDirection.Output);
parameters.Add(name:"@SuperHeroId", superHeroApprove.SuperHeroId);
parameters.Add(name:"@UserInfoID", superHeroApprove.UserInfoID);
parameters.Add(name:"@UserInfoJobTitle", superHeroApprove.UserInfoJobTitle);

    parameters.Add(name: "@UpdateUserName", superHeroApprove.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",superHeroApprove.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminInsertSuperHeroApproveById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    superHeroApprove.ErrID = errID;
    superHeroApprove.ErrText = errText;

    }
    else
    {
    			int superHeroApproveID = parameters.Get<int>("@SuperHeroApproveID");
superHeroApprove.SuperHeroApproveID = superHeroApproveID;
    }

    }
    else
    {
    superHeroApprove.ErrID = 1;
    superHeroApprove.ErrText = "SuperHeroApproveID cannot be zero.";
    }

    }
    else
    {
    superHeroApprove = new SuperHeroApprove(){
    ErrID = 1,
    ErrText = "SuperHeroApprove cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(superHeroApprove);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }
    return superHeroApprove;
    }

    public SuperHeroApprove UpdateSuperHeroApprove(SuperHeroApprove superHeroApprove)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(superHeroApprove != null)
    {

    if(superHeroApprove.SuperHeroApproveID != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@SuperHeroApproveID", superHeroApprove.SuperHeroApproveID);
parameters.Add(name:"@SuperHeroId", superHeroApprove.SuperHeroId);
parameters.Add(name:"@UserInfoID", superHeroApprove.UserInfoID);
parameters.Add(name:"@UserInfoJobTitle", superHeroApprove.UserInfoJobTitle);

    parameters.Add(name: "@UpdateUserName", superHeroApprove.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",superHeroApprove.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminUpdateSuperHeroApproveById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    superHeroApprove.ErrID = errID;
    superHeroApprove.ErrText = errText;

    }

    }
    else
    {
    superHeroApprove.ErrID = 1;
    superHeroApprove.ErrText = "SuperHeroApproveID cannot be zero.";
    }

    }
    else
    {
    superHeroApprove = new SuperHeroApprove(){
    ErrID = 1,
    ErrText = "SuperHeroApprove cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(superHeroApprove);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return superHeroApprove;
    }

    public SuperHeroApprove DeleteSuperHeroApprove(int superHeroApproveID,SuperHeroApprove superHeroApprove)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(superHeroApprove != null)
    {

    if(superHeroApproveID != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@SuperHeroApproveID", superHeroApproveID);

    parameters.Add(name: "@UpdateUserName", superHeroApprove.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",superHeroApprove.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminDeleteSuperHeroApproveById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    superHeroApprove.ErrID = errID;
    superHeroApprove.ErrText = errText;
    }
    else
    {
    superHeroApprove.DeleteTrueFalse = true;
    }

    }
    else
    {
    superHeroApprove.ErrID = 1;
    superHeroApprove.ErrText = "superHeroApproveID cannot be zero.";
    }
    }
    else
    {
    superHeroApprove = new SuperHeroApprove(){
    ErrID = 1,
    ErrText = "SuperHeroApprove cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(superHeroApprove);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return superHeroApprove;
    }

    private void Errors(SuperHeroApprove superHeroApprove)
    {
    superHeroApprove.ErrID = 1;
    superHeroApprove.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion

    }
  

    }
  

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

    
    public partial class AdminSuperHeroLogRepository : ISuperHeroLogRepository
    {

    #region AdminSuperHeroLogRepository

    public IEnumerable<SuperHeroLog> GetSuperHeroLogs()
    {
    List <SuperHeroLog> superHeroLogLists = new List<SuperHeroLog>();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {
    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetSuperHeroLogs]"))
    {

    while (reader.Read())
    {
    SuperHeroLog superHeroLog = new SuperHeroLog();
    			if(reader["SuperHeroLogID"] != DBNull.Value)
				superHeroLog.SuperHeroLogID = int.Parse(reader["SuperHeroLogID"].ToString());
			if(reader["SuperHeroId"] != DBNull.Value)
				superHeroLog.SuperHeroId = int.Parse(reader["SuperHeroId"].ToString());
			superHeroLog.LogMessage = reader["LogMessage"].ToString();

    superHeroLogLists.Add(superHeroLog);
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

    return superHeroLogLists;

    }

    public SuperHeroLog GetSuperHeroLogById(int superHeroLogID)
    {

    SuperHeroLog superHeroLog = new SuperHeroLog();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if (superHeroLogID != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@SuperHeroLogID", superHeroLogID);


    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetSuperHeroLogById]", param: parameters, transaction: null, commandTimeout: null, CommandType.StoredProcedure))
    {
    if (reader.Read())
    {
    			if(reader["SuperHeroLogID"] != DBNull.Value)
				superHeroLog.SuperHeroLogID = int.Parse(reader["SuperHeroLogID"].ToString());
			if(reader["SuperHeroId"] != DBNull.Value)
				superHeroLog.SuperHeroId = int.Parse(reader["SuperHeroId"].ToString());
			superHeroLog.LogMessage = reader["LogMessage"].ToString();

    }
    }
    }
    else
    {
    superHeroLog.ErrID = 1;
    superHeroLog.ErrText = "superHeroLogID cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    Errors(superHeroLog);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return superHeroLog;

    }

    public SuperHeroLog InsertSuperHeroLog(SuperHeroLog superHeroLog)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(superHeroLog != null)
    {
    if(superHeroLog.SuperHeroLogID != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@SuperHeroLogID", dbType: DbType.Int32, direction: ParameterDirection.Output);
parameters.Add(name:"@SuperHeroId", superHeroLog.SuperHeroId);
parameters.Add(name:"@LogMessage", superHeroLog.LogMessage);

    parameters.Add(name: "@UpdateUserName", superHeroLog.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",superHeroLog.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminInsertSuperHeroLogById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    superHeroLog.ErrID = errID;
    superHeroLog.ErrText = errText;

    }
    else
    {
    			int superHeroLogID = parameters.Get<int>("@SuperHeroLogID");
superHeroLog.SuperHeroLogID = superHeroLogID;
    }

    }
    else
    {
    superHeroLog.ErrID = 1;
    superHeroLog.ErrText = "SuperHeroLogID cannot be zero.";
    }

    }
    else
    {
    superHeroLog = new SuperHeroLog(){
    ErrID = 1,
    ErrText = "SuperHeroLog cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(superHeroLog);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }
    return superHeroLog;
    }

    public SuperHeroLog UpdateSuperHeroLog(SuperHeroLog superHeroLog)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(superHeroLog != null)
    {

    if(superHeroLog.SuperHeroLogID != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@SuperHeroLogID", superHeroLog.SuperHeroLogID);
parameters.Add(name:"@SuperHeroId", superHeroLog.SuperHeroId);
parameters.Add(name:"@LogMessage", superHeroLog.LogMessage);

    parameters.Add(name: "@UpdateUserName", superHeroLog.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",superHeroLog.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminUpdateSuperHeroLogById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    superHeroLog.ErrID = errID;
    superHeroLog.ErrText = errText;

    }

    }
    else
    {
    superHeroLog.ErrID = 1;
    superHeroLog.ErrText = "SuperHeroLogID cannot be zero.";
    }

    }
    else
    {
    superHeroLog = new SuperHeroLog(){
    ErrID = 1,
    ErrText = "SuperHeroLog cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(superHeroLog);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return superHeroLog;
    }

    public SuperHeroLog DeleteSuperHeroLog(int superHeroLogID,SuperHeroLog superHeroLog)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(superHeroLog != null)
    {

    if(superHeroLogID != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@SuperHeroLogID", superHeroLogID);

    parameters.Add(name: "@UpdateUserName", superHeroLog.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",superHeroLog.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminDeleteSuperHeroLogById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    superHeroLog.ErrID = errID;
    superHeroLog.ErrText = errText;
    }
    else
    {
    superHeroLog.DeleteTrueFalse = true;
    }

    }
    else
    {
    superHeroLog.ErrID = 1;
    superHeroLog.ErrText = "superHeroLogID cannot be zero.";
    }
    }
    else
    {
    superHeroLog = new SuperHeroLog(){
    ErrID = 1,
    ErrText = "SuperHeroLog cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(superHeroLog);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return superHeroLog;
    }

    private void Errors(SuperHeroLog superHeroLog)
    {
    superHeroLog.ErrID = 1;
    superHeroLog.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion

    }
  

    }
  
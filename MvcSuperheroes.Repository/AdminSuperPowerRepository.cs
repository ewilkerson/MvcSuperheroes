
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

    
    public partial class AdminSuperPowerRepository : ISuperPowerRepository
    {

    #region AdminSuperPowerRepository

    public IEnumerable<SuperPower> GetSuperPowers()
    {
    List <SuperPower> superPowerLists = new List<SuperPower>();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {
    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetSuperPowers]"))
    {

    while (reader.Read())
    {
    SuperPower superPower = new SuperPower();
    			if(reader["SuperPowerId"] != DBNull.Value)
				superPower.SuperPowerId = int.Parse(reader["SuperPowerId"].ToString());
			superPower.Power_name = reader["Power_name"].ToString();
			if(reader["SuperPowerActiveYesNo"] != DBNull.Value)
				superPower.SuperPowerActiveYesNo = bool.Parse(reader["SuperPowerActiveYesNo"].ToString());

    superPowerLists.Add(superPower);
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

    return superPowerLists;

    }

    public SuperPower GetSuperPowerById(int superPowerId)
    {

    SuperPower superPower = new SuperPower();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if (superPowerId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@SuperPowerId", superPowerId);


    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetSuperPowerById]", param: parameters, transaction: null, commandTimeout: null, CommandType.StoredProcedure))
    {
    if (reader.Read())
    {
    			if(reader["SuperPowerId"] != DBNull.Value)
				superPower.SuperPowerId = int.Parse(reader["SuperPowerId"].ToString());
			superPower.Power_name = reader["Power_name"].ToString();
			if(reader["SuperPowerActiveYesNo"] != DBNull.Value)
				superPower.SuperPowerActiveYesNo = bool.Parse(reader["SuperPowerActiveYesNo"].ToString());

    }
    }
    }
    else
    {
    superPower.ErrID = 1;
    superPower.ErrText = "superPowerId cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    Errors(superPower);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return superPower;

    }

    public SuperPower InsertSuperPower(SuperPower superPower)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(superPower != null)
    {
    if(superPower.SuperPowerId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@SuperPowerId", dbType: DbType.Int32, direction: ParameterDirection.Output);
parameters.Add(name:"@Power_name", superPower.Power_name);
parameters.Add(name:"@SuperPowerActiveYesNo", superPower.SuperPowerActiveYesNo);

    parameters.Add(name: "@UpdateUserName", superPower.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",superPower.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminInsertSuperPowerById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    superPower.ErrID = errID;
    superPower.ErrText = errText;

    }
    else
    {
    			int superPowerId = parameters.Get<int>("@SuperPowerId");
superPower.SuperPowerId = superPowerId;
    }

    }
    else
    {
    superPower.ErrID = 1;
    superPower.ErrText = "SuperPowerId cannot be zero.";
    }

    }
    else
    {
    superPower = new SuperPower(){
    ErrID = 1,
    ErrText = "SuperPower cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(superPower);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }
    return superPower;
    }

    public SuperPower UpdateSuperPower(SuperPower superPower)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(superPower != null)
    {

    if(superPower.SuperPowerId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@SuperPowerId", superPower.SuperPowerId);
parameters.Add(name:"@Power_name", superPower.Power_name);
parameters.Add(name:"@SuperPowerActiveYesNo", superPower.SuperPowerActiveYesNo);

    parameters.Add(name: "@UpdateUserName", superPower.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",superPower.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminUpdateSuperPowerById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    superPower.ErrID = errID;
    superPower.ErrText = errText;

    }

    }
    else
    {
    superPower.ErrID = 1;
    superPower.ErrText = "SuperPowerId cannot be zero.";
    }

    }
    else
    {
    superPower = new SuperPower(){
    ErrID = 1,
    ErrText = "SuperPower cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(superPower);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return superPower;
    }

    public SuperPower DeleteSuperPower(int superPowerId,SuperPower superPower)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(superPower != null)
    {

    if(superPowerId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@SuperPowerId", superPowerId);

    parameters.Add(name: "@UpdateUserName", superPower.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",superPower.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminDeleteSuperPowerById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    superPower.ErrID = errID;
    superPower.ErrText = errText;
    }
    else
    {
    superPower.DeleteTrueFalse = true;
    }

    }
    else
    {
    superPower.ErrID = 1;
    superPower.ErrText = "superPowerId cannot be zero.";
    }
    }
    else
    {
    superPower = new SuperPower(){
    ErrID = 1,
    ErrText = "SuperPower cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(superPower);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return superPower;
    }

    private void Errors(SuperPower superPower)
    {
    superPower.ErrID = 1;
    superPower.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion

    }
  

    }
  
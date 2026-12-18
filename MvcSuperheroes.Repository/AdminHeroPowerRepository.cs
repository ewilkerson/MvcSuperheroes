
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

    
    public partial class AdminHeroPowerRepository : IHeroPowerRepository
    {

    #region AdminHeroPowerRepository

    public IEnumerable<HeroPower> GetHeroPowers()
    {
    List <HeroPower> heroPowerLists = new List<HeroPower>();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {
    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetHeroPowers]"))
    {

    while (reader.Read())
    {
    HeroPower heroPower = new HeroPower();
    			if(reader["HeroPowerId"] != DBNull.Value)
				heroPower.HeroPowerId = int.Parse(reader["HeroPowerId"].ToString());
			if(reader["Hero_id"] != DBNull.Value)
				heroPower.Hero_id = int.Parse(reader["Hero_id"].ToString());
			if(reader["Power_id"] != DBNull.Value)
				heroPower.Power_id = int.Parse(reader["Power_id"].ToString());
			if(reader["HeroPowerActiveYesNo"] != DBNull.Value)
				heroPower.HeroPowerActiveYesNo = bool.Parse(reader["HeroPowerActiveYesNo"].ToString());

    heroPowerLists.Add(heroPower);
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

    return heroPowerLists;

    }

    public HeroPower GetHeroPowerById(int heroPowerId)
    {

    HeroPower heroPower = new HeroPower();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if (heroPowerId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@HeroPowerId", heroPowerId);


    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetHeroPowerById]", param: parameters, transaction: null, commandTimeout: null, CommandType.StoredProcedure))
    {
    if (reader.Read())
    {
    			if(reader["HeroPowerId"] != DBNull.Value)
				heroPower.HeroPowerId = int.Parse(reader["HeroPowerId"].ToString());
			if(reader["Hero_id"] != DBNull.Value)
				heroPower.Hero_id = int.Parse(reader["Hero_id"].ToString());
			if(reader["Power_id"] != DBNull.Value)
				heroPower.Power_id = int.Parse(reader["Power_id"].ToString());
			if(reader["HeroPowerActiveYesNo"] != DBNull.Value)
				heroPower.HeroPowerActiveYesNo = bool.Parse(reader["HeroPowerActiveYesNo"].ToString());

    }
    }
    }
    else
    {
    heroPower.ErrID = 1;
    heroPower.ErrText = "heroPowerId cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    Errors(heroPower);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return heroPower;

    }

    public HeroPower InsertHeroPower(HeroPower heroPower)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(heroPower != null)
    {
    if(heroPower.HeroPowerId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@HeroPowerId", dbType: DbType.Int32, direction: ParameterDirection.Output);
parameters.Add(name:"@Hero_id", heroPower.Hero_id);
parameters.Add(name:"@Power_id", heroPower.Power_id);
parameters.Add(name:"@HeroPowerActiveYesNo", heroPower.HeroPowerActiveYesNo);

    parameters.Add(name: "@UpdateUserName", heroPower.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",heroPower.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminInsertHeroPowerById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    heroPower.ErrID = errID;
    heroPower.ErrText = errText;

    }
    else
    {
    			int heroPowerId = parameters.Get<int>("@HeroPowerId");
heroPower.HeroPowerId = heroPowerId;
    }

    }
    else
    {
    heroPower.ErrID = 1;
    heroPower.ErrText = "HeroPowerId cannot be zero.";
    }

    }
    else
    {
    heroPower = new HeroPower(){
    ErrID = 1,
    ErrText = "HeroPower cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(heroPower);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }
    return heroPower;
    }

    public HeroPower UpdateHeroPower(HeroPower heroPower)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(heroPower != null)
    {

    if(heroPower.HeroPowerId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@HeroPowerId", heroPower.HeroPowerId);
parameters.Add(name:"@Hero_id", heroPower.Hero_id);
parameters.Add(name:"@Power_id", heroPower.Power_id);
parameters.Add(name:"@HeroPowerActiveYesNo", heroPower.HeroPowerActiveYesNo);

    parameters.Add(name: "@UpdateUserName", heroPower.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",heroPower.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminUpdateHeroPowerById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    heroPower.ErrID = errID;
    heroPower.ErrText = errText;

    }

    }
    else
    {
    heroPower.ErrID = 1;
    heroPower.ErrText = "HeroPowerId cannot be zero.";
    }

    }
    else
    {
    heroPower = new HeroPower(){
    ErrID = 1,
    ErrText = "HeroPower cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(heroPower);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return heroPower;
    }

    public HeroPower DeleteHeroPower(int heroPowerId,HeroPower heroPower)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(heroPower != null)
    {

    if(heroPowerId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@HeroPowerId", heroPowerId);

    parameters.Add(name: "@UpdateUserName", heroPower.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",heroPower.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminDeleteHeroPowerById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    heroPower.ErrID = errID;
    heroPower.ErrText = errText;
    }
    else
    {
    heroPower.DeleteTrueFalse = true;
    }

    }
    else
    {
    heroPower.ErrID = 1;
    heroPower.ErrText = "heroPowerId cannot be zero.";
    }
    }
    else
    {
    heroPower = new HeroPower(){
    ErrID = 1,
    ErrText = "HeroPower cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(heroPower);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return heroPower;
    }

    private void Errors(HeroPower heroPower)
    {
    heroPower.ErrID = 1;
    heroPower.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion

    }
  

    }
  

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

    
    public partial class AdminRaceRepository : IRaceRepository
    {

    #region AdminRaceRepository

    public IEnumerable<Race> GetRaces()
    {
    List <Race> raceLists = new List<Race>();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {
    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetRaces]"))
    {

    while (reader.Read())
    {
    Race race = new Race();
    			if(reader["RaceId"] != DBNull.Value)
				race.RaceId = int.Parse(reader["RaceId"].ToString());
			race.RaceName = reader["RaceName"].ToString();
			if(reader["RaceActiveYesNo"] != DBNull.Value)
				race.RaceActiveYesNo = bool.Parse(reader["RaceActiveYesNo"].ToString());

    raceLists.Add(race);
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

    return raceLists;

    }

    public Race GetRaceById(int raceId)
    {

    Race race = new Race();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if (raceId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@RaceId", raceId);


    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetRaceById]", param: parameters, transaction: null, commandTimeout: null, CommandType.StoredProcedure))
    {
    if (reader.Read())
    {
    			if(reader["RaceId"] != DBNull.Value)
				race.RaceId = int.Parse(reader["RaceId"].ToString());
			race.RaceName = reader["RaceName"].ToString();
			if(reader["RaceActiveYesNo"] != DBNull.Value)
				race.RaceActiveYesNo = bool.Parse(reader["RaceActiveYesNo"].ToString());

    }
    }
    }
    else
    {
    race.ErrID = 1;
    race.ErrText = "raceId cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    Errors(race);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return race;

    }

    public Race InsertRace(Race race)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(race != null)
    {
    if(race.RaceId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@RaceId", dbType: DbType.Int32, direction: ParameterDirection.Output);
parameters.Add(name:"@RaceName", race.RaceName);
parameters.Add(name:"@RaceActiveYesNo", race.RaceActiveYesNo);

    parameters.Add(name: "@UpdateUserName", race.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",race.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminInsertRaceById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    race.ErrID = errID;
    race.ErrText = errText;

    }
    else
    {
    			int raceId = parameters.Get<int>("@RaceId");
race.RaceId = raceId;
    }

    }
    else
    {
    race.ErrID = 1;
    race.ErrText = "RaceId cannot be zero.";
    }

    }
    else
    {
    race = new Race(){
    ErrID = 1,
    ErrText = "Race cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(race);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }
    return race;
    }

    public Race UpdateRace(Race race)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(race != null)
    {

    if(race.RaceId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@RaceId", race.RaceId);
parameters.Add(name:"@RaceName", race.RaceName);
parameters.Add(name:"@RaceActiveYesNo", race.RaceActiveYesNo);

    parameters.Add(name: "@UpdateUserName", race.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",race.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminUpdateRaceById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    race.ErrID = errID;
    race.ErrText = errText;

    }

    }
    else
    {
    race.ErrID = 1;
    race.ErrText = "RaceId cannot be zero.";
    }

    }
    else
    {
    race = new Race(){
    ErrID = 1,
    ErrText = "Race cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(race);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return race;
    }

    public Race DeleteRace(int raceId,Race race)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(race != null)
    {

    if(raceId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@RaceId", raceId);

    parameters.Add(name: "@UpdateUserName", race.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",race.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminDeleteRaceById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    race.ErrID = errID;
    race.ErrText = errText;
    }
    else
    {
    race.DeleteTrueFalse = true;
    }

    }
    else
    {
    race.ErrID = 1;
    race.ErrText = "raceId cannot be zero.";
    }
    }
    else
    {
    race = new Race(){
    ErrID = 1,
    ErrText = "Race cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(race);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return race;
    }

    private void Errors(Race race)
    {
    race.ErrID = 1;
    race.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion

    }
  

    }
  
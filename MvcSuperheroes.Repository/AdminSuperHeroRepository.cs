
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

    
    public partial class AdminSuperHeroRepository : ISuperHeroRepository
    {

    #region AdminSuperHeroRepository

    public IEnumerable<SuperHero> GetSuperHeros()
    {
    List <SuperHero> superHeroLists = new List<SuperHero>();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {
    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetSuperHeros]"))
    {

    while (reader.Read())
    {
    SuperHero superHero = new SuperHero();
    			if(reader["SuperHeroId"] != DBNull.Value)
				superHero.SuperHeroId = int.Parse(reader["SuperHeroId"].ToString());
			if(reader["SuperHeroUserInfoStatusID"] != DBNull.Value)
				superHero.SuperHeroUserInfoStatusID = int.Parse(reader["SuperHeroUserInfoStatusID"].ToString());
			if(reader["SuperHeroUserInfoCompanyID"] != DBNull.Value)
				superHero.SuperHeroUserInfoCompanyID = int.Parse(reader["SuperHeroUserInfoCompanyID"].ToString());
			superHero.SuperHero_name = reader["SuperHero_name"].ToString();
			superHero.Full_name = reader["Full_name"].ToString();
			if(reader["Gender_id"] != DBNull.Value)
				superHero.Gender_id = int.Parse(reader["Gender_id"].ToString());
			if(reader["Eye_colour_id"] != DBNull.Value)
				superHero.Eye_colour_id = int.Parse(reader["Eye_colour_id"].ToString());
			if(reader["Hair_colour_id"] != DBNull.Value)
				superHero.Hair_colour_id = int.Parse(reader["Hair_colour_id"].ToString());
			if(reader["Skin_colour_id"] != DBNull.Value)
				superHero.Skin_colour_id = int.Parse(reader["Skin_colour_id"].ToString());
			if(reader["Race_id"] != DBNull.Value)
				superHero.Race_id = int.Parse(reader["Race_id"].ToString());
			if(reader["Publisher_id"] != DBNull.Value)
				superHero.Publisher_id = int.Parse(reader["Publisher_id"].ToString());
			if(reader["Alignment_id"] != DBNull.Value)
				superHero.Alignment_id = int.Parse(reader["Alignment_id"].ToString());
			if(reader["Height_cm"] != DBNull.Value)
				superHero.Height_cm = int.Parse(reader["Height_cm"].ToString());
			if(reader["Weight_kg"] != DBNull.Value)
				superHero.Weight_kg = int.Parse(reader["Weight_kg"].ToString());
			if(reader["SuperHeroActiveYesNo"] != DBNull.Value)
				superHero.SuperHeroActiveYesNo = bool.Parse(reader["SuperHeroActiveYesNo"].ToString());

    superHeroLists.Add(superHero);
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

    return superHeroLists;

    }

    public SuperHero GetSuperHeroById(int superHeroId)
    {

    SuperHero superHero = new SuperHero();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if (superHeroId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@SuperHeroId", superHeroId);


    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetSuperHeroById]", param: parameters, transaction: null, commandTimeout: null, CommandType.StoredProcedure))
    {
    if (reader.Read())
    {
    			if(reader["SuperHeroId"] != DBNull.Value)
				superHero.SuperHeroId = int.Parse(reader["SuperHeroId"].ToString());
			if(reader["SuperHeroUserInfoStatusID"] != DBNull.Value)
				superHero.SuperHeroUserInfoStatusID = int.Parse(reader["SuperHeroUserInfoStatusID"].ToString());
			if(reader["SuperHeroUserInfoCompanyID"] != DBNull.Value)
				superHero.SuperHeroUserInfoCompanyID = int.Parse(reader["SuperHeroUserInfoCompanyID"].ToString());
			superHero.SuperHero_name = reader["SuperHero_name"].ToString();
			superHero.Full_name = reader["Full_name"].ToString();
			if(reader["Gender_id"] != DBNull.Value)
				superHero.Gender_id = int.Parse(reader["Gender_id"].ToString());
			if(reader["Eye_colour_id"] != DBNull.Value)
				superHero.Eye_colour_id = int.Parse(reader["Eye_colour_id"].ToString());
			if(reader["Hair_colour_id"] != DBNull.Value)
				superHero.Hair_colour_id = int.Parse(reader["Hair_colour_id"].ToString());
			if(reader["Skin_colour_id"] != DBNull.Value)
				superHero.Skin_colour_id = int.Parse(reader["Skin_colour_id"].ToString());
			if(reader["Race_id"] != DBNull.Value)
				superHero.Race_id = int.Parse(reader["Race_id"].ToString());
			if(reader["Publisher_id"] != DBNull.Value)
				superHero.Publisher_id = int.Parse(reader["Publisher_id"].ToString());
			if(reader["Alignment_id"] != DBNull.Value)
				superHero.Alignment_id = int.Parse(reader["Alignment_id"].ToString());
			if(reader["Height_cm"] != DBNull.Value)
				superHero.Height_cm = int.Parse(reader["Height_cm"].ToString());
			if(reader["Weight_kg"] != DBNull.Value)
				superHero.Weight_kg = int.Parse(reader["Weight_kg"].ToString());
			if(reader["SuperHeroActiveYesNo"] != DBNull.Value)
				superHero.SuperHeroActiveYesNo = bool.Parse(reader["SuperHeroActiveYesNo"].ToString());

    }
    }
    }
    else
    {
    superHero.ErrID = 1;
    superHero.ErrText = "superHeroId cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    Errors(superHero);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return superHero;

    }

    public SuperHero InsertSuperHero(SuperHero superHero)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(superHero != null)
    {
    if(superHero.SuperHeroId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@SuperHeroId", dbType: DbType.Int32, direction: ParameterDirection.Output);
parameters.Add(name:"@SuperHeroUserInfoStatusID", superHero.SuperHeroUserInfoStatusID);
parameters.Add(name:"@SuperHeroUserInfoCompanyID", superHero.SuperHeroUserInfoCompanyID);
parameters.Add(name:"@SuperHero_name", superHero.SuperHero_name);
parameters.Add(name:"@Full_name", superHero.Full_name);
parameters.Add(name:"@Gender_id", superHero.Gender_id);
parameters.Add(name:"@Eye_colour_id", superHero.Eye_colour_id);
parameters.Add(name:"@Hair_colour_id", superHero.Hair_colour_id);
parameters.Add(name:"@Skin_colour_id", superHero.Skin_colour_id);
parameters.Add(name:"@Race_id", superHero.Race_id);
parameters.Add(name:"@Publisher_id", superHero.Publisher_id);
parameters.Add(name:"@Alignment_id", superHero.Alignment_id);
parameters.Add(name:"@Height_cm", superHero.Height_cm);
parameters.Add(name:"@Weight_kg", superHero.Weight_kg);
parameters.Add(name:"@SuperHeroActiveYesNo", superHero.SuperHeroActiveYesNo);

    parameters.Add(name: "@UpdateUserName", superHero.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",superHero.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminInsertSuperHeroById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    superHero.ErrID = errID;
    superHero.ErrText = errText;

    }
    else
    {
    			int superHeroId = parameters.Get<int>("@SuperHeroId");
superHero.SuperHeroId = superHeroId;
    }

    }
    else
    {
    superHero.ErrID = 1;
    superHero.ErrText = "SuperHeroId cannot be zero.";
    }

    }
    else
    {
    superHero = new SuperHero(){
    ErrID = 1,
    ErrText = "SuperHero cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(superHero);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }
    return superHero;
    }

    public SuperHero UpdateSuperHero(SuperHero superHero)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(superHero != null)
    {

    if(superHero.SuperHeroId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@SuperHeroId", superHero.SuperHeroId);
parameters.Add(name:"@SuperHeroUserInfoStatusID", superHero.SuperHeroUserInfoStatusID);
parameters.Add(name:"@SuperHeroUserInfoCompanyID", superHero.SuperHeroUserInfoCompanyID);
parameters.Add(name:"@SuperHero_name", superHero.SuperHero_name);
parameters.Add(name:"@Full_name", superHero.Full_name);
parameters.Add(name:"@Gender_id", superHero.Gender_id);
parameters.Add(name:"@Eye_colour_id", superHero.Eye_colour_id);
parameters.Add(name:"@Hair_colour_id", superHero.Hair_colour_id);
parameters.Add(name:"@Skin_colour_id", superHero.Skin_colour_id);
parameters.Add(name:"@Race_id", superHero.Race_id);
parameters.Add(name:"@Publisher_id", superHero.Publisher_id);
parameters.Add(name:"@Alignment_id", superHero.Alignment_id);
parameters.Add(name:"@Height_cm", superHero.Height_cm);
parameters.Add(name:"@Weight_kg", superHero.Weight_kg);
parameters.Add(name:"@SuperHeroActiveYesNo", superHero.SuperHeroActiveYesNo);

    parameters.Add(name: "@UpdateUserName", superHero.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",superHero.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminUpdateSuperHeroById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    superHero.ErrID = errID;
    superHero.ErrText = errText;

    }

    }
    else
    {
    superHero.ErrID = 1;
    superHero.ErrText = "SuperHeroId cannot be zero.";
    }

    }
    else
    {
    superHero = new SuperHero(){
    ErrID = 1,
    ErrText = "SuperHero cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(superHero);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return superHero;
    }

    public SuperHero DeleteSuperHero(int superHeroId,SuperHero superHero)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(superHero != null)
    {

    if(superHeroId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@SuperHeroId", superHeroId);

    parameters.Add(name: "@UpdateUserName", superHero.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",superHero.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminDeleteSuperHeroById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    superHero.ErrID = errID;
    superHero.ErrText = errText;
    }
    else
    {
    superHero.DeleteTrueFalse = true;
    }

    }
    else
    {
    superHero.ErrID = 1;
    superHero.ErrText = "superHeroId cannot be zero.";
    }
    }
    else
    {
    superHero = new SuperHero(){
    ErrID = 1,
    ErrText = "SuperHero cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(superHero);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return superHero;
    }

    private void Errors(SuperHero superHero)
    {
    superHero.ErrID = 1;
    superHero.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion

    }
  

    }
  
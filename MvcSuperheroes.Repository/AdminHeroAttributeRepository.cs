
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

    
    public partial class AdminHeroAttributeRepository : IHeroAttributeRepository
    {

    #region AdminHeroAttributeRepository

    public IEnumerable<HeroAttribute> GetHeroAttributes()
    {
    List <HeroAttribute> heroAttributeLists = new List<HeroAttribute>();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {
    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetHeroAttributes]"))
    {

    while (reader.Read())
    {
    HeroAttribute heroAttribute = new HeroAttribute();
    			if(reader["HeroAttributeId"] != DBNull.Value)
				heroAttribute.HeroAttributeId = int.Parse(reader["HeroAttributeId"].ToString());
			if(reader["Hero_id"] != DBNull.Value)
				heroAttribute.Hero_id = int.Parse(reader["Hero_id"].ToString());
			if(reader["Attribute_id"] != DBNull.Value)
				heroAttribute.Attribute_id = int.Parse(reader["Attribute_id"].ToString());
			if(reader["Attribute_value"] != DBNull.Value)
				heroAttribute.Attribute_value = int.Parse(reader["Attribute_value"].ToString());
			if(reader["HeroAttributeActiveYesNo"] != DBNull.Value)
				heroAttribute.HeroAttributeActiveYesNo = bool.Parse(reader["HeroAttributeActiveYesNo"].ToString());

    heroAttributeLists.Add(heroAttribute);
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

    return heroAttributeLists;

    }

    public HeroAttribute GetHeroAttributeById(int heroAttributeId)
    {

    HeroAttribute heroAttribute = new HeroAttribute();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if (heroAttributeId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@HeroAttributeId", heroAttributeId);


    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetHeroAttributeById]", param: parameters, transaction: null, commandTimeout: null, CommandType.StoredProcedure))
    {
    if (reader.Read())
    {
    			if(reader["HeroAttributeId"] != DBNull.Value)
				heroAttribute.HeroAttributeId = int.Parse(reader["HeroAttributeId"].ToString());
			if(reader["Hero_id"] != DBNull.Value)
				heroAttribute.Hero_id = int.Parse(reader["Hero_id"].ToString());
			if(reader["Attribute_id"] != DBNull.Value)
				heroAttribute.Attribute_id = int.Parse(reader["Attribute_id"].ToString());
			if(reader["Attribute_value"] != DBNull.Value)
				heroAttribute.Attribute_value = int.Parse(reader["Attribute_value"].ToString());
			if(reader["HeroAttributeActiveYesNo"] != DBNull.Value)
				heroAttribute.HeroAttributeActiveYesNo = bool.Parse(reader["HeroAttributeActiveYesNo"].ToString());

    }
    }
    }
    else
    {
    heroAttribute.ErrID = 1;
    heroAttribute.ErrText = "heroAttributeId cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    Errors(heroAttribute);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return heroAttribute;

    }

    public HeroAttribute InsertHeroAttribute(HeroAttribute heroAttribute)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(heroAttribute != null)
    {
    if(heroAttribute.HeroAttributeId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@HeroAttributeId", dbType: DbType.Int32, direction: ParameterDirection.Output);
parameters.Add(name:"@Hero_id", heroAttribute.Hero_id);
parameters.Add(name:"@Attribute_id", heroAttribute.Attribute_id);
parameters.Add(name:"@Attribute_value", heroAttribute.Attribute_value);
parameters.Add(name:"@HeroAttributeActiveYesNo", heroAttribute.HeroAttributeActiveYesNo);

    parameters.Add(name: "@UpdateUserName", heroAttribute.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",heroAttribute.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminInsertHeroAttributeById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    heroAttribute.ErrID = errID;
    heroAttribute.ErrText = errText;

    }
    else
    {
    			int heroAttributeId = parameters.Get<int>("@HeroAttributeId");
heroAttribute.HeroAttributeId = heroAttributeId;
    }

    }
    else
    {
    heroAttribute.ErrID = 1;
    heroAttribute.ErrText = "HeroAttributeId cannot be zero.";
    }

    }
    else
    {
    heroAttribute = new HeroAttribute(){
    ErrID = 1,
    ErrText = "HeroAttribute cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(heroAttribute);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }
    return heroAttribute;
    }

    public HeroAttribute UpdateHeroAttribute(HeroAttribute heroAttribute)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(heroAttribute != null)
    {

    if(heroAttribute.HeroAttributeId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@HeroAttributeId", heroAttribute.HeroAttributeId);
parameters.Add(name:"@Hero_id", heroAttribute.Hero_id);
parameters.Add(name:"@Attribute_id", heroAttribute.Attribute_id);
parameters.Add(name:"@Attribute_value", heroAttribute.Attribute_value);
parameters.Add(name:"@HeroAttributeActiveYesNo", heroAttribute.HeroAttributeActiveYesNo);

    parameters.Add(name: "@UpdateUserName", heroAttribute.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",heroAttribute.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminUpdateHeroAttributeById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    heroAttribute.ErrID = errID;
    heroAttribute.ErrText = errText;

    }

    }
    else
    {
    heroAttribute.ErrID = 1;
    heroAttribute.ErrText = "HeroAttributeId cannot be zero.";
    }

    }
    else
    {
    heroAttribute = new HeroAttribute(){
    ErrID = 1,
    ErrText = "HeroAttribute cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(heroAttribute);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return heroAttribute;
    }

    public HeroAttribute DeleteHeroAttribute(int heroAttributeId,HeroAttribute heroAttribute)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(heroAttribute != null)
    {

    if(heroAttributeId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@HeroAttributeId", heroAttributeId);

    parameters.Add(name: "@UpdateUserName", heroAttribute.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",heroAttribute.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminDeleteHeroAttributeById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    heroAttribute.ErrID = errID;
    heroAttribute.ErrText = errText;
    }
    else
    {
    heroAttribute.DeleteTrueFalse = true;
    }

    }
    else
    {
    heroAttribute.ErrID = 1;
    heroAttribute.ErrText = "heroAttributeId cannot be zero.";
    }
    }
    else
    {
    heroAttribute = new HeroAttribute(){
    ErrID = 1,
    ErrText = "HeroAttribute cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(heroAttribute);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return heroAttribute;
    }

    private void Errors(HeroAttribute heroAttribute)
    {
    heroAttribute.ErrID = 1;
    heroAttribute.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion

    }
  

    }
  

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

    
    public partial class AdminColourRepository : IColourRepository
    {

    #region AdminColourRepository

    public IEnumerable<Colour> GetColours()
    {
    List <Colour> colourLists = new List<Colour>();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {
    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetColours]"))
    {

    while (reader.Read())
    {
    Colour colour = new Colour();
    			if(reader["ColourId"] != DBNull.Value)
				colour.ColourId = int.Parse(reader["ColourId"].ToString());
			colour.ColourName = reader["ColourName"].ToString();
			if(reader["ColourActiveYesNo"] != DBNull.Value)
				colour.ColourActiveYesNo = bool.Parse(reader["ColourActiveYesNo"].ToString());

    colourLists.Add(colour);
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

    return colourLists;

    }

    public Colour GetColourById(int colourId)
    {

    Colour colour = new Colour();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if (colourId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@ColourId", colourId);


    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetColourById]", param: parameters, transaction: null, commandTimeout: null, CommandType.StoredProcedure))
    {
    if (reader.Read())
    {
    			if(reader["ColourId"] != DBNull.Value)
				colour.ColourId = int.Parse(reader["ColourId"].ToString());
			colour.ColourName = reader["ColourName"].ToString();
			if(reader["ColourActiveYesNo"] != DBNull.Value)
				colour.ColourActiveYesNo = bool.Parse(reader["ColourActiveYesNo"].ToString());

    }
    }
    }
    else
    {
    colour.ErrID = 1;
    colour.ErrText = "colourId cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    Errors(colour);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return colour;

    }

    public Colour InsertColour(Colour colour)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(colour != null)
    {
    if(colour.ColourId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@ColourId", dbType: DbType.Int32, direction: ParameterDirection.Output);
parameters.Add(name:"@ColourName", colour.ColourName);
parameters.Add(name:"@ColourActiveYesNo", colour.ColourActiveYesNo);

    parameters.Add(name: "@UpdateUserName", colour.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",colour.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminInsertColourById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    colour.ErrID = errID;
    colour.ErrText = errText;

    }
    else
    {
    			int colourId = parameters.Get<int>("@ColourId");
colour.ColourId = colourId;
    }

    }
    else
    {
    colour.ErrID = 1;
    colour.ErrText = "ColourId cannot be zero.";
    }

    }
    else
    {
    colour = new Colour(){
    ErrID = 1,
    ErrText = "Colour cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(colour);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }
    return colour;
    }

    public Colour UpdateColour(Colour colour)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(colour != null)
    {

    if(colour.ColourId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@ColourId", colour.ColourId);
parameters.Add(name:"@ColourName", colour.ColourName);
parameters.Add(name:"@ColourActiveYesNo", colour.ColourActiveYesNo);

    parameters.Add(name: "@UpdateUserName", colour.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",colour.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminUpdateColourById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    colour.ErrID = errID;
    colour.ErrText = errText;

    }

    }
    else
    {
    colour.ErrID = 1;
    colour.ErrText = "ColourId cannot be zero.";
    }

    }
    else
    {
    colour = new Colour(){
    ErrID = 1,
    ErrText = "Colour cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(colour);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return colour;
    }

    public Colour DeleteColour(int colourId,Colour colour)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(colour != null)
    {

    if(colourId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@ColourId", colourId);

    parameters.Add(name: "@UpdateUserName", colour.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",colour.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminDeleteColourById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    colour.ErrID = errID;
    colour.ErrText = errText;
    }
    else
    {
    colour.DeleteTrueFalse = true;
    }

    }
    else
    {
    colour.ErrID = 1;
    colour.ErrText = "colourId cannot be zero.";
    }
    }
    else
    {
    colour = new Colour(){
    ErrID = 1,
    ErrText = "Colour cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(colour);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return colour;
    }

    private void Errors(Colour colour)
    {
    colour.ErrID = 1;
    colour.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion

    }
  

    }
  
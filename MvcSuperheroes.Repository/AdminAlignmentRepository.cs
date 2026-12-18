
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

    
    public partial class AdminAlignmentRepository : IAlignmentRepository
    {

    #region AdminAlignmentRepository

    public IEnumerable<Alignment> GetAlignments()
    {
    List <Alignment> alignmentLists = new List<Alignment>();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {
    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetAlignments]"))
    {

    while (reader.Read())
    {
    Alignment alignment = new Alignment();
    			if(reader["AlignmentId"] != DBNull.Value)
				alignment.AlignmentId = int.Parse(reader["AlignmentId"].ToString());
			alignment.AlignmentName = reader["AlignmentName"].ToString();
			if(reader["AlignmentActiveYesNo"] != DBNull.Value)
				alignment.AlignmentActiveYesNo = bool.Parse(reader["AlignmentActiveYesNo"].ToString());

    alignmentLists.Add(alignment);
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

    return alignmentLists;

    }

    public Alignment GetAlignmentById(int alignmentId)
    {

    Alignment alignment = new Alignment();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if (alignmentId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@AlignmentId", alignmentId);


    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetAlignmentById]", param: parameters, transaction: null, commandTimeout: null, CommandType.StoredProcedure))
    {
    if (reader.Read())
    {
    			if(reader["AlignmentId"] != DBNull.Value)
				alignment.AlignmentId = int.Parse(reader["AlignmentId"].ToString());
			alignment.AlignmentName = reader["AlignmentName"].ToString();
			if(reader["AlignmentActiveYesNo"] != DBNull.Value)
				alignment.AlignmentActiveYesNo = bool.Parse(reader["AlignmentActiveYesNo"].ToString());

    }
    }
    }
    else
    {
    alignment.ErrID = 1;
    alignment.ErrText = "alignmentId cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    Errors(alignment);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return alignment;

    }

    public Alignment InsertAlignment(Alignment alignment)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(alignment != null)
    {
    if(alignment.AlignmentId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@AlignmentId", dbType: DbType.Int32, direction: ParameterDirection.Output);
parameters.Add(name:"@AlignmentName", alignment.AlignmentName);
parameters.Add(name:"@AlignmentActiveYesNo", alignment.AlignmentActiveYesNo);

    parameters.Add(name: "@UpdateUserName", alignment.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",alignment.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminInsertAlignmentById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    alignment.ErrID = errID;
    alignment.ErrText = errText;

    }
    else
    {
    			int alignmentId = parameters.Get<int>("@AlignmentId");
alignment.AlignmentId = alignmentId;
    }

    }
    else
    {
    alignment.ErrID = 1;
    alignment.ErrText = "AlignmentId cannot be zero.";
    }

    }
    else
    {
    alignment = new Alignment(){
    ErrID = 1,
    ErrText = "Alignment cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(alignment);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }
    return alignment;
    }

    public Alignment UpdateAlignment(Alignment alignment)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(alignment != null)
    {

    if(alignment.AlignmentId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@AlignmentId", alignment.AlignmentId);
parameters.Add(name:"@AlignmentName", alignment.AlignmentName);
parameters.Add(name:"@AlignmentActiveYesNo", alignment.AlignmentActiveYesNo);

    parameters.Add(name: "@UpdateUserName", alignment.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",alignment.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminUpdateAlignmentById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    alignment.ErrID = errID;
    alignment.ErrText = errText;

    }

    }
    else
    {
    alignment.ErrID = 1;
    alignment.ErrText = "AlignmentId cannot be zero.";
    }

    }
    else
    {
    alignment = new Alignment(){
    ErrID = 1,
    ErrText = "Alignment cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(alignment);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return alignment;
    }

    public Alignment DeleteAlignment(int alignmentId,Alignment alignment)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(alignment != null)
    {

    if(alignmentId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@AlignmentId", alignmentId);

    parameters.Add(name: "@UpdateUserName", alignment.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",alignment.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminDeleteAlignmentById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    alignment.ErrID = errID;
    alignment.ErrText = errText;
    }
    else
    {
    alignment.DeleteTrueFalse = true;
    }

    }
    else
    {
    alignment.ErrID = 1;
    alignment.ErrText = "alignmentId cannot be zero.";
    }
    }
    else
    {
    alignment = new Alignment(){
    ErrID = 1,
    ErrText = "Alignment cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(alignment);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return alignment;
    }

    private void Errors(Alignment alignment)
    {
    alignment.ErrID = 1;
    alignment.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion

    }
  

    }
  